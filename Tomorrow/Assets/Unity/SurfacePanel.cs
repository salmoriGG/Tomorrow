using System.Collections.Generic;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        readonly List<int> trail=new List<int>();
        readonly List<int> landmarks=new List<int>();
        int tile,hotTile=-1,surfaceLayer;
        System.Func<int,Color> weatherSampler,mineralSampler;
        bool showHex=true,showSites=true;
        HexWorld Atlas => view.Earth;
        void GateLabel()
        {
            var p=view.DoorPoint/unit;
            if(p.x<92 || p.x>width-92 || p.y< -130 || p.y>height-111) return;
            bool side=p.y<138;
            float y=(side?151:p.y-57)+1.7f*Mathf.Sin(Time.unscaledTime*2.8f);
            var r=R(Mathf.Clamp(p.x+(side?134:-91),14,width-196),y,182,43);
            bool hot=r.Contains(pointer) || view.DoorHit(mouse);
            if(side) { Stroke(p.x+45,y+65,r.x+9,y+25,Ice,1.6f); Dot(p.x+45,y+65,7,Ice); }
            else { Fill(R(p.x-1,r.yMax,2,p.y-r.yMax),Ice); Dot(p.x,p.y,6,Ice); }
            Pane(r,22);
            var a=Resin(r,hot,22);
            Glyph(Mark.Map,a.x+23,a.center.y,21,hot?Ink:Ice);
            Center(R(a.x+37,a.y,118,a.height),T("atlasTitle"),15,hot?Ink:Text,true);
            Glyph(Mark.Right,a.xMax-18,a.center.y,16,hot?Ink:Ice);
            if(Touch(r)) SurfaceMode(true);
        }
        void SurfaceMode(bool open)
        {
            if(!open && S.field.active) { Notify("opLocked"); return; }
            Cancel(); keys.Clear(); handDown=false; hotTile=-1; dragged=false;
            view.SetSurface(open);
            if(!open) return;
            LoadDeposits(); weatherSampler=WeatherTint; mineralSampler=MineralTint;
            if(landmarks.Count==0) for(int i=0;i<Atlas.Count;i++) if(Atlas.Site(i)>0) landmarks.Add(i);
            operations=true;
            support=false;
            ChooseTile(S.field.active?S.field.location:Atlas.Home,S.field.active);
        }
        void ChooseTile(int i,bool focus)
        {
            if(i<0 || i>=Atlas.Count || S.field.active && i!=S.field.location) return;
            tile=i; Atlas.Route(i,trail);
            if(focus) view.SurveyFocus(tile);
        }
        void SurfaceKey(KeyCode key)
        {
            if(key==KeyCode.T && !S.field.active) operations=!operations;
            if(key==KeyCode.Escape) Fold(()=>SurfaceMode(false));
            if(key==KeyCode.Home) { view.SurveyHome(); ChooseTile(Atlas.Home,false); }
            if(key==KeyCode.End) view.SurveyAll();
            if(key==KeyCode.Tab) showSites=!showSites;
            if(key==KeyCode.F) view.SurveyFocus(tile);
            if(key==KeyCode.G) showHex=!showHex;
            if(key==KeyCode.Equals || key==KeyCode.KeypadPlus) view.Zoom(-4);
            if(key==KeyCode.Minus || key==KeyCode.KeypadMinus) view.Zoom(4);
        }
        string GeoName(int id) => T(Atlas.Site(id)>0?"geoSite"+Atlas.Site(id):"geoLand"+Atlas.Terrain(id));
        string GeoCoordinate(int i)
        {
            float lat=Atlas.Latitude(i),lon=Atlas.Longitude(i);
            return Mathf.Abs(lat).ToString("0.00")+"°"+(lat>=0?"N":"S")+"    "+Mathf.Abs(lon).ToString("0.00")+"°"+(lon>=0?"E":"W");
        }
        void Trail()
        {
            if(!paint) return;
            int step=Mathf.Max(1,Mathf.FloorToInt(view.Altitude*4/height));
            bool close=view.Altitude<32;
            for(int j=0;j+1<trail.Count;j+=step)
            {
                int from=trail[j],to=trail[Mathf.Min(j+step,trail.Count-1)];
                if(Mathf.Abs(from%Atlas.Width-to%Atlas.Width)>Atlas.Width/2) continue;
                var a=view.TilePoint(from)/unit; var b=view.TilePoint(to)/unit;
                if(Mathf.Max(a.x,b.x)<0 || Mathf.Min(a.x,b.x)>width || Mathf.Max(a.y,b.y)<0 || Mathf.Min(a.y,b.y)>height) continue;
                Stroke(a.x,a.y,b.x,b.y,new Color(.024f,.066f,.046f,.72f),close?5:3.6f);
                Stroke(a.x,a.y,b.x,b.y,Amber,close?2.3f:1.7f);
                if(!close) continue;
                var s=Vector2.Lerp(a,b,Mathf.Repeat(Time.unscaledTime*1.25f,1));
                Dot(s.x,s.y,4,Text); Dot(b.x,b.y,6,Amber);
            }
            if(view.Altitude<34) return;
            var p=view.TilePoint(tile)/unit;
            Dot(p.x,p.y,14,Ink); Dot(p.x,p.y,10,Amber); Dot(p.x,p.y,5,Ink);
        }
        void SurfacePanel()
        {
            Trail();
            float top=15-lift;
            var header=R(18,top,361,56);
            var controls=R(width-510,top,492,56);
            var layers=R((header.xMax+controls.x-362)*.5f,top,362,56);
            float y=top+68;
            var card=R(18,y,362,508);
            var bar=R(width-668,height-63+lift,650,44);
            var ops=R(width-442+lift,y,424,556);
            var zoomBar=R(operations?ops.x-54:width-64,height-222+lift,46,146);
            bool Blocked(Vector2 v) => operations && Grow(ops,16,12).Contains(v) || Grow(header,20,20).Contains(v) || Grow(layers,20,20).Contains(v) || Grow(card,20,20).Contains(v) || Grow(controls,20,20).Contains(v) || Grow(bar,20,20).Contains(v) || Grow(zoomBar,20,20).Contains(v);
            foreach(int i in landmarks)
            {
                bool home=i==Atlas.Home;
                if(!home && (!showSites || view.Altitude>15 && i!=tile)) continue;
                var p=view.TilePoint(i)/unit;
                if(p.x<18 || p.x>width-18 || p.y<32 || p.y>height-12) continue;
                float size=home?36:28;
                float tip=home?.92f:Atlas.Site(i)==3?1.24f:.63f;
                var v=view.TilePoint(i,tip)/unit;
                v.y-=22;
                if(Blocked(v) || v.y<17) continue;
                var r=R(v.x-size*.5f,v.y-size*.5f,size,size);
                var color=home?Ice:Amber;
                Stroke(v.x,v.y,p.x,p.y,color,1.6f);
                Dot(p.x,p.y,4,color);
                bool hoverPin=r.Contains(pointer);
                Surface(Grow(r,2,2),22,Ink,1);
                if(home || i==tile || hoverPin) Surface(r,20,color,3,Swell(r));
                Glyph(home?Mark.Home:Atlas.Site(i)==3?Mark.Bolt:Atlas.Site(i)==4?Mark.Box:Atlas.Site(i)==5?Mark.Receive:Mark.Grid,v.x,v.y,home?22:16,home || i==tile || hoverPin?Ink:Text);
                if(hoverPin) hotTile=i;
                if(Touch(r)) ChooseTile(i,true);
            }
            if(hotTile>=0 && !Blocked(pointer) && drag<0)
            {
                var tip=R(Mathf.Clamp(pointer.x+18,10,width-206),Mathf.Clamp(pointer.y-54,8,height-62),194,49);
                Surface(tip,17,Panel,1);
                Center(R(tip.x,tip.y+2,tip.width,24),GeoName(hotTile),14,Text,true);
                Center(R(tip.x,tip.y+24,tip.width,20),GeoCoordinate(hotTile),12,Dim);
            }
            Pane(header,28);
            if(SymbolButton(R(26,top+8,42,40),Mark.Left)) { Fold(()=>SurfaceMode(false)); return; }
            Label(R(81,top+1,158,54),T("atlasTitle"),21,Text,true);
            Fill(R(232,top+13,1,30),Hairline);
            Center(R(237,top+3,130,25),T("geoSite1")+"   Esc",13,Ice,true);
            Center(R(237,top+26,130,24),T("day")+"  "+S.Day+"   "+S.Clock,12,Dim);
            if(Touch(R(235,top,141,53))) { Fold(()=>SurfaceMode(false)); return; }
            Pane(controls,28);
            float right=controls.x;
            if(Button(R(right+8,top+8,115,40),T("geoAll"))) view.SurveyAll();
            if(Button(R(right+129,top+8,119,40),T("geoOrigin"))) SurfaceKey(KeyCode.Home);
            if(Button(R(right+254,top+8,108,40),T("geoGrid"),showHex)) showHex=!showHex;
            if(Button(R(right+368,top+8,116,40),T("geoPins"),showSites)) showSites=!showSites;
            Pane(layers,28);
            surfaceLayer=Tabs(19,Grow(layers,-7,-7),surfaceLayer,3,k=>T("geoLayer"+k));
            Pane(card,24);
            Label(R(38,y+10,214,31),GeoName(tile),20,Text,true);
            Label(R(38,y+42,222,22),GeoCoordinate(tile),13,Dim,true);
            if(Button(R(262,y+15,100,42),T("geoFocus"))) view.SurveyFocus(tile);
            Rule(38,y+71,322);
            string terrain=T("geoLand"+Atlas.Terrain(tile))+(Atlas.River(tile)!=0?"   /   "+T("geoStream"):"");
            Label(R(38,y+78,322,23),terrain+"    ·    "+Atlas.Elevation(tile)+" m",14,Ice,true);
            Label(R(38,y+101,322,21),T("geoTile")+"  "+tile.ToString("0000000"),13,Dim,true);
            string travel=tile==Atlas.Home?T("geoHere"):Atlas.Steps(tile)<0?T("geoCut"):T("geoPath")+"    "+Atlas.Steps(tile)+"  "+T("geoSteps");
            Label(R(38,y+123,322,25),travel,14,Amber,true);
            WeatherCard(30,y+157,338,tile);
            MineralCard(30,y+322,338,tile);
            if(paint) view.SurveyLayer(surfaceLayer,surfaceLayer==1?WeatherRevision:0,surfaceLayer==1?weatherSampler:mineralSampler);
            if(operations) Operations(ops);
            if(!S.field.active && Button(R(18,y+518,362,38),T(operations?"opHide":"opBoard")+"    T")) operations=!operations;
            Pane(bar,22);
            Center(bar,T(surfaceLayer==0?"geoHelp":surfaceLayer==1?"geoWeatherKey":"geoMineralKey"),14,Text,true);
            Pane(zoomBar,23);
            float mid=zoomBar.center.x,h=zoomBar.y;
            float angle=view.Bearing*Mathf.Deg2Rad;
            float dx=-Mathf.Sin(angle)*12,dy=-Mathf.Cos(angle)*12;
            Stroke(mid-dx,h+28-dy,mid+dx,h+28+dy,Dim,2.6f);
            Dot(mid+dx,h+28+dy,8,Coral);
            if(Touch(R(mid-21,h,42,49))) view.North();
            if(Button(R(mid-18,h+56,36,36),"+")) view.Zoom(-4);
            if(Button(R(mid-18,h+101,36,36),"−")) view.Zoom(4);
        }
    }
}
