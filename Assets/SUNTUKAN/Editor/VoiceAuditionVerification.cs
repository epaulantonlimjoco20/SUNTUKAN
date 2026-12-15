#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Suntukan.Editor
{
    [InitializeOnLoad]
    public static class VoiceAuditionVerification
    {
        static readonly List<string> results=new List<string>();
        static readonly string[] ids={"draven","shinra","aegis","jade","gorath","titan","frost","senji"};
        static int index,lastFrame;
        static float oldMaster,oldVoice;
        static double deadline;
        static bool observing,oldSubtitles;
        static VoiceAuditionVerification()
        {
            EditorApplication.playModeStateChanged+=state=>
            {if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("SUNTUKAN_AUDITION_VERIFY",false))EditorApplication.delayCall+=Begin;};
        }
        [MenuItem("SUNTUKAN/Voices/Verify Eight Recorded Auditions")]
        public static void Run()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before audition checks.");
            VoiceAssetBuilder.Build();SessionState.SetBool("SUNTUKAN_AUDITION_VERIFY",true);
            EditorSceneManager.OpenScene("Assets/SUNTUKAN/Scenes/SUNTUKAN.unity");EditorApplication.isPaused=false;EditorApplication.EnterPlaymode();
        }
        static void Check(bool condition,string message)
        {if(!condition)throw new Exception("FAIL: "+message);results.Add("PASS: "+message);}
        static void Begin()
        {
            SessionState.SetBool("SUNTUKAN_AUDITION_VERIFY",false);results.Clear();index=0;observing=false;lastFrame=-1;
            oldMaster=AudioListener.volume;oldVoice=VoiceSettingsManager.Volume;oldSubtitles=VoiceSettingsManager.Subtitles;
            AudioListener.volume=0;VoiceSettingsManager.Volume=1;VoiceSettingsManager.Subtitles=true;
            EditorApplication.update+=Tick;
        }
        static void Tick()
        {
            if(Time.frameCount==lastFrame)return;lastFrame=Time.frameCount;
            try
            {
                if(!observing)
                {
                    var id=ids[index];var profile=VoiceContent.Profile(id);var line=profile?.Category("Selection").FirstOrDefault(entry=>entry.Ready)
                        ??profile?.Find(id.ToUpperInvariant()+"_SELECT_01");
                    Check(line!=null,id+" has a menu selection entry");
                    if(!line.Ready)
                    {
                        results.Add("PENDING: "+id+" awaits an approved real menu recording");
                        index++;if(index==ids.Length){PlaybackPolicies();Finish(0);}return;
                    }
                    line.clip.LoadAudioData();var samples=new float[line.clip.samples*line.clip.channels];
                    Check(line.clip.GetData(samples,0),id+" native Unity audio decoder reads samples");
                    float peak=0;double energy=0;foreach(float sample in samples){peak=Mathf.Max(peak,Mathf.Abs(sample));energy+=sample*sample;}
                    Check(peak>.002f && energy/samples.Length>.00000025,id+" recording contains non-silent decoded audio");
                    var game=UnityEngine.Object.FindAnyObjectByType<SuntukanGame>();game.ReviewSetup(ScreenId.Characters,false);
                    typeof(SuntukanGame).GetMethod("PickChampion",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(game,new object[]{0,index});
                    observing=true;deadline=EditorApplication.timeSinceStartup+4;return;
                }
                var manager=VoiceAudioManager.Instance;var expected=ids[index].ToUpperInvariant()+"_SELECT_";
                var playback=manager.Channels.FirstOrDefault(p=>p.line!=null && p.line.id.StartsWith(expected,StringComparison.Ordinal) && p.actor.Team==0 && p.source.isPlaying && p.source.time>.05f);
                if(playback==null)
                {if(EditorApplication.timeSinceStartup>deadline)throw new Exception("FAIL: actual character confirmation did not play "+expected);return;}
                Check(playback.actor.CharacterId==ids[index],ids[index]+" actual character confirmation plays the correct fighter instance");
                if(playback.line.nonverbal)Check(manager.Subtitle()==null,ids[index]+" nonverbal cue has no fabricated subtitle");
                else Check(manager.Subtitle()?.line==playback.line,ids[index]+" subtitle follows its actual playing clip");
                results.Add("INFO: "+expected+" / "+playback.line.clip.length.ToString("0.000")+" s / "+AssetDatabase.GetAssetPath(playback.line.clip));
                manager.StopAll();Check(manager.Subtitle()==null,ids[index]+" interrupted playback clears its subtitle");
                observing=false;index++;
                if(index==ids.Length){PlaybackPolicies();Finish(0);}
            }
            catch(Exception error){results.Add(error.ToString());Debug.LogException(error);Finish(1);}
        }
        static void Finish(int code)
        {
            EditorApplication.update-=Tick;VoiceAudioManager.Instance?.StopAll();
            AudioListener.volume=oldMaster;VoiceSettingsManager.Volume=oldVoice;VoiceSettingsManager.Subtitles=oldSubtitles;
            results.Add("NOT PERFORMED: human judgment of acting, pitch, age and character suitability. Test playback was muted.");
            Directory.CreateDirectory("Tools/Reports");File.WriteAllText("Tools/Reports/unity-audition-verification.txt",string.Join("\n",results));
            SessionState.SetInt("SUNTUKAN_AUDITION_VERIFY_EXIT",code);EditorApplication.ExitPlaymode();
        }
        static void PlaybackPolicies()
        {
            var manager=VoiceAudioManager.Instance;
            foreach(var category in new[]{"LightAttack","HeavyAttack","Hurt","LowHealth","SpecialActivation","Knockout","TagIn","RoundVictory","Intro","Rival"})
                Check(!VoiceEventPolicy.AllowsCategory(category),category+" speech is forbidden at runtime");
            foreach(var category in new[]{"Selection","RosterPreview","SpritePreview","MatchVictory"})
                Check(VoiceEventPolicy.AllowsCategory(category),category+" speech is permitted");
            Check(!manager.RoundSpeechPlaying,"Round transitions never wait on spoken dialogue");
        }
        public static void Demo(int fighter)
        {
            if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play Mode to hear the in-game audition.");
            var game=UnityEngine.Object.FindAnyObjectByType<SuntukanGame>();game.ReviewSetup(ScreenId.Characters,false);
            typeof(SuntukanGame).GetMethod("PickChampion",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(game,new object[]{0,Mathf.Clamp(fighter,0,7)});
        }
    }
}
#endif
