using System;
using System.Collections.Generic;

namespace Tomorrow
{
    [Serializable]
    public sealed class Mount
    {
        public int id,kelvin=4200;
        public Site at;
        public string art="";
        public bool off;
        public int Product(State s) => s.inventory.items[id].product;
        public bool Electric(State s) => Product(s)==3001 || Product(s)==3002 || Product(s)==3004;
        public int Feed(State s)
        {
            if(!Electric(s)) return -1;
            int best=-1;
            for(int j=0;j<s.utilities.runs.Count;j++)
            {
                var run=s.utilities.runs[j];
                if(run.type!=LineType.Power || !run.Covers((int)at.x,(int)at.z)) continue;
                if(s.utilities.Powered(run.source)) return j;
                best=j;
            }
            return best;
        }
        public bool Lit(State s)
        {
            int k=Feed(s);
            return !off && k>=0 && s.utilities.Powered(s.utilities.runs[k].source);
        }
    }
    public sealed partial class State
    {
        public List<Site> partitions=new List<Site>();
        public List<Mount> mounts=new List<Mount>();
        public static bool Same(Site a,Site b) => a.x==b.x && a.z==b.z;
        static bool OnGrid(Site p) => p.x==(int)p.x && p.z==(int)p.z && p.turn>=0 && p.turn<4;
        public int Panel(Site p) => partitions.FindIndex(q=>Same(q,p));
        static bool Under(int i,Site q,Site p) => p.x>=q.x && p.z>=q.z && p.x<q.x+Layout.W(i,q) && p.z<q.z+Layout.D(i,q);
        bool Bare(Site p,int ignore=-1)
        {
            if(!Layout.Inside(p) || !OnGrid(p) || p.z<2 && p.x>=36 && p.x<40) return false;
            for(int i=0;i<Layout.Count;i++) if(i!=ignore && !Layout.Wall(i) && Under(i,sites[i],p)) return false;
            foreach(var mount in mounts) if(mount.Product(this)==3001 && Same(mount.at,p)) return false;
            return true;
        }
        bool FreeSide(int i,Site p)
        {
            if(partitions.Count==0 && mounts.Count==0) return true;
            bool Clear(int x,int z)
            {
                var cell=new Site(x,z);
                return Panel(cell)<0 && Bare(cell,i);
            }
            int l=(int)p.x,t=(int)p.z,r=l+Layout.W(i,p),d=t+Layout.D(i,p);
            for(int x=l;x<r;x++) if(Clear(x,t-1) || Clear(x,d)) return true;
            for(int z=t;z<d;z++) if(Clear(l-1,z) || Clear(r,z)) return true;
            return false;
        }
        public bool WallAt(Site p)
        {
            if(!OnGrid(p)) return false;
            if(!Layout.Inside(p)) return p.turn==0 && p.z==-1 && p.x>=0 && p.x<Layout.Columns && (p.x<36 || p.x>=40)
                || p.turn==2 && p.z==Layout.Rows && p.x>=0 && p.x<Layout.Columns
                || p.turn==1 && p.x==Layout.Columns && p.z>=0 && p.z<Layout.Rows
                || p.turn==3 && p.x==-1 && p.z>=0 && p.z<Layout.Rows;
            int n=Panel(p);
            return n>=0 && (partitions[n].turn&1)==(p.turn&1);
        }
        public static Site Across(Site p) => new Site(p.x+(p.turn==0?1:p.turn==2?-1:0),p.z+(p.turn==1?1:p.turn==3?-1:0),p.turn);
        public static bool Wide(int product) => product==3003 || product==3004;
        public bool Occupied(Site at,int skip=-1,int fixedLamp=-1)
        {
            for(int i=39;i<47;i++) if(i!=fixedLamp && Same(sites[i],at)) return true;
            foreach(var m in mounts) if(m.id!=skip && (Same(at,m.at) || Wide(m.Product(this)) && Same(at,Across(m.at)))) return true;
            return false;
        }
        public bool CanPlace(int i,Site p)
        {
            if(i<0 || i>=Layout.Count || !Layout.Fits(sites,i,p)) return false;
            if(Layout.Wall(i)) return WallAt(p) && !Occupied(p,-1,i);
            foreach(var q in partitions) if(Under(i,p,q)) return false;
            foreach(var m in mounts) if(m.Product(this)==3001 && Under(i,p,m.at)) return false;
            return Layout.Lamp(i) || FreeSide(i,p);
        }
        public bool CanBuild(Site p) => Bare(p) && Panel(p)<0 && partitions.Count<Layout.Rows*Layout.Columns;
        public bool CanHang(int id,Site p)
        {
            if(!inventory.Has(id) || !inventory.items[id].Type.Decor || !OnGrid(p) || Occupied(p,id)) return false;
            int product=inventory.items[id].product;
            if(product==3001)
            {
                if(!Layout.Inside(p) || Panel(p)>=0 || p.z<2 && p.x>=36 && p.x<40) return false;
                for(int j=0;j<Layout.Count;j++) if(Under(j,sites[j],p)) return false;
                return true;
            }
            return WallAt(p) && (!Wide(product) || WallAt(Across(p)) && !Occupied(Across(p),id));
        }
        bool InteriorValid()
        {
            if(partitions==null || mounts==null || mounts.Count>inventory.items.Count || partitions.Count>Layout.Rows*Layout.Columns) return false;
            var ids=new HashSet<int>(); var cells=new HashSet<int>();
            foreach(var m in mounts)
                if(m==null || !inventory.Has(m.id) || !ids.Add(m.id) || !inventory.items[m.id].Mounted || m.kelvin<2700 || m.kelvin>6500 || (!string.IsNullOrEmpty(m.art) && !Guid.TryParseExact(m.art,"N",out _))) return false;
            if(ids.Count!=inventory.items.FindAll(h=>h.Mounted).Count) return false;
            foreach(var p in partitions) if(!Bare(p) || !cells.Add(ServiceRun.Cell((int)p.x,(int)p.z))) return false;
            foreach(var m in mounts) if(!CanHang(m.id,m.at)) return false;
            for(int i=39;i<47;i++) if(!WallAt(sites[i])) return false;
            return true;
        }
    }
    public sealed partial class World
    {
        public bool WallStrip(Site a,Site b,bool remove)
        {
            if(!Layout.Inside(a) || !Layout.Inside(b)) return false;
            var strip=new List<Site>();
            bool lateral=(a.turn&1)==0;
            int dist=(int)(lateral?b.x-a.x:b.z-a.z);
            for(int j=0;j<=Math.Abs(dist);j++)
            {
                int d=Math.Sign(dist)*j;
                Site p=new Site(a.x+(lateral?d:0),a.z+(lateral?0:d),a.turn);
                if(remove)
                {
                    if(Data.Occupied(p)) return false;
                    if(Data.Panel(p)>=0) strip.Add(p);
                }
                else
                {
                    if(!Data.CanBuild(p)) return false;
                    strip.Add(p);
                }
            }
            if(strip.Count==0) return false;
            if(remove) foreach(var p in strip) Data.partitions.RemoveAt(Data.Panel(p));
            else
            {
                bool[] free=new bool[Layout.Count];
                for(int j=0;j<free.Length;j++) free[j]=Data.Accessible(j);
                Data.partitions.AddRange(strip);
                for(int j=0;j<free.Length;j++) if(free[j] && !Data.Accessible(j))
                {
                    Data.partitions.RemoveRange(Data.partitions.Count-strip.Count,strip.Count); return false;
                }
            }
            Changed?.Invoke("mount"); return true;
        }
        public bool Install(int id,Site p,string artwork)
        {
            if(!Data.CanHang(id,p) || !string.IsNullOrEmpty(artwork) && !Guid.TryParseExact(artwork,"N",out _)) return false;
            var h=Data.inventory.items[id];
            if(!Data.inventory.Reach(Data,h.place)) return false;
            var m=Data.mounts.Find(b=>b.id==id);
            if(m==null && h.Mounted) return false;
            if(m==null) { m=new Mount{id=id}; Data.mounts.Add(m); }
            m.at=p; m.art=artwork??"";
            Data.inventory.items[id]=new Holding{product=h.product,place=Inventory.Mount};
            Changed?.Invoke("mount"); return true;
        }
        public string Unmount(int id)
        {
            var m=Data.mounts.Find(a=>a.id==id);
            if(m==null) return "invalid";
            if(!Data.inventory.Arrival(m.Product(Data),out var h,Data.utilities)) return "cartFull";
            Data.inventory.items[id]=h; Data.mounts.Remove(m); Changed?.Invoke("mount"); return "storedDecor";
        }
    }
}
