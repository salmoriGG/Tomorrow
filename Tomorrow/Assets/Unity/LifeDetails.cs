using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static partial class Mechanisms
    {
        static void Instruments(Model m,bool medical)
        {
            for(int j=0;j<5;j++)
            {
                float x=.44f+j*.25f;
                m.Hoop(clamp,x,1.254f,-1.145f,.084f,.008f,1);
                m.Hoop(alloy,x,1.294f,-1.145f,.058f,.005f,1);
            }
            for(int a=-1;a<=1;a+=2)
            {
                for(int j=0;j<3;j++)
                {
                    m.Box(Black,a*1.47f,.197f+.224f*j,-.81f,.116f,.046f,.038f);
                    m.Box(Bone,a*1.47f,.197f+.224f*j,-.789f,.087f,.023f,.006f);
                }
                m.Box(clamp,-1.112f+a*.535f,2.176f,-1.48f,.108f,.051f,.382f);
            }
            if(medical)
            {
                for(int k=0;k<4;k++)
                {
                    float x=.05f+.207f*Mathf.Cos(k*Mathf.PI*.5f),z=-.18f+.207f*Mathf.Sin(k*Mathf.PI*.5f);
                    m.Rod(Trim,.05f,.13f,-.18f,x,.079f,z,.018f);
                    m.Rod(Rubber,x-.019f,.047f,z,x+.019f,.047f,z,.045f);
                }
                m.Hoop(Trim,.221f,2.042f,-.18f,.039f,.009f);
                m.Can(teal,.221f,1.502f,-.18f,.033f,.065f);
                m.Can(glass,.221f,1.403f,-.18f,.025f,.101f);
                m.Box(Bone,.223f,1.79f,-.109f,.158f,.185f,.013f);
                m.Box(red,.223f,1.809f,-.099f,.096f,.021f,.009f);
                m.Box(red,.223f,1.809f,-.098f,.021f,.096f,.009f);
                m.Flex(0x9BBCAB,.007f,new Vector3(.221f,1.408f,-.18f),new Vector3(.313f,.311f,.41f),new Vector3(-.223f,.447f,.636f),new Vector3(-.163f,.815f,.83f));
                m.Box(clamp,-.197f,.794f,.835f,.065f,.081f,.088f);
                for(int sign=-1;sign<=1;sign+=2)
                {
                    float x=-.89f+sign*.655f;
                    for(int k=0;k<6;k++) m.Can(alloy,x,.414f,.089f+k*.24f,.018f,.418f);
                    m.Rod(alloy,x,.831f,.055f,x,.831f,1.337f,.029f);
                    m.Rod(teal,x,.83f,.409f,x,.83f,1.022f,.037f);
                }
                m.Box(blackPanel,.062f,1.276f,-1.314f,.743f,.509f,.313f,bevel:.046f);
                m.Box(0x203C36,.021f,1.29f,-1.147f,.559f,.356f,.035f);
                for(int i=0;i<4;i++) m.Stud(i==0?red:Trim,.359f,1.139f+.087f*i,-1.152f,.025f,0,.021f);
                for(int i=0;i<24;i++)
                {
                    float Pulse(int k) => k%12==4?.096f:k%12==5?-.053f:k%12==9?.025f:0;
                    m.Rod(teal,-.229f+.021f*i,1.284f+Pulse(i),-1.125f,-.208f+.021f*i,1.284f+Pulse(i+1),-1.125f,.005f);
                }
                for(int k=0;k<4;k++)
                {
                    m.Box(0x687975,1.541f,.332f+k*.49f,1.582f,.693f,.418f,.044f);
                    m.Box(Trim,1.537f,.441f+k*.49f,1.635f,.332f,.051f,.092f);
                    m.Box(Bone,1.537f,.296f+k*.49f,1.607f,.216f,.109f,.014f);
                }
                return;
            }
            Gauge(m,.811f,1.248f,1.301f,.125f,.85f);
            for(int k=0;k<8;k++) m.Box(Iron,1.115f,1.103f+k*.041f,1.279f,.192f,.016f,.019f);
            m.Hoop(blackPanel,.804f,1.675f,.832f,.287f,.021f,1,48);
            m.Box(blackPanel,.804f,1.715f,.832f,.272f,.058f,.076f);
            for(int k=0;k<2;k++) m.Box(brass,-.073f,1.045f+k*.139f,-1.216f,.722f,.027f,.225f);
            for(int j=0;j<8;j++)
            {
                float x=-.365f+j*.084f;
                m.Can(0x83A7AB,x,1.06f,-1.217f,.031f,.306f);
                m.Can(j%3==0?red:teal,x,1.366f,-1.217f,.036f,.036f);
                m.Hoop(Trim,x,1.328f,-1.217f,.031f,.005f,1,18);
            }
        }
        static void Living(Model m,Facility kind)
        {
            if(kind==Facility.Sofa)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=0;j<16;j++) m.Stud(brass,-.609f+.075f*j,.841f,s*1.198f,.013f,s>0?0:4,.007f);
                    m.Flex(canvas,.007f,new Vector3(-.645f,.976f,1.119f*s),new Vector3(-.544f,.989f,1.119f*s),new Vector3(.491f,.978f,1.119f*s),new Vector3(.61f,.975f,1.119f*s));
                    for(int a=-1;a<=1;a+=2) m.Can(Wood,.533f*a,.007f,.934f*s,.082f,.117f);
                }
                for(int j=-1;j<=1;j++)
                {
                    float z=j*.657f;
                    for(int a=-1;a<=1;a+=2)
                    {
                        m.Stud(FinishAs(0x543427,Cloth),.314f,.96f,z+a*.132f,.026f,3,.017f);
                        m.Flex(FinishAs(0xAC7956,Cloth),.006f,new Vector3(-.647f,.571f,z+a*.178f),new Vector3(-.647f,.49f,z+a*.201f),new Vector3(-.647f,.47f,z+a*.209f),new Vector3(-.623f,.41f,z+a*.209f));
                    }
                }
                return;
            }
            if(kind==Facility.Table)
            {
                for(int j=0;j<5;j++) m.Box(FinishAs(0x573923,Timber),0,.604f,-.454f+j*.227f,1.391f,.0015f,.004f);
                for(int a=-1;a<=1;a+=2)
                {
                    m.Box(darkSteel,.731f*a,.52f,0,.042f,.157f,1.104f);
                    for(int j=-2;j<=2;j++) m.Stud(brass,.721f*a,.601f,.213f*j,.016f,1,.004f);
                    for(int b=-1;b<=1;b+=2) m.Box(clamp,a*.648f,.076f,b*.474f,.128f,.136f,.127f,bevel:.01f);
                }
                m.Hoop(brass,0,.317f,.548f,.051f,.01f);
                return;
            }
            for(int side=-1;side<=1;side+=2)
            {
                float x=.649f*side;
                for(int k=-1;k<=1;k+=2)
                {
                    float z=k*1.096f;
                    m.Can(Steel,x,.272f,z,.068f,.158f);
                    m.Hoop(Trim,x,.31f,z,.067f,.007f,1);
                    m.Stud(brass,x,.393f,z+.059f,.023f);
                    m.Can(Rubber,x,k==1?.77f:1.11f,z,.056f,.038f);
                }
                for(int j=0;j<12;j++)
                {
                    float z=-.991f+.178f*j;
                    m.Stud(alloy,.697f*side,.396f,z,.017f,side>0?2:3,.009f);
                    m.Flex(clamp,.007f,new Vector3(x,.443f,z),new Vector3(x*.8f,.213f,z),new Vector3(x*.61f,.291f,z+.07f),new Vector3(x*.38f,.416f,z+.082f));
                }
            }
            m.Rod(Iron,-.596f,.629f,-1.134f,.596f,.629f,-1.134f,.036f);
            m.Box(canvas,0,.819f,-1.143f,.533f,.297f,.035f,bevel:.014f);
            m.Box(FinishAs(0x857B5F,Cloth),0,.775f,-1.168f,.491f,.13f,.025f);
        }
        static int darkSteel => FinishAs(0x414849,Plate);
        static void Plumbing(Model m)
        {
            int pearl=FinishAs(0xCECCB9,Enamel);
            m.Hoop(pearl,.663f,.659f,-.852f,.352f,.061f,1,54);
            m.Hoop(Trim,.851f,1.076f,1.337f,.313f,.018f,1,48);
            m.Can(0x708B8A,.851f,1.074f,1.337f,.288f,.004f);
            m.Can(alloy,.663f,1.316f,-1.426f,.047f,.029f);
            for(int sign=-1;sign<=1;sign+=2)
            {
                float x=-1.138f+.192f*sign;
                m.Rod(clamp,x,1.163f,-1.799f,x,1.163f,-1.543f,.045f);
                m.Hoop(sign<0?teal:red,x,1.163f,-1.52f,.083f,.013f);
                for(int n=0;n<4;n++) m.Box(alloy,x,1.163f,-1.522f,.159f,.014f,.014f,0,45*n);
            }
            m.Rod(Trim,-1.341f,1.163f,-1.629f,-.931f,1.163f,-1.629f,.038f);
            m.Flex(Rubber,.018f,new Vector3(-1.138f,1.152f,-1.63f),new Vector3(-1.14f,.59f,-1.284f),new Vector3(-.567f,.56f,-1.55f),new Vector3(-.643f,1.642f,-1.689f));
            m.Rod(alloy,-.642f,1.6f,-1.683f,-.551f,1.941f,-1.592f,.036f);
            m.Rod(Trim,-.551f,1.941f,-1.592f,-.551f,1.941f,-1.518f,.102f);
            for(int j=0;j<6;j++) m.Box(clamp,-1.144f,.304f,-.342f-j*.181f,1.14f,.012f,.025f);
            m.Rod(alloy,1.555f,1.812f,-1.686f,1.555f,1.812f,-.76f,.027f);
            m.Box(canvas,1.547f,1.462f,-1.192f,.088f,.747f,.578f,bevel:.044f);
            for(int j=0;j<6;j++) m.Box(FinishAs(0x958468,Cloth),1.499f,1.445f,-1.411f+.087f*j,.024f,.65f,.04f,bevel:.011f);
            for(int k=0;k<3;k++)
            {
                m.Can(k==0?teal:pearl,1.379f+k*.116f,.896f,1.232f,.052f,.176f+.034f*k);
                m.Can(clamp,1.379f+k*.116f,1.067f+.034f*k,1.232f,.031f,.052f);
            }
        }
    }
}
