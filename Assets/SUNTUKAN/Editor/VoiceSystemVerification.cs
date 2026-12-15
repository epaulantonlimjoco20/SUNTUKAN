#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Suntukan.Editor
{
    [InitializeOnLoad]
    public static class VoiceSystemVerification
    {
        static VoiceSystemVerification()
        {
            EditorApplication.playModeStateChanged+=state=>
            {if(state==PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("SUNTUKAN_VOICE_VERIFY",false))EditorApplication.delayCall+=Verify;};
        }
        [MenuItem("SUNTUKAN/Voices/Run Native Voice Integration Checks")]
        public static void Run()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before native verification.");
            VoiceAssetBuilder.Build();SessionState.SetBool("SUNTUKAN_VOICE_VERIFY",true);
            EditorSceneManager.OpenScene("Assets/SUNTUKAN/Scenes/SUNTUKAN.unity");EditorApplication.EnterPlaymode();
        }
        static void Verify()
        {
            var results=new List<string>();GameObject test=null;float oldMaster=AudioListener.volume,oldVoiceLevel=VoiceSettingsManager.Volume;
            void Check(bool yes,string label){if(!yes)throw new Exception("FAIL: "+label);results.Add("PASS: "+label);}
            try
            {
                SessionState.SetBool("SUNTUKAN_VOICE_VERIFY",false);AudioListener.volume=0;VoiceSettingsManager.Volume=0;
                var profiles=Resources.LoadAll<CharacterVoiceProfile>("Voices/Profiles");
                Check(profiles.Length==8,"Eight native ScriptableObject voice profiles load");
                var human=profiles.Where(p=>p.CharacterId!="gorath").ToArray();
                Check(human.All(p=>!string.IsNullOrEmpty(p.identity.voiceId)) &&
                    human.Select(p=>p.identity.voiceId).Distinct().Count()==7,"Seven human fighters have distinct active voice identities");
                Check(profiles.Single(p=>p.CharacterId=="shinra").identity.voiceId!="N2lVS1w4EtoT3dr4eOWO" &&
                    profiles.Single(p=>p.CharacterId=="aegis").identity.voiceId!="nPczCjzI2devNBz1zQrb" &&
                    profiles.Single(p=>p.CharacterId=="frost").identity.voiceId!="JBFqnCBsd6RMkjVDRZzb" &&
                    string.IsNullOrEmpty(profiles.Single(p=>p.CharacterId=="gorath").identity.voiceId),
                    "Rejected Shinra, Aegis, Frost and Gorath TTS assignments remain inactive");
                var audioUtil=typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
                Check(audioUtil?.GetMethod("PlayPreviewClip",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic,null,new[]{typeof(AudioClip),typeof(int),typeof(bool)},null)!=null,"Installed Unity supports the Editor clip preview API");
                Check(audioUtil?.GetMethod("StopAllPreviewClips",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic)!=null,"Installed Unity supports stopping Editor clip preview");
                var doc=VoiceContent.Document;Check(doc.entries.Length>=653,"Complete canonical dialogue and extensions load");
                Check(doc.entries.Select(d=>d.id).Distinct().Count()==doc.entries.Length,"Unique dialogue IDs");
                foreach(var profile in profiles)
                {
                    Check(profile.dialogue.All(d=>d.characterId==profile.CharacterId),profile.CharacterId+" owns only its own dialogue");
                    Check(profile.Category("Selection").Count==(profile.CharacterId=="gorath"?3:4),profile.CharacterId+" selection cues");
                    Check(profile.Category("RosterPreview").Count>=3 && profile.Category("SpritePreview").Count==2 && profile.Category("MatchVictory").Count>=4,profile.CharacterId+" roster, sprite and victory cues");
                    foreach(var line in profile.dialogue)
                        if(VoiceEventPolicy.AllowsCategory(line.category))Check(VoiceEventPolicy.Allows(line),line.id+" permitted content type");
                        else Check(!line.Ready, line.id+" retired recording has no active AudioClip");
                }
                foreach(var c in doc.conversations)
                {
                    Check(VoiceContent.Conversation(c.kind,c.firstId,c.secondId)==VoiceContent.Conversation(c.kind,c.secondId,c.firstId),c.id+" both player orientations");
                    foreach(var turn in c.turns)Check(VoiceContent.Profile(turn.characterId).Find(turn.lineId)!=null,c.id+" speaker/line identity");
                }
                Check(VoiceContent.Conversation("Rival","draven","draven")==null,"Mirror cannot select unrelated rivalry");
                var selector=new VoiceVariationSelector(42);
                var choices=new[]{new DialogueEntry{id="a",weight=1,cooldown=0,intensity="any"},new DialogueEntry{id="b",weight=1,cooldown=0,intensity="any"}};
                string previous="";
                for(int n=0;n<30;n++){var line=selector.Pick(choices,n,requireClip:false);Check(line!=null && line.id!=previous,"No consecutive variation repeat "+n);selector.Commit(line,n);previous=line.id;}
                choices[0].cooldown=10;selector.Reset();selector.Commit(choices[0],0);
                Check(selector.Pick(new[]{choices[0]},1,requireClip:false)==null,"Variation cooldown blocks early replay");
                Check(selector.Pick(new[]{choices[0]},11,requireClip:false)!=null,"Variation cooldown expires");
                Check(VoicePlaybackPolicy.CanInterrupt(100,10,true),"Critical knockout interrupts ordinary attack grunt");
                Check(!VoicePlaybackPolicy.CanInterrupt(10,80,true),"Light attack cannot interrupt special declaration");
                Check(!VoicePlaybackPolicy.CanInterrupt(85,75,false),"Uninterruptible cinematic preserves turn taking");
                Check(VoicePlaybackPolicy.CanInterrupt(100,75,false),"Knockout can interrupt cinematic dialogue");
                Check(!VoicePlaybackPolicy.CanInterrupt(100,100,false),"Simultaneous critical dialogue queues instead of overlapping");
                float oldVoice=VoiceSettingsManager.Volume,oldMusic=VoiceSettingsManager.Music,oldEffects=VoiceSettingsManager.Effects;
                var oldFrequency=VoiceSettingsManager.Frequency;bool oldSubtitles=VoiceSettingsManager.Subtitles,oldSkip=VoiceSettingsManager.AllowSkip;
                try
                {
                    VoiceSettingsManager.Volume=.37f;VoiceSettingsManager.Music=.27f;VoiceSettingsManager.Effects=.17f;
                    VoiceSettingsManager.Frequency=VoiceFrequency.Minimal;VoiceSettingsManager.Subtitles=false;VoiceSettingsManager.AllowSkip=false;VoiceSettingsManager.Save();
                    Check(Mathf.Approximately(VoiceSettingsManager.Volume,.37f) && Mathf.Approximately(PlayerPrefs.GetFloat("SUNTUKAN_VOICE_VOLUME"),.37f),"Voice volume saves and reloads through PlayerPrefs");
                    Check(Mathf.Approximately(VoiceSettingsManager.Music,.27f) && Mathf.Approximately(VoiceSettingsManager.Effects,.17f),"Music and sound effects use separate stored gains");
                    Check(VoiceSettingsManager.Frequency==VoiceFrequency.Minimal && !VoiceSettingsManager.Subtitles && !VoiceSettingsManager.AllowSkip,"Frequency, subtitle and skip preferences persist");
                    Check(AudioListener.volume==0,"Voice preferences leave the existing master control unchanged");
                }
                finally
                {
                    VoiceSettingsManager.Volume=oldVoice;VoiceSettingsManager.Music=oldMusic;VoiceSettingsManager.Effects=oldEffects;
                    VoiceSettingsManager.Frequency=oldFrequency;VoiceSettingsManager.Subtitles=oldSubtitles;VoiceSettingsManager.AllowSkip=oldSkip;VoiceSettingsManager.Save();
                }
                Check(!VoiceAssetBuilder.SafeAudioPath("Assets/Audio/Voices/../../secret.mp3"),"Audio import prevents path escape");
                var roster=Resources.LoadAll<FighterData>("Fighters");var stage=Resources.LoadAll<StageData>("Stages").First(s=>s.Playable);
                var game=UnityEngine.Object.FindAnyObjectByType<SuntukanGame>();
                var methods=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                game.ReviewRoster(0,false,false);game.ReviewMenu(ScreenId.Main);
                typeof(SuntukanGame).GetMethod("ActivateMain",methods).Invoke(game,new object[]{1});
                Check(game.screen==ScreenId.Roster && VoiceAudioManager.Instance.PendingRosterCharacterId=="draven" &&
                    VoiceAudioManager.Instance.PendingRosterCategory=="RosterPreview","Opening Roster requests only its highlighted fighter");
                var voiceManager=VoiceAudioManager.Instance;
                var voiceUpdate=typeof(VoiceAudioManager).GetMethod("Update",methods);
                VoiceSettingsManager.Volume=1;
                voiceUpdate.Invoke(voiceManager,null);
                Check(voiceManager.Channels.Any(p=>p.line!=null && p.line.category=="RosterPreview" &&
                    p.actor.CharacterId=="draven" && p.source.clip==p.line.clip),
                    "Opening Roster plays Draven's actual preview recording");
                typeof(SuntukanGame).GetMethod("SetRosterCharacter",methods).Invoke(game,new object[]{1});
                Check(VoiceAudioManager.Instance.PendingRosterCharacterId=="shinra" &&
                    VoiceAudioManager.Instance.PendingRosterCategory=="RosterPreview","Roster navigation replaces the previous preview request");
                Check(!voiceManager.Channels.Any(p=>p.line!=null && p.actor.CharacterId=="draven"),
                    "Roster character change stops the previous fighter's recording");
                typeof(VoiceAudioManager).GetField("rosterPreviewAt",methods).SetValue(voiceManager,Time.unscaledTime-1f);
                voiceUpdate.Invoke(voiceManager,null);
                Check(voiceManager.Channels.Any(p=>p.line!=null && p.line.category=="RosterPreview" &&
                    p.actor.CharacterId=="shinra" && p.source.clip==p.line.clip),
                    "Roster character change plays Shinra's actual preview recording");
                typeof(SuntukanGame).GetMethod("SetRosterView",methods).Invoke(game,new object[]{true});
                Check(game.RosterUsesSprites && VoiceAudioManager.Instance.PendingRosterCharacterId=="shinra" &&
                    VoiceAudioManager.Instance.PendingRosterCategory=="SpritePreview","Image to sprite keeps fighter identity and requests one sprite cue");
                Check(!voiceManager.Channels.Any(p=>p.line!=null && p.line.category=="RosterPreview"),
                    "Sprite switch stops the earlier Roster preview");
                voiceUpdate.Invoke(voiceManager,null);
                Check(voiceManager.Channels.Any(p=>p.line!=null && p.line.category=="SpritePreview" &&
                    p.actor.CharacterId=="shinra" && p.source.clip==p.line.clip),
                    "Image to sprite plays Shinra's actual sprite preview recording");
                typeof(SuntukanGame).GetMethod("SetRosterView",methods).Invoke(game,new object[]{false});
                Check(!game.RosterUsesSprites && VoiceAudioManager.Instance.PendingRosterCategory=="","Sprite to image cancels preview without replay");
                Check(!voiceManager.Channels.Any(p=>p.line!=null && p.line.category=="SpritePreview"),
                    "Sprite to image stops the prior sprite preview recording");
                VoiceSettingsManager.Volume=0;
                test=new GameObject("Voice Integration Verification");var director=test.AddComponent<MatchDirector>();
                var d=roster.First(f=>f.fighterName=="DRAVEN");var a=roster.First(f=>f.fighterName=="AEGIS");
                director.Initialize(new[]{d,a},new[]{d,a},stage,new MatchSettings{tagTeam=true,environmentalKOs=false,timerSeconds=0},MatchMode.Local,null);
                for(int side=0;side<2;side++)foreach(var f in director.teams[side].members)
                    Check(f.Voice!=null && f.Voice.Team==side && f.Voice.CharacterId==VoiceContent.Id(f.data),"Independent actor / "+f.name);
                var left=director.teams[0].Active;var right=director.teams[1].Active;
                Check(left.Voice!=right.Voice && left.Voice.Profile==right.Voice.Profile,"Mirror actors share identity and retain independent playback state");
                VoiceAudioManager.Instance?.StopAll();
                for(int n=0;n<130;n++)director.Tick(1f/60);
                Check(director.phase==RoundPhase.Fighting,"Missing voice clips never block round start");
                var observed=new List<string>();left.Voice.onVoiceEvent=observed.Add;
                left.transform.position=new Vector3(-4,director.stage.floor,0);right.transform.position=new Vector3(4,director.stage.floor,0);
                left.GrantMeter(100);left.Tick(new FighterCommand{special=true},right,1f/60,true);
                for(int n=0;n<90;n++)director.Tick(1f/60);
                Check(observed.Count==0,"Special activation and active milestones stay silent");
                left.ResetRound(new Vector2(-1,director.stage.floor),director.stage.floor);right.ResetRound(new Vector2(1,director.stage.floor),director.stage.floor);observed.Clear();
                left.GrantMeter(100);left.Tick(new FighterCommand{special=true},right,1f/60,true);
                for(int n=0;n<50;n++)director.Tick(1f/60);
                Check(observed.Count==0 && right.health<right.data.maxHealth,"Confirmed special impact stays silent and retains combat damage");
                int ko=0;left.Voice.onVoiceEvent=category=>{if(category=="Knockout")ko++;};left.ForceKO();left.ForceKO();
                Check(ko==0,"Knockout voice event stays silent");
                Check(director.teams[0].Tag(true),"Surviving tag partner enters after knockout");
                director.teams[0].Tick(.2f,right);
                Check(director.teams[0].Active.Voice.CharacterId=="aegis","Tag transfers to the selected partner voice identity");
                Check(director.teams[0].members[0].knockedOut,"Tag preserves outgoing fighter elimination");
                Check(VoiceAudioManager.Instance==null||VoiceAudioManager.Instance.QueuedCount<=24,"Dialogue queue remains bounded");
                var matchVoice=director.GetComponent<VoiceMatchController>();matchVoice.CompleteMatch(1);
                Check(matchVoice.LastVictorySpeakerId==VoiceContent.Id(director.teams[1].Active.data),"Final victory speaker follows the actual winning team");
                var speaker=matchVoice.LastVictorySpeakerId;matchVoice.CompleteMatch(0);
                Check(matchVoice.LastVictorySpeakerId==speaker,"Final victory cue is issued once per match");
                results.Add("NOTE: Actual audition decoding/playback checks are in unity-audition-verification.txt. Subjective acting and voice-overlap listening require human review.");
                SessionState.SetInt("SUNTUKAN_VOICE_VERIFY_EXIT",0);
            }
            catch(Exception error){results.Add(error.ToString());SessionState.SetInt("SUNTUKAN_VOICE_VERIFY_EXIT",1);Debug.LogException(error);}
            finally
            {
                if(test!=null)UnityEngine.Object.DestroyImmediate(test);VoiceAudioManager.Instance?.StopAll();AudioListener.volume=oldMaster;VoiceSettingsManager.Volume=oldVoiceLevel;
                Directory.CreateDirectory("Tools/Reports");File.WriteAllText("Tools/Reports/unity-voice-verification.txt",string.Join("\n",results));EditorApplication.ExitPlaymode();
            }
        }
    }
}
#endif
