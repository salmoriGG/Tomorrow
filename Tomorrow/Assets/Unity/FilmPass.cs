using UnityEngine;

namespace Tomorrow
{
    public sealed class FilmPass : MonoBehaviour
    {
        Camera scene;
        Material film,frost;
        RenderTexture soft;
        public RenderTexture SceneFrame => frame;
        public RenderTexture FrostFrame => soft;
        RenderTexture hdr,frame,previous;
        int detail=-1,aa=-1;
        bool resize,transition;
        float blend=1;
        public bool Dirty { get; set; }=true;
        public int RenderCount { get; private set; }
        public int PresentCount { get; private set; }
        public int Samples => hdr==null?1:hdr.antiAliasing;
        public static float Scale(int level) => level==0?.85f:level==1?1:level==2?1.12f:1.35f;
        public void Setup(Camera source)
        {
            scene=source;
            film=new Material(Resources.Load<Shader>("Darkroom"));
            frost=new Material(Resources.Load<Shader>("Liquid"));
            var display=GetComponent<Camera>();
            display.clearFlags=CameraClearFlags.Nothing;
            display.allowHDR=false; display.allowMSAA=false; display.cullingMask=0;
        }
        public void Configure(int quality,int samples)
        {
            if(detail==quality && aa==samples) return;
            detail=quality; aa=samples; resize=true; Dirty=true;
        }
        public void Transition()
        {
            if(frame!=null && frame.IsCreated()) transition=true;
            Dirty=true;
        }
        static RenderTexture Frame() => new RenderTexture(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
        void Allocate()
        {
            ReleaseTargets();
            float scale=Mathf.Min(Scale(detail),Mathf.Sqrt(12582912f/(Screen.width*(float)Screen.height)));
            int w=Mathf.Max(1,Mathf.RoundToInt(Screen.width*scale)),h=Mathf.Max(1,Mathf.RoundToInt(Screen.height*scale));
            var desc=new RenderTextureDescriptor(w,h,RenderTextureFormat.DefaultHDR,24){msaaSamples=1<<aa};
            desc.msaaSamples=Mathf.Max(1,SystemInfo.GetRenderTextureSupportedMSAASampleCount(desc));
            if(SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGB111110Float))
            {
                var compact=desc;
                compact.colorFormat=RenderTextureFormat.RGB111110Float;
                if(SystemInfo.GetRenderTextureSupportedMSAASampleCount(compact)>=desc.msaaSamples) desc=compact;
            }
            hdr=new RenderTexture(desc){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            scene.allowMSAA=desc.msaaSamples>1;
            scene.targetTexture=hdr;
            soft=new RenderTexture(Mathf.Max(1,Screen.width/4),Mathf.Max(1,Screen.height/4),0,RenderTextureFormat.ARGB32){filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
            frame=Frame(); Dirty=true; resize=transition=false; blend=1;
            film.SetFloat("_EdgeAA",aa>0?.38f:0);
            Debug.Log($"Render target: {w}x{h}, MSAA {desc.msaaSamples}x, {desc.colorFormat}, detail {detail}, frame cap {Application.targetFrameRate}");
        }
        void LateUpdate()
        {
            if(scene==null || Screen.width<1 || Screen.height<1) return;
            if(resize || frame==null || frame.width!=Screen.width || frame.height!=Screen.height || !frame.IsCreated()) Allocate();
            if(!Dirty) return;
            if(transition)
            {
                if(previous==null) previous=Frame();
                Graphics.Blit(frame,previous);
                film.SetTexture("_Previous",previous);
                blend=0; transition=false;
            }
            scene.Render();
            var glow=RenderTexture.GetTemporary(Mathf.Max(1,hdr.width/5),Mathf.Max(1,hdr.height/5),0,RenderTextureFormat.DefaultHDR);
            glow.filterMode=FilterMode.Bilinear;
            try
            {
                Graphics.Blit(hdr,glow,film,0);
                film.SetTexture("_Glow",glow);
                Graphics.Blit(hdr,frame,film,1);
            }
            finally { RenderTexture.ReleaseTemporary(glow); }
            var low=RenderTexture.GetTemporary(soft.width,soft.height,0,RenderTextureFormat.ARGB32);
            low.filterMode=FilterMode.Bilinear;
            try
            {
                frost.SetFloat("_Spread",1.24f);
                Graphics.Blit(frame,low,frost,1);
                frost.SetFloat("_Spread",1.32f);
                Graphics.Blit(low,soft,frost,1);
            }
            finally { RenderTexture.ReleaseTemporary(low); }
            RenderCount++; Dirty=false;
        }
        void OnRenderImage(RenderTexture source,RenderTexture destination)
        {
            if(blend<1 && previous!=null)
            {
                blend=Mathf.Min(1,blend+Time.unscaledDeltaTime*5.5f);
                film.SetFloat("_Blend",Mathf.SmoothStep(0,1,blend));
                Graphics.Blit(frame,destination,film,2);
            }
            else Graphics.Blit(frame!=null?frame:source,destination);
            PresentCount++;
        }
        void ReleaseTargets()
        {
            if(scene!=null) scene.targetTexture=null;
            if(hdr!=null) { hdr.Release(); Destroy(hdr); }
            if(soft!=null) { soft.Release(); Destroy(soft); }
            if(frame!=null) { frame.Release(); Destroy(frame); }
            if(previous!=null) { previous.Release(); Destroy(previous); previous=null; }
        }
        void OnDestroy() { ReleaseTargets(); Destroy(film); Destroy(frost); }
    }
}
