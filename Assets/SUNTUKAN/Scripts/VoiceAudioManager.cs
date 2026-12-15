using System;
using System.Collections.Generic;
using UnityEngine;

namespace Suntukan
{
    public sealed class VoiceAudioManager : MonoBehaviour
    {
        public static VoiceAudioManager Instance {get;private set;}
        public sealed class Playback
        {
            public AudioSource source;
            public FighterVoiceController actor;
            public DialogueEntry line;
            public bool intro;
        }
        sealed class Request
        {
            public FighterVoiceController actor;
            public DialogueEntry line;
            public float expires,notBefore;
            public bool intro;
        }
        readonly List<Playback> channels=new List<Playback>();
        readonly List<Request> queue=new List<Request>();
        FighterVoiceController[] selection=new FighterVoiceController[2];
        FighterVoiceController rosterActor;
        FighterData rosterFighter;
        float rosterPreviewAt;
        string rosterPreviewCategory;
        bool paused;
        float gapUntil,pauseStarted;
        ScreenId previousScreen=ScreenId.Title;
        public bool IntroPlaying
        {
            get { foreach(var p in channels)if(p.intro && p.line!=null)return true;foreach(var q in queue)if(q.intro)return true;return false; }
        }
        public int QueuedCount=>queue.Count;
        public string PendingRosterCharacterId=>rosterFighter==null?"":VoiceContent.Id(rosterFighter);
        public string PendingRosterCategory=>rosterPreviewCategory??"";
        public IReadOnlyList<Playback> Channels=>channels;
        void Awake()
        {
            if(Instance!=null && Instance!=this){Destroy(this);return;}Instance=this;
            for(int i=0;i<4;i++)
            {
                var child=new GameObject("Local Voice Channel "+i);child.transform.SetParent(transform,false);
                var source=child.AddComponent<AudioSource>();source.playOnAwake=false;source.spatialBlend=0;source.loop=false;
                channels.Add(new Playback{source=source});
            }
            for(int side=0;side<2;side++)
            {
                var child=new GameObject("Selection Voice P"+(side+1));child.transform.SetParent(transform,false);
                selection[side]=child.AddComponent<FighterVoiceController>();
            }
            var rosterChild=new GameObject("Roster Voice Preview");rosterChild.transform.SetParent(transform,false);
            rosterActor=rosterChild.AddComponent<FighterVoiceController>();
        }
        void OnDestroy(){if(Instance==this)Instance=null;}
        static bool Long(DialogueEntry line)=>line.HasSubtitle || line.priority>=45;
        public bool Play(FighterVoiceController actor,DialogueEntry line,bool intro=false)
        {
            if(paused||actor==null||!VoiceEventPolicy.Allows(line)||!line.Ready||VoiceSettingsManager.Volume<=0||line.characterId!=actor.CharacterId)return false;
            if((line.category=="MatchVictory")!=(actor.Fighter!=null))return false;
            if(actor.Eliminated && line.category!="MatchVictory")return false;
            Playback free=null;int shortCount=0;
            foreach(var p in channels)
            {
                if(p.line==null || !p.source.isPlaying){Clear(p);if(free==null)free=p;continue;}
                if(p.actor==actor || (Long(line)&&Long(p.line) && line.category!="Selection"))
                {
                    // A connected hit must not chop a multiword activation after its first syllable.
                    if(p.actor==actor && line.category=="SpecialImpact" &&
                        (p.line.category=="SpecialActivation"||p.line.category=="UltimateActivation"))return false;
                    if(!VoicePlaybackPolicy.CanInterrupt(line.priority,p.line.priority,p.line.interruptible))return false;
                }
                if(!Long(p.line))shortCount++;
            }
            foreach(var p in channels)
            {
                if(p.line==null)continue;
                if(p.actor==actor || (Long(line)&&Long(p.line) && line.category!="Selection")){Clear(p);if(free==null)free=p;}
            }
            if(!Long(line) && shortCount>=2)return false;
            if(free==null)return false;
            free.actor=actor;free.line=line;free.intro=intro;free.source.clip=line.clip;
            free.source.pitch=1; // Voice identities are different recordings, never pitch-swapped fighters.
            free.source.outputAudioMixerGroup=actor.Profile.mixerGroup;
            free.source.volume=VoiceSettingsManager.Volume*actor.Profile.identity.defaultVolume;
            free.source.priority=Mathf.Clamp(200-line.priority,0,256);free.source.Play();actor.PlaybackBegan(line);return true;
        }
        public void Queue(FighterVoiceController actor,string category,bool intro=false,string target="")
        {if(actor!=null && VoiceEventPolicy.AllowsCategory(category))QueueLine(actor,actor.Choose(category,target),intro);}
        public void QueueLine(FighterVoiceController actor,DialogueEntry line,bool intro=false)
        {
            if(actor==null||!VoiceEventPolicy.Allows(line)||!line.Ready||VoiceSettingsManager.Volume<=0||queue.Count>=24)return;
            if((line.category=="MatchVictory")!=(actor.Fighter!=null))return;
            foreach(var q in queue)if(q.actor==actor && q.line.id==line.id)return;
            queue.Add(new Request{actor=actor,line=line,intro=intro,notBefore=Time.unscaledTime+line.minDelay,
                expires=Time.unscaledTime+(intro||line.priority>=65?120:3)});
        }
        public void StopActor(FighterVoiceController actor)
        {
            foreach(var p in channels)if(p.actor==actor)Clear(p);
            queue.RemoveAll(q=>q.actor==actor);
        }
        public void StopAll(){foreach(var p in channels)Clear(p);queue.Clear();gapUntil=0;}
        public void InterruptAttack(FighterVoiceController actor)
        {
            foreach(var p in channels)
                if(p.actor==actor && p.line!=null && IsAttackSpeech(p.line.category))Clear(p);
            queue.RemoveAll(q=>q.actor==actor && IsAttackSpeech(q.line.category));
        }
        static bool IsAttackSpeech(string category)=>category=="LightAttack"||category=="HeavyAttack"||category=="Grapple"||
            category.StartsWith("Special",StringComparison.Ordinal)||category=="UltimateActivation"||category=="Assist"||category=="Taunt";
        public bool RoundSpeechPlaying=>false;
        public void EndCombat()=>StopAll();
        static void Clear(Playback p){if(p.source!=null){p.source.Stop();p.source.clip=null;}p.actor=null;p.line=null;p.intro=false;}
        public void SkipIntro()
        {
            if(!VoiceSettingsManager.AllowSkip)return;
            CancelIntro();
        }
        public void CancelIntro()
        {
            foreach(var p in channels)if(p.intro)Clear(p);
            queue.RemoveAll(q=>q.intro);
        }
        public void SetPaused(bool value)
        {
            if(paused==value)return;paused=value;
            if(value)pauseStarted=Time.unscaledTime;
            else
            {
                float elapsed=Time.unscaledTime-pauseStarted;gapUntil+=elapsed;
                foreach(var request in queue){request.expires+=elapsed;request.notBefore+=elapsed;}
            }
            foreach(var p in channels)if(p.line!=null){if(value)p.source.Pause();else p.source.UnPause();}
        }
        public void ScreenChanged(ScreenId screen,bool pause)
        {
            SetPaused(pause);
            if(screen==previousScreen)return;
            if(previousScreen==ScreenId.Roster && screen!=ScreenId.Roster)StopRoster();
            if((previousScreen==ScreenId.Fight||previousScreen==ScreenId.Results) &&
                screen!=ScreenId.Fight && screen!=ScreenId.Results && screen!=ScreenId.Pause && !pause)StopAll();
            previousScreen=screen;
        }
        public void Selected(FighterData data,int side)
        {
            var actor=selection[Mathf.Clamp(side,0,1)];StopActor(actor);actor.Initialize(null,data,side);
            var line=actor.Choose("Selection");if(line!=null)Play(actor,line);
        }
        public void RosterOpened(FighterData data)=>ScheduleRoster(data,"RosterPreview",0f);
        public void RosterSelected(FighterData data)=>ScheduleRoster(data,"RosterPreview",.14f);
        public void RosterSprite(FighterData data)=>ScheduleRoster(data,"SpritePreview",0f);
        public void StopRoster()
        {
            rosterPreviewCategory=null;rosterFighter=null;
            if(rosterActor!=null)StopActor(rosterActor);
        }
        void ScheduleRoster(FighterData data,string category,float debounce)
        {
            StopRoster();if(data==null)return;
            rosterFighter=data;rosterPreviewCategory=category;rosterPreviewAt=Time.unscaledTime+debounce;
        }
        void Update()
        {
            if(paused)return;
            if(VoiceSettingsManager.Volume<=0){StopAll();return;}
            if(rosterPreviewCategory!=null && Time.unscaledTime>=rosterPreviewAt)
            {
                var data=rosterFighter;var category=rosterPreviewCategory;rosterPreviewCategory=null;
                if(data!=null && rosterActor!=null)
                {rosterActor.Initialize(null,data,-1);Play(rosterActor,rosterActor.Choose(category));}
            }
            bool talking=false;
            foreach(var p in channels)
            {
                if(p.line==null)continue;
                if(p.actor==null||!p.source.isPlaying || (p.line.durationOverride>0 && p.source.time>=p.line.durationOverride))
                {bool wasLong=Long(p.line);Clear(p);if(wasLong)gapUntil=Time.unscaledTime+.10f;continue;}
                p.source.volume=VoiceSettingsManager.Volume*p.actor.Profile.identity.defaultVolume;
                talking|=Long(p.line);
            }
            for(int i=queue.Count-1;i>=0;i--)
                if(queue[i].actor==null || queue[i].expires<Time.unscaledTime ||
                    (queue[i].actor.Eliminated && queue[i].line.category!="MatchVictory") || !VoiceEventPolicy.Allows(queue[i].line))queue.RemoveAt(i);
            if(talking||queue.Count==0||Time.unscaledTime<gapUntil)return;
            var next=queue[0];if(Time.unscaledTime<next.notBefore)return;
            queue.RemoveAt(0);Play(next.actor,next.line,next.intro);
        }
        public Playback Subtitle()
        {
            if(paused||!VoiceSettingsManager.Subtitles)return null;
            Playback best=null;
            foreach(var p in channels)if(p.line!=null && VoiceEventPolicy.Allows(p.line) && p.line.HasSubtitle && p.source.isPlaying &&
                (best==null||p.line.priority>best.line.priority))best=p;
            return best;
        }
    }
}
