using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Tomorrow
{
    sealed partial class ShelterLighting
    {
        const int GridWidth=32,GridHeight=22;
        readonly List<Renderer> decorModels=new List<Renderer>();
        readonly List<(Mesh mesh,Matrix4x4 matrix,bool enabled)> decorState=new List<(Mesh,Matrix4x4,bool)>();
        readonly List<Vector4> decorData=new List<Vector4>();
        readonly List<int> decorGrid=new List<int>();
        readonly List<int>[] decorCells=new List<int>[GridWidth*GridHeight];
        ComputeBuffer decorLights,decorTiles;
        Material decorDepth;
        RenderTexture decorAtlas;
        bool decorDirty;

        public void Decorations(List<Renderer> models,List<Vector4> positions,List<Vector4> aims,List<Vector4> colors)
        {
            int count=positions.Count;
            if(aims.Count!=count || colors.Count!=count) throw new System.ArgumentException("Decoration light lists must have equal lengths.");
            if(models.Count!=decorModels.Count) geometryDirty=true;
            for(int i=0;i<models.Count;i++)
            {
                Renderer r=models[i];
                Mesh mesh=r!=null && r.TryGetComponent<MeshFilter>(out var f)?f.sharedMesh:null;
                Matrix4x4 matrix=r==null?Matrix4x4.identity:r.localToWorldMatrix;
                bool enabled=r!=null && r.enabled;
                if(i==decorModels.Count) { decorModels.Add(r); decorState.Add((mesh,matrix,enabled)); }
                else
                {
                    var old=decorState[i];
                    if(decorModels[i]!=r || old.mesh!=mesh || old.matrix!=matrix || old.enabled!=enabled) geometryDirty=true;
                    decorModels[i]=r; decorState[i]=(mesh,matrix,enabled);
                }
            }
            if(models.Count<decorModels.Count)
            {
                decorState.RemoveRange(models.Count,decorModels.Count-models.Count);
                decorModels.RemoveRange(models.Count,decorModels.Count-models.Count);
            }
            if(geometryDirty) needsField=true;
            if(count==0)
            {
                if(decorData.Count>0) { FreeDecor(); needsField=true; }
                return;
            }
            bool changed=decorData.Count!=3*count;
            if(changed) { decorDirty=true; decorData.Clear(); }
            for(int i=0;i<count;i++)
            {
                Vector4 p=positions[i],a=aims[i],c=colors[i];
                Vector3 direction=((Vector3)a).normalized;
                if(direction==Vector3.zero) direction=Vector3.down;
                p.w=Mathf.Max(.01f,p.w);
                a=new Vector4(direction.x,direction.y,direction.z,a.w);
                int index=i*3;
                if(index==decorData.Count) { decorData.Add(p); decorData.Add(a); decorData.Add(c); }
                else
                {
                    if(decorData[index]!=p || decorData[index+1]!=a) decorDirty=changed=true;
                    if(decorData[index+2]!=c) changed=true;
                    decorData[index]=p; decorData[index+1]=a; decorData[index+2]=c;
                }
            }
            if(!changed) return;
            if(decorDirty) RebuildDecorGrid();
            Upload(ref decorLights,decorData,16,"_DecorLights");
            material.EnableKeyword("SHELTER_DECOR");
            irradiance.EnableKeyword("SHELTER_DECOR");
            needsField=true;
        }
        void Upload<T>(ref ComputeBuffer buffer,List<T> data,int stride,string property) where T:struct
        {
            if(buffer==null || buffer.count<data.Count)
            {
                buffer?.Release();
                buffer=new ComputeBuffer(Mathf.NextPowerOfTwo(data.Count),stride);
                material.SetBuffer(property,buffer);
                irradiance.SetBuffer(property,buffer);
            }
            buffer.SetData(data);
        }
        void RebuildDecorGrid()
        {
            foreach(var cell in decorCells) cell?.Clear();
            for(int i=0;i<decorData.Count;i+=3)
            {
                Vector4 p=decorData[i];
                int X(float x) => Mathf.Clamp(Mathf.FloorToInt((x/(2*Layout.HalfX)+.5f)*GridWidth),0,GridWidth-1);
                int Z(float z) => Mathf.Clamp(Mathf.FloorToInt((z/(2*Layout.HalfZ)+.5f)*GridHeight),0,GridHeight-1);
                int x0=X(p.x-p.w),x1=X(p.x+p.w),z0=Z(p.z-p.w),z1=Z(p.z+p.w);
                for(int z=z0;z<=z1;z++) for(int x=x0;x<=x1;x++)
                    (decorCells[z*GridWidth+x]??=new List<int>()).Add(i/3);
            }
            decorGrid.Clear();
            int offset=decorCells.Length+1;
            foreach(var cell in decorCells) { decorGrid.Add(offset); offset+=cell?.Count??0; }
            decorGrid.Add(offset);
            foreach(var cell in decorCells) if(cell!=null) decorGrid.AddRange(cell);
            Upload(ref decorTiles,decorGrid,4,"_DecorTiles");
        }
        void DrawDecorDepth()
        {
            int count=decorData.Count/3;
            if(count==0) return;
            if(decorDepth==null) decorDepth=new Material(Resources.Load<Shader>("DecorDepth"));
            int side=Mathf.CeilToInt(Mathf.Sqrt(count));
            int resolution=Mathf.Min(Mathf.Min(4096,SystemInfo.maxTextureSize)/side,Mathf.Max(128,pixels/2));
            int size=side*resolution;
            if(decorAtlas==null || decorAtlas.width!=size)
            {
                ReleaseDecorAtlas();
                decorAtlas=new RenderTexture(size,size,0,RenderTextureFormat.RHalf,RenderTextureReadWrite.Linear)
                {
                    name="Decoration spot depths",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp
                };
                material.SetTexture("_DecorDepth",decorAtlas);
                irradiance.SetTexture("_DecorDepth",decorAtlas);
            }
            if(!decorAtlas.IsCreated()) decorAtlas.Create();
            var layout=new Vector4(side,1f/side,1f/resolution,0);
            material.SetVector("_DecorLayout",layout);
            irradiance.SetVector("_DecorLayout",layout);
            maps.SetRenderTarget(decorAtlas);
            maps.ClearRenderTarget(false,true,Color.white);
            for(int i=0;i<count;i++)
            {
                var p=decorData[3*i];
                parameters.SetVector("_Emitter",p);
                parameters.SetVector("_Aim",decorData[3*i+1]);
                parameters.SetVector("_DecorTile",new Vector4(i%side,i/side,1f/side,0));
                DrawCasters(decorDepth,p,p.w*p.w,-1);
            }
        }
        void ReleaseDecorAtlas()
        {
            if(decorAtlas==null) return;
            decorAtlas.Release(); Object.Destroy(decorAtlas); decorAtlas=null;
        }
        void FreeDecor()
        {
            material.DisableKeyword("SHELTER_DECOR");
            irradiance.DisableKeyword("SHELTER_DECOR");
            decorLights?.Release(); decorLights=null;
            decorTiles?.Release(); decorTiles=null;
            ReleaseDecorAtlas();
            if(decorDepth!=null) { Object.Destroy(decorDepth); decorDepth=null; }
            decorData.Clear(); decorDirty=false;
        }
    }
}
