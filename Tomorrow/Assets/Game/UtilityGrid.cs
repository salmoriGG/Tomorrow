using System;
using System.Collections.Generic;

namespace Tomorrow
{
    public enum LineType { Power, Network, Data, Water, Gasoline }

    [Serializable]
    public struct Circuit
    {
        public int from,to;
        public LineType type;
        public Circuit(int from,int to,LineType type) { this.from=from; this.to=to; this.type=type; }
        public bool Includes(int i) => from==i || to==i;
        public int Other(int i) => from==i?to:from;
    }

    [Serializable]
    public sealed partial class UtilityGrid
    {
        public const int Engine=Layout.Generator,Hub=Layout.Hub,Infinite=-1,Tank=11;
        public List<Circuit> lines=new List<Circuit>();
        public int[] sources={Infinite,0,0,0,0,0};
        public int[] water=new int[Layout.Count],gas=new int[Layout.Count];
        public bool running;
        public UtilityGrid()
        {
            for(int i=13;i<=16;i++) water[i]=1840000;
            for(int i=17;i<=20;i++) gas[i]=860000;
        }
        public static int Capacity(int i,LineType type)
        {
            if(type!=LineType.Water && type!=LineType.Gasoline) return 0;
            bool wet=type==LineType.Water;
            if(i==Tank) return 550000;
            if(i==Hub) return 20000;
            if(i==0 || i==State.KitchenSite && wet || (wet?(i==2 || i>=8 && i<=10):i==Engine)) return 1000;
            if(wet && i>=13 && i<=16) return 1840000;
            if(!wet && i>=17 && i<=20) return 860000;
            return 0;
        }
        public int[] Fluid(LineType type) => type==LineType.Water?water:gas;
        public bool Mounted(int i) => i!=0 && (Array.IndexOf(sources,i)>=0 || Shelf(i)>=0);
        [NonSerialized] Site[] positions;
        public bool Suspended(Circuit link) =>
            Mounted(link.from) || Mounted(link.to) ||
            link.type==LineType.Data && (positions==null || !Layout.Adjacent(positions,link.from,link.to));
        public bool DataLinked(int a,int b)
        {
            int index=Find(a,b,LineType.Data);
            return index>=0 && !Suspended(lines[index]);
        }
        public static bool SocketAt(int i,LineType t)
        {
            if(t==LineType.Power || t==LineType.Network)
            {
                var socket=t==LineType.Power?Socket.Power:Socket.Ethernet;
                foreach(var port in Ports.For(Layout.Kind(i))) if(port.socket==socket) return true;
                return false;
            }
            if(t==LineType.Data)
            {
                foreach(var port in Ports.For(Layout.Kind(i))) if(port.socket==Socket.Data) return true;
                return false;
            }
            return Layout.Rack(i) || Capacity(i,t)>0;
        }
        public static bool From(int i,LineType type) => type==LineType.Power?i==Engine || i==Hub:type==LineType.Network?i==2 || i==Hub:type==LineType.Data || Layout.Rack(i) || Capacity(i,type)>1000;
        public static bool Into(int i,LineType type) => type==LineType.Power?i!=Engine:type==LineType.Network?i!=2:type==LineType.Data || !Layout.Rack(i);
        public static bool Compatible(int a,int b,LineType type)
        {
            if(a==b || a<0 || a>=Layout.Count || b<0 || b>=Layout.Count || !SocketAt(a,type) || !SocketAt(b,type)) return false;
            if(type==LineType.Data) return Ports.Link(Layout.Kind(a),Layout.Kind(b));
            return From(a,type) && Into(b,type);
        }
        public int Find(int i,int j,LineType type)
        {
            for(int n=0;n<lines.Count;n++) if(lines[n].type==type && lines[n].Includes(i) && lines[n].Includes(j)) return n;
            return -1;
        }
        public string Check(State s,Circuit c,int limit=-1)
        {
            int a=c.from,b=c.to;
            if(c.type<LineType.Power || c.type>LineType.Gasoline || !Compatible(a,b,c.type)) return "incompatible";
            if(limit<0 && (Mounted(a) || Mounted(b))) return "installed";
            if(c.type==LineType.Data)
            {
                if((a==0 || b==0) && s.benchLevel<Workshop.LinkLevel) return "linkLevel";
                if(limit<0 && !Layout.Adjacent(s.sites,a,b)) return "edgeRequired";
            }
            if(c.type==LineType.Water && c.Includes(Tank) && gas[Tank]>0 || c.type==LineType.Gasoline && c.Includes(Tank) && water[Tank]>0) return "mixed";
            for(int n=0;n<(limit<0?lines.Count+Derived.Count:limit);n++)
            {
                var other=n<lines.Count?lines[n]:Derived[n-lines.Count];
                if(other.type==c.type)
                {
                    if(other.Includes(a) && other.Includes(b)) return "duplicate";
                    if(c.type!=LineType.Data && other.to==b) return "occupiedPort";
                    if(c.type>=LineType.Water && (other.from==b && b!=Hub || other.to==a && a!=Hub)) return "directionBusy";
                }
                if(c.type>=LineType.Water && other.type>=LineType.Water && other.type!=c.type && c.Includes(Tank) && other.Includes(Tank)) return "mixed";
            }
            return null;
        }
        public bool HasInput(int i,LineType type,int from)
        {
            foreach(var c in Links) if(c.type==type && c.from==from && c.to==i) return true;
            return false;
        }
        public bool Powered(int i) => running && (i==Engine || HasInput(i,LineType.Power,Engine) || (HasInput(Hub,LineType.Power,Engine) && HasInput(i,LineType.Power,Hub)));
        public bool Online(int i) => Powered(2) && (i==2 || HasInput(i,LineType.Network,2) || (HasInput(Hub,LineType.Network,2) && HasInput(i,LineType.Network,Hub)));
        public bool Cooling => Powered(2) && water[2]>0;
        public bool Active(Circuit c)
        {
            if(Suspended(c)) return false;
            switch(c.type)
            {
                case LineType.Power: return Powered(c.from);
                case LineType.Network: return Online(c.from);
                case LineType.Data: return true;
                default: return Available(c.from,c.type)>0 && Fluid(c.type)[c.to]<Capacity(c.to,c.type);
            }
        }
        public int Available(int site,LineType medium)
        {
            if(site==Hub && !Powered(Hub)) return 0;
            var store=Fluid(medium);
            if(!Layout.Rack(site)) return store[site];
            int total=0;
            foreach(var e in storage) total+=store[e.item];
            return total;
        }
        int Withdraw(int site,LineType medium,int amount)
        {
            if(amount<=0 || site==Hub && !Powered(Hub)) return 0;
            var store=Fluid(medium);
            if(!Layout.Rack(site))
            {
                int taken=Math.Min(store[site],amount);
                store[site]-=taken;
                return taken;
            }
            int total=0;
            foreach(var e in storage)
            {
                int take=Math.Min(store[e.item],amount-total);
                store[e.item]-=take; total+=take;
                if(total==amount) break;
            }
            return total;
        }
        public bool MaterialFeed(int target)
        {
            bool source=false,branch=false;
            foreach(var link in lines)
            {
                if(link.type!=LineType.Data || Suspended(link)) continue;
                if(link.Includes(target) && Layout.Rack(link.Other(target))) return true;
                if(!link.Includes(Hub)) continue;
                source|=Layout.Rack(link.Other(Hub));
                branch|=link.Other(Hub)==target;
            }
            return source && branch && Powered(Hub);
        }
        public bool CanMount(int id) => !Mounted(id) && (id==Infinite || ((id>=17 && id<=20 || id==Tank) && gas[id]>0));
        public void Prime()
        {
            if(gas[Engine]>=1000) return;
            if(gas[Engine]>0)
                foreach(var c in Links)
                    if(c.type==LineType.Gasoline && c.to==Engine && !Suspended(c) && Available(c.from,c.type)>0) return;
            foreach(int source in sources)
            {
                if(source==0) continue;
                if(source==Infinite) { gas[Engine]=1000; break; }
                int fill=Math.Min(gas[source],1000-gas[Engine]);
                gas[source]-=fill; gas[Engine]+=fill;
            }
            if(gas[Engine]==0) running=false;
        }
        public void Advance(int minutes)
        {
            for(int tick=0;tick<minutes;tick++)
            {
                foreach(var c in Links)
                {
                    if(c.type<LineType.Water || Suspended(c)) continue;
                    int[] store=Fluid(c.type);
                    int demand=Capacity(c.to,c.type)-store[c.to];
                    store[c.to]+=Withdraw(c.from,c.type,Math.Min(demand,Capacity(c.to,c.type)>1000?5000:250));
                }
                if(Cooling) water[2]=Math.Max(0,water[2]-50);
                if(running)
                {
                    gas[Engine]=Math.Max(0,gas[Engine]-100);
                    Prime();
                }
            }
        }
        public bool Valid(State s)
        {
            if(sources==null || sources.Length!=6 || water==null || gas==null || water.Length!=Layout.Count || gas.Length!=Layout.Count || lines==null || lines.Count>96) return false;
            for(int i=0;i<Layout.Count;i++)
                if(water[i]<0 || water[i]>Capacity(i,LineType.Water) || gas[i]<0 || gas[i]>Capacity(i,LineType.Gasoline)) return false;
            if(storage==null || storage.Count>9) return false;
            for(int n=0;n<storage.Count;n++) if(!CanStore(storage[n],n)) return false;
            if((water[Tank]>0 && gas[Tank]>0) || (running && gas[Engine]==0)) return false;
            for(int j=0;j<6;j++)
            {
                int id=sources[j];
                if(id==0) continue;
                if(id!=Infinite && id!=Tank && (id<17 || id>20)) return false;
                if(id==Tank && water[id]>0 || Array.IndexOf(sources,id)!=j) return false;
            }
            for(int n=0;n<lines.Count;n++) if(Check(s,lines[n],n)!=null) return false;
            return CheckRuns(s);
        }
    }

