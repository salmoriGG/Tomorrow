using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        readonly int[] cookChoice={0,1,2};
        int gearPage;
        string Degrees(int tenths) => (tenths/10f).ToString("0.0")+" \u00b0C";
        void Domestic(int i,float x,float y,Event e)
        {
            if(i==State.HeaterSite || i==State.CoolerSite) ClimatePanel(i,x,y);
            else if(i==State.GymSite) GymPanel(x,y);
            else if(i==State.GearSite || i==State.KitchenSite)
            {
                if(i==State.GearSite) GearPanel(x,y);
                else KitchenPanel(x,y);
                DomesticGrid(i,i==State.GearSite?0:tab);
            }
        }
        void DomesticGrid(int site,int layer)
        {
            bool gear=site==State.GearSite;
            int w=gear || layer==2?14:8,h=gear || layer==2?14:layer==1?16:8;
            float wide=w*CellSize,high=h*CellSize;
            float x=36-lift,y=77;
            Pane(R(x-16,y,wide+32,high+53),23);
            Label(R(x,y+5,wide-75,28),gear?Name(site):T("livingZone"+layer),15,Text,true);
            Label(R(x+wide-75,y+5,75,28),w+" x "+h,13,Ice,true,TextAnchor.MiddleRight);
            CargoGrid(StorageGrid(x,y+37,w,h),site,layer);
        }
        void ClimatePanel(int i,float x,float y)
        {
            Surface(R(x,y,366,89),18,Quiet,2);
            Label(R(x+15,y+9,171,24),T("livingRoom"),14,Dim);
            Label(R(x+15,y+33,171,44),Degrees(S.roomTenths),24,S.Comfortable?Aqua:Amber,true);
            Label(R(x+201,y+9,150,24),T("livingTarget"),14,Dim);
            Label(R(x+201,y+33,150,44),Degrees(S.RoomTarget),24,Text,true);
            for(int k=0;k<2;k++)
            {
                int id=State.HeaterSite+k;
                float top=y+102+k*55;
                bool on=k==0?S.heaterOn:S.coolerOn,power=S.utilities.Powered(id);
                Label(R(x,top,166,42),Name(id),15,Text,true);
                Label(R(x+168,top,136,42),T(power?on?"enabled":"disabled":"powerOff"),13,power?on?Aqua:Dim:Amber,true);
                if(id==i)
                {
                    if(SwitchGlass(R(x+310,top+7,54,28),id,on)) Notify(world.SwitchClimate(i));
                }
                else if(SymbolButton(R(x+322,top+4,36,34),Mark.Right)) { Select(id); view.Focus(id); }
            }
            Rule(x,y+216,366);
            Line(x,y+227,365,T("livingComfort"),"20 - 24 \u00b0C",Ice);
            Copy(x,y+265,365,96,T("livingClimateNote"),Dim);
        }
        void GearPanel(float x,float y)
        {
            int used=0,count=0;
            foreach(var h in Inv.items)
                if(h.place==State.GearSite) used+=h.Width*h.Height;
                else if(h.place==Inventory.Depot) count++;
            Line(x,y,365,T("livingGearSpace"),used+" / 196",Ice);
            string action=Carrying?T(Inv.items[held].place==State.GearSite?"livingReturn":"livingStow"):T("livingPick");
            if(Button(R(x,y+35,366,39),action,Carrying))
            {
                if(Carrying) GearTransfer(held);
                else Notify("selectFirst");
                return;
            }
            int pages=Mathf.Max(1,(count+3)/4);
            gearPage=Mathf.Clamp(gearPage,0,pages-1);
            Label(R(x,y+84,201,34),T("livingQuick"),14,Dim,true);
            if(Button(R(x+214,y+84,34,34),"<")) gearPage=(gearPage+pages-1)%pages;
            Center(R(x+248,y+84,84,34),(gearPage+1)+" / "+pages,13,Text);
            if(Button(R(x+332,y+84,34,34),">")) gearPage=(gearPage+1)%pages;
            int row=-gearPage*4;
            for(int n=0;n<Inv.items.Count && row<4;n++)
            {
                var h=Inv.items[n];
                if(h.place!=Inventory.Depot || row++<0) continue;
                var a=R(x,y+126+44*(row-1),366,39);
                var b=Resin(a,held==n);
                Icon(h.Type,R(b.x+6,b.y+3,33,33));
                Label(R(b.x+47,b.y,229,39),Caption(h.Type),14,held==n?Ink:Text,true);
                Center(R(b.x+280,b.y,78,39),Size(h.Type,h.turn),13,held==n?Ink:Ice);
                if(Touch(a)) { GearTransfer(n); return; }
            }
            if(count==0) Center(R(x,y+160,366,49),T("livingEmpty"),14,Dim);
            Copy(x,y+309,366,58,T("livingGearHint"),Dim,13);
        }
        void GearTransfer(int id)
        {
            var item=Inv.items[id];
            if(item.place==State.GearSite)
            {
                if(!Inv.Arrival(item.product,out var target,S.utilities) || !world.Put(id,target)) { Notify("livingDepotFull"); return; }
            }
            else
            {
                item.place=State.GearSite; item.layer=0;
                int turn=id==held?orientation:item.turn;
                bool placed=false;
                for(int r=0;r<2 && !placed;r++)
                {
                    item.turn=(turn+r)%4;
                    for(item.y=0;item.y<=14-item.Height && !placed;item.y++)
                        for(item.x=0;item.x<=14-item.Width;item.x++)
                            if(world.Put(id,item)) { placed=true; break; }
                    if(item.Width==item.Height) break;
                }
                if(!placed) { Notify("slotBlocked"); return; }
            }
            if(held==id) held=-1;
            Notify("livingMoved");
        }
        string MealStats(int dish) => "+"+(State.MealEnergy(dish)+S.fitness/10)+" / +"+State.MealWater(dish);
        void KitchenPanel(float x,float y)
        {
            bool powered=S.utilities.Powered(State.KitchenSite);
            tab=Tabs(58,R(x,y,366,35),Mathf.Clamp(tab,0,2),3,k=>T("livingZone"+k));
            Label(R(x,y+38,126,25),T(powered?"powerOn":"powerOff"),13,powered?Aqua:Amber,true);
            int now=tab==0?S.roomTenths:tab==1?S.chillTenths:S.freezeTenths;
            Label(R(x+116,y+38,250,25),Degrees(now)+(tab==0?"":"   /   "+T("livingTarget")+" "+Degrees(tab==1?0:-380)),13,Text,true,TextAnchor.MiddleRight);
            string food=T("livingRaw")+"  "+S.FoodCount(State.Ingredients)+"     "+T("livingMeal")+"  "+S.FoodCount(State.Meal);
            Label(R(x,y+66,244,32),food,13,Text,true);
            if(Button(R(x+248,y+66,118,32),T("livingOrder"))) Notify(world.Buy(State.Ingredients)<0?"livingDepotFull":"livingBought");
            Label(R(x,y+104,366,21),T("livingBurners"),12,Dim);
            for(int k=0;k<3;k++)
            {
                float top=y+130+k*58;
                int time=S.stoveTime[k],dish=time==0?cookChoice[k]:S.stoveDish[k];
                Surface(R(x,top,366,53),15,Quiet,2);
                string title=(k+1)+"   "+T("livingDish"+dish);
                if(time==0)
                {
                    if(Button(R(x+5,top+5,134,43),title+"   >")) cookChoice[k]=(dish+1)%3;
                }
                else Label(R(x+12,top+5,126,43),title,14,Text,true);
                Center(R(x+140,top+2,110,23),MealStats(dish),13,Aqua,true);
                if(time<0)
                {
                    if(Button(R(x+144,top+24,101,25),T("livingPack"))) Notify(world.PackMeal(k));
                    if(Button(R(x+253,top+6,107,41),T("livingEat"),true)) Notify(world.EatMeal(k));
                }
                else
                {
                    Center(R(x+140,top+24,110,24),(time==0?State.CookTime(dish):time)+" "+T("livingMin"),13,Dim);
                    if(time==0)
                    {
                        if(Button(R(x+253,top+6,107,41),T("livingCook"),powered))
                        {
                            if(Carrying) Notify("livingHands");
                            else Notify(world.Cook(k,dish));
                        }
                    }
                    else
                    {
                        Center(R(x+249,top+4,114,30),T(powered?"livingCooking":"livingPaused"),13,powered?Ice:Amber,true);
                        Surface(R(x+259,top+37,94,5),3,Edge,0);
                        float progress=1f-(float)time/State.CookTime(dish);
                        if(progress>0) Surface(R(x+259,top+37,94*progress,5),3,Ice,0);
                    }
                }
            }
            if(Button(R(x,y+307,366,35),T("livingEatPacked")+"   "+MealStats(-1)))
            {
                if(Carrying) Notify("livingHands");
                else Notify(world.EatMeal());
            }
            Center(R(x,y+345,366,23),T(S.utilities.MaterialFeed(58)?"livingSource":"livingManual"),12,Dim);
        }
        void GymPanel(float x,float y)
        {
            Line(x,y,365,T("livingFitness"),S.fitness+" / 100",Ice);
            Surface(R(x,y+35,366,8),4,Edge,0);
            if(S.fitness>0) Surface(R(x,y+35,3.66f*S.fitness,8),4,Ice,0);
            Line(x,y+53,365,T("energy")+" / "+T("water"),S.energy+" / "+S.hydration,Text);
            Line(x,y+82,365,T("livingRoom"),Degrees(S.roomTenths),S.Comfortable?Aqua:Amber);
            Label(R(x,y+121,366,24),T("livingCosts"),13,Dim);
            for(int n=1;n<=3;n++)
            {
                float top=y+151+(n-1)*48;
                Label(R(x,top,200,39),"-"+S.TrainingCost(n)+"   /   -"+4*n+"   /   +"+S.FitnessGain(n),15,Text,true);
                if(Button(R(x+200,top,166,39),T("livingTrain")+"   "+10*n+" "+T("livingMin"),n==1)) Notify(world.Train(n));
            }
            Copy(x,y+306,366,61,T("livingGymHint"),Dim,13);
        }
    }
}
