using System;
using System.Collections.Generic;

namespace Tomorrow
{
    [Serializable]
    public struct RackEntry
    {
        public int rack,layer,x,y,item;
        public int Depth => Layout.Kind(item)==Facility.Water?4:2;
        public int Width => (layer&1)==0?Depth:3;
        public int Height => (layer&1)==0?3:Depth;
        public bool Hits(int a,int b,int w,int h) => a<x+Width && x<a+w && b<y+Height && y<b+h;
        public static RackEntry At(int x,int y,int turn,int item) => new RackEntry{rack=Inventory.RackAt(x,y),x=x,y=y,layer=turn,item=item};
    }

    public sealed partial class UtilityGrid
    {
        public List<RackEntry> storage=new List<RackEntry>();
        public int Shelf(int i)
        {
            foreach(var entry in storage) if(entry.item==i) return entry.rack;
            return -1;
        }
        public bool Stored(int i) => Shelf(i)>=0;
        public static bool Packable(int i) => i==Tank || i>=13 && i<=20;
        public bool CanStore(RackEntry next,int limit=-1,int ignore=-1)
        {
            if(!Packable(next.item) || !Layout.Rack(next.rack) || next.layer<0 || next.layer>3 || next.x<0 || next.y<0 || next.x>Inventory.Columns-next.Width || next.y>Inventory.Rows-next.Height || next.rack!=Inventory.RackAt(next.x,next.y)) return false;
            if(sources==null || Array.IndexOf(sources,next.item)>=0) return false;
            for(int n=0;n<(limit<0?storage.Count:limit);n++)
            {
                if(n==ignore) continue;
                var e=storage[n];
                if(e.item==next.item || e.Hits(next.x,next.y,next.Width,next.Height)) return false;
            }
            return true;
        }
    }

    public sealed partial class World
    {
        public bool CanStow(RackEntry entry)
        {
            var u=Data.utilities;
            int index=u.storage.FindIndex(e=>e.item==entry.item);
            return u.CanStore(entry,-1,index) && Data.inventory.ClearForTank(entry) && (index>=0 || Data.Accessible(entry.item));
        }
        public string Stow(int rack,int layer,int x,int y,int item)
        {
            var entry=RackEntry.At(x,y,layer,item);
            if(rack!=Inventory.Depot && rack!=entry.rack || !CanStow(entry)) return "slotBlocked";
            var list=Data.utilities.storage;
            int index=list.FindIndex(e=>e.item==item);
            if(index<0) list.Add(entry); else list[index]=entry;
            ChangedGrid(); return "stored";
        }
        public string Retrieve(int index)
        {
            var list=Data.utilities.storage;
            if(index<0 || index>=list.Count) return "invalid";
            list.RemoveAt(index); ChangedGrid(); return "retrieved";
        }
    }
}
