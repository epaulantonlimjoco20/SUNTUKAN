#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Suntukan.Editor
{
    [InitializeOnLoad]
    public static class VerificationRunner
    {
        static readonly List<string> results = new List<string>();
        static VerificationRunner()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("SUNTUKAN_VERIFY", false))
                    EditorApplication.delayCall += Verify;
            };
        }
        public static void Run()
        {
            ProjectBuilder.Build(); SessionState.SetBool("SUNTUKAN_VERIFY", true);
            EditorSceneManager.OpenScene("Assets/SUNTUKAN/Scenes/SUNTUKAN.unity"); EditorApplication.EnterPlaymode();
        }
        static void Check(bool condition, string message)
        {
            if (!condition) throw new Exception("FAIL: " + message);
            results.Add("PASS: " + message);
        }
        static void Verify()
        {
            int code = 0;
            float volume=AudioListener.volume,voiceVolume=VoiceSettingsManager.Volume;AudioListener.volume=0;VoiceSettingsManager.Volume=0;
            try
            {
                var roster = Resources.LoadAll<FighterData>("Fighters");
                var stages = Resources.LoadAll<StageData>("Stages");
                Check(roster.Length == 8 && stages.Count(s => s.Playable) == 10, "Eight champions and ten playable stages load");
                foreach (var f in roster)
                {
                    Check(f.idle.Length>0 && f.walk.Length>0 && f.punch.Length>0 && f.hurt.Length>0 && f.ko.Length>0,f.fighterName+" audited animation sets are populated");
                    Check(f.motionVersion==11 && f.crouchFrames.Length==3 && f.crouchAttackFrames.Length==5 && f.punch.Length==6,f.fighterName+" new authored strike/crouch/low-strike sets load");
                    Check(f.rosterArtwork!=null && AssetDatabase.GetAssetPath(f.rosterArtwork).Contains("/RosterV12/"),f.fighterName+" uses the supplied for roster card");
                    Check(f.victoryFrames.Length==3 && f.FramesForState("Victory")==f.victoryFrames && f.VictoryFrameIndex(0)==0 && f.VictoryFrameIndex(2)>=1,f.fighterName+" victory enters once then settles in its own pose");
                    Check(PaletteLibrary.Get(f.victoryFrames[1],1)!=f.victoryFrames[1],f.fighterName+" victory supports mirror palette");
                    foreach (var frames in new[] {f.idle,f.walk,f.punch,f.hurt,f.ko,f.specialFrames,f.guardFrames,f.crouchFrames,f.crouchAttackFrames,f.victoryFrames}) foreach (var frame in frames)
                        Check(frame != null && frame.rect.size == new Vector2(512,288) && frame.texture.filterMode == FilterMode.Point, f.fighterName + "/" + frame.name + " consistent canvas and filtering");
                    Check(f.artVersion==5 && f.standingPixels>150 && f.guardFrames.Length==1,f.fighterName+" revised art and stable guard pose");
                    Check(f.GetFrame("Block",2)==f.guardFrames[0] && f.GetFrame("Special",0)==f.specialFrames[0],f.fighterName+" guard/special mapping uses reviewed poses");
                    var alt = PaletteLibrary.Get(f.idle[0],1);
                    Check(alt != f.idle[0] && alt.rect == f.idle[0].rect, f.fighterName + " selective alternate palette");
                }
                var baseline=roster[0];
                foreach(var fighter in roster)
                {
                    Check(fighter.maxHealth==100 && fighter.moveSpeed==baseline.moveSpeed && fighter.jumpSpeed==baseline.jumpSpeed,fighter.fighterName+" shared health/movement/jump baseline");
                    foreach(AttackKind kind in Enum.GetValues(typeof(AttackKind)))
                    {
                        var attack=fighter.GetAttack(kind);var reference=baseline.GetAttack(kind);
                        Check(attack.damage==reference.damage && attack.range==reference.range && attack.startup==reference.startup && attack.active==reference.active && attack.recovery==reference.recovery,fighter.fighterName+" equal damage/reach/timing / "+kind);
                    }
                }
                var inputObj = new GameObject("Verification Inputs"); var router = inputObj.AddComponent<InputRouter>();
                router.SetPlayer(0,DeviceChoice.Keyboard); router.SetPlayer(1,DeviceChoice.Keyboard);
                // Simulated devices exercise device ownership and default action mappings.
                var padA = InputSystem.AddDevice<Gamepad>(); var padB = InputSystem.AddDevice<Gamepad>();
                router.SetPlayer(0,DeviceChoice.Gamepad,padA);router.SetPlayer(1,DeviceChoice.Gamepad,padB);
                InputSystem.QueueStateEvent(padA,new GamepadState().WithButton(GamepadButton.RightShoulder)); InputSystem.Update();
                Check(router.Get(0).Held(ControlAction.Tag) && !router.Get(1).Held(ControlAction.Tag), "Separate controllers do not share tag inputs");
                InputSystem.QueueStateEvent(padA,new GamepadState().WithButton(GamepadButton.DpadDown));InputSystem.QueueStateEvent(padB,new GamepadState());InputSystem.Update();
                Check(FighterCommand.From(router.Get(0)).crouch && !FighterCommand.From(router.Get(1)).crouch,"Controller D-pad crouch stays assigned to its player");
                InputSystem.QueueStateEvent(padA,new GamepadState());InputSystem.QueueStateEvent(padB,new GamepadState{leftStick=new Vector2(0,-1)});InputSystem.Update();
                Check(!FighterCommand.From(router.Get(0)).crouch && FighterCommand.From(router.Get(1)).crouch,"Controller analog-down crouch stays assigned to its player");
                InputSystem.RemoveDevice(padA);InputSystem.RemoveDevice(padB);
                router.SetPlayer(0,DeviceChoice.Keyboard);router.SetPlayer(1,DeviceChoice.Keyboard);
                Check(router.Get(0).BindingLabel(ControlAction.Tag).Contains("Q") && router.Get(1).BindingLabel(ControlAction.Block).Contains("4"),"Requested keyboard defaults");
                var originalKeyboard=Keyboard.current;
                var testKeyboard=InputSystem.AddDevice<Keyboard>();
                try
                {
                    router.SetPlayer(0,DeviceChoice.Keyboard);router.SetPlayer(1,DeviceChoice.Gamepad);
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.DownArrow));InputSystem.Update();
                    Check(InputRouter.MenuDown(),"Arrow navigation works when keyboard is already assigned to P1");
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState());InputSystem.Update();
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.Enter));InputSystem.Update();
                    Check(InputRouter.MenuConfirm(),"Enter confirms assigned-keyboard menus");
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState());InputSystem.Update();
                    router.SetPlayer(1,DeviceChoice.Keyboard);
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.A,Key.F));InputSystem.Update();
                    Check(router.Get(0).Move<-.9f && router.Get(0).Held(ControlAction.Light) && Mathf.Abs(router.Get(1).Move)<.1f,"P1 movement/attack is independent from P2 on one keyboard");
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState());InputSystem.Update();
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.RightArrow,Key.Numpad1));InputSystem.Update();
                    Check(router.Get(1).Move>.9f && router.Get(1).Held(ControlAction.Light) && Mathf.Abs(router.Get(0).Move)<.1f,"P2 movement/attack is independent from P1 on one keyboard");
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.S));InputSystem.Update();
                    Check(FighterCommand.From(router.Get(0)).crouch && !FighterCommand.From(router.Get(1)).crouch,"P1 S enters crouch independently");
                    InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.DownArrow));InputSystem.Update();
                    Check(!FighterCommand.From(router.Get(0)).crouch && FighterCommand.From(router.Get(1)).crouch,"P2 Down Arrow enters crouch independently");
                }
                finally
                {
                    InputSystem.RemoveDevice(testKeyboard);if(originalKeyboard!=null)originalKeyboard.MakeCurrent();
                    router.SetPlayer(0,DeviceChoice.Keyboard);router.SetPlayer(1,DeviceChoice.Keyboard);
                }
                foreach(var champion in roster)
                {
                    var obj=new GameObject("Combat Verification / "+champion.fighterName);var match=obj.AddComponent<MatchDirector>();
                    match.Initialize(champion,champion,stages[0],new MatchSettings{timerSeconds=0},MatchMode.Local,router);
                    for(int frame=0;frame<140;frame++)match.Tick(1f/60);
                    var a=match.fighters[0];var b=match.fighters[1];
                    a.EnterAt(new Vector2(-2,match.stage.floor));b.EnterAt(new Vector2(2,match.stage.floor));
                    var visual=a.transform.Find("Visual");var renderer=visual.GetComponent<SpriteRenderer>();var animator=visual.GetComponent<Animator>();
                    var walkSamples=new HashSet<Sprite>();
                    for(int tick=0;tick<22;tick++){a.Tick(new FighterCommand{move=1},b,1f/60,true);walkSamples.Add(renderer.sprite);}
                    Check(walkSamples.Count>=3,champion.fighterName+" walking advances multiple poses with travel");
                    for(int tick=0;tick<6;tick++)a.Tick(default,b,1f/60,true);
                    Check(Mathf.Abs(a.MoveVelocity)<.01f && a.VisualState=="Idle",champion.fighterName+" release stops promptly and returns to stance");
                    Sprite held=renderer.sprite;animator.Update(.2f);
                    Check(animator.speed==0 && renderer.sprite==held,champion.fighterName+" Animator cannot advance outside simulation ticks");
                    a.Tick(new FighterCommand{heavy=true},b,1f/60,true);
                    Check(renderer.sprite==champion.punch[0] && !a.StrikePending,champion.fighterName+" heavy begins in anticipation without a pose pop");
                    for(int tick=0;tick<Mathf.CeilToInt(champion.GetAttack(AttackKind.Heavy).startup*60);tick++)a.Tick(default,b,1f/60,true);
                    Check(a.StrikePending && renderer.sprite!=champion.punch[0] && renderer.sprite!=champion.punch[champion.punch.Length-1],champion.fighterName+" visible strike pose aligns with active hit window");
                    a.ResetRound(new Vector2(-.85f,match.stage.floor),match.stage.floor);b.ResetRound(new Vector2(.85f,match.stage.floor),match.stage.floor);
                    var knock=champion.GetAttack(AttackKind.Heavy);knock.launch=0;a.ReceiveHit(b,knock);
                    for(int tick=0;tick<28;tick++)a.Tick(default,b,1f/60,true);
                    Check(a.VisualState=="GetUp" && a.health>0,champion.fighterName+" knockdown passes through a get-up animation");
                    a.ResetRound(new Vector2(-.85f,match.stage.floor),match.stage.floor);b.ResetRound(new Vector2(.85f,match.stage.floor),match.stage.floor);
                    float standing=a.HurtboxHeight;var shape=a.GetComponent<CapsuleCollider2D>();
                    for(int tick=0;tick<14;tick++)a.Tick(new FighterCommand{crouch=true},b,1f/60,true);
                    Check(a.crouching && a.VisualState=="Crouch" && a.HurtboxHeight<standing*.85f && Mathf.Abs(shape.offset.y-shape.size.y*.5f)<.001f && Mathf.Abs(visual.localPosition.y)<.001f,champion.fighterName+" authored crouch lowers hurtbox and keeps feet grounded");
                    a.Tick(new FighterCommand{crouch=true,block=true},b,1f/60,true);
                    Check(a.VisualState=="CrouchBlock" && champion.FramesForState("CrouchBlock")==champion.crouchFrames,champion.fighterName+" low guard keeps crouching artwork");
                    a.Tick(new FighterCommand{crouch=true,light=true},b,1f/60,true);
                    Check(a.CurrentAttack.kind==AttackKind.Crouch && a.VisualState=="CrouchAttack",champion.fighterName+" crouch input selects authored low strike");
                    for(int tick=0;tick<50;tick++)match.Tick(1f/60);
                    Check(Mathf.Abs(b.health-(b.data.maxHealth-8))<.01f,champion.fighterName+" low strike registers shared damage once");
                    for(int tick=0;tick<14;tick++)a.Tick(default,b,1f/60,true);
                    Check(!a.crouching && a.CrouchBlend==0 && Mathf.Abs(a.HurtboxHeight-standing)<.001f && a.VisualState=="Idle",champion.fighterName+" release restores standing pose and hurtbox");
                    a.ResetRound(new Vector2(-.85f,match.stage.floor),match.stage.floor);b.ResetRound(new Vector2(.85f,match.stage.floor),match.stage.floor);
                    a.EnterAt(new Vector2(-.85f,match.stage.floor));b.EnterAt(new Vector2(.85f,match.stage.floor));
                    a.Tick(new FighterCommand{light=true},b,1f/60,true);
                    for(int frame=0;frame<50;frame++)match.Tick(1f/60);
                    float dealt=b.data.maxHealth-b.health;
                    Check(dealt>0 && dealt<=champion.GetAttack(AttackKind.Light).damage+.1f,champion.fighterName+" light attack registers one hit");
                    a.ResetRound(new Vector2(-.85f,match.stage.floor),match.stage.floor);b.ResetRound(new Vector2(.85f,match.stage.floor),match.stage.floor);
                    a.GrantMeter(100);a.Tick(new FighterCommand{ultimate=true},b,1f/60,true);
                    for(int frame=0;frame<100;frame++)match.Tick(1f/60);
                    Check(a.meter<100 && Mathf.Abs(b.data.maxHealth-b.health-FighterBalance.UltimateDamage)<.01f,champion.fighterName+" ultimate deals the same shared damage");
                    a.ResetRound(new Vector2(-.85f,match.stage.floor),match.stage.floor);b.ResetRound(new Vector2(.85f,match.stage.floor),match.stage.floor);
                    a.GrantMeter(50);a.Tick(new FighterCommand{special=true},b,1f/60,true);
                    for(int frame=0;frame<100;frame++)match.Tick(1f/60);
                    Check(Mathf.Abs(b.data.maxHealth-b.health-24)<.01f,champion.fighterName+" special deals the same shared damage");
                    UnityEngine.Object.Destroy(obj);
                }
                {
                    var obj=new GameObject("First KO Verification");var match=obj.AddComponent<MatchDirector>();var pair=new[]{roster[0],roster[0]};
                    match.Initialize(pair,pair,stages[0],new MatchSettings{tagTeam=true,teamRule=TeamRule.FirstKO},MatchMode.Local,router);
                    Check(match.teams[0].members[0].Palette==0 && match.teams[0].members[1].Palette==1 && match.teams[1].members[0].Palette==2 && match.teams[1].members[1].Palette==3,"Four duplicate champions have distinct palettes");
                    for(int frame=0;frame<140;frame++)match.Tick(1f/60);
                    match.fighters[0].ForceKO();match.Tick(1f/60);
                    Check(match.phase==RoundPhase.Ending && match.LastRoundWinner==1 && !match.teams[0].Reserve.knockedOut,"First KO rule ends round despite a living partner");
                    UnityEngine.Object.Destroy(obj);
                }
                foreach(var support in roster)
                {
                    var obj=new GameObject("Assist action / "+support.fighterName);var battle=obj.AddComponent<MatchDirector>();
                    battle.Initialize(new[]{roster[0],support},new[]{roster[1],roster[2]},stages[0],new MatchSettings{tagTeam=true,timerSeconds=0},MatchMode.Local,router);
                    for(int tick=0;tick<140;tick++)battle.Tick(1f/60);
                    float hp=battle.fighters[1].health;Check(battle.teams[0].Assist(),support.fighterName+" assist enters from normal match spacing");
                    for(int tick=0;tick<150;tick++)battle.Tick(1f/60);
                    Check(Mathf.Abs(hp-battle.fighters[1].health-12)<.01f,support.fighterName+" assist approaches and lands the shared damage budget");
                    Check(!battle.teams[0].Assisting && !battle.teams[0].Reserve.gameObject.activeSelf,support.fighterName+" assist completes attack and returns to standby");
                    UnityEngine.Object.Destroy(obj);
                }
                {
                    var obj=new GameObject("Tag input continuity");var battle=obj.AddComponent<MatchDirector>();
                    battle.Initialize(new[]{roster[0],roster[1]},new[]{roster[2],roster[3]},stages[0],new MatchSettings{tagTeam=true,timerSeconds=0},MatchMode.Local,router);
                    for(int tick=0;tick<140;tick++)battle.Tick(1f/60);
                    var previous=Keyboard.current;var keys=InputSystem.AddDevice<Keyboard>();
                    router.SetPlayer(0,DeviceChoice.Keyboard);router.SetPlayer(1,DeviceChoice.Keyboard);
                    try
                    {
                        InputSystem.QueueStateEvent(keys,new KeyboardState(Key.Q));InputSystem.Update();battle.Advance(1f/60);
                        InputSystem.QueueStateEvent(keys,new KeyboardState(Key.F));InputSystem.Update();battle.Advance(1f/60);
                        InputSystem.QueueStateEvent(keys,new KeyboardState());InputSystem.Update();
                        for(int tick=0;tick<19;tick++)battle.Advance(1f/60);
                        Check(battle.teams[0].activeIndex==1 && battle.fighters[0].IsAttacking,"Attack pressed during tag is delivered to the incoming partner");
                        for(int tick=0;tick<60;tick++)battle.Advance(1f/60);
                        float start=battle.fighters[0].transform.position.x;
                        InputSystem.QueueStateEvent(keys,new KeyboardState(Key.A));InputSystem.Update();
                        for(int tick=0;tick<10;tick++)battle.Advance(1f/60);
                        Check(battle.fighters[0].transform.position.x<start-.1f,"Incoming tag partner responds to the same player's movement controls");
                    }
                    finally{InputSystem.RemoveDevice(keys);if(previous!=null)previous.MakeCurrent();router.SetPlayer(0,DeviceChoice.Keyboard);router.SetPlayer(1,DeviceChoice.Keyboard);}
                    UnityEngine.Object.Destroy(obj);
                }
                foreach(var incoming in roster)
                {
                    var savedRandom=UnityEngine.Random.state;UnityEngine.Random.InitState(47);
                    var obj=new GameObject("CPU partner handover / "+incoming.fighterName);var battle=obj.AddComponent<MatchDirector>();
                    battle.Initialize(new[]{roster[1],roster[2]},new[]{roster[0],incoming},stages[0],new MatchSettings{tagTeam=true,timerSeconds=0,difficulty=Difficulty.Hard},MatchMode.SinglePlayer,router);
                    for(int tick=0;tick<140;tick++)battle.Tick(1f/60);
                    battle.teams[1].Active.ForceKO();for(int tick=0;tick<30;tick++)battle.Tick(1f/60);
                    battle.fighters[0].EnterAt(new Vector2(-1,battle.stage.floor));battle.fighters[1].EnterAt(new Vector2(1,battle.stage.floor));
                    var defender=battle.fighters[0];float hp=defender.health;
                    for(int tick=0;tick<240;tick++)battle.Tick(1f/60);
                    Check(battle.teams[1].activeIndex==1 && defender.health<hp,incoming.fighterName+" CPU partner continues attacking after automatic KO tag");
                    UnityEngine.Object.Destroy(obj);UnityEngine.Random.state=savedRandom;
                }
                foreach (int rounds in new[]{1,3,5,7})
                {
                    foreach (bool tag in new[]{false,true})
                    {
                        var obj = new GameObject("Verification Match"); var match = obj.AddComponent<MatchDirector>();
                        var settings = new MatchSettings {tagTeam=tag,totalRounds=rounds,timerSeconds=30};
                        var team = tag ? new[]{roster[0],roster[1]} : new[]{roster[0]};
                        match.Initialize(team,team,stages[0],settings,MatchMode.Local,router);
                        for (int frame=0;frame<140;frame++)match.Tick(1f/60);
                        Check(match.phase==RoundPhase.Fighting,"Round introductions enter fighting / BO"+rounds+" / tag="+tag);
                        Check(match.fighters[1].Palette==1,"Mirror match gets alternate palette / tag="+tag);
                        var a=match.fighters[0];var b=match.fighters[1];
                        a.EnterAt(new Vector2(-.6f,match.stage.floor));b.EnterAt(new Vector2(.6f,match.stage.floor));
                        b.Tick(new FighterCommand{block=true},a,1f/60,true);float health=b.health;
                        b.ReceiveHit(a,a.data.GetAttack(AttackKind.Light));Check(b.health>health-2,"Standing mid guard reduces damage");
                        b.Tick(default,a,.5f,true); b.Tick(new FighterCommand{block=true,crouch=true},a,1f/60,true);
                        health=b.health;b.ReceiveHit(a,a.data.GetAttack(AttackKind.Crouch));Check(b.health>health-2,"Crouching guard blocks lows");
                        b.Tick(default,a,.5f,true);b.Tick(new FighterCommand{block=true},a,1f/60,true);
                        health=b.health;b.ReceiveHit(a,a.data.GetAttack(AttackKind.Crouch));Check(b.health<health-2,"Standing guard loses to lows");
                        b.GrantMeter(100);a.GrantMeter(100);float aHealth=a.health,aMeter=a.meter;
                        if(tag)
                        {
                            Check(match.teams[0].Tag(),"Valid tag accepted");
                            for(int frame=0;frame<22;frame++)match.Tick(1f/60);
                            Check(match.teams[0].activeIndex==1 && !a.gameObject.activeSelf && match.fighters[0].gameObject.activeSelf,"Tag transfers control with one active fighter");
                            Check(a.health==aHealth && a.meter==aMeter,"Tag preserves individual health and meter");
                            Check(!match.teams[0].Tag(),"Tag cooldown prevents repeated switch");
                            Check(match.teams[0].Assist(),"Living reserve assist accepted");
                            for(int frame=0;frame<125;frame++)match.Tick(1f/60);
                            Check(!match.teams[0].Assisting && !match.teams[0].Reserve.gameObject.activeSelf,"Assist returns to reserve");
                            match.fighters[0].ForceKO();for(int frame=0;frame<25;frame++)match.Tick(1f/60);
                            Check(match.phase==RoundPhase.Fighting && !match.fighters[0].knockedOut,"Surviving partner continues after first KO");
                        }
                        while(match.wins[0]<settings.WinsNeeded)
                        {
                            match.EndRound(0,"TEST KO");for(int frame=0;frame<270 && match.phase!=RoundPhase.Complete;frame++)match.Tick(1f/60);
                        }
                        Check(match.phase==RoundPhase.Complete && match.MatchWinner==0,"Best of "+rounds+" finishes at "+settings.WinsNeeded+" wins / tag="+tag);
                        UnityEngine.Object.Destroy(obj);
                    }
                }
                foreach(int rounds in new[]{1,3,5,7})foreach(bool tag in new[]{false,true})
                {
                    var obj=new GameObject("Final Round Verification");var final=obj.AddComponent<MatchDirector>();
                    var config=new MatchSettings{totalRounds=rounds,timerSeconds=0,tagTeam=tag};
                    final.Initialize(tag?new[]{roster[0],roster[1]}:new[]{roster[0]},tag?new[]{roster[2],roster[3]}:new[]{roster[1]},stages[0],config,MatchMode.Local,router);
                    Check(final.IsFinalRound==(rounds==1),"Opening final-round state / best of "+rounds+" / tag="+tag);
                    for(int frame=0;frame<140;frame++)final.Tick(1f/60);
                    for(int win=0;win<config.WinsNeeded-1;win++)
                    {
                        final.EndRound(0,"TEST");for(int frame=0;frame<270;frame++)final.Tick(1f/60);
                        Check(!final.IsFinalRound,"One-sided match point does not announce final round / best of "+rounds+" / tag="+tag);
                        final.EndRound(1,"TEST");while(final.phase==RoundPhase.Ending)final.Tick(1f/60);
                        if(win==config.WinsNeeded-2)Check(final.IsFinalRound && final.Banner=="FINAL ROUND","Deciding round announces FINAL ROUND / best of "+rounds+" / tag="+tag);
                        for(int frame=0;frame<140;frame++)final.Tick(1f/60);
                    }
                    final.EndRound(0,"K.O.");for(int frame=0;frame<150;frame++)final.Tick(1f/60);
                    Check(final.phase==RoundPhase.Complete && final.MatchWinner==0,"Final-round winner completes match / best of "+rounds+" / tag="+tag);
                    UnityEngine.Object.Destroy(obj);
                }
                foreach(var arena in stages)
                {
                    var obj=new GameObject("Stage Verification");var match=obj.AddComponent<MatchDirector>();
                    match.Initialize(roster[0],roster[1],arena,new MatchSettings{environmentalKOs=false},MatchMode.Local,router);
                    var camera=Camera.main;Bounds art=match.stage.ArtworkBounds;float half=camera.orthographicSize;
                    Check(half>=4.8f && camera.transform.position.y-half>=art.min.y-.01f && camera.transform.position.y+half<=art.max.y+.01f && camera.transform.position.x-half*16/9>=art.min.x-.01f && camera.transform.position.x+half*16/9<=art.max.x+.01f,"Wider camera stays within supplied artwork / "+arena.stageName);
                    match.fighters[0].transform.position=new Vector3(arena.rightBoundary+1,arena.floorHeight,0);match.stage.Constrain(match.fighters[0]);
                    Check(!match.fighters[0].knockedOut && match.fighters[0].transform.position.x<=arena.rightBoundary,"Safe boundaries / "+arena.stageName);
                    if(arena.SupportsEnvironmentalKO)
                    {
                        match.stage.Initialize(arena,true);match.fighters[0].transform.position=new Vector3(arena.rightBoundary+1,arena.floorHeight,0);match.stage.Constrain(match.fighters[0]);
                        Check(match.fighters[0].fallen,"Configured visible-edge ring-out / "+arena.stageName);
                    }
                    UnityEngine.Object.Destroy(obj);
                }
                UnityEngine.Object.Destroy(inputObj);
            }
            catch(Exception e) {results.Add(e.ToString());Debug.LogException(e);code=1;}
            AudioListener.volume=volume;VoiceSettingsManager.Volume=voiceVolume;SessionState.SetBool("SUNTUKAN_VERIFY",false);Directory.CreateDirectory("Tools/Reports");
            File.WriteAllLines("Tools/Reports/unity-verification.txt",results);Debug.Log("SUNTUKAN verification completed: "+results.Count+" checks, exit "+code);
            if (Application.isBatchMode) EditorApplication.Exit(code);
            else { SessionState.SetInt("SUNTUKAN_VERIFY_EXIT",code); EditorApplication.ExitPlaymode(); }
        }
    }
}
#endif
