using System;
using System.Collections.Generic;

namespace Tomorrow
{
    [Serializable]
    public sealed class ServiceRun
    {
        public const int Radius=6,MaxPoints=64;
        public int source,parent;
        public bool Junction(int cell)
        {
            if(cell<0 || cell>=Layout.Columns*Layout.Rows) return false;
            for(int k=1;k<points.Count;k++) if(Gap(points[k-1],points[k],X(cell),Z(cell))<=.26f) return true;
            return false;
        }
        public LineType type;
        public List<int> points=new List<int>();
        public static int Cell(int x,int y) => y*Layout.Columns+x;
        public static int X(int cell) => cell%Layout.Columns;
        public static int Z(int cell) => cell/Layout.Columns;
        public static int Origin(State s,int i)
        {
            var p=s.sites[i];
            int x=Math.Clamp((int)p.x+(Layout.W(i,p)-1)/2,0,Layout.Columns-1);
            int z=Math.Clamp((int)p.z+(Layout.D(i,p)-1)/2,0,Layout.Rows-1);
            return Cell(x,z);
        }
        public static float Gap(int a,int b,int x,int z)
        {
            float dx=X(b)-X(a),dz=Z(b)-Z(a),u=x-X(a),v=z-Z(a);
            float t=Math.Clamp((u*dx+v*dz)/Math.Max(1,dx*dx+dz*dz),0,1);
            u-=t*dx; v-=t*dz;
            return u*u+v*v;
        }
        public bool Covers(int x,int z)
        {
            for(int k=1;k<points.Count;k++) if(Gap(points[k-1],points[k],x,z)<=Radius*Radius) return true;
            return false;
        }
        public bool Covers(State s,int i)
        {
            var p=s.sites[i];
            for(int z=(int)p.z;z<p.z+Layout.D(i,p);z++) for(int x=(int)p.x;x<p.x+Layout.W(i,p);x++) if(Covers(x,z)) return true;
            return false;
        }
        public bool Valid(State s,int index)
        {
            if(source<0 || source>=Layout.Count || type<LineType.Power || type>LineType.Gasoline || type==LineType.Data) return false;
            if(!UtilityGrid.From(source,type) || !UtilityGrid.SocketAt(source,type)) return false;
            if(points==null || points.Count<2 || points.Count>MaxPoints || parent<0 || parent>index) return false;
            if(points[0]<0 || points[0]>=Layout.Columns*Layout.Rows) return false;
            if(parent!=0)
            {
                var trunk=s.utilities.runs[parent-1];
                if(trunk.source!=source || trunk.type!=type || !trunk.Junction(points[0])) return false;
            }
            for(int k=1;k<points.Count;k++) if(points[k]<0 || points[k]>=Layout.Columns*Layout.Rows || points[k]==points[k-1]) return false;
            return true;
        }
    }

    public sealed partial class UtilityGrid
    {
        public List<ServiceRun> runs=new List<ServiceRun>();
        [NonSerialized] List<Circuit> supplied;
        List<Circuit> Derived => supplied??(supplied=new List<Circuit>());
        public IEnumerable<Circuit> Links
        {
            get
            {
                foreach(var c in lines) yield return c;
                foreach(var c in Derived) yield return c;
            }
        }
        public bool HasOutlet(int i,LineType type) => !Mounted(i) && OutletCompatible(i,type);
        bool OutletCompatible(int i,LineType type)
        {
            if(!SocketAt(i,type) || !From(i,type)) return false;
            if(type<LineType.Water || Layout.Rack(i) || i==Hub) return true;
            if(i==Tank && (type==LineType.Water?gas:water)[i]>0) return false;
            foreach(var c in Links) if(c.type>=LineType.Water && (c.to==i || c.from==i && c.type!=type)) return false;
            foreach(var run in runs) if(run.source==i && run.type!=type) return false;
            return true;
        }
        public void Refresh(State s)
        {
            positions=s.sites;
            Derived.Clear();
            foreach(var run in runs)
            {
                if(Mounted(run.source)) continue;
                for(int i=0;i<Layout.Count;i++)
                {
                    if(!Compatible(run.source,i,run.type) || Mounted(i) || !run.Covers(s,i)) continue;
                    if(i!=Hub && run.type>=LineType.Water && runs.Exists(r=>r.source==i)) continue;
                    var c=new Circuit(run.source,i,run.type);
                    if(Check(s,c)==null) Derived.Add(c);
                }
            }
        }
        public string CanLay(State s,ServiceRun run)
        {
            if(run==null || !run.Valid(s,runs.Count) || run.parent==0 && run.points[0]!=ServiceRun.Origin(s,run.source)) return "needRoute";
            if(!s.Accessible(run.source)) return "noAccess";
            if(!HasOutlet(run.source,run.type)) return "directionBusy";
            foreach(var other in runs)
            {
                if(other.type!=run.type || other.source!=run.source || other.points.Count!=run.points.Count) continue;
                int k=0;
                while(k<run.points.Count && other.points[k]==run.points[k]) k++;
                if(k==run.points.Count) return "duplicate";
            }
            return null;
        }
        bool CheckRuns(State s)
        {
            if(runs==null) return false;
            Derived.Clear();
            for(int i=0;i<runs.Count;i++) if(runs[i]==null || !runs[i].Valid(s,i)) return false;
            foreach(var run in runs) if(!OutletCompatible(run.source,run.type)) return false;
            Refresh(s); return true;
        }
    }

    public sealed partial class World
    {
        public string Lay(ServiceRun run)
        {
            string failure=Data.utilities.CanLay(Data,run);
            if(failure!=null) return failure;
            Data.utilities.runs.Add(new ServiceRun { source=run.source,type=run.type,parent=run.parent,points=new List<int>(run.points) });
            ChangedGrid(); return "routePlaced";
        }
        public string Lift(int index)
        {
            var runs=Data.utilities.runs;
            if(index<0 || index>=runs.Count) return "invalid";
            foreach(var branch in runs) if(branch.parent==index+1) return "branchFirst";
            runs.RemoveAt(index);
            foreach(var branch in runs) if(branch.parent>index+1) branch.parent--; ChangedGrid(); return "disconnected";
        }
        void ChangedGrid()
        {
            Data.utilities.Refresh(Data);
            Changed?.Invoke("wiring");
        }
    }
}
