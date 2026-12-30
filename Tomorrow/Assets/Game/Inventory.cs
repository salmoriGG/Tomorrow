using System;
using System.Collections.Generic;

namespace Tomorrow
{
    [Serializable]
    public struct Holding
    {
        public int product,place,layer,x,y,turn;
        public long marketQuote;
        public Product Type => DepotLegacy.Find(product);
        public int Width => Type.Width(turn);
        public int Height => Type.Height(turn);
        public bool Rack => place==Inventory.Depot;
        public bool Mounted => place==Inventory.Mount;
        public bool Installed => place==1 || place==3 || place==4 || place==7;
        public bool Hits(int a,int b,int w,int h) => a<x+Width && x<a+w && b<y+Height && y<b+h;
    }
    [Serializable]
    public sealed class Inventory
    {
        public const int Consumed=-2,Inbox=-1,Cart=12,Depot=90,Mount=91,Box=100,Limit=8192;
        public const int Columns=32,Rows=40,Cells=Columns*Rows;
        public List<Holding> items=new List<Holding>();
        public static int RackAt(int x,int y)
        {
            if(x<0 || y<0 || x>=Columns || y>=Rows) return -1;
            int index=y/10*4+x/8;
            return index<8?21+index:47+index-8;
        }
        public bool Upgrade() => items!=null && items.Count<=Limit && !items.Exists(h=>h.Type==null);
        public bool MigrateDepot(UtilityGrid grid)
        {
            if(grid?.storage==null || grid.storage.Count>9 || !Upgrade()) return false;
            var target=new Inventory{items=new List<Holding>(items)};
            var staging=new UtilityGrid{sources=grid.sources};
            var occupied=new uint[Rows];
            foreach(var tank in grid.storage)
            {
                if(tank.rack<21 || tank.rack>28 || !UtilityGrid.Packable(tank.item)) return false;
                int start=tank.rack-21;
                bool placed=false;
                for(int step=0;step<16 && !placed;step++)
                {
                    int zone=(start+step)%16;
                    for(int row=0;row<=7 && !placed;row++) for(int col=0;col<=8-tank.Depth;col++)
                    {
                        var entry=RackEntry.At(zone%4*8+col,zone/4*10+row,0,tank.item);
                        if(!staging.CanStore(entry)) continue;
                        staging.storage.Add(entry);
                        Mark(occupied,entry.x,entry.y,entry.Width,entry.Height);
                        placed=true; break;
                    }
                }
                if(!placed) return false;
            }
            var pending=new List<int>();
            for(int i=0;i<items.Count;i++)
            {
                var h=items[i];
                h.product=DepotLegacy.Convert(h.product);
                if(h.Type==null) return false;
                target.items[i]=h;
                if(Layout.Rack(h.place) || h.place==Inbox || h.place==Cart) pending.Add(i);
                else if(h.Rack) return false;
            }
            pending.Sort((a,b)=>{
                var p=target.items[a]; var q=target.items[b];
                int delta=q.Width*q.Height-p.Width*p.Height;
                return delta==0?a-b:delta;
            });
            foreach(int i in pending)
            {
                var h=target.items[i];
                h.layer=h.x=h.y=0; h.place=Depot;
                if(Place(occupied,ref h)) Mark(occupied,h.x,h.y,h.Width,h.Height);
                else h.place=Inbox;
                target.items[i]=h;
            }
            if(!target.Resize(staging)) return false;
            items=target.items; grid.storage=staging.storage;
            return true;
        }
        public bool Resize(UtilityGrid grid)
        {
            if(!Upgrade() || grid?.storage==null) return false;
            var moved=new List<int>();
            for(int i=0;i<items.Count;i++)
            {
                var h=items[i];
                if(h.place<0 || h.Mounted || h.Installed) continue;
                if(Bounds(h,grid))
                {
                    int j=0;
                    for(;j<i;j++)
                    {
                        var b=items[j];
                        if(b.place==h.place && b.layer==h.layer && b.Hits(h.x,h.y,h.Width,h.Height)) break;
                    }
                    if(j==i) continue;
                }
                h.place=Inbox; h.x=h.y=h.layer=0;
                items[i]=h; moved.Add(i);
            }
            if(!Valid(grid)) return false;
            var rows=new uint[Rows];
            foreach(var b in items) if(b.Rack) Mark(rows,b.x,b.y,b.Width,b.Height);
            foreach(var t in grid.storage)
            {
                if(t.x<0 || t.y<0 || t.x>Columns-t.Width || t.y>Rows-t.Height) return false;
                Mark(rows,t.x,t.y,t.Width,t.Height);
            }
            foreach(int i in moved)
            {
                var h=items[i];
                if(!Place(rows,ref h)) continue;
                h.place=Depot; items[i]=h;
                Mark(rows,h.x,h.y,h.Width,h.Height);
            }
            return true;
        }
        static uint Mask(int w) => uint.MaxValue>>(32-w);
        static void Mark(uint[] rows,int x,int y,int w,int height)
        {
            uint mask=Mask(w)<<x;
            for(int j=0;j<height;j++) rows[y+j]|=mask;
        }
        static bool Place(uint[] rows,ref Holding h)
        {
            int initial=h.turn;
            for(int turn=0;turn<2;turn++)
            {
                h.turn=(initial+turn)&3;
                int w=h.Width,d=h.Height;
                if(w>Columns || d>Rows) continue;
                for(int y=0;y<=Rows-d;y++)
                {
                    uint blocked=0;
                    for(int j=0;j<d;j++) blocked|=rows[y+j];
                    if(blocked==uint.MaxValue) continue;
                    for(int x=0;x<=Columns-w;x++)
                    {
                        if((blocked&(Mask(w)<<x))!=0) continue;
                        h.x=x; h.y=y; return true;
                    }
                }
                if(w==d) break;
            }
            h.turn=initial;
            return false;
        }
        public bool Arrival(int product,out Holding h,UtilityGrid grid=null)
        {
            h=new Holding{product=product,place=Depot};
            if(!Catalog.All.ContainsKey(product) || items.Count>=Limit && !items.Exists(a=>a.place==Consumed)) return false;
            var rows=new uint[Rows];
            foreach(var b in items) if(b.Rack) Mark(rows,b.x,b.y,b.Width,b.Height);
            if(grid!=null) foreach(var t in grid.storage) Mark(rows,t.x,t.y,t.Width,t.Height);
            return Place(rows,ref h);
        }
        public bool Has(int id) => id>=0 && id<items.Count;
        public int At(int place,int layer,int x,int y)
        {
            for(int i=0;i<items.Count;i++)
            {
                var a=items[i];
                if(a.place==place && a.layer==layer && a.Hits(x,y,1,1)) return i;
            }
            return -1;
        }
        public bool ClearForTank(RackEntry e)
        {
            foreach(var p in items) if(p.Rack && p.Hits(e.x,e.y,e.Width,e.Height)) return false;
            return true;
        }
        bool Bounds(Holding h,UtilityGrid grid)
        {
            if(h.marketQuote<0 || h.Type==null || h.turn<0 || h.turn>3 || h.layer<0 || h.x<0 || h.y<0) return false;
            if(h.place==Consumed) return h.Type.Food && h.layer==0 && h.x==0 && h.y==0 && h.turn==0;
            if(h.Mounted) return h.Type.Decor;
            if(h.layer>(h.place==58?2:0)) return false;
            if(h.place==Inbox) return h.x==0 && h.y==0;
            if(h.Installed) return h.Type.Slot>=0 && (h.Type.Slot>=3)==(h.place==7) && h.x==h.Type.Slot && h.y==0 && h.turn==0;
            int w=6,d=6;
            if(h.Rack)
            {
                w=Columns; d=Rows;
                foreach(var t in grid.storage) if(h.Hits(t.x,t.y,t.Width,t.Height)) return false;
            }
            else if(h.place>=Box)
            {
                int id=h.place-Box;
                if(!Has(id) || items[id].Type?.Chest!=true || h.Type.Chest) return false;
            }
            else if(h.place==57 || h.place==58 && h.layer==2) w=d=14;
            else if(h.place==58) { w=8; d=h.layer==1?16:8; }
            else if(h.place==6 || h.place==Cart) w=d=8;
            else if(h.place!=0) return false;
            return h.x<=w-h.Width && h.y<=d-h.Height;
        }
        public bool Valid(UtilityGrid grid)
        {
            if(items==null || items.Count>Limit || grid?.storage==null) return false;
            var occupied=new HashSet<int>();
            foreach(var h in items)
            {
                if(!Bounds(h,grid)) return false;
                if(h.place==Consumed || h.place==Inbox || h.Mounted) continue;
                int slot=(h.place*4+h.layer)*Cells;
                if(h.Installed) { if(!occupied.Add(slot+h.x)) return false; continue; }
                for(int y=0;y<h.Height;y++) for(int x=0;x<h.Width;x++) if(!occupied.Add(slot+Columns*(h.y+y)+h.x+x)) return false;
            }
            return true;
        }
        public bool Reach(State s,int place)
        {
            if(place==Inbox || place==Depot || place==Mount) return true;
            if(place<Box) return s.Accessible(place);
            int id=place-Box;
            return Has(id) && items[id].Type?.Chest==true && items[id].place<Box && Reach(s,items[id].place);
        }
        public bool CanMove(State s,int id,Holding h)
        {
            if(!Has(id) || h.product!=items[id].product || !Bounds(h,s.utilities) || !Reach(s,items[id].place) || !Reach(s,h.place)) return false;
            if(items[id].Mounted || h.Mounted) return false;
            if(h.place==Inbox) return true;
            for(int i=0;i<items.Count;i++)
            {
                var b=items[i];
                if(i==id || b.place!=h.place || b.layer!=h.layer) continue;
                if(h.Installed?b.x==h.x:b.Hits(h.x,h.y,h.Width,h.Height)) return false;
            }
            return true;
        }
    }
    public sealed partial class World
    {
        public int Buy(int product) => Order(product,Exchange.Tick);
        public int Order(int product,long tick)
        {
            var list=Data.inventory.items;
            if(!Data.inventory.Arrival(product,out var h,Data.utilities)) return -1;
            h.marketQuote=h.Type.Quote(tick);
            int id=list.FindIndex(a=>a.place==Inventory.Consumed);
            if(id<0) { id=list.Count; list.Add(h); }
            else list[id]=h;
            Changed?.Invoke("delivery"); return id;
        }
        public bool Put(int id,Holding target)
        {
            if(!Data.inventory.CanMove(Data,id,target)) return false;
            target.marketQuote=Data.inventory.items[id].marketQuote;
            Data.inventory.items[id]=target; Changed?.Invoke("inventory"); return true;
        }
    }
}
