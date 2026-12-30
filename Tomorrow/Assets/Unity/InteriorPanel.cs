using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        string saveDirectory,selectedArt;
        bool editing,erase,adjust;
        int fixtureId=-1,facing,fixturePage;
        Site? firstWall;
        Site targetWall;
        Mount Fixture => S.mounts.Find(m=>m.id==fixtureId);
        int Decoration => fixtureId<0?0:Inv.items[fixtureId].product;
        void EndDecor()
        {
            editing=erase=adjust=false; firstWall=null; selectedArt=null; fixtureId=-1;
            view?.EndGhost();
        }
        void StartBuild()
        {
            Cancel(); held=tankHeld=-1; editing=true; facing=0;
        }
        void StartMount(int id)
        {
            if(!Inv.Has(id) || !Inv.items[id].Type.Decor) return;
            StartBuild(); fixtureId=id;
            var m=Fixture; selectedArt=m?.art; facing=m?.at.turn??0;
        }
        void StartEdit(int id) { StartMount(id); adjust=true; }
        void DecorPreview()
        {
            if(adjust) return;
            int product=Decoration;
            targetWall=product==0 || product==3001?view.Snap(mouse,facing,29):view.SnapWall(S,mouse,facing,product==3002?2.82f:product==3004?2.53f:1.72f);
            if(firstWall.HasValue)
            {
                if((facing&1)==0) targetWall.z=firstWall.Value.z;
                else targetWall.x=firstWall.Value.x;
            }
            bool valid=product!=0?S.CanHang(fixtureId,targetWall):erase?S.Panel(targetWall)>=0 && !S.Occupied(targetWall):S.CanBuild(targetWall);
            if(firstWall.HasValue && valid)
            {
                Site cursor=firstWall.Value;
                while(!State.Same(cursor,targetWall))
                {
                    if(erase?S.Occupied(cursor):!S.CanBuild(cursor)) { valid=false; break; }
                    cursor.x+=System.Math.Sign(targetWall.x-cursor.x); cursor.z+=System.Math.Sign(targetWall.z-cursor.z);
                }
            }
            view.Ghost(targetWall,product,valid,firstWall);
        }
        void DecorClick()
        {
            if(adjust) return;
            DecorPreview();
            if(fixtureId>=0)
            {
                if(!world.Install(fixtureId,targetWall,selectedArt)) { Notify("badMount"); return; }
                view.EndGhost(); adjust=true; Notify("mountDone"); return;
            }
            if(!firstWall.HasValue)
            {
                if(erase?S.Panel(targetWall)<0:!S.CanBuild(targetWall)) { Notify("wallBlocked"); return; }
                firstWall=targetWall; return;
            }
            Notify(world.WallStrip(firstWall.Value,targetWall,erase)?erase?"wallRemoved":"wallDone":"wallBlocked"); firstWall=null;
        }
        void DecorKey(KeyCode key)
        {
            if(key==KeyCode.Escape && firstWall.HasValue) { firstWall=null; return; }
            if(key==KeyCode.Escape || key==KeyCode.J) { Cancel(); return; }
            if(key==KeyCode.K) { Warehouse(Inventory.Depot); return; }
            if(key==KeyCode.V) { Cancel(); Plan(LineType.Power); return; }
            if(key==KeyCode.R && !adjust) { firstWall=null; facing=(facing+(Decoration>3001?2:1))%4; }
            if(key==KeyCode.Delete && fixtureId<0) { firstWall=null; erase=!erase; }
        }
        void DecorPanel()
        {
            float x=18-lift,y=20;
            var panel=R(x,y,385,fixtureId<0?455:354);
            Pane(panel,26); if(panel.Contains(pointer)) over=true;
            x+=18; y+=13;
            Label(R(x,y,278,38),fixtureId<0?T("walls"):Caption(Inv.items[fixtureId].Type),20,Text,true);
            if(SymbolButton(R(x+309,y+1,38,38),Mark.Close)) { Cancel(); return; }
            y+=54;
            if(fixtureId<0)
            {
                int mode=Tabs(84,R(x,y,348,39),erase?1:0,2,k=>T(k==0?"wallBuild":"wallErase"));
                if((mode==1)!=erase) { erase=mode==1; firstWall=null; }
                Copy(x,y+51,345,71,T(firstWall.HasValue?"wallEnd":"wallStart"),Dim,14);
                if(Button(R(x,y+126,165,38),T("rotate")+"   R")) DecorKey(KeyCode.R);
                if(Button(R(x+174,y+126,174,38),T("warehouse")+"  K")) { Warehouse(Inventory.Depot); return; }
                int count=S.mounts.Count,pages=Mathf.Max(1,(count+3)/4);
                fixturePage=Mathf.Clamp(fixturePage,0,pages-1);
                Label(R(x,y+176,202,34),T("installedArt")+"    "+count,14,Ice,true);
                if(Button(R(x+211,y+176,36,32),"<")) fixturePage=(fixturePage+pages-1)%pages;
                Center(R(x+248,y+176,64,32),(fixturePage+1)+" / "+pages,13,Dim);
                if(Button(R(x+312,y+176,36,32),">")) fixturePage=(fixturePage+1)%pages;
                if(count==0) Copy(x,y+223,341,102,T("findDecor"),Dim);
                for(int n=0;n<4 && fixturePage*4+n<count;n++)
                {
                    var item=S.mounts[fixturePage*4+n];
                    if(Button(R(x,y+218+n*39,347,35),Caption(Inv.items[item.id].Type)+"    /    "+((int)item.at.x+1)+" : "+((int)item.at.z+1))) { StartEdit(item.id); return; }
                }
                return;
            }
            var m=Fixture; int product=Decoration;
            if(product==3003 || product==3005)
            {
                if(Button(R(x,y,346,42),T("pickArt"),true))
                {
                    string id=LocalArtwork.Pick(saveDirectory,out var message);
                    if(id!=null) { selectedArt=id; if(adjust) world.Install(fixtureId,m.at,id); Notify("artReady"); }
                    else if(message!=null) Notify(message);
                }
                Copy(x,y+53,345,84,T("artLocal"),Dim,14);
            }
            else if(adjust)
            {
                Line(x,y,346,T("temperature"),product==3004?T("neonColor"):m.kelvin+" K",Amber);
                if(product!=3004)
                {
                    int d=Button(R(x,y+37,100,34),T("warm"))?-1:Button(R(x+109,y+37,100,34),T("cool"))?1:0;
                    if(d!=0) { m.kelvin=Mathf.Clamp(m.kelvin+200*d,2700,6500); view.DecorPower(S); dirty=true; }
                }
                if(Button(R(x+219,y+37,127,34),T(m.off?"switchOn":"switchOff"),!m.off)) { m.off=!m.off; dirty=true; view.DecorPower(S); }
                if(Button(R(x,y+86,346,40),T(m.Lit(S)?"live":"powerOff")+"   /   "+T("networks")+"   V")) { DecorKey(KeyCode.V); return; }
            }
            else Copy(x,y,345,98,T(product==3001?"floorSnap":"wallSnap"),Dim);
            if(adjust)
            {
                if(Button(R(x,y+153,167,41),T("move"))) adjust=false;
                if(Button(R(x+177,y+153,169,41),T("toDepot")))
                {
                    string msg=world.Unmount(fixtureId); Notify(msg); if(msg=="storedDecor") Cancel(); return;
                }
            }
            else
            {
                Copy(x,y+124,344,57,T("decorHelp"),Ice,14);
                if(Button(R(x,y+190,346,40),T("rotate")+"    R")) DecorKey(KeyCode.R);
            }
            if(Button(R(x,y+238,346,36),T(adjust?"done":"back")+"   Esc")) Cancel();
        }
        partial void DrawExtraWiring(Rect board,float cell,LineType focus)
        {
            foreach(var m in S.mounts)
            {
                if(!m.Electric(S)) continue;
                var p=board.position+new Vector2(Mathf.Clamp(m.at.x+.5f,.1f,Layout.Columns-.1f),Mathf.Clamp(m.at.z+.5f,.1f,Layout.Rows-.1f))*cell;
                int index=m.Feed(S);
                if(index>=0) DrawCable(Tap(S.utilities.runs[index],p),p,LineType.Power);
                Dot(p.x,p.y,10,Ink); Dot(p.x,p.y,6,m.Lit(S)?Aqua:Amber);
            }
        }
    }
}
