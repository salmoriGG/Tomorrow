using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tomorrow
{
    sealed partial class HideoutView : IDisposable
    {
        readonly Camera camera;
        readonly FilmPass film;
        readonly GameObject root;
        readonly GameObject[] walls=new GameObject[4];
        readonly ShelterLighting lighting;
        readonly Material material;
        readonly MaterialPropertyBlock block=new MaterialPropertyBlock();
        readonly MeshRenderer[] props=new MeshRenderer[Layout.Count];
        readonly Bounds[] bounds=new Bounds[Layout.Count];
        readonly Vector4[] footprints=new Vector4[Layout.Count];
        float yaw,pitch,zoom;
        Vector3 center;
        int lastSelected=-2,lastHover=-2,lastMoving=-1,disabled=-1;
        readonly bool[] interiorSconce=new bool[8];
        bool lastAllowed;
        public bool Supported => lighting.Supported;
        public RenderTexture GlassScene => film.SceneFrame;
        public RenderTexture GlassFrost => film.FrostFrame;
        public int RenderCount => film.RenderCount;
        public int PresentCount => film.PresentCount;
        public HideoutView(Transform parent,State state)
        {
            root=new GameObject("New Star | Underground shelter");
            root.transform.SetParent(parent,false);
            camera=new GameObject("Management camera").AddComponent<Camera>();
            camera.transform.SetParent(root.transform,false);
            camera.enabled=false;
            camera.orthographic=true;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.025f,.041f,.053f);
            camera.nearClipPlane=.15f; camera.farClipPlane=140;
            camera.allowHDR=true; camera.allowMSAA=true;
            QualitySettings.antiAliasing=0;
            camera.renderingPath=RenderingPath.Forward;
            var display=new GameObject("Presentation").AddComponent<Camera>();
            display.transform.SetParent(root.transform,false);
            display.tag="MainCamera";
            film=display.gameObject.AddComponent<FilmPass>();
            film.Setup(camera);
            material=new Material(Resources.Load<Shader>("Shelter"));
            currentDetail=state.detail;
            var m=new Model(currentDetail);
            Shelter.Deck(m); Part(m.Finish("Basement floor"));
            Shelter.Stairs(m); Part(m.Finish("Exit")).transform.position=Vector3.forward*(Layout.HalfZ-11);
            for(int i=0;i<4;i++)
            {
                Shelter.Wall(m,2*(i%2==0?Layout.HalfX:Layout.HalfZ),i==0);
                var wall=walls[i]=Part(m.Finish("Concrete wall "+i)).gameObject;
                var rotation=Quaternion.Euler(0,90*i,0);
                wall.transform.SetPositionAndRotation(rotation*Vector3.forward*(i%2==0?Layout.HalfZ:Layout.HalfX),rotation);
            }
            BuildProps(currentDetail,true); AddSample();
            lighting=new ShelterLighting(camera,material,props);
            Home(); SnapCamera();
        }
        void BuildProps(int quality,bool initial)
        {
            var m=new Model(quality);
            for(int i=0;i<Layout.Count;i++)
            {
                Furniture.Build(m,i);
                var mesh=m.Finish(Layout.Kind(i)+" "+Layout.Number(i));
                if(initial) props[i]=Part(mesh);
                else
                {
                    var filter=props[i].GetComponent<MeshFilter>();
                    Object.Destroy(filter.sharedMesh);
                    filter.sharedMesh=mesh;
                }
                bounds[i]=mesh.bounds;
                bounds[i].Expand(.06f);
            }
            Debug.Log("Facility mesh quality: "+quality+", vertices: "+VertexCount());
        }
        MeshRenderer Part(Mesh mesh)
        {
            var obj=new GameObject(mesh.name);
            obj.transform.SetParent(root.transform,false);
            obj.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=material;
            return renderer;
        }
        public void Home() { yaw=-15; pitch=41; zoom=8.7f; center=new Vector3(-1.45f,1.1f,4.85f); RefreshCamera(); }
        public void Overview() { yaw=0; pitch=72; zoom=30.8f; center=new Vector3(0,1.4f,2.7f); RefreshCamera(); }
        public void Orbit(float dx,float dy) { yaw=Mathf.Repeat(yaw+dx+180,360)-180; pitch=Mathf.Clamp(pitch+dy,Outside?37:inspecting?6:20,82); RefreshCamera(); }
        public void Zoom(float delta) { zoom=Mathf.Clamp(zoom*Mathf.Exp(delta*.07f),Outside?1.72f:inspecting?.58f:.86f,Outside?90:inspecting?3.1f:45); RefreshCamera(); }
        public void Focus(int index)
        {
            if(index<0) { Home(); return; }
            center=props[index].bounds.center;
            pitch=Layout.Wall(index)?20:index>=Layout.Generator?41:31; yaw=-23+props[index].transform.eulerAngles.y;
            zoom=Mathf.Max(2.4f,props[index].bounds.extents.magnitude*1.05f);
            center+=Quaternion.Euler(0,yaw,0)*Vector3.right*(zoom*.53f);
            RefreshCamera();
        }
        public void Pan(float dx,float dy)
        {
            if(inspecting) return;
            Vector3 right=camera.transform.right,forward=Vector3.Cross(right,Vector3.up);
            center+=(right*(-dx)+forward*(dy/Mathf.Sin(pitch*Mathf.Deg2Rad)))*(2*camera.orthographicSize/Mathf.Max(1,Screen.height));
            if(Outside)
            {
                center.x=Mathf.Clamp(center.x,offsetEarth.x-Relief.Span*Earth.Width*.5f,offsetEarth.x+Relief.Span*Earth.Width*.5f);
                center.z=Mathf.Clamp(center.z,-Earth.Height*.75f,Earth.Height*.75f);
                RefreshCamera(); return;
            }
            center.x=Mathf.Clamp(center.x,-Layout.HalfX,Layout.HalfX);
            center.z=Mathf.Clamp(center.z,-Layout.HalfZ,Layout.HalfZ+4);
            RefreshCamera();
        }
        public void RefreshCamera()
        {
            cameraDirty=true;
        }
        void ApplyCamera()
        {
            var rotation=Quaternion.Euler(shownPitch,shownYaw,0);
            camera.transform.SetPositionAndRotation(shownCenter-rotation*Vector3.forward*58,rotation);
            camera.aspect=(float)Mathf.Max(1,Screen.width)/Mathf.Max(1,Screen.height);
            if(Outside) { SurveyCamera(); film.Dirty=true; return; }
            DetailStock();
            camera.orthographicSize=shownZoom*Mathf.Max(1,1.62f/camera.aspect);
            foreach(var wall in walls)
            {
                bool visible=shownPitch>=62 || Vector3.Dot(wall.transform.forward,camera.transform.forward)>.015f;
                if(visible!=wall.activeSelf) { wall.SetActive(visible); if(!benchmarking) film.Transition(); }
            }
            film.Dirty=true;
        }
        public void ExitView() { yaw=-12; pitch=26; zoom=4.69f; center=new Vector3(0,3.22f,Layout.HalfZ+2.18f); RefreshCamera(); }
        public void Quality(State s)
        {
            if(currentDetail!=s.detail)
            {
                lighting.ReleaseTrace(); BuildProps(s.detail,false); currentDetail=s.detail;
                for(int j=0;j<Layout.Count;j++) lighting.Moved(j,s.sites[j]);
            }
            material.SetFloat("_Detail",s.detail);
            film.Configure(s.detail,s.aa);
            lighting.Quality(s); film.Dirty=true;
        }
        public void Sync(State s)
        {
            for(int i=0;i<Layout.Count;i++) Place(i,s.sites[i]);
            Rewire(s); Stock(s);
            Quality(s); Lighting(s);
        }
        public void Lighting(State s)
        {
            if(lighting.Switches(s)) film.Transition();
            else return;
            disabled=0;
            for(int k=0;k<Layout.Lamps;k++) if(!s.Lit(Layout.LightId(k))) disabled|=1<<k;
            lastHover=-2;
        }
        public void Place(int index,Site p)
        {
            Transform target=props[index].transform;
            Vector3 next=new Vector3(Layout.X(index,p),.008f,-Layout.Z(index,p));
            if(Layout.Wall(index) && !Layout.Inside(p))
            {
                if(p.turn%2==0) next.z=p.turn==0?Layout.HalfZ:-Layout.HalfZ;
                else next.x=p.turn==1?Layout.HalfX:-Layout.HalfX;
            }
            Quaternion orientation=Quaternion.Euler(0,p.turn*90,0);
            if(Layout.Wall(index) && (interiorSconce[index-Layout.WallStart]=Layout.Inside(p))) next-=orientation*Vector3.forward*.081f;
            if(positions[index]==next && rotations[index]==orientation) return;
            positions[index]=next; rotations[index]=orientation;
            if(!initialized) target.SetPositionAndRotation(next,orientation);
            else movingProps[index]=true;
            footprints[index]=new Vector4(next.x,next.z,Layout.Cell*Layout.W(index,p)*.5f,Layout.Cell*Layout.D(index,p)*.5f);
            if(!initialized) lighting.Moved(index,p);
            film.Dirty=true;
            if(index==lastMoving || index==lastSelected) material.SetVector("_Area",footprints[index]);
        }
        public void Highlight(int selected,int hover,int moving,bool allowed)
        {
            lighting.Commit();
            for(int j=Layout.WallStart;j<47;j++)
            {
                int wall=Mathf.RoundToInt(props[j].transform.eulerAngles.y/90)%4;
                props[j].forceRenderingOff=moving!=j && !interiorSconce[j-Layout.WallStart] && !walls[wall].activeSelf;
            }
            if(selected==lastSelected && hover==lastHover && moving==lastMoving && allowed==lastAllowed) return;
            if(lastSelected!=selected || lastMoving!=moving) film.Transition();
            lastSelected=selected; lastHover=hover; lastMoving=moving; lastAllowed=allowed;
            film.Dirty=true;
            material.SetFloat("_Grid",moving>=0?1:0);
            material.SetVector("_Area",moving>=0?footprints[moving]:selected>=0?footprints[selected]:Vector4.zero);
            material.SetFloat("_Validity",moving<0?0:allowed?1:-1);
            for(int i=0;i<Layout.Count;i++)
            {
                block.SetFloat("_Focus",selected==i?.42f:hover==i?.25f:0);
                block.SetFloat("_Preview",moving==i?(allowed?1:-1):0);
                block.SetFloat("_Lamp",Layout.Lamp(i) && (disabled&(1<<Layout.LightIndex(i)))!=0?0:1);
                block.SetVector("_Lens",Layout.Lamp(i)?lighting.Tint(Layout.LightIndex(i)):Vector4.one);
                block.SetFloat("_Wear",Layout.Kind(i)==Facility.Rack?.065f:1);
                block.SetFloat("_InstanceSeed",i);
                props[i].SetPropertyBlock(block);
            }
        }
        Ray RayAt(Vector2 screen) => camera.ViewportPointToRay(new Vector3(screen.x/Screen.width,1-screen.y/Screen.height,0));
        public Site Snap(Vector2 screen,int turn,int index)
        {
            Ray ray=RayAt(screen);
            Vector3 p=ray.GetPoint(((Layout.Wall(index)?2.82f:0)-ray.origin.y)/ray.direction.y);
            return Layout.Snap(index,p.x,-p.z,turn);
        }
        public int Pick(Vector2 screen)
        {
            Ray ray=RayAt(screen);
            float best=140; int index=-1;
            for(int i=0;i<props.Length;i++)
            {
                if(!props[i].enabled || props[i].forceRenderingOff) continue;
                var t=props[i].transform;
                var local=new Ray(t.InverseTransformPoint(ray.origin),t.InverseTransformDirection(ray.direction));
                if(bounds[i].IntersectRay(local,out float distance) && distance<best) { best=distance; index=i; }
            }
            return index;
        }
        public Vector2 Marker(int index)
        {
            if(!props[index].enabled) return new Vector2(-100,-100);
            var extent=props[index].bounds;
            var point=camera.WorldToViewportPoint(extent.center+Vector3.up*extent.extents.y);
            return new Vector2(point.x*Screen.width,(1-point.y)*Screen.height);
        }
        public void Dispose()
        {
            ReleaseDecor(); lighting.Dispose(); ReleaseStock(); ReleaseSurvey();
            Object.Destroy(inspecting?sceneMesh:displayMesh);
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(filter.sharedMesh);
            Object.Destroy(material); Object.Destroy(root);
        }
    }
}
