using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Tomorrow
{
    public sealed class Weather : IDisposable
    {
        public const string Feed="https://aviationweather.gov/data/cache/metars.cache.csv.gz";
        public const string Terms="https://www.weather.gov/disclaimer";
        public enum Origin { Simulation, Station, Cache }
        public enum Sky { Clear, Clouds, Rain, Snow, Storm, Fog, Unknown }
        public struct Reading
        {
            public Origin Source;
            public Sky Condition;
            public float Celsius,WindKph;
            public string Station;
            public DateTime Utc;
        }
        const int Columns=432,Rows=216;
        const double Rad=Math.PI/180,Step=180.0/Rows,Radius=110.0/6371;
        static readonly CultureInfo English=CultureInfo.InvariantCulture;
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly Reading[] model=new Reading[Columns*Rows];
        Reading[] stations;
        Task<Reading[]> pending;
        CancellationTokenSource cancel;
        DateTime now,epoch,received;
        long next,retryAfter;
        bool failed;
        public int Revision { get; private set; }
        public bool Enabled { get; private set; }
        public bool Loading => Enabled && pending!=null;
        public bool Failed => Enabled && failed;

        public Weather() { Tick(); }
        public void Connect(bool value)
        {
            if(Enabled==value) return;
            Enabled=value;
            if(!value) cancel?.Cancel();
            Revision++;
            Tick();
        }
        public void Dispose()
        {
            Enabled=false;
            cancel?.Cancel();
            cancel?.Dispose();
            cancel=null;
        }
        public void Tick()
        {
            var utc=DateTime.UtcNow;
            var minute=new DateTime(utc.Ticks/TimeSpan.TicksPerMinute*TimeSpan.TicksPerMinute,DateTimeKind.Utc);
            if(now!=minute)
            {
                now=minute;
                epoch=now.AddMinutes(-(now.Minute%10));
                Revision++;
            }
            if(pending!=null && pending.IsCompleted)
            {
                var data=pending.Status==TaskStatus.RanToCompletion?pending.Result:null;
                if(pending.IsFaulted) _=pending.Exception;
                pending=null;
                cancel.Dispose(); cancel=null;
                failed=data==null;
                if(!failed) { stations=data; received=now; }
                Revision++;
            }
            if(!Enabled || pending!=null || clock.ElapsedMilliseconds<Math.Max(next,Interlocked.Read(ref retryAfter))) return;
            next=clock.ElapsedMilliseconds+600000;
            cancel=new CancellationTokenSource();
            var token=cancel.Token;
            pending=Task.Run(()=>Download(token));
        }
        async Task<Reading[]> Download(CancellationToken token)
        {
            using var client=new HttpClient(new HttpClientHandler { AllowAutoRedirect=false,UseCookies=false });
            client.MaxResponseContentBufferSize=2*1024*1024;
            client.Timeout=TimeSpan.FromSeconds(25);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Tomorrow-Weather/1.0");
            using var response=await client.GetAsync(Feed,token).ConfigureAwait(false);
            if(!response.IsSuccessStatusCode)
            {
                var retry=response.Headers.RetryAfter;
                var delay=retry?.Delta ?? (retry?.Date-DateTimeOffset.UtcNow) ?? TimeSpan.Zero;
                if(delay>TimeSpan.Zero) Interlocked.Exchange(ref retryAfter,clock.ElapsedMilliseconds+(long)delay.TotalMilliseconds);
                return null;
            }
            using var input=await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
            using var gzip=new GZipStream(input,CompressionMode.Decompress);
            using var csv=new MemoryStream();
            var bytes=new byte[16384];
            int n;
            while((n=gzip.Read(bytes,0,bytes.Length))>0)
            {
                token.ThrowIfCancellationRequested();
                if(csv.Length+n>6*1024*1024) throw new InvalidDataException();
                csv.Write(bytes,0,n);
            }
            csv.Position=0;
            using var reader=new StreamReader(csv);
            return Decode(reader,DateTime.UtcNow,token);
        }
        static bool Number(string value,float low,float high,out float result) =>
            float.TryParse(value,NumberStyles.Float,English,out result) && result>=low && result<=high;
        static Reading[] Decode(TextReader reader,DateTime utc,CancellationToken token)
        {
            string line;
            while((line=reader.ReadLine())!=null && !line.StartsWith("raw_text,station_id,observation_time,latitude,longitude,temp_c,",StringComparison.Ordinal)) { }
            if(line==null) return null;
            var header=line.Split(',');
            if(header.Length<29 || header[8]!="wind_speed_kt" || header[21]!="wx_string" || header[22]!="sky_cover" || header[28]!="sky_cover") return null;
            var result=new Reading[Columns*Rows];
            var nearest=new double[result.Length];
            int count=0;
            while((line=reader.ReadLine())!=null)
            {
                token.ThrowIfCancellationRequested();
                if(line.Length<32 || line.Length>4096) continue;
                int comma=line[0]=='"'?line.IndexOf("\",",StringComparison.Ordinal)+1:line.IndexOf(',');
                if(comma<=0) continue;
                var f=line.Substring(comma).Split(',');
                if(f.Length!=header.Length || f[1].Length<3 || f[1].Length>6) continue;
                bool safe=true;
                foreach(char c in f[1]) if(!(c>='A' && c<='Z' || c>='0' && c<='9')) safe=false;
                if(!safe || !DateTime.TryParse(f[2],English,DateTimeStyles.AssumeUniversal|DateTimeStyles.AdjustToUniversal,out var stamp) || stamp>utc || utc-stamp>TimeSpan.FromMinutes(90)) continue;
                if(!Number(f[3],-90,90,out float lat) || !Number(f[4],-180,180,out float lon) || !Number(f[5],-95,65,out float temp) || !Number(f[8],0,220,out float knots)) continue;
                var value=new Reading { Source=Origin.Station,Station=f[1],Utc=stamp,Celsius=temp,WindKph=knots*1.852f,Condition=Condition(f) };
                Place(result,nearest,lat,lon,value);
                count++;
            }
            return count==0?null:result;
        }
        static Sky Condition(string[] f)
        {
            string wx=f[21];
            if(wx.Contains("TS") || wx.Contains("SQ") || wx.Contains("FC")) return Sky.Storm;
            if(wx.Contains("SN") || wx.Contains("SG") || wx.Contains("PL")) return Sky.Snow;
            if(wx.Contains("RA") || wx.Contains("DZ")) return Sky.Rain;
            if(wx.Contains("FG") || wx.Contains("BR")) return Sky.Fog;
            if(wx.Length!=0) return Sky.Unknown;
            bool clear=false;
            for(int i=22;i<=28;i+=2)
            {
                string s=f[i];
                if(s=="SCT" || s=="BKN" || s=="OVC" || s=="FEW") return Sky.Clouds;
                if(s=="SKC" || s=="CLR" || s=="NSC" || s=="NCD") clear=true;
            }
            return clear?Sky.Clear:Sky.Unknown;
        }
        static void Place(Reading[] result,double[] nearest,double lat,double lon,Reading value)
        {
            int cy=(int)((lat+90)/Step),cx=(int)((lon+180)/Step);
            double a=Math.Sin(lat*Rad),b=Math.Cos(lat*Rad),limit=Math.Cos(Radius);
            for(int y=Math.Max(0,cy-2);y<=Math.Min(Rows-1,cy+2);y++)
            {
                double angle=((y+.5)*Step-90)*Rad;
                double offset=a*Math.Sin(angle),scale=b*Math.Cos(angle);
                double edge=(limit-offset)/Math.Max(1e-12,scale);
                if(edge>1) continue;
                int span=(int)Math.Ceiling(Math.Acos(Math.Max(-1,edge))/(Step*Rad));
                for(int i=cx-span;i<=cx+span;i++)
                {
                    int x=(i+Columns)%Columns,k=x+y*Columns;
                    double dot=offset+scale*Math.Cos(((x+.5)*Step-180-lon)*Rad);
                    if(dot<limit || dot<nearest[k] || dot==nearest[k] && result[k].Utc>=value.Utc) continue;
                    nearest[k]=dot;
                    result[k]=value;
                }
            }
        }
        public Reading At(HexWorld atlas,int tile)
        {
            int x=(tile%atlas.Width)*Columns/atlas.Width,y=(tile/atlas.Width)*Rows/atlas.Height;
            int k=x+y*Columns;
            if(Enabled && stations!=null)
            {
                var obs=stations[k];
                long age=now.Ticks-obs.Utc.Ticks;
                if(obs.Station!=null && age>=-TimeSpan.TicksPerMinute && age<=180*TimeSpan.TicksPerMinute)
                {
                    if(failed || age>90*TimeSpan.TicksPerMinute || now<received || now.Ticks-received.Ticks>12*TimeSpan.TicksPerMinute) obs.Source=Origin.Cache;
                    return obs;
                }
            }
            if(model[k].Utc!=epoch) model[k]=Simulate(x,y,epoch);
            var v=model[k];
            int terrain=atlas.Terrain(tile);
            bool water=terrain<=1 || terrain==10;
            if(!water) v.Celsius-=Math.Max(0,atlas.Elevation(tile))*.006f;
            if(terrain==4 || terrain==15) { v.Celsius+=4; if(v.Condition==Sky.Rain) v.Condition=Sky.Clouds; }
            if(terrain==8) v.Celsius=Math.Min(0,v.Celsius);
            if(v.Condition==Sky.Rain && v.Celsius<1) v.Condition=Sky.Snow;
            return v;
        }
        static Reading Simulate(int x,int y,DateTime utc)
        {
            double lat=((y+.5)*Step-90)*Rad,lon=((x+.5)*Step-180)*Rad;
            double hours=utc.TimeOfDay.TotalHours,day=(utc.DayOfYear-1+hours/24)/365.25;
            double t=(utc.Ticks/(double)TimeSpan.TicksPerHour)% (Math.PI*200);
            double front=Math.Sin(9*lon+4*lat-.13*t)+Math.Cos(17*lon-13*lat-.21*t)+.6*Math.Sin(31*lon+21*lat-.32*t);
            double season=-Math.Cos((day-.04)*Math.PI*2)*Math.Sin(lat)*15;
            double sun=Math.Cos((hours-14)*Math.PI/12+lon)*Math.Cos(lat);
            double temp=28-49*Math.Pow(Math.Abs(Math.Sin(lat)),2.5)+season+sun*4-front*2;
            var sky=front>2.1 && temp>10?Sky.Storm:front>1.12?Sky.Rain:front>-.35?Sky.Clouds:Sky.Clear;
            return new Reading { Source=Origin.Simulation,Condition=sky,Utc=utc,Celsius=(float)temp,WindKph=(float)(4+Math.Abs(front)*10+6*(1+Math.Sin(5*lon-7*lat-.18*t))) };
        }
    }
}
