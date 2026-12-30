using UnityEngine;
using static Tomorrow.Model;

namespace Tomorrow
{
    static class Structure
    {
        static readonly int zinc=FinishAs(0x818785,Plate),dark=FinishAs(0x282D2D,Plate),safety=FinishAs(0xC38339,Paint),bronze=FinishAs(0xA77243,Plate);
        public static void Reinforce(Model m,float length,bool exit)
        {
            int bays=Mathf.RoundToInt(length/4);
            float spacing=length/bays;
            for(int j=0;j<bays;j++)
            {
                float x=length*((j+.5f)/bays-.5f);
                for(int a=-1;a<=1;a+=2)
                {
                    m.Box(zinc,x+.127f*a,2,.191f,.024f,3.416f,.013f,bevel:0);
                    m.Box(Steel,x+.155f*a,.645f,.092f,.058f,.468f,.118f,bevel:0);
                    m.Box(Iron,x+.396f*a,3.422f,.095f,.836f,.122f,.148f,0,39*a,0);
                    m.Box(zinc,x+.396f*a,3.422f,.172f,.837f,.038f,.02f,0,39*a,0);
                    m.Box(Steel,x+.762f*a,3.704f,.091f,.418f,.055f,.282f,bevel:0);
                    for(int i=0;i<4;i++)
                    {
                        float y=i<2?.392f+i*.155f:3.527f+(i-2)*.132f;
                        m.Stud(dark,x+a*.136f,y,i<2?.231f:.216f,.037f);
                        m.Stud(zinc,x+a*.136f,y,i<2?.24f:.227f,.026f,0,.032f);
                    }
                    for(int i=0;i<5;i++) m.Stud(zinc,x+a*.086f,.917f+i*.558f,.19f,.019f);
                }
                if(j==bays-1 || exit && Mathf.Abs(x+spacing*.5f)<1.93f) continue;
                float mid=x+spacing*.5f;
                for(int side=-1;side<=1;side+=2)
                {
                    m.Box(dark,mid+side*.047f,2,.006f,.015f,3.37f,.013f,bevel:0);
                    m.Box(zinc,mid+side*.029f,2,.01f,.013f,3.37f,.014f,bevel:0);
                    for(int k=0;k<3;k++)
                    {
                        float bolt=mid+side*spacing*.332f,level=.801f+k*1.145f;
                        m.Stud(dark,bolt,level,.002f,.043f,0,.003f);
                        m.Stud(Steel,bolt,level,.005f,.029f,0,.004f);
                    }
                }
                m.Box(Iron,mid,3.725f,.17f,.405f,.268f,.056f,bevel:0);
                for(int a=-1;a<=1;a+=2) for(int b=-1;b<=1;b+=2) m.Stud(zinc,mid+a*.149f,3.725f+b*.077f,.198f,.026f);
                if(j%3!=1) continue;
                m.Box(Iron,mid,2.78f,.018f,1.208f,.65f,.069f,bevel:.018f);
                m.Box(Black,mid,2.78f,.056f,1.092f,.537f,.019f,bevel:0);
                for(int k=0;k<9;k++) m.Box(zinc,mid,2.56f+k*.055f,.087f,1.054f,.026f,.069f,bevel:0);
                for(int k=-1;k<=1;k++) m.Box(Steel,mid+k*.519f,2.78f,.124f,.031f,.539f,.027f,bevel:0);
                for(int k=-1;k<=1;k+=2) for(int a=-1;a<=1;a+=2) m.Stud(zinc,mid+.563f*k,2.78f+a*.285f,.055f,.018f);
            }
        }
        public static void Drainage(Model m)
        {
            for(int a=-1;a<=1;a+=2)
            {
                float z=a*(Layout.HalfZ-.349f);
                for(int j=-15;j<=15;j++)
                {
                    if(a==-1 && Mathf.Abs(j)<2) continue;
                    float x=j*2;
                    m.Box(Iron,x,.001f,z,1.991f,.004f,.32f,bevel:0);
                    m.Box(Rubber,x,.003f,z,1.851f,.002f,.242f,bevel:0);
                    for(int k=0;k<26;k++) m.Box(zinc,x-.895f+.0716f*k,.0045f,z,.032f,.003f,.239f,bevel:0);
                    for(int s=-1;s<=1;s+=2) m.Stud(Trim,x+.957f*s,.003f,z,.023f,1,.003f);
                }
                for(int i=-2;i<=2;i++)
                {
                    float x=a*(Layout.HalfX-2.49f),y=i*8.1f+.512f;
                    m.Box(dark,x,.001f,y,1.13f,.004f,1.178f,bevel:0);
                    m.Box(Steel,x,.003f,y,1.053f,.002f,1.102f,bevel:0);
                    for(int b=-1;b<=1;b+=2)
                    {
                        m.Box(Black,x,.004f,y+b*.34f,.312f,.002f,.094f,bevel:0);
                        m.Box(zinc,x,.0055f,y+b*.34f,.313f,.002f,.023f,bevel:0);
                        for(int k=-1;k<=1;k++) m.Stud(zinc,x+b*.478f,.004f,y+k*.498f,.026f,1,.002f);
                    }
                }
            }
        }
        public static void Airlock(Model m)
        {
            m.Box(Iron,0,5.974f,-15.127f,3.89f,.218f,.498f);
            m.Box(zinc,0,6.096f,-15.13f,4.21f,.054f,.578f);
            for(int s=-1;s<=1;s+=2)
            {
                m.Box(Steel,s*1.832f,3.022f,-15.024f,.201f,5.87f,.246f);
                m.Box(Iron,s*1.079f,4.713f,-15.092f,.229f,2.506f,.315f);
                m.Box(zinc,s*.976f,4.714f,-14.93f,.044f,2.49f,.048f);
                for(int j=0;j<12;j++)
                {
                    float y=3.68f+j*.192f;
                    m.Box(safety,s*1.086f,y,-14.927f,.2f,.066f,.019f,0,s*29);
                    m.Stud(Trim,s*.87f,y,-14.994f,.026f);
                }
                for(int j=0;j<3;j++)
                {
                    float y=3.88f+.756f*j;
                    m.Box(dark,s*.741f,y,-14.979f,.277f,.225f,.081f);
                    m.Can(zinc,s*.823f,y-.139f,-14.909f,.057f,.278f,24);
                    for(int k=-1;k<=1;k+=2)
                    {
                        m.Can(Black,s*.823f,y+.056f*k,-14.909f,.061f,.016f);
                        m.Stud(zinc,s*.649f,y+.069f*k,-14.935f,.019f);
                    }
                }
                m.Box(Steel,s*1.721f,4.031f,-14.684f,.082f,.93f,.088f);
                m.Box(Steel,s*1.721f,4.02f,-14.006f,.082f,.882f,.088f);
                m.Rod(safety,s*1.721f,4.467f,-14.962f,s*1.721f,4.467f,-13.96f,.045f);
                m.Rod(zinc,s*1.721f,3.996f,-14.962f,s*1.721f,3.996f,-13.96f,.026f);
                m.Box(Steel,s*1.77f,3.765f,-13.002f,.203f,.16f,4.15f);
                m.Box(zinc,s*1.77f,3.861f,-13.002f,.27f,.043f,4.15f);
                for(int j=0;j<11;j++) m.Stud(Trim,1.77f*s,3.884f,-14.87f+.379f*j,.032f,1);
                m.Box(zinc,s*1.78f,1.882f,-12.765f,.097f,3.583f,.16f);
                m.Box(Iron,s*1.747f,1.93f,-12.764f,.072f,3.578f,.082f);
            }
            m.Rod(Black,0,4.464f,-15.032f,0,4.464f,-14.878f,.154f);
            m.Rod(zinc,0,4.464f,-14.886f,0,4.464f,-14.765f,.077f);
            m.Hoop(safety,0,4.464f,-14.769f,.296f,.034f,0,48);
            for(int n=0;n<6;n++)
            {
                float a=n*Mathf.PI/3,x=Mathf.Cos(a)*.294f,y=Mathf.Sin(a)*.294f;
                m.Rod(bronze,0,4.464f,-14.769f,x,4.464f+y,-14.769f,.022f);
                m.Stud(Trim,x,4.464f+y,-14.743f,.014f);
            }
            m.Stud(Trim,0,4.464f,-14.727f,.056f,0,.043f);
            m.Box(Black,1.396f,4.557f,-15.154f,.345f,.611f,.318f);
            m.Box(zinc,1.396f,4.556f,-14.976f,.322f,.557f,.077f);
            m.Box(Black,1.396f,4.688f,-14.921f,.254f,.175f,.048f);
            m.Box(Led,1.396f,4.716f,-14.891f,.189f,.037f,.012f);
            for(int i=0;i<12;i++) m.Box(i==11?Olive:Iron,1.312f+i%3*.084f,4.531f-i/3*.065f,-14.914f,.063f,.042f,.053f,bevel:.008f);
            for(int k=0;k<9;k++) m.Rod(Iron,-.487f+.121f*k,5.741f,-14.747f,-.487f+.121f*k,5.893f,-14.747f,.008f);
            for(int j=0;j<7;j++) m.Box(zinc,0,3.605f,-14.857f+j*.094f,2.55f,.013f,.047f);
            for(int n=0;n<=24;n++)
            {
                float a=n*Mathf.PI/8,h=n*.15f,x=Mathf.Sin(a),z=Mathf.Cos(a);
                m.Can(Iron,0,h-.037f,-12.87f,.198f,.094f);
                m.Can(zinc,0,h+.042f,-12.87f,.203f,.02f);
                for(int j=0;j<7;j++)
                {
                    float r=.477f+.134f*j;
                    m.Box(zinc,r*x,h+.051f,-12.87f+r*z,.445f,.009f,.039f,-n*22.5f);
                }
                for(int s=-1;s<=1;s+=2) m.Stud(Iron,x*1.488f+s*.202f*z,h+.064f,-12.87f+z*1.488f-s*.202f*x,.021f,1);
                if(n==0 || n>=23) continue;
                float b=a+Mathf.PI/8;
                m.Rod(Steel,1.56f*x,h+.421f,-12.87f+1.56f*z,1.56f*Mathf.Sin(b),h+.571f,-12.87f+1.56f*Mathf.Cos(b),.021f);
                if(n%2==1) m.Can(Iron,1.56f*x,h+.012f,-12.87f+1.56f*z,.064f,.105f);
            }
            m.Can(zinc,0,4.54f,-12.87f,.164f,.056f);
        }
    }
}
