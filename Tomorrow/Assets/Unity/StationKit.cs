using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class StationKit
    {
        static readonly int enamel=FinishAs(0xD0C6AF,Enamel),nickel=FinishAs(0xA9B2AD,Chrome),brass=FinishAs(0xB28A52,Chrome),oxide=FinishAs(0x994B39,Paint),canvas=FinishAs(0x998461,Cloth),jade=FinishAs(0x39696A,Paint);
        static void TrayRail(Model m,float x,float y,float z,float w,float d,int tint)
        {
            m.Box(tint,x,y,z,w,.037f,d,bevel:.008f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(Iron,x+s*(w*.5f-.016f),y+.029f,z,.027f,.055f,d);
                m.Box(tint,x,y+.019f,z+s*d*.488f,w,.046f,.018f);
                for(int k=0;k<3;k++) m.Stud(nickel,x+s*(w*.5f-.017f),y+.057f,z+(k-1)*d*.369f,.009f,1,.004f);
            }
        }
        static void Wire(Model m,float x,float y,float z,int c,float r)
        {
            m.Can(Iron,x,y,z,r+.014f,.016f); m.Can(Iron,x,y+.136f,z,r+.014f,.016f);
            m.Can(Black,x,y+.003f,z,r*.51f,.149f);
            for(int j=0;j<9;j++) m.Hoop(c,x,y+.023f+.013f*j,z,r,.0078f,1,36);
            m.Cable(c,.006f,new Vector3(x+r,y+.06f,z),new Vector3(x+r+.011f,y+.034f,z+.054f),new Vector3(x+r+.041f,y+.008f,z+.127f),new Vector3(x+r+.097f,y+.007f,z+.124f));
        }
        static void Bench(Model m)
        {
            TrayRail(m,.035f,2.088f,-1.289f,2.276f,.374f,Steel);
            for(int s=-1;s<=1;s+=2) m.Rod(Iron,s*.962f,1.718f,-1.397f,s*.962f,2.078f,-1.131f,.016f);
            Wire(m,-.961f,2.107f,-1.341f,Copper,.084f);
            Wire(m,-.683f,2.107f,-1.352f,jade,.094f);
            m.Loose("meter",-.353f,2.107f,-1.303f,.391f,-12,126);
            m.Loose("bearing",-.047f,2.107f,-1.313f,.204f,37,71);
            for(int k=0;k<4;k++)
            {
                float x=.229f+k*.253f;
                m.Box(k==0?Olive:Steel,x,2.165f,-1.308f,.235f,.117f,.245f,bevel:.017f);
                m.Box(Black,x,2.228f,-1.309f,.205f,.013f,.221f);
                for(int j=0;j<8;j++)
                {
                    float a=x-.077f+.05f*(j%4),z=-1.361f+.098f*(j/4);
                    m.Can(j==1?brass:nickel,a,2.233f,z,.014f,.025f+.012f*((j+3*k)%5));
                    m.Stud(Iron,a,2.259f+.012f*((j+3*k)%5),z,.019f,1,.012f);
                }
                m.Box(brass,x,2.17f,-1.179f,.079f,.027f,.014f);
            }
            m.Loose("pcb",-1.023f,.985f,.765f,.237f,-17,677);
            m.Loose("battery",1.041f,.984f,.63f,.182f,12,48);
            m.Loose("spool",.604f,.984f,.043f,.182f,-21,128);
        }
        static void Clinic(Model m,bool care)
        {
            TrayRail(m,-1.11f,2.183f,-1.472f,1.316f,.505f,enamel);
            m.Loose(care?"firstAid":"meter",-1.463f,2.206f,-1.47f,.4f,11,421);
            m.Loose(care?"roll":"jar",-.598f,2.209f,-1.438f,.182f,19,42);
            for(int j=0;j<7;j++)
            {
                m.Loose(j==3?"bottle":"vial",-1.114f+.128f*(j%3),2.205f,-1.601f+.153f*(j/3),.149f+.017f*(j%3),21*j,981+j);
            }
            float cx=care?.572f:1.56f,cz=care?1.216f:-.252f;
            m.Box(jade,cx,.497f,cz,.604f,.785f,.591f,bevel:.048f);
            for(int i=0;i<4;i++)
            {
                float y=.221f+.18f*i;
                m.Box(i==2?Olive:enamel,cx,y,cz+.313f,.531f,.155f,.041f,bevel:.015f);
                m.Rod(nickel,cx-.138f,y+.015f,cz+.367f,cx+.112f,y+.015f,cz+.367f,.013f);
                for(int k=0;k<2;k++) m.Rod(Iron,cx-.121f+.217f*k,y+.015f,cz+.323f,cx-.121f+.217f*k,y+.015f,cz+.367f,.012f);
                m.Stud(i==1?oxide:Steel,cx+.205f,y,cz+.334f,.023f);
                float x=cx-.222f+(i%2)*.444f,z=cz-.203f+i/2*.406f;
                m.Hoop(Black,x,.07f,z,.051f,.019f);
                m.Rod(nickel,x,.07f,z,x,.142f,z,.017f);
                m.Rod(Iron,x,.07f,z-.024f,x,.07f,z+.024f,.038f);
            }
            TrayRail(m,cx,.908f,cz,.666f,.615f,nickel);
            m.Loose(care?"monitor":"microscope",cx-.012f,.927f,cz-.097f,.394f,-9,104);
            m.Loose(care?"blister":"petri",cx-.15f,.927f,cz+.176f,.16f,16,8);
            m.Loose("vial",cx+.19f,.927f,cz+.171f,.161f,37,26);
        }
        static void Service(Model m,int i,Facility kind)
        {
            bool water=kind==Facility.Water;
            float x=water?.318f:-.21f,y=water?1.422f:1.619f,z=water?.321f:.084f;
            m.Can(Steel,x,y-.086f,z,.105f,.094f);
            m.Can(Iron,x,y,z,.119f,.087f);
            m.Hoop(nickel,x,y+.086f,z,.115f,.012f,1,52);
            m.Can(brass,x,y+.075f,z,.052f,.201f);
            for(int k=0;k<7;k++) m.Hoop(Iron,x,y+.112f+k*.016f,z,.052f,.004f,1,40);
            m.Hoop(oxide,x,y+.261f,z,.162f,.017f,1,64);
            for(int k=0;k<5;k++)
            {
                float a=1.256637f*k+i*.484f;
                m.Rod(oxide,x,y+.26f,z,x+.162f*Mathf.Sin(a),y+.261f,z+.162f*Mathf.Cos(a),.011f);
            }
            m.Stud(nickel,x,y+.271f,z,.031f,1,.023f);
            float side=water?.56f:.32f;
            for(int k=0;k<14;k++)
            {
                float a=k*.191f+.186f,b=a+.191f;
                int color=k%4==0?brass:Steel;
                m.Rod(color,x+side*.53f*Mathf.Cos(a),y+.035f,z+side*.53f*Mathf.Sin(a),x+side*.53f*Mathf.Cos(b),y+.035f,z+side*.53f*Mathf.Sin(b),.008f);
            }
        }
        static void Rack(Model m,int id,bool cart)
        {
            float d=cart?.642f:2.257f,x=cart?1.094f:.928f;
            int levels=cart?3:4;
            for(int j=0;j<levels;j++)
            {
                float y=cart?.254f+j*.594f:.139f+j*.803f;
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box((id+j)%5==0?Olive:Steel,s*x,y+.018f,d+.061f,.139f,.173f,.019f,bevel:.006f);
                    for(int k=0;k<2;k++) m.Stud(k==0?Iron:nickel,s*x,y-.025f+.084f*k,d+.071f,.019f,0,.014f);
                    if(j!=levels-1) for(int k=0;k<6;k++) m.Box(Black,s*x,y+.131f+k*(cart?.064f:.098f),d+.054f,.026f,.039f,.005f,bevel:.002f);
                }
            }
            if(cart) return;
            int sign=(id%2)*2-1;
            float h=.51f+id%3*.802f;
            m.Box(id%4==1?oxide:Olive,.928f*sign,h,2.348f,.139f,.284f,.064f,bevel:.012f);
            m.Box(Black,.928f*sign,h+.04f,2.385f,.11f,.092f,.015f);
            for(int j=0;j<4;j++) m.Box(j==id%4?brass:Steel,.928f*sign-.04f+.027f*j,h-.043f,2.386f,.015f,.043f,.014f);
            m.Rod(Black,sign*.92f,h-.144f,2.351f,sign*.92f,h-.335f,2.351f,.012f);
            m.Box(Trim,sign*.92f,h-.33f,2.309f,.04f,.04f,.105f);
        }
        static void Light(Model m,bool wall,int id)
        {
            float y=wall?2.823f:2.248f,z=wall?.18f:-.021f;
            for(int j=0;j<12;j++)
            {
                float x=(j-5.5f)*.05f;
                m.Box(Iron,x,y,wall?.092f:-.128f,.014f,.357f,.123f,bevel:.005f);
            }
            for(int s=-1;s<=1;s+=2)
            {
                m.Rod(Black,s*.342f,y,z,s*.383f,y,z,.081f);
                m.Stud(nickel,s*.381f,y,z,.048f,s>0?2:3,.019f);
                m.Box(Steel,s*.371f,y-.14f,z,.023f,.262f,.054f,0,0,.009f);
            }
            if(wall) return;
            for(int j=0;j<4;j++) m.Hoop(j==2?brass:Black,0,.722f+.022f*j,0,.104f,.011f,1,48);
            m.Cable(Rubber,.012f,new Vector3(-.252f,2.08f,-.131f),new Vector3(-.164f,1.957f,-.16f),new Vector3(-.073f,1.886f,-.071f),new Vector3(-.045f,.75f,-.055f));
            m.Can(Iron,.163f,.114f,.134f,.056f,.017f);
            m.Can(id%2==0?jade:oxide,.163f,.131f,.134f,.039f,.023f);
        }
        public static void Build(Model m,int i,Facility kind)
        {
            switch(kind)
            {
                case Facility.Bench: Bench(m); break;
                case Facility.Medical: case Facility.Lab: Clinic(m,kind==Facility.Medical); break;
                case Facility.Water: case Facility.Fuel: case Facility.Tank: Service(m,i,kind); break;
                case Facility.Rack: case Facility.Cart: Rack(m,i,kind==Facility.Cart); break;
                case Facility.Sconce: case Facility.Light: Light(m,kind==Facility.Sconce,i); break;
                case Facility.Intel: case Facility.Trade:
                    m.Loose(kind==Facility.Intel?"headphones":"radio",-.94f,.944f,-.833f,.216f,-18,47+i);
                    m.Loose("notebook",.184f,.945f,-1.533f,.307f,12,7+i); break;
                case Facility.Exchange: m.Loose("router",-.488f,.92f,-.355f,.373f,11,35); break;
                case Facility.Network: m.Loose("laptop",-.661f,.977f,1.52f,.516f,-13,37); Wire(m,.876f,.976f,1.284f,jade,.106f); break;
                case Facility.Bed: m.Loose("suitcase",.916f,.009f,-.659f,.412f,7,35); m.Loose("sneaker",.915f,.002f,-.078f,.289f,4,11); m.Loose("sneaker",.93f,.002f,.101f,.287f,-6,11); break;
                case Facility.Table: m.Loose("book",-.361f,.019f,.28f,.279f,17,42); m.Loose("book",-.349f,.074f,.275f,.246f,8,27); break;
                case Facility.Sofa: m.Loose("folded",-.176f,.683f,.032f,.417f,8,47); m.Loose("book",.12f,.683f,.698f,.284f,-22,65); break;
                case Facility.Washroom: m.Loose("pumpBottle",.335f,.894f,1.578f,.264f,-23,36); m.Loose("soap",1.402f,.889f,1.517f,.152f,24,44); break;
                case Facility.Generator:
                    for(int k=0;k<16;k++) m.Stud(k%5==0?brass:nickel,-.253f+.263f*Mathf.Cos(.392699f*k),.563f+.263f*Mathf.Sin(.392699f*k),.584f,.016f);
                    for(int k=0;k<6;k++) m.Hoop(Iron,-.253f,.563f,.628f,.096f+k*.033f,.006f,0,56);
                    m.Loose("filter",.578f,1.167f,-.383f,.234f,28,82);
                    m.Cable(Copper,.016f,new Vector3(.597f,1.308f,-.378f),new Vector3(.706f,1.262f,-.388f),new Vector3(.69f,.663f,-.33f),new Vector3(.56f,.557f,-.21f)); break;
                case Facility.Hub:
                    for(int k=0;k<8;k++) for(int j=0;j<5;j++) m.Box(brass,-.238f+.141f*(k%4)+j*.013f,.479f-.239f*(k/4),.366f,.006f,.023f,.006f);
                    m.Loose("pcb",0,.79f,0,.228f,0,91); break;
                case Facility.Heater: case Facility.Cooler:
                    m.Loose(kind==Facility.Heater?"meter":"filter",.705f,1.853f,-.841f,.384f,7,88);
                    for(int k=0;k<9;k++) m.Rod(k==1?brass:Copper,-.751f, .487f+k*.132f,-1.144f,.814f,.487f+k*.132f,-1.144f,.027f);
                    for(int k=0;k<8;k++) m.Hoop(Copper,k%2==0?.814f:-.751f,.553f+k*.132f,-1.144f,.066f,.027f,0,24,k%2==0?-90:90,180); break;
                case Facility.Gear: m.Loose("backpack",.473f,.265f,.391f,.566f,-14,172); m.Loose("glove",-.896f,2.379f,-.31f,.308f,32,57); break;
                case Facility.Kitchen:
                    m.Loose("kettle",-.907f,1.02f,-.098f,.288f,-7,177);
                    m.Loose("pot",1.043f,1.135f,-2.605f,.447f,12,11);
                    m.Loose("carton",-2.095f,2.273f,-2.453f,.278f,-20,29);
                    m.Loose("sack",-1.716f,2.273f,-2.701f,.48f,14,81);
                    for(int k=0;k<4;k++) m.Loose(k==1?"bottle":"jar",1.573f+k*.196f,1.021f,-2.309f,k==1?.274f:.143f,13*k,768+k); break;
                case Facility.Gym:
                    m.Loose("backpack",2.713f,.102f,2.38f,.618f,31,416);
                    m.Loose("bottle",2.17f,.096f,2.487f,.292f,-13,21);
                    m.Loose("folded",1.678f,.096f,2.11f,.481f,26,92);
                    for(int k=0;k<6;k++) m.Hoop(k==4?oxide:Black,1.331f,.103f+k*.016f,2.635f,.24f,.009f,1,52); break;
            }
        }
    }
}