    public sealed partial class World
    {
        public string Wire(Circuit c)
        {
            var u=Data.utilities;
            if(c.type!=LineType.Data || u.lines.Count>=96) return "needRoute";
            if(!Data.Accessible(c.from) || !Data.Accessible(c.to)) return "noAccess";
            string failure=u.Check(Data,c);
            if(failure!=null) return failure;
            u.lines.Add(c); ChangedGrid(); return "connected";
        }
        public string Unwire(int index)
        {
            var u=Data.utilities;
            if(index<0 || index>=u.lines.Count) return "invalid";
            u.lines.RemoveAt(index); ChangedGrid(); return "disconnected";
        }
        public string Supply(int slot,int source)
        {
            var u=Data.utilities;
            if(!Data.Accessible(UtilityGrid.Engine) || slot<0 || slot>=6) return "invalid";
            if(source!=0 && (u.sources[slot]!=0 || !u.CanMount(source) || (source>0 && !Data.Accessible(source)))) return "sourceBusy";
            u.sources[slot]=source;
            ChangedGrid(); return source==0?"removed":"installed";
        }
        public string EngineSwitch()
        {
            if(!Data.Accessible(UtilityGrid.Engine)) return "noAccess";
            var u=Data.utilities;
            if(!u.running)
            {
                u.Prime();
                if(u.gas[UtilityGrid.Engine]==0) return "supplyNeeded";
            }
            u.running=!u.running; ChangedGrid(); return u.running?"started":"stopped";
        }
        public string DrawSample(int i,LineType type)
        {
            if(!Data.Accessible(i) || UtilityGrid.Capacity(i,type)!=1000) return "invalid";
            int[] fluid=Data.utilities.Fluid(type);
            if(fluid[i]==0) return "emptyBuffer";
            fluid[i]=Math.Max(0,fluid[i]-250);
            if(i==UtilityGrid.Engine && Data.utilities.running) Data.utilities.Prime();
            ChangedGrid(); return "sampled";
        }
    }
}
