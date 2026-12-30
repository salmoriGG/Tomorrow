using System;
using System.Collections.Generic;

namespace Tomorrow
{
    public enum FieldMove { Search,Slip,Fight,Treat,Extract,Trade }

    [Serializable]
    public sealed class Campaign
    {
        public const int Chapters=8;
        static readonly int[] sites={2,4,0,3,6,2,5,3,0};
        static readonly int[][] pools={
            new[]{1954,2002,1983,812,1978,2863},
            new[]{256,230,2002,741,803,687,2767,1219},
            new[]{738,803,731,687,2276,741,3133},
            new[]{3101,813,812,2737,658,669,636},
            new[]{406,542,546,735,2840,2768,1341},
            new[]{406,542,546,538,669,3275}
        };
        public int chapter,choice,xp,health=100,runs,escapes,week,jobs,credits;
        public int location,site,threat,turn,searches,ammo,meds,capacity,seed,report,earnings,gain;
        public bool active,patrol,proof,secured,paid,contract;
        public List<int> bag=new List<int>();
        public int Level => 1+Math.Min(9,xp/150);
        public int Target => sites[chapter];
        public int Need => chapter<2?2:3;
        public int Limit => 8+(choice==2?1:0);
        public int Weekly => 2+week%4;
        public int Used
        {
            get
            {
                int n=0;
                foreach(int id in bag) { var p=Catalog.All[id]; n+=p.w*p.h; }
                return n;
            }
        }
        public bool Valid(int day)
        {
            if(chapter<0 || chapter>Chapters || choice<0 || choice>2 || (choice==0)!=(chapter<7) || secured && chapter==Chapters) return false;
            if(xp<0 || xp>9999999 || health<1 || health>100 || runs<0 || runs>10000000 || escapes<0 || escapes>runs || credits<0 || credits>9999999) return false;
            if(week!=(day-1)/7 || jobs<0 || jobs>2 || paid && jobs!=2 || bag==null || bag.Count>9 || report<0 || report>9) return false;
            if(site<0 || site>6 || site==1 || location<0 || location>=1492992 || threat<0 || threat>85 || turn<0 || turn>Limit || searches<0 || searches>turn) return false;
            if(ammo<0 || ammo>6 || meds<0 || meds>3 || capacity<0 || capacity>40 || earnings<0 || gain<0) return false;
            if(active && (capacity<12 || runs==0 || turn==Limit || threat<15 || contract && (Target==0 || secured) || proof && (!contract || searches<Need))) return false;
            return !bag.Exists(id=>!Catalog.All.ContainsKey(id)) && Used<=capacity;
        }
        public void Calendar(int day)
        {
            int current=(day-1)/7;
            if(week==current) return;
            week=current; jobs=0; paid=false;
        }
        public int Roll(int max)
        {
            seed=unchecked(seed*1664525+1013904223);
            return (int)(((uint)seed>>8)%(uint)max);
        }
        public int Find(bool rich)
        {
            var pool=pools[site<2?0:site-1];
            return pool[rich?pool.Length-1:Roll(pool.Length-1)];
        }
        public void Reward(int experience,int money)
        {
            xp=Math.Min(9999999,xp+experience);
            credits=Math.Min(9999999,credits+money);
        }
    }

