using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    sealed partial class Model
    {
        public void Ridge(int color,float z,float bottom,params float[] outline)
        {
            for(int i=2;i<outline.Length;i+=2)
            {
                float l=outline[i-2],r=outline[i];
                Face(V(l,outline[i-1],z),V(r,outline[i+1],z),V(r,bottom,z),V(l,bottom,z),FinishAs(color,Cloth));
            }
        }
        public void Produce(int color,float x,float y,float z,float rx,float ry,float rz,float tilt=0)
        {
            int n=detail<2?16:32,rows=n/2;
            var rot=Quaternion.Euler(0,0,tilt);
            var ink=Pigment(FinishAs(color,Plastic));
            for(int j=0;j<=rows;j++)
            {
                float a=Mathf.PI*((float)j/rows-.5f);
                for(int i=0;i<n;i++)
                {
                    float b=2*Mathf.PI*i/n;
                    float u=Mathf.Cos(a)*Mathf.Cos(b),v=Mathf.Sin(a),w=Mathf.Cos(a)*Mathf.Sin(b);
                    int k=vertices.Count,next=i==n-1?k-n+1:k+1;
                    Point(V(x,y,z)+rot*V(rx*u,ry*v,rz*w),rot*V(u/rx,v/ry,w/rz).normalized,ink,Vector4.zero);
                    if(j==0) continue;
                    if(j>1) Tri(k-n,next-n,next);
                    if(j<rows) Tri(k-n,next,k);
                }
            }
        }
    }

    static class MarketGoods
    {
        static int Paper(int color) => FinishAs(color,Model.Cloth);
        static void Disc(Model m,int color,float x,float y,float z,float radius,bool fine)
        {
            m.Rod(Paper(color),x,y,z-.001f,x,y,z,radius,fine?88:40);
        }
        public static void Mural(Model m,bool fine)
        {
            m.Box(Wood,0,.47f,.023f,1.58f,.94f,.046f,bevel:.008f);
            m.Box(Paper(0xE7BA86),0,.47f,.048f,1.518f,.878f,.008f);
            Disc(m,0xD95C37,.286f,.658f,.054f,.162f,fine);
            for(int i=0;i<5;i++) m.Box(Paper(0xF3D4A5),-.48f+.22f*i,.714f+.076f*Mathf.Sin(4*i),.055f,.148f+.031f*i,.008f,.001f);
            m.Ridge(0x9F6258,.057f,.04f,-.75f,.55f,-.58f,.67f,-.39f,.53f,-.32f,.55f,-.15f,.44f,.08f,.56f,.25f,.45f,.56f,.632f,.75f,.52f);
            m.Ridge(0x466C74,.059f,.04f,-.75f,.42f,-.6f,.46f,-.53f,.43f,-.28f,.65f,-.09f,.49f,.17f,.37f,.39f,.43f,.65f,.558f,.75f,.49f);
            m.Ridge(0xEED8AC,.061f,.548f,-.389f,.554f,-.28f,.65f,-.169f,.557f);
            m.Box(Paper(0x70A7A0),0,.196f,.062f,1.5f,.312f,.001f);
            for(int i=0;i<(fine?37:19);i++)
            {
                float t=(float)i/(fine?37:19);
                m.Box(Paper(i%3==0?0xEE9262:0xF7CE85),.27f+.037f*Mathf.Sin(i*12),.34f-.26f*t,.064f,.044f+.211f*t,.006f,.001f);
            }
            m.Ridge(0x214854,.066f,.04f,-.75f,.465f,-.59f,.389f,-.4f,.345f,-.18f,.236f,.18f,.102f,.48f,.198f,.75f,.346f);
            for(int i=0;i<(fine?41:23);i++)
            {
                float x=-.709f+i*(fine?.016f:.029f),y=.415f-(x+.709f)*.383f,h=.055f+.082f*Mathf.Abs(Mathf.Sin(i*7));
                m.Ridge(0x193B43,.068f,.045f,x-.03f,y,x,y+h,x+.03f,y);
            }
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(Black,s*.77f,.47f,.056f,.04f,.94f,.048f,bevel:.005f);
                m.Box(Black,0,.47f+s*.45f,.056f,1.5f,.04f,.048f,bevel:.005f);
                m.Box(Trim,s*.749f,.47f,.072f,.006f,.866f,.006f);
                m.Box(Trim,0,.47f+s*.429f,.072f,1.498f,.006f,.006f);
            }
        }
        public static void Poster(Model m,bool fine)
        {
            m.Box(Paper(0xF1D8AE),0,.455f,.003f,.62f,.91f,.006f);
            m.Box(Paper(0x182C48),0,.455f,.007f,.558f,.844f,.002f);
            int n=fine?102:53;
            for(int i=0;i<n;i++)
            {
                float x=.254f*Mathf.Sin(i*17.2f),y=.44f+.392f*Mathf.Sin(i*3.47f);
                float r=i%7==0?.008f:.003f;
                m.Box(Paper(0xF3DBAB),x,y,.009f,r,r,.001f,lean:45);
            }
            Disc(m,0x78BDB7,-.146f,.734f,.011f,.052f,fine);
            Disc(m,0xF59358,.027f,.49f,.013f,.177f,fine);
            for(int i=-3;i<=3;i++)
            {
                float dy=i*.041f;
                m.Box(Paper(i%2==0?0xDC644A:0xF1B573),.027f,.49f+dy,.014f,2*Mathf.Sqrt(.028f-dy*dy),.016f,.001f,lean:0);
            }
            m.Box(Paper(0x182C48),.021f,.463f,.016f,.508f,.049f,.001f,lean:21);
            m.Box(Paper(0xFCDA92),.021f,.463f,.018f,.508f,.028f,.001f,lean:21);
            m.Box(Paper(0xF46C4E),.021f,.463f,.02f,.508f,.007f,.001f,lean:21);
            m.Ridge(0x527783,.022f,.033f,-.279f,.273f,-.17f,.201f,-.131f,.213f,.043f,.128f,.232f,.254f,.279f,.239f);
            m.Ridge(0x223F55,.024f,.033f,-.279f,.177f,-.182f,.15f,-.072f,.088f,.152f,.164f,.279f,.222f);
            for(int s=-1;s<=1;s+=2) for(int t=-1;t<=1;t+=2)
                m.Stud(Trim,s*.285f,.455f+t*.427f,.006f,.01f,0,.004f);
        }
        public static void Neon(Model m,bool fine)
        {
            const int aqua=0x117DCE3,rose=0x1F34089;
            m.Box(Iron,0,.102f,.024f,1.56f,.204f,.048f,bevel:.02f);
            m.Box(Rubber,0,.102f,.049f,1.49f,.174f,.019f,bevel:.008f);
            for(int s=-1;s<=1;s+=2)
            {
                int ink=s==1?aqua:rose;
                float y=.102f+s*.045f;
                m.Rod(ink,-.65f,y,.083f,.65f,y,.083f,.016f);
                m.Hoop(ink,.65f*s,.102f,.083f,.045f,.016f,0,fine?48:22,s==1?-90:90,180);
                m.Box(Steel,.747f*s,.102f,.037f,.052f,.191f,.075f,bevel:.009f);
                for(int j=-1;j<=1;j+=2) m.Stud(Trim,.748f*s,.102f+j*.062f,.075f,.013f,0,.007f);
            }
            for(int i=-2;i<=2;i++)
            {
                m.Box(Black,i*.287f,.102f,.063f,.032f,.166f,.027f,bevel:.005f);
                if(fine) m.Stud(Copper,i*.287f,.102f,.077f,.009f,0,.006f);
            }
        }
        public static void Ingredients(Model m,bool fine)
        {
            m.Box(Wood,0,.007f,0,.26f,.014f,.186f,bevel:.004f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(0xB38A56,.123f*s,.041f,0,.014f,.068f,.184f,bevel:.003f);
                for(int j=0;j<2;j++) m.Box(0xC18E5D,0,.023f+.031f*j,.088f*s,.259f,.025f,.011f,bevel:.002f);
                if(fine) for(int t=-1;t<=1;t+=2) m.Stud(Iron,.119f*s,.055f,.094f*t,.003f,t==1?0:4,.001f);
            }
            for(int i=0;i<3;i++)
            {
                float x=-.077f+i*.069f,y=.061f+.005f*Mathf.Sin(i*4);
                m.Produce(i==1?0xF5A42B:0xDD4026,x,y,.044f,.035f,.032f,.036f);
                for(int j=-1;j<=1;j++) m.Produce(0x72913C,x+.01f*j,y+.032f,.044f,.009f,.004f,.006f,j*-26);
            }
            for(int i=0;i<7;i++)
            {
                float a=i*.9f;
                m.Produce(i%2==0?0x8DB74E:0x487E42,-.067f+.024f*Mathf.Sin(a),.082f,-.034f+.019f*Mathf.Cos(a),.026f,.06f,.021f,-38*Mathf.Sin(a));
            }
            for(int i=0;i<3;i++)
            {
                float z=-.065f+i*.026f;
                m.Rod(0xF17921,-.013f,.051f,z,.088f,.079f,z,.004f,10,.019f);
                m.Rod(0x67A13E,.087f,.079f,z,.112f,.102f,z,.006f,8,.009f);
            }
        }
        public static void Meal(Model m,bool fine)
        {
            int bowl=FinishAs(0x377C82,Enamel);
            m.Can(Iron,0,0,0,.078f,.009f);
            m.Rod(bowl,0,.008f,0,0,.075f,0,.08f,fine?40:16,.137f);
            m.Hoop(Bone,0,.076f,0,.135f,.006f,1,fine?40:18);
            m.Can(0xB03D1F,0,.076f,0,.128f,.003f);
            m.Produce(0xF0DEB2,-.049f,.08f,0,.068f,.045f,.082f);
            if(fine) for(int i=0;i<50;i++)
            {
                float a=i*2.4f,t=Mathf.Sqrt((i+.5f)/50);
                m.Produce(i%3==0?0xD6BA8A:0xFAEACA,-.049f+.064f*t*Mathf.Cos(a),.08f+.045f*Mathf.Sqrt(1-t*t),.079f*t*Mathf.Sin(a),.007f,.003f,.003f,i*61);
            }
            for(int i=-1;i<=1;i++)
            {
                float z=i*.047f;
                m.Box(0xBD5928,.053f,.092f,z,.084f,.032f,.043f,9*i,0,.012f);
                for(int j=-1;j<=1;j++) m.Box(0x68341B,.05f+j*.018f,.108f,z,.005f,.002f,.03f,16+9*i);
            }
            for(int i=0;i<12;i++)
            {
                float a=i*.524f;
                m.Produce(i%3==0?0xF9A92C:0x65A63E,.109f*Mathf.Cos(a),.085f,.109f*Mathf.Sin(a),.012f,.011f,.013f);
            }
            m.Produce(0x6EA943,.009f,.115f,.012f,.026f,.005f,.012f,-12);
            m.Produce(0x458843,.038f,.119f,.005f,.022f,.005f,.012f,24);
        }
    }
}
