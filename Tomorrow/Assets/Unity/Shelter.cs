using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class Shelter
    {
        static int Concrete => FinishAs(0x8E9088,Cement);
        public static void Deck(Model m)
        {
            const float x=Layout.HalfX,z=Layout.HalfZ,opening=1.85f;
            const float wing=x+.35f-opening;
            m.Box(FinishAs(0x92938B,Slab),0,-.3f,0,2*x,.6f,2*z,bevel:0);
            m.Box(Iron,0,-.65f,0,2*x+.94f,.21f,2*z+.94f,bevel:0);
            foreach(int sign in new[]{-1,1})
            {
                m.Box(Concrete,sign*(x+.2f),-.14f,0,.4f,.82f,2*z,bevel:0);
                m.Box(Steel,sign*(x+.2f),.27f,0,.46f,.055f,2*z,bevel:0);
                float center=sign*(opening+wing*.5f);
                m.Box(Concrete,center,-.14f,-z-.2f,wing,.82f,.4f,bevel:0);
                m.Box(Steel,center,.27f,-z-.2f,wing,.055f,.46f,bevel:0);
            }
            m.Box(Concrete,0,-.14f,z+.2f,2*x+.8f,.82f,.4f,bevel:0);
            m.Box(Steel,0,.27f,z+.2f,2*x+.8f,.055f,.46f,bevel:0);
            Structure.Drainage(m);

        }
        public static void Wall(Model m,float length,bool exit)
        {
            void Segment(float x,float w)
            {
                m.Box(Concrete,x,2.01f,-.21f,w,3.51f,.42f,bevel:0);
                m.Box(Iron,x,3.8f,-.114f,w,.148f,.68f,bevel:0);
                m.Box(Steel,x,.356f,.041f,w,.159f,.092f,bevel:0);
            }
            if(exit)
            {
                const float opening=1.92f;
                float wing=length*.5f+.22f-opening;
                Segment(-opening-wing*.5f,wing); Segment(opening+wing*.5f,wing);
            }
            else Segment(0,length+.36f);
            Structure.Reinforce(m,length,exit);
            int bays=Mathf.RoundToInt(length/4);
            for(int j=0;j<bays;j++)
            {
                float x=length*((j+.5f)/bays-.5f);
                m.Box(Iron,x,2,.055f,.117f,3.48f,.178f,bevel:0);
                m.Box(Steel,x,2,.153f,.297f,3.48f,.071f,bevel:0);
                m.Box(Iron,x,.469f,.127f,.402f,.334f,.209f,bevel:0);
                m.Box(Iron,x,3.588f,.118f,.441f,.253f,.195f,bevel:0);
            }
            m.RecessWallHardware();
        }
        public static void Stairs(Model m)
        {
            Structure.Airlock(m);
            const float z=-12.87f;
            m.Box(Concrete,0,-.293f,-13.25f,4.1f,.586f,4.5f);
            m.Box(Concrete,0,2.95f,-15.48f,4.15f,6,.39f);
            foreach(int s in new[]{-1,1})
            {
                m.Box(Concrete,s*1.99f,1.86f,-13.21f,.3f,3.8f,4.5f);
                m.Box(Steel,s*.87f,4.68f,-15.12f,.15f,2.58f,.25f);
            }
            m.Box(Iron,0,3.53f,-14.78f,2.8f,.14f,1.12f);
            m.Box(Steel,0,5.93f,-15.13f,2,.16f,.25f);
            m.Box(Olive,0,4.69f,-15.14f,1.61f,2.29f,.215f);
            for(int j=0;j<3;j++) m.Box(Iron,0,3.83f+j*.85f,-15,1.59f,.101f,.064f);
            m.Box(Trim,.56f,4.53f,-14.94f,.31f,.073f,.139f);
            m.Label(1,0,5.16f,-15.018f,.63f,.315f);
            m.Box(Iron,0,5.86f,-14.937f,1.134f,.154f,.243f);
            m.Box(Warm,0,5.812f,-14.803f,.998f,.074f,.041f);
            m.Can(Iron,0,0,z,.145f,4.55f,14);
            for(int n=0;n<=24;n++)
            {
                float a=n*Mathf.PI/8,h=n*.15f;
                float x=Mathf.Sin(a),y=Mathf.Cos(a);
                m.Box(Steel,.85f*x,h,z+.85f*y,.57f,.097f,1.49f,-n*22.5f);
                m.Box(Gold,1.49f*x,h+.052f,z+1.49f*y,.538f,.025f,.106f,-n*22.5f);
                if(n==0 || n==24) continue;
                float u=x*1.56f,v=z+y*1.56f;
                if(n%2==1) m.Rod(Trim,u,h,v,u,h+.88f,v,.036f);
                if(n<23) m.Rod(Copper,u,h+.88f,v,1.56f*Mathf.Sin(a+Mathf.PI/8),h+1.03f,z+1.56f*Mathf.Cos(a+Mathf.PI/8),.048f);
            }
        }
    }
}
