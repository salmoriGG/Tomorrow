using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class UtilityModels
    {
        public static readonly int[] Palette={0xFFC133,0x47DCA2,0xC198FF,0x38AEFF,0xFF623C};
        static readonly int[] insulation={0xC39238,0x277653,0x876598,0x39729B,0xA3472F};
        static int Jacket(LineType t) => FinishAs(insulation[(int)t],Vinyl);
        public static void Generator(Model m)
        {
            m.Box(Black,0,.108f,0,1.537f,.18f,1.433f);
            foreach(int a in new[]{-1,1})
            {
                float z=a*.671f;
                m.Rod(Iron,-.71f,.16f,z,-.71f,1.19f,z,.047f);
                m.Rod(Iron,.71f,.16f,z,.71f,1.19f,z,.047f);
                m.Rod(Trim,-.71f,1.19f,z,.71f,1.19f,z,.045f);
                m.Rod(Steel,a*.71f,1.19f,-.672f,a*.71f,1.19f,.672f,.045f);
            }
            m.Box(Gold,0,1.021f,-.047f,1.331f,.276f,1.12f,bevel:.071f);
            m.Can(Black,-.526f,1.156f,.366f,.087f,.064f);
            m.Rod(Steel,-.253f,.563f,-.527f,-.253f,.563f,.492f,.334f);
            m.Rod(Black,-.253f,.563f,.49f,-.253f,.563f,.579f,.284f);
            m.Rod(Trim,-.253f,.563f,.579f,-.253f,.563f,.608f,.088f);
            for(int k=0;k<10;k++)
            {
                float r=k*Mathf.PI/5;
                m.Box(Iron,-.253f+.18f*Mathf.Cos(r),.563f+.18f*Mathf.Sin(r),.595f,.148f,.034f,.05f,0,k*36);
            }
            m.Box(Iron,.368f,.517f,-.121f,.521f,.651f,.798f);
            for(int j=0;j<6;j++) m.Box(Trim,.38f,.307f+j*.082f,-.166f,.566f,.027f,.711f);
            m.Box(Black,.372f,.627f,.45f,.551f,.476f,.226f);
            m.Label(5,.38f,.717f,.568f,.275f,.137f);
            for(int j=0;j<3;j++) m.Rod(j==2?Copper:Trim,.216f+j*.153f,.497f,.555f,.216f+j*.153f,.497f,.608f,.048f);
            m.Label(2,.055f,1.036f,.519f,.515f,.21f);
            m.TagTop(1,.348f,1.162f,.22f,.444f,.222f);
            m.Cable(Copper,.028f,new Vector3(.63f,.347f,.41f),new Vector3(.592f,.214f,.561f),new Vector3(.116f,.222f,.565f),new Vector3(.121f,.497f,.408f));
        }
        public static void Hub(Model m)
        {
            m.Box(Black,0,.081f,0,.775f,.153f,.729f);
            m.Box(Steel,0,.426f,0,.694f,.61f,.576f,bevel:.053f);
            m.Box(Iron,0,.74f,0,.769f,.095f,.696f);
            for(int k=0;k<2;k++)
            {
                int ink=Jacket((LineType)k);
                m.Box(Black,0,.533f-k*.239f,.298f,.611f,.193f,.057f);
                m.Box(ink,0,.607f-k*.239f,.331f,.554f,.023f,.019f);
                m.Box(ink,0,.793f,-.159f+k*.32f,.58f,.046f,.059f);
                for(int j=0;j<4;j++)
                {
                    float x=-.212f+j*.141f,y=.497f-k*.239f;
                    m.Box(Trim,x,y,.337f,.11f,.087f,.032f);
                    m.Box(Black,x,y,.355f,.076f,.057f,.018f);
                }
            }
            for(int k=0;k<6;k++) m.Box(Black,0,.797f,-.092f+k*.036f,.308f,.019f,.016f);
        }
        public static void Supplies(Model m,UtilityGrid u)
        {
            for(int j=0;j<6;j++)
            {
                float x=-.414f+.411f*(j%3),z=-.321f+.343f*(j/3);
                m.Can(Black,x,1.169f,z,.142f,.038f);
                if(u.sources[j]==0) continue;
                m.Can(u.sources[j]<0?Gold:0xA44830,x,1.203f,z,.125f,.293f);
                m.Can(Trim,x,1.331f,z,.132f,.021f);
                m.Can(Iron,x,1.493f,z,.122f,.028f);
            }
            m.Box(FinishAs(u.running?0x63FFAA:0x883126,8),.549f,.787f,.582f,.052f,.052f,.032f);
        }
    }
}
