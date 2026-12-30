using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Tomorrow
{
    public sealed class Product
    {
        public int id,w,h,section,family,source;
        public long reference;
        public string model,title,category,local,localGroup,sku,brand,group,description,localBrand,localFamily,localDescription,index;
        public int Slot => source==2282?0:source==2281?1:source==2280?2:source==2234?3:source==2298?4:source==2297?5:-1;
        public bool Chest => source==2349;
        public bool Decor => id>=3001 && id<=3005;
        public bool Food => id==3101 || id==3102;
        public int Width(int turn) => (turn&1)==0?w:h;
        public int Height(int turn) => (turn&1)==0?h:w;
        public bool Matches(string query) => index.IndexOf(query,StringComparison.OrdinalIgnoreCase)>=0;
        public long Quote(long tick) => Exchange.Value(this,tick);
    }
    public static class Exchange
    {
        public const int Interval=5;
        public static long Tick => DateTime.UtcNow.Ticks/TimeSpan.TicksPerSecond/Interval;
        static double Noise(int item,long period)
        {
            unchecked
            {
                uint x=(uint)item*0x85ebca6bu+(uint)period*0xc2b2ae35u+(uint)(period>>32);
                x=(x^(x>>16))*0x7feb352du;
                x=(x^(x>>15))*0x846ca68bu;
                return (x^(x>>16))/2147483648.0-1;
            }
        }
        static double Wave(int key,long tick,int span)
        {
            long i=tick/span;
            double k=(tick%span)/(double)span;
            return Noise(key,i)*(1-k)+Noise(key,i+1)*k;
        }
        public static long Value(Product p,long tick)
        {
            double volatility=p.section==7 || p.section==8 || p.section==44?1.48:p.section==0 || p.section==10?.72:1;
            double change=.105*Wave(71000+p.section,tick,180)+.072*Wave(72000+p.family,tick,34)+.043*Wave(p.source,tick,8)+.017*Noise(p.id+90000,tick);
            return Math.Max(1,(long)Math.Round(p.reference*(1+volatility*change)));
        }
        public static string Price(long cents,bool compact=false)
        {
            var locale=CultureInfo.InvariantCulture;
            if(compact && cents>=100000000000L) return (cents/100000000000d).ToString("0.##",locale)+" B";
            if(compact && cents>=100000000) return (cents/100000000d).ToString("0.##",locale)+" M";
            if(compact && cents>=1000000) return (cents/100000d).ToString("0.##",locale)+" K";
            return (cents/100m).ToString("#,##0.00",locale);
        }
    }
    public static class Catalog
    {
        public static readonly int[] Featured={2282,2281,2280,2234,2298,2297,2349,3001,3002,3003,3004,3005,3101,3102};
        public static readonly Dictionary<int,Product> All=new Dictionary<int,Product>();
        public static readonly List<Product> Sorted=new List<Product>();
        public static readonly Product[] Sections=new Product[47];
        public static void Load(string data,string translation)
        {
            All.Clear(); Sorted.Clear(); Array.Clear(Sections,0,Sections.Length);
            var codes=new HashSet<string>();
            foreach(string row in data.Split('\n'))
            {
                if(row.Length==0) continue;
                var t=row.TrimEnd('\r').Split('\t');
                if(t.Length!=14) throw new InvalidDataException("Market row");
                var p=new Product{id=int.Parse(t[0]),w=int.Parse(t[1]),h=int.Parse(t[2]),model=t[3],section=int.Parse(t[4]),category=t[5],title=t[6],sku=t[7],brand=t[8],group=t[9],description=t[10],reference=long.Parse(t[11]),family=int.Parse(t[12]),source=int.Parse(t[13])};
                if(!codes.Add(p.sku) || p.reference<=0 || p.w<1 || p.h<1 || p.w>8 || p.h>8 || p.model.Length==0 || p.description.Length==0) throw new InvalidDataException(p.sku);
                All.Add(p.id,p); Sections[p.section]=p;
                if(Array.IndexOf(Featured,p.id)<0) Sorted.Add(p);
            }
            if(All.Count!=365 || Array.Exists(Sections,p=>p==null)) throw new InvalidDataException("Incomplete market");
            for(int n=Featured.Length-1;n>=0;n--) Sorted.Insert(0,All[Featured[n]]);
            foreach(string row in translation.Split('\n'))
            {
                var t=row.TrimEnd('\r').Split('\t');
                if(t.Length!=6 || !int.TryParse(t[0],out int id) || !All.TryGetValue(id,out var p)) continue;
                p.localGroup=t[1]; p.local=t[2]; p.localBrand=t[3]; p.localFamily=t[4]; p.localDescription=t[5];
            }
            foreach(var p in Sorted) p.index=string.Join("\n",p.sku,p.title,p.brand,p.category,p.group,p.local,p.localGroup,p.localBrand,p.localFamily);
        }
    }
}
