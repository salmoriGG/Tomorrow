using System;

namespace Tomorrow
{
    public sealed class Foley
    {
        public const int Rate=44100,Tap=25,Pick=26,Land=27,Unseal=28,Inspect=29,Order=30,Denied=31,Ignition=32,Stop=33,Wire=34,Count=35;
        readonly float[] wave=new float[Rate*2];
        readonly Random rng;
        int filled;
        Foley(int key) { rng=new Random(9183+key*191); }
        void Layer(double at,double duration,double hz,double end,double level,double grit=0,double attack=.002,double fall=5,double flutter=0)
        {
            double phase=0,noise=0,low=0;
            int first=(int)(at*Rate),n=(int)(duration*Rate);
            filled=Math.Max(filled,first+n);
            for(int i=0;i<n;i++)
            {
                double t=i/(double)Rate,u=i/(double)n;
                double pitch=hz+(end-hz)*u;
                phase+=pitch*(Math.PI*2/Rate);
                noise+=Math.Min(.88,5*pitch/Rate)*(rng.NextDouble()*2-1-noise);
                low+=Math.Min(.48,pitch/Rate)*(noise-low);
                double env=Math.Min(1,t/attack)*Math.Min(1,(duration-t)/.014)*Math.Exp(-fall*u);
                double tone=Math.Sin(phase)+.175*Math.Sin(phase*2.013);
                double chop=flutter==0?1:.67+.33*Math.Sin(t*flutter*6.283185);
                wave[first+i]+=(float)(level*chop*env*(tone*(1-grit)+(noise-low)*grit*3.7));
            }
        }
        void Strike(double at,double f,double d,double v)
        {
            Layer(at,.032,4900,1100,.42*v,1,.00045);
            Layer(at,d,f,f*.982,.61*v,.03,.0008);
            Layer(at,d*.67,2.71*f,2.69*f,.26*v);
            Layer(at,d*.35,4.18*f,4.13*f,.18*v);
        }
        void Rub(double at,double time,double f,double end,double strength,double chatter=0)
        {
            Layer(at,time,f,end,strength,1,Math.Min(.041,time*.18),2,chatter);
        }
        void Slosh(double f,int count)
        {
            Rub(.021,.47,550,128,.55,12);
            for(int j=0;j<count;j++)
            {
                double p=f*(.66+rng.NextDouble());
                Layer(.049+j*.043+rng.NextDouble()*.037,.092,p,p*1.83,.37-.019*j,.048,.0035);
            }
        }
        void Make(int key)
        {
            switch(key)
            {
                case (int)Facility.Bench: Strike(0,574,.28,.87); Strike(.094,1107,.22,.63); Rub(.12,.12,3000,1100,.11); break;
                case (int)Facility.Intel: Strike(0,319,.08,.44); Rub(.016,.31,5600,800,.33,25); Layer(.115,.116,1410,874,.094,.41); break;
                case (int)Facility.Network: Rub(0,.54,640,1450,.41,38); Layer(.013,.46,151,204,.24,.2,.06,2,34); Strike(.21,1221,.046,.28); break;
                case (int)Facility.Trade: Strike(0,212,.105,.92); Rub(.018,.18,983,355,.56,43); Strike(.166,2150,.21,.29); break;
                case (int)Facility.Exchange: Strike(0,306,.19,.68); Strike(.069,882,.141,.59); Layer(.096,.104,2130,1800,.126,.03); break;
                case (int)Facility.Sofa: Rub(0,.368,815,298,.66,14); Layer(.035,.27,249,101,.24,.41,.049,3,11); break;
                case (int)Facility.Table: Strike(0,184,.134,.88); Strike(.039,327,.091,.37); Rub(.033,.154,731,204,.45); break;
                case (int)Facility.Bed: Rub(0,.47,2650,944,.48,6); Rub(.143,.353,1350,340,.53); Layer(.087,.36,102,69,.31,.29,.08,4,8); break;
                case (int)Facility.Lab: Strike(0,1953,.306,.41); Strike(.057,2411,.273,.38); Slosh(674,4); break;
                case (int)Facility.Washroom: Strike(0,684,.082,.27); Rub(.026,.462,4900,1184,.51,17); Slosh(920,7); break;
                case (int)Facility.Medical: Rub(0,.176,4630,1822,.36,49); Strike(.042,1420,.215,.52); Strike(.172,3012,.149,.32); break;
                case (int)Facility.Tank: Strike(0,128,.557,.81); Layer(.027,.539,82,79,.54,.1); Slosh(192,5); break;
                case (int)Facility.Cart: Rub(.008,.389,1117,278,.62,19); for(int i=0;i<4;i++) Strike(.02+i*.077,420+i*41,.108,.38); break;
                case (int)Facility.Water: Strike(0,360,.13,.49); Slosh(386,10); break;
                case (int)Facility.Fuel: Rub(0,.217,2632,433,.24,51); Strike(.01,172,.33,.85); Strike(.124,608,.28,.33); Slosh(96,4); break;
                case (int)Facility.Rack: Strike(0,246,.324,.86); Rub(.032,.206,2020,461,.32,38); Strike(.171,767,.251,.63); break;
                case (int)Facility.Light: Strike(0,1380,.054,.42); Strike(.039,637,.067,.68); Layer(.056,.18,120,115,.13,.31); break;
                case (int)Facility.Generator: Strike(0,117,.231,.94); Rub(.012,.291,562,169,.62,22); Strike(.126,442,.195,.51); break;
                case (int)Facility.Hub: for(int j=0;j<4;j++) Strike(j*.041,772+j*132,.072,.65-j*.09); break;
                case (int)Facility.Sconce: Strike(0,2214,.051,.41); Strike(.021,991,.092,.63); Rub(.026,.092,3900,2782,.13); break;
                case (int)Facility.Heater: Strike(0,456,.103,.7); Rub(.043,.667,721,1718,.32,8); Strike(.197,971,.235,.21); break;
                case (int)Facility.Cooler: Layer(0,.665,77,156,.42,.31,.112,2,17); Rub(.067,.661,281,1433,.44,24); break;
                case (int)Facility.Gear: Rub(0,.25,4510,1914,.43,78); Strike(.141,1312,.17,.55); Strike(.184,733,.201,.34); break;
                case (int)Facility.Kitchen: Strike(0,497,.32,.83); Strike(.077,1876,.36,.38); Rub(.113,.41,5014,2422,.22,51); break;
                case (int)Facility.Gym: Layer(0,.22,103,56,.96,.13); Strike(.037,285,.345,.72); Strike(.11,989,.325,.33); break;
                case Tap: Layer(0,.046,890,476,.38,.19,.0007); break;
                case Pick: Rub(0,.101,685,2912,.44); Strike(.019,788,.063,.41); break;
                case Land: Layer(0,.134,224,69,.95,.19); Strike(.024,450,.093,.36); break;
                case Unseal: Strike(0,711,.126,.61); Rub(.049,.28,322,973,.42,19); Strike(.224,162,.216,.81); break;
                case Inspect: Rub(0,.199,1020,3765,.33); Strike(.081,1393,.145,.39); break;
                case Order: Rub(0,.222,1820,810,.54,72); Strike(.137,1102,.23,.57); Strike(.193,2534,.297,.23); break;
                case Denied: Layer(0,.139,172,101,.59,.17,.003,3,29); break;
                case Ignition:
                    Strike(0,293,.09,.85);
                    for(int j=0;j<7;j++) Layer(.052+j*.092-j*j*.004,.153,153,53,.88,.23,.006);
                    Layer(.314,1.14,54,89,.65,.17,.082,2.5,23); Rub(.259,1.04,311,691,.39,31); break;
                case Stop: Layer(0,.718,87,32,.74,.24,.01,2,17); Rub(.017,.483,930,171,.39,15); Strike(.402,147,.17,.54); break;
                case Wire: Strike(0,518,.106,.73); Strike(.043,1294,.08,.45); Rub(.023,.085,5198,1333,.24); break;
                default: throw new ArgumentOutOfRangeException(nameof(key));
            }
        }
        public static float[] Render(int key)
        {
            var f=new Foley(key);
            f.Make(key);
            var result=new float[f.filled];
            float peak=.0001f;
            for(int i=0;i<result.Length;i++) peak=Math.Max(peak,Math.Abs(f.wave[i]));
            float gain=(key==Tap?.13f:key==Denied?.26f:.56f)/peak;
            for(int i=0;i<result.Length;i++) result[i]=f.wave[i]*gain;
            return result;
        }
    }
}