    public sealed partial class State
    {
        public Campaign field=new Campaign();
        public bool Gear(int id) => inventory.items.Exists(h=>h.place==GearSite && h.product==id);
        public int PackSpace => 12+(Gear(3674)?12:0)+fitness/10+this.field.Level/2;
        public string Requirement
        {
            get
            {
                if(this.field.secured || this.field.Target==0) return null;
                switch(this.field.chapter)
                {
                    case 3: case 7: return frequency==945 && bulletin!=0?null:"opTune";
                    case 4: return benchLevel>=2 && Gear(636)?null:"opDrill";
                    case 5: return Gear(1219)?null:"opLens";
                    default: return null;
                }
            }
        }
        public int Danger(HexWorld map,int tile,Weather.Reading sky)
        {
            int terrain=map.Terrain(tile),site=map.Site(tile);
            int rough=terrain==6 || terrain==12 || terrain==8 || terrain==7?12:0;
            int storm=sky.Condition==Weather.Sky.Storm?20:sky.Condition==Weather.Sky.Clear || sky.Condition==Weather.Sky.Clouds?0:8;
            int cold=sky.Celsius<0 || sky.Celsius>36?8:0;
            int cover=(Gear(2840)?6:0)+(Gear(2768)?5:0)+(utilities.Online(1) && utilities.Powered(1)?6:0);
            return Math.Max(15,Math.Min(85,23+site*4+Math.Min(16,map.Steps(tile)/16)+rough+storm+cold-cover-field.Level*2));
        }
        public int Travel(int distance) => Math.Max(10,15+Math.Min(90,distance/2)-fitness/10-(Gear(3673)?5:0));
    }

