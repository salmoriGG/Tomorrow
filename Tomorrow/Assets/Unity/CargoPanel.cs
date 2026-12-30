using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        static readonly Color GridLine=new Color32(125,150,153,179),Border=new Color32(2,10,14,255);
        static bool InventorySite(int i) => i==0 || i==1 || i==3 || i==4 || i==6 || i==7 || i==12 || i==57 || i==58 || Layout.Rack(i);
        void CargoBar()
        {
            if(moving>=0) return;

            if(!warehouse && (directory || !InventorySite(selected) && !Carrying)) return;
            Collect();
            float x=18,y=height-134+lift*.25f;
            var strip=R(x,y,789,56);
            Pane(strip,21);
            for(int n=0;n<7 && n+7*inboxPage<arrivals.Count;n++)
            {
                int index=arrivals[n+7*inboxPage]; Product p=Inv.items[index].Type;
                var cell=R(x+6+n*51,y+4,48,48);
                Surface(cell,15,held==index?Edge:Quiet,2,Swell(cell));
                Icon(p,cell);
                if(held==index) Dot(cell.center.x,cell.yMax-4,5,Ice);
                if(cell.Contains(pointer))
                {
                    Surface(R(cell.x,y-31,236,28),13,Ink,1); Center(R(cell.x,y-31,236,28),Caption(p)+"   "+Size(p),13,Text);
                }
                if(Touch(cell) && !InspectCargo(index)) PickCargo(index);
            }
            if(arrivals.Count==0) Center(R(x,y,351,56),T("emptyInbox"),14,Dim);
            InboxPages(x+366,y+11,152);
            if(Carrying)
            {
                var p=Inv.items[held].Type;
                Label(R(x+531,y+1,243,25),Caption(p)+"    "+Size(p,orientation),13,Amber,true);
                if(p.Decor)
                {
                    if(Button(R(x+530,y+27,114,25),T("depotMount"),true))
                    {
                        int index=held; held=-1; Cancel(); StartMount(index);
                        return;
                    }
                }
                else if(Inv.items[held].place!=Inventory.Inbox)
                {
                    if(Button(R(x+530,y+27,114,25),T("takeBack"))) Drop(Inventory.Inbox,0,0,0);
                }
                else Label(R(x+531,y+26,111,26),T("placing"),12,Dim);
                if(Button(R(x+650,y+27,125,25),T("rotate")+" R")) orientation=(orientation+1)%4;
            }
            else Label(R(x+530,y,247,56),T("placeHelp"),13,Dim,false,TextAnchor.MiddleLeft,true);
        }
        Holding Target(int site,int layer,int x,int y)
        {
            var h=Inv.items[held]; h.place=site; h.turn=h.Installed?0:orientation;
            h.layer=layer; h.x=x; h.y=y; return h;
        }
        void Drop(int site,int layer,int x,int y)
        {
            if(!Carrying) return;
            var target=Target(site,layer,x,y);
            if(!world.Put(held,target)) { Notify("slotBlocked"); return; }
            if(held==openBox && target.place!=selected) BoxView(-1);
            held=-1;
        }
        void Outline(Rect a,Color c,float size)
        {
            Fill(R(a.x,a.y,a.width,size),c); Fill(R(a.x,a.yMax-size,a.width,size),c);
            Fill(R(a.x,a.y,size,a.height),c); Fill(R(a.xMax-size,a.y,size,a.height),c);
        }
        void GridItem(Rect a,int turn,Product p,string code,Color tint,bool picked)
        {
            Fill(a,new Color(tint.r,tint.g,tint.b,.22f));
            if(p!=null) Icon(p,R(a.x+2,a.y+2,a.width-4,a.height-4),turn);
            else Center(a,code,13,Text,true);
            for(float col=CellSize;col<a.width;col+=CellSize) Fill(R(a.x+col-1,a.y,1,a.height),new Color(.7f,.81f,.82f,.33f));
            for(float row=CellSize;row<a.height;row+=CellSize) Fill(R(a.x,a.y+row-1,a.width,1),new Color(.7f,.81f,.82f,.33f));
            Outline(a,Border,3);
            if(picked || a.Contains(pointer)) Outline(R(a.x+2,a.y+2,a.width-4,a.height-4),picked?Amber:Aqua,1.5f);
        }
        int lastCargo=-1;
        float lastTap;
        bool RepeatTap(int key)
        {
            bool twice=lastCargo==key && Time.unscaledTime-lastTap<.4f;
            lastCargo=twice?-1:key; lastTap=Time.unscaledTime;
            return twice;
        }
        void ShowCrate(int id)
        {
            if(!Inv.Reach(S,Inventory.Box+id)) { Notify("noAccess"); return; }
            if(held==id) held=-1;
            if(!warehouse && selected!=6 && selected!=Inventory.Cart) Warehouse(Inventory.Depot);
            tankOpen=-1; depotTab=0;
            Sound(Foley.Unseal); BoxView(openBox==id?-1:id);
        }
        void CargoGrid(Rect grid,int site,int layer,bool tanks=false,bool preview=false)
        {
            bool depot=site==Inventory.Depot;
            bool inside=grid.Contains(pointer) && (!depot || depotClip.Contains(pointer));
            int hot=-1,vessel=-1;
            for(int j=0;j<Inv.items.Count;j++)
            {
                var h=Inv.items[j];
                if(h.place!=site || h.layer!=layer) continue;
                var r=R(grid.x+h.x*CellSize+1,grid.y+h.y*CellSize+1,h.Width*CellSize-1,h.Height*CellSize-1);
                if(depot && !depotClip.Overlaps(r)) continue;
                GridItem(r,h.turn,h.Type,null,h.Type.Chest?Amber:Aqua,held==j);
                if(h.Type.Chest)
                {
                    var badge=R(r.x+6,r.y+6,55,21);
                    Fill(badge,Ink); Center(badge,"#"+(j+1),12,j==openBox?Ice:Amber,true);
                    if(j==openBox) Outline(r,Ice,2);
                }
                if(inside && r.Contains(pointer)) hot=j;
            }
            if(depot) foreach(var entry in S.utilities.storage)
            {
                var r=R(grid.x+entry.x*CellSize+1,grid.y+entry.y*CellSize+1,entry.Width*CellSize-1,entry.Height*CellSize-1);
                if(!depotClip.Overlaps(r)) continue;
                GridItem(r,0,null,"#"+entry.item,S.utilities.gas[entry.item]>0?Amber:Ice,tankHeld==entry.item);
                if(tankOpen==entry.item) Outline(r,Ice,2);
                if(inside && r.Contains(pointer)) vessel=entry.item;
            }
            if(preview || !inside) return;
            int x=(int)((pointer.x-grid.x)/CellSize),y=(int)((pointer.y-grid.y)/CellSize);
            bool pressed=Touch(grid);
            if(hot>=0 && pressed && !Inv.items[hot].Type.Chest && (!Carrying || held==hot) && tankHeld<0 && InspectCargo(hot)) return;
            if(hot>=0 && Inv.items[hot].Type.Chest && pressed)
            {
                if(RepeatTap(hot)) { ShowCrate(hot); return; }
                if(Carrying && held!=hot || warehouse && tankHeld>=0) return;
                PickCargo(hot); return;
            }
            if(vessel>=0 && pressed)
            {
                if(RepeatTap(-100-vessel))
                {
                    StationSound(vessel); tankHeld=-1; depotTab=1; BoxView(-1);
                    tankOpen=tankOpen==vessel?-1:vessel; return;
                }
                if(!Carrying && (tankHeld<0 || tankHeld==vessel))
                {
                    PickTank(vessel); return;
                }
                return;
            }
            if(depot && tankHeld>=0)
            {
                var next=RackEntry.At(x,y,tankTurn,tankHeld);
                x=Mathf.Min(x,Inventory.Columns-next.Width); y=Mathf.Min(y,Inventory.Rows-next.Height);
                next=RackEntry.At(x,y,tankTurn,tankHeld);
                bool valid=world.CanStow(next);
                Outline(R(grid.x+x*CellSize,grid.y+y*CellSize,next.Width*CellSize,next.Height*CellSize),valid?Aqua:Coral,3);
                if(pressed)
                {
                    string message=world.Stow(site,tankTurn,x,y,tankHeld);
                    Notify(message); if(message=="stored") tankHeld=-1;
                }
                return;
            }
            if(Carrying)
            {
                var h=Target(site,layer,x,y);
                int maxX=(int)(grid.width/CellSize)-h.Width,maxY=(int)(grid.height/CellSize)-h.Height;
                if(maxX>=0 && maxY>=0)
                {
                    h.x=x=Mathf.Min(x,maxX); h.y=y=Mathf.Min(y,maxY);
                }
                if(maxX<0 || maxY<0)
                {
                    Outline(grid,Coral,2);
                    if(pressed) Notify("slotBlocked");
                    return;
                }
                bool valid=Inv.CanMove(S,held,h);
                var a=R(grid.x+x*CellSize,grid.y+y*CellSize,h.Width*CellSize,h.Height*CellSize);
                Color shade=valid?Aqua:Coral;
                Fill(a,new Color(shade.r,shade.g,shade.b,.21f));
                Outline(a,shade,2); Icon(h.Type,a,h.turn);
                if(pressed) Drop(site,layer,x,y);
                return;
            }
            if(hot>=0 || vessel>=0)
            {
                string info;
                if(vessel>=0) info=TankLabel(vessel);
                else
                {
                    var item=Inv.items[hot];
                    info=Caption(item.Type)+"   "+Size(item.Type,item.turn)+"   "+(item.Type.reference==0?T("retiredParcel"):Exchange.Price(item.Type.Quote(Exchange.Tick),true)+" GP");
                }
                if(depot) depotTip=info;
                else
                {
                    var tip=R(Mathf.Min(width-250,pointer.x+15),pointer.y-36,242,31);
                    Surface(tip,15,Ink,1); Center(tip,info,13,Text);
                }
                if(pressed && hot>=0) PickCargo(hot);
            }
            else if(pressed) Notify("selectFirst");
        }
        void Equipment(int slot,float x,float y)
        {
            int index=-1;
            for(int i=0;i<Inv.items.Count;i++) if(Inv.items[i].place==selected && Inv.items[i].x==slot) { index=i; break; }
            var r=R(x,y,117,62);
            Product p=index>=0?Inv.items[index].Type:Catalog.All[Catalog.Featured[slot]];
            bool fits=Carrying && Inv.items[held].Type.Slot==slot;
            Surface(r,14,r.Contains(pointer)?Edge:Quiet,2,Swell(r));
            Center(R(x,y,117,26),Caption(p),13,Text,true);
            if(index>=0) Icon(p,R(x+39,y+20,39,39));
            else Center(R(x,y+23,117,35),T("vacant"),12,Dim);
            Surface(R(x+39,y+57,39,3),2,index>=0 && index==held?Amber:index>=0 || fits?Aqua:Edge,0);
            if(!Touch(r)) return;
            if(index>=0 && (!Carrying || held==index) && InspectCargo(index)) return;
            if(Carrying) Drop(selected,0,slot,0);
            else if(index>=0) PickCargo(index);
            else Notify("selectFirst");
        }
        void InsideChest(float x,float y)
        {
            Line(x,y,365,T("chestInside"),"6 x 6",Amber);
            var a=StorageGrid(x,y+48,6,6);
            CargoGrid(a,Inventory.Box+openBox,0);
            Copy(x+185,y+48,178,170,T("depotBoxHelp"),Dim,14);
            Copy(x,y+237,365,53,T("placeHelp"),Text);
            if(Button(R(x,y+310,365,42),T("closeChest"))) BoxView(-1);
        }
    }
}
