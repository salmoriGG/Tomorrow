using System.Globalization;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        readonly Weather weather=new Weather();
        int weatherFrame=-1;
        void WeatherTick()
        {
            if(weatherFrame==Time.frameCount) return;
            weatherFrame=Time.frameCount;
            weather.Tick();
        }
        void WeatherStop() => weather.Dispose();
        int WeatherRevision { get { WeatherTick(); return weather.Revision; } }
        static Color WeatherColor(float c)
        {
            if(c<0) return Color.Lerp(new Color32(118,130,234,255),new Color32(120,210,255,255),(c+30)/30);
            if(c<15) return Color.Lerp(new Color32(120,210,255,255),Aqua,c/15);
            if(c<28) return Color.Lerp(Aqua,Amber,(c-15)/13);
            return Color.Lerp(Amber,new Color32(250,100,93,255),(c-28)/14);
        }
        Color WeatherTint(int tile)
        {
            var atlas=Atlas;
            return atlas==null || (uint)tile>=(uint)atlas.Count?Color.clear:WeatherColor(weather.At(atlas,tile).Celsius);
        }
        void WeatherCard(float x,float y,float w,int tile)
        {
            WeatherTick();
            var atlas=Atlas;
            if(atlas==null || (uint)tile>=(uint)atlas.Count) return;
            Surface(R(x,y,w,156),19,Quiet);
            Glyph(Mark.Sun,x+24,y+25,18,Ice);
            Label(R(x+40,y+8,w-166,34),T("wxTitle"),15,Text,true);
            if(Button(R(x+w-118,y+9,106,32),T(weather.Enabled?"wxDisconnect":"wxConnect"),weather.Enabled)) weather.Connect(!weather.Enabled);
            if(!paint) return;
            var v=weather.At(atlas,tile);
            bool simulated=v.Source==Weather.Origin.Simulation,cached=v.Source==Weather.Origin.Cache;
            Dot(x+20,y+68,9,WeatherColor(v.Celsius));
            Label(R(x+31,y+47,79,40),v.Celsius.ToString("0",CultureInfo.InvariantCulture)+" °C",21,Text,true);
            Label(R(x+110,y+45,w-121,23),T("wx"+v.Condition),15,Ice,true);
            Label(R(x+110,y+67,w-121,20),T("wxWind")+"  "+v.WindKph.ToString("0",CultureInfo.InvariantCulture)+" km/h",13,Dim);
            Rule(x+14,y+92,w-28);
            string source=simulated?T("wxSim"):T(cached?"wxCache":"wxStation")+"  ·  NOAA METAR  "+v.Station;
            if(simulated && weather.Enabled) source+="  ·  "+T(weather.Loading?"wxLoading":weather.Failed?"wxFailed":"wxGap");
            Label(R(x+14,y+98,w-28,23),source,13,simulated || cached?Amber:Aqua,true);
            Label(R(x+14,y+121,w-28,23),v.Utc.ToString("yyyy-MM-dd  HH:mm 'UTC'",CultureInfo.InvariantCulture),13,Dim);
        }
    }
}
