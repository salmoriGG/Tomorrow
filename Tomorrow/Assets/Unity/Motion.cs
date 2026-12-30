using UnityEngine;
using Object=UnityEngine.Object;

namespace Tomorrow
{
    sealed partial class HideoutView
    {
        readonly Vector3[] positions=new Vector3[Layout.Count];
        readonly Quaternion[] rotations=new Quaternion[Layout.Count];
        readonly bool[] movingProps=new bool[Layout.Count];
        Vector3 shownCenter;
        float shownPitch,shownYaw,shownZoom;
        bool cameraDirty,initialized,benchmarking;
        int currentDetail;
        long lineState;
        MeshRenderer feedMesh;
        readonly MeshRenderer[] stock=new MeshRenderer[16];
        public int Samples => film.Samples;
        int VertexCount()
        {
            int sum=0;
            foreach(var renderer in props) sum+=renderer.GetComponent<MeshFilter>().sharedMesh.vertexCount;
            return sum;
        }
        void SnapCamera()
        {
            shownCenter=center; shownPitch=pitch; shownYaw=yaw; shownZoom=zoom;
            cameraDirty=false; ApplyCamera();
        }
        public void Animate(State s,bool benchmark)
        {
            benchmarking=benchmark;
            float dt=Mathf.Min(.075f,Time.unscaledDeltaTime);
            if(cameraDirty)
            {
                float t=1-Mathf.Exp(-16*dt);
                shownCenter=Vector3.Lerp(shownCenter,center,t);
                shownPitch=Mathf.Lerp(shownPitch,pitch,t);
                shownYaw=Mathf.LerpAngle(shownYaw,yaw,t);
                shownZoom=Mathf.Lerp(shownZoom,zoom,t);
                if(benchmark || ((center-shownCenter).sqrMagnitude<.000001f && Mathf.Abs(shownPitch-pitch)<.01f && Mathf.Abs(Mathf.DeltaAngle(shownYaw,yaw))<.01f && Mathf.Abs(shownZoom-zoom)<.001f)) SnapCamera();
                else ApplyCamera();
            }
            for(int i=0;i<Layout.Count;i++)
            {
                if(!movingProps[i]) continue;
                var t=props[i].transform;
                float w=1-Mathf.Exp(-33*dt);
                Vector3 pos=Vector3.Lerp(t.position,positions[i],w);
                Quaternion rot=Quaternion.Slerp(t.rotation,rotations[i],w);
                if((positions[i]-pos).sqrMagnitude<.000009f && Quaternion.Angle(rot,rotations[i])<.12f)
                {
                    pos=positions[i]; rot=rotations[i]; movingProps[i]=false;
                }
                t.SetPositionAndRotation(pos,rot);
                if(!movingProps[i] || Layout.Lamp(i)) lighting.Moved(i,s.sites[i]);
                film.Dirty=true;
            }
        }
        static long LineState(UtilityGrid u)
        {
            long flags=u.running?1:0;
            foreach(var e in u.storage)
                flags=unchecked(flags*1000003+(((e.item*4+e.layer)*Inventory.Rows+e.y)*Inventory.Columns+e.x));
            foreach(var c in u.Links) flags=unchecked(flags*31+(u.Active(c)?1:0));
            return flags;
        }
        public void SupplyStatus(State s)
        {
            if(LineState(s.utilities)!=lineState) { Rewire(s); Lighting(s); }
        }
        void Replace(ref MeshRenderer part,Mesh mesh)
        {
            if(part==null) { part=Part(mesh); return; }
            var filter=part.GetComponent<MeshFilter>();
            Object.Destroy(filter.sharedMesh); filter.sharedMesh=mesh;
        }
        public void Rewire(State s)
        {
            var grid=s.utilities;
            bool rebuild=false;
            for(int i=0;i<props.Length;i++)
            {
                bool show=!grid.Mounted(i);
                if(props[i].enabled==show) continue;
                if(!rebuild) lighting.ReleaseTrace();
                rebuild=true; props[i].enabled=show; lighting.Moved(i,s.sites[i]);
            }
            if(rebuild) lighting.Quality(s);
            var model=new Model(1);
            UtilityModels.Supplies(model,grid);
            Replace(ref feedMesh,model.Finish("Generator inputs"));
            feedMesh.transform.SetParent(props[Layout.Generator].transform,false);
            feedMesh.transform.localPosition=Vector3.zero;
            feedMesh.transform.localRotation=Quaternion.identity;
            for(int k=0;k<stock.Length;k++)
            {
                bool any=false;
                foreach(var e in grid.storage)
                {
                    if(e.rack!=Layout.RackId(k)) continue;
                    any=true;
                    var p=ShelfPoint(e.x,e.y,e.Width,e.Height,out float across,out float deep);
                    float x=p.x,y=p.y,z=p.z;
                    float r=Mathf.Min(.284f,deep*e.Height*.454f);
                    if(Layout.Kind(e.item)==Facility.Water)
                    {
                        float length=Mathf.Min(.61f,across*e.Width*.45f);
                        model.Rod(Model.FinishAs(0x64979B,Model.Plastic),x,y+r,z-length,x,y+r,z+length,r);
                        for(int j=-1;j<=1;j+=2)
                        {
                            float at=z+j*length*.59f;
                            model.Rod(Model.Iron,x,y+r,at-.025f,x,y+r,at+.025f,r+.003f);
                            model.Box(Model.Steel,x,y+.026f,at,2.12f*r,.052f,.086f);
                        }
                    }
                    else
                    {
                        model.Can(e.item==11?Model.Steel:0x984C30,x,y,z,r,.583f);
                        model.Can(Model.Iron,x,y+.54f,z,r+.009f,.045f);
                        model.Can(Model.Trim,x,y+.585f,z,r*.91f,.017f);
                    }
                }
                if(!any) { if(stock[k]!=null) stock[k].enabled=false; continue; }
                Replace(ref stock[k],model.Finish("Rack stock"));
                stock[k].transform.SetParent(props[Layout.RackId(k)].transform,false);
                stock[k].enabled=true;
            }
            lighting.Extras(feedMesh,stock);
            lineState=LineState(grid);
            if(initialized) film.Transition();
            initialized=true;
        }
    }
}
