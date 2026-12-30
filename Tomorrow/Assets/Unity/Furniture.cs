using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class Furniture
    {
        static int Fabric(int c) => FinishAs(c,Cloth);
        static int Resin(int c) => FinishAs(c,Plastic);
        public static void Build(Model m,int i)
        {
            var kind=Layout.Kind(i);
            switch(kind)
            {
                case Facility.Heater: FacilityModels.Climate(m,true); break;
                case Facility.Cooler: FacilityModels.Climate(m,false); break;
                case Facility.Gear: FacilityModels.Gear(m); break;
                case Facility.Kitchen: FacilityModels.Kitchen(m); break;
                case Facility.Gym: FacilityModels.Gym(m); break;
                case Facility.Bench: Workshop(m); break;
                case Facility.Intel: case Facility.Exchange: case Facility.Trade: Terminal(m,kind); break;
                case Facility.Network: Server(m); break;
                case Facility.Sofa: Sofa(m); break;
                case Facility.Table: Desk(m,0,0,1.49f,.55f,1.13f,Wood); break;
                case Facility.Bed: Bed(m,0,0,false); break;
                case Facility.Lab: Clinic(m,false); break;
                case Facility.Medical: Clinic(m,true); break;
                case Facility.Washroom: Bath(m); break;
                case Facility.Cart: Shelf(m,true); break;
                case Facility.Rack: Shelf(m,false); break;
                case Facility.Light: Lamp(m,i); break;
                case Facility.Sconce: Sconce(m); break;
                case Facility.Generator: UtilityModels.Generator(m); break;
                case Facility.Hub: UtilityModels.Hub(m); break;
                default: Vessel(m,kind); break;
            }
            Fittings.Build(m,kind);
            Mechanisms.Assemble(m,kind);
            Salvage.Dress(m,i);
            StationKit.Build(m,i,kind);
        }
        static void Desk(Model m,float x,float z,float w,float y,float d,int top)
        {
            for(int a=-1;a<=1;a+=2) for(int b=-1;b<=1;b+=2)
                m.Box(Iron,x+a*(w*.5f-.091f),y*.5f,z+b*(d*.5f-.09f),.106f,y,.106f);
            m.Box(Steel,x,y-.11f,z,w-.09f,.12f,d-.08f);
            m.Box(top,x,y,z,w,.106f,d);
            m.Box(Iron,x,y*.36f,z-d*.39f,w-.1f,.08f,.08f);
        }
        static void Drawers(Model m,float x,float z,int paint)
        {
            m.Box(paint,x,.43f,z,.676f,.816f,.74f);
            for(int i=0;i<3;i++)
            {
                m.Box(Iron,x,.2f+i*.225f,z+.374f,.602f,.201f,.031f);
                m.Box(Trim,x,.24f+i*.225f,z+.41f,.246f,.034f,.052f);
            }
        }
        static void Workshop(Model m)
        {
            Desk(m,0,-.96f,2.37f,.93f,1.16f,Wood);
            Desk(m,-.809f,.58f,.731f,.93f,1.91f,Wood);
            Desk(m,.809f,.363f,.731f,.93f,1.472f,Steel);
            Drawers(m,-.812f,.953f,Olive); Drawers(m,.81f,.526f,Steel);
            m.Box(0x40524D,0,1.447f,-1.46f,2.327f,1.09f,.085f);
            for(int j=0;j<4;j++) m.Box(Steel,0,1.142f+j*.216f,-1.401f,2.29f,.057f,.052f);
            for(int j=0;j<9;j++)
            {
                float x=-.99f+j*.146f;
                m.Rod(Trim,x,1.48f,-1.34f,x,1.8f-j%3*.052f,-1.34f,.022f);
                m.Rod(j%2==0?Gold:Black,x,1.31f+j%3*.039f,-1.34f,x,1.5f,-1.34f,.046f);
            }
            m.Label(12,.71f,1.634f,-1.407f,.573f,.286f);
            m.Box(Black,-.07f,.991f,-.862f,1.04f,.022f,.618f);
        }
        static void Tower(Model m,float x,float y,float z,bool secure)
        {
            m.Box(secure?Black:Iron,x,y+.353f,z,.394f,.706f,.644f);
            m.Box(Steel,x,y+.35f,z+.33f,.346f,.643f,.036f);
            for(int j=0;j<6;j++) m.Box(Black,x,y+.094f+j*.049f,z+.357f,.274f,.027f,.015f);
            m.Box(secure?Gold:Trim,x,y+.568f,z+.364f,.248f,.052f,.03f);
            m.Label(3,x,y+.46f,z+.361f,.149f,.074f);
        }
        static void Terminal(Model m,Facility f)
        {
            bool secure=f==Facility.Exchange;
            if(secure)
            {
                Desk(m,0,0,1.501f,.865f,1.26f,Iron);
                Tower(m,.441f,.92f,-.146f,true);
                m.Label(1,.441f,1.635f,-.151f,.292f,.146f);
                return;
            }
            bool intel=f==Facility.Intel;
            Desk(m,0,-.989f,2.298f,.89f,1.594f,intel?Olive:Wood);
            Drawers(m,-.63f,-.689f,intel?Olive:Steel);
            Tower(m,.822f,.954f,-.713f,false);
            m.Box(Rubber,0,.952f,-.688f,1.092f,.018f,.726f);
            if(intel)
            {
                m.Box(Olive,-.683f,1.179f,-1.24f,.763f,.449f,.514f);
                m.Box(Iron,-.683f,1.182f,-.973f,.708f,.394f,.042f);
                m.Box(Resin(0xBA9A56),-.692f,1.252f,-.943f,.555f,.089f,.023f);
                for(int j=0;j<5;j++) m.Rod(Black,-.92f+j*.119f,1.087f,-.94f,-.92f+j*.119f,1.087f,-.847f,.044f);
                m.Can(Black,-.996f,1.4f,-1.426f,.02f,1.02f);
                m.Cable(Rubber,.017f,new Vector3(-.394f,1.08f,-.914f),new Vector3(-.269f,.99f,-.46f),new Vector3(-.859f,1,-.511f));
            }
            else
            {
                m.Box(Steel,-.791f,1.084f,-1.328f,.564f,.273f,.608f);
                m.Label(3,-.8f,1.085f,-1.011f,.239f,.119f);
            }
            m.Can(Iron,0,.04f,.749f,.39f,.079f); m.Can(Trim,0,.101f,.749f,.063f,.413f);
            m.Box(Fabric(0x56483A),0,.534f,.749f,.797f,.171f,.773f,bevel:.061f);
            m.Box(Fabric(0x514B3D),0,.928f,1.154f,.776f,.816f,.156f,bevel:.055f);
        }
        static void Server(Model m)
        {
            for(int a=-1;a<=1;a+=2)
            {
                float x=a*.542f;
                for(int k=0;k<2;k++)
                {
                    float z=-2.542f+k*1.558f;
                    m.Box(Iron,x,1.278f,z,.998f,2.55f,1.221f);
                    for(int n=0;n<10;n++)
                    {
                        float y=.263f+n*.226f;
                        m.Box(n%3==0?Olive:Black,x,y,z+.619f,.884f,.197f,.073f);
                        m.Box(Trim,x-.329f,y,z+.667f,.085f,.081f,.026f);
                        m.Box(n%3==0?Gold:Steel,x+.209f,y,z+.669f,.36f,.043f,.026f);
                    }
                    m.Label(1,x,2.454f,z+.621f,.345f,.167f);
                    m.Cable(Copper,.022f,new Vector3(x+.39f,2.381f,z+.69f),new Vector3(x+.456f,1.274f,z+.741f),new Vector3(x+.308f,.398f,z+.693f));
                }
            }
            m.Can(Black,-.824f,2.51f,-2.777f,.055f,1.087f);
            for(int j=0;j<3;j++) m.Box(Trim,-.824f,3.02f+.232f*j,-2.777f,.921f-.18f*j,.043f,.06f);
            Desk(m,0,1.428f,2.352f,.918f,1.16f,Steel);
            Tower(m,.803f,.972f,1.328f,false);
            m.Box(Black,-.26f,1.367f,1.266f,1.061f,.756f,.4f);
            m.Box(Resin(0x213F42),-.26f,1.367f,1.481f,.924f,.621f,.039f);
            m.Box(Black,-.26f,1.018f,1.807f,.91f,.064f,.255f);
        }
        static void Sofa(Model m)
        {
            int leather=Fabric(0x84513B);
            m.Box(Wood,0,.22f,0,1.393f,.286f,2.267f);
            for(int j=-1;j<=1;j++)
            {
                m.Box(leather,-.118f,.515f,j*.657f,1.067f,.334f,.651f,bevel:.114f);
                m.Box(Fabric(0x714632),.513f,.801f,j*.657f,.391f,1.053f,.651f,0,7,.123f);
            }
            foreach(int a in new[]{-1,1}) m.Box(leather,-.016f,.597f,a*1.09f,1.437f,.758f,.215f,bevel:.09f);
        }
        static void Bed(Model m,float x,float z,bool medical)
        {
            foreach(int a in new[]{-1,1})
            {
                foreach(int b in new[]{-1,1}) m.Can(Trim,x+a*.649f,.02f,z+b*1.096f,.05f,b<0?1.11f:.764f);
                m.Box(Steel,x+a*.644f,.39f,z,.101f,.164f,2.238f);
                m.Box(Steel,x,a<0?1.081f:.724f,z+a*1.09f,1.338f,.085f,.078f);
            }
            for(int j=0;j<12;j++) m.Box(Iron,x,.446f,z-.991f+.178f*j,1.296f,.061f,.124f);
            if(medical) m.Box(Fabric(0x99AEA1),x,.589f,z,1.214f,.224f,2.053f,bevel:.077f);
        }
        static void Clinic(Model m,bool medical)
        {
            Desk(m,0,-1.303f,3.827f,.947f,1.109f,medical?Trim:Iron);
            Drawers(m,1.27f,-1.19f,Steel); Drawers(m,-1.27f,-1.19f,Steel);
            m.Box(medical?0x889B89:Steel,-1.112f,1.58f,-1.483f,1.346f,1.162f,.543f);
            m.Label(medical?7:12,-1.112f,1.59f,-1.202f,.924f,.462f);
            for(int j=0;j<5;j++)
            {
                float x=.44f+j*.25f;
                m.Can(Resin(j%2==0?0x775637:0x98ADAE),x,1.006f,-1.145f,.092f,.266f);
                m.Can(Black,x,1.268f,-1.145f,.057f,.087f);
            }
            if(medical)
            {
                Bed(m,-.89f,.617f,true);
                m.Can(Trim,.05f,0,-.18f,.029f,2.08f);
                m.Box(Trim,.05f,2.068f,-.18f,.53f,.055f,.035f);
                m.Box(Resin(0xA2BFBC),.222f,1.794f,-.18f,.243f,.474f,.13f);
                m.Box(Steel,1.53f,1.111f,.72f,.814f,2.211f,1.705f);
                for(int j=0;j<4;j++) m.Box(Trim,1.109f,.35f+.49f*j,.72f,.048f,.105f,1.62f);
            }
            else
            {
                Desk(m,0,.841f,3.136f,.936f,1.231f,Olive);
                m.Box(Steel,.804f,1.259f,.832f,.934f,.527f,.887f);
                m.Can(Black,.804f,1.531f,.832f,.395f,.101f,14);
                m.Can(Trim,.804f,1.631f,.832f,.303f,.034f,14);
            }
        }
        static void Bath(Model m)
        {
            int white=Resin(0xC3C4B4);
            m.Box(FinishAs(0x969B93,Cement),0,.044f,0,3.962f,.082f,3.973f);
            m.Box(FinishAs(0x849391,Cement),0,1.311f,-1.857f,3.943f,2.611f,.139f);
            m.Box(Olive,-.34f,1.153f,-.463f,.104f,2.224f,2.819f);
            m.Box(white,-1.141f,.193f,-.689f,1.421f,.211f,2.003f);
            m.Can(Trim,-1.138f,.641f,-1.692f,.039f,1.738f);
            m.Rod(Trim,-1.138f,2.362f,-1.692f,-1.138f,2.362f,-1.101f,.042f);
            m.Can(Steel,-1.138f,2.288f,-1.101f,.207f,.096f);
            m.Box(white,.663f,.726f,-1.426f,.832f,1.184f,.457f);
            m.Can(white,.663f,.091f,-.852f,.424f,.551f);
            m.Can(Black,.663f,.644f,-.852f,.296f,.024f);
            Desk(m,.851f,1.337f,1.743f,.84f,.777f,Trim);
            m.Can(white,.851f,.878f,1.337f,.346f,.196f);
            m.Can(Trim,.424f,.886f,1.193f,.038f,.389f);
            m.Rod(Trim,.424f,1.267f,1.193f,.684f,1.267f,1.193f,.033f);
        }
        static void Vessel(Model m,Facility f)
        {
            if(f==Facility.Water)
            {
                int resin=Resin(0x5C8386);
                m.Rod(resin,0,.822f,-1.078f,0,.822f,1.078f,.731f,14);
                foreach(float z in new[]{-.746f,.746f})
                {
                    m.Rod(Iron,0,.822f,z-.039f,0,.822f,z+.039f,.763f,14);
                    m.Box(Steel,0,.111f,z,1.58f,.213f,.321f);
                }
                m.Can(Black,0,1.519f,-.411f,.238f,.114f);
                m.Label(6,0,.911f,1.086f,.691f,.345f);
                m.Rod(Trim,0,.366f,1.064f,0,.366f,1.214f,.079f);
                return;
            }
            bool oil=f==Facility.Fuel;
            float r=oil?.549f:.683f;
            m.Can(oil?0x984C30:Steel,0,.034f,0,r,1.515f,14);
            foreach(float y in new[]{.034f,.483f,1.018f,1.529f}) m.Can(Iron,0,y,0,r+.028f,.063f,14);
            m.Can(Trim,0,1.582f,0,r*.861f,.038f,14);
            m.Can(Copper,.204f,1.619f,0,.108f,.102f);
            m.Label(oil?8:3,0,.751f,r+.012f,.52f,.26f);
            if(!oil)
            {
                m.Can(Copper,-.442f,.206f,.589f,.037f,1.171f);
                m.Rod(Trim,0,.254f,.68f,0,.254f,.806f,.085f);
            }
        }
        static void Shelf(Model m,bool cart)
        {
            float x=cart?1.094f:.928f,d=cart?.642f:2.257f,h=cart?1.396f:2.73f;
            for(int a=-1;a<=1;a+=2) for(int b=-1;b<=1;b+=2)
            {
                m.Box(cart?Steel:0x6C7C77,a*x,h*.5f+.073f,b*d,.112f,h,.105f);
                if(cart) m.Rod(Rubber,a*x-.061f,.119f,b*d,a*x+.061f,.119f,b*d,.116f);
            }
            for(int j=0;j<(cart?3:4);j++)
            {
                float y=cart?.254f+j*.594f:.139f+j*.803f;
                m.Box(Steel,0,y,0,x*2,.075f,d*2);
                for(int a=-1;a<=1;a+=2) m.Box(cart?Iron:0x66767B,x*a,y,0,.069f,.137f,2*d);
            }
            if(!cart)
            {
                for(int a=-1;a<=1;a+=2) m.Rod(Iron,x*a,.151f,-d,-x*a,2.546f,-d,.037f);
                m.Label(3,0,2.559f,d+.012f,.311f,.144f);
            }
        }
        static void Sconce(Model m)
        {
            m.Box(Iron,0,2.79f,.05f,.53f,.58f,.138f);
            m.Box(Steel,0,2.83f,.193f,.736f,.416f,.271f,bevel:.063f);
            m.Box(Black,0,2.82f,.32f,.689f,.369f,.082f);
            m.Box(FinishAs(0xffffff,2),0,2.82f,.369f,.585f,.259f,.033f);
            m.Box(Trim,0,3.043f,.251f,.764f,.04f,.418f);
            for(int j=-2;j<=2;j++) m.Rod(Iron,j*.115f,2.648f,.406f,j*.115f,2.986f,.406f,.009f);
            m.Rod(Iron,-.319f,2.815f,.409f,.319f,2.815f,.409f,.011f);
            m.Can(Black,0,2.386f,.108f,.055f,.179f);
        }
        static void Lamp(Model m,int i)
        {
            m.Can(Rubber,0,.001f,0,.338f,.018f,48);
            m.Can(Black,0,.015f,0,.359f,.097f,48);
            m.Hoop(FinishAs(0x424546,Plate),0,.023f,0,.348f,.012f,1,48);
            m.Hoop(Iron,0,.109f,0,.348f,.011f,1,48);
            m.Can(Gold,0,.114f,0,.101f,.663f); m.Can(Trim,0,.721f,0,.049f,1.541f);
            m.Box(Steel,0,2.246f,0,.748f,.495f,.217f);
            m.Box(Gold,0,2.245f,.126f,.712f,.435f,.086f);
            m.Box(FinishAs(0xffffff,2),0,2.242f,.175f,.58f,.313f,.028f);
            m.Box(Iron,0,2.499f,.09f,.773f,.051f,.456f);
        }
    }
}