    public sealed partial class World
    {
        Campaign Run => Data.field;
        string Dispatch(string key)
        {
            Changed?.Invoke(key=="opSafe"?"haul":"field");
            return key;
        }
        public string Claim(bool weekly,int choice=0)
        {
            var f=Run;
            if(f.active) return "invalid";
            if(weekly)
            {
                if(f.paid || f.jobs!=2) return "invalid";
                f.paid=true; f.Reward(100,120);
            }
            else
            {
                if(!f.secured || f.chapter>=Campaign.Chapters) return "invalid";
                if(f.chapter==6)
                {
                    if(choice!=1 && choice!=2) return "invalid";
                    f.choice=choice;
                }
                f.chapter++; f.secured=false; f.Reward(125,80);
            }
            return Dispatch("opClaimed");
        }
        public string Drink()
        {
            if(Run.active || Data.hydration==100) return "invalid";
            for(int i=13;i<=16;i++)
            {
                if(Data.utilities.water[i]<500 || Data.utilities.Mounted(i) || !Data.Accessible(i)) continue;
                Data.utilities.water[i]-=500; Data.hydration=Math.Min(100,Data.hydration+45);
                return Dispatch("opDrank");
            }
            return "opDry";
        }
        public string Clinic()
        {
            if(Run.active || Run.health==100 || !Data.Accessible(10)) return "invalid";
            if(Data.utilities.water[10]<250) return "opWater";
            Data.utilities.water[10]-=250; Run.health=100; Advance(20);
            return Dispatch("opHealed");
        }
        public string Deploy(HexWorld map,int tile,bool deposit,Weather.Reading sky,bool support)
        {
            var f=Run;
            if(f.active || tile<0 || tile>=map.Count || map.Steps(tile)<=0) return "opNoPath";
            if(Data.minute>999998000 || f.runs>=10000000) return "invalid";
            if(Data.energy<25 || Data.hydration<25 || f.health<35) return "opLow";
            if(support && f.credits<60) return "opPoor";
            int place=map.Site(tile);
            f.contract=!f.secured && f.Target!=0 && (f.Target==6?deposit:place==f.Target);
            if(f.contract && Data.Requirement!=null)
            {
                f.contract=false;
                return Data.Requirement;
            }
            if(support) f.credits-=60;
            f.active=true; f.runs++; f.location=tile; f.site=deposit && place==0?6:place;
            f.threat=Data.Danger(map,tile,sky); f.capacity=Data.PackSpace;
            f.seed=unchecked(tile*997+Data.minute*37+f.runs*331);
            f.turn=f.searches=f.report=f.gain=f.earnings=0; f.proof=f.patrol=false; f.bag.Clear();
            f.ammo=Data.benchLevel+(support?2:0)+(f.Level>=4?1:0);
            f.meds=(Data.Gear(256)?1:0)+(support?1:0)+(f.choice==1?1:0);
            Data.energy-=6; Data.hydration-=5;
            Advance(Data.Travel(map.Steps(tile)));
            return Dispatch("opLanded");
        }
        public int CombatOdds => Math.Min(95,80+Run.Level*3+Data.fitness/5+(Data.Gear(2841)?8:0)-Run.threat/2);
        public int Offer
        {
            get
            {
                int value=0;
                foreach(int id in Run.bag) value+=(int)Math.Min(150,Math.Max(1,Catalog.All[id].Quote(Exchange.Tick)/100));
                return value;
            }
        }
        public string Act(FieldMove move,HexWorld map)
        {
            var f=Run;
            if(!f.active || move<FieldMove.Search || move>FieldMove.Trade) return "invalid";
            bool exit=move==FieldMove.Extract || move==FieldMove.Trade;
            if(f.patrol && move!=FieldMove.Slip && move!=FieldMove.Fight) return "opContact";
            if(!f.patrol && (move==FieldMove.Slip || move==FieldMove.Fight)) return "invalid";
            if(exit) return Return(map,true,move==FieldMove.Trade);
            if(move==FieldMove.Fight && f.ammo==0 || move==FieldMove.Treat && (f.meds==0 || f.health==100)) return "invalid";
            f.turn++; Data.energy=Math.Max(0,Data.energy-2); Data.hydration=Math.Max(0,Data.hydration-2);
            int loot=0;
            switch(move)
            {
                case FieldMove.Search:
                    f.searches++; f.proof=f.contract && f.searches>=f.Need;
                    loot=f.Find(f.Roll(100)<(Data.bulletin>=7?28:6));
                    f.patrol=f.Roll(100)<f.threat;
                    f.report=f.patrol?2:1; break;
                case FieldMove.Slip:
                    f.patrol=false; f.report=3;
                    if(f.Roll(100)<f.threat/2) { f.health-=14; f.report=4; }
                    break;
                case FieldMove.Fight:
                    f.ammo--; f.patrol=false;
                    if(f.Roll(100)<CombatOdds) { f.report=5; loot=f.Find(true); }
                    else { f.health-=32; f.report=6; }
                    break;
                case FieldMove.Treat:
                    f.meds--; f.health=Math.Min(100,f.health+35); f.report=7; break;
            }
            if(loot!=0)
            {
                var p=Catalog.All[loot];
                if(f.Used+p.w*p.h<=f.capacity) f.bag.Add(loot);
                else f.report=8;
            }
            Advance(10);
            if(f.health<=0 || f.turn>=f.Limit || Data.hydration==0 || Data.energy==0) return Return(map,false,false);
            return Dispatch("opLog"+f.report);
        }
        string Return(HexWorld map,bool safe,bool trade)
        {
            var f=Run;
            if(safe && !trade && Data.inventory.items.Count-Data.inventory.items.FindAll(h=>h.place==Inventory.Consumed).Count+f.bag.Count>Inventory.Limit) return "opTradeOnly";
            f.active=false;
            Advance(Data.Travel(map.Steps(f.location)));
            if(!safe)
            {
                f.health=Math.Max(15,f.health-15); f.proof=false; f.bag.Clear(); f.report=9;
                return Dispatch("opLog9");
            }
            f.escapes++;
            if(f.proof) f.secured=true;
            if(f.site==f.Weekly && f.searches>=2 && f.jobs<2) f.jobs++;
            f.gain=f.searches*7+f.bag.Count*3;
            if(trade) f.earnings=Offer;
            else foreach(int id in f.bag)
            {
                if(!Data.inventory.Arrival(id,out var h,Data.utilities)) h.place=Inventory.Inbox;
                h.marketQuote=h.Type.Quote(Exchange.Tick);
                int slot=Data.inventory.items.FindIndex(a=>a.place==Inventory.Consumed);
                if(slot<0) Data.inventory.items.Add(h); else Data.inventory.items[slot]=h;
            }
            f.Reward(f.gain,f.earnings);
            return Dispatch(trade?"opSold":"opSafe");
        }
    }
}
