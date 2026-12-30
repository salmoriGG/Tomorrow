using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        readonly List<Product> results=new List<Product>();
        readonly List<int> arrivals=new List<int>();
        readonly Dictionary<int,RenderTexture> icons=new Dictionary<int,RenderTexture>();
        readonly Queue<int> recentIcons=new Queue<int>();
        bool marketOpen;
        int lastPreview;
        int held=-1,orientation,openBox=-1,shopPage,inboxPage,section=-1;
        Product featured,focusProduct;
        float productSince;
        string query="";
        Inventory Inv => S.inventory;
        bool Carrying => Inv.Has(held) && Inv.items[held].place!=Inventory.Consumed && !Inv.items[held].Mounted;
        string Caption(Product p) => translated?p.local??p.title:p.title;
        string Category(Product p) => translated?p.localGroup??p.category:p.category;
        static string Size(Product p,int turn=0) => p.Width(turn)+" x "+p.Height(turn);
        void FreeIcons()
        {
            foreach(var t in icons.Values) { t.Release(); Destroy(t); }
            icons.Clear(); recentIcons.Clear();
            if(turntable) { turntable.Release(); Destroy(turntable); turntable=null; }
        }
        void Icon(Product p,Rect area,int turn=0,bool large=false)
        {
            if(!paint) return;
            int id=large?-p.id:p.id;
            if(!icons.TryGetValue(id,out var icon))
            {
                if(large)
                {
                    if(icons.TryGetValue(lastPreview,out var prior))
                    {
                        prior.Release(); Destroy(prior); icons.Remove(lastPreview);
                    }
                    lastPreview=id;
                }
                if(!large && recentIcons.Count>=640)
                {
                    int first=recentIcons.Dequeue(); var old=icons[first];
                    old.Release(); Destroy(old); icons.Remove(first);
                }
                icons.Add(id,icon=view.Photograph(p,large)); if(!large) recentIcons.Enqueue(id);
            }
            var matrix=GUI.matrix;
            if(turn!=0)
            {
                var pivot=new Vector3(area.center.x,area.center.y,0);
                GUI.matrix=matrix*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,90*turn),Vector3.one)*Matrix4x4.Translate(-pivot);
            }
            GUI.color=new Color(1,1,1,opacity);
            GUI.DrawTexture(area,icon,ScaleMode.ScaleToFit,true);
            GUI.color=Color.white; GUI.matrix=matrix;
        }
        void ResetCargo()
        {
            held=openBox=view.OpenCase=tankHeld=tankOpen=-1; depotRow=depotTab=0; arrivals.Clear(); inboxPage=0; marketOpen=departments=false; examining=featured=null;
        }
        void SearchCatalog()
        {
            results.Clear();
            string q=query.Trim();
            foreach(var p in Catalog.Sorted)
            {
                if(section>=0 && p.section!=section) continue;
                if(q.Length>0 && !p.Matches(q)) continue;
                results.Add(p);
            }
            shopPage=0; featured=results.Count>0?results[0]:null;
        }
        void Shop(bool open)
        {
            marketOpen=open; drag=-1; keys.Clear(); departments=false; lastListing=null;
            if(open) Sound((int)Facility.Trade);
            if(open && featured==null) { query=""; section=-1; SearchCatalog(); }
            if(!open) GUI.FocusControl(null);
        }
        void BoxView(int index)
        {
            if(index==openBox && view.OpenCase==index) return;
            openBox=view.OpenCase=index; view.Stock(S);
        }
        bool CargoKey(KeyCode key)
        {
            if(marketOpen)
            {
                if(key==KeyCode.K && GUI.GetNameOfFocusedControl()!="FindGoods") Fold(()=>{ Shop(false); Warehouse(Inventory.Depot); });
                if(key==KeyCode.Escape || key==KeyCode.M && GUI.GetNameOfFocusedControl()!="FindGoods") Fold(()=>Shop(false));
                return true;
            }
            if(key==KeyCode.K)
            {
                if(warehouse) Fold(Cancel); else Warehouse(Inventory.Depot);
                return true;
            }
            if(key==KeyCode.M) { if(warehouse) Cancel(); Shop(true); return true; }
            if(key==KeyCode.R) lastCargo=-1;
            if(warehouse && tankHeld>=0 && key==KeyCode.R) { tankTurn=(tankTurn+1)%4; return true; }
            if(Carrying && key==KeyCode.R) { orientation=(orientation+1)%4; return true; }
            if(key==KeyCode.Escape)
            {
                if(warehouse && tankHeld>=0) { tankHeld=-1; return true; }
                if(warehouse && tankOpen>=0) { tankOpen=-1; return true; }
                if(Carrying) { held=-1; return true; }
                if(openBox>=0) { BoxView(-1); return true; }
                if(warehouse) { Fold(Cancel); return true; }
            }
            return warehouse;
        }
        void Collect()
        {
            arrivals.Clear();
            for(int i=Inv.items.Count-1;i>=0;i--) if(Inv.items[i].place==Inventory.Inbox) arrivals.Add(i);
            inboxPage=Mathf.Clamp(inboxPage,0,Mathf.Max(0,(arrivals.Count-1)/7));
        }
        void PickCargo(int index)
        {
            if(held==index) { held=-1; return; }
            Sound(Foley.Pick); tankHeld=-1; held=index; orientation=Inv.items[index].turn;
        }
        void Checkout(Product p)
        {
            int id=world.Order(p.id,displayedTick);
            if(id<0) { Notify("depotFull"); return; }
            depotRow=Inv.items[id].y; Notify("depotDelivered");
        }
        void MarketPanel()
        {
            if(paint) displayedTick=Exchange.Tick;
            Scrim(.56f);
            float x=(width-1224)*.5f,y=(height-644)*.5f+lift;
            Pane(R(x,y,1224,60),28);
            Glyph(Mark.Bag,x+33,y+30,24,Ice);
            Label(R(x+55,y+4,367,52),T("market")+"    /    "+Catalog.Sorted.Count,21,Text,true);
            Center(R(x+372,y+8,637,44),T("sandboxMarket"),15,Ice,true);
            if(Button(R(x+1057,y+10,155,40),T("done")+"   Esc")) { Fold(()=>Shop(false)); return; }
            y+=13;
            if(departments) { DepartmentGrid(x,y+59); return; }
            Pane(R(x,y+59,470,570),25);
            Pane(R(x+482,y+59,422,570),25);
            Pane(R(x+916,y+59,308,570),25);
            float left=x+13,top=y+74;
            var search=R(left+31,top,320,35);
            Glyph(Mark.Search,left+14,top+17,19,Ice);
            string value=Field(search,"FindGoods",query,60,T("searchHint"));
            if(value!=query) { query=value; SearchCatalog(); }
            if(Button(R(left+359,top,85,35),T("allGoods"))) { section=-1; query=""; SearchCatalog(); GUI.FocusControl(null); }
            top+=44;
            void Section(int delta) { int count=Catalog.Sections.Length+1; section=(section+1+delta+count)%count-1; query=""; SearchCatalog(); }
            if(Button(R(left,top,41,30),"<")) Section(-1);
            if(Button(R(left+403,top,41,30),">")) Section(1);
            if(Button(R(left+46,top,351,30),(section<0?T("allSections"):Category(Catalog.Sections[section]))+"   /   "+results.Count)) { departments=true; GUI.FocusControl(null); return; }
            top+=39;
            int pages=Mathf.Max(1,(results.Count+8)/9);
            var ev=Event.current;
            if(ev.type==EventType.ScrollWheel && R(left,top,445,405).Contains(pointer))
            {
                shopPage=Mathf.Clamp(shopPage+(ev.delta.y>0?1:-1),0,pages-1); ev.Use();
            }
            for(int j=0;j<9 && j+9*shopPage<results.Count;j++)
            {
                var p=results[j+9*shopPage];
                var line=R(left,top+j*45,444,41);
                float swell=Swell(line,9);
                Surface(Grow(line,swell,swell),15,featured==p?Edge:Color.Lerp(Quiet,Slate,swell),2,swell);
                if(featured==p) Dot(left+8,line.center.y,5,Ice);
                Label(R(left+13,line.y,56,41),p.sku,12,Dim);
                Label(R(left+72,line.y,260,22),Caption(p),13,Text,true);
                Label(R(left+72,line.y+20,257,19),string.IsNullOrEmpty(Maker(p))?Family(p):Maker(p),12,Dim);
                Label(R(left+332,line.y,102,41),Exchange.Price(p.Quote(displayedTick),true)+" GP",13,Aqua,true,TextAnchor.MiddleRight);
                if(Touch(line))
                {
                    featured=p; GUI.FocusControl(null);
                    if(lastListing==p && Time.unscaledTime-lastListingTime<.4f) { Examine(p); return; }
                    lastListing=p; lastListingTime=Time.unscaledTime;
                }
            }
            if(Button(R(left,y+578,57,35),"<")) shopPage=Mathf.Max(0,shopPage-1);
            Center(R(left+60,y+578,324,35),(shopPage+1)+"  /  "+pages,14,Dim,true);
            if(Button(R(left+387,y+578,57,35),">")) shopPage=Mathf.Min(pages-1,shopPage+1);
            float mid=x+496;
            Surface(R(mid,y+73,394,316),20,Slate,5);
            Glyph(Mark.Box,mid+24,y+97,20,Ice);
            if(featured!=null) Label(R(mid+41,y+83,190,27),featured.sku,13,Text,true);
            if(featured!=null)
            {
                if(focusProduct!=featured) { focusProduct=featured; productSince=Time.unscaledTime; }
                float elapsed=Time.unscaledTime-productSince;
                float settle=elapsed>.45f?0:Mathf.Exp(-12*elapsed)*Mathf.Cos(elapsed*15);
                Icon(featured,Grow(R(mid+34,y+88+12*settle,326,288),-21*settle,-21*settle),0,true);
                if(Touch(R(mid,y+73,394,316))) { Examine(featured); return; }
                Label(R(mid,y+397,394,46),Caption(featured),17,Text,true,TextAnchor.MiddleLeft,true);
                Label(R(mid,y+444,394,34),Maker(featured),13,Ice,false,TextAnchor.MiddleLeft,true);
                Line(mid,y+481,394,Size(featured),Exchange.Price(featured.Quote(displayedTick))+" GP",Aqua);
                if(Button(R(mid,y+517,394,38),T("listingDetails"))) { Examine(featured); return; }
                if(Button(R(mid,y+565,394,45),T("buyFree"),true)) Checkout(featured);
            }
            else Center(R(mid,y+219,394,60),T("noGoods"),16,Dim,true);
            float right=x+927;
            Glyph(Mark.Receive,right+15,y+93,19,Ice);
            Label(R(right+33,y+75,246,36),T("warehouse"),16,Text,true);
            Line(right+8,y+130,270,T("occupied"),Capacity(Inventory.Depot),Aqua);
            DepotMap(right+12,y+180,8);
            Copy(right+12,y+510,262,41,T("depotDirect"),Dim,14);
            if(Button(R(right+4,y+560,278,48),T("warehouse")+"    K",true))
                Fold(()=>{ Shop(false); Warehouse(Inventory.Depot); });
        }
        void InboxPages(float x,float y,float w)
        {
            int last=Mathf.Max(0,(arrivals.Count-1)/7);
            if(Button(R(x,y,36,34),"<")) inboxPage=Mathf.Max(0,inboxPage-1);
            Center(R(x+38,y,w-76,34),(inboxPage+1)+" / "+(last+1),13,Dim);
            if(Button(R(x+w-36,y,36,34),">")) inboxPage=Mathf.Min(last,inboxPage+1);
        }
    }
}
