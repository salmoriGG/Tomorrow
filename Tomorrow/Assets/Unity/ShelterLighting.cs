using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Tomorrow
{
    sealed partial class ShelterLighting : IDisposable
    {
        readonly Camera camera;
        readonly Material material, contact, irradiance;
        RenderTexture field,atlas,bounce;
        readonly CommandBuffer maps=new CommandBuffer { name="Local shadow maps" };
        readonly MaterialPropertyBlock parameters=new MaterialPropertyBlock();
        readonly Renderer[] extra=new Renderer[17];
        int pixels;
        bool geometryDirty=true;
        public void Extras(Renderer supply,Renderer[] stock)
        {
            extra[0]=supply;
            Array.Copy(stock,0,extra,1,stock.Length);
            geometryDirty=needsField=true;
        }
        int shadow=-1;
        readonly Renderer[] props;
        readonly Vector4[] lights=new Vector4[Layout.Lamps];
        readonly Vector4[] colors=new Vector4[Layout.Lamps],directions=new Vector4[Layout.Lamps];
        CommandBuffer commands;
        RayTracingAccelerationStructure scene;
        bool needsField=true, needsTrace;
        int switches=-1;
        readonly int[] kelvin=new int[Layout.Lamps];
        public Vector4 Tint(int k) => new Vector4(colors[k].x,colors[k].y,colors[k].z,1);
        public bool Supported { get; private set; }
        public bool Tracing => scene!=null;

        public ShelterLighting(Camera camera, Material material, Renderer[] props)
        {
            this.camera=camera; this.material=material; this.props=props;
            Supported=SystemInfo.supportsInlineRayTracing && SystemInfo.graphicsDeviceType==GraphicsDeviceType.Direct3D12;
            material.SetTexture("_Surfaces",Resources.Load<Texture2D>("Surfaces"));
            material.SetTexture("_Relief",Resources.Load<Texture2D>("Relief"));
            material.SetTexture("_Markings",Resources.Load<Texture2D>("Markings"));
            foreach(string atlasName in new[]{"Foundry","FoundryFinish","Patina","PatinaFinish"})
                material.SetTexture("_"+atlasName,Resources.Load<Texture2D>(atlasName));
            contact=new Material(Resources.Load<Shader>("Contact"));
            irradiance=new Material(Resources.Load<Shader>("Irradiance"));
            var span=new Vector4(2*Layout.HalfX,2*Layout.HalfZ,0,0);
            irradiance.SetVector("_Span",span);
            contact.SetVector("_Span",span); material.SetVector("_Span",span);
            SetShadow(2);
        }
        void SetShadow(int level)
        {
            if(level==shadow) return;
            shadow=level;
            int density=level==0?12:level==1?20:level==2?32:44;
            pixels=level==0?256:level==1?384:level==2?640:1024;
            FreeMaps();
            int width=Mathf.CeilToInt(2*Layout.HalfX*density),height=Mathf.CeilToInt(2*Layout.HalfZ*density);
            field=new RenderTexture(width,height,0,RenderTextureFormat.RHalf,RenderTextureReadWrite.Linear)
            {
                name="Underside clearance",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear
            };
            atlas=new RenderTexture(pixels,pixels,0,RenderTextureFormat.RHalf,RenderTextureReadWrite.Linear)
            {
                name="Spot depth",dimension=TextureDimension.Tex2DArray,volumeDepth=Layout.Lamps,
                wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point
            };
            bounce=new RenderTexture(width,height,0,RenderTextureFormat.ARGBHalf,RenderTextureReadWrite.Linear)
            {
                name="Diffuse floor radiance",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,useMipMap=true,autoGenerateMips=true
            };
            field.Create(); atlas.Create(); bounce.Create();
            irradiance.SetTexture("_Contact",field);
            irradiance.SetTexture("_SpotDepth",atlas);
            irradiance.SetFloat("_ShadowPixels",pixels);
            irradiance.SetFloat("_ShadowQuality",level);
            material.SetTexture("_Radiance",bounce);
            material.SetTexture("_Contact",field);
            material.SetTexture("_SpotDepth",atlas);
            material.SetFloat("_ShadowPixels",pixels);
            material.SetFloat("_FloorDensity",density);
            geometryDirty=true;
            material.SetFloat("_ShadowQuality",level);
            needsField=true;
        }
        public void Quality(State s)
        {
            SetShadow(s.shadow);
            material.SetFloat("_Darkness",s.darkness);
            material.SetFloat("_Diffuse",s.diffuse);
            if(s.rayTracing && Supported && !Tracing) EnableTrace();
            else if(!s.rayTracing && Tracing) ReleaseTrace();
            s.rayTracing=Tracing;
        }
        void EnableTrace()
        {
            try
            {
                scene=new RayTracingAccelerationStructure(new RayTracingAccelerationStructure.Settings
                {
                    managementMode=RayTracingAccelerationStructure.ManagementMode.Manual,
                    rayTracingModeMask=RayTracingAccelerationStructure.RayTracingModeMask.Everything,
                    layerMask=-1
                });
                var flags=new[]{RayTracingSubMeshFlags.Enabled|RayTracingSubMeshFlags.ClosestHitOnly};
                for(int i=0;i<Layout.Count;i++) if(props[i].enabled) scene.AddInstance(props[i],flags,false,false,1,(uint)i);
                commands=new CommandBuffer { name="Local light occlusion" };
                commands.SetGlobalRayTracingAccelerationStructure("_ShelterScene",scene);
                camera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque,commands);
                material.EnableKeyword("SHELTER_RAYS");
                needsTrace=true;
            }
            catch(Exception e)
            {
                Debug.LogWarning("Ray queries disabled: "+e.Message);
                Supported=false; ReleaseTrace();
            }
        }
        public void ReleaseTrace()
        {
            material.DisableKeyword("SHELTER_RAYS");
            if(commands!=null) { camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque,commands); commands.Release(); commands=null; }
            scene?.Dispose(); scene=null; needsTrace=false;
        }
        public void Moved(int i,Site p)
        {
            if(props[i].enabled && scene!=null) { scene.UpdateInstanceTransform(props[i]); needsTrace=true; }
            geometryDirty=needsField=true;
        }
        public bool Switches(State s)
        {
            int off=0;
            bool change=false;
            for(int k=0;k<Layout.Lamps;k++)
            {
                if(!s.Lit(Layout.LightId(k))) off|=1<<k;
                if(kelvin[k]!=s.kelvin[k]) change=true;
                kelvin[k]=s.kelvin[k];
            }
            if(switches==off && !change) return false;
            if(switches!=off) geometryDirty=true;
            switches=off; needsField=true; return true;
        }
        System.Collections.Generic.List<MeshRenderer> cargo;
        public void Cargo(System.Collections.Generic.List<MeshRenderer> list)
        {
            cargo=list; geometryDirty=needsField=true;
        }
        void DrawCasters(Material pass,Vector3 origin,float rangeSquared,int skip)
        {
            void Draw(Renderer r)
            {
                if(r==null || !r.enabled || r.bounds.SqrDistance(origin)>rangeSquared) return;
                if(!r.TryGetComponent<MeshFilter>(out var filter)) return;
                var mesh=filter.sharedMesh;
                if(mesh==null) return;
                for(int part=0;part<mesh.subMeshCount;part++) maps.DrawMesh(mesh,r.localToWorldMatrix,pass,part,0,parameters);
            }
            for(int i=0;i<props.Length;i++) if(i!=skip) Draw(props[i]);
            foreach(var r in extra) Draw(r);
            if(cargo!=null) foreach(var r in cargo) Draw(r);
            foreach(var r in decorModels) Draw(r);
        }
        void DrawDepth(int k)
        {
            if(k<0) maps.SetRenderTarget(field);
            else maps.SetRenderTarget(atlas,0,CubemapFace.Unknown,k);
            maps.ClearRenderTarget(false,true,Color.white);
            Vector4 light=k<0?new Vector4(0,0,0,-1):lights[k];
            parameters.SetVector("_Emitter",light);
            parameters.SetVector("_Aim",k<0?Vector4.zero:directions[k]);
            DrawCasters(contact,light,k<0?float.PositiveInfinity:1/light.w,k<0?-1:Layout.LightId(k));
        }
        void UpdateField()
        {
            for(int k=0;k<Layout.Lamps;k++)
            {
                int i=Layout.LightId(k);
                var t=props[i].transform;
                bool wall=Layout.Wall(i);
                var p=t.TransformPoint(new Vector3(0,wall?2.82f:2.24f,wall?-.47f:-.29f));
                var direction=(-t.forward-Vector3.up*(wall?.63f:.52f)).normalized;
                lights[k]=new Vector4(p.x,p.y,p.z,wall?1/196f:1/121f);
                directions[k]=new Vector4(direction.x,direction.y,direction.z,wall?.21f:.16f);
                Color warm=new Color(1,.49f,.205f),white=new Color(1,.903f,.78f),cool=new Color(.54f,.775f,1);
                Color tint=kelvin[k]<=4500?Color.Lerp(warm,white,(kelvin[k]-2700)/1800f):Color.Lerp(white,cool,(kelvin[k]-4500)/2000f);
                colors[k]=new Vector4(tint.r,tint.g,tint.b,(switches&(1<<k))==0?(wall?27:16):0);
            }
            if(geometryDirty || decorDirty)
            {
                maps.Clear();
                if(geometryDirty)
                {
                    DrawDepth(-1);
                    for(int k=0;k<Layout.Lamps;k++) if(colors[k].w>0) DrawDepth(k);
                }
                DrawDecorDepth();
                Graphics.ExecuteCommandBuffer(maps);
                maps.Clear();
                geometryDirty=decorDirty=false;
            }
            material.SetVectorArray("_Directions",directions); material.SetVectorArray("_Lights",lights); material.SetVectorArray("_Tints",colors);
            irradiance.SetVectorArray("_Directions",directions); irradiance.SetVectorArray("_Lights",lights); irradiance.SetVectorArray("_Tints",colors);
            Graphics.Blit(Texture2D.blackTexture,bounce,irradiance,0);
            needsField=false;
        }
        void FreeMaps()
        {
            if(field!=null) { field.Release(); Object.Destroy(field); }
            if(bounce!=null) { bounce.Release(); Object.Destroy(bounce); }
            if(atlas!=null) { atlas.Release(); Object.Destroy(atlas); }
        }
        public void Commit()
        {
            if(!field.IsCreated() || !atlas.IsCreated() || !bounce.IsCreated()) { field.Create(); atlas.Create(); bounce.Create(); geometryDirty=needsField=true; }
            if(decorAtlas!=null && !decorAtlas.IsCreated()) decorDirty=needsField=true;
            if(needsField) UpdateField();
            if(needsTrace) { scene.Build(); needsTrace=false; }
        }
        public void Dispose()
        {
            ReleaseTrace(); maps.Release(); FreeMaps(); FreeDecor(); Object.Destroy(contact); Object.Destroy(irradiance);
        }
    }
}
