using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    sealed partial class Model
    {
        public void Facet(Vector3 a,Vector3 b,Vector3 c,int rgb,Vector4 info=default)
        {
            int at=vertices.Count;
            var n=Vector3.Cross(b-a,c-a).normalized;
            var tint=Pigment(rgb);
            Point(a,n,tint,info); Point(b,n,tint,info); Point(c,n,tint,info); Tri(at,at+1,at+2);
        }
    }

    sealed class Relief
    {
        public const float Span=1.73205081f,Ground=.205f;
        static readonly int[] colors={0x194C70,0x36959F,0xA4B96B,0x569260,0xE5BB7A,0xA9A068,0x998E80,0x33795A,0xD7E8E9,0xA9AE90,0x438DAD,0xBE9568,0xD8D9CF,0xC7B45D,0x68A98B,0xBF995F};
        static readonly Vector3[] corners=new Vector3[6];
        static Relief() { for(int i=0;i<6;i++) corners[i]=Dir((i-.5f)*Mathf.PI/3); }
        public static Vector3 Dir(float rad) => new Vector3(Mathf.Cos(rad),0,Mathf.Sin(rad));
        readonly Model m=new Model(0);
        readonly HexWorld earth;
        uint seed;
        float Rnd() { seed=1664525*seed+1013904223; return (seed>>8)*(1f/16777216); }
        static int Shade(int c,float t)
        {
            int Scale(int n) => Mathf.Min(255,(int)((n&255)*t));
            return Scale(c>>16)*65536+Scale(c>>8)*256+Scale(c);
        }
        public Relief(HexWorld data) { earth=data; }
        public static Vector3 Position(HexWorld e,int i) => new Vector3(Span*(i%e.Width+.25f+.5f*(i/e.Width%2)-e.Width*.5f),e.Land(i)?Ground:0,1.5f*(i/e.Width+.5f-e.Height*.5f));
        public Texture2D Raster()
        {
            int w=earth.Width,h=earth.Height;
            var texture=new Texture2D(w,h,TextureFormat.RGBA32,true,true){name="Earth | Hypsometry",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
            var pixels=texture.GetRawTextureData<Color32>();
            for(int i=0;i<earth.Count;i++)
            {
                int biome=earth.Terrain(i),height=earth.Elevation(i);
                int west=i%w==0?i:i-1,east=(i+1)%w==0?i:i+1;
                int north=i+w>=earth.Count?i:i+w,south=i<w?i:i-w;
                float slope=(earth.Elevation(east)-earth.Elevation(west)+earth.Elevation(south)-earth.Elevation(north))*.00032f;
                bool land=earth.Land(i);
                float light=land?1+.11f*Mathf.Clamp01(height/2800f)+Mathf.Clamp(slope,-.36f,.24f):1-.28f*Mathf.Clamp01(-height/6400f)+Mathf.Clamp(slope,-.08f,.08f);
                int c=Shade(colors[biome],light);
                pixels[i]=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(earth.River(i)+(land?0:128)));
            }
            texture.Apply(true,true);
            return texture;
        }
        public Mesh Patch(int x,int z,int step)
        {
            for(int y=z;y<Mathf.Min(z+step,earth.Height);y++) for(int a=x;a<Mathf.Min(x+step,earth.Width);a++) Tile(earth.Index(a,y));
            return m.Finish("Earth | "+x+" : "+z);
        }
        void Tile(int i)
        {
            seed=(uint)(i*3874301+883); Rnd();
            var p=Position(earth,i);
            int biome=earth.Terrain(i),site=earth.Site(i),river=earth.River(i);
            bool land=earth.Land(i);
            int color=Shade(colors[biome],land?.91f+.16f*Rnd():.98f+.04f*Rnd());
            int shore=0;
            for(int k=0;k<6;k++) if(earth.Land(earth.Adjacent(i,k))!=land) shore|=1<<k;
            Vector4 uv=new Vector4(p.x,p.z,shore,land?-1:-2);
            for(int k=0;k<6;k++)
            {
                Vector3 a=corners[k],b=corners[(k+1)%6];
                m.Facet(p,p+b,p+a,color,uv);
                if(!land || (shore&(1<<k))==0) continue;
                for(int j=0;j<5;j++)
                {
                    Vector3 l=p+Vector3.Lerp(a,b,j*.2f),r=p+Vector3.Lerp(a,b,(j+1)*.2f),h=Vector3.down*.23f;
                    int rock=Shade(biome==8?0xB5D9DF:0x8F7458,.78f+.4f*Rnd());
                    m.Facet(l,r,l+h,rock); m.Facet(l+h,r,r+h,rock);
                }
            }
            if(!land) return;
            if(river!=0)
            {
                for(int k=0;k<6;k++) if((river&(1<<k))!=0)
                {
                    Vector3 end=(corners[k]+corners[(k+1)%6])*.5f,perp=Vector3.Cross(end,Vector3.up).normalized;
                    var last=p+Vector3.up*.008f;
                    float bend=(Rnd()-.5f)*.23f;
                    for(int s=1;s<=7;s++)
                    {
                        float t=s/7f;
                        Vector3 v=p+end*t+perp*(Mathf.Sin(t*Mathf.PI)*bend+.032f*Mathf.Sin(t*6.283185f))+Vector3.up*.008f;
                        Strip(last,v,perp*.063f,0x64855D); Strip(last+Vector3.up*.003f,v+Vector3.up*.003f,perp*.041f,0x4EABBB); last=v;
                    }
                    if((shore&(1<<k))!=0) Strip(last,last+Vector3.down*.22f+end*.037f,perp*.046f,0xA3DAD9);
                }
            }
            if(site!=0) Landmark(p,site);
            if(site==0 && (biome==5 || biome==6 || biome==11 || biome==12))
            {
                float altitude=Mathf.Clamp01(earth.Elevation(i)/5600f);
                float h=(biome==12?1.04f:biome==6?.72f:biome==11?.36f:.29f)+altitude*.48f+Rnd()*.21f;
                var axis=Dir(Rnd()*6.28f);
                Peak(p+axis*.085f,h,.65f,biome==12 || altitude>.68f);
                Peak(p-axis*.497f,h*.64f,.411f,biome==9);
                Peak(p+axis*.57f,h*.52f,.32f,false);
            }
            if(biome==4 && site==0) for(int n=0;n<4;n++) Peak(p+Dir(n*1.56f)*.49f,.09f+Rnd()*.09f,.31f,false,true);
            int count=biome==3?17:biome==7?21:biome==14?11:biome==2 || biome==5?7:5;
            for(int n=0;n<count;n++)
            {
                float d=.12f+.67f*Mathf.Sqrt(Rnd());
                if(site!=0 && d<.62f) continue;
                Vector3 delta=Dir(n*2.4f+Rnd()*.49f)*d;
                bool wet=false;
                if(river!=0) for(int k=0;k<6;k++) if((river&(1<<k))!=0 && Vector3.Dot(delta,Dir(k*Mathf.PI/3))>0 && Mathf.Abs(Vector3.Dot(delta,Dir((k+1.5f)*Mathf.PI/3)))<.14f) wet=true;
                if(wet) continue;
                if(biome==9 || biome==6 || biome==4 || biome==8 || biome==12 || Rnd()<.2f) Stone(p+delta,.027f+Rnd()*.094f,biome==8?0xBFD9E5:biome==4?0xA47749:0x777862);
                else if(biome==7 || biome==13 || biome==14 || biome==15)
                {
                    float h=biome==7?.36f:biome==13?.23f:.08f;
                    h*=.7f+Rnd()*.8f;
                    Stone(p+delta,h*.21f,0x815D40);
                    Stone(p+delta+Vector3.up*h*.18f,h*.58f,biome==7?0x28735A:biome==14?0x64A167:0x93904B);
                }
                else Pine(p+delta,(biome==3?.28f:.15f)+Rnd()*.211f,biome==11 || biome==2 && Rnd()<.42f);
            }
        }
        void Strip(Vector3 a,Vector3 b,Vector3 span,int c)
        {
            m.Facet(a-span,a+span,b+span,c); m.Facet(b+span,b-span,a-span,c);
        }
        readonly Vector3[] rings=new Vector3[60];
        void Peak(Vector3 p,float height,float size,bool snow,bool dune=false)
        {
            const int n=12;
            Vector3 top=Dir(Rnd()*6.28f)*size*.39f;
            float angle=Rnd()*6.28f;
            for(int j=0;j<n;j++)
            {
                var arm=Dir(angle+6.283185f*j/n)*size*(j%2==0?1:.67f);
                for(int k=0;k<=4;k++)
                {
                    float h=k==0?0:k==4?1:k*.236f+.16f*(Rnd()-.5f);
                    rings[k*n+j]=p+Vector3.up*(height*h-.016f)+top*h+arm*(1-h)*(k==0?1:.76f+Rnd()*.47f);
                }
            }
            for(int k=0;k<4;k++) for(int j=0;j<n;j++)
            {
                int a=k*n+j,b=k*n+(j+1)%n;
                int c=dune?0xE2BA7B:snow && (k==3 || k==2 && j%3==0)?0xF1F5EE:k==0?0x878569:k==1?0x766F65:0x9B9283;
                m.Facet(rings[a],rings[a+n],rings[b],Shade(c,.91f+Rnd()*.19f));
                if(k<3) m.Facet(rings[b],rings[a+n],rings[b+n],snow && k==2?0xDAE6E7:c);
            }
        }
        void Stone(Vector3 p,float r,int color)
        {
            p.y-=.009f;
            for(int i=0;i<5;i++) m.Facet(p+Dir(i*1.25664f)*r,p+Vector3.up*r*1.21f,p+Dir((i+1)*1.25664f)*r,color);
        }
        void Pine(Vector3 p,float h,bool dry)
        {
            int c=dry?(Rnd()>.55f?0xC28A38:0xCAD05C):Rnd()>.5f?0x286A51:0x426F3D;
            float angle=Rnd()*4;
            for(int k=0;k<3;k++)
            {
                var basePoint=p+Vector3.up*h*(k==0?0:k==1?.14f:.41f);
                var apex=p+Vector3.up*h*(k==0?.51f:k==1?.78f:1);
                float r=h*(k==0?.059f:k==1?.33f:.254f);
                int tint=k==0?0x593C2A:k==1?c:Shade(c,1.22f);
                for(int j=0;j<5;j++) m.Facet(basePoint+Dir(angle+j*1.25664f)*r,apex,basePoint+Dir(angle+(j+1)*1.25664f)*r,tint);
                angle+=.47f;
            }
        }
        void Landmark(Vector3 p,int id)
        {
            float x=p.x,z=-p.z,y=p.y+.019f;
            void BoxAt(int c,float u,float h,float v,float w,float a,float d,float turn=0) => m.Box(c,x+u,y+h,z+v,w,a,d,turn,bevel:0);
            void Mast(float u,float v,float height)
            {
                for(int a=-1;a<=1;a+=2)
                {
                    m.Rod(0x995138,x+u+a*.126f,y,z+v,x+u,y+height,z+v,.019f,6);
                    m.Rod(Trim,x+u,y,z+v+a*.135f,x+u,y+height,z+v,.016f,5);
                }
                for(int n=1;n<5;n++) BoxAt(n%2==0?0xE77A3A:Bone,u,height*n*.194f,v,.312f-.051f*n,.039f,.14f);
                m.Can(0xFFB652,x+u,y+height,z+v,.024f,.07f,6);
            }
            BoxAt(0x827B66,0,0,0,.83f,.057f,.748f);
            if(id==1)
            {
                BoxAt(Iron,0,.124f,0,.73f,.24f,.56f);
                BoxAt(0xD5BE8D,0,.267f,0,.76f,.065f,.62f);
                BoxAt(Gold,0,.131f,.302f,.28f,.235f,.084f);
                BoxAt(Black,0,.118f,.354f,.21f,.196f,.024f);
                for(int n=0;n<4;n++) BoxAt(0xD9D0B4,0,.015f+n*.017f,.535f-.047f*n,.314f,.03f,.056f);
                Mast(-.31f,-.22f,.875f);
                for(int k=0;k<4;k++) BoxAt(0x306885,.122f,.317f,-.164f+.11f*k,.378f,.028f,.092f);
            }
            if(id==2)
            {
                for(int n=0;n<9;n++)
                {
                    float u=(n%3-1)*.293f,v=(n/3-1)*.31f,h=.132f+.49f*Rnd();
                    BoxAt(0x938D7C,u,h*.5f,v,.205f,h,.198f);
                    BoxAt(0x4E5250,u,h+.007f,v,.173f,.018f,.162f);
                    BoxAt(0xA49A82,u-.089f,h+.053f,v,.023f,.121f,.196f);
                    for(float f=.095f;f<h-.034f;f+=.103f) BoxAt(Iron,u,f,v+.101f,.164f,.033f,.013f);
                }
            }
            if(id==3)
            {
                Mast(-.1f,0,1.24f);
                BoxAt(Olive,.233f,.125f,.126f,.246f,.215f,.445f);
                for(int j=0;j<3;j++) BoxAt(Bone,-.1f,.627f+j*.185f,0,.579f-j*.084f,.027f,.04f);
            }
            if(id==4 || id==5)
            {
                for(int n=0;n<6;n++)
                {
                    float u=(n%3-1)*.27f,v=n/3*.336f-.119f;
                    BoxAt(n%2==0?0xB95C33:0x5E838D,u,.105f,v,.22f,.15f,.281f);
                    for(int j=0;j<4;j++) BoxAt(0xCFB792,u,.19f,v-.105f+.07f*j,.218f,.017f,.022f);
                }
                if(id==5)
                {
                    BoxAt(Gold,-.233f,.35f,-.304f,.079f,.674f,.076f);
                    BoxAt(Gold,.018f,.689f,-.304f,.88f,.063f,.092f);
                    BoxAt(Iron,.347f,.524f,-.304f,.015f,.331f,.016f);
                }
            }
        }
    }
}
