using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class Drill
    {
        public static Mesh Create(int level,int id=0)
        {
            var m=new Model(level);
            bool close=level>0;
            int shell=FinishAs(0xCE5924,Plastic), grip=FinishAs(0x232A2E,Vinyl),dark=FinishAs(0x11171C,Vinyl);
            int cast=FinishAs(0x77858A,Chrome),stripe=FinishAs(0xF4BB52,Plastic);
            const float y=.197f;
            void Axle(int c,float left,float right,float start,float end=-1) => m.Rod(c,left,y,0,right,y,0,start,close?32:10,end);
            m.Box(grip,.006f,.021f,0,.127f,.042f,.083f,bevel:.009f);
            m.Box(dark,.006f,.006f,0,.118f,.012f,.079f,bevel:.005f);
            m.Box(shell,.005f,.038f,0,.124f,.009f,.084f,bevel:.003f);
            m.Box(grip,.008f,.046f,0,.107f,.012f,.069f,bevel:.004f);
            m.Box(shell,.015f,.055f,0,.083f,.013f,.058f,bevel:.005f);
            m.Box(shell,-.054f,.044f,0,.013f,.026f,.039f,bevel:.005f);
            for(int i=0;i<4;i++) m.Box(dark,-.061f,.038f+i*.004f,0,.002f,.0016f,.03f);
            m.Box(shell,.018f,.105f,0,.044f,.114f,.043f,0,-8,.016f);
            m.Box(grip,.024f,.108f,0,.038f,.109f,.044f,0,-8,.015f);
            m.Box(shell,.026f,.151f,0,.059f,.045f,.053f,0,-12,.014f);
            m.Box(dark,-.005f,.141f,0,.021f,.032f,.032f,0,9,.006f);
            m.Box(grip,.004f,.161f,0,.029f,.014f,.048f,bevel:.004f);
            Axle(cast,-.05f,-.028f,.031f,.036f);
            Axle(shell,-.029f,.055f,.036f,.036f);
            Axle(grip,.055f,.074f,.0364f,.032f);
            Axle(dark,.074f,.078f,.032f,.027f);
            Axle(cast,.078f,.079f,.022f);
            m.Box(shell,.013f,.193f,0,.094f,.072f,.068f,bevel:.026f);
            m.Box(grip,.015f,.232f,0,.044f,.007f,.029f,bevel:.003f);
            m.Box(dark,.011f,.237f,0,.022f,.006f,.022f,bevel:.002f);
            for(int i=0;i<4;i++) m.Box(cast,.005f+i*.004f,.240f,0,.001f,.001f,.017f);
            Axle(dark,-.078f,-.05f,.0315f);
            Axle(cast,-.053f,-.049f,.032f);
            Axle(stripe,-.079f,-.076f,.031f);
            Axle(grip,-.089f,-.079f,.023f,.028f);
            Axle(dark,-.12f,-.089f,.019f,.023f);
            Axle(cast,-.128f,-.12f,.014f,.019f);
            Axle(grip,-.13f,-.128f,.01f);
            Axle(cast,-.156f,-.13f,.0042f);
            Axle(cast,-.163f,-.156f,.0015f,.0042f);
            if(close) for(int i=0;i<32;i++)
            {
                float a=i*Mathf.PI/16,s=Mathf.Sin(a),c=Mathf.Cos(a);
                m.Rod(grip,-.119f,y+s*.019f,c*.019f,-.09f,y+s*.023f,c*.023f,.0012f);
                if(i%2==0) m.Rod(i%8==0?Bone:Steel,-.073f,y+s*.0316f,c*.0316f,-.061f,y+s*.0316f,c*.0316f,.00145f);
            }
            for(int side=-1;side<=1;side+=2)
            {
                float z=side*.034f;
                m.Box(grip,.009f,.193f,z,.064f,.026f,.003f,bevel:.001f);
                m.Box(stripe,-.006f,.196f,z*1.05f,.024f,.003f,.001f,0,0,0);
                for(int i=0;i<3;i++) m.Box(Bone,.012f+i*.006f,.193f,z*1.05f,.003f,.012f,.001f,0,-22,0);
                for(int i=0;i<5;i++) m.Box(dark,.043f,.183f+i*.006f,z,.017f,.003f,.005f,0,-9,.001f);
                if(close) for(int i=0;i<6;i++) m.Box(dark,.02f+i*.0013f,.077f+i*.009f,side*.0218f,.021f,.0028f,.002f,0,17,.0007f);
                if(close) for(int i=0;i<3;i++) m.Rod(cast,i==0?-.021f:.037f,i==1?.174f:.216f,side*.029f,i==0?-.021f:.037f,i==1?.174f:.216f,side*.032f,.0023f);
                m.Box(dark,.004f,.022f,side*.0414f,.088f,.021f,.002f);
                for(int i=0;i<3;i++) m.Box(shell,-.029f+i*.009f,.022f,side*.0426f,.005f,.013f,.001f,0,-20);
                for(int i=0;i<4;i++) m.Box(i<3?stripe:Iron,.013f+i*.007f,.022f,side*.0426f,.004f,.006f,.001f);
            }
            m.Tailor(id);
            return m.Finish("2688 | Cordless drill");
        }
    }
}
