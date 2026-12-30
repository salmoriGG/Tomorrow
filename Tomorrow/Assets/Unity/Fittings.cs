using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class Fittings
    {
        public static void Build(Model m,Facility kind)
        {
            void Bolt(float x,float y,float z,float r=.017f)
            {
                m.Rod(Trim,x,y,z,x,y,z+.013f,r);
                m.Box(Black,x,y,z+.014f,r*1.4f,.003f,.002f);
            }
            void Keys(float x,float y,float z,float w)
            {
                for(int row=0;row<4;row++) for(int k=0;k<13;k++)
                {
                    if(row==3 && k>3 && k<9) continue;
                    m.Box(row==0 && k==0?Gold:0x394143,x+(k-6)*w,y,z+(row-1.5f)*w,row==3 && k==3?w*5.7f:w*.83f,.019f,w*.81f,bevel:.004f);
                }
            }
            switch(kind)
            {
                case Facility.Bench:
                    for(int j=0;j<8;j++)
                    {
                        float x=-.4f+j*.095f;
                        m.Can(Trim,x,1.004f,-1.091f,.032f,.05f+j*.005f);
                        m.Can(Black,x,1.055f+j*.005f,-1.091f,.019f,.002f);
                    }
                    m.Box(Trim,-.077f,1.009f,-.594f,.78f,.011f,.056f);
                    for(int k=0;k<25;k++) m.Box(Black,-.429f+.029f*k,1.016f,-.607f,.003f,.002f,k%5==0?.031f:.017f);
                    break;
                case Facility.Intel: case Facility.Trade: case Facility.Exchange:
                    for(int j=0;j<3;j++) Bolt(kind==Facility.Exchange?.32f+j*.026f:.707f+j*.026f,kind==Facility.Exchange?1.552f:1.585f,kind==Facility.Exchange?.207f:-.357f,.009f);
                    break;
                case Facility.Network:
                    Keys(-.26f,1.058f,1.807f,.053f);
                    for(int side=-1;side<=1;side+=2) for(int k=0;k<8;k++)
                    {
                        float x=.541f*side-.33f+.093f*k;
                        m.Box(Black,x,2.563f,-1.003f,.054f,.025f,.715f);
                        m.Box(Steel,x,2.574f,-1.003f,.015f,.014f,.711f);
                    }
                    break;
                case Facility.Sofa:
                    for(int j=-1;j<=1;j++) for(int a=-1;a<=1;a+=2)
                    {
                        float z=j*.657f+a*.254f;
                        m.Rod(FinishAs(0xA07150,Cloth),-.554f,.674f,z,.295f,.674f,z,.009f);
                        m.Rod(FinishAs(0xA07150,Cloth),.319f,.656f,z,.262f,1.207f,z,.012f);
                    }
                    break;
                case Facility.Table:
                    m.Box(Wood,0,.382f,.453f,1.173f,.198f,.144f);
                    m.Box(Trim,0,.399f,.547f,.267f,.035f,.057f);
                    for(int s=-1;s<=1;s+=2) Bolt(.496f*s,.385f,.527f);
                    break;
                case Facility.Bed:
                    for(int j=-3;j<=3;j++) m.Can(Iron,j*.154f,.458f,-1.088f,.019f,.611f);
                    for(int a=-1;a<=1;a+=2) for(int b=-1;b<=1;b+=2) m.Can(Rubber,a*.649f,0,b*1.096f,.07f,.064f);
                    break;
                case Facility.Lab: case Facility.Medical:
                    for(int j=0;j<5;j++) m.Label(j%2==0?7:3,.44f+j*.25f,1.143f,-1.052f,.132f,.066f);
                    for(int a=-1;a<=1;a+=2)
                    {
                        m.Box(Black,-1.112f+a*.573f,1.53f,-1.202f,.058f,.423f,.054f);
                        for(int k=0;k<4;k++) Bolt(-1.112f+a*.573f,1.36f+.112f*k,-1.172f);
                    }
                    break;
                case Facility.Washroom:
                    for(int j=0;j<9;j++) m.Box(Iron,-1.487f+j*.082f,.303f,-.073f,.038f,.014f,.117f);
                    m.Can(Black,.851f,1.073f,1.337f,.061f,.012f);
                    m.Can(Trim,.851f,1.084f,1.337f,.035f,.01f);
                    m.Rod(Trim,.684f,1.267f,1.193f,.684f,1.174f,1.193f,.034f);
                    break;
                case Facility.Fuel: case Facility.Tank:
                    m.Can(Black,.204f,1.715f,0,.081f,.022f);
                    m.Box(Trim,.204f,1.745f,0,.139f,.025f,.034f);
                    m.Can(Iron,-.216f,1.616f,.114f,.064f,.043f);
                    m.Can(Trim,-.216f,1.649f,.114f,.041f,.017f);
                    m.Can(Rubber,0,0,0,kind==Facility.Fuel?.546f:.677f,.052f);
                    break;
                case Facility.Water:
                    m.Box(Trim,0,1.64f,-.411f,.372f,.054f,.085f);
                    m.Can(Copper,0,.404f,1.156f,.032f,.147f);
                    m.Box(0xB74828,0,.554f,1.156f,.29f,.033f,.063f);
                    for(int j=0;j<9;j++) m.Box(Trim,-.359f,.431f+j*.073f,1.088f,j%4==0?.115f:.055f,.013f,.012f);
                    break;
                case Facility.Cart: case Facility.Rack:
                    bool cart=kind==Facility.Cart;
                    float w=cart?1.094f:.928f,d=cart?.642f:2.257f;
                    for(int side=-1;side<=1;side+=2)
                    {
                        for(int k=0;k<(cart?8:16);k++) m.Box(Black,w*side,.204f+k*.16f,d+.053f,.034f,.063f,.008f);
                        for(int j=0;j<(cart?3:4);j++) Bolt(w*side,cart?.254f+j*.594f:.139f+j*.803f,d+.06f,.026f);
                        if(cart) continue;
                        for(int end=-1;end<=1;end+=2) m.Box(Iron,w*side,.042f,d*end,.218f,.084f,.219f);
                    }
                    if(cart) m.Rod(Trim,-1.09f,1.472f,.637f,1.09f,1.472f,.637f,.028f);
                    break;
                case Facility.Light:
                    m.Can(Black,0,.733f,0,.093f,.142f);
                    m.Rod(Trim,-.126f,.792f,0,.126f,.792f,0,.027f);
                    for(int k=-2;k<=2;k++) m.Box(Iron,k*.105f,2.235f,-.125f,.048f,.336f,.05f);
                    for(int a=-1;a<=1;a+=2) Bolt(a*.325f,2.248f,.171f);
                    break;
                case Facility.Generator:
                    for(int k=0;k<5;k++) m.Box(Black,.392f+k*.036f,.659f,.569f,.016f,.079f,.017f);
                    for(int n=-1;n<=1;n+=2) m.Box(Rubber,n*.557f,.036f,0,.214f,.071f,1.46f);
                    break;
                case Facility.Hub:
                    for(int k=0;k<4;k++) Bolt(k%2==0?-.32f:.32f,k<2?.69f:.177f,.294f,.014f);
                    m.Box(Rubber,0,.016f,0,.706f,.032f,.669f);
                    break;
            }
        }
    }
}
