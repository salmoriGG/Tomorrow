using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static partial class Mechanisms
    {
        static void Valve(Model m,Facility f)
        {
            bool water=f==Facility.Water,oil=f==Facility.Fuel;
            float r=water?.731f:oil?.549f:.683f;
            if(water)
            {
                for(int j=-1;j<=1;j+=2)
                {
                    float bandZ=j*.746f;
                    m.Hoop(alloy,0,.822f,bandZ-.041f,.753f,.015f,0,56);
                    m.Hoop(alloy,0,.822f,bandZ+.041f,.753f,.015f,0,56);
                    for(int k=-1;k<=1;k+=2)
                    {
                        m.Box(Iron,.658f*k,.306f,bandZ,.153f,.266f,.174f,0,k*24);
                        m.Stud(alloy,.742f*k,.222f,bandZ,.042f,1,.029f);
                    }
                }
                m.Hoop(clamp,0,.822f,1.071f,.671f,.028f,0,64);
                m.Hoop(clamp,0,.822f,-1.071f,.671f,.028f,0,64);
                m.Hoop(Trim,0,1.606f,-.411f,.243f,.015f,1,40);
                m.Rod(Trim,-.406f,.423f,1.106f,-.406f,1.123f,1.106f,.026f);
                m.Rod(teal,-.406f,.457f,1.128f,-.406f,.898f,1.128f,.016f);
                for(int j=0;j<10;j++)
                {
                    float a=j*.6283185f;
                    m.Stud(alloy,.624f*Mathf.Cos(a),.822f+.624f*Mathf.Sin(a),1.079f,.022f);
                }
                Gauge(m,.224f,1.217f,1.123f,.124f,1.21f);
                m.Hoop(brass,0,.367f,1.209f,.082f,.012f);
                return;
            }
            for(int j=0;j<3;j++) m.Hoop(clamp,0,.074f+j*.729f,0,r+.022f,.017f,1,52);
            for(int j=0;j<12;j++)
            {
                float a=j*Mathf.PI/6;
                m.Stud(alloy,.8f*r*Mathf.Cos(a),1.619f,.8f*r*Mathf.Sin(a),.018f,1,.014f);
            }
            m.Hoop(Iron,-.216f,1.661f,.114f,.064f,.013f,1);
            m.Can(Iron,-.218f,1.594f,-.2f,.056f,.186f);
            Gauge(m,-.218f,1.824f,-.161f,.102f,oil?.52f:2.36f);
            m.Can(brass,.204f,1.734f,0,.029f,.117f);
            m.Hoop(oil?red:teal,.204f,1.852f,0,.145f,.019f,1,36);
            for(int j=0;j<3;j++) m.Box(clamp,.204f,1.852f,0,.286f,.026f,.022f,j*60);
            m.Stud(alloy,.204f,1.864f,0,.031f,1,.024f);
            float x=oil?-.419f:.507f,z=oil?.399f:.498f;
            m.Can(Trim,x,.186f,z,.033f,1.177f);
            for(int j=0;j<3;j++) m.Can(Black,x,.214f+.492f*j,z,.053f,.079f);
            m.Flex(brass,.021f,new Vector3(x,1.361f,z),new Vector3(x,1.739f,z),new Vector3(x*.6f,1.697f,z*.51f),new Vector3(x*.6f,1.598f,z*.51f));
        }
        static void Racking(Model m,bool cart)
        {
            float w=cart?1.094f:.928f,d=cart?.642f:2.257f;
            for(int a=-1;a<=1;a+=2) for(int b=-1;b<=1;b+=2)
            {
                float x=a*w,z=b*d;
                m.Box(clamp,x+.056f*a,cart?.803f:1.406f,z,.017f,cart?1.233f:2.724f,.13f,bevel:0);
                if(cart)
                {
                    m.Stud(clamp,x+.062f*a,.119f,z,.061f,a>0?2:3,.028f);
                    m.Stud(brass,x+.089f*a,.119f,z,.026f,a>0?2:3,.017f);
                    m.Box(Steel,x,.201f,z+.126f*b,.138f,.029f,.153f);
                    m.Box(teal,x,.202f,z+.186f*b,.123f,.044f,.049f);
                }
                else
                {
                    m.Box(Gold,x,.218f,z,.151f,.259f,.163f,bevel:.018f);
                    for(int j=0;j<2;j++) m.Box(Black,x,.168f+j*.082f,z,.155f,.027f,.166f);
                    for(int k=0;k<16;k++) m.Box(darkSteel,x+.068f*a,.316f+k*.154f,z,.007f,.049f,.032f);
                    m.Stud(Trim,x+.079f*a,.084f,z+b*.071f,.024f,1,.02f);
                    m.Box(blackPanel,x,2.817f,z,.134f,.028f,.13f);
                }
            }
            for(int j=0;j<(cart?3:4);j++)
            {
                float y=cart?.254f+j*.594f:.139f+j*.803f;
                for(int k=0;k<(cart?3:6);k++) m.Box(darkSteel,0,y-.063f,-d+.156f+k*(2*d-.312f)/(cart?2:5),w*2,.059f,.084f,bevel:0);
                for(int a=-1;a<=1;a+=2)
                {
                    m.Box(clamp,0,y,d*a,w*2,.117f,.036f,bevel:.007f);
                    m.Box(Iron,0,y+.043f,d*a,w*2,.024f,.05f,bevel:0);
                    for(int k=-1;k<=1;k+=2)
                    {
                        m.Box(clamp,w*a,y,d*k,.138f,.182f,.14f,bevel:.008f);
                        m.Stud(Trim,w*a+.069f*a,y,d*k,.027f,a>0?2:3,.012f);
                    }
                }
                m.Box(Black,-.611f,y,d+.037f,.329f,.092f,.024f);
                for(int k=0;k<=j;k++) m.Box(Gold,-.713f+k*.067f,y,d+.053f,.042f,.056f,.012f);
            }
            if(!cart) return;
            for(int k=-1;k<=1;k+=2) m.Box(clamp,.838f*k,1.549f,.644f,.052f,.178f,.069f);
            m.Rod(Rubber,-.848f,1.627f,.644f,.848f,1.627f,.644f,.049f);
        }
        static void Motor(Model m)
        {
            for(int j=0;j<4;j++) m.Hoop(clamp,-.253f,.563f,.641f,.091f+.047f*j,.008f,0,40);
            for(int k=0;k<8;k++)
            {
                float a=k*Mathf.PI/4,x=-.253f+.263f*Mathf.Cos(a),y=.563f+.263f*Mathf.Sin(a);
                m.Rod(blackPanel,-.253f,.563f,.645f,x,y,.645f,.009f);
                m.Stud(alloy,x,y,.645f,.022f);
            }
            m.Hoop(Black,-.253f,.563f,.631f,.272f,.019f,0,48);
            m.Stud(brass,-.253f,.563f,.647f,.046f,0,.021f);
            for(int j=0;j<3;j++)
            {
                float x=.216f+j*.153f;
                m.Hoop(clamp,x,.497f,.612f,.046f,.008f);
                m.Stud(Rubber,x,.497f,.612f,.027f,0,.012f);
            }
            Gauge(m,.214f,.741f,.596f,.089f,1.039f);
            for(int n=0;n<6;n++)
            {
                float z=-.449f+n*.117f;
                m.Box(Black,.682f,.607f,z,.049f,.437f,.061f,bevel:.008f);
                m.Box(alloy,.714f,.613f,z,.019f,.384f,.032f,bevel:.006f);
            }
            for(int j=0;j<2;j++)
            {
                var a=new Vector3(.514f,.73f,-.264f+j*.217f);
                m.Flex(j==0?brass:Rubber,.017f,a,new Vector3(.887f,.995f,a.z),new Vector3(.688f,.248f,.418f),new Vector3(.476f,.432f,.431f));
            }
            m.Rod(darkSteel,-.598f,.697f,-.37f,-.598f,.697f,.319f,.092f);
            for(int i=0;i<5;i++) m.Rod(clamp,-.598f,.697f,-.29f+.129f*i,-.598f,.697f,-.269f+.129f*i,.103f);
            m.Rod(clamp,-.596f,.692f,-.392f,-.596f,.56f,-.639f,.051f);
            m.Hoop(Iron,-.596f,.56f,-.64f,.052f,.009f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Rod(Rubber,-.478f,1.19f,.671f*s,.478f,1.19f,.671f*s,.056f);
                for(int k=-3;k<=3;k++) m.Box(Black,k*.107f,1.191f,.671f*s,.012f,.112f,.112f,bevel:.005f);
                for(int a=-1;a<=1;a+=2)
                {
                    m.Box(clamp,a*.668f,.238f,s*.624f,.122f,.103f,.139f);
                    m.Stud(alloy,a*.642f,.289f,s*.597f,.023f,1,.026f);
                }
            }
        }
        static void Sockets(Model m)
        {
            for(int i=0;i<8;i++)
            {
                float x=-.212f+i%4*.141f,y=.497f-i/4*.239f;
                for(int j=0;j<5;j++) m.Box(brass,x-.026f+j*.013f,y-.013f,.367f,.005f,.019f,.01f);
                m.Box(Rubber,x,y+.034f,.36f,.037f,.012f,.018f);
                m.Box(i%3==1?Gold:teal,x,y+.056f,.34f,.026f,.011f,.015f);
            }
            for(int a=-1;a<=1;a+=2)
            {
                for(int j=0;j<9;j++) m.Box(darkSteel,.348f*a,.231f+.044f*j,0,.018f,.024f,.409f);
                for(int b=-1;b<=1;b+=2) m.Stud(Trim,a*.321f,.791f,b*.263f,.027f,1);
            }
        }
        static void Housing(Model m,bool wall)
        {
            float z=wall?.431f:.216f,y=wall?2.82f:2.243f;
            for(int a=-1;a<=1;a+=2)
            {
                for(int b=-1;b<=1;b+=2) m.Stud(alloy,.317f*a,y+.169f*b,z-.036f,.014f,0,.017f);
                m.Box(clamp,.336f*a,y,z-.017f,.035f,.377f,.064f);
                if(wall) continue;
                m.Rod(Black,.347f*a,y,0,.397f*a,y,0,.069f);
                m.Stud(brass,.397f*a,y,0,.041f,a>0?2:3,.012f);
                m.Box(clamp,.373f*a,y-.193f,0,.039f,.387f,.06f);
            }
            if(wall)
            {
                for(int k=0;k<8;k++) m.Box(darkSteel,-.266f+k*.076f,2.56f,.204f,.034f,.121f,.177f);
                m.Hoop(Trim,0,2.411f,.108f,.058f,.009f,1,22);
                return;
            }
            m.Box(Steel,0,1.852f,0,.771f,.058f,.078f);
            m.Flex(Rubber,.013f,new Vector3(-.171f,2.115f,-.102f),new Vector3(-.407f,1.331f,-.292f),new Vector3(-.018f,1.74f,-.119f),new Vector3(-.031f,.763f,-.064f));
            for(int i=-2;i<=2;i++) m.Rod(clamp,.108f*i,y-.163f,z,.108f*i,y+.164f,z,.007f);
            for(int i=0;i<6;i++) m.Stud(clamp,.279f*Mathf.Cos(i*Mathf.PI/3),.116f,.279f*Mathf.Sin(i*Mathf.PI/3),.032f,1,.023f);
            for(int j=0;j<3;j++) m.Can(Black,0,.269f+.066f*j,0,.107f,.024f);
        }
    }
}
