using System;

namespace Tomorrow
{
    public enum Facility { Bench, Intel, Network, Trade, Exchange, Sofa, Table, Bed, Lab, Washroom, Medical, Tank, Cart, Water, Fuel, Rack, Light, Generator, Hub, Sconce, Heater, Cooler, Gear, Kitchen, Gym }

    [Serializable]
    public struct Site
    {
        public float x,z;
        public int turn;
        public Site(float x,float z,int turn=0) { this.x=x; this.z=z; this.turn=turn; }
    }

    public static class Layout
    {
        public const int Columns=76,Rows=52,Count=60,Types=25,FirstLamp=29,Lamps=16,Generator=37,Hub=38,WallStart=39;
        public const float Cell=.83f,HalfX=Columns*Cell*.5f,HalfZ=Rows*Cell*.5f;
        static readonly int[] Width={3,3,3,3,2,2,2,3,5,5,5,2,3,2,2,3,1,2,1,1,3,3,3,6,8};
        static readonly int[] Depth={4,5,8,5,2,3,2,3,5,5,5,2,2,3,2,6,1,2,1,1,4,4,3,8,8};
        public static Facility Kind(int i) => i<13?(Facility)i:i<17?Facility.Water:i<21?Facility.Fuel:i<29?Facility.Rack:i<Generator?Facility.Light:i==Generator?Facility.Generator:i==Hub?Facility.Hub:i<47?Facility.Sconce:i<55?Facility.Rack:(Facility)(20+i-55);
        public static bool Rack(int i) => i>=21 && i<=28 || i>=47 && i<=54;
        public static int RackId(int k) => k<8?21+k:47+k-8;
        public static int Number(int i) => i<13?0:i<17?i-12:i<21?i-16:i<29?i-20:i<Generator?i-28:Wall(i)?i-WallStart+1:Rack(i)?i-38:0;
        public static bool Wall(int i) => i>=WallStart && i<47;
        public static bool Inside(Site p) => p.x>=0 && p.x<Columns && p.z>=0 && p.z<Rows;
        public static bool Lamp(int i) => i>=FirstLamp && i<Generator || Wall(i);
        public static int LightIndex(int i) => Wall(i)?i-WallStart+8:i-FirstLamp;
        public static int LightId(int k) => k<8?FirstLamp+k:WallStart+k-8;
        public static int[] Temperatures() => new[]{6000,3000,3000,6000,3000,6000,3000,6000,3500,4000,3500,4000,3500,4000,3500,4000};
        public static int W(int i,Site p) => ((p.turn&1)==0?Width:Depth)[(int)Kind(i)];
        public static int D(int i,Site p) => ((p.turn&1)==0?Depth:Width)[(int)Kind(i)];
        public static float X(int i,Site p) => (p.x+(W(i,p)-Columns)*.5f)*Cell;
        public static float Z(int i,Site p) => (p.z+(D(i,p)-Rows)*.5f)*Cell;
        public static Site Snap(int i,float x,float z,int turn)
        {
            var p=new Site(0,0,turn);
            if(Wall(i))
            {
                int gx=Math.Clamp((int)Math.Floor(x/Cell+Columns*.5),0,Columns-1);
                int gz=Math.Clamp((int)Math.Floor(z/Cell+Rows*.5),0,Rows-1);
                if(HalfX-Math.Abs(x)<HalfZ-Math.Abs(z)) return x>0?new Site(Columns,gz,1):new Site(-1,gz,3);
                return z>0?new Site(gx,Rows,2):new Site(gx,-1,0);
            }
            static int Align(float position,int count,int size)
            {
                int first=(int)Math.Floor(position/Cell+(count-size)*.5f+.5f);
                return Math.Abs(position)<=(count+1)*Cell*.5f?Math.Clamp(first,0,count-size):first;
            }
            p.x=Align(x,Columns,W(i,p));
            p.z=Align(z,Rows,D(i,p));
            return p;
        }
        static Site[] Original() => new[]
        {
            new Site(14,8),new Site(11,7),new Site(8,4),new Site(21,7),new Site(24,10),
            new Site(17,9),new Site(17,13),new Site(22,3),new Site(1,1),new Site(32,1),new Site(26,1),
            new Site(26,7),new Site(14,6),
            new Site(1,8),new Site(4,8),new Site(1,12),new Site(4,12),
            new Site(29,8),new Site(32,8),new Site(29,12),new Site(32,12),
            new Site(1,19),new Site(5,19),new Site(9,19),new Site(13,19),
            new Site(21,19),new Site(25,19),new Site(29,19),new Site(33,19),
            new Site(6,1),new Site(19,4,2),new Site(12,14,2),new Site(22,14,2),
            new Site(35,7,1),new Site(3,17),new Site(18,17),new Site(31,17),
            new Site(25,14),new Site(19,12)
        };
        public static Site[] Initial() => Expand(Original());
        public static Site[] Expand(Site[] old)
        {
            var next=new Site[Count];
            for(int i=47;i<Count;i++) next[i]=new Site(-50,-50);
            Array.Copy(Original(),next,WallStart);
            Array.Copy(old,next,old.Length);
            for(int i=0;i<WallStart;i++) { next[i].x+=19; next[i].z+=13; }
            for(int k=0;k<2;k++)
            {
                next[39+k]=new Site(22+k*31,-1,0);
                next[41+k]=new Site(Columns,14+k*23,1);
                next[43+k]=new Site(53-k*31,Rows,2);
                next[45+k]=new Site(-1,37-k*23,3);
            }
            for(int i=old.Length;i<WallStart;i++)
            {
                if(Fits(next,i,next[i]) && Accessible(next,i,next[i])) continue;
                bool placed=false;
                for(int z=0;z<Rows && !placed;z++) for(int x=0;x<Columns && !placed;x++)
                {
                    Site p=new Site(x,z);
                    if(!Fits(next,i,p) || !Accessible(next,i,p)) continue;
                    next[i]=p; placed=true;
                }
                if(!placed) return null;
            }
            return Extend(next);
        }
        public static Site[] Extend(Site[] old)
        {
            if(old==null || old.Length<47) return null;
            var next=new Site[Count];
            Array.Copy(old,next,47);
            for(int i=47;i<Count;i++) next[i]=new Site(-50,-50);
            Site[] locations={
                new Site(12,33),new Site(16,33),new Site(12,41),new Site(16,41),
                new Site(57,33),new Site(61,33),new Site(57,41),new Site(61,41),
                new Site(29,7),new Site(43,7),new Site(50,7),new Site(18,4),new Site(56,7)
            };
            int[] priority={59,58,47,48,49,50,51,52,53,54,55,56,57};
            bool[] free=new bool[Count];
            for(int j=0;j<47;j++) free[j]=Accessible(next,j,next[j]);
            foreach(int i in priority)
            {
                bool Try(Site p)
                {
                    if(!Fits(next,i,p) || !Accessible(next,i,p)) return false;
                    next[i]=p;
                    for(int k=0;k<Count;k++)
                    {
                        if(!free[k] || !Adjacent(next,i,k) || Accessible(next,k,next[k])) continue;
                        next[i]=new Site(-50,-50); return false;
                    }
                    return free[i]=true;
                }
                if(Try(locations[i-47])) continue;
                for(int z=1;z<Rows && !free[i];z++) for(int x=1;x<Columns && !free[i];x++) Try(new Site(x,z));
                if(!free[i]) return null;
            }
            return next;
        }
        static bool Inside(int x,int z) => x>=0 && x<Columns && z>=0 && z<Rows;
        static bool Overlap(float a,float b,float c,float d) => a<d && c<b;
        public static bool Fits(Site[] sites,int i,Site p)
        {
            if(Wall(i))
            {
                if(p.x!=(int)p.x || p.z!=(int)p.z || p.turn<0 || p.turn>3) return false;
                bool valid=p.turn==0 && p.z==-1 && (p.x<36 || p.x>=40) && Inside((int)p.x,0)
                    || p.turn==1 && p.x==Columns && Inside(0,(int)p.z)
                    || p.turn==2 && p.z==Rows && Inside((int)p.x,0)
                    || p.turn==3 && p.x==-1 && Inside(0,(int)p.z);
                if(!valid && !Inside(p)) return false;
                for(int j=WallStart;j<47;j++) if(j!=i && sites[j].x==p.x && sites[j].z==p.z) return false;
                return true;
            }
            if(i<0 || i>=Count || p.turn<0 || p.turn>3 || !Inside((int)p.x,(int)p.z) || p.x!=(int)p.x || p.z!=(int)p.z) return false;
            float r=p.x+W(i,p),b=p.z+D(i,p);
            if(r>Columns || b>Rows || (p.z<2 && Overlap(p.x,r,36,40))) return false;
            for(int j=0;j<Count;j++)
            {
                if(j==i) continue;
                Site q=sites[j];
                if(Overlap(p.x,r,q.x,q.x+W(j,q)) && Overlap(p.z,b,q.z,q.z+D(j,q))) return false;
            }
            return true;
        }
        public static bool Adjacent(Site[] sites,int i,int j)
        {
            if(i==j) return false;
            Site a=sites[i],b=sites[j];
            float r=a.x+W(i,a),d=a.z+D(i,a),u=b.x+W(j,b),v=b.z+D(j,b);
            return ((r==b.x || u==a.x) && Overlap(a.z,d,b.z,v)) || ((d==b.z || v==a.z) && Overlap(a.x,r,b.x,u));
        }
        public static bool Accessible(Site[] sites,int i,Site p)
        {
            if(Lamp(i)) return true;
            bool Free(int x,int z)
            {
                if(!Inside(x,z)) return false;
                for(int j=0;j<Count;j++)
                {
                    if(j==i) continue;
                    Site b=sites[j];
                    if(x>=b.x && z>=b.z && x<b.x+W(j,b) && z<b.z+D(j,b)) return false;
                }
                return true;
            }
            int l=(int)p.x,t=(int)p.z,r=l+W(i,p),d=t+D(i,p);
            for(int x=l;x<r;x++) if(Free(x,t-1) || Free(x,d)) return true;
            for(int z=t;z<d;z++) if(Free(l-1,z) || Free(r,z)) return true;
            return false;
        }
    }
}
