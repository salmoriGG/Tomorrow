using System.Collections.Generic;
using UnityEngine;
using Object=UnityEngine.Object;

namespace Tomorrow
{
    sealed partial class HideoutView
    {
        const int earthLayer=28,patchSize=6,patchLimit=25;
        static readonly Vector3 offsetEarth=new Vector3(400,0,0);
        static readonly Vector3 portal=new Vector3(0,4.72f,Layout.HalfZ+3.96f);
        sealed class Region
        {
            public int x,y;
            public MeshFilter filter;
        }
        readonly List<Region> regions=new List<Region>(patchLimit);
        GameObject globe;
        Material survey,print;
        Relief sculpt;
        Texture2D raster;
        RenderTexture shadeMap;
        Vector4 lastStamp;
        Vector3 savedCenter;
        float savedPitch,savedYaw,savedZoom;
        int originalLayers;
        Color cellarColor;
        public HexWorld Earth { get; private set; }
        public bool Outside { get; private set; }
        public float Altitude => camera.orthographicSize;
        public float Bearing => shownYaw;
        public Vector3 TilePosition(int index) => offsetEarth+Relief.Position(Earth,index);
        Vector2 ScreenPoint(Vector3 p)
        {
            var screen=camera.WorldToViewportPoint(p);
            return new Vector2(Screen.width*screen.x,Screen.height*(1-screen.y));
        }
        public Vector2 DoorPoint => ScreenPoint(portal+Vector3.up*1.88f);
        public bool DoorHit(Vector2 screen) => new Bounds(portal,new Vector3(2.08f,2.69f,.64f)).IntersectRay(RayAt(screen));
        public Vector2 TilePoint(int i,float h=0)
        {
            var p=TilePosition(i);
            if(!Detailed(i)) p.y=0;
            return ScreenPoint(p+Vector3.up*h);
        }
        bool Detailed(int i)
        {
            if(Altitude>11) return false;
            int x=i%Earth.Width/patchSize,y=i/Earth.Width/patchSize;
            foreach(var r in regions) if(r.x==x && r.y==y && r.filter.gameObject.activeSelf) return true;
            return false;
        }
        public int TileAt(Vector2 point)
        {
            var ray=RayAt(point);
            Vector3 p=ray.GetPoint(-ray.origin.y/ray.direction.y)-offsetEarth;
            int row=Mathf.RoundToInt(p.z/1.5f-.5f+Earth.Height*.5f);
            int result=-1;
            float best=-1;
            for(int j=row-1;j<=row+1;j++)
            {
                int x=Mathf.RoundToInt(p.x/Relief.Span+Earth.Width*.5f-.25f-.5f*(j&1));
                for(int k=x-1;k<=x+1;k++)
                {
                    if(k<0 || k>=Earth.Width || j<0 || j>=Earth.Height) continue;
                    int i=Earth.Index(k,j);
                    var c=Relief.Position(Earth,i);
                    if(!Detailed(i)) c.y=0;
                    var d=p+ray.direction*(c.y/ray.direction.y)-c;
                    if(Mathf.Abs(d.x)>.8661f || Mathf.Abs(d.x)*.5f+Mathf.Abs(d.z)*.8660254f>.8661f || c.y<=best) continue;
                    best=c.y; result=i;
                }
            }
            return result;
        }
        MeshFilter EarthPart(Mesh mesh)
        {
            var part=Part(mesh);
            part.gameObject.layer=earthLayer;
            part.transform.SetParent(globe.transform,false);
            part.sharedMaterial=survey;
            return part.GetComponent<MeshFilter>();
        }
        void BuildEarth()
        {
            Earth=new HexWorld(Resources.Load<TextAsset>("Earth").bytes);
            globe=new GameObject("Surface | Earth");
            globe.transform.SetParent(root.transform,false); globe.transform.position=offsetEarth;
            survey=new Material(Resources.Load<Shader>("Survey"));
            print=new Material(Resources.Load<Shader>("Sunprint"));
            shadeMap=new RenderTexture(2048,2048,0,RenderTextureFormat.RHalf){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            shadeMap.Create();
            survey.SetTexture("_SunMap",shadeMap);
            sculpt=new Relief(Earth);
            raster=sculpt.Raster();
            survey.SetTexture("_Globe",raster);
            survey.SetVector("_Extent",new Vector4(Earth.Width,Earth.Height,1f/Earth.Width,1f/Earth.Height));
            float w=Relief.Span*Earth.Width*.5f+1,h=Earth.Height*.75f+1;
            var m=new Model(0);
            Vector3 a=new Vector3(-w,-.025f,-h),b=new Vector3(-w,-.025f,h),c=new Vector3(w,-.025f,h),d=new Vector3(w,-.025f,-h);
            Vector4 tag=new Vector4(0,0,0,-5);
            m.Facet(a,b,c,0xFFFFFF,tag); m.Facet(a,c,d,0xFFFFFF,tag);
            EarthPart(m.Finish("Earth | Overview"));
            Debug.Log($"Surface: {Earth.Count} hexes, origin {Earth.Home}, streaming {patchLimit} patches of {patchSize} x {patchSize}");
        }
        public void SetSurface(bool show)
        {
            if(Outside==show) return;
            if(show && globe==null) BuildEarth();
            film.Transition(); Outside=show; globe.SetActive(show);
            if(show)
            {
                savedPitch=pitch; savedCenter=center; savedYaw=yaw; savedZoom=zoom;
                originalLayers=camera.cullingMask; cellarColor=camera.backgroundColor;
                camera.backgroundColor=new Color(.008f,.023f,.036f);
                camera.cullingMask=1<<earthLayer;
                SurveyHome();
            }
            else
            {
                center=savedCenter; yaw=savedYaw; zoom=savedZoom; pitch=savedPitch;
                camera.cullingMask=originalLayers; camera.backgroundColor=cellarColor; camera.farClipPlane=140;
                layerStamp=Vector4.zero;
            }
            SnapCamera();
        }
        public void North() { yaw=0; RefreshCamera(); }
        public void SurveyHome()
        {
            center=TilePosition(Earth.Home)+new Vector3(1.9f,0,-.64f); pitch=54; yaw=0; zoom=7.15f; RefreshCamera();
        }
        public void SurveyAll()
        {
            center=offsetEarth; pitch=82; yaw=0; zoom=90; RefreshCamera();
        }
        public void SurveyFocus(int tile)
        {
            center=TilePosition(tile); zoom=Mathf.Min(zoom,4.55f); pitch=49; RefreshCamera();
        }
        public void SurveyState(int tile,int hot,bool grid)
        {
            Vector4 Point(int i)
            {
                Vector3 p=i<0?Vector3.one*100000:Relief.Position(Earth,i);
                return new Vector4(p.x,p.z,0,0);
            }
            StreamRegions();
            UpdateSurveyLayer(tile);
            survey.SetVector("_FocusTile",Point(tile)); survey.SetVector("_NearTile",Point(hot));
            survey.SetFloat("_GridAlpha",grid?1:0); survey.SetFloat("_Zoom",Altitude);
            film.Dirty=true;
        }
        void SurveyCamera()
        {
            float aspect=camera.aspect;
            float uiHeight=Mathf.Max(720,1280/aspect);
            float fit=Mathf.Max((Earth.Height*.75f+2)*uiHeight/(uiHeight-184),(Relief.Span*Earth.Width*.5f+2)*uiHeight/(aspect*uiHeight-494));
            float t=Mathf.InverseLerp(15,90,shownZoom);
            float size=Mathf.Min(shownZoom,90)+Mathf.Max(0,fit-90)*t*t*t*t;
            float distance=Mathf.Max(65,size*2.2f+30);
            camera.farClipPlane=distance*2;
            camera.transform.position=shownCenter-camera.transform.forward*distance-camera.transform.right*(size*298/uiHeight*t*t);
            camera.orthographicSize=size;
        }
        void StreamRegions()
        {
            Vector3 p=shownCenter-offsetEarth;
            int cx=Mathf.FloorToInt((p.x/Relief.Span+Earth.Width*.5f)/patchSize),cy=Mathf.FloorToInt((p.z/1.5f+Earth.Height*.5f)/patchSize);
            int radius=Altitude>11?-1:Altitude<3.7f?1:2;
            Region reuse=null;
            bool changed=false;
            foreach(var r in regions)
            {
                bool active=Mathf.Abs(r.x-cx)<=radius && Mathf.Abs(r.y-cy)<=radius;
                if(active!=r.filter.gameObject.activeSelf) { r.filter.gameObject.SetActive(active); changed=true; }
                if(!active) reuse=r;
            }
            if(radius<0) { lastStamp=Vector4.zero; return; }
            int bx=-1,by=-1;
            float best=float.MaxValue;
            for(int y=cy-radius;y<=cy+radius;y++) for(int x=cx-radius;x<=cx+radius;x++)
            {
                if(x<0 || y<0 || x*patchSize>=Earth.Width || y*patchSize>=Earth.Height) continue;
                float dx=(x+.5f)*patchSize-Earth.Width*.5f-p.x/Relief.Span,dz=(y+.5f)*patchSize-Earth.Height*.5f-p.z/1.5f;
                float d=dx*dx+dz*dz;
                if(d>=best) continue;
                bool loaded=false;
                foreach(var r in regions) if(r.x==x && r.y==y) { loaded=true; break; }
                if(!loaded) { best=d; bx=x; by=y; }
            }
            if(bx>=0)
            {
                var mesh=sculpt.Patch(bx*patchSize,by*patchSize,patchSize);
                if(reuse==null)
                {
                    reuse=new Region { filter=EarthPart(mesh) };
                    regions.Add(reuse);
                }
                else
                {
                    Object.Destroy(reuse.filter.sharedMesh);
                    reuse.filter.sharedMesh=mesh;
                    reuse.filter.gameObject.SetActive(true);
                }
                reuse.x=bx; reuse.y=by; changed=true;
            }
            float size=Altitude>7?56:Altitude>4?39:25,unit=size/8;
            Vector4 stamp=new Vector4(Mathf.Round(p.x/unit)*unit,Mathf.Round(p.z/unit)*unit,1/size,0);
            if(!changed && lastStamp==stamp && shadeMap.IsCreated()) return;
            lastStamp=stamp;
            survey.SetVector("_Atlas",stamp); print.SetVector("_Atlas",stamp);
            var cb=new UnityEngine.Rendering.CommandBuffer { name="Relief shadows" };
            cb.SetRenderTarget(shadeMap); cb.ClearRenderTarget(false,true,Color.clear);
            foreach(var r in regions) if(r.filter.gameObject.activeSelf) cb.DrawMesh(r.filter.sharedMesh,Matrix4x4.identity,print,0,0);
            Graphics.ExecuteCommandBuffer(cb); cb.Release();
        }
        void ReleaseSurvey()
        {
            if(shadeMap!=null) { shadeMap.Release(); Object.Destroy(shadeMap); }
            if(raster!=null) Object.Destroy(raster);
            if(layerMap!=null) Object.Destroy(layerMap);
            if(survey!=null) Object.Destroy(survey);
            if(print!=null) Object.Destroy(print);
        }
    }
}
