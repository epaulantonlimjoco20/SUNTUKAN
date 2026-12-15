#if UNITY_EDITOR || DEVELOPMENT_BUILD || UNITY_STANDALONE_WIN
using System;
using System.Collections;
using System.Linq;
using UnityEngine;

namespace Suntukan
{
    public sealed class PlayerSmokeCheck : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-suntukan-smoke")>=0)new GameObject("Development Player Check").AddComponent<PlayerSmokeCheck>();
        }
        IEnumerator Start()
        {
            yield return null;yield return null;
            int exit=0;float oldMasterVolume=AudioListener.volume;AudioListener.volume=0;
            try
            {
                var roster=Resources.LoadAll<FighterData>("Fighters");var arenas=Resources.LoadAll<StageData>("Stages");
                if(roster.Length!=8 || arenas.Length!=10 || Resources.Load<Font>("UI/Fonts/ChakraPetch-Bold")==null || FindAnyObjectByType<SuntukanGame>()==null)throw new Exception("Player content or startup missing");
                var voiceProfiles=Resources.LoadAll<CharacterVoiceProfile>("Voices/Profiles");
                if(voiceProfiles.Length!=8)throw new Exception("Offline voice profiles missing from player");
                var music=FindAnyObjectByType<SuntukanGame>().transform.Find("SUNTUKAN Music")?.GetComponent<AudioSource>();
                if(music==null || music.clip!=Resources.Load<AudioClip>(SuntukanGame.SoundtrackResourcePath) || !music.loop || !music.isPlaying)
                    throw new Exception("Ken theme did not start as looping game music");
                var authorized=voiceProfiles.SelectMany(voice=>voice.dialogue).Where(VoiceEventPolicy.Allows).ToArray();
                if(authorized.Length!=105)throw new Exception("V20 menu/victory dialogue package incomplete");
                if(authorized.Count(line=>line.Ready)<43)throw new Exception("Approved V20 menu recordings missing from player");
                if(authorized.Count(line=>line.Ready)>=48)
                    foreach(var category in new[]{"Selection","RosterPreview","SpritePreview","MatchVictory"})
                        if(!voiceProfiles.First(voice=>voice.CharacterId=="gorath").Category(category).Any(line=>line.Ready))
                            throw new Exception("Completed V20 batch lacks Gorath's real nonverbal "+category+" effect");
                foreach(var voice in voiceProfiles.Where(voice=>voice.CharacterId!="gorath"))
                    foreach(var category in new[]{"Selection","RosterPreview","SpritePreview","MatchVictory"})
                        if(!voice.Category(category).Any(line=>line.Ready))throw new Exception("Menu voice context missing: "+voice.CharacterId+" / "+category);
                if(voiceProfiles.First(voice=>voice.CharacterId=="gorath").dialogue
                    .Where(VoiceEventPolicy.Allows).Any(line=>!line.nonverbal || !string.IsNullOrEmpty(line.spokenText)))
                    throw new Exception("Gorath speech was activated");
                foreach(var category in new[]{"LightAttack","Hurt","LowHealth","SpecialActivation","Knockout","TagIn","RoundVictory"})
                    if(VoiceEventPolicy.AllowsCategory(category))throw new Exception("Combat speech policy regression: "+category);
                var background=Resources.Load<Texture2D>("UI/ReferenceV10/GymClean");
                if(background==null || background.width<1280 || background.filterMode!=FilterMode.Point)throw new Exception("Clean original-gym background missing or blurry");
                foreach(var artPath in new[]{"UI/ModeV15/Classic","UI/ModeV15/TagTeam","UI/OpponentV14/Computer","UI/OpponentV14/Local"})
                {
                    var modeArt=Resources.Load<Texture2D>(artPath);
                    if(modeArt==null || modeArt.width<1000 || modeArt.filterMode!=FilterMode.Point)throw new Exception("Menu illustration missing: "+artPath);
                }
                foreach(var fighter in roster)
                {
                    if(fighter.rosterArtwork==null || fighter.rosterArtwork.texture.height<1000 || fighter.victoryFrames==null || fighter.victoryFrames.Length!=3 || fighter.FramesForState("Victory")!=fighter.victoryFrames || fighter.victoryPreviewUv.height<=0)throw new Exception("Roster or victory art missing: "+fighter.fighterName);
                    if(PaletteLibrary.Get(fighter.victoryFrames[1],1)==null)throw new Exception("Victory alternate palette missing: "+fighter.fighterName);
                    if(fighter.menuPortrait==null || fighter.motionVersion!=11 || fighter.crouchFrames.Length!=3 || fighter.crouchAttackFrames.Length!=5 || fighter.maxHealth!=FighterBalance.Health || fighter.moveSpeed!=FighterBalance.MoveSpeed || fighter.artVersion!=5 || fighter.guardFrames.Length!=1 || fighter.getUpFrames==null || fighter.getUpFrames.Length!=fighter.ko.Length)throw new Exception("Outdated fighter art or invalid guard: "+fighter.fighterName);
                    if(fighter.alternatePunch==null || fighter.alternatePunch.Length!=6 || fighter.kickFrames==null || fighter.kickFrames.Length!=6 || fighter.FramesForState("Kick")!=fighter.kickFrames || fighter.FramesForState("HeavyPunch")!=fighter.alternatePunch)throw new Exception("CombatV18 move sprites missing: "+fighter.fighterName);
                    if(!ArcadeAudio.CompleteFighterSet(fighter))throw new Exception("CombatV19 fighter sound set missing: "+fighter.fighterName);
                }
                var obj=new GameObject("Windows Player Combat Check");var router=obj.AddComponent<InputRouter>();router.SetPlayer(0,DeviceChoice.Keyboard);router.SetPlayer(1,DeviceChoice.Keyboard);
                var match=obj.AddComponent<MatchDirector>();match.Initialize(roster[0],roster[1],arenas[0],new MatchSettings{timerSeconds=0},MatchMode.Local,router);
                VoiceAudioManager.Instance?.CancelIntro();
                for(int frame=0;frame<140;frame++)match.Tick(1f/60);
                if(Camera.main.orthographicSize<4.8f)throw new Exception("Outdated close-up fight camera");
                var a=match.fighters[0];var b=match.fighters[1];a.EnterAt(new Vector2(-.85f,match.stage.floor));b.EnterAt(new Vector2(.85f,match.stage.floor));
                for(int step=0;step<14;step++)a.Tick(new FighterCommand{crouch=true},b,1f/60,true);
                if(!a.crouching || a.VisualState!="Crouch" || a.HurtboxHeight>=a.height*.8f)throw new Exception("Crouch pose or hurtbox did not change");
                for(int step=0;step<14;step++)a.Tick(default,b,1f/60,true);
                if(a.crouching || a.CrouchBlend>0 || a.VisualState!="Idle")throw new Exception("Crouch release stuck");
                a.Tick(new FighterCommand{light=true},b,1f/60,true);
                if(a.VisualState!="PunchAlt")throw new Exception("First jab did not select the alternate arm");
                var displayed=a.GetComponentInChildren<SpriteRenderer>().sprite;
                if(Array.IndexOf(a.data.alternatePunch,displayed)<0)throw new Exception("Alternate jab sprite did not render");
                a.CancelAttack();a.Tick(new FighterCommand{light=true},b,1f/60,true);
                if(a.VisualState!="Punch")throw new Exception("Second jab did not alternate back");
                a.CancelAttack();a.Tick(new FighterCommand{kick=true},b,1f/60,true);
                if(a.VisualState!="Kick")throw new Exception("Kick reused punch animation");
                displayed=a.GetComponentInChildren<SpriteRenderer>().sprite;
                if(Array.IndexOf(a.data.kickFrames,displayed)<0)throw new Exception("Kick sprite did not render");
                a.CancelAttack();a.Tick(new FighterCommand{heavy=true},b,1f/60,true);
                if(a.VisualState!="HeavyPunch")throw new Exception("Heavy attack reused light animation");
                displayed=a.GetComponentInChildren<SpriteRenderer>().sprite;
                if(Array.IndexOf(a.data.alternatePunch,displayed)<0)throw new Exception("Heavy strike sprite did not render");
                a.CancelAttack();
                a.Tick(new FighterCommand{light=true},b,1f/60,true);
                for(int frame=0;frame<60;frame++)match.Tick(1f/60);
                if(match.phase!=RoundPhase.Fighting || b.health>=b.data.maxHealth)throw new Exception("Player combat did not start or register damage");
                a.ResetRound(new Vector2(-.85f,match.stage.floor),match.stage.floor);
                b.ResetRound(new Vector2(.85f,match.stage.floor),match.stage.floor);
                a.Tick(new FighterCommand{light=true},b,1f/60,true);
                for(int frame=0;frame<12;frame++)match.Tick(1f/60);
                if(b.health>=b.data.maxHealth)throw new Exception("First jab in chain did not connect");
                a.Tick(new FighterCommand{light=true},b,1f/60,true);
                if(!a.IsAttacking || a.VisualState!="Punch")throw new Exception("Connected jab did not chain into the other arm");
                var tagObject=new GameObject("Windows Team Combat Check");var teamMatch=tagObject.AddComponent<MatchDirector>();
                teamMatch.Initialize(new[]{roster[0],roster[1]},new[]{roster[2],roster[3]},arenas[0],new MatchSettings{tagTeam=true,timerSeconds=0},MatchMode.Local,router);
                VoiceAudioManager.Instance?.CancelIntro();
                for(int frame=0;frame<140;frame++)teamMatch.Tick(1f/60);
                float hp=teamMatch.fighters[1].health;
                if(!teamMatch.teams[0].Assist())throw new Exception("Assist did not enter");
                for(int frame=0;frame<150;frame++)teamMatch.Tick(1f/60);
                if(Mathf.Abs(hp-teamMatch.fighters[1].health-12)>.01f || teamMatch.teams[0].Assisting)throw new Exception("Assist did not attack and return");
                teamMatch.EndRound(0,"TEST");VoiceAudioManager.Instance?.StopAll();for(int frame=0;frame<270;frame++)teamMatch.Tick(1f/60);
                teamMatch.EndRound(1,"TEST");VoiceAudioManager.Instance?.StopAll();while(teamMatch.phase==RoundPhase.Ending)teamMatch.Tick(1f/60);
                if(!teamMatch.IsFinalRound || teamMatch.Banner!="FINAL ROUND")throw new Exception("Deciding round did not announce FINAL ROUND");
                Debug.Log("PLAYER SMOKE PASS V20: 416 character-specific combat effects, alternate strikes and kicks, 105 menu/victory entries with old combat speech blocked, combat, assists and round flow");
            }
            catch(Exception e){Debug.LogException(e);exit=1;}
            AudioListener.volume=oldMasterVolume;Application.Quit(exit);
        }
    }
}
#endif
