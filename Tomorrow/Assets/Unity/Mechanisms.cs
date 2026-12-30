using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static partial class Mechanisms
    {
        static readonly int alloy=FinishAs(0xB2B6AA,Chrome),clamp=FinishAs(0x687178,Plate),red=FinishAs(0xB14125,Paint),teal=FinishAs(0x43827D,Paint),brass=FinishAs(0xB69059,Plate),canvas=FinishAs(0xB6A787,Cloth),glass=FinishAs(0x446669,Plastic);
        public static void Assemble(Model m,Facility kind)
        {
            switch(kind)
            {
                case Facility.Bench: Tools(m); break;
                case Facility.Exchange: case Facility.Intel: case Facility.Trade: Computer(m,kind); break;
                case Facility.Network: Patchbay(m); break;
                case Facility.Lab: case Facility.Medical: Instruments(m,kind==Facility.Medical); break;
                case Facility.Sofa: case Facility.Bed: case Facility.Table: Living(m,kind); break;
                case Facility.Washroom: Plumbing(m); break;
                case Facility.Fuel: case Facility.Tank: case Facility.Water: Valve(m,kind); break;
                case Facility.Cart: case Facility.Rack: Racking(m,kind==Facility.Cart); break;
                case Facility.Generator: Motor(m); break;
                case Facility.Hub: Sockets(m); break;
                case Facility.Light: case Facility.Sconce: Housing(m,kind==Facility.Sconce); break;
            }
        }
        static void Gauge(Model m,float x,float y,float z,float r,float angle)
        {
            m.Rod(Black,x,y,z-r*.63f,x,y,z,r*1.1f);
            m.Rod(Bone,x,y,z,x,y,z+.005f,r);
            m.Hoop(alloy,x,y,z+.006f,r,.084f*r);
            for(int j=0;j<=14;j++)
            {
                float t=3.7f-j*.299f;
                m.Box(j<2 || j>12?red:Black,x+.791f*r*Mathf.Cos(t),y+.791f*r*Mathf.Sin(t),z+.01f,(j%2==0?.225f:.124f)*r,.052f*r,.003f,0,t*Mathf.Rad2Deg);
            }
            m.Box(red,x+.271f*r*Mathf.Cos(angle),y+.271f*r*Mathf.Sin(angle),z+.014f,r*.96f,.058f*r,.004f,0,angle*Mathf.Rad2Deg);
            m.Stud(Iron,x,y,z+.016f,.119f*r,0,.005f);
        }
        static void Tools(Model m)
        {
            for(int k=0;k<26;k++) for(int j=0;j<10;j++)
            {
                if(k>15 && k<25 && j>=4 && j<=7) continue;
                m.Box(Rubber,-1.085f+k*.086f,1.072f+j*.091f,-1.413f,.019f,.019f,.009f,bevel:0);
            }
            m.Box(Iron,0,2.026f,-1.41f,2.405f,.088f,.274f);
            for(int a=-1;a<=1;a+=2)
            {
                m.Box(Steel,a*1.135f,1.524f,-1.386f,.064f,1.01f,.09f);
                for(int k=0;k<5;k++) m.Stud(alloy,a*1.135f,1.113f+.204f*k,-1.338f,.015f);
            }
            for(int j=0;j<8;j++)
            {
                float x=-.995f+j*.144f;
                m.Hoop(alloy,x,1.823f,-1.265f,.036f,.009f);
                m.Rod(Iron,x,1.836f,-1.435f,x,1.836f,-1.223f,.012f);
                m.Box(alloy,x,1.669f,-1.267f,.029f,.265f,.018f,bevel:.005f);
                m.Hoop(Trim,x,1.512f,-1.267f,.033f,.013f,0,19,-48,263);
                m.Box(Iron,x,1.689f,-1.256f,.009f,.139f,.005f);
            }
            for(int k=0;k<4;k++)
            {
                float x=.353f+k*.205f;
                m.Box(k%2==0?teal:red,x,1.235f,-1.246f,.17f,.132f,.248f,bevel:.012f);
                m.Box(Black,x,1.302f,-1.246f,.142f,.009f,.205f);
                m.Box(Bone,x,1.25f,-1.119f,.093f,.036f,.006f);
                for(int j=0;j<4;j++) m.Stud(alloy,x-.047f+.033f*j,1.307f,-1.223f+j%2*.052f,.017f,1,.026f);
            }
            m.Box(Steel,.812f,1.015f,.329f,.562f,.054f,.383f);
            for(int j=0;j<7;j++)
            {
                float x=.608f+j*.067f;
                m.Can(j<4?Iron:brass,x,1.035f,.243f,.027f,.082f);
                m.Can(alloy,x,1.106f,.243f,.009f,.085f+j*.012f);
                m.Rod(Trim,x,1.106f,.349f,x,1.16f,.428f,.019f);
            }
            for(int i=0;i<3;i++)
            {
                float x=-.971f+.147f*i;
                m.Can(i==0?teal:i==1?red:brass,x,.987f,1.267f,.062f,.194f);
                m.Can(clamp,x,1.176f,1.267f,.064f,.017f);
                m.Can(Black,x,1.192f,1.267f,.022f,.039f);
            }
        }
        static void Computer(Model m,Facility f)
        {
            bool secure=f==Facility.Exchange;
            float x=secure?.441f:.822f,y=secure?.92f:.954f,z=secure?-.146f:-.713f;
            m.Box(Black,x,y+.711f,z,.331f,.017f,.574f,bevel:.006f);
            for(int n=0;n<2;n++)
            {
                float at=z-.141f+n*.274f;
                m.Can(Iron,x,y+.72f,at,.127f,.009f);
                for(int j=0;j<8;j++) m.Box(clamp,x,y+.73f,at,.225f,.005f,.021f,j*22.5f);
                m.Can(Black,x,y+.733f,at,.041f,.007f);
                m.Hoop(Trim,x,y+.733f,at,.123f,.008f,1);
            }
            for(int n=0;n<8;n++) m.Box(Black,x+.199f,y+.188f+n*.038f,z-.071f,.009f,.015f,.36f);
            for(int k=0;k<4;k++)
            {
                m.Box(Rubber,x-.086f+k*.057f,y+.427f,z+.353f,.044f,.024f,.036f);
                m.Box(k==3?teal:clamp,x-.086f+k*.057f,y+.429f,z+.374f,.027f,.009f,.008f);
            }
            m.Hoop(Trim,x+.12f,y+.49f,z+.351f,.022f,.006f);
            if(secure)
            {
                m.Box(blackPanel,-.535f,1.015f,.33f,.229f,.167f,.359f);
                for(int i=0;i<12;i++) m.Box(i==11?red:clamp,-.6f+i%3*.064f,1.112f,.251f+i/3*.058f,.054f,.023f,.045f,bevel:.006f);
                m.Box(glass,-.535f,1.105f,.195f,.16f,.009f,.05f);
                return;
            }
            for(int a=-1;a<=1;a+=2)
            {
                m.Rod(Iron,a*.394f,.443f,.701f,a*.394f,.821f,.896f,.028f);
                m.Box(Rubber,a*.394f,.821f,.758f,.096f,.073f,.527f,bevel:.031f);
            }
            if(f==Facility.Intel)
            {
                for(int k=0;k<29;k++) m.Box(k==17?red:Iron,-.943f+.018f*k,1.249f,-.928f,.004f,k%5==0?.067f:.032f,.009f);
                for(int j=0;j<5;j++)
                {
                    float a=-.92f+j*.119f;
                    m.Hoop(alloy,a,1.087f,-.859f,.043f,.006f);
                    m.Box(Bone,a,1.109f,-.844f,.006f,.024f,.006f,0,j*21-28);
                }
                m.Box(Rubber,-.842f,1.447f,-1.233f,.183f,.082f,.298f);
                for(int j=0;j<6;j++) m.Box(clamp,-.842f,1.489f,-1.32f+.028f*j,.147f,.009f,.011f);
                m.Flex(Rubber,.013f,new Vector3(-.83f,1.45f,-1.09f),new Vector3(-.74f,1.51f,-.566f),new Vector3(-1.208f,1.105f,-.638f),new Vector3(-1.063f,1.199f,-1.09f));
            }
            else
            {
                m.Box(Black,-.791f,1.23f,-1.348f,.47f,.027f,.432f);
                m.Box(Bone,-.791f,1.263f,-1.302f,.365f,.041f,.486f);
                for(int i=0;i<7;i++) m.Box(clamp,-.826f,1.286f,-1.464f+.036f*i,.218f+(i%3)*.035f,.003f,.006f);
                for(int i=0;i<3;i++) m.Box(i==2?brass:teal,-.91f+i*.128f,1.133f,-1.009f,.084f,.043f,.044f);
            }
        }
        static int blackPanel => FinishAs(0x293336,Plastic);
        static void Patchbay(Model m)
        {
            for(int side=-1;side<=1;side+=2) for(int row=0;row<2;row++)
            {
                float x=.542f*side,z=-2.542f+1.558f*row+.679f;
                for(int k=0;k<10;k++)
                {
                    float y=.263f+k*.226f;
                    for(int j=0;j<8;j++)
                    {
                        float u=x-.25f+j*.078f;
                        m.Box(k%3==0?clamp:Iron,u,y-.04f,z,.063f,.059f,.036f,bevel:0);
                        m.Box(Rubber,u,y-.042f,z+.019f,.045f,.038f,.007f);
                        m.Box((j+k)%5==0?Gold:teal,u,y+.004f,z+.014f,.025f,.01f,.01f);
                    }
                    for(int a=-1;a<=1;a+=2) m.Stud(alloy,x+.415f*a,y,z-.019f,.013f);
                    if(k%2!=0 || k>=9) continue;
                    for(int j=0;j<3;j++)
                    {
                        float u=x-.25f+j*.078f,v=x+.296f-j*.078f;
                        int wire=j==0?teal:j==1?Gold:0x366285;
                        m.Flex(wire,.011f,new Vector3(u,y-.042f,z+.013f),new Vector3(u,y-.277f,z+.279f),new Vector3(v,y-.25f+j*.113f,z+.286f),new Vector3(v,y+.185f,z+.018f));
                        m.Box(wire,u,y-.042f,z+.039f,.04f,.028f,.059f);
                    }
                }
                for(int k=0;k<2;k++)
                {
                    float u=x-.198f+k*.396f;
                    m.Can(Black,u,2.573f,z-.697f,.176f,.021f);
                    for(int j=0;j<9;j++) m.Box(clamp,u,2.596f,z-.697f,.296f,.014f,.023f,j*20);
                    m.Hoop(Trim,u,2.604f,z-.697f,.162f,.008f,1);
                }
            }
            for(int j=0;j<12;j++)
            {
                m.Box(0x658C7A,-.51f+.054f*(j%4),1.623f-.039f*j,1.505f,.276f+.108f*(j%3),.013f,.006f);
                m.Box(j%3==0?Gold:teal,.102f,1.623f-.039f*j,1.505f,.066f,.011f,.006f);
            }
        }
    }
}
