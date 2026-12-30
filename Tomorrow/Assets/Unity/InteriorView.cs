using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;
using static Tomorrow.Model;

namespace Tomorrow
{
    sealed partial class HideoutView
    {
        readonly List<Renderer> detailing=new List<Renderer>();
        readonly List<MeshRenderer> fixtures=new List<MeshRenderer>();
        readonly List<Vector4> bulbs=new List<Vector4>(),aims=new List<Vector4>(),filters=new List<Vector4>();
        readonly Dictionary<string,Texture2D> prints=new Dictionary<string,Texture2D>();
        readonly MaterialPropertyBlock settings=new MaterialPropertyBlock();
        readonly List<int> fixtureIds=new List<int>();
        MeshRenderer ghost;
        int ghostProduct=-1;
        bool gridOn;
        static Vector3 Anchor(Site p) => new Vector3(Layout.X(29,p),.008f,-Layout.Z(29,p));
        static Vector3 Fixing(Site p,int product)
        {
            Vector3 at=Anchor(p);
            if(product==3001 || product==0) return at;
            if(!Layout.Inside(p))
            {
                if(p.turn%2==0) at.z=p.turn==0?Layout.HalfZ:-Layout.HalfZ;
                else at.x=p.turn==1?Layout.HalfX:-Layout.HalfX;
            }
            Vector3 local=new Vector3(State.Wide(product)?Layout.Cell*.5f:0,product==3002?0:product==3004?2.43f:1.26f,Layout.Inside(p)?-.102f:-.055f);
            return at+Quaternion.Euler(0,p.turn*90,0)*local;
        }
        public Site SnapWall(State s,Vector2 screen,int turn,float height=2.82f)
        {
            var ray=RayAt(screen);
            var v=ray.GetPoint((height-ray.origin.y)/ray.direction.y);
            Site result=Layout.Snap(39,v.x,-v.z,turn);
            float best=1.25f;
            foreach(var wall in s.partitions)
            {
                Vector3 d=Anchor(wall)-v;
                float dist=d.x*d.x+d.z*d.z;
                if(dist>=best) continue;
                best=dist; result=wall;
                result.turn=(wall.turn&1)+(turn&2);
            }
            return result;
        }
        static Mesh Partition(int seed)
        {
            var m=new Model(2);
            var rng=new System.Random(seed*7919+74);
            float Next(float a,float b) => Mathf.Lerp(a,b,(float)rng.NextDouble());
            int skin=FinishAs(0x938F83,Cement);
            m.Box(skin,0,1.57f,0,.826f,3.14f,.148f,bevel:.012f);
            m.Box(Iron,0,3.142f,0,.83f,.055f,.183f,bevel:.009f);
            m.Box(Black,0,.063f,0,.83f,.124f,.165f,bevel:.005f);
            m.Box(Steel,-.403f,1.55f,0,.024f,3.107f,.164f,bevel:.003f);
            for(int side=-1;side<=1;side+=2)
            {
                m.Box(Trim,0,.137f,side*.081f,.823f,.024f,.01f);
                for(int j=0;j<5;j++) m.Stud(Iron,-.402f,.26f+j*.658f,side*.082f,.012f,0,.005f);
                if(rng.NextDouble()<.51)
                {
                    float top=Next(.47f,2.82f),left=Next(-.21f,.08f);
                    for(int i=0;i<14;i++) m.Box(FinishAs(i%3==1?0xAEA48F:0xB9AE9F,Enamel),left+Next(-.03f,.03f),top-i*.013f,side*.075f,Next(.177f,.293f),.018f,.003f,lean:-3,bevel:0);
                }
            }
            return m.Finish("Demountable bay");
        }
        void Print(MeshRenderer parent,Mount mount,int product,string folder)
        {
            if(string.IsNullOrEmpty(mount.art)) return;
            if(!prints.TryGetValue(mount.art,out var source)) prints[mount.art]=source=LocalArtwork.Load(folder,mount.art);
            if(source==null) return;
            float w=product==3003?1.504f:.56f,h=product==3003?.858f:.854f;
            float ratio=(float)source.width/source.height/(w/h);
            float u=Mathf.Min(1,1/ratio)*.5f,v=Mathf.Min(1,ratio)*.5f;
            var mesh=new Mesh{name="Local artwork"};
            mesh.vertices=new[]{new Vector3(-w/2,-h/2,0),new Vector3(-w/2,h/2,0),new Vector3(w/2,h/2,0),new Vector3(w/2,-h/2,0)};
            mesh.uv=new[]{new Vector2(.5f-u,.5f-v),new Vector2(.5f-u,.5f+v),new Vector2(.5f+u,.5f+v),new Vector2(.5f+u,.5f-v)};
            Color32 white=new Color32(255,255,255,90);
            mesh.colors32=new[]{white,white,white,white}; mesh.triangles=new[]{0,1,2,2,3,0}; mesh.RecalculateNormals();
            var panel=Part(mesh); detailing.Add(panel);
            panel.transform.SetParent(parent.transform,false);
            panel.transform.localPosition=new Vector3(0,product==3003?.47f:.455f,product==3003?-.071f:-.025f);
            settings.Clear(); settings.SetTexture("_Artwork",source); panel.SetPropertyBlock(settings);
        }
        void ClearDecor()
        {
            foreach(var r in detailing) if(r!=null)
            {
                r.enabled=false; Object.Destroy(r.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(r.gameObject);
            }
            detailing.Clear(); fixtures.Clear(); fixtureIds.Clear();
        }
        void ReleaseDecor()
        {
            ClearDecor();
            foreach(var texture in prints.Values) if(texture!=null) Object.Destroy(texture);
            prints.Clear();
        }
        public void Decorate(State s,string folder)
        {
            ClearDecor();
            var discarded=new List<string>();
            foreach(var key in prints.Keys) if(!s.mounts.Exists(m=>m.art==key)) discarded.Add(key);
            foreach(string key in discarded) { Object.Destroy(prints[key]); prints.Remove(key); }
            foreach(var wall in s.partitions)
            {
                var r=Part(Partition((int)wall.x+76*(int)wall.z)); detailing.Add(r);
                r.transform.SetPositionAndRotation(Anchor(wall),Quaternion.Euler(0,wall.turn*90,0));
            }
            foreach(var mount in s.mounts)
            {
                int product=mount.Product(s);
                var r=Part(Handmade.Build(Catalog.All[product].model,true));
                r.transform.SetPositionAndRotation(Fixing(mount.at,product),Quaternion.Euler(0,mount.at.turn*90,0));
                fixtures.Add(r); fixtureIds.Add(mount.id); detailing.Add(r);
                if(product==3003 || product==3005) Print(r,mount,product,folder);
            }
            DecorPower(s); film.Dirty=true;
        }
        public void DecorPower(State s)
        {
            bulbs.Clear(); aims.Clear(); filters.Clear();
            for(int i=0;i<fixtures.Count;i++)
            {
                var m=s.mounts[i]; int product=m.Product(s);
                bool on=m.Lit(s),wall=product==3002,neon=product==3004;
                var r=fixtures[i];
                Color c=neon?new Color(.42f,.74f,1):Mathf.CorrelatedColorTemperatureToRGB(m.kelvin);
                settings.Clear(); settings.SetFloat("_Lamp",on?1:0); settings.SetVector("_Lens",c);
                settings.SetFloat("_InstanceSeed",80+m.id); r.SetPropertyBlock(settings);
                if(!on) continue;
                var t=r.transform;
                var p=t.TransformPoint(neon?new Vector3(0,.1f,-.14f):new Vector3(0,wall?2.82f:2.24f,wall?-.47f:-.29f));
                Vector3 aim=(-t.forward-Vector3.up*(neon?1.2f:.61f)).normalized;
                bulbs.Add(new Vector4(p.x,p.y,p.z,neon?5:wall?14:11));
                aims.Add(new Vector4(aim.x,aim.y,aim.z,neon?.44f:.18f));
                filters.Add(new Vector4(c.r,c.g,c.b,neon?5:wall?27:16));
            }
            lighting.Decorations(detailing,bulbs,aims,filters);
            if(fixtures.Count>0) film.Dirty=true;
        }
        public bool PickDecor(Vector2 screen,out int fixture,int site)
        {
            var ray=RayAt(screen); float best=140; fixture=-1;
            if(site>=0) props[site].bounds.IntersectRay(ray,out best);
            for(int k=0;k<fixtures.Count;k++)
            {
                var r=fixtures[k];
                if(!r.enabled || !r.bounds.IntersectRay(ray,out float d) || d>best) continue;
                best=d; fixture=fixtureIds[k];
            }
            return fixture>=0;
        }
        public void Ghost(Site p,int product,bool ok,Site? start)
        {
            if(ghostProduct!=product)
            {
                if(ghost!=null) { Object.Destroy(ghost.GetComponent<MeshFilter>().sharedMesh); Object.Destroy(ghost.gameObject); }
                ghostProduct=product;
                ghost=Part(product==0?Partition(39):Handmade.Build(Catalog.All[product].model,true));
            }
            Vector3 at=Fixing(p,product); int n=1;
            if(start.HasValue && product==0)
            {
                var a=Anchor(start.Value);
                n=1+Mathf.RoundToInt(Vector3.Distance(a,at)/Layout.Cell); at=(at+a)*.5f;
            }
            ghost.enabled=true; ghost.transform.SetPositionAndRotation(at,Quaternion.Euler(0,p.turn*90,0));
            ghost.transform.localScale=new Vector3(n,1,1);
            settings.Clear(); settings.SetFloat("_Preview",ok?1:-1); settings.SetFloat("_Lamp",0); ghost.SetPropertyBlock(settings);
            gridOn=true; material.SetFloat("_Grid",1); film.Dirty=true;
        }
        public void EndGhost()
        {
            if(!gridOn) return;
            if(ghost!=null) ghost.enabled=false;
            gridOn=false; material.SetFloat("_Grid",0); film.Dirty=true;
        }
    }
}
