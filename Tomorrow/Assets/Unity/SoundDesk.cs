using UnityEngine;

namespace Tomorrow
{
    public sealed partial class HideoutHost
    {
        readonly AudioClip[] cues=new AudioClip[Foley.Count];
        readonly AudioSource[] voices=new AudioSource[6];
        int voice,lastCue=-1;
        float lastSound;
        uint variation=7181;
        void SetupEffects()
        {
            if(FindAnyObjectByType<AudioListener>()==null) gameObject.AddComponent<AudioListener>();
            for(int j=0;j<voices.Length;j++)
            {
                var player=voices[j]=gameObject.AddComponent<AudioSource>();
                player.playOnAwake=false; player.loop=false; player.spatialBlend=0; player.dopplerLevel=0;
            }
            LevelEffects();
        }
        void LevelEffects()
        {
            foreach(var player in voices) if(player) player.volume=S.effects*S.effects;
        }
        AudioClip Effect(int id)
        {
            if(cues[id]) return cues[id];
            var pcm=Foley.Render(id);
            var clip=AudioClip.Create(id<Layout.Types?((Facility)id).ToString():"Interface "+id,pcm.Length,1,Foley.Rate,false);
            if(!clip.SetData(pcm,0)) { Destroy(clip); return null; }
            return cues[id]=clip;
        }
        void Sound(int id)
        {
            if(!voices[0] || S.effects<=0 || benchmark) return;
            if(id==lastCue && Time.unscaledTime-lastSound<.056f) return;
            lastSound=Time.unscaledTime; lastCue=id;
            var clip=Effect(id);
            if(!clip) return;
            var player=voices[voice++%voices.Length];
            variation=unchecked(1664525u*variation+1013904223u);
            player.pitch=.965f+(variation%71)*.001f;
            player.clip=clip; player.Play();
        }
        void StationSound(int site)
        {
            if(site>=0 && site<Layout.Count) Sound((int)Layout.Kind(site));
        }
        void ResultSound(string key)
        {
            switch(key)
            {
                case "opLog9": case "opContact": case "opNoPath": case "opLow": case "opPoor": Sound(Foley.Denied); break;
                case "opSold": case "opClaimed": Sound(Foley.Order); break;
                case "opSafe": case "opLanded": Sound(Foley.Land); break;
                case "opHealed": StationSound(10); break;
                case "started": Sound(Foley.Ignition); break;
                case "stopped": Sound(Foley.Stop); break;
                case "depotFull": case "slotBlocked": case "blocked": case "noAccess": case "powerOff": case "supplyNeeded": case "livingNeedRaw": case "noFeed": Sound(Foley.Denied); break;
                case "connected": case "disconnected": case "routePlaced": case "installed": case "removed": Sound(Foley.Wire); break;
                case "lit": case "unlit": case "upgraded": case "rested": case "livingStarted": case "livingTrained": case "livingAte": case "livingAdjusted": case "sampled": case "livingMoved": StationSound(selected); break;
                default: if(key.StartsWith("news",System.StringComparison.Ordinal)) StationSound(selected); break;
            }
        }
        void FreeEffects()
        {
            foreach(var player in voices) if(player) { player.Stop(); player.clip=null; }
            foreach(var cue in cues) if(cue) Destroy(cue);
        }
    }
}
