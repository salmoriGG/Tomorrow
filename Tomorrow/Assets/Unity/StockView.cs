using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Tomorrow
{
    sealed partial class HideoutView
    {
        readonly Dictionary<string,Mesh> goods=new Dictionary<string,Mesh>();
        readonly List<MeshRenderer> installed=new List<MeshRenderer>();
        readonly List<(MeshFilter target,Mesh near,Mesh far)> stockDetail=new List<(MeshFilter,Mesh,Mesh)>();
        bool closeProps;
        void DetailStock()
        {
            bool near=shownZoom<(closeProps?4.8f:4.25f);
            if(near==closeProps) return;
            closeProps=near;
            foreach(var p in stockDetail) p.target.sharedMesh=near?p.near:p.far;
        }
        Camera still;
        Material catalogMaterial;
        MeshRenderer subject;
        public int OpenCase=-1;
        readonly HashSet<string> stocked=new HashSet<string>();
        string lastSample;
        Mesh Goods(Product p,string key,bool close,bool display=false)
        {
            bool cast=char.IsLower(key[0]);
            string identity=key+p.id+(cast?"":close?"+":"-");
            if(display)
            {
                if(lastSample!=null && lastSample!=identity && !stocked.Contains(lastSample) && goods.TryGetValue(lastSample,out var old))
                {
                    goods.Remove(lastSample); Object.Destroy(old);
                }
                lastSample=identity;
            }
            else stocked.Add(identity);
            if(goods.TryGetValue(identity,out var mesh)) return mesh;
            mesh=cast?Model.Cast(p):Handmade.Build(key,close,p.id);
            if(mesh==null) throw new System.InvalidOperationException(key);
            goods.Add(identity,mesh); return mesh;
        }
        static void Paint(MeshRenderer r,Product p)
        {
            float mix=p.Slot>=0 || p.Chest?0:.12f;
            int i=p.id;
            var tint=new Vector4(1-mix*(i%7)/6,1-mix*(i%5)/4,1-mix*(i%11)/10,1);
            var block=new MaterialPropertyBlock();
            block.SetVector("_Dye",tint); block.SetFloat("_Wear",.16f); block.SetFloat("_Stock",1);
            r.SetPropertyBlock(block);
        }
        public RenderTexture Photograph(Product p,bool close,RenderTexture target=null,float yaw=0,float pitch=0,float zoom=1)
        {
            if(still==null)
            {
                still=new GameObject("Catalog optics").AddComponent<Camera>();
                still.transform.SetParent(root.transform,false); still.enabled=false;
                still.orthographic=true; still.cullingMask=1<<29;
                still.clearFlags=CameraClearFlags.SolidColor; still.backgroundColor=Color.clear;
                still.allowHDR=false; still.allowMSAA=true;
                subject=Part(Goods(p,p.model,true,true)); subject.gameObject.layer=29;
                catalogMaterial=new Material(material);
                catalogMaterial.DisableKeyword("SHELTER_RAYS");
                subject.sharedMaterial=catalogMaterial;
                subject.enabled=false; camera.cullingMask&=~(1<<29);
            }
            Mesh mesh=Goods(p,p.model,true,true);
            int size=close?1024:192;
            var pic=target??new RenderTexture(size,size,24,RenderTextureFormat.ARGB32){antiAliasing=close?4:2,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            if(!pic.IsCreated()) pic.Create(); still.targetTexture=pic;
            var active=RenderTexture.active;
            var mid=new Vector3(100,2,0);
            float scale=2/Mathf.Max(.01f,mesh.bounds.size.magnitude);
            subject.GetComponent<MeshFilter>().sharedMesh=mesh; subject.transform.localScale=Vector3.one*scale;
            subject.transform.position=mid-mesh.bounds.center*scale;
            Paint(subject,p);
            var angle=Quaternion.Euler(Mathf.Clamp((p.Slot==2?14:p.Slot==1?56:p.Slot>=3?49:28)+pitch,-89,89),(close?29:19)+yaw,0);
            still.transform.SetPositionAndRotation(mid-angle*Vector3.forward*5,angle);
            still.orthographicSize=1.025f/zoom; still.aspect=1;
            subject.enabled=true;
            try { still.Render(); }
            finally { subject.enabled=false; still.targetTexture=null; RenderTexture.active=active; }
            return pic;
        }
        void ReleaseStock()
        {
            if(catalogMaterial!=null) Object.Destroy(catalogMaterial);
            if(subject!=null) subject.GetComponent<MeshFilter>().sharedMesh=null;
            foreach(var r in installed) r.GetComponent<MeshFilter>().sharedMesh=null;
            foreach(var mesh in goods.Values) Object.Destroy(mesh);
        }
        static Vector3 ShelfPoint(int x,int y,int width,int height,out float across,out float deep)
        {
            int col=x%8,row=y%10;
            int level=(col+width>8?1:0)+(row+height>10?2:0);
            across=.515f; deep=.158f;
            float u=Mathf.Min(col,8-width)+width*.5f-4;
            float v=Mathf.Min(row,10-height)+height*.5f-5;
            return new Vector3(v*deep,.177f+level*.803f,u*across);
        }
        public void Stock(State s)
        {
            int used=0; stockDetail.Clear(); stocked.Clear();
            var list=s.inventory.items;
            bool mattress=list.Exists(h=>h.place==7 && h.Type.source==2234);
            for(int index=0;index<list.Count;index++)
            {
                Holding h=list[index];
                if(h.place<0 || h.Mounted || h.place>=Inventory.Box && h.place!=Inventory.Box+OpenCase) continue;
                int host=h.place;
                bool inner=host>=Inventory.Box;
                var outer=inner?list[host-Inventory.Box]:h;
                if(outer.place<0 || outer.Mounted || outer.place==57 || outer.place==58 && outer.layer!=0) continue;
                host=outer.Rack?Inventory.RackAt(outer.x,outer.y):outer.place;
                string key=index==OpenCase && h.Type.Chest?"OpenChest":h.Type.model;
                var mesh=Goods(h.Type,key,false);
                if(used==installed.Count) installed.Add(Part(mesh));
                var r=installed[used++]; r.enabled=true;
                var filter=r.GetComponent<MeshFilter>();
                if(h.Installed)
                {
                    var high=Goods(h.Type,key,true);
                    stockDetail.Add((filter,high,mesh));
                    filter.sharedMesh=closeProps?high:mesh;
                }
                else filter.sharedMesh=mesh;
                Paint(r,h.Type);
                var t=r.transform; t.SetParent(props[host].transform,false);
                Vector3 pos; float scale=1; int turn=h.turn;
                if(h.Installed)
                {
                    if(host==7)
                    {
                        float y=.478f+(mattress && h.Type.source!=2234?.182f:0);
                        pos=new Vector3(0,y,h.Type.source==2297?.763f:h.Type.source==2298?-.286f:0);
                    }
                    else
                    {
                        bool exchange=host==4,screen=h.x==2;
                        float x=exchange?-.114f:.016f;
                        float z=exchange?(screen?-.142f:.309f):(screen?-.873f:-.478f);
                        pos=new Vector3(x+(h.x==0?.31f:0),exchange?.919f:.962f,z);
                    }
                }
                else
                {
                    float a,b,headroom;
                    if(outer.Rack)
                    {
                        pos=ShelfPoint(outer.x,outer.y,outer.Width,outer.Height,out a,out b);
                        headroom=.695f;
                        turn-=1;
                    }
                    else
                    {
                        int cells=host==0?6:8;
                        a=host==0?.153f:host==6?.17f:host==58?.175f:.246f;
                        b=host==0?.064f:host==6?.13f:host==58?.119f:.14f;
                        headroom=host==0?.41f:.8f;
                        pos=new Vector3((outer.x+outer.Width*.5f-cells*.5f)*a,host==0?1.003f:host==6?.606f:host==58?1.088f:1.48f,(cells*.5f-outer.y-outer.Height*.5f)*b);
                        if(host==0) pos+=new Vector3(-.056f,0,-.842f);
                        if(host==58) pos+=new Vector3(-.24f,0,2.502f);
                    }
                    if(inner || h.Type.Chest)
                    {
                        bool sideways=(outer.turn&1)!=0;
                        float spanX=sideways?b:a,spanZ=sideways?a:b;
                        float fit=Mathf.Min((outer.Type.w-.35f)*spanX/1.048f,(outer.Type.h-.35f)*spanZ/.756f,headroom/.51f);
                        if(inner)
                        {
                            turn=outer.turn+(outer.Rack?-1:0);
                            a=.141f*fit;b=.091f*fit;headroom=.306f*fit;
                            var q=Quaternion.Euler(0,turn*90,0);
                            pos+=q*new Vector3((h.x+h.Width*.5f-3)*a,.083f*fit,(3-h.y-h.Height*.5f)*b);
                            turn+=h.turn;
                        }
                        else scale=fit;
                    }
                    var size=mesh.bounds.size;
                    float wide=(h.turn&1)==0?size.x:size.z,deep=(h.turn&1)==0?size.z:size.x;
                    if(!h.Type.Chest) scale=Mathf.Min(.91f*Mathf.Min(a*h.Width/Mathf.Max(.001f,wide),b*h.Height/Mathf.Max(.001f,deep)),headroom/Mathf.Max(.001f,size.y));
                }
                t.localRotation=Quaternion.Euler(0,turn*90,0);
                t.localScale=Vector3.one*scale;
                var anchor=mesh.bounds.center; anchor.y=mesh.bounds.min.y;
                if(h.Type.Chest) anchor=Vector3.zero;
                t.localPosition=pos-t.localRotation*anchor*scale;
            }
            for(int i=used;i<installed.Count;i++)
            {
                installed[i].enabled=false;
                installed[i].GetComponent<MeshFilter>().sharedMesh=null;
            }
            if(goods.Count>stocked.Count+1)
            {
                foreach(string key in new List<string>(goods.Keys))
                {
                    if(stocked.Contains(key) || key==lastSample) continue;
                    Object.Destroy(goods[key]); goods.Remove(key);
                }
            }
            lighting.Cargo(installed); film.Transition();
        }
    }
}
