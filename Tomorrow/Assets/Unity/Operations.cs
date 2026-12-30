using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        bool operations=true,support;
        int dossier;
        void Locate(int target)
        {
            int best=-1;
            void Check(int i)
            {
                if(i<0 || i>=Atlas.Count || Atlas.Steps(i)<=0 || target!=6 && Atlas.Site(i)!=target) return;
                if(best<0 || Atlas.Steps(i)<Atlas.Steps(best)) best=i;
            }
            if(target==6) foreach(int i in deposits.Keys) Check(i);
            else foreach(int i in landmarks) Check(i);
            if(best<0) { Notify("opNoPath"); return; }
            ChooseTile(best,true);
        }
        void Station(int id)
        {
            SurfaceMode(false); Select(id); view.Focus(id);
        }
        void Operations(Rect panel)
        {
            var f=S.field;
            float x=panel.x+18,y=panel.y+12;
            Pane(panel,26);
            Surface(Grow(panel,-5,-5),22,new Color(.034f,.077f,.115f,.67f-.42f*S.uiOpacity),0);
            Label(R(x,y,226,30),T(f.active?"opField":"opBoard")+"    /    "+T("opLevel")+" "+f.Level,18,Text,true);
            Label(R(x+205,y,182,30),f.xp+" XP    ·    "+f.credits+" GP",13,Amber,true,TextAnchor.MiddleRight);
            void Meter(int slot,string key,int n,Color color)
            {
                float a=x+slot*132;
                Label(R(a,y+34,124,22),T(key)+"  "+n,12,n<25?Coral:Text,true);
                Fill(R(a,y+59,120,3),Hairline); Fill(R(a,y+59,n*1.2f,3),color);
            }
            Meter(0,"opHealth",f.health,Aqua); Meter(1,"energy",S.energy,Amber); Meter(2,"water",S.hydration,Ice);
            if(f.active) { FieldPanel(x,y,f); return; }
            dossier=Tabs(28,R(x,y+75,388,36),dossier,3,k=>T("opTab"+k));
            if(dossier==0)
            {
                Label(R(x,y+119,388,28),(f.chapter==Campaign.Chapters?"":(f.chapter+1).ToString("00")+"    ")+T("opTitle"+f.chapter),18,Text,true);
                Copy(x,y+152,388,58,T("opBrief"+f.chapter),Text);
                Copy(x,y+212,388,47,T(f.secured?"opDebrief"+f.chapter:"opGoal"+f.chapter),f.secured?Aqua:Ice);
                if(f.secured && f.chapter==6)
                {
                    if(Button(R(x,y+261,191,36),T("opAid"))) Notify(world.Claim(false,1));
                    if(Button(R(x+197,y+261,191,36),T("opArchive"))) Notify(world.Claim(false,2));
                }
                else if(f.secured)
                {
                    if(Button(R(x,y+261,388,36),T("opClaim")+"    +125 XP   /   80 GP",true)) Notify(world.Claim(false));
                }
                else if(f.chapter==2)
                {
                    if(Button(R(x,y+261,388,36),Name(58),true)) { Station(58); return; }
                }
                else if(f.Target!=0)
                {
                    if(Button(R(x,y+261,190,36),T("opTrack"),true)) Locate(f.Target);
                    int stop=f.chapter==3 || f.chapter==7?1:f.chapter==4 && S.benchLevel<2?0:57;
                    if(Button(R(x+198,y+261,190,36),Name(stop))) { Station(stop); return; }
                }
                else Center(R(x,y+261,388,36),T(f.choice==1?"opAid":"opArchive"),15,Amber,true);
            }
            else if(dossier==1)
            {
                Label(R(x,y+119,388,28),T("opWeek")+"  "+(f.week+1)+"    /    "+T("geoSite"+f.Weekly),17,Text,true);
                Copy(x,y+156,388,56,T("opContract"),Dim);
                Line(x,y+212,388,T("opProgress")+"   "+f.jobs+" / 2",T("day")+" "+(7*f.week+7)+"   23:59",Aqua);
                if(f.paid) Center(R(x,y+261,388,36),T("opPaid"),15,Aqua,true);
                else if(f.jobs==2)
                {
                    if(Button(R(x,y+261,388,36),T("opClaim")+"    +100 XP   /   120 GP",true)) Notify(world.Claim(true));
                }
                else if(Button(R(x,y+261,388,36),T("opTrack"),true)) Locate(f.Weekly);
            }
            else
            {
                Line(x,y+118,388,T("opEscapes")+"  "+f.escapes+" / "+f.runs,T("opPack")+"  "+S.PackSpace,Ice);
                Copy(x,y+150,388,105,T("opLoadout"),Text,13);
                if(Button(R(x,y+261,124,36),Name(57))) { Station(57); return; }
                if(Button(R(x+132,y+261,124,36),Name(10))) { Station(10); return; }
                if(Button(R(x+264,y+261,124,36),Name(59))) { Station(59); return; }
            }
            Rule(x,y+310,388);
            int steps=Atlas.Steps(tile);
            bool deposit=deposits.ContainsKey(tile);
            bool target=f.Target!=0 && !f.secured && (f.Target==6?deposit:Atlas.Site(tile)==f.Target);
            var sky=weather.At(Atlas,tile);
            string status=steps<=0?T("opNoPath"):GeoName(tile)+"   /   "+S.Travel(steps)+" "+T("livingMin")+"   /   "+T("opRisk")+" "+S.Danger(Atlas,tile,sky)+"%";
            Label(R(x,y+319,388,27),status,14,steps<=0?Dim:Amber,true);
            string note=target && S.Requirement!=null?S.Requirement:S.energy<25 || S.hydration<25 || f.health<35?"opLow":target?"opMatch":"opFree";
            Copy(x,y+349,388,40,T(note),note=="opMatch"?Aqua:Text,13);
            if(Button(R(x,y+392,124,35),T("opDrink"))) Notify(world.Drink());
            if(Button(R(x+132,y+392,124,35),T("sleep"))) Notify(world.Use(7,8));
            if(Button(R(x+264,y+392,124,35),T("opKit"),support)) support=!support;
            if(Button(R(x,y+436,388,42),T("opDeploy")+(support?"    /    −60 GP":""),steps>0))
            {
                string result=world.Deploy(Atlas,tile,deposit,sky,support);
                if(f.active) { support=false; view.SurveyFocus(tile); }
                Notify(result); return;
            }
            if(f.runs==0 || support) Copy(x,y+489,388,45,T("opKitInfo"),Dim,13);
            else if(f.report==9) Copy(x,y+489,388,45,T("opLog9"),Coral,13);
            else Center(R(x,y+485,388,40),T("opReturn")+"    +"+f.gain+" XP    /    "+(f.earnings>0?"+"+f.earnings+" GP":f.bag.Count+"  "+T("opItems")),13,Aqua,true);
        }
        void FieldPanel(float x,float y,Campaign f)
        {
            int left=f.Limit-f.turn;
            Line(x,y+78,388,GeoName(tile)+"    /    "+S.Clock,T("opRisk")+"  "+f.threat+"%",Amber);
            for(int k=0;k<f.Limit;k++) Fill(R(x+k*389/f.Limit,y+113,389/f.Limit-5,5),k>=left?Hairline:left<=2?Coral:Aqua);
            Label(R(x,y+127,388,24),T("opBeats")+"  "+left+"     /     "+T("opAmmo")+"  "+f.ammo+"     /     "+T("opMeds")+"  "+f.meds,14,Text,true);
            string task=f.contract?T("opTitle"+f.chapter)+"    "+Mathf.Min(f.searches,f.Need)+" / "+f.Need:T("opSearch")+"    "+f.searches;
            Label(R(x,y+156,388,30),task,16,f.proof?Aqua:Ice,true);
            Line(x,y+193,388,T("opPack")+"   "+f.Used+" / "+f.capacity,world.Offer+" GP",Amber);
            int hover=-1;
            for(int i=0;i<9;i++)
            {
                var a=R(x+43*i,y+224,40,42);
                Surface(a,10,Quiet);
                if(i>=f.bag.Count) continue;
                Icon(Catalog.All[f.bag[i]],a);
                if(a.Contains(pointer)) hover=i;
            }
            string last=hover>=0?Caption(Catalog.All[f.bag[hover]]):T("opLog"+f.report);
            Copy(x,y+276,388,41,last,Text,14);
            Surface(R(x,y+322,388,59),16,Quiet);
            Copy(x+12,y+331,364,46,T(f.patrol?"opContact":left<=2?"opUrgent":f.proof?"opProof":"opClock"),f.patrol || left<=2?Coral:Aqua,14);
            void Action(int col,int row,string text,FieldMove move,bool main)
            {
                if(Button(R(x+197*col,y+392+47*row,191,40),text,main)) Notify(world.Act(move,Atlas));
            }
            if(f.patrol)
            {
                Action(0,0,T("opSlip")+"   "+(100-f.threat/2)+"%",FieldMove.Slip,true);
                if(f.ammo>0) Action(1,0,T("opFight")+"   "+world.CombatOdds+"%",FieldMove.Fight,false);
                Copy(x,y+448,388,79,T("opEncounter"),Text,14);
                return;
            }
            Action(0,0,T(f.contract && f.searches==f.Need-1?"opAction"+f.chapter:"opSearch"),FieldMove.Search,left>2 && !f.proof);
            if(f.meds>0 && f.health<100) Action(1,0,T("opTreat"),FieldMove.Treat,false);
            Action(0,1,T("opKeep"),FieldMove.Extract,left<=2 || f.proof);
            Action(1,1,T("opSell")+"   "+world.Offer,FieldMove.Trade,false);
            Copy(x,y+490,388,44,T("opExitInfo"),Dim,13);
        }
    }
}
