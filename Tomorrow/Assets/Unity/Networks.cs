using System.Collections.Generic;
using UnityEngine;

namespace Tomorrow
{
    sealed partial class HideoutView
    {
        bool utilityView;
        public void NetworkCamera(bool active,float scale=1,float left=0,float top=0)
        {
            if(active)
            {
                if(!utilityView)
                {
                    savedCenter=center; savedPitch=pitch; savedYaw=yaw; savedZoom=zoom;
                    film.Transition(); utilityView=true;
                }
                yaw=0; pitch=90; zoom=Screen.height*Layout.Cell/(2*scale*Mathf.Max(1,1.62f/((float)Screen.width/Screen.height)));
                center=new Vector3((Screen.width*.5f-left)*Layout.Cell/scale,0,(top-Screen.height*.5f)*Layout.Cell/scale);
            }
            else
            {
                if(!utilityView) return;
                utilityView=false; film.Transition(); center=savedCenter; pitch=savedPitch; yaw=savedYaw; zoom=savedZoom;
            }
            SnapCamera();
        }
    }

    public sealed partial class HideoutHost
    {
        bool networkLayer;
        int networkPage,chosenRun=-1,netWidth,netHeight;
        LineType channelType;
        ServiceRun draft;
        readonly List<int> routeKeys=new List<int>();
        Rect boardArea;
        float cellPixels;
        Texture2D coverage;
        const int ReachWidth=Layout.Columns+2,ReachHeight=Layout.Rows+2;
        readonly Color32[] pixels=new Color32[ReachWidth*ReachHeight];
        int previewAt=-2,hoveredNode=-1;
        bool serviceDirty;
        void Plan(LineType medium)
        {
            Cancel(); keys.Clear(); networkLayer=true; handDown=false;
            netWidth=netHeight=0; ChangeChannel(medium);
        }
        void ChangeChannel(LineType medium)
        {
            channelType=medium; draft=null; networkPage=0; chosenRun=-1;
            ListRuns();
        }
        void ListRuns()
        {
            routeKeys.Clear(); var u=S.utilities;
            for(int k=u.runs.Count-1;k>=0;k--) if(u.runs[k].type==channelType) routeKeys.Add(k);
            for(int k=0;k<u.lines.Count;k++) if(u.lines[k].type==channelType) routeKeys.Add(-2-k);
            serviceDirty=wiringDirty=true;
        }
        void EndPlan()
        {
            networkLayer=false; draft=null; view.NetworkCamera(false); keys.Clear(); handDown=false;
        }
        void PlanKey(KeyCode key)
        {
            if(key==KeyCode.Escape && draft!=null) { draft=null; serviceDirty=true; return; }
            if(key==KeyCode.V || key==KeyCode.Escape) Fold(EndPlan);
            if(key==KeyCode.Backspace) UndoPoint();
            if(key==KeyCode.Return || key==KeyCode.KeypadEnter) SubmitRun();
        }
        void UndoPoint()
        {
            if(draft==null) return;
            if(draft.points.Count==1) draft=null;
            else draft.points.RemoveAt(draft.points.Count-1);
            serviceDirty=true;
        }
        void SubmitRun()
        {
            if(draft==null || channelType==LineType.Data) return;
            string status=world.Lay(draft);
            Notify(status);
            if(status=="routePlaced") { ChangeChannel(channelType); chosenRun=routeKeys[0]; }
        }
        Vector2 At(int pt) => new Vector2(boardArea.x+(ServiceRun.X(pt)+.5f)*cellPixels,boardArea.y+(ServiceRun.Z(pt)+.5f)*cellPixels);
        Rect Foot(int i)
        {
            Site s=S.sites[i];
            return R(boardArea.x+s.x*cellPixels,boardArea.y+s.z*cellPixels,Layout.W(i,s)*cellPixels,Layout.D(i,s)*cellPixels);
        }
        bool Output(int i) => i>=0 && S.utilities.HasOutlet(i,channelType) && S.Accessible(i);
        void PaintReach(int hoverCell)
        {
            if(!paint || channelType==LineType.Data) return;
            if(coverage==null)
            {
                coverage=new Texture2D(ReachWidth,ReachHeight,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                serviceDirty=true;
            }
            if(draft==null) hoverCell=-1;
            if(serviceDirty || previewAt!=hoverCell)
            {
                System.Array.Clear(pixels,0,pixels.Length);
                void Segment(int a,int b,Color tint)
                {
                    int ax=ServiceRun.X(a),az=ServiceRun.Z(a),bx=ServiceRun.X(b),bz=ServiceRun.Z(b),r=ServiceRun.Radius;
                    for(int y=Mathf.Max(-1,Mathf.Min(az,bz)-r);y<=Mathf.Min(Layout.Rows,Mathf.Max(az,bz)+r);y++)
                        for(int x=Mathf.Max(-1,Mathf.Min(ax,bx)-r);x<=Mathf.Min(Layout.Columns,Mathf.Max(ax,bx)+r);x++)
                            if(ServiceRun.Gap(a,b,x,y)<=r*r) pixels[(Layout.Rows-y)*ReachWidth+x+1]=tint;
                }
                void Trace(ServiceRun run,Color tint)
                {
                    for(int k=1;k<run.points.Count;k++) Segment(run.points[k-1],run.points[k],tint);
                }
                foreach(var run in S.utilities.runs) if(run.type==channelType && !S.utilities.Mounted(run.source))
                {
                    Color ink=CableColor(run.type); ink.a=.19f; Trace(run,ink);
                }
                if(draft!=null)
                {
                    var ink=Ice; ink.a=.36f; Trace(draft,ink);
                    if(hoverCell>=0) Segment(draft.points[draft.points.Count-1],hoverCell,ink);
                }
                coverage.SetPixels32(pixels); coverage.Apply(false,false); previewAt=hoverCell; serviceDirty=false;
            }
            GUI.color=new Color(1,1,1,opacity); GUI.DrawTexture(Grow(boardArea,cellPixels,cellPixels),coverage); GUI.color=Color.white;
        }
        partial void DrawExtraWiring(Rect board,float cell,LineType focus);

        struct WireSpan
        {
            public Vector2 a,b,offset;
            public LineType medium;
            public int owner,track;
            public float laneWidth;
            public bool feeder;
        }
        readonly List<WireSpan> spans=new List<WireSpan>();
        readonly int[] servedBy=new int[Layout.Count];
        readonly bool[] outlets=new bool[Layout.Count],portsHere=new bool[Layout.Count];
        readonly Dictionary<Vector3Int,int> tracks=new Dictionary<Vector3Int,int>();
        readonly List<int> trackMasks=new List<int>();
        bool wiringDirty;
        int linkTotal;
        static Vector2 Closest(Vector2 a,Vector2 b,Vector2 p)
        {
            Vector2 d=b-a;
            return a+d*Mathf.Clamp01(Vector2.Dot(p-a,d)/Mathf.Max(.0001f,d.sqrMagnitude));
        }
        Vector2 Tap(ServiceRun run,Vector2 p)
        {
            var near=At(run.points[0]);
            for(int k=1;k<run.points.Count;k++)
            {
                var q=Closest(At(run.points[k-1]),At(run.points[k]),p);
                if((p-q).sqrMagnitude<(p-near).sqrMagnitude) near=q;
            }
            return near;
        }
        void AddSpan(Vector2 a,Vector2 b,LineType medium,int owner,bool feeder=false)
        {
            if((a-b).sqrMagnitude<.01f) return;
            var d=(b-a).normalized;
            if(d.x<0 || d.x==0 && d.y<0) d=-d;
            var normal=new Vector2(-d.y,d.x);
            var key=new Vector3Int(Mathf.RoundToInt(d.x*10000),Mathf.RoundToInt(d.y*10000),Mathf.RoundToInt(Vector2.Dot(normal,a)*10));
            if(!tracks.TryGetValue(key,out int group))
            {
                group=trackMasks.Count; tracks.Add(key,group); trackMasks.Add(0);
            }
            trackMasks[group]|=1<<(int)medium;
            spans.Add(new WireSpan { a=a,b=b,medium=medium,owner=owner,feeder=feeder,track=group,offset=normal });
        }
        void MapWiring()
        {
            var u=S.utilities;
            spans.Clear(); tracks.Clear(); trackMasks.Clear(); linkTotal=0;
            for(int i=0;i<Layout.Count;i++)
            {
                servedBy[i]=-1;
                portsHere[i]=!u.Mounted(i) && UtilityGrid.SocketAt(i,channelType);
                outlets[i]=portsHere[i] && Output(i);
            }
            for(int i=0;i<u.runs.Count;i++)
            {
                var run=u.runs[i];
                var a=At(run.points[0]);
                var start=run.parent==0?Foot(run.source).center:Tap(u.runs[run.parent-1],a);
                AddSpan(start,a,run.type,i);
                for(int k=1;k<run.points.Count;k++)
                {
                    var b=At(run.points[k]);
                    AddSpan(a,b,run.type,i); a=b;
                }
            }
            foreach(var c in u.Links)
            {
                int direct=u.Find(c.from,c.to,c.type);
                int id=direct<0?-1:-2-direct;
                var a=Foot(c.from).center;
                var b=Foot(c.to).center;
                if(direct<0)
                {
                    for(int k=0;k<u.runs.Count;k++)
                    {
                        var run=u.runs[k];
                        if(run.source!=c.from || run.type!=c.type || !run.Covers(S,c.to)) continue;
                        id=k; a=Tap(run,b); break;
                    }
                }
                AddSpan(a,b,c.type,id,direct<0);
                if(c.type!=channelType || u.Suspended(c)) continue;
                linkTotal++;
                servedBy[c.to]=id;
                if(c.type==LineType.Data) servedBy[c.from]=id;
            }
            for(int k=0;k<spans.Count;k++)
            {
                var span=spans[k];
                int mask=trackMasks[span.track],count=0,before=0;
                for(int j=0;j<5;j++) if((mask&(1<<j))!=0)
                {
                    count++; if(j<(int)span.medium) before++;
                }
                float step=Mathf.Min(3.6f,10f/count);
                span.laneWidth=count==1?5:step-.35f;
                span.offset*=(before-(count-1)*.5f)*step;
                spans[k]=span;
            }
            wiringDirty=false;
        }
        Color WireTone(LineType medium)
        {
            var color=CableColor(medium);
            if(medium!=channelType) color.a=.74f;
            return color;
        }
        void DrawCable(Vector2 a,Vector2 b,LineType medium)
        {
            if(!paint) return;
            float w=medium==channelType?2.6f:1.9f;
            Stroke(a.x,a.y,b.x,b.y,Ink,w+2);
            Stroke(a.x,a.y,b.x,b.y,WireTone(medium),w);
        }
        void RenderWiring()
        {
            if(!paint) return;
            for(int pass=0;pass<3;pass++)
            foreach(var span in spans)
            {
                bool focus=span.medium==channelType;
                if(pass==1 && focus || pass==2 && !focus) continue;
                bool selected=span.owner!=-1 && span.owner==chosenRun;
                var tint=WireTone(span.medium);
                float thick=span.feeder?1.9f:focus?3.1f:2.1f;
                if(selected) { tint=Color.Lerp(tint,Text,.48f); thick+=1; }
                thick=Mathf.Min(span.laneWidth,thick);
                var a=span.a+span.offset; var b=span.b+span.offset;
                if(pass==0) { tint=Ink; thick+=2; }
                Stroke(a.x,a.y,b.x,b.y,tint,thick);
                if(span.offset.sqrMagnitude>0)
                {
                    Stroke(a.x,a.y,span.a.x,span.a.y,tint,thick);
                    Stroke(b.x,b.y,span.b.x,span.b.y,tint,thick);
                }
                if(pass>0 && span.feeder)
                {
                    Dot(a.x,a.y,6,Ink); Dot(a.x,a.y,4,tint);
                }
                if(pass>0 && !focus && (span.feeder || span.owner<0))
                {
                    Dot(b.x,b.y,7,Ink); Dot(b.x,b.y,5,tint);
                    if(!span.feeder) { Dot(a.x,a.y,7,Ink); Dot(a.x,a.y,5,tint); }
                }
            }
            foreach(var run in S.utilities.runs)
            {
                bool focus=run.type==channelType;
                for(int k=run.parent>0?0:1;k<run.points.Count;k++)
                {
                    var p=At(run.points[k]);
                    float size=k==0?10:focus?7:5;
                    Dot(p.x,p.y,size+2,Ink); Dot(p.x,p.y,size,WireTone(run.type));
                    if(k==0) Dot(p.x,p.y,4,Ink);
                }
            }
            DrawExtraWiring(boardArea,cellPixels,channelType);
        }
        void DrawDraft(int hoverCell)
        {
            if(draft==null || !paint) return;
            var a=At(draft.points[0]);
            var origin=draft.parent==0?Foot(draft.source).center:Tap(S.utilities.runs[draft.parent-1],a);
            if(channelType==LineType.Data) a=origin;
            else DrawCable(origin,a,channelType);
            for(int k=1;k<draft.points.Count;k++)
            {
                var b=At(draft.points[k]);
                Stroke(a.x,a.y,b.x,b.y,Ink,6); Stroke(a.x,a.y,b.x,b.y,Ice,3.5f);
                Dot(b.x,b.y,7,Text); a=b;
            }
            if(hoverCell<0 && hoveredNode<0) return;
            var end=channelType==LineType.Data && hoveredNode>=0?Foot(hoveredNode).center:hoverCell>=0?At(hoverCell):pointer;
            int n=Mathf.Max(1,Mathf.CeilToInt((end-a).magnitude/12));
            for(int k=0;k<n;k++)
            {
                var p=Vector2.Lerp(a,end,k/(float)n); var q=Vector2.Lerp(a,end,(k+.65f)/n);
                Stroke(p.x,p.y,q.x,q.y,Text,2.3f);
            }
            Dot(end.x,end.y,9,Ink); Dot(end.x,end.y,6,Ice);
        }
        void PinOutlet(Vector2 p,Color tint)
        {
            Dot(p.x,p.y,19,Ink); Dot(p.x,p.y,15,tint);
            Fill(R(p.x-4.5f,p.y-1,9,2),Ink); Fill(R(p.x-1,p.y-4.5f,2,9),Ink);
        }
        void PlanBoard()
        {
            if(wiringDirty) MapWiring();
            var u=S.utilities;
            var tint=CableColor(channelType);
            int hoverCell=boardArea.Contains(pointer)?ServiceRun.Cell(Mathf.FloorToInt((pointer.x-boardArea.x)/cellPixels),Mathf.FloorToInt((pointer.y-boardArea.y)/cellPixels)):-1;
            hoveredNode=-1;
            Fill(Grow(boardArea,cellPixels,cellPixels),new Color(.02f,.065f,.105f,.42f));
            PaintReach(hoverCell);
            for(int i=0;i<=Layout.Columns;i++)
                Fill(R(boardArea.x+cellPixels*i,boardArea.y,.75f,boardArea.height),new Color(.66f,.88f,.96f,i%5==0?.24f:.11f));
            for(int i=0;i<=Layout.Rows;i++)
                Fill(R(boardArea.x,boardArea.y+cellPixels*i,boardArea.width,.75f),new Color(.66f,.88f,.96f,i%5==0?.24f:.11f));
            Outline(boardArea,Hairline,1);
            for(int i=0;i<Layout.Count;i++)
            {
                if(u.Mounted(i)) continue;
                Rect block=Foot(i);
                bool hot=block.Contains(pointer);
                if(hot) hoveredNode=i;
                if(!portsHere[i]) { Fill(block,new Color(0,0,0,.34f)); continue; }
                bool served=servedBy[i]!=-1;
                Color pen=hot?Text:outlets[i]?tint:served?Ice:Dim;
                Outline(block,pen,hot || served && chosenRun==servedBy[i]?2:1);
            }
            int branch=-1;
            if(draft==null && hoverCell>=0)
            {
                foreach(int id in routeKeys)
                {
                    if(id<0 || u.Mounted(u.runs[id].source) || !u.runs[id].Junction(hoverCell)) continue;
                    if(branch<0 || id==chosenRun) branch=id;
                    if(id==chosenRun) break;
                }
                if(branch>=0 && hoveredNode==u.runs[branch].source && outlets[hoveredNode]) branch=-1;
            }
            if(hoverCell>=0 && (draft!=null || branch>=0))
            {
                var p=At(hoverCell);
                Outline(R(p.x-cellPixels*.5f,p.y-cellPixels*.5f,cellPixels,cellPixels),Text,1.4f);
            }
            RenderWiring();
            DrawDraft(hoverCell);
            for(int i=0;i<Layout.Count;i++)
            {
                if(!portsHere[i]) continue;
                var v=Foot(i).center;
                if(outlets[i]) PinOutlet(v,draft!=null && draft.source==i?Ice:tint);
                else
                {
                    bool served=servedBy[i]!=-1;
                    Dot(v.x,v.y,served?10:7,Ink); Dot(v.x,v.y,served?7:4,served?Ice:Dim);
                }
            }
            if(branch>=0) PinOutlet(At(hoverCell),Ice);
            if(Touch(Grow(boardArea,cellPixels,cellPixels))) BoardClick(branch,hoverCell);
            NetworkLegend(branch,hoverCell);
        }
        void BoardClick(int branch,int hoverCell)
        {
            var u=S.utilities;
            if(draft==null)
            {
                if(branch>=0)
                {
                    chosenRun=branch; networkPage=routeKeys.IndexOf(branch)/4;
                    draft=new ServiceRun { source=u.runs[branch].source,type=channelType,parent=branch+1 };
                    draft.points.Add(hoverCell); serviceDirty=true;
                }
                else if(hoveredNode>=0 && outlets[hoveredNode])
                {
                    chosenRun=-1; draft=new ServiceRun { source=hoveredNode,type=channelType };
                    draft.points.Add(ServiceRun.Origin(S,hoveredNode)); serviceDirty=true;
                }
                else if(hoveredNode>=0 && servedBy[hoveredNode]!=-1)
                {
                    chosenRun=servedBy[hoveredNode]; networkPage=routeKeys.IndexOf(chosenRun)/4;
                }
                else Notify(channelType==LineType.Data?"pipeDataStart":"pickOutlet");
            }
            else if(channelType==LineType.Data)
            {
                if(hoveredNode<0) { Notify("edgeRequired"); return; }
                string answer=world.Wire(new Circuit(draft.source,hoveredNode,channelType));
                Notify(answer); if(answer=="connected") ChangeChannel(channelType);
            }
            else if(hoverCell>=0 && draft.points[draft.points.Count-1]!=hoverCell)
            {
                if(draft.points.Count>=ServiceRun.MaxPoints) { Notify("lineLimit"); return; }
                draft.points.Add(hoverCell); serviceDirty=true;
            }
        }
        void NetworkLegend(int branch,int cell)
        {
            float x=18,y=height-59+lift;
            var r=R(x,y,width-396,44);
            Pane(r,22);
            PinOutlet(new Vector2(x+24,y+22),CableColor(channelType));
            Label(R(x+40,y,90,44),T("pipeSource"),13,Text,true);
            Dot(x+133,y+22,9,Ice);
            Label(R(x+145,y,102,44),T("pipeServed"),13,Text,true);
            Dot(x+253,y+22,11,Ice); Dot(x+253,y+22,5,Ink);
            Label(R(x+265,y,88,44),T("pipeTap"),13,Text,true);
            if(channelType!=LineType.Data)
            {
                var shade=CableColor(channelType); shade.a=.45f;
                Fill(R(x+360,y+16,13,13),shade);
                Label(R(x+382,y,100,44),T("pipeCover"),13,Text,true);
            }
            Fill(R(x+486,y+10,1,24),Hairline);
            string hint=branch>=0?T("relayHere")+"   #"+(branch+1):hoveredNode>=0?Name(hoveredNode):T("pipeAll");
            Label(R(x+504,y,r.width-605,44),hint,13,branch>=0?Ice:Text,true);
            if(cell>=0) Label(R(r.xMax-98,y,80,44),(ServiceRun.X(cell)+1)+"  :  "+(ServiceRun.Z(cell)+1),13,Dim,true,TextAnchor.MiddleRight);
        }
        bool PipeAction(Rect area,string text,bool enabled,bool primary=false)
        {
            if(enabled) return Button(area,text,primary);
            Surface(area,17,Quiet);
            Center(area,text,13,Dim,true);
            return false;
        }
        void NetworkGuide(float x,float y)
        {
            bool data=channelType==LineType.Data;
            var tint=CableColor(channelType);
            Pane(R(x,y,342,220),25);
            Surface(R(x+17,y+15,38,38),15,Quiet);
            Glyph(channelType==LineType.Power?Mark.Bolt:channelType>=LineType.Water?Mark.Water:Mark.Link,x+36,y+34,22,tint);
            Label(R(x+66,y+11,132,27),T("wire"+(int)channelType),19,Text,true);
            Label(R(x+66,y+36,132,21),T("pipeLinks")+"   "+linkTotal,12,Dim,true);
            Surface(R(x+203,y+19,122,31),15,Quiet);
            Center(R(x+203,y+19,122,31),T(data?"edgeOnly":"reach"),13,tint,true);
            Rule(x+18,y+66,306);
            string title=draft==null?T(data?"pipeDataStart":"pickOutlet"):Name(draft.source);
            Label(R(x+19,y+72,264,29),title,15,Ice,true);
            if(draft!=null && !data) Label(R(x+279,y+72,44,29),draft.points.Count+"/"+ServiceRun.MaxPoints,12,Dim,true,TextAnchor.MiddleRight);
            Copy(x+19,y+103,304,58,T(data?"dataLayer":draft==null?"layStart":"layTip"),Dim,14);
            if(PipeAction(R(x+16,y+167,122,37),T("layUndo"),draft!=null && !data)) UndoPoint();
            if(PipeAction(R(x+146,y+167,180,37),T(data?"back":"layDone"),draft!=null && (data || draft.points.Count>1),true))
            {
                if(data) UndoPoint(); else SubmitRun();
            }
        }
        void NetworkList(float x,float y)
        {
            Pane(R(x,y,342,386),25);
            Label(R(x+19,y+7,248,40),T("layerRuns"),17,Text,true);
            Surface(R(x+270,y+13,55,28),14,Quiet);
            Center(R(x+270,y+13,55,28),routeKeys.Count.ToString(),14,Ice,true);
            int pages=Mathf.Max(1,(routeKeys.Count+3)/4);
            if(routeKeys.Count==0)
            {
                Surface(R(x+15,y+54,312,211),19,Quiet);
                Glyph(Mark.Link,x+171,y+132,35,Dim);
                Center(R(x+20,y+162,302,36),T("pipeEmpty"),14,Dim,true);
            }
            for(int j=0;j<4 && networkPage*4+j<routeKeys.Count;j++)
            {
                int id=routeKeys[networkPage*4+j];
                string badge,title,detail;
                if(id>=0)
                {
                    var run=S.utilities.runs[id];
                    badge="#"+(id+1); title=Name(run.source);
                    if(S.utilities.Mounted(run.source)) title+="  /  "+T("linePaused");
                    detail=(run.parent>0?T("pipeFrom")+" #"+run.parent:T("pipeMain"))+"    /    "+(run.points.Count-1)+" "+T("runParts");
                }
                else
                {
                    var c=S.utilities.lines[-2-id];
                    badge=T(S.utilities.Suspended(c)?"linePaused":"pipeDirect"); title=Name(c.from); detail=">   "+Name(c.to);
                }
                var row=R(x+15,y+52+55*j,312,49);
                bool active=id==chosenRun;
                var a=Resin(row,active,16);
                Surface(R(a.x+8,a.y+8,63,33),12,active?Ink:Quiet,0);
                Center(R(a.x+8,a.y+8,63,33),badge,12,active?Ice:Text,true);
                Label(R(a.x+82,a.y+4,220,21),title,14,active?Ink:Text,true);
                Label(R(a.x+82,a.y+24,220,20),detail,12,active?Ink:Dim);
                if(Touch(row)) { chosenRun=active && draft==null?-1:id; draft=null; serviceDirty=true; }
            }
            int page=networkPage;
            if(Button(R(x+15,y+277,51,34),"<")) page--;
            Center(R(x+69,y+277,204,34),(networkPage+1)+"   /   "+pages,13,Dim,true);
            if(Button(R(x+276,y+277,51,34),">")) page++;
            page=Mathf.Clamp(page,0,pages-1);
            if(page!=networkPage) { networkPage=page; chosenRun=-1; }
            Rule(x+18,y+321,306);
            bool enabled=chosenRun!=-1 && draft==null;
            bool locked=enabled && chosenRun>=0 && S.utilities.runs.Exists(run=>run.parent==chosenRun+1);
            var action=R(x+15,y+331,312,40);
            if(locked)
            {
                Surface(action,18,Quiet); Center(action,T("branchFirst"),13,Amber,true);
            }
            else if(PipeAction(action,T("liftLine"),enabled))
            {
                string result=chosenRun<0?world.Unwire(-2-chosenRun):world.Lift(chosenRun);
                Notify(result);
                if(result!="disconnected") return;
                chosenRun=-1; ListRuns(); networkPage=Mathf.Min(networkPage,Mathf.Max(0,(routeKeys.Count-1)/4));
            }
        }
        void NetworkPanel(Event e)
        {
            over=true;
            float x=width-360,y=(height-618)*.5f+32+lift;
            cellPixels=Mathf.Min((width-398)/(Layout.Columns+2),(height-166)/(Layout.Rows+2));
            boardArea=R((width-360-cellPixels*Layout.Columns)*.5f,(height+10-cellPixels*Layout.Rows)*.5f,cellPixels*Layout.Columns,cellPixels*Layout.Rows);
            if(netWidth!=Screen.width || netHeight!=Screen.height)
            {
                netWidth=Screen.width; netHeight=Screen.height; wiringDirty=true;
                view.NetworkCamera(true,cellPixels*unit,boardArea.center.x*unit,boardArea.center.y*unit);
            }
            if(e.type==EventType.MouseDown && e.button==1) UndoPoint();
            Fill(R(0,0,width,height),new Color(.008f,.035f,.054f,.29f));
            PlanBoard();
            Pane(R(18,14+lift,258,54),26);
            Glyph(Mark.Link,47,41+lift,23,Ice);
            Label(R(68,14+lift,200,54),T("layerTitle"),19,Text,true);
            var tabs=R(287,14+lift,width-559,54);
            var kind=(LineType)Tabs(8,tabs,(int)channelType,5,k=>T("wire"+k));
            for(int i=0;i<5;i++)
            {
                float sx=tabs.x+3+(i+.5f)*(tabs.width-6)/5;
                Surface(R(sx-14,tabs.y+41,28,4),2,CableColor((LineType)i),0);
            }
            if(kind!=channelType) ChangeChannel(kind);
            if(Button(R(width-260,17+lift,242,48),T("layerBack")+"    V")) { Fold(EndPlan); return; }
            NetworkGuide(x,y);
            NetworkList(x,y+232);
        }
    }
}
