using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class FacilityModels
    {
        static readonly int aqua=FinishAs(0x437773,Paint),cream=FinishAs(0xCDC5A8,Enamel),nickel=FinishAs(0xADC0BE,Chrome);
        static readonly int rust=FinishAs(0xAA4931,Paint),screen=FinishAs(0x193338,Plastic),pad=FinishAs(0x3B5555,Vinyl);

        static void Pull(Model m,float x,float y,float z,float w)
        {
            for(int s=-1;s<=1;s+=2) m.Box(Iron,x+s*w*.43f,y,z+.037f,.033f,.045f,.075f);
            m.Rod(nickel,x-w*.5f,y,z+.073f,x+w*.5f,y,z+.073f,.021f);
        }

        static void Panel(Model m,float x,float y,float z,int accent)
        {
            m.Box(Black,x,y,z,.362f,.184f,.051f);
            m.Box(screen,x-.052f,y,z+.028f,.208f,.119f,.011f);
            for(int k=0;k<6;k++) m.Box(k<4?accent:Steel,x-.128f+.03f*k,y-.019f+.006f*k,z+.035f,.019f,.035f+k*.011f,.005f);
            m.Rod(Trim,x+.115f,y,z+.025f,x+.115f,y,z+.069f,.046f);
            m.Box(Rubber,x+.121f,y+.015f,z+.07f,.008f,.035f,.004f,0,-23);
        }

        public static void Climate(Model m,bool heat)
        {
            int tint=heat?rust:aqua;
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(Iron,s*.892f,.102f,0,.191f,.196f,2.96f);
                for(int t=-1;t<=1;t+=2) m.Stud(Trim,s*.892f,.2f,t*1.379f,.049f,1,.023f);
                m.Box(Steel,s*.975f,.967f,-.919f,.106f,1.57f,.13f);
                m.Box(tint,s*.978f,1.002f,.83f,.098f,1.64f,.164f);
                m.Box(Iron,s*1.015f,1.037f,-.063f,.053f,1.075f,1.554f);
                for(int k=0;k<13;k++) m.Box(k%4==0?tint:Steel,s*1.055f,.575f+k*.078f,-.063f,.068f,.031f,1.427f);
                m.Rod(Trim,s*1.072f,1.706f,-.46f,s*1.072f,1.706f,.375f,.032f);
                for(int t=-1;t<=1;t+=2) m.Rod(Trim,s*.917f,1.706f,t*.417f-.042f,s*1.072f,1.706f,t*.417f-.042f,.032f);
            }
            m.Box(Steel,0,.253f,0,2.046f,.146f,2.524f);
            m.Box(heat?Iron:cream,0,1.057f,-.152f,1.944f,1.484f,1.98f,bevel:.085f);
            m.Box(Black,0,1.027f,.884f,1.896f,1.383f,.144f);
            m.Box(tint,0,1.805f,-.128f,2.027f,.095f,2.082f);
            Panel(m,0,.407f,.968f,heat?Gold:0x81CFCF);
            if(heat)
            {
                for(int k=0;k<10;k++)
                {
                    float x=-.765f+k*.17f;
                    m.Can(Copper,x,.609f,1.033f,.054f,.917f);
                    m.Can(0xD87A39,x,.671f,1.033f,.055f,.786f);
                    m.Box(rust,x,1.059f,1.135f,.034f,1.021f,.104f);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    float y=1.059f+s*.477f;
                    m.Rod(Trim,-.86f,y,1.033f,.86f,y,1.033f,.071f);
                    m.Box(Steel,0,y,1.184f,1.862f,.086f,.057f);
                }
                for(int k=0;k<9;k++) m.Box(Iron,0,.682f+k*.095f,1.205f,1.776f,.021f,.04f);
                for(int k=0;k<11;k++) m.Box(Black,0,1.857f,-.381f+k*.104f,1.712f,.014f,.063f);
                m.Can(Black,-.572f,1.849f,-.792f,.207f,.089f);
                m.Can(Steel,-.572f,1.933f,-.792f,.149f,.377f);
                m.Can(Trim,-.572f,2.252f,-.792f,.159f,.047f);
                for(int s=-1;s<=1;s+=2) m.Can(Black,-.572f+s*.116f,2.3f,-.792f,.023f,.096f);
                m.Rod(Iron,-.572f,2.391f,-.792f,-.572f,2.478f,-.792f,.227f,24,.054f);
            }
            else
            {
                for(int k=0;k<8;k++)
                {
                    float a=k*Mathf.PI*.25f;
                    m.Box(aqua,.346f*Mathf.Cos(a),1.104f+.346f*Mathf.Sin(a),1.004f,.467f,.159f,.071f,0,k*45+19,bevel:.031f);
                }
                m.Rod(nickel,0,1.104f,.96f,0,1.104f,1.113f,.138f);
                for(int k=1;k<=6;k++) m.Hoop(k==6?cream:Trim,0,1.104f,1.13f,k*.101f,k==6?.039f:.012f,0,44);
                for(int k=0;k<4;k++) m.Box(Steel,0,1.104f,1.152f,1.248f,.025f,.026f,0,k*45);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(Black,s*.777f,1.082f,.964f,.21f,1.046f,.053f);
                    for(int k=0;k<12;k++) m.Box(Trim,s*.777f,.622f+.083f*k,1.008f,.204f,.027f,.053f);
                    m.Box(Iron,s*.438f,1.858f,-.069f,.774f,.044f,1.653f);
                    for(int k=0;k<12;k++) m.Box(nickel,s*.438f,1.903f,-.779f+.128f*k,.723f,.056f,.034f);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                m.Can(Black,s*.597f,.325f,-1.289f,.165f,.134f);
                m.Can(heat?Copper:aqua,s*.597f,.461f,-1.289f,.131f,.739f);
                m.Can(Trim,s*.597f,1.198f,-1.289f,.142f,.042f);
                m.Flex(Copper,.04f,new Vector3(s*.597f,1.24f,-1.289f),new Vector3(s*.597f,1.749f,-1.289f),new Vector3(s*.366f,1.661f,-1.385f),new Vector3(s*.366f,1.661f,-1.083f));
            }
        }

        public static void Gear(Model m)
        {
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(Black,s*1.027f,.075f,0,.151f,.146f,2.251f);
                m.Box(Steel,s*1.027f,1.261f,-.746f,.104f,2.385f,.141f);
                m.Rod(Iron,s*1.027f,.125f,.862f,s*1.027f,.866f,-.746f,.044f);
                for(int k=0;k<10;k++) m.Stud(Black,s*1.027f,.698f+k*.168f,-.675f,.021f);
            }
            m.Box(Olive,0,1.301f,-.831f,1.98f,2.096f,.066f);
            m.Box(Wood,0,.205f,.028f,2.271f,.119f,1.393f);
            m.Box(Steel,0,2.321f,-.446f,2.262f,.114f,.998f);
            m.Rod(nickel,-1.038f,2.089f,-.404f,1.038f,2.089f,-.404f,.038f);
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.478f;
                int cloth=FinishAs(s<0?0x727754:0x525D66,Cloth);
                m.Box(Iron,s*1.026f,2.096f,-.557f,.069f,.093f,.469f);
                m.Hoop(Trim,x,2.081f,-.405f,.064f,.014f,2,20,-78,283);
                for(int t=-1;t<=1;t+=2)
                {
                    m.Rod(Wood,x,2.014f,-.405f,x+.371f*t,1.848f,-.405f,.029f);
                    m.Box(cloth,x+t*.218f,1.726f,-.406f,.161f,.385f,.284f,0,-t*9,bevel:.068f);
                }
                m.Box(cloth,x,1.329f,-.391f,.764f,.883f,.316f,bevel:.123f);
                m.Box(Olive,x,1.416f,-.224f,.567f,.504f,.094f,bevel:.04f);
                for(int k=0;k<5;k++) m.Box(cloth,x,1.244f+.076f*k,-.169f,.533f,.041f,.031f);
                m.Box(Rubber,x,1.084f,-.381f,.783f,.124f,.336f);
                for(int k=-1;k<=1;k++)
                {
                    m.Box(cloth,x+.229f*k,1.081f,-.146f,.202f,.262f,.131f);
                    m.Box(cloth,x+.229f*k,1.149f,-.072f,.206f,.102f,.025f);
                    m.Stud(Trim,x+.229f*k,1.128f,-.057f,.019f);
                }
                m.Box(s<0?Gold:Bone,x,1.665f,-.219f,.256f,.071f,.029f);
                m.Fit(Part.Boots,x,.265f,.145f,1.426f,s*12);
                m.Can(cloth,x,2.378f,-.394f,.294f,.058f);
                m.Rod(cloth,x,2.421f,-.394f,x,2.585f,-.394f,.261f,24,.202f);
                m.Rod(cloth,x,2.585f,-.394f,x,2.652f,-.394f,.202f,24,.096f);
                m.Box(Rubber,x,2.466f,-.15f,.391f,.114f,.086f);
                m.Box(screen,x,2.468f,-.098f,.347f,.079f,.028f);
            }
            m.Fit(Part.Toolbox,-.146f,.005f,.939f,1.16f,3);
        }

        static void Cabinet(Model m,float x,float z,float w,int count,int tint)
        {
            m.Box(Black,x,.098f,z,w-.095f,.189f,.797f);
            m.Box(Steel,x,.541f,z,w,.838f,.889f);
            for(int k=0;k<count;k++)
            {
                float u=x+w*((k+.5f)/count-.5f);
                m.Box(tint,u,.541f,z+.453f,w/count-.025f,.794f,.066f);
                Pull(m,u,.812f,z+.486f,.315f);
            }
            m.Box(nickel,x,.979f,z,w+.029f,.081f,1.012f);
        }

        static void Oven(Model m,float y,float h,bool microwave,bool steam)
        {
            const float x=-.881f;
            m.Box(steam?Steel:Black,x,y,-2.676f,.942f,h,.975f);
            m.Box(nickel,x,y,-2.178f,.91f,h-.024f,.038f);
            float u=microwave?x-.096f:x,v=microwave?y:y-.068f;
            m.Box(Black,u,v,-2.145f,microwave?.666f:.858f,microwave?h-.081f:h-.179f,.041f);
            m.Box(screen,u,v,-2.12f,microwave?.562f:.747f,microwave?h-.151f:h-.283f,.013f);
            for(int k=-1;k<=1;k++) m.Box(0x416065,u,v+k*.063f,-2.111f,microwave?.499f:.702f,.01f,.004f);
            if(microwave)
            {
                m.Rod(nickel,x+.201f,y-.173f,-2.081f,x+.201f,y+.173f,-2.081f,.024f);
                for(int s=-1;s<=1;s+=2) m.Box(Iron,x+.201f,y+s*.145f,-2.111f,.037f,.03f,.072f);
                m.Box(screen,x+.326f,y+.128f,-2.151f,.141f,.067f,.022f);
                for(int k=0;k<9;k++) m.Stud(k==8?rust:Steel,x+.287f+k%3*.04f,y-.113f+k/3*.056f,-2.157f,.016f);
            }
            else
            {
                Pull(m,x,y+h*.5f-.179f,-2.125f,.755f);
                Panel(m,x,y+h*.5f-.098f,-2.15f,steam?0x9AD2C8:Gold);
                for(int s=-1;s<=1;s+=2) m.Rod(Black,x+s*.313f,y+h*.5f-.083f,-2.161f,x+s*.313f,y+h*.5f-.083f,-2.099f,.041f);
                if(steam) m.Box(aqua,x,y-h*.5f+.055f,-2.116f,.403f,.027f,.026f);
            }
        }

        static void Range(Model m)
        {
            Cabinet(m,.495f,-2.683f,1.776f,3,aqua);
            m.Box(Black,.495f,1.034f,-2.676f,1.716f,.037f,.863f);
            for(int k=-1;k<=1;k++)
            {
                float x=.495f+.548f*k,z=k==0?-2.795f:-2.605f;
                m.Can(Steel,x,1.05f,z,.204f,.023f);
                m.Can(Black,x,1.073f,z,.119f,.035f);
                m.Hoop(Trim,x,1.092f,z,.152f,.013f,1);
                for(int s=-1;s<=1;s+=2)
                {
                    m.Box(Iron,x+s*.159f,1.102f,z,.147f,.066f,.031f);
                    m.Box(Iron,x,1.102f,z+s*.159f,.031f,.066f,.147f);
                }
                m.Can(Trim,.495f+k*.154f,1.049f,-2.337f,.053f,.045f);
                m.Box(Black,.495f+k*.154f,1.099f,-2.324f,.009f,.011f,.047f);
            }
            m.Rod(Copper,-.053f,1.136f,-2.605f,-.053f,1.246f,-2.605f,.169f,28,.24f);
            m.Can(Rubber,-.053f,1.246f,-2.605f,.219f,.005f);
            m.Rod(Black,-.053f,1.229f,-2.395f,.065f,1.286f,-2.005f,.027f);
            m.Can(nickel,.495f,1.136f,-2.795f,.193f,.307f);
            m.Can(Trim,.495f,1.446f,-2.795f,.211f,.022f);
            m.Can(Black,.495f,1.465f,-2.795f,.049f,.056f);
            for(int s=-1;s<=1;s+=2) m.Box(Black,.495f+s*.219f,1.37f,-2.795f,.119f,.04f,.127f);
            m.Box(Steel,.495f,1.668f,-3.178f,1.774f,1.467f,.075f);
            for(int k=0;k<8;k++) m.Box(Trim,.495f,1.101f+k*.144f,-3.136f,1.721f,.011f,.012f);
            m.Box(Iron,.495f,2.227f,-2.707f,1.823f,.154f,1.024f);
            m.Box(nickel,.495f,2.314f,-2.707f,1.857f,.063f,1.045f);
            for(int k=0;k<5;k++) m.Box(Steel,.495f,2.38f+k*.068f,-2.736f-k*.053f,1.741f-k*.208f,.071f,.903f-k*.107f,bevel:0);
            m.Box(nickel,.495f,2.916f,-2.948f,.684f,.502f,.474f);
            for(int k=0;k<11;k++) m.Box(Black,.495f,2.739f+k*.033f,-2.704f,.496f,.015f,.019f);
            for(int k=0;k<5;k++) m.Stud(k==4?rust:Trim,.883f+k*.086f,2.237f,-2.191f,.021f);
        }

        static void Sink(Model m)
        {
            m.Box(aqua,.861f,.492f,.226f,1.143f,.954f,.889f);
            m.Box(Steel,.861f,.966f,.226f,1.147f,.042f,.975f);
            m.Box(screen,.861f,.992f,.226f,.86f,.021f,.591f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(nickel,.861f+s*.476f,1.004f,.226f,.21f,.065f,.991f);
                m.Box(nickel,.861f,1.004f,.226f+s*.382f,.758f,.065f,.231f);
                m.Box(cream,.861f+s*.275f,.537f,.679f,.531f,.794f,.058f);
                Pull(m,.861f+s*.275f,.815f,.709f,.258f);
            }
            m.Can(Trim,.856f,1.003f,.226f,.071f,.008f);
            m.Can(Black,.856f,1.011f,.226f,.046f,.004f);
            m.Can(nickel,.861f,1.031f,-.146f,.042f,.337f);
            m.Hoop(nickel,.861f,1.367f,.021f,.167f,.027f,2,24,0,180);
            m.Can(Trim,.861f,1.291f,.188f,.038f,.077f);
            m.Rod(nickel,.863f,1.176f,-.146f,1.02f,1.197f,-.146f,.021f);
            m.Fit(Part.Cleaner,.463f,1.038f,-.169f,.855f,-17);
        }

        public static void Kitchen(Model m)
        {
            m.Box(Steel,-1.861f,1.135f,-2.667f,.987f,2.267f,1.065f,bevel:.082f);
            m.Box(cream,-1.861f,.48f,-2.093f,.962f,.795f,.158f);
            m.Box(cream,-1.861f,1.558f,-2.093f,.962f,1.31f,.158f);
            Pull(m,-1.861f,.736f,-2.015f,.721f);
            m.Box(Iron,-1.491f,1.544f,-1.981f,.043f,.749f,.091f);
            Panel(m,-1.96f,1.652f,-2.001f,0x9AD2C8);
            m.Box(Bone,-2.03f,1.297f,-2.006f,.219f,.256f,.008f,0,-9);
            m.Stud(rust,-2.058f,1.389f,-2,.029f);
            m.Box(Iron,-.881f,.118f,-2.679f,.881f,.235f,.855f);
            Oven(m,.603f,.744f,false,false);
            Oven(m,1.33f,.693f,false,true);
            Oven(m,1.957f,.551f,true,false);
            Range(m);
            Cabinet(m,1.896f,-2.683f,.971f,1,nickel);
            m.Box(Black,1.896f,.69f,-2.183f,.891f,.107f,.037f);
            for(int k=0;k<5;k++) m.Stud(k==0?aqua:Trim,1.994f+k*.062f,.693f,-2.164f,.017f);
            for(int k=0;k<9;k++) m.Box(Black,1.896f,.184f+.019f*k,-2.189f,.673f,.008f,.025f);
            for(int k=0;k<6;k++) m.Can(cream,1.868f,1.02f+k*.029f,-2.74f,.241f,.028f);
            m.Box(aqua,-1.861f,.531f,-.344f,1.023f,1.044f,2.337f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(cream,-1.861f,1.091f,-.344f+s*.581f,1.065f,.126f,1.147f);
                m.Box(Iron,-1.413f,1.182f,-.344f+s*.581f,.059f,.073f,.511f);
            }
            for(int k=0;k<11;k++) m.Box(Iron,-1.34f,.352f,-1.307f+k*.061f,.023f,.366f,.028f);
            Panel(m,-1.862f,.734f,.832f,0x9AD2C8);
            Cabinet(m,-.378f,.226f,1.329f,2,Olive);
            Sink(m);
            m.Box(Wood,-.372f,1.049f,.213f,.852f,.061f,.562f,-7);
            m.Box(nickel,-.419f,1.097f,.214f,.339f,.026f,.087f,14);
            m.Box(Rubber,-.145f,1.098f,.281f,.244f,.045f,.052f,14);
            Cabinet(m,-.531f,2.502f,3.507f,4,aqua);
            m.Box(Wood,-.531f,1.051f,2.502f,3.581f,.072f,1.073f);
            m.Can(Black,-1.764f,1.087f,2.447f,.277f,.076f);
            m.Rod(cream,-1.764f,1.153f,2.447f,-1.764f,1.481f,2.447f,.277f,32,.307f);
            m.Can(Iron,-1.764f,1.48f,2.447f,.312f,.033f);
            m.Rod(cream,-1.764f,1.512f,2.447f,-1.764f,1.603f,2.447f,.296f,28,.225f);
            Pull(m,-1.764f,1.612f,2.441f,.271f);
            Panel(m,-1.764f,1.32f,2.724f,Gold);
            for(int k=0;k<5;k++)
            {
                float x=.62f+k%3*.21f,z=2.286f+k/3*.234f,h=.187f+k%3*.057f;
                m.Can(k%2==0?Copper:Olive,x,1.089f,z,.078f,h);
                m.Can(Bone,x,1.132f,z,.079f,.083f);
                m.Can(Black,x,1.089f+h,z,.083f,.035f);
            }
            for(int k=0;k<3;k++) m.Rod(cream,-1.181f,1.089f+k*.083f,2.523f,-1.181f,1.213f+k*.083f,2.523f,.102f,24,.183f);
        }

        static void Press(Model m)
        {
            const float z=-2.149f;
            for(int s=-1;s<=1;s+=2)
            {
                float x=s*.785f;
                m.Box(Steel,x,.156f,z+.176f,.153f,.142f,1.681f);
                m.Box(Iron,x,1.237f,z,.128f,2.146f,.128f);
                m.Rod(Trim,x,.205f,z+.925f,x,.994f,z,.042f);
                for(int k=0;k<14;k++) m.Stud(Black,x,.704f+k*.109f,z+.064f,.023f);
                m.Box(rust,x,1.457f,z+.058f,.176f,.191f,.234f);
                m.Box(rust,x,1.561f,z+.167f,.165f,.144f,.031f);
                for(int k=0;k<3;k++)
                {
                    float u=s*(.949f+k*.096f);
                    m.Rod(k==0?rust:Rubber,u,1.612f,z+.108f,u+s*.09f,1.612f,z+.108f,.309f-k*.053f);
                }
                m.Rod(Trim,s*.32f,1.612f,z+.108f,s*.657f,1.612f,z+.108f,.036f);
            }
            m.Rod(nickel,-1.342f,1.612f,z+.108f,1.342f,1.612f,z+.108f,.028f);
            m.Box(Steel,0,.174f,z,1.603f,.123f,.107f);
            m.Box(Steel,0,2.249f,z,1.657f,.139f,.101f);
            m.Rod(Black,-.769f,2.169f,z+.229f,.769f,2.169f,z+.229f,.037f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Rod(Steel,s*.709f,2.232f,z,s*.709f,2.169f,z+.229f,.03f);
                m.Box(Iron,0,.323f,-1.402f+s*.758f,.138f,.456f,.127f);
                m.Box(Steel,0,.137f,-1.402f+s*.758f,.717f,.091f,.167f);
            }
            m.Box(Iron,0,.487f,-1.399f,.296f,.115f,2.074f);
            m.Box(pad,0,.618f,-1.698f,.538f,.176f,1.539f,bevel:.069f);
            m.Box(pad,0,.618f,-.616f,.551f,.176f,.544f,bevel:.062f);
        }

        static void Treadmill(Model m)
        {
            const float x=-2.258f;
            m.Box(Black,x,.219f,-1.419f,1.321f,.253f,2.991f);
            m.Box(Rubber,x,.354f,-1.394f,1.046f,.061f,2.766f);
            for(int k=0;k<32;k++) m.Box(0x30383A,x,.387f,-2.466f+k*.077f,.954f,.008f,.012f);
            m.Box(Steel,x,.399f,-2.659f,1.294f,.279f,.519f);
            for(int s=-1;s<=1;s+=2)
            {
                float u=x+s*.589f;
                m.Box(Trim,u,.363f,-1.291f,.118f,.092f,2.583f);
                m.Box(rust,u,.413f,-1.297f,.047f,.012f,2.467f);
                m.Rod(Iron,u,.341f,-2.425f,u,1.549f,-2.121f,.069f);
                m.Rod(Trim,u,1.298f,-2.181f,u,1.234f,-1.454f,.044f);
                m.Rod(Rubber,u,1.251f,-1.67f,u,1.218f,-1.274f,.055f);
            }
            m.Box(Iron,x,1.473f,-2.105f,1.339f,.35f,.307f);
            m.Box(screen,x,1.518f,-1.941f,.674f,.209f,.029f);
            for(int k=0;k<13;k++)
            {
                float h=.039f+.029f*(k%5);
                m.Box(aqua,x-.27f+.045f*k,1.444f+h*.5f,-1.921f,.035f,h,.013f);
            }
            for(int s=-1;s<=1;s+=2) m.Stud(s<0?rust:Olive,x+s*.476f,1.459f,-1.941f,.071f,0,.035f);
        }

        static void Cycle(Model m)
        {
            const float x=2.227f;
            for(int s=-1;s<=1;s+=2)
            {
                m.Rod(Iron,x-.519f,.153f,1.698f+s*.872f,x+.519f,.153f,1.698f+s*.872f,.061f);
                m.Rod(Iron,x,.154f,1.698f+s*.872f,x,.523f,1.728f,.055f);
                m.Rod(rust,x,.523f,1.728f,x,1.22f,1.662f+s*.512f,.066f);
                m.Hoop(Rubber,x+s*.089f,.611f,1.098f,.371f,.057f,2,36);
                m.Rod(Steel,x+s*.167f,.527f,1.728f,x+s*.167f,.527f+s*.204f,1.728f,.033f);
                m.Box(Black,x+s*.251f,.527f+s*.204f,1.728f,.224f,.058f,.174f);
            }
            m.Rod(Trim,x-.143f,.611f,1.098f,x+.143f,.611f,1.098f,.361f);
            m.Rod(Iron,x-.192f,.527f,1.728f,x+.192f,.527f,1.728f,.106f);
            m.Rod(nickel,x,1.185f,2.152f,x,1.35f,2.198f,.049f);
            m.Box(Rubber,x,1.386f,2.214f,.419f,.134f,.369f,bevel:.057f);
            m.Box(Rubber,x,1.371f,2.01f,.184f,.113f,.249f);
            m.Rod(Trim,x,1.191f,1.164f,x,1.541f,1.034f,.049f);
            m.Rod(Black,x-.485f,1.538f,1.034f,x+.485f,1.538f,1.034f,.037f);
            for(int s=-1;s<=1;s+=2) m.Rod(Rubber,x+s*.465f,1.538f,1.034f,x+s*.465f,1.621f,1.416f,.046f);
            Panel(m,x,1.581f,1.087f,Gold);
        }

        public static void Gym(Model m)
        {
            for(int j=0;j<8;j++) for(int i=0;i<8;i++)
                m.Box((i+j)%2==0?Rubber:FinishAs(0x293336,Vinyl),(i-3.5f)*.818f,.046f,(j-3.5f)*.818f,.81f,.092f,.81f,bevel:0);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(Gold,s*3.166f,.095f,0,.032f,.006f,6.367f);
                m.Box(Gold,0,.095f,s*3.166f,6.31f,.006f,.032f);
            }
            Press(m);
            Treadmill(m);
            Cycle(m);
            const float x=2.218f;
            m.Box(Iron,x,1.503f,-2.771f,.136f,2.822f,.155f);
            m.Box(Steel,x,2.85f,-2.092f,.155f,.157f,1.544f);
            m.Rod(Iron,x,2.227f,-2.77f,x,2.822f,-1.997f,.061f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Rod(Iron,x,.189f,-2.771f,x+s*.756f,.189f,-.694f,.081f);
                m.Rod(Trim,x,2.696f,-1.496f,x+s*.278f,2.24f,-1.496f,.021f);
            }
            m.Hoop(nickel,x,2.715f,-1.496f,.081f,.024f);
            m.Can(FinishAs(0x953F30,Vinyl),x,.675f,-1.496f,.345f,1.571f);
            for(int k=0;k<2;k++)
            {
                m.Can(Black,x,.678f+k*1.409f,-1.496f,.35f,.163f);
                m.Can(cream,x,.858f+k*1.175f,-1.496f,.347f,.037f);
            }
            m.Box(Black,-1.894f,.221f,1.371f,2.266f,.099f,.812f);
            for(int s=-1;s<=1;s+=2) m.Box(Steel,-1.894f+s*1.052f,.566f,1.371f,.095f,.939f,.68f);
            for(int j=0;j<2;j++)
            {
                float y=.362f+.461f*j;
                for(int s=-1;s<=1;s+=2) m.Box(Iron,-1.894f,y,1.371f+s*.204f,2.168f,.069f,.216f);
                for(int k=0;k<4;k++)
                {
                    float u=-2.612f+k*.478f;
                    m.Rod(nickel,u,y+.171f,1.111f,u,y+.171f,1.631f,.031f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        float z=1.371f+s*.205f;
                        m.Rod(j==0?Black:pad,u,y+.171f,z-.091f,u,y+.171f,z+.091f,.136f);
                        m.Stud(k==0?Gold:Trim,u,y+.171f,z+.092f,.044f);
                    }
                }
            }
            m.Box(pad,.203f,.112f,1.819f,1.112f,.038f,2.334f);
            m.Rod(aqua,-.353f,.238f,2.898f,.759f,.238f,2.898f,.132f);
            for(int k=0;k<3;k++)
            {
                float u=-2.681f+k*.648f;
                m.Can(k==0?rust:k==1?Olive:Steel,u,.097f,2.48f,.203f,.272f);
                m.Hoop(Black,u,.391f,2.48f,.142f,.034f,0,24,-26,232);
            }
        }
    }
}
