using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        int chosenSlot=-1;
        readonly LineType[] media=new LineType[5];
        static string Liters(int ml) => (ml/1000m).ToString("0.###",System.Globalization.CultureInfo.InvariantCulture);
        static Color CableColor(LineType kind)
        {
            int rgb=UtilityModels.Palette[(int)kind];
            return new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
        void Status(float x,float y,int i)
        {
            var u=S.utilities;
            string value=T(u.Powered(i)?"powerOn":"powerOff");
            if(UtilityGrid.SocketAt(i,LineType.Network)) value+="   /   "+T(u.Online(i)?"online":"offline");
            Label(R(x,y,365,29),value,14,u.Powered(i)?Aqua:Amber,true);
        }
        void Buffer(int i,LineType type,float x,float y)
        {
            int amount=S.utilities.Fluid(type)[i];
            Label(R(x,y,115,22),T(type==LineType.Water?"waterBuffer":"gasBuffer"),14,Text,true);
            Label(R(x+117,y,119,22),Liters(amount)+" / 1 L",14,Dim,true,TextAnchor.MiddleRight);
            Surface(R(x,y+29,236,6),3,Edge,0); Surface(R(x,y+29,.236f*amount,6),3,CableColor(type),0);
            if(Button(R(x+246,y,118,39),T("draw"))) Notify(world.DrawSample(i,type));
        }
        string SupplyName(int id) => id==0?T("vacant"):id==UtilityGrid.Infinite?T("infinite"):Name(id);
        void GeneratorPanel(float x,float y)
        {
            UtilityGrid u=S.utilities;
            if(chosenSlot>=0)
            {
                Line(x,y,364,T("supplySlot")+" 0"+(chosenSlot+1),T("selectSupply"),Amber);
                int row=0;
                for(int k=0;k<6;k++)
                {
                    int source=k==0?UtilityGrid.Infinite:k==5?UtilityGrid.Tank:16+k;
                    if(!u.CanMount(source)) continue;
                    string label=SupplyName(source)+(source<0?"":"    /    "+Liters(u.gas[source])+" L");
                    if(Button(R(x,y+34+row*42,365,37),label)) { Notify(world.Supply(chosenSlot,source)); chosenSlot=-1; return; }
                    row++;
                }
                if(row==0) Copy(x,y+55,365,125,T("noSource"),Dim);
                if(Button(R(x,y+314,365,38),T("back"))) chosenSlot=-1;
                return;
            }
            Line(x,y,365,T("generatorState"),T(u.running?"started":"stopped"),u.running?Aqua:Amber);
            Buffer(Layout.Generator,LineType.Gasoline,x,y+37);
            Label(R(x,y+90,364,26),T("supplySlot"),13,Dim,true);
            for(int j=0;j<6;j++)
            {
                float left=x+(j%3)*124,top=y+123+j/3*62;
                int id=u.sources[j];
                Rect cell=R(left,top,117,55);
                Surface(cell,14,cell.Contains(pointer)?Edge:Quiet,2,Swell(cell));
                Center(R(left,top+2,117,23),SupplyName(id),12,id==0?Dim:Amber,true);
                Center(R(left,top+25,117,26),id==0?"+  0"+(j+1):T("remove"),13,Text);
                if(Touch(cell))
                {
                    if(id==0) chosenSlot=j;
                    else Notify(world.Supply(j,0));
                    return;
                }
            }
            Copy(x,y+252,365,56,T("sourceHint"),Dim,13);
            if(Button(R(x,y+315,365,41),T(u.running?"shutdown":"startEngine"),true)) Notify(world.EngineSwitch());
        }
        void HubPanel(float x,float y)
        {
            var u=S.utilities;
            for(int k=0;k<2;k++)
            {
                bool active=k==0?u.Powered(Layout.Hub):u.Online(Layout.Hub);
                int branches=0;
                foreach(var c in u.Links) if(c.from==Layout.Hub && c.type==(LineType)k) branches++;
                float top=y+k*95;
                Surface(R(x,top,365,82),17,Quiet); Surface(R(x+3,top+14,3,54),2,CableColor((LineType)k),0);
                Line(x+13,top+10,335,T("wire"+k),T(active?"online":"offline"),active?Aqua:Dim);
                Line(x+13,top+44,335,T("branches"),branches.ToString(),Text);
            }
            Copy(x,y+210,365,130,T("hubNote"),Dim);
        }
        void LampPanel(int i,float x,float y,Event e)
        {
            int k=Layout.LightIndex(i);
            Line(x,y,365,T("beam"),T("dir"+S.sites[i].turn),Text);
            Status(x,y+32,i);
            Line(x,y+77,365,T("temperature"),S.kelvin[k]+" K",Amber);
            Rect track=R(x+6,y+125,353,8);
            if(Touch(R(x,y+108,365,40))) slider=9;
            if(slider==9 && (e.type==EventType.MouseDown || e.type==EventType.MouseDrag))
            {
                S.kelvin[k]=2700+100*Mathf.RoundToInt(Mathf.Clamp01((pointer.x-track.x)/track.width)*38);
                dirty=true; view.Lighting(S);
            }
            if(slider==9 && e.type==EventType.MouseUp) { slider=-1; Save(); }
            Rail(track,(S.kelvin[k]-2700)/3800f,9,true);
            Line(x,y+145,365,T("warm"),T("cool"),Aqua);
            if(Button(R(x,y+184,365,37),T(S.Switched(i)?"switchOff":"switchOn"),true)) Notify(world.Use(i));
            if(Button(R(x,y+230,365,35),T("layerTitle")+"    V")) Plan(LineType.Power);
            Copy(x,y+283,365,77,T(Layout.Wall(i)?"sconceNote":"lampNote"),Dim,13);
        }
        void Connections(int i,float x,float y)
        {
            var u=S.utilities;
            int n=0;
            for(int k=0;k<5;k++) if(UtilityGrid.SocketAt(i,(LineType)k)) media[n++]=(LineType)k;
            if(n==0)
            {
                var portsHere=Ports.For(Layout.Kind(i));
                Copy(x,y+14,365,128,portsHere.Length==0?T("noPorts"):T("target"+(int)portsHere[0].socket)+".  "+T("noMaterials"),Dim);
                return;
            }
            portIndex=Mathf.Clamp(portIndex,0,n-1);
            int next=Tabs(6,R(x,y,365,37),portIndex,n,k=>T("wire"+(int)media[k]));
            portIndex=next;
            LineType type=media[portIndex];
            int inputs=0,outputs=0; bool live=false;
            foreach(var c in u.Links)
            {
                if(c.type!=type || !c.Includes(i)) continue;
                if(c.from==i) outputs++; else inputs++;
                live|=u.Active(c);
            }
            Dot(x+11,y+68,10,CableColor(type));
            Label(R(x+27,y+51,326,34),T(live?"live":"idleLine"),15,live?Ice:Dim,true);
            Line(x,y+93,365,T("flow0"),inputs.ToString(),Aqua);
            Line(x,y+125,365,T("branches"),outputs.ToString(),Amber);
            Copy(x,y+168,365,89,T(type==LineType.Data?"dataLayer":"layStart"),Dim,15);
            if(Button(R(x,y+277,365,49),T("layerTitle")+"    V",true)) Plan(type);
        }
    }
}
