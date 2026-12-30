using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost : MonoBehaviour
    {
        readonly Dictionary<string,string> words = new Dictionary<string,string>();
        readonly HashSet<KeyCode> keys = new HashSet<KeyCode>();
        HideoutView view;
        SaveStore store;
        World world;
        State S => world.Data;
        int selected=-1, moving=-1, hover=-1, speed=1, drag=-1, lastWidth, lastHeight;
        float minutes, toastUntil, lastSave;
        bool paused, manual, confirm, hidden, allowed, dragged, dirty, saveFailed, photo;
        Vector2 mouse, down;
        int slider=-1,frames,fps;
        float sampled;
        bool graphics,benchmark;
        int phase,firstFrame,firstRender,firstPresent;
        double started,lastTick;
        readonly float[] durations=new float[32768];
        int sampleCount;
        Site candidate;
        string notice;
        bool directory,ports,translated;
        int tab,portIndex,band,category;
        readonly Dictionary<string,string> pack=new Dictionary<string,string>();
        Font packFont;
        string PackName => translated?"English":pack.TryGetValue("nativeName",out string name)?name:"English";
        void LoadPack(string project)
        {
            string path=Path.Combine(project,"LanguagePacks","zh-CN","strings.txt");
            try
            {
                if(!File.Exists(path) || new FileInfo(path).Length>262144) return;
                foreach(string line in File.ReadAllLines(path))
                {
                    int at=line.IndexOf('=');
                    if(at>0) pack[line.Substring(0,at)]=line.Substring(at+1);
                }
                if(!pack.ContainsKey("nativeName")) { pack.Clear(); return; }
                packFont=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimSun","Arial"},18);
                translated=packFont!=null && S.language=="zh-CN";
            }
            catch(System.Exception) { pack.Clear(); Debug.LogWarning("Language pack unavailable."); }
        }
        void ToggleLanguage()
        {
            if(packFont==null || pack.Count==0) { Notify("missingPack"); return; }
            translated=!translated; S.language=translated?"zh-CN":"en"; type=null; Save();
        }
        string T(string key) => translated && pack.TryGetValue(key,out string local)?local:words.TryGetValue(key,out string value)?value:key;
        void Awake()
        {
            foreach(string line in Resources.Load<TextAsset>("English").text.Split('\n'))
            {
                int split=line.IndexOf('=');
                if(split>0) words.Add(line.Substring(0,split),line.Substring(split+1).TrimEnd('\r'));
            }
            useGUILayout=false;
            photo=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-photo")>=0;
            QualitySettings.vSyncCount=0;
            var args=System.Environment.GetCommandLineArgs();
            benchmark=System.Array.IndexOf(args,"-benchmark")>=0;
            Application.targetFrameRate=-1;
            string project=Path.GetDirectoryName(Application.dataPath);
            string data=File.Exists(Path.Combine(project,"Installed.txt"))?Path.GetDirectoryName(project):project;
            string folder=Path.Combine(data,"Saves");
            if(System.Array.IndexOf(args,"-review")>=0)
            {
                Application.runInBackground=true;
                string review=Path.GetFullPath(Path.Combine(project,"..","..","UnityData","Temp","ShelterReview19"));
                Directory.CreateDirectory(review);
                for(int v=9;v>=1;v--)
                {
                    string name="hideout.v"+v+".json",original=Path.Combine(folder,name);
                    if(!File.Exists(original)) continue;
                    if(!File.Exists(Path.Combine(review,name))) File.Copy(original,Path.Combine(review,name));
                    break;
                }
                folder=review;
            }
            string translation="";
            string localPath=Path.Combine(project,"LanguagePacks","zh-CN","market.txt");
            try { if(File.Exists(localPath) && new FileInfo(localPath).Length<4194304) translation=File.ReadAllText(localPath); }
            catch(System.Exception) { Debug.LogWarning("Local catalog unavailable"); }
            Catalog.Load(Resources.Load<TextAsset>("Market").text,translation);
            saveDirectory=folder;
            store=new SaveStore(folder,json=>JsonUtility.FromJson<State>(json),s=>JsonUtility.ToJson(s,true));
            world=new World(store.Load());
            LoadPack(project);
            SetupEffects();
            if(benchmark)
            {
                paused=true;
                if(System.Array.IndexOf(args,"-benchmark-stock")>=0) { stockProbe=0; Application.runInBackground=true; }
                S.rayTracing=System.Array.IndexOf(args,"-benchmark-rays")>=0;
            }
            view=new HideoutView(transform,S);
            view.Sync(S); view.Decorate(S,saveDirectory);
            Debug.Log($"Shelter: {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceType}, ray queries available: {view.Supported}, active: {S.rayTracing}, objects: {S.sites.Length}, minute: {S.minute}, load: {store.Message??"OK"}");
            world.Changed+=OnChange;
            if(S.field.active) SurfaceMode(true);
            if(store.Message!=null) Notify(store.Message);
            Debug.Log("Tomorrow "+VersionName);
            if(!benchmark && System.Array.IndexOf(args,"-review")<0) LoadUpdates(project,data);
            else updateRoot=folder;
            if(!photo && store.Message==null && (benchmark?System.Array.IndexOf(args,"-benchmark-opening")>=0:!File.Exists(seenFile))) BeginStory();
        }
        void Notify(string key) { ResultSound(key); notice=T(key); toastUntil=Time.unscaledTime+3.2f; }
        bool Save()
        {
            if(benchmark) { dirty=false; return true; }
            saveFailed=!store.Save(S);
            dirty=saveFailed;
            lastSave=Time.unscaledTime;
            return !saveFailed;
        }
        void OnChange(string kind)
        {
            dirty=true;
            if(kind=="field" || kind=="haul")
            {
                if(kind=="haul") view.Stock(S);
                view.SupplyStatus(S); view.DecorPower(S); view.Lighting(S); Save(); return;
            }
            if(kind=="clock") { view.SupplyStatus(S); view.DecorPower(S); return; }
            if(kind=="inventory" || kind=="delivery") { Sound(kind=="delivery"?Foley.Order:Foley.Land); view.Stock(S); Save(); return; }
            if(kind=="move" || kind=="mount") Sound(Foley.Land);
            if(kind=="reset") ResetCargo();
            if(kind=="wiring") { view.Rewire(S); view.Stock(S); }
            if(kind=="mount" || kind=="reset") { view.Stock(S); view.Decorate(S,saveDirectory); }
            else view.DecorPower(S);
            if(kind=="rested") view.SupplyStatus(S);
            if(kind=="move" || kind=="reset") view.Sync(S);
            else view.Lighting(S);
            Save();
        }
        int stockProbe=-1;
        void Benchmark()
        {
            if(stockProbe>=0)
            {
                if(stockProbe==0)
                {
                    for(int j=0;j<Foley.Count;j++) if(!Effect(j) || cues[j].samples<=0) throw new System.InvalidOperationException("Audio "+j);
                    Debug.Log($"Interaction clips: {Foley.Count}, volume: {S.effects}");
                }
                for(int k=0;k<16 && stockProbe<Catalog.Sorted.Count;k++)
                {
                    var p=Catalog.Sorted[stockProbe++];
                    turntable=view.Photograph(p,false,turntable,stockProbe%360,stockProbe%80-40,1);
                }
                if(stockProbe==Catalog.Sorted.Count)
                {
                    Debug.Log($"Catalog renders: {stockProbe}");
                    turntable.Release(); Destroy(turntable); turntable=null;
                    stockProbe=-1;
                }
                return;
            }
            double now=Time.realtimeSinceStartupAsDouble;
            if(phase==0) { phase=1; started=now; }
            if(phase==2)
            {
                view.Orbit(Time.unscaledDeltaTime*45,0);
                if(sampleCount<durations.Length) durations[sampleCount++]=(float)((now-lastTick)*1000);
            }
            lastTick=now;
            double elapsed=now-started;
            if(elapsed<(phase==1?2:phase==2?8:3)) return;
            if(phase>1)
            {
                string mode=phase==2?"Orbit":"Static";
                Debug.Log($"{mode}: {(view.PresentCount-firstPresent)/elapsed:F1} FPS, {Time.frameCount-firstFrame} updates, {view.RenderCount-firstRender} scene renders in {elapsed:F2} s");
            }
            if(phase==2 && sampleCount>0)
            {
                System.Array.Sort(durations,0,sampleCount);
                int slow=0; for(int i=0;i<sampleCount;i++) if(durations[i]>5) slow++;
                Debug.Log($"Orbit times: p99 {durations[(sampleCount-1)*99/100]:F3} ms, max {durations[sampleCount-1]:F3} ms, over 5 ms {slow}/{sampleCount}");
            }
            if(phase==3) { Application.Quit(); return; }
            phase++; started=now; firstFrame=Time.frameCount; firstRender=view.RenderCount; firstPresent=view.PresentCount;
        }
        void Update()
        {
            if(story!=null) { StoryTick(); return; }
            if(benchmark) Benchmark();
            PollUpdate();
            frames++; sampled+=Time.unscaledDeltaTime;
            if(sampled>=.5f) { fps=Mathf.RoundToInt(frames/sampled); sampled=0; frames=0; }
            if(lastWidth!=Screen.width || lastHeight!=Screen.height)
            {
                lastWidth=Screen.width; lastHeight=Screen.height;
                view.RefreshCamera();
            }
            if(!editing && !networkLayer && !view.Outside && !warehouse && !marketOpen && examining==null && !inspecting && !manual && !paused && !photo && moving<0)
            {
                minutes+=Time.unscaledDeltaTime*speed/4;
                if(minutes>=1) { int step=(int)minutes; minutes-=step; world.Advance(step); }
            }
            if(dirty && slider<0 && Time.unscaledTime-lastSave>15) Save();
            if(!networkLayer && !manual && !warehouse && !marketOpen && examining==null && keys.Count>0)
            {
                float Axis(KeyCode a,KeyCode b) => (keys.Contains(a)?1:0)-(keys.Contains(b)?1:0);
                float dx=Axis(KeyCode.A,KeyCode.D),dy=Axis(KeyCode.W,KeyCode.S),turn=Axis(KeyCode.E,KeyCode.Q);
                float dt=Time.unscaledDeltaTime;
                if(turn!=0) view.Orbit(turn*72*dt,0);
                if(dx!=0 || dy!=0) view.Pan(dx*Screen.height*.42f*dt,dy*Screen.height*.42f*dt);
            }
            view.Animate(S,benchmark);
            if(view.Outside) { WeatherTick(); view.SurveyState(tile,hotTile,showHex); return; }
            if(editing) DecorPreview();
            if(moving>=0) Preview();
            view.Highlight(photo?-1:selected,photo?-1:hover,moving,allowed);
        }
        void Preview()
        {
            candidate=Layout.Wall(moving)?view.SnapWall(S,mouse,facing):view.Snap(mouse,candidate.turn,moving);
            allowed=S.CanPlace(moving,candidate);
            view.Place(moving,candidate);
        }
        void Cancel()
        {
            if(moving>=0) view.Sync(S);
            moving=selected=drag=hover=-1;
            EndDecor(); BoxView(-1);
            warehouse=directory=ports=false; tab=portIndex=0; chosenSlot=-1;
            if(graphics && dirty) Save();
            manual=confirm=graphics=updates=false; slider=-1;
        }
        void Select(int i)
        {
            Cancel(); selected=i; band=S.frequency; StationSound(i);
        }
        void Key(KeyCode key)
        {
            if(editing) { DecorKey(key); return; }
            if(networkLayer) { PlanKey(key); return; }
            if(view.Outside) { SurfaceKey(key); return; }
            if(!inspecting && !manual && !photo && moving<0 && CargoKey(key)) return;
            if(inspecting) { if(key==KeyCode.I || key==KeyCode.Escape) Fold(InspectItem); return; }
            if(!manual && !photo && moving<0 && key==KeyCode.I) { InspectItem(); return; }
            if(!manual && moving<0 && (key==KeyCode.F2 || (photo && key==KeyCode.Escape))) { photo=!photo; drag=-1; return; }
            if(!manual && moving<0 && key==KeyCode.F) { view.Focus(selected); return; }
            if(key==KeyCode.Escape)
            {
                if(ports) ports=false;
                else if(manual || selected>=0 || moving>=0 || directory) Fold(Cancel);
                else manual=true;
                return;
            }
            if(manual) return;
            if(key==KeyCode.T && !photo && moving<0) { SurfaceMode(true); return; }
            if(key==KeyCode.J && !photo && moving<0) { StartBuild(); return; }
            if(key==KeyCode.V && !photo && moving<0) { Plan(LineType.Power); return; }
            if(key==KeyCode.X && !photo && moving<0) { Cancel(); view.ExitView(); return; }
            if(key==KeyCode.End) view.Overview();
            if(key==KeyCode.Home) view.Home();
            if(photo || benchmark) return;
            if(key==KeyCode.F3 && moving<0) { Cancel(); manual=graphics=true; return; }
            if(key==KeyCode.Tab) hidden=!hidden;
            if(moving>=0)
            {
                if(key==KeyCode.R)
                {
                    if(Layout.Wall(moving)) facing=(facing+2)%4;
                    else candidate.turn=(candidate.turn+1)%4;
                }
                return;
            }
            if(key==KeyCode.L) { Cancel(); directory=true; category=4; return; }
            if(key==KeyCode.G) { Select(Layout.Generator); view.Focus(selected); return; }
            if(key==KeyCode.H) { Select(Layout.Hub); view.Focus(selected); return; }
            if(key==KeyCode.B) { bool next=!directory; Cancel(); directory=next; return; }
            if(key==KeyCode.Space) paused=!paused;
            int index=(int)key-(int)KeyCode.Alpha1;
            if(index>=0 && index<9) Select(index);
        }
        void Handle(Event e,bool overUI)
        {
            if(e.type==EventType.KeyDown)
            {
                if(keys.Add(e.keyCode)) Key(e.keyCode);
                e.Use(); return;
            }
            if(e.type==EventType.KeyUp) { keys.Remove(e.keyCode); e.Use(); return; }
            if(manual || marketOpen || networkLayer) return;
            if(e.type==EventType.ScrollWheel && !overUI) { view.Zoom(e.delta.y); e.Use(); }
            if(e.type==EventType.MouseDown && !overUI) { drag=e.button; down=mouse; dragged=false; }
            if(e.type==EventType.MouseDrag && drag>=0)
            {
                dragged|=(mouse-down).sqrMagnitude>16;
                if(dragged)
                {
                    if(drag==1) view.Orbit(e.delta.x*.29f,-e.delta.y*.25f);
                    else view.Pan(e.delta.x,e.delta.y);
                }
            }
            if(e.type==EventType.MouseUp && drag>=0)
            {
                int button=drag; drag=-1;
                if(dragged || overUI || photo || inspecting) return;
                if(view.Outside)
                {
                    if(button==0) ChooseTile(view.TileAt(mouse),e.clickCount>1);
                    return;
                }
                if(editing) { if(button==1) Cancel(); else if(button==0) DecorClick(); return; }
                if(button==1) { Cancel(); return; }
                if(button!=0) return;
                if(moving>=0)
                {
                    Preview();
                    if(allowed && world.Move(moving,candidate)) { Cancel(); Notify("moveDone"); }
                    else Notify("blocked");
                }
                else if(view.DoorHit(mouse)) SurfaceMode(true);
                else
                {
                    int site=view.Pick(mouse);
                    if(view.PickDecor(mouse,out int fixture,site)) StartEdit(fixture);
                    else if(Layout.Rack(site)) Warehouse(site);
                    else Select(site);
                }
            }
            if(e.type==EventType.Repaint && view.Outside) { hotTile=overUI || dragged && drag>=0?-1:view.TileAt(mouse); return; }
            if(e.type==EventType.Repaint) hover=overUI || moving>=0 || photo || benchmark ? -1 : view.Pick(mouse);
        }
        void OnApplicationFocus(bool focused)
        {
            if(focused) return;
            if(story!=null && !story.Paused && !benchmark) StoryControl(KeyCode.Space);
            keys.Clear(); drag=slider=-1; handDown=false;
            if(dirty) Save();
        }
        void OnApplicationQuit() { if(dirty) Save(); }
        void OnDestroy()
        {
            WeatherStop(); timeout?.Cancel();
            if(world!=null) world.Changed-=OnChange;
            if(packFont!=null) Destroy(packFont);
            if(coverage!=null) Destroy(coverage);
            FreeStory(); FreeEffects(); RestGlass(); FreeIcons(); view?.Dispose();
        }
    }
}
