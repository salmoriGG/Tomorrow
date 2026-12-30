using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        static readonly Color Ink=new Color32(11,24,34,255),Panel=new Color32(24,39,55,255),Raised=new Color32(56,76,92,174);
        static readonly Color Text=new Color32(245,249,252,255),Dim=new Color32(194,212,225,255),Edge=new Color32(73,104,121,217);
        static readonly Color Amber=new Color32(255,202,131,255),Aqua=new Color32(137,239,227,255),Coral=new Color32(255,147,131,255);
        GUIStyle type;
        float unit,width,height;
        Vector2 pointer;
        bool over,click,paint;
        int panelKey=-1;
        float panelStart,opacity=1;
        System.Action dismiss;
        float closingAt;
        void Fold(System.Action action)
        {
            if(dismiss!=null) return;
            GUI.FocusControl(null);
            closingAt=Time.unscaledTime; dismiss=action;
            handDown=false; slider=drag=-1; keys.Clear();
        }
        void FadePanel(int id)
        {
            if(id!=panelKey) { panelKey=id; panelStart=Time.unscaledTime; }
            float t=Time.unscaledTime-panelStart;
            opacity=.22f+.78f*Mathf.SmoothStep(0,1,t*6.6f);
            lift=t<.43f?Mathf.Exp(-13*t)*Mathf.Cos(11*t)*23:0;
            if(dismiss!=null)
            {
                float closing=Mathf.SmoothStep(0,1,(Time.unscaledTime-closingAt)*8);
                opacity*=1-closing; lift+=18*closing*closing;
            }
        }
        static Rect R(float x,float y,float w,float h) => new Rect(x,y,w,h);
        void Fill(Rect r,Color c)
        {
            if(!paint || r.width<=0 || r.height<=0) return;
            c.a*=opacity; GUI.color=c;
            GUI.DrawTexture(r,Texture2D.whiteTexture);
            GUI.color=Color.white;
        }
        void Label(Rect r,string value,int size,Color color,bool bold=false,TextAnchor align=TextAnchor.MiddleLeft,bool wrap=false)
        {
            if(!paint) return;
            type.fontSize=size; type.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            type.alignment=align; type.wordWrap=wrap;
            if(S.uiOpacity<.43f && color!=Ink)
            {
                type.normal.textColor=new Color(0,0,0,opacity*.82f);
                GUI.Label(R(r.x+1,r.y+1,r.width,r.height),value,type);
            }
            color.a*=opacity; type.normal.textColor=color;
            GUI.Label(r,value,type);
        }
        void Center(Rect r,string value,int size,Color color,bool bold=false) => Label(r,value,size,color,bold,TextAnchor.MiddleCenter);
        bool Touch(Rect r)
        {
            if(!r.Contains(pointer)) return false;
            over=true;
            if(!click) return false;
            click=false; drag=-1; Sound(Foley.Tap);
            return true;
        }
        bool Button(Rect r,string value,bool primary=false)
        {
            if(value=="<" || value==">") return SymbolButton(r,value=="<"?Mark.Left:Mark.Right,primary);
            var a=Resin(r,primary);
            Center(a,value,r.height<34 || value.Length*7.5f>r.width-14?13:14,primary?Ink:Text,true);
            return Touch(r);
        }
        void Stroke(float x,float y,float x2,float y2,Color color,float w=2)
        {
            if(!paint) return;
            Vector2 d=new Vector2(x2-x,y2-y);
            var old=GUI.matrix;
            GUI.matrix=old*Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one);
            Fill(R(0,-w/2,d.magnitude,w),color);
            GUI.matrix=old;
        }
        void Cross(float x,float y)
        {
            var a=Resin(R(x-15,y-15,30,30));
            Glyph(Mark.Close,x,a.center.y,17,Text);
        }
        void OnGUI()
        {
            if(view==null) return;
            Event e=Event.current;
            mouse=e.mousePosition;
            if(dismiss!=null)
            {
                if(Time.unscaledTime-closingAt>=.125f)
                {
                    var action=dismiss; dismiss=null; action();
                }
                else if(e.type!=EventType.Repaint) return;
            }
            if(e.type==EventType.MouseUp) handDown=false;
            if(story!=null && e.isKey)
            {
                if(e.type==EventType.KeyDown && keys.Add(e.keyCode)) StoryControl(e.keyCode);
                if(e.type==EventType.KeyUp) keys.Remove(e.keyCode);
                e.Use(); return;
            }
            if(e.isKey && examining!=null)
            {
                if(e.type==EventType.KeyDown && e.keyCode==KeyCode.Escape) Fold(()=>examining=null);
                e.Use(); return;
            }
            if(e.isKey && departments && e.keyCode==KeyCode.Escape)
            {
                if(e.type==EventType.KeyDown) departments=false;
                e.Use(); return;
            }
            if(e.isKey && updates)
            {
                if(e.type==EventType.KeyUp) keys.Remove(e.keyCode);
                if(e.keyCode==KeyCode.Escape)
                {
                    if(e.type==EventType.KeyDown) Fold(()=>updates=false);
                    e.Use(); return;
                }
            }
            else if(e.isKey && marketOpen && e.keyCode!=KeyCode.Escape && !((e.keyCode==KeyCode.M || e.keyCode==KeyCode.K) && GUI.GetNameOfFocusedControl()!="FindGoods"))
            {
                if(e.type==EventType.KeyUp) keys.Remove(e.keyCode);
            }
            else if(e.isKey || photo) { Handle(e,false); return; }
            if(e.type==EventType.Layout || e.type==EventType.Used) return;
            paint=e.type==EventType.Repaint;
            unit=Mathf.Max(.1f,Mathf.Min(Screen.width/1280f,Screen.height/720f));
            width=Screen.width/unit; height=Screen.height/unit;
            pointer=mouse/unit;
            if(type==null)
            {
                type=new GUIStyle(GUI.skin.label){padding=new RectOffset(),clipping=TextClipping.Clip,richText=false};
                if(translated) type.font=packFont;
            }
            var old=GUI.matrix;
            GUI.matrix=Matrix4x4.Scale(new Vector3(unit,unit,1));
            click=e.type==EventType.MouseDown && e.button==0;
            if(click) handDown=true;
            over=false;
            PrepareGlass();
            if(story!=null)
            {
                DrawStory();
                GUI.matrix=old;
                return;
            }
            if(examining!=null) { FadePanel(113); Listing(e); }
            else if(editing) { FadePanel(112); DecorPanel(); }
            else if(networkLayer) { FadePanel(110); NetworkPanel(e); }
            else if(view.Outside) { FadePanel(109); SurfacePanel(); }
            else if(updates) { FadePanel(107); UpdatePanel(); }
            else if(marketOpen) { FadePanel(106); MarketPanel(); }
            else if(warehouse) { FadePanel(111); WarehousePanel(); }
            else if(inspecting) { FadePanel(108); ItemPanel(); }
            else if(manual) { FadePanel(graphics?101:confirm?102:103); if(graphics) GraphicsPanel(e); else Manual(); over=true; }
            else
            {
                opacity=1; lift=0;
                Navigation();
                FadePanel(moving>=0?104:directory?105:selected>=0?1000+selected:0);
                if(moving<0)
                {
                    CargoBar();
                    if(directory) DirectoryPanel();
                    if(selected>=0) Inspector(e);
                    if(!hidden && selected<0 && !directory) { Markers(); GateLabel(); }
                }
                else
                {
                    bool accessible=allowed && Layout.Accessible(S.sites,moving,candidate);
                    Rect info=R(width/2-353,height-93+lift,706,70);
                    Pane(info,26); Glyph(Mark.Move,info.x+34,info.center.y,27,accessible?Aqua:Coral);
                    Center(R(info.x,info.y+6,706,28),Name(moving)+"    /    "+T(!allowed?"blocked":accessible?"free":"noAccess"),15,accessible?Aqua:Coral,true);
                    Center(R(info.x,info.y+33,706,27),T(Layout.Wall(moving)?"wallMove":"relocate"),14,Text);
                }
            }
            opacity=1;
            if(saveFailed || Time.unscaledTime<toastUntil)
            {
                if(!saveFailed) opacity=Mathf.SmoothStep(0,1,Mathf.Min(toastUntil-Time.unscaledTime,Time.unscaledTime+3.2f-toastUntil)*6);
                Rect r=R(width/2-223,83-15*(1-opacity),446,41);
                Pane(r,21); Dot(r.x+18,r.center.y,7,saveFailed?Coral:Ice);
                Center(r,saveFailed?T("failed"):notice,14,saveFailed?Coral:Text,true);
            }
            opacity=1;
            GUI.matrix=old;
            if(examining==null && !warehouse && !marketOpen && !updates) Handle(e,over);
        }
        void GraphicsPanel(Event e)
        {
            float x=width-466+lift,y=height/2-336;
            Pane(R(x,y,442,672),29);
            Glyph(Mark.Adjust,x+36,y+37,22,Ice);
            Label(R(x+56,y+17,195,39),T("quality"),23,Text,true);
            Label(R(x+252,y+18,117,36),fps+" FPS",15,Aqua,true,TextAnchor.MiddleRight);
            if(SymbolButton(R(x+385,y+20,34,34),Mark.Close)) { Fold(Cancel); return; }
            Label(R(x+25,y+53,394,27),T("scaling")+"  "+Mathf.RoundToInt(FilmPass.Scale(S.detail)*100)+"%    /    MSAA "+view.Samples+"x",13,Dim);
            float Adjust(int id,string key,float top,float value,bool discrete=false)
            {
                Rect bar=R(x+39,top+32,364,6);
                if(Touch(Grow(bar,16,12))) slider=id;
                if(slider==id && (e.type==EventType.MouseDown || e.type==EventType.MouseDrag))
                {
                    value=Mathf.Clamp01((pointer.x-bar.x)/bar.width);
                    if(discrete) value=Mathf.Round(value*3)/3;
                    dirty=true;
                }
                Label(R(x+29,top,230,23),T(key),14,Text,true);
                int level=Mathf.RoundToInt(value*3);
                string amount=!discrete?Mathf.RoundToInt(value*100)+"%":id==3?(level==0?T("disabled"):(1<<level)+"x"):T("preset"+level);
                Label(R(x+260,top,151,23),amount,14,Aqua,true,TextAnchor.MiddleRight);
                Rail(bar,value,id,false,discrete?3:0);
                return value;
            }
            Surface(R(x+13,y+91,416,144),19,Quiet);
            Glyph(Mark.Glass,x+39,y+111,18,Ice);
            Label(R(x+54,y+97,314,28),T("interfaceUI"),14,Ice,true);
            S.uiOpacity=Adjust(6,"opacityUI",y+126,S.uiOpacity);
            S.glass=Adjust(7,"glassUI",y+178,S.glass);
            Glyph(Mark.Sun,x+39,y+256,18,Amber);
            Label(R(x+54,y+242,316,28),T("renderUI"),14,Amber,true);
            S.aa=Mathf.RoundToInt(Adjust(3,"aa",y+272,S.aa/3f,true)*3);
            S.detail=Mathf.RoundToInt(Adjust(4,"detail",y+323,S.detail/3f,true)*3);
            S.shadow=Mathf.RoundToInt(Adjust(5,"shadows",y+374,S.shadow/3f,true)*3);
            S.darkness=Adjust(0,"darkness",y+425,S.darkness);
            S.diffuse=Adjust(1,"diffuse",y+476,S.diffuse);
            if(slider>=0 && slider<=5 && (e.type==EventType.MouseDown || e.type==EventType.MouseDrag)) view.Quality(S);
            if(slider>=0 && e.type==EventType.MouseUp) { slider=-1; if(dirty) Save(); }
            Label(R(x+28,y+526,220,32),T("trace"),14,Text,true);
            if(view.Supported)
            {
                if(SwitchGlass(R(x+357,y+530,53,27),0,S.rayTracing)) { S.rayTracing=!S.rayTracing; view.Quality(S); Save(); }
            }
            else Label(R(x+275,y+527,135,33),T("unavailable"),13,Dim,false,TextAnchor.MiddleRight);
            Copy(x+28,y+563,386,45,T("traceNote"),Dim,13);
            if(Button(R(x+21,y+610,195,42),T("defaults")))
            {
                S.aa=S.shadow=S.detail=2; S.glass=.8f; S.uiOpacity=.59f;
                S.darkness=.52f; S.diffuse=.32f; S.rayTracing=false; view.Quality(S); Save();
            }
            if(Button(R(x+225,y+610,195,42),T("done"),true)) Fold(Cancel);
        }
        void Manual()
        {
            Scrim();
            float panelHeight=confirm?259:612;
            float x=(width-650)/2,y=(height-panelHeight)/2+lift;
            Pane(R(x,y,650,panelHeight),30);
            Label(R(x+27,y+16,450,27),T("settings")+"    /    "+VersionName,13,Aqua,true);
            Label(R(x+26,y+43,360,41),T(confirm?"confirm":"controls"),24,Text,true);
            if(SymbolButton(R(x+594,y+21,35,35),Mark.Close)) { Fold(Cancel); return; }
            if(confirm)
            {
                Copy(x+28,y+97,585,65,T("resetHint"),Dim,16);
                if(Button(R(x+25,y+181,292,50),T("back"))) confirm=false;
                if(Button(R(x+331,y+181,292,50),T("yes"),true)) { Cancel(); minutes=0; speed=1; paused=hidden=false; world.Reset(); view.Home(); BeginStory(); }
                return;
            }
            if(Button(R(x+298,y+42,142,39),T("updateMenu"),release!=null)) { updates=true; return; }
            if(Button(R(x+448,y+42,130,39),T("quality")+"   F3")) { graphics=true; return; }
            for(int i=0;i<4;i++)
            {
                float top=y+102+i*77;
                Surface(R(x+20,top,610,71),17,Quiet);
                Glyph(i==0?Mark.Bag:i==1?Mark.Map:i==2?Mark.Move:Mark.Sun,x+45,top+35,19,Ice);
                Label(R(x+64,top,96,71),T(i==0?"helpGames":i==1?"helpCamera":i==2?"helpEdit":"helpView"),14,Text,true);
                Label(R(x+163,top+3,452,65),T("help"+(i+1)),14,Dim,false,TextAnchor.MiddleLeft,true);
            }
            var audio=R(x+223,y+446,313,6);
            Surface(R(x+20,y+421,610,55),17,Quiet);
            Label(R(x+39,y+431,169,34),T("effectsLevel"),15,Text,true);
            if(Touch(Grow(audio,14,14))) slider=28;
            if(slider==28)
            {
                S.effects=Mathf.Clamp01((pointer.x-audio.x)/audio.width);
                dirty=true; LevelEffects();
                if(!handDown) { slider=-1; Sound(Foley.Inspect); Save(); }
            }
            Rail(audio,S.effects,28,false,0);
            Center(R(x+548,y+430,67,36),Mathf.RoundToInt(S.effects*100)+"%",14,Aqua,true);
            if(Button(R(x+21,y+546,608,44),T("replayStory"))) { BeginStory(); return; }
            if(Button(R(x+21,y+491,195,44),T("save"),true) && Save()) Notify("saved");
            if(Button(R(x+226,y+491,195,44),T("new"))) confirm=true;
            if(Button(R(x+431,y+491,198,44),T("exit")) && Save())
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying=false;
#else
                Application.Quit();
#endif
            }
        }
    }
}
