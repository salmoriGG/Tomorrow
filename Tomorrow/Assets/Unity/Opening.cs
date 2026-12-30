using System.IO;
using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        Prologue story;
        Texture2D drawing;
        AudioSource ambience;
        int page=-1;
        bool ShortOpening => Prologue.ShortCut(Application.version);
        string seenFile => Path.Combine(saveDirectory,ShortOpening?"opening.newstar.seen":"opening.seen");
        void BeginStory()
        {
            if(benchmark) Application.runInBackground=true;
            keys.Clear(); drag=slider=-1; handDown=false;
            story=new Prologue(Resources.Load<TextAsset>("Opening/Reel").text,ShortOpening);
            if(!LoadDrawing()) return;
            if(!ambience) ambience=gameObject.AddComponent<AudioSource>();
            ambience.playOnAwake=false;
            ambience.volume=S.effects*S.effects;
            ambience.clip=Resources.Load<AudioClip>("Opening/Ash");
            if(ambience.clip && !benchmark) ambience.Play();
            Debug.Log($"Opening: {story.Count} shots, {story.Duration} seconds, audio: {ambience.clip?.length}");
        }
        bool LoadDrawing()
        {
            if(page==story.Current.page) return true;
            if(drawing) Resources.UnloadAsset(drawing);
            page=story.Current.page;
            drawing=Resources.Load<Texture2D>("Opening/"+page.ToString("00"));
            if(drawing) return true;
            Debug.LogError("Missing opening page: "+page);
            FreeStory(); return false;
        }
        void FreeStory()
        {
            if(ambience && ambience.clip)
            {
                var clip=ambience.clip;
                ambience.Stop(); ambience.clip=null;
                Resources.UnloadAsset(clip);
            }
            if(drawing) Resources.UnloadAsset(drawing);
            drawing=null; page=-1; story=null;
        }
        void EndStory()
        {
            Debug.Log($"Opening closed at {story.Elapsed:F2} s, world minute: {S.minute}");
            FreeStory(); keys.Clear(); handDown=false; panelKey=-1;
            if(benchmark || File.Exists(seenFile)) return;
            try { Directory.CreateDirectory(saveDirectory); File.WriteAllText(seenFile,"New Star"); }
            catch(System.Exception ex) when(ex is IOException || ex is System.UnauthorizedAccessException) { Debug.LogWarning("Unable to remember opening playback"); }
        }
        void StoryTick()
        {
            if(story.Paused) return;
            if(!story.Step(benchmark?.25f:Time.unscaledDeltaTime)) { EndStory(); return; }
            if(LoadDrawing() && ambience.isPlaying && Mathf.Abs(ambience.time-story.Elapsed)>.18f) ambience.time=story.Elapsed;
        }
        void StoryControl(KeyCode key)
        {
            if(key==KeyCode.Escape) EndStory();
            else if(key==KeyCode.Space)
            {
                story.Paused=!story.Paused;
                if(story.Paused) ambience.Pause(); else ambience.UnPause();
            }
            else if(key==KeyCode.LeftArrow || key==KeyCode.RightArrow)
            {
                if(!story.Move(key==KeyCode.LeftArrow?-1:1)) { EndStory(); return; }
                if(LoadDrawing() && ambience.clip) ambience.time=story.Elapsed;
            }
        }
        void DrawStory()
        {
            opacity=1; lift=0;
            Fill(R(0,0,width,height),Color.black);
            var shot=story.Current;
            float t=story.Local,progress=t/shot.duration;
            float size=1/Mathf.SmoothStep(shot.from,shot.to,progress);
            float w=Mathf.Min(width,(height-156)/.45f),h=w*.45f;
            float x=(width-w)*.5f,y=(height-h-38)*.5f;
            if(paint) GUI.DrawTextureWithTexCoords(R(x,y,w,h),drawing,R(shot.x*(1-size),(1-shot.y)*(1-size),size,size));
            int n=story.Index+1;
            if(!story.Paused && t<1.27f && (n==2 || n==10 || n==13 || n==16 || n==23 || n==28 || n==30 || n==31))
            {
                float hidden=(page==22 || page==24?.61f:.46f)*(1-Mathf.Clamp01((t-.55f)/.72f));
                Fill(R(x+w*(1-hidden),y,w*hidden,h),Color.black);
            }
            string caption=T("story"+n.ToString("00"));
            if(shot.voice==0) Center(R(x,y+h*.19f,w,88),caption,59,Color.white,true);
            float fade=Mathf.Min(t/(n==1?.99f:.23f),(shot.duration-t)/(n==story.Count?1.21f:.21f));
            if(!story.Paused && fade<1) Fill(R(x,y,w,h),new Color(0,0,0,1-Mathf.Clamp01(fade)));
            Fill(R(x,y+h,w,2),new Color(.2f,.2f,.2f));
            Fill(R(x,y+h,w*story.Time/story.Length,2),Color.white);
            if(shot.voice!=0)
            {
                Center(R(x,y+h+8,w,24),T("storyVoice"+shot.voice),15,Dim,true);
                Center(R(x,y+h+32,w,66),caption.Replace('|','\n'),24,Color.white);
            }
            Label(R(x+8,y-54,494,47),T("storyChapter"+shot.chapter),18,Text,true);
            float right=x+w-4,top=y-50;
            Label(R(right-580,top,166,38),$"{n:00} / {story.Count}     {((int)story.Elapsed/60):00}:{((int)story.Elapsed%60):00}",15,Dim,false,TextAnchor.MiddleRight);
            if(packFont && Button(R(right-401,top,100,38),translated?"English":"ZH-CN")) { ToggleLanguage(); return; }
            if(Button(R(right-293,top,38,38),"<")) StoryControl(KeyCode.LeftArrow);
            else if(Button(R(right-248,top,82,38),T(story.Paused?"storyPlay":"storyPause"))) StoryControl(KeyCode.Space);
            else if(Button(R(right-159,top,38,38),">")) StoryControl(KeyCode.RightArrow);
            else if(Button(R(right-114,top,114,38),T("storySkip"))) StoryControl(KeyCode.Escape);
        }
    }
}
