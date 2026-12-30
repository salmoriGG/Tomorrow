using System;
using System.Collections.Generic;

namespace Tomorrow
{
    public sealed class HexWorld
    {
        public readonly int Width,Height,Home;
        public int Count => Width*Height;
        readonly byte[] cells;
        readonly int[] parent,distance;
        public int Terrain(int i) => cells[4+5*i];
        public int River(int i) => cells[5+5*i];
        public int Site(int i) => cells[6+5*i];
        public int Elevation(int i) => (short)(cells[7+5*i]|cells[8+5*i]<<8);
        public float Latitude(int i) => (i/Width+.5f)*180f/Height-90;
        public float Longitude(int i) => (i%Width+.25f+.5f*(i/Width%2))*360f/Width-180;
        public bool Land(int i) => i>=0 && i<Count && Terrain(i)>1 && Terrain(i)!=10;
        public int Steps(int i) => distance[i];
        public int Index(int x,int y) => x>=0 && x<Width && y>=0 && y<Height?x+Width*y:-1;
        public int Adjacent(int i,int k)
        {
            int y=i/Width,x=i%Width;
            return Index(x+(k==0?1:k==3?-1:(y&1)-(k==2 || k==4?1:0)),y+(k==0 || k==3?0:k<3?1:-1));
        }
        public HexWorld(byte[] data)
        {
            if(data==null || data.Length<4) throw new ArgumentException("Missing atlas");
            Width=data[0]+256*data[1]; Height=data[2]+256*data[3];
            if(Width<2 || Height<2 || Width>4096 || Height>2048 || 4+Count*5!=data.Length) throw new ArgumentException("Invalid atlas size");
            cells=data; Home=-1;
            parent=new int[Count]; distance=new int[Count];
            for(int i=0;i<Count;i++)
            {
                if(Terrain(i)>15 || Site(i)>5 || River(i)>63 || (!Land(i) && Site(i)!=0)) throw new ArgumentException("Invalid terrain");
                if(Site(i)==1)
                {
                    if(Home!=-1) throw new ArgumentException("Duplicate shelter");
                    Home=i;
                }
                parent[i]=distance[i]=-1;
            }
            if(Home<0) throw new ArgumentException("No shelter");
            var queue=new Queue<int>();
            queue.Enqueue(Home); distance[Home]=0;
            while(queue.Count>0)
            {
                int i=queue.Dequeue();
                for(int k=0;k<6;k++)
                {
                    int n=Adjacent(i,k);
                    if(!Land(n) || distance[n]>=0) continue;
                    parent[n]=i; distance[n]=distance[i]+1; queue.Enqueue(n);
                }
            }
        }
        public void Route(int i,List<int> path)
        {
            path.Clear();
            if(i<0 || i>=Count || distance[i]<0) return;
            while(i>=0) { path.Add(i); i=parent[i]; }
            path.Reverse();
        }
    }
}
