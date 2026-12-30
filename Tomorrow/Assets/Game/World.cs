using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Tomorrow
{
    [Serializable]
    public struct Discovery
    {
        public int minute,frequency,tier;
    }

    [Serializable]
    public sealed partial class State
    {
        public Inventory inventory=new Inventory();
        public int version=9,minute=360,energy=62,hydration=48,fuel=360,cups=6,cans=2,outfit,milestones;
        public bool rayTracing;
        public float darkness=.52f,diffuse=.32f;
        public float uiOpacity=.59f,glass=.8f,effects=.66f;
        public bool effectsSet=true;
        public bool hasGlass=true;
        public int aa=2,detail=2,shadow=2;
        public UtilityGrid utilities=new UtilityGrid();
        public int disabledLights,benchLevel=1,frequency=945,bulletin,highSites,eliteSites;
        public string language="en";
        public List<Discovery> discoveries=new List<Discovery>();
        public Site[] sites=Layout.Initial();
        public int[] kelvin=Layout.Temperatures();
        public bool Switched(int i) => Layout.Lamp(i) && (disabledLights&(1<<Layout.LightIndex(i)))==0;
        public bool Lit(int i) => Switched(i) && utilities.Powered(i);
        public bool Accessible(int i) => i>=0 && i<Layout.Count && (Layout.Lamp(i) || Layout.Accessible(sites,i,sites[i]) && FreeSide(i,sites[i]));
        public int BedBonus
        {
            get
            {
                int total=0;
                foreach(var h in inventory.items) if(h.place==7) total+=15;
                return total;
            }
        }
        public int Day => 1+minute/1440;
        public string Clock => $"{minute%1440/60:00}:{minute%60:00}";
        public bool Upgrade()
        {
            if(!effectsSet) { effects=.66f; effectsSet=true; }
            if(version==9) return inventory!=null;
            if(version==8) return ResizeStock();
            if(version<1 || version>7) return false;
            int old=version;
            if(!UpgradeLegacy() || sites==null || utilities==null || utilities.gas==null || utilities.water==null) return false;
            if(old>=5)
            {
                if(sites.Length!=47 || utilities.gas.Length!=47 || utilities.water.Length!=47) return false;
                sites=Layout.Extend(sites);
                if(sites==null) return false;
                Array.Resize(ref utilities.gas,Layout.Count);
                Array.Resize(ref utilities.water,Layout.Count);
            }
            if(!inventory.MigrateDepot(utilities)) return false;
            partitions=new List<Site>(); mounts=new List<Mount>(); InitDomestic();
            return ResizeStock();
        }
        bool ResizeStock()
        {
            if(inventory==null || !inventory.Resize(utilities)) return false;
            field=new Campaign();
            field.Calendar(Day);
            version=9;
            return true;
        }
        bool UpgradeLegacy()
        {
            if(!hasGlass) { uiOpacity=.59f; glass=.8f; hasGlass=true; }
            if(discoveries==null) discoveries=new List<Discovery>();
            if(version==7) return inventory!=null && inventory.Upgrade();
            if(utilities!=null) utilities.runs=new List<ServiceRun>();
            if(version==6) { version=7; return inventory!=null && inventory.Upgrade(); }
            inventory=new Inventory();
            if(version==5) { version=7; return true; }
            kelvin=Layout.Temperatures();
            if(version==4)
            {
                if(sites==null || sites.Length!=39 || utilities==null || utilities.gas?.Length!=39 || utilities.water?.Length!=39) return false;
                sites=Layout.Expand(sites);
                Array.Resize(ref utilities.gas,Layout.Count);
                Array.Resize(ref utilities.water,Layout.Count);
                if(utilities.storage==null) utilities.storage=new List<RackEntry>();
                version=7;
                return true;
            }
            aa=detail=shadow=2;
            utilities=new UtilityGrid();
            if(version==3)
            {
                if(sites==null || sites.Length!=Layout.Generator) return false;
                sites=Layout.Expand(sites);
                version=7;
                return sites!=null;
            }
            if(sites==null || !((version==1 && sites.Length==4) || (version==2 && sites.Length==19))) return false;
            if(version==1) { darkness=.52f; diffuse=.32f; rayTracing=false; }
            version=7; sites=Layout.Initial(); disabledLights=0;
            benchLevel=1; frequency=945; language="en";
            bulletin=highSites=eliteSites=0; discoveries.Clear();
            return true;
        }
        public bool Valid()
        {
            if(!(uiOpacity>=0 && uiOpacity<=1 && glass>=0 && glass<=1 && effects>=0 && effects<=1)) return false;
            if(kelvin==null || kelvin.Length!=Layout.Lamps) return false;
            foreach(int k in kelvin) if(k<2700 || k>6500) return false;
            if(version!=9 || minute<360 || minute>1000000000 || sites==null || sites.Length!=Layout.Count) return false;
            if(aa<0 || aa>3 || shadow<0 || shadow>3 || detail<0 || detail>3 || utilities==null || inventory==null) return false;
            if(!(darkness>=0 && darkness<=1 && diffuse>=0 && diffuse<=1) || disabledLights<0 || disabledLights>=1<<Layout.Lamps) return false;
            if(energy<0 || energy>100 || hydration<0 || hydration>100 || outfit<0 || outfit>2 || milestones<0 || milestones>15) return false;
            if(fuel<0 || fuel>720 || cups<0 || cups>8 || cans<0 || cans>3) return false;
            if(benchLevel<1 || benchLevel>Workshop.MaxLevel || frequency<875 || frequency>1080 || bulletin<0 || bulletin>8 || highSites<0 || eliteSites<0) return false;
            if(discoveries==null || discoveries.Count>256) return false;
            foreach(var record in discoveries)
                if(record.minute<360 || record.minute>minute || record.frequency<875 || record.frequency>1080 || (record.tier!=7 && record.tier!=8)) return false;
            if(language!="en" && language!="zh-CN") return false;
            for(int i=0;i<sites.Length;i++) if(!Layout.Fits(sites,i,sites[i])) return false;
            return field!=null && field.Valid(Day) && utilities.Valid(this) && inventory.Valid(utilities) && DomesticValid() && InteriorValid();
        }
    }

    public interface IWorldSystem
    {
        void Advance(State state,int fromMinute,int toMinute,bool resting);
    }

    public sealed class LifeSupport : IWorldSystem
    {
        public void Advance(State s,int from,int to,bool resting)
        {
            int hours=to/60-from/60;
            s.energy=Math.Max(0,Math.Min(100,s.energy+(resting?hours*14*(100+s.BedBonus)/100:-hours*4)));
            if(resting) s.field.health=Math.Min(100,s.field.health+hours*(s.Comfortable?12:8));
            s.hydration=Math.Max(0,s.hydration-hours*(resting?2:4));
        }
    }

    public sealed partial class World
    {
        public State Data { get; private set; }
        public event Action<string> Changed;
        readonly List<IWorldSystem> systems=new List<IWorldSystem>();
        readonly Random radio=new Random();
        public World(State data) { Data=data; Data.utilities.Refresh(Data); Register(new LifeSupport()); }
        public void Register(IWorldSystem feature)
        {
            if(feature==null || systems.Contains(feature)) throw new ArgumentException(nameof(feature));
            systems.Add(feature);
        }
        public void Reset()
        {
            Data=new State { uiOpacity=Data.uiOpacity,glass=Data.glass,effects=Data.effects,rayTracing=Data.rayTracing,darkness=Data.darkness,diffuse=Data.diffuse,language=Data.language,aa=Data.aa,detail=Data.detail,shadow=Data.shadow };
            Changed?.Invoke("reset");
        }
        public void Advance(int minutes,bool resting=false)
        {
            if(minutes<=0 || minutes>1440 || Data.minute>1000000000-minutes) return;
            int end=Data.minute+minutes;
            foreach(var system in systems) system.Advance(Data,Data.minute,end,resting);
            while(Data.minute<end)
            {
                Data.utilities.Advance(1);
                Data.minute++;
                Data.DomesticTick();
            }
            Data.field.Calendar(Data.Day);
            Changed?.Invoke(resting?"rested":"clock");
        }
        public bool Move(int i,Site site)
        {
            if(!Data.CanPlace(i,site) || Data.utilities.Mounted(i)) return false;
            Data.sites[i]=site; Data.utilities.Refresh(Data); Changed?.Invoke("move"); return true;
        }
        public string Use(int i,int value=0)
        {
            if(!Data.Accessible(i)) return "noAccess";
            string result;
            switch(Layout.Kind(i))
            {
                case Facility.Light: case Facility.Sconce:
                    Data.disabledLights^=1<<Layout.LightIndex(i);
                    result=Data.Switched(i)?Data.Lit(i)?"lit":"noFeed":"unlit"; break;
                case Facility.Bed:
                    if(value!=1 && value!=8) return "invalid";
                    Advance(60*value,true); return "rested";
                case Facility.Bench:
                    if(Data.benchLevel>=Workshop.MaxLevel) return "maxLevel";
                    Data.benchLevel++; result="upgraded"; break;
                case Facility.Intel:
                    if(value<875 || value>1080 || value==Data.frequency && Data.bulletin!=0) return "changeBand";
                    Data.frequency=value;
                    int roll=radio.Next(1000);
                    Data.bulletin=Broadcast(value,Data.minute,roll);
                    if(Data.bulletin==8 && Data.eliteSites<int.MaxValue) Data.eliteSites++;
                    if(Data.bulletin==7 && Data.highSites<int.MaxValue) Data.highSites++;
                    if(Data.bulletin>=7)
                    {
                        if(Data.discoveries.Count>=256) Data.discoveries.RemoveAt(0);
                        Data.discoveries.Add(new Discovery { minute=Data.minute,frequency=value,tier=Data.bulletin });
                    }
                    result="news"+Data.bulletin; break;
                default: return "invalid";
            }
            Changed?.Invoke(result); return result;
        }
        public static int Broadcast(int frequency,int minute,int roll)
        {
            if(roll<3) return 8;
            if(roll<33) return 7;
            return 1+(frequency*13+minute/60)%6;
        }
    }

    public sealed class SaveStore
    {
        readonly string file,folder;
        readonly Func<string,State> decode;
        readonly Func<State,string> encode;
        public string Message { get; private set; }
        public SaveStore(string folder,Func<string,State> decode,Func<State,string> encode)
        {
            this.folder=folder; file=Path.Combine(folder,"hideout.v9.json");
            this.decode=decode; this.encode=encode;
        }
        public State Load()
        {
            for(int v=9;v>=1;v--)
            {
                string source=Path.Combine(folder,"hideout.v"+v+".json");
                foreach(string path in new[]{source,source+".bak"})
                {
                    if(!File.Exists(path)) continue;
                    try
                    {
                        if(new FileInfo(path).Length>4194304) throw new InvalidDataException();
                        State data=decode(File.ReadAllText(path));
                        if(data!=null && data.version==v && data.Upgrade() && data.Valid())
                        {
                            if(path!=source || Message!=null) Message="recovered";
                            return data;
                        }
                    }
                    catch(Exception) { }
                    Message="badSave";
                }
            }
            return new State();
        }
        public bool Save(State data)
        {
            if(!data.Valid()) return false;
            try
            {
                Directory.CreateDirectory(folder);
                string tmp=file+".tmp";
                string json=encode(data);
                if(Encoding.UTF8.GetByteCount(json)>4194304) return false;
                File.WriteAllText(tmp,json,new UTF8Encoding(false));
                if(File.Exists(file)) File.Replace(tmp,file,file+(Message==null?".bak":".rejected"));
                else File.Move(tmp,file);
                Message=null; return true;
            }
            catch(Exception) { return false; }
        }
    }
}
