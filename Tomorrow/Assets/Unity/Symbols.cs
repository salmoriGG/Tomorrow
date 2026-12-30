using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        enum Mark { Grid,Home,Map,Exit,Pin,Bag,Adjust,Help,Bolt,Water,Pause,Play,Close,Left,Right,Sun,Box,Glass,Receive,Clock,Move,Link,Update,Search }
        Texture2D symbols;
        void DrawSymbols()
        {
            const int size=72,stride=size*6;
            symbols=new Texture2D(stride,size*4,TextureFormat.RGBA32,true){filterMode=FilterMode.Trilinear,wrapMode=TextureWrapMode.Clamp};
            var data=new Color32[stride*size*4];
            int id=0;
            float pen=1.8f;
            void Segment(float a,float b,float c,float d)
            {
                var start=new Vector2(a,b); var delta=new Vector2(c-a,d-b);
                float t=1/Mathf.Max(.00001f,delta.sqrMagnitude);
                int left=Mathf.Max(0,(int)(3*Mathf.Min(a,c))-6),right=Mathf.Min(size,(int)(3*Mathf.Max(a,c))+7);
                int bottom=Mathf.Max(0,(int)(3*Mathf.Min(b,d))-6),top=Mathf.Min(size,(int)(3*Mathf.Max(b,d))+7);
                for(int y=bottom;y<top;y++) for(int x=left;x<right;x++)
                {
                    var v=new Vector2((x+.5f)/3,(y+.5f)/3)-start;
                    var p=v-delta*Mathf.Clamp01(Vector2.Dot(v,delta)*t);
                    int index=(id/6*size+size-1-y)*stride+(id%6*size+x);
                    byte alpha=(byte)(255*Mathf.Clamp01(.5f+1.5f*pen-p.magnitude*3));
                    if(data[index].a<alpha) data[index]=new Color32(255,255,255,alpha);
                }
            }
            void PathLine(params float[] xy) { for(int i=2;i<xy.Length;i+=2) Segment(xy[i-2],xy[i-1],xy[i],xy[i+1]); }
            void Arc(float cx,float cy,float r,float a=0,float b=360)
            {
                Vector2 P(float v) => new Vector2(cx+r*Mathf.Cos(v*Mathf.Deg2Rad),cy+r*Mathf.Sin(v*Mathf.Deg2Rad));
                var prior=P(a);
                for(int j=1;j<=36;j++) { var p=P(Mathf.Lerp(a,b,j/36f)); Segment(prior.x,prior.y,p.x,p.y); prior=p; }
            }
            id=(int)Mark.Grid;
            for(int j=0;j<4;j++) { int x=j%2*10+4,y=j/2*10+4; PathLine(x,y,x+6,y,x+6,y+6,x,y+6,x,y); }
            id=(int)Mark.Home; PathLine(3,11,12,3,21,11); PathLine(5,10,5,20,10,20,10,14,14,14,14,20,19,20,19,10);
            id=(int)Mark.Map; PathLine(3,6,9,3,15,6,21,3,21,18,15,21,9,18,3,21,3,6); Segment(9,3,9,18); Segment(15,6,15,21);
            id=(int)Mark.Exit; PathLine(3,20,8,20,8,15,13,15,13,10,18,10,18,5,21,5); PathLine(4,11,11,4,5,4); Segment(11,4,11,9);
            id=(int)Mark.Pin; Arc(12,10,7,-225,45); PathLine(7,15,12,21,17,15); Arc(12,10,2.25f);
            id=(int)Mark.Bag; PathLine(5,8,19,8,20,20,4,20,5,8); Arc(12,7,4,180,360); Segment(8,7,8,10); Segment(16,7,16,10);
            id=(int)Mark.Adjust;
            for(int j=0;j<3;j++) { int x=j==1?16:8,y=5+7*j; Segment(3,y,x-2,y); Segment(x+2,y,21,y); Arc(x,y,2); }
            id=(int)Mark.Help; Arc(12,12,9); Arc(12,9,3,185,434); Segment(12.7f,12,12,13.5f); Segment(12,16.5f,12,16.7f);
            id=(int)Mark.Bolt; PathLine(14,2,5,14,11,14,10,22,19,10,13,10,14,2);
            id=(int)Mark.Water; Arc(12,14,6.5f,-31,211); PathLine(6.4f,10.7f,12,2.8f,17.6f,10.7f); Arc(12,14,3.4f,99,154);
            id=(int)Mark.Pause; pen=3; Segment(8,5,8,19); Segment(16,5,16,19); pen=1.9f;
            id=(int)Mark.Play; PathLine(7,4,19,12,7,20,7,4);
            id=(int)Mark.Close; Segment(6,6,18,18); Segment(18,6,6,18);
            id=(int)Mark.Left; PathLine(15,5,8,12,15,19);
            id=(int)Mark.Right; PathLine(9,5,16,12,9,19);
            id=(int)Mark.Sun; Arc(12,12,4); for(int j=0;j<8;j++) { float a=j*Mathf.PI/4,x=Mathf.Cos(a),y=Mathf.Sin(a); Segment(12+7*x,12+7*y,12+9*x,12+9*y); }
            id=(int)Mark.Box; PathLine(3,7,12,3,21,7,21,17,12,21,3,17,3,7,12,11,21,7); Segment(12,11,12,21);
            id=(int)Mark.Glass; Arc(12,12,9); Arc(12,12,5.8f,191,266); Arc(12,12,5.8f,15,60);
            id=(int)Mark.Receive; PathLine(3,13,3,20,21,20,21,13); Segment(12,3,12,15); PathLine(7,10,12,15,17,10);
            id=(int)Mark.Clock; Arc(12,12,9); PathLine(12,6,12,12,16,14);
            id=(int)Mark.Move; Segment(3,12,21,12); Segment(12,3,12,21); PathLine(9,6,12,3,15,6); PathLine(9,18,12,21,15,18); PathLine(6,9,3,12,6,15); PathLine(18,9,21,12,18,15);
            id=(int)Mark.Link; Arc(8,16,5,44,226); Arc(16,8,5,224,406); Segment(8,16,16,8);
            id=(int)Mark.Update; Arc(12,12,8,-56,226); PathLine(3,4,6.5f,6.5f,3,9);
            id=(int)Mark.Search; Arc(10,10,6.5f); Segment(15,15,20,20);
            symbols.SetPixels32(data); symbols.Apply(true,true);
        }
        void Glyph(Mark shape,float cx,float cy,float size,Color color)
        {
            if(!paint) return;
            if(symbols==null) DrawSymbols();
            color.a*=opacity; GUI.color=color;
            int id=(int)shape;
            GUI.DrawTextureWithTexCoords(R(cx-size*.5f,cy-size*.5f,size,size),symbols,R(id%6/6f,id/6/4f,1/6f,.25f));
            GUI.color=Color.white;
        }
        bool SymbolButton(Rect r,Mark shape,bool on=false)
        {
            var a=Resin(r,on,25);
            Glyph(shape,a.center.x,a.center.y,Mathf.Min(22,a.height*.58f),on?Ink:Text);
            return Touch(r);
        }
    }
}
