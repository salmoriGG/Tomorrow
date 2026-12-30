using System.Collections.Generic;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        static readonly Color Ice=new Color32(144,236,231,255),Slate=new Color32(40,56,70,203),Quiet=new Color32(12,23,34,137),Hairline=new Color32(203,236,255,50);
        static readonly int BoxId=Shader.PropertyToID("_Box"),TintId=Shader.PropertyToID("_Tint"),FormId=Shader.PropertyToID("_Form"),HandId=Shader.PropertyToID("_Hand"),StateId=Shader.PropertyToID("_State");
        sealed class Spring
        {
            public float x,speed,last;
            public float To(float value,float rate=23)
            {
                float now=Time.unscaledTime,dt=Mathf.Min(.055f,now-last);
                if(last==0 || now-last>.35f) { x=value; speed=0; }
                else if(dt>0)
                {
                    float change=x-value,v=(speed+rate*change)*dt;
                    float damp=Mathf.Exp(-rate*dt);
                    speed=(speed-rate*v)*damp;
                    x=value+(change+v)*damp;
                    if(Mathf.Abs(x-value)<.0004f && Mathf.Abs(speed)<.02f) { x=value; speed=0; }
                }
                last=now;
                return x;
            }
        }
        readonly Dictionary<int,Spring> springs=new Dictionary<int,Spring>();
        readonly List<int> cold=new List<int>();
        Material liquid;
        GUIStyle inputStyle;
        float lift;
        Spring Motion(int key)
        {
            if(!springs.TryGetValue(key,out var s)) springs.Add(key,s=new Spring());
            return s;
        }
        void PrepareGlass()
        {
            if(!paint) return;
            if(liquid==null) liquid=new Material(Resources.Load<Shader>("Liquid"));
            liquid.SetTexture("_SceneTex",view.GlassScene);
            liquid.SetTexture("_FrostTex",view.GlassFrost);
            liquid.SetVector(StateId,new Vector4(S.glass,S.uiOpacity,1/width,1/height));
            if(springs.Count>210 && Time.frameCount%60==0)
            {
                cold.Clear();
                foreach(var p in springs) if(Time.unscaledTime-p.Value.last>1) cold.Add(p.Key);
                foreach(int k in cold) springs.Remove(k);
            }
        }
        void Surface(Rect a,float radius,Color color,int kind=2,float heat=0,float pad=1)
        {
            if(!paint || a.width<=0 || a.height<=0 || opacity<.001f) return;
            var mid=a.center;
            liquid.SetVector(BoxId,new Vector4(mid.x,mid.y,a.width,a.height));
            liquid.SetVector(TintId,color.linear);
            liquid.SetVector(FormId,new Vector4(radius,kind,opacity,pad));
            liquid.SetVector(HandId,new Vector4(pointer.x-mid.x,pointer.y-mid.y,heat,0));
            Graphics.DrawTexture(a,Texture2D.whiteTexture,liquid,0);
        }
        void Pane(Rect r,float radius=23)
        {
            Surface(r,radius,Panel,1,0,12);
            over|=r.Contains(pointer);
        }
        void Dot(float x,float y,float size,Color tint) => Surface(R(x-size*.5f,y-size*.5f,size,size),size*.5f,tint,0);
        static Rect Grow(Rect r,float w,float h) => R(r.x-w,r.y-h,r.width+w*2,r.height+h*2);
        float Swell(Rect r,int seed=0)
        {
            if(!paint) return 0;
            int key=unchecked(Mathf.RoundToInt(r.x)*9091+Mathf.RoundToInt(r.y)*41+(int)r.width+seed*100000);
            var wave=Motion(key);
            bool hot=r.Contains(pointer);
            return wave.To(hot?1:0,25);
        }
        Rect Resin(Rect r,bool primary=false,float radius=18)
        {
            bool down=handDown && r.Contains(pointer);
            float wave=Swell(r),grow=wave*(down?-1.45f:1.42f);
            var a=Grow(r,grow,grow);
            a.x+=wave*Mathf.Clamp((pointer.x-r.center.x)*.033f,-1.9f,1.9f);
            a.y-=.65f*wave;
            Surface(a,Mathf.Min(radius,a.height*.5f),primary?Color.Lerp(Ice,Text,wave*.4f):Color.Lerp(Slate,Edge,wave*.9f),primary?3:2,wave);
            return a;
        }
        bool handDown;
        void RestGlass()
        {
            if(liquid!=null) Destroy(liquid);
            if(symbols!=null) Destroy(symbols);
        }
        void Rule(float x,float y,float w) => Fill(R(x,y,w,1),Hairline);
        void Scrim(float weight=.52f)
        {
            over=true;
            Fill(R(0,0,width,height),new Color(.008f,.022f,.044f,weight*(.48f+.52f*S.uiOpacity)));
        }
        bool SwitchGlass(Rect area,int id,bool on)
        {
            float t=paint?Motion(-300-id).To(on?1:0,23):on?1:0;
            float lens=4*t*(1-t),hover=Swell(area);
            Surface(area,area.height*.5f,Color.Lerp(Slate,new Color32(45,164,162,255),t),2,hover);
            float size=area.height-8;
            var thumb=R(area.x+4+t*(area.width-area.height),area.y+4,size,size);
            Surface(Grow(thumb,lens*5+hover,lens*3+hover),size,Text,lens>.08f?4:3,hover);
            return Touch(area);
        }
        void Rail(Rect rail,float t,int id,bool thermal=false,int ticks=0)
        {
            if(!paint) return;
            t=Mathf.Clamp01(t);
            var ball=Motion(-120-id);
            float f=ball.To(t,slider==id?52:28);
            float stretch=Mathf.Min(1,Mathf.Abs(ball.speed)*.27f);
            float held=Motion(-200-id).To(slider==id?1:0,36);
            float hot=Motion(-230-id).To(Grow(rail,10,13).Contains(pointer)?1:0,24);
            float y=rail.center.y,x=rail.x+f*rail.width;
            Surface(rail,5,new Color32(215,228,245,55),0);
            if(thermal)
            {
                for(int k=0;k<36;k++) Fill(R(rail.x+rail.width*k/36,rail.y,rail.width/36+1,rail.height),Color.Lerp(Amber,new Color(.45f,.78f,1),k/35f));
            }
            else Surface(R(rail.x,rail.y,f*rail.width,rail.height),5,Ice,0);
            for(int k=1;k<ticks;k++) Dot(rail.x+k*rail.width/ticks,y,3,Ink);
            var bead=Grow(R(x-12,y-8,24,16),2*hot+held*7+5*stretch,1.6f*hot+3*held);
            Surface(bead,16,Text,held>.12f?4:3,held,4);
        }
        int Tabs(int id,Rect r,int current,int count,System.Func<int,string> label)
        {
            float step=(r.width-6)/count;
            Surface(r,r.height*.5f,Quiet,2);
            var spring=Motion(-1000-id);
            float pos=paint?spring.To(current):current;
            var lens=R(r.x+3+pos*step,r.y+3,step,r.height-6);
            float pulse=Mathf.Min(1,Mathf.Abs(spring.speed)*.08f);
            Surface(Grow(lens,pulse*3,pulse*.8f),r.height,Ice,3,pulse);
            int next=current;
            for(int k=0;k<count;k++)
            {
                var b=R(r.x+3+k*step,r.y+2,step,r.height-4);
                float hot=Swell(b,2);
                if(hot>.02f && k!=current) Surface(b,r.height,new Color(.8f,1,1,.115f*hot),0);
                float proximity=1-Mathf.Clamp01(Mathf.Abs(k-pos)*1.75f);
                Center(b,label(k),proximity>.76f?14:13,Color.Lerp(Text,Ink,proximity),true);
                if(Touch(b)) next=k;
            }
            return next;
        }
        string Field(Rect r,string name,string value,int limit,string hint="")
        {
            GUI.SetNextControlName(name);
            bool focus=GUI.GetNameOfFocusedControl()==name;
            Surface(r,15,focus?Edge:Quiet,2,focus?1:0);
            if(inputStyle==null || inputStyle.font!=(translated?packFont:null))
            {
                inputStyle=new GUIStyle(GUIStyle.none){fontSize=15,alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,font=translated?packFont:null,padding=new RectOffset(13,12,0,0)};
                inputStyle.normal.textColor=inputStyle.focused.textColor=inputStyle.hover.textColor=inputStyle.active.textColor=Text;
            }
            var result=GUI.TextField(r,value,limit,inputStyle);
            if(!focus && value.Length==0) Label(R(r.x+13,r.y,r.width-27,r.height),hint,13,Dim);
            return result;
        }
    }
}
