using UnityEngine;

namespace Tomorrow
{
    sealed partial class HideoutView
    {
        const int layerSide=96;
        readonly Color32[] samples=new Color32[layerSide*layerSide];
        Texture2D layerMap;
        Vector4 layerStamp;
        System.Func<int,Color> sampleTint;
        int layerMinute,layerType;
        public void SurveyLayer(int mode,int minute,System.Func<int,Color> tint)
        {
            if(layerType!=mode || layerMinute!=minute) layerStamp=Vector4.zero;
            layerType=mode; layerMinute=minute; sampleTint=tint;
        }
        void UpdateSurveyLayer(int tile)
        {
            if(layerType==0 || sampleTint==null) { survey.SetFloat("_LayerMode",0); return; }
            if(layerMap==null)
            {
                layerMap=new Texture2D(layerSide,layerSide,TextureFormat.RGBA32,false,true){name="Earth | Survey samples",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Point};
                survey.SetTexture("_LayerMap",layerMap);
            }
            var pos=camera.transform.position-offsetEarth;
            Vector3 forward=camera.transform.forward,right=camera.transform.right;
            pos-=forward*(pos.y/forward.y);
            Vector3 a=right*Altitude*camera.aspect,b=Vector3.Cross(right,Vector3.up)*(Altitude/-forward.y);
            float dx=(Mathf.Abs(a.x)+Mathf.Abs(b.x))/Relief.Span+2,dy=(Mathf.Abs(a.z)+Mathf.Abs(b.z))/1.5f+2;
            float x=pos.x/Relief.Span+Earth.Width*.5f,y=pos.z/1.5f+Earth.Height*.5f;
            int x0=Mathf.Max(0,Mathf.FloorToInt(x-dx)),y0=Mathf.Max(0,Mathf.FloorToInt(y-dy));
            int x1=Mathf.Min(Earth.Width,Mathf.CeilToInt(x+dx)),y1=Mathf.Min(Earth.Height,Mathf.CeilToInt(y+dy));
            int stride=1;
            while(Mathf.Max(x1-x0,y1-y0)>80*stride) stride*=2;
            int span=8*stride;
            x0=x0/span*span; y0=y0/span*span;
            int cols=Mathf.Clamp((x1-x0+span-1)/span*8,0,layerSide),rows=Mathf.Clamp((y1-y0+span-1)/span*8,0,layerSide);
            var stamp=new Vector4(x0,y0,stride,cols+rows*128);
            survey.SetFloat("_LayerMode",layerType);
            survey.SetColor("_SelectedTint",sampleTint(tile));
            if(layerStamp==stamp) return;
            layerStamp=stamp;
            for(int j=0;j<rows;j++) for(int i=0;i<cols;i++)
            {
                int tx=Mathf.Min(Earth.Width-1,x0+i*stride+stride/2),ty=Mathf.Min(Earth.Height-1,y0+j*stride+stride/2);
                if(layerType!=2 || stride==1) samples[i+j*layerSide]=sampleTint(tx+ty*Earth.Width);
                else samples[i+j*layerSide]=Color.clear;
            }
            if(layerType==2 && stride>1 && sampleTint.Target is HideoutHost source)
                source.SampleDeposits(samples,layerSide,x0,y0,stride,cols,rows,Earth.Width);
            layerMap.SetPixels32(samples); layerMap.Apply(false,false);
            survey.SetVector("_LayerArea",new Vector4(x0,y0,1f/stride,1f/layerSide));
        }
    }
}
