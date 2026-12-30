using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        bool warehouse;
        int depotRow,depotTab,tankOpen=-1,tankHeld=-1,tankTurn,boxPage;
        Rect depotClip;
        string depotTip;
        void Warehouse(int site)
        {
            Cancel(); Sound((int)Facility.Rack); warehouse=true; lastCargo=tankHeld=tankOpen=-1;
            depotTab=0; GUI.FocusControl(null);
            if(Layout.Rack(site)) depotRow=(Layout.Number(site)-1)/4*10;
        }
        string Capacity(int site)
        {
            int used=0;
            foreach(var h in Inv.items) if(h.place==site) used+=h.Width*h.Height;
            if(site==Inventory.Depot) foreach(var e in S.utilities.storage) used+=e.Width*e.Height;
            return used+" / "+(site==Inventory.Depot?Inventory.Cells:site==Inventory.Cart?64:36);
        }
        string TankLabel(int i) => Name(i)+"   /   "+Liters(S.utilities.water[i]+S.utilities.gas[i])+" L";
        void PickTank(int i)
        {
            held=-1; tankTurn=0; tankHeld=tankHeld==i?-1:i;
            foreach(var v in S.utilities.storage) if(v.item==i) tankTurn=v.layer;
        }
        void DepotMap(float x,float y,float unitSize)
        {
            var area=R(x,y,Inventory.Columns*unitSize,Inventory.Rows*unitSize);
            Fill(area,Quiet);
            foreach(var h in Inv.items) if(h.Rack) Fill(R(x+h.x*unitSize+1,y+h.y*unitSize+1,h.Width*unitSize-1,h.Height*unitSize-1),h.Type.Chest?Amber:Ice);
            foreach(var t in S.utilities.storage) Fill(R(x+t.x*unitSize+1,y+t.y*unitSize+1,t.Width*unitSize-1,t.Height*unitSize-1),Aqua);
            for(int j=0;j<=4;j++)
            {
                Fill(R(x+j*8*unitSize,y,1,area.height),Hairline);
                Fill(R(x,y+j*10*unitSize,area.width,1),Hairline);
            }
            if(Touch(area)) { depotRow=(int)((pointer.y-y)/unitSize); Fold(()=>{ Shop(false); Warehouse(Inventory.Depot); }); }
        }
        void WarehousePanel()
        {
            Scrim(.48f);
            float x=(width-1248)*.5f,y=16+lift;
            Pane(R(x,y,1248,63),26);
            Glyph(Mark.Box,x+30,y+31,22,Ice);
            Label(R(x+56,y+5,166,53),T("warehouse")+"   K",19,Text,true);
            Label(R(x+221,y+6,184,51),Capacity(Inventory.Depot),17,Aqua,true);
            Label(R(x+410,y+5,524,53),T("depotSummary"),14,Dim,true);
            if(Button(R(x+928,y+12,141,39),T("market")+"    M")) { Cancel(); Shop(true); return; }
            if(Button(R(x+1077,y+12,154,39),T("done")+"    Esc")) { Fold(Cancel); return; }
            int rows=Mathf.Clamp(Mathf.FloorToInt((height-234)/CellSize),12,Inventory.Rows);
            float gh=rows*CellSize,gw=Inventory.Columns*CellSize;
            int last=Inventory.Rows-rows;
            y+=74;
            Pane(R(x,y,953,gh+72),25);
            float gx=x+15,gy=y+48;
            var window=R(gx,gy,gw+2,gh+2);
            var ev=Event.current;
            if(ev.type==EventType.ScrollWheel && window.Contains(pointer)) { depotRow+=Mathf.RoundToInt(ev.delta.y); ev.Use(); }
            depotRow=Mathf.Clamp(depotRow,0,last);
            var rail=R(x+924,gy,13,gh);
            float thumb=gh*rows/Inventory.Rows;
            if(Touch(Grow(rail,6,1))) slider=20;
            if(slider==20 && last>0)
            {
                depotRow=Mathf.RoundToInt(Mathf.Clamp01((pointer.y-gy-thumb*.5f)/(gh-thumb))*last);
                if(!handDown) slider=-1;
            }
            Surface(rail,6,Quiet); Surface(R(rail.x,gy+(gh-thumb)*depotRow/Mathf.Max(1,last),rail.width,thumb),6,Ice,2);
            var original=pointer;
            depotClip=R(0,0,gw,gh); depotTip=null;
            GUI.BeginGroup(window);
            pointer-=window.position;
            var board=StorageGrid(0,-depotRow*CellSize,Inventory.Columns,Inventory.Rows);
            CargoGrid(board,Inventory.Depot,0);
            GUI.EndGroup(); pointer=original;
            Label(R(gx,y+6,237,35),"32 × 40     /     "+(depotRow+1).ToString("00")+" – "+(depotRow+rows),14,Text,true);
            Label(R(gx+238,y+6,655,35),depotTip??T("depotHint"),14,depotTip!=null?Amber:Dim,false,TextAnchor.MiddleRight);
            float sx=x+965;
            Pane(R(sx,y,283,gh+72),24);
            int next=Tabs(81,R(sx+11,y+12,261,37),depotTab,3,i=>T("depotTab"+i));
            if(next!=depotTab) { depotTab=next; BoxView(-1); tankOpen=-1; }
            sx+=15;
            if(depotTab==0) DepotBoxes(sx,y+62);
            else if(depotTab==1) DepotTanks(sx,y+62);
            else
            {
                Line(sx,y+60,252,Name(Inventory.Cart),Capacity(Inventory.Cart),Ice);
                CargoGrid(StorageGrid(sx+12,y+104,8,8),Inventory.Cart,0);
                Copy(sx,y+349,252,88,T("depotCartHelp"),Dim,14);
            }
            CargoBar();
            float by=height-134;
            Pane(R(width-454,by,437,56),21);
            if(Carrying && Inv.items[held].Type.Chest)
            {
                if(Button(R(width-446,by+8,421,40),T("listingDetails"))) Examine(Inv.items[held].Type,Inv.items[held].marketQuote);
            }
            else if(Carrying && Inv.items[held].Type.Decor)
            {
                if(Button(R(width-446,by+8,421,40),T("mountNow"),true)) StartMount(held);
            }
            else if(tankHeld>=0)
            {
                Label(R(width-437,by+7,236,42),Name(tankHeld),13,Amber,true);
                if(Button(R(width-198,by+7,173,42),T("rotate")+"   R")) tankTurn=(tankTurn+1)%4;
            }
            else if(Button(R(width-446,by+8,421,40),T("depotNetwork")+"    V")) { Cancel(); Plan(LineType.Water); }
            if(Button(R(x,height-65,206,42),T("depotTop"))) depotRow=0;
            if(Button(R(x+216,height-65,206,42),T("depotBottom"))) depotRow=last;
            Label(R(x+444,height-65,794,42),T("depotTip"),14,Dim,true,TextAnchor.MiddleRight);
        }
        void DepotBoxes(float x,float y)
        {
            if(openBox>=0)
            {
                Line(x,y,252,"#"+(openBox+1),Capacity(Inventory.Box+openBox),Amber);
                CargoGrid(StorageGrid(x+41,y+51,6,6),Inventory.Box+openBox,0);
                Copy(x,y+242,250,82,T("depotBoxHelp"),Dim,14);
                if(Button(R(x,y+337,252,40),T("allBoxes"))) BoxView(-1);
                return;
            }
            int total=0;
            for(int j=0;j<Inv.items.Count;j++) if(Inv.items[j].Type.Chest) total++;
            int last=Mathf.Max(0,(total-1)/8);
            boxPage=Mathf.Clamp(boxPage,0,last);
            Line(x,y,251,T("allBoxes"),total.ToString(),Ice);
            if(total==0) Copy(x,y+64,248,96,T("emptyBoxes"),Dim,14);
            for(int id=0,n=0;id<Inv.items.Count;id++)
            {
                var h=Inv.items[id]; if(!h.Type.Chest) continue;
                int row=n++-boxPage*8; if(row<0 || row>=8) continue;
                string location=h.Rack?(h.x+1)+" : "+(h.y+1):h.place<0?T("delivery"):Name(h.place);
                if(Button(R(x,y+37+row*42,252,37),"#"+(id+1)+"    "+location+"    /    "+Capacity(Inventory.Box+id)))
                { if(h.Rack) depotRow=Mathf.Max(0,h.y-3); ShowCrate(id); return; }
            }
            if(last>0)
            {
                if(Button(R(x,y+382,46,35),"<")) boxPage=Mathf.Max(0,boxPage-1);
                Center(R(x+48,y+382,155,35),(boxPage+1)+" / "+(last+1),13,Dim);
                if(Button(R(x+205,y+382,46,35),">")) boxPage=Mathf.Min(last,boxPage+1);
            }
        }
        void DepotTanks(float x,float y)
        {
            var u=S.utilities;
            if(tankOpen>=0)
            {
                int id=tankOpen;
                Label(R(x,y,252,30),Name(id),16,Text,true);
                int amount=u.water[id]+u.gas[id],capacity=Ports.Capacity(Layout.Kind(id))*1000;
                Line(x,y+49,252,T(amount==0?"contents":u.water[id]>0?"fluidWater":"fluidGas"),Liters(amount)+" L",Ice);
                Surface(R(x,y+87,251,10),5,Quiet); Surface(R(x,y+87,251f*amount/capacity,10),5,u.gas[id]>0?Amber:Aqua);
                Label(R(x,y+109,251,33),Liters(amount)+" / "+Liters(capacity)+" L",13,Dim);
                Copy(x,y+151,248,105,T("depotPipes"),Dim,14);
                if(Button(R(x,y+269,250,39),T("depotReturn"))) { Notify(world.Retrieve(u.storage.FindIndex(t=>t.item==id))); tankOpen=tankHeld=-1; }
                if(Button(R(x,y+325,250,39),T("back"))) tankOpen=-1;
                return;
            }
            Copy(x,y,248,54,T("depotTankHelp"),Dim,13);
            for(int n=0;n<9;n++)
            {
                int i=n==0?11:12+n;
                bool stored=u.Stored(i);
                var r=R(x,y+56+39*n,252,35);
                if(!Button(r,(stored?"✓  ":"+  ")+Name(i),i==tankHeld)) continue;
                if(stored) { tankOpen=i; tankHeld=-1; depotRow=u.storage.Find(t=>t.item==i).y; }
                else if(u.Mounted(i)) Notify("sourceBusy");
                else PickTank(i);
            }
        }
    }
}
