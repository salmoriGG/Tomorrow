using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        void Navigation()
        {
            float y=13;
            var logo=R(17,y,353,54);
            Pane(logo,25);
            for(int i=0;i<3;i++) Stroke(36+i*7,49,47+i*7,30,i==0?Text:Ice,3.6f);
            Label(R(73,y+2,172,49),T("title"),17,Text,true);
            Fill(R(244,y+13,1,28),Hairline);
            Label(R(258,y+5,106,22),T("epoch"),11,Dim,true);
            var version=R(250,y+4,114,46);
            Label(R(258,y+25,105,22),release==null?VersionName:T("feedFound"),12,version.Contains(pointer) || release!=null?Amber:Ice,true);
            if(Touch(version)) { Cancel(); manual=updates=true; }
            float mid=width*.5f-154;
            Pane(R(mid,y,308,54),27);
            Glyph(Mark.Clock,mid+25,y+27,19,Ice);
            Label(R(mid+42,y,76,54),T("day")+"  "+S.Day.ToString("00"),14,Text,true);
            Label(R(mid+117,y,79,54),S.Clock,22,Text,true);
            if(SymbolButton(R(mid+196,y+8,38,38),paused?Mark.Play:Mark.Pause,paused)) paused=!paused;
            if(Button(R(mid+240,y+8,59,38),speed+"x")) speed=speed==1?4:speed==4?12:1;
            float x=width-408;
            Pane(R(x,y,391,54),27);
            Center(R(x+7,y,87,54),fps+" FPS",13,Dim,true);
            if(Button(R(x+96,y+8,99,38),PackName)) ToggleLanguage();
            if(Button(R(x+201,y+8,134,38),T("quality")+"   F3")) { Cancel(); manual=graphics=true; }
            if(SymbolButton(R(x+342,y+8,39,38),Mark.Help)) { Cancel(); manual=true; }
            if(moving>=0) return;
            if(!directory && selected<0 && Button(R(width-382,80,159,40),T("opBoard")+"   T",S.field.secured)) { SurfaceMode(true); return; }
            if(!directory && selected<0 && Button(R(width-216,80,147,40),T("walls")+"   J")) { StartBuild(); return; }
            if(!directory && selected<0 && SymbolButton(R(width-62,80,40,40),Mark.Pin,!hidden)) hidden=!hidden;
            lightHint=false;
            if(selected<0 && !directory && !hidden)
            {
                bool lit=false;
                for(int j=0;j<Layout.Lamps;j++) if(S.Lit(Layout.LightId(j))) { lit=true; break; }
                if(!lit)
                {
                    lightHint=true;
                    var tip=R(18,79,252,37);
                    Pane(tip,19); Glyph(Mark.Bolt,39,tip.center.y,17,Amber);
                    Label(R(57,tip.y,205,37),T("lightTip"),13,Amber,true);
                    if(Touch(tip)) { directory=true; category=4; }
                }
            }
            y=height-70;
            x=18;
            Pane(R(x,y,889,55),27);
            bool Dock(int at,int w,string key,Mark symbol,bool on=false,string shortcut=null)
            {
                Rect r=R(x+at,y+7,w,41);
                float t=Swell(r,8),h=t*(handDown?-1:1);
                var rect=Grow(r,t,h); rect.y-=h;
                if(on || t>0) Surface(rect,21,on?Ice:new Color(.65f,.88f,1,.17f*t),on?3:0,t);
                var c=on?Ink:Text;
                Glyph(symbol,rect.x+21,rect.center.y,19+1.7f*t,c);
                Center(R(rect.x+30,rect.y,w-(shortcut==null?36:61),rect.height),T(key),14,c,true);
                if(shortcut!=null)
                {
                    var k=R(rect.xMax-33,rect.center.y-10,21,20);
                    Surface(k,6,on?new Color(0,0,0,.13f):new Color(1,1,1,.12f),0);
                    Center(k,shortcut,11,c,true);
                }
                return Touch(r);
            }
            if(Dock(7,138,"facilities",Mark.Grid,directory || selected>=0,"B")) { bool next=!directory; Cancel(); directory=next; }
            if(Dock(147,94,"home",Mark.Home)) { Cancel(); view.Home(); }
            if(Dock(243,115,"overview",Mark.Map)) { Cancel(); view.Overview(); }
            if(Dock(360,102,"stairs",Mark.Exit,false,"X")) { Cancel(); view.ExitView(); }
            if(Dock(464,117,"networks",Mark.Link,false,"V")) { Plan(LineType.Power); return; }
            Fill(R(x+586,y+15,1,25),Hairline);
            if(Dock(591,151,"warehouse",Mark.Box,warehouse,"K")) { Warehouse(Inventory.Depot); return; }
            if(Dock(743,139,"market",Mark.Bag,false,"M")) { Shop(true); return; }
            float stats=width-359;
            Pane(R(stats,y,341,55),27);
            void Gauge(float left,string key,Mark symbol,int amount,Color tint)
            {
                Glyph(symbol,left+14,y+27,21,tint);
                Label(R(left+32,y+6,80,25),T(key),12,Dim,true);
                Label(R(left+109,y+6,35,25),amount.ToString(),14,Text,true,TextAnchor.MiddleRight);
                Surface(R(left+32,y+35,111,5),3,new Color(.83f,.94f,1,.19f),0);
                Surface(R(left+32,y+35,111*amount*.01f,5),3,tint,0);
            }
            Gauge(stats+11,"energy",Mark.Bolt,S.energy,Amber);
            Gauge(stats+174,"water",Mark.Water,S.hydration,new Color32(134,203,255,255));
        }
        void DirectoryPanel()
        {
            float x=18-lift,y=82;
            Pane(R(x,y,352,533),25);
            Glyph(Mark.Grid,x+30,y+30,20,Ice);
            Label(R(x+49,y+11,259,39),T("facilities")+"   /   "+Layout.Count,20,Text,true);
            if(SymbolButton(R(x+302,y+14,33,33),Mark.Close)) { Fold(Cancel); return; }
            category=Tabs(0,R(x+15,y+60,322,39),category,groups.Length,k=>(k+1).ToString("00"));
            Label(R(x+19,y+104,311,31),T("group"+category),14,Ice,true);
            int row=0;
            foreach(int i in groups[category])
            {
                Rect r=R(x+13,y+140+43*row++,326,39);
                float t=Swell(r);
                Surface(Grow(r,t*2,t),13,Color.Lerp(Quiet,Edge,t),2,t);
                Dot(r.x+16,r.center.y,7,S.Accessible(i)?Aqua:Coral);
                Label(R(r.x+30+t*3,r.y,214,39),Name(i),14,Text,true);
                Label(R(r.x+246,r.y,49,39),SizeOf(i),12,Dim,false,TextAnchor.MiddleRight);
                Glyph(Mark.Right,r.xMax-16,r.center.y,13,t>.3f?Text:Dim);
                if(Touch(r))
                {
                    int shelf=S.utilities.Shelf(i);
                    int item=shelf>=0?shelf:S.utilities.Mounted(i)?Layout.Generator:i;
                    Select(item); view.Focus(item); return;
                }
            }
            if(category<4) Label(R(x+21,y+486,310,32),T("floor"),13,Dim);
            else if(Button(R(x+15,y+485,322,35),T("layerTitle")+"    V")) Plan(LineType.Power);
        }
        bool lightHint;
        void Markers()
        {
            for(int i=0;i<13;i++)
            {
                Vector2 p=view.Marker(i)/unit;
                if(p.y<111 || p.y>height-78 || p.x<24 || p.x>width-24 || lightHint && p.y<153 && p.x<290) continue;
                Rect r=R(p.x-16,p.y-36,32,26);
                bool hot=hover==i || r.Contains(pointer);
                float f=paint?Motion(-4000-i).To(hot?1:0):0;
                Color tint=S.Accessible(i)?Ice:Coral;
                var hit=Grow(r,2*f,2*f); hit.y-=f*2;
                Fill(R(p.x-.55f,p.y-11,1.1f,10),tint); Dot(p.x,p.y-1,4,tint);
                Surface(hit,14,Color.Lerp(Ink,tint,f),f>.95f?3:2,f);
                Center(hit,(i+1).ToString("00"),12,f>.6f?Ink:Text,true);
                if(f>.08f)
                {
                    float before=opacity; opacity*=f;
                    var tip=R(p.x+212>width?p.x-214:p.x+22,hit.y,190,27);
                    Surface(tip,14,Ink,1); Center(tip,Name(i),13,Text,true); opacity=before;
                }
                if(Touch(r)) { Select(i); return; }
            }
        }
    }
}
