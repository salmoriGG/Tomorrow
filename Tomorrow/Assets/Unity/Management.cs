using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        int recordPage;
        static readonly int[][] groups={new[]{0,1,2,3,4,8,10},new[]{37,38,5,6,7,9,11,12},new[]{13,14,15,16,17,18,19,20},new[]{21,22,23,24,25,26,27,28},new[]{29,30,31,32,33,34,35,36},new[]{39,40,41,42,43,44,45,46},new[]{47,48,49,50,51,52,53,54},new[]{55,56,57,58,59}};
        string Name(int i) => T("f"+(int)Layout.Kind(i))+(Layout.Number(i)==0?"":"   "+Layout.Number(i).ToString("00"));
        string SizeOf(int i) => Layout.W(i,S.sites[i])+" x "+Layout.D(i,S.sites[i]);
        void Line(float x,float y,float w,string left,string right,Color c)
        {
            Label(R(x,y,w*.63f,26),left,14,Dim);
            Label(R(x+w*.46f,y,w*.54f,26),right,14,c,true,TextAnchor.MiddleRight);
        }
        void Copy(float x,float y,float w,float h,string value,Color c,int size=14)
        {
            Label(R(x,y,w,h),value,size,c,false,TextAnchor.UpperLeft,true);
        }

        void Inspector(Event e)
        {
            int i=selected;
            float x=width-422+lift,y=77;
            Rect area=R(x,y,404,565);
            Pane(area,25);
            bool access=S.Accessible(i);
            Glyph(ports?Mark.Link:Mark.Box,x+30,y+29,21,Ice);
            Label(R(x+49,y+11,292,34),Name(i),21,Text,true);
            Cross(x+377,y+28); if(Touch(R(x+355,y+5,44,46))) { Fold(Cancel); return; }
            Dot(x+29,y+57,7,access?Ice:Coral);
            Label(R(x+43,y+46,346,23),SizeOf(i)+"     /     "+T(access?"free":"noAccess"),13,access?Aqua:Coral,true);
            x+=19;
            bool next=Tabs(1,R(x,y+76,366,39),ports?1:0,2,k=>T(k==0?"manage":"ports"))==1;
            if(next!=ports)
            {
                ports=next; tab=portIndex=0; chosenSlot=-1; BoxView(-1);
            }
            if(ports) Connections(i,x,y+127);
            else if(!access) Copy(x,y+142,361,150,T("accessRule"),Coral,16);
            else Content(i,x,y+126,e);
            Rule(x,y+500,366);
            if(Button(R(x,y+513,111,36),T("focus"))) view.Focus(i);
            if(!Layout.Wall(i) && Button(R(x+117,y+513,103,36),T("rotate")))
            {
                Site p=S.sites[i]; p.turn=(p.turn+1)%4;
                Notify(world.Move(i,p)?"moveDone":"blocked");
            }
            if(Button(R(x+226,y+513,140,36),T("move"),true)) { moving=i; candidate=S.sites[i]; facing=candidate.turn; Preview(); }
        }
        void Content(int i,float x,float y,Event e)
        {
            Facility f=Layout.Kind(i);
            switch(f)
            {
                case Facility.Generator: GeneratorPanel(x,y); break;
                case Facility.Hub: HubPanel(x,y); break;
                case Facility.Bench: BenchPage(x,y); break;
                case Facility.Intel:
                    int page=Tabs(2,R(x,y,366,37),tab,3,k=>T(k==0?"radio":k==1?"intel":"records"));
                    if(page!=tab) { tab=page; recordPage=0; }
                    if(tab==0) Radio(i,x,y+47,e);
                    else if(tab==2) Records(x,y+48);
                    else { Peripheral(x,y+46); Status(x,y+235,i); Copy(x,y+272,365,83,T("tiers"),Dim); }
                    break;
                case Facility.Trade: case Facility.Exchange: Market(f,x,y); break;
                case Facility.Network:
                    Status(x,y,i);
                    Line(x,y+34,365,T("cooling"),T(S.utilities.Cooling?"enabled":"disabled"),Aqua);
                    Buffer(i,LineType.Water,x,y+72);
                    Copy(x,y+139,365,95,T("networkNote"),Text);
                    Copy(x,y+240,365,110,T("coolingNote"),Dim); break;
                case Facility.Bed:
                    Label(R(x,y,365,26),T("bedding"),15,Amber,true);
                    for(int j=0;j<3;j++) Equipment(j+3,x+j*124,y+40);
                    Copy(x,y+124,366,64,T("bedNote"),Dim);
                    Line(x,y+198,364,T("recovery"),"+"+S.BedBonus+"%",Aqua);
                    if(Button(R(x,y+264,174,44),T("nap"))) Notify(world.Use(i,1));
                    if(Button(R(x+181,y+264,185,44),T("sleep"),true)) Notify(world.Use(i,8));
                    break;
                case Facility.Table: case Facility.Cart:
                    if(openBox>=0) { InsideChest(x,y); break; }
                    Grid(x,y,8); Copy(x,y+270,366,92,T(f==Facility.Cart?"cartNote":"tableNote"),Dim); break;
                case Facility.Light: case Facility.Sconce:
                    LampPanel(i,x,y,e); break;
                case Facility.Water: case Facility.Fuel: case Facility.Tank:
                    int total=S.utilities.water[i]+S.utilities.gas[i];
                    Line(x,y,364,T(total==0?"contents":S.utilities.water[i]>0?"fluidWater":"fluidGas"),Liters(total)+" / "+Ports.Capacity(f)+" L",Aqua);
                    Surface(R(x,y+39,365,9),5,Edge,0);
                    Surface(R(x,y+39,365f*total/(Ports.Capacity(f)*1000),9),5,S.utilities.water[i]>0?Aqua:Amber,0);
                    Line(x,y+66,365,T("packed"),f==Facility.Water?"3 x 4":"3 x 2",Text);
                    Copy(x,y+117,364,125,T("vessel"+(int)f),Text);
                    Copy(x,y+255,364,83,T("transferNote"),Dim); break;
                case Facility.Sofa: Copy(x,y,365,100,T("sofaNote"),Text); break;
                case Facility.Rack:
                    Line(x,y,365,T("warehouse"),Capacity(Inventory.Depot),Ice);
                    Line(x,y+34,365,T("depotVolume"),"80",Aqua);
                    Line(x,y+79,365,T("fluidWater"),Liters(S.utilities.Available(i,LineType.Water))+" L",Ice);
                    Line(x,y+112,365,T("fluidGas"),Liters(S.utilities.Available(i,LineType.Gasoline))+" L",Amber);
                    Copy(x,y+168,365,107,T("depotPipes"),Dim,14);
                    if(Button(R(x,y+289,365,44),T("warehouse")+"   K",true)) Warehouse(i);
                    break;
                case Facility.Heater: case Facility.Cooler: case Facility.Gear: case Facility.Kitchen: case Facility.Gym:
                    Domestic(i,x,y,e); break;
                case Facility.Medical:
                    Buffer(i,LineType.Water,x,y+15);
                    Line(x,y+92,365,T("opHealth"),S.field.health+" / 100",Aqua);
                    Copy(x,y+133,365,82,T("opClinic"),Dim);
                    if(Button(R(x,y+225,365,42),T("opHeal"),true)) Notify(world.Clinic());
                    break;
                case Facility.Washroom: case Facility.Lab:
                    Buffer(i,LineType.Water,x,y+15);
                    Copy(x,y+92,365,85,T("planned"),Dim);
                    break;
                default: Copy(x,y,365,100,T("planned"),Dim); break;
            }
        }
        const float CellSize=28;
        Rect StorageGrid(float x,float y,int columns,int rows)
        {
            var area=R(x,y,columns*CellSize,rows*CellSize);
            Surface(Grow(area,4,4),7,Quiet);
            for(int k=0;k<=columns;k++) Fill(R(x+k*CellSize,y,1,area.height),GridLine);
            for(int k=0;k<=rows;k++) Fill(R(x,y+k*CellSize,area.width,1),GridLine);
            return area;
        }
        void Grid(float x,float y,int count)
        {
            CargoGrid(StorageGrid(x,y,count,count),selected,0);
        }
        void Slot(float x,float y,float w,float h,string label)
        {
            Rect r=R(x,y,w,h);
            Surface(r,13,r.Contains(pointer)?Raised:Quiet,2,Swell(r));
            Center(R(x,y+3,w,h*.5f),label,13,Text,true);
            Center(R(x,y+h*.5f,w,h*.43f),T("vacant"),12,Dim);
            if(Touch(r)) Notify("emptyGrid");
        }
        void BenchPage(float x,float y)
        {
            Line(x,y,365,T("level")+"  "+S.benchLevel,T("lanes")+"  "+Workshop.Lanes(S.benchLevel),Amber);
            tab=Tabs(3,R(x,y+31,366,38),tab,4,k=>T(k==0?"craft":k==1?"recipes":k==2?"links":"buffers"));
            if(tab==0)
            {
                Grid(x,y+79,6);
                if(Button(R(x+181,y+237,185,32),T("sampleKey"))) InspectItem();
                Slot(x+181,y+79,185,52,T("socket11")+" 1"); Slot(x+181,y+136,185,52,T("socket11")+" 2");
                Copy(x+181,y+194,183,42,T("darkBench"),Coral,12);
                Copy(x,y+273,365,41,T("craftNote"),Dim,12);
            }
            else if(tab==1)
            {
                Copy(x,y+82,365,79,T("noRecipes"),Text);
                Copy(x,y+165,365,127,T("powerRule"),Dim);
            }
            else if(tab==3)
            {
                Status(x,y+73,0);
                Buffer(0,LineType.Water,x,y+114);
                Buffer(0,LineType.Gasoline,x,y+176);
                Copy(x,y+243,365,64,T("bufferNote"),Dim,13);
            }
            else if(S.benchLevel<Workshop.LinkLevel) Copy(x,y+85,364,105,T("unlock"),Amber);
            else
            {
                Copy(x,y+77,365,53,T("touchRule"),Dim,13);
                Copy(x,y+137,365,112,T("linkList"),Text,14);
                bool intel=S.utilities.DataLinked(0,1),sofa=S.utilities.DataLinked(0,5);
                Line(x,y+260,364,T("speed"),(Workshop.Speed(0,intel,sofa)*100).ToString("0.#")+"%   /   +"+(intel?1:0),Aqua);
            }
            if(S.benchLevel<Workshop.MaxLevel)
            {
                if(Button(R(x,y+316,366,39),T("upgrade"),true)) Notify(world.Use(0));
            }
            else Center(R(x,y+316,366,39),T("maxLevel"),14,Aqua,true);
        }
        void Peripheral(float x,float y)
        {
            for(int k=0;k<3;k++) Equipment(k,x+k*124,y);
            for(int k=3;k<6;k++) Slot(x+(k-3)*124,y+67,117,49,T("peripheral"+k));
            Copy(x,y+123,365,62,T("required"),Dim,13);
        }
        void Records(float x,float y)
        {
            int count=S.discoveries.Count,pages=Mathf.Max(1,(count+5)/6);
            Label(R(x,y,365,29),T("recent"),13,Amber,true);
            if(count==0) { Copy(x,y+54,365,64,T("noneFound"),Dim); return; }
            for(int j=0;j<6;j++)
            {
                int index=count-1-recordPage*6-j;
                if(index<0) break;
                var item=S.discoveries[index];
                string stamp=T("day")+" "+(1+item.minute/1440)+"   "+(item.minute%1440/60).ToString("00")+":"+(item.minute%60).ToString("00");
                string hz=(item.frequency/10f).ToString("F1",System.Globalization.CultureInfo.InvariantCulture);
                float top=y+37+j*35;
                Label(R(x,top,148,30),stamp,13,Text);
                Label(R(x+140,top,96,30),hz+" MHz",13,Dim);
                Label(R(x+227,top,138,30),T(item.tier==8?"elite":"high"),13,item.tier==8?Amber:Aqua,true,TextAnchor.MiddleRight);
            }
            if(Button(R(x,y+264,68,33),"<")) recordPage=Mathf.Max(0,recordPage-1);
            Center(R(x+76,y+264,211,33),(recordPage+1)+" / "+pages,14,Dim);
            if(Button(R(x+298,y+264,68,33),">")) recordPage=Mathf.Min(pages-1,recordPage+1);
        }
        void Radio(int i,float x,float y,Event e)
        {
            Rect dial=R(x+50,y+45,265,49);
            Center(R(x,y,365,39),"FM   "+(band/10f).ToString("F1",System.Globalization.CultureInfo.InvariantCulture)+" MHz",25,Amber,true);
            if(Button(R(x,y+46,41,42),"-")) band=Mathf.Max(875,band-1);
            if(Button(R(x+325,y+46,41,42),"+")) band=Mathf.Min(1080,band+1);
            Surface(dial,16,Quiet);
            for(int k=0;k<=40;k++) Fill(R(dial.x+5+6.36f*k,dial.y+10,1,k%5==0?28:14),Dim);
            if(Touch(dial)) slider=2;
            if(slider==2 && (e.type==EventType.MouseDown || e.type==EventType.MouseDrag)) band=875+Mathf.RoundToInt(205*Mathf.Clamp01((pointer.x-dial.x-5)/255));
            if(e.type==EventType.MouseUp) slider=-1;
            Surface(R(dial.x+1+255*(band-875)/205f,dial.y+4,8,41),4,Amber,4);
            if(Button(R(x,y+104,365,37),T("tune"),true)) Notify(world.Use(i,band));
            Copy(x,y+157,365,70,T("news"+S.bulletin),Text,15);
            Line(x,y+230,365,T("high"),S.highSites+"    /    3%",Aqua);
            Line(x,y+258,365,T("elite"),S.eliteSites+"    /    0.3%",Amber);
            Label(R(x,y+286,365,28),T("radioCache"),12,Dim);
        }
        void Market(Facility f,float x,float y)
        {
            bool stock=f==Facility.Exchange;
            int mode=Tabs(4,R(x,y,366,38),tab==0?0:1,2,k=>T(stock?(k==0?"login":"stocks"):(k==0?"setup":"services")));
            if(mode==0) tab=0; else if(tab==0) tab=1;
            if(tab==0 && !stock) Peripheral(x,y+46);
            if(tab==0 && stock)
            {
                for(int k=0;k<3;k++) Equipment(k,x+k*124,y+46);
                Slot(x,y+116,365,55,T("user")+"   /   UID");
                Copy(x,y+190,365,80,T("wired"),Coral);
            }
            if(!stock && tab==0 && Button(R(x,y+229,365,37),T("market")+"     /     M",true)) Shop(true);
            if(tab>0)
            {
                tab=1+Tabs(5,R(x,y+48,365,37),tab-1,4,k=>T((stock?"stock":"trade")+k));
                Label(R(x,y+97,366,31),T(stock?"anonymous":"account"),14,Amber,true);
                Surface(R(x,y+137,365,116),17,Quiet);
                Copy(x+14,y+151,335,94,T((stock?"quote":"marketPage")+(tab-1)),Text);
            }
            Status(x,y+272,stock?4:3);
            Copy(x,y+307,365,54,T(stock?"blackLock":"marketLock"),Coral,13);
        }
    }
}
