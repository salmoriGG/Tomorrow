using System;

namespace Tomorrow
{
    public sealed partial class State
    {
        public const int HeaterSite=55,CoolerSite=56,GearSite=57,KitchenSite=58,GymSite=59;
        public const int Ingredients=3101,Meal=3102;
        public bool heaterOn,coolerOn;
        public int roomTenths=180,chillTenths=180,freezeTenths=180,fitness;
        public int[] stoveTime=new int[3],stoveDish={0,1,2};
        public static int CookTime(int dish) => 10+10*dish;
        public static int MealEnergy(int dish) => dish==0?8:dish==1?20:dish==2?32:16;
        public static int MealWater(int dish) => dish==0?18:dish==1?10:dish==2?6:8;
        public bool Comfortable => roomTenths>=200 && roomTenths<=240;
        public int RoomTarget
        {
            get
            {
                bool heat=heaterOn && utilities.Powered(HeaterSite),cool=coolerOn && utilities.Powered(CoolerSite);
                return heat?cool?220:240:cool?200:180;
            }
        }
        public void InitDomestic()
        {
            heaterOn=coolerOn=false;
            roomTenths=chillTenths=freezeTenths=180;
            fitness=0;
            stoveTime=new int[3]; stoveDish=new[]{0,1,2};
        }
        public bool DomesticValid()
        {
            if(roomTenths<160 || roomTenths>280 || chillTenths<0 || chillTenths>280 || freezeTenths< -380 || freezeTenths>280) return false;
            if(fitness<0 || fitness>100 || stoveTime?.Length!=3 || stoveDish?.Length!=3) return false;
            for(int i=0;i<3;i++)
                if(stoveDish[i]<0 || stoveDish[i]>2 || stoveTime[i]< -1 || stoveTime[i]>CookTime(stoveDish[i])) return false;
            return true;
        }
        static int ApproachTemperature(int value,int target,int step) => value+Math.Sign(target-value)*Math.Min(step,Math.Abs(target-value));
        public void DomesticTick()
        {
            roomTenths=ApproachTemperature(roomTenths,RoomTarget,2);
            bool power=utilities.Powered(KitchenSite);
            chillTenths=ApproachTemperature(chillTenths,power?0:roomTenths,power?6:1);
            freezeTenths=ApproachTemperature(freezeTenths,power?-380:roomTenths,power?8:1);
            if(!power) return;
            for(int i=0;i<3;i++) if(stoveTime[i]>0 && --stoveTime[i]==0) stoveTime[i]=-1;
        }
        public int FoodCount(int product)
        {
            int n=0;
            foreach(var item in inventory.items)
                if(item.product==product && (item.place==KitchenSite || item.place==Inventory.Depot && utilities.MaterialFeed(KitchenSite))) n++;
            return n;
        }
        public int TrainingCost(int sets) => (6+ (Comfortable?0:2))*sets;
        public int FitnessGain(int sets) => Math.Min(100-fitness,sets*(Comfortable?3:2));
    }

    public sealed partial class World
    {
        public string SwitchClimate(int site)
        {
            if(site!=State.HeaterSite && site!=State.CoolerSite) return "invalid";
            if(!Data.Accessible(site)) return "noAccess";
            if(site==State.HeaterSite) Data.heaterOn=!Data.heaterOn;
            else Data.coolerOn=!Data.coolerOn;
            Changed?.Invoke("climate");
            return "livingAdjusted";
        }
        bool UseFood(int product)
        {
            var items=Data.inventory.items;
            int pick=-1;
            for(int i=0;i<items.Count;i++)
            {
                var h=items[i];
                if(h.product!=product) continue;
                if(h.place==State.KitchenSite) { pick=i; break; }
                if(h.place==Inventory.Depot && Data.utilities.MaterialFeed(State.KitchenSite)) pick=i;
            }
            if(pick<0) return false;
            items[pick]=new Holding{product=product,place=-2};
            return true;
        }
        public string Cook(int burner,int dish)
        {
            if(burner<0 || burner>2 || dish<0 || dish>2 || Data.stoveTime[burner]!=0) return "invalid";
            if(!Data.Accessible(State.KitchenSite)) return "noAccess";
            if(!Data.utilities.Powered(State.KitchenSite)) return "powerOff";
            if(!UseFood(State.Ingredients)) return "livingNeedRaw";
            Data.stoveDish[burner]=dish;
            Data.stoveTime[burner]=State.CookTime(dish);
            Changed?.Invoke("inventory"); return "livingStarted";
        }
        public string PackMeal(int burner)
        {
            if(burner<0 || burner>2 || Data.stoveTime[burner]!=-1) return "invalid";
            if(!Data.Accessible(State.KitchenSite)) return "noAccess";
            Data.stoveTime[burner]=0;
            if(Buy(State.Meal)>=0) return "livingPacked";
            Data.stoveTime[burner]=-1;
            return "livingDepotFull";
        }
        public string EatMeal(int burner=-1)
        {
            if(burner< -1 || burner>2 || burner>=0 && Data.stoveTime[burner]!=-1) return "invalid";
            if(!Data.Accessible(State.KitchenSite)) return "noAccess";
            if(Data.energy==100 && Data.hydration==100) return "livingFull";
            if(burner<0 && !UseFood(State.Meal)) return "livingNeedMeal";
            int dish=burner<0?-1:Data.stoveDish[burner];
            if(burner>=0)
            {
                Data.stoveTime[burner]=0;
                if(Data.field.chapter==2) Data.field.secured=true;
            }
            Data.energy=Math.Min(100,Data.energy+State.MealEnergy(dish)+Data.fitness/10);
            Data.hydration=Math.Min(100,Data.hydration+State.MealWater(dish));
            Changed?.Invoke("inventory"); return "livingAte";
        }
        public string Train(int sets)
        {
            if(sets<1 || sets>3 || Data.minute>1000000000-sets*10) return "invalid";
            if(!Data.Accessible(State.GymSite)) return "noAccess";
            int cost=Data.TrainingCost(sets),gain=Data.FitnessGain(sets);
            if(gain==0) return "livingFitMax";
            if(Data.energy<cost || Data.hydration<4*sets) return "livingRest";
            Data.energy-=cost; Data.hydration-=4*sets; Data.fitness+=gain;
            Advance(10*sets);
            return "livingTrained";
        }
    }
}
