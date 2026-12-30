using System;

namespace Tomorrow
{
    public sealed class Prologue
    {
        public readonly struct Shot
        {
            public readonly int page,chapter,voice,start,duration;
            public readonly float from,to,x,y;
            public Shot(string line,int at)
            {
                var p=Array.ConvertAll(line.Split(' '),int.Parse);
                if(p.Length!=8 || p[0]<0 || p[0]>99 || p[1]<1 || p[2]<1 || p[3]<0 || p[4]<100 || p[5]<100 || p[6]<0 || p[6]>100 || p[7]<0 || p[7]>100) throw new FormatException("Invalid opening shot");
                page=p[0]; duration=p[1]; chapter=p[2]; voice=p[3]; start=at;
                from=p[4]*.01f; to=p[5]*.01f; x=p[6]*.01f; y=p[7]*.01f;
            }
        }
        readonly Shot[] shots;
        public readonly int Length;
        readonly float rate;
        public float Elapsed => Time/rate;
        public float Duration => Length/rate;
        public static bool ShortCut(string version) => Version.TryParse(version,out var v) && v.Build>=0 && v.Revision<0;
        public int Index { get; private set; }
        public int Count => shots.Length;
        public Shot Current => shots[Index];
        public float Time { get; private set; }
        public float Local => Time-Current.start;
        public bool Paused { get; set; }
        public Prologue(string text):this(text,false) { }
        public Prologue(string text,bool compact)
        {
            rate=compact?1.5f:1;
            var rows=text.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);
            shots=new Shot[rows.Length];
            for(int i=0;i<shots.Length;i++)
            {
                shots[i]=new Shot(rows[i],Length);
                Length=checked(Length+shots[i].duration);
            }
            if(Length<1 || Length>300) throw new FormatException("Opening duration out of range");
        }
        public bool Step(float seconds)
        {
            if(!Paused) Time+=Math.Max(0,seconds)*rate;
            if(Time>=Length) return false;
            while(Local>=Current.duration) Index++;
            return true;
        }
        public bool Move(int direction)
        {
            int next=Math.Max(0,Index+direction);
            if(next>=Count) return false;
            Index=next; Time=Current.start;
            return true;
        }
    }
}
