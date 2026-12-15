#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Suntukan.Editor
{
    public static class KeyboardFlowCheck
    {
        struct Step {public Key key;public ScreenId screen;public string label;public Step(Key k,ScreenId s,string l){key=k;screen=s;label=l;}}
        static readonly Step[] ClassicSteps={
            new Step(Key.DownArrow,ScreenId.Main,"Highlight Roster"),new Step(Key.Enter,ScreenId.Roster,"Open character profiles"),
            new Step(Key.DownArrow,ScreenId.Roster,"Switch gallery to idle sprites"),new Step(Key.UpArrow,ScreenId.Roster,"Switch gallery to supplied pictures"),
            new Step(Key.RightArrow,ScreenId.Roster,"Choose next profile"),new Step(Key.Enter,ScreenId.Roster,"Open move list"),
            new Step(Key.Escape,ScreenId.Main,"Return from Roster"),new Step(Key.DownArrow,ScreenId.Main,"Highlight Controls"),
            new Step(Key.Enter,ScreenId.Controls,"Open dedicated Controls"),new Step(Key.Escape,ScreenId.Main,"Return from Controls"),
            new Step(Key.UpArrow,ScreenId.Main,"Move above Controls"),new Step(Key.UpArrow,ScreenId.Main,"Highlight Play"),
            new Step(Key.Enter,ScreenId.Mode,"Main > modes"),
            new Step(Key.Enter,ScreenId.Characters,"Single-player mode > hero selection"),
            new Step(Key.D,ScreenId.Characters,"P1 highlights Gabriela Silang"),
            new Step(Key.F,ScreenId.VS,"P1 confirms a hero > VS"),
            new Step(Key.Enter,ScreenId.Fight,"VS > actual match")
        };
        static readonly Step[] TagSteps={
            new Step(Key.Enter,ScreenId.Mode,"Main > modes"),new Step(Key.RightArrow,ScreenId.Mode,"Choose tag team"),
            new Step(Key.Enter,ScreenId.Opponent,"Tag mode > opponent"),new Step(Key.DownArrow,ScreenId.Opponent,"Choose local teams"),
            new Step(Key.Enter,ScreenId.Join,"Teams > devices"),new Step(Key.Enter,ScreenId.Join,"Ready P1 device"),
            new Step(Key.DownArrow,ScreenId.Join,"Choose P2 device"),new Step(Key.Enter,ScreenId.Join,"Ready P2 device"),
            new Step(Key.DownArrow,ScreenId.Join,"Continue with two devices"),new Step(Key.Enter,ScreenId.Characters,"Devices > team selection"),
            new Step(Key.D,ScreenId.Characters,"P1 highlight Shinra"),new Step(Key.Enter,ScreenId.Characters,"P1 choose lead"),
            new Step(Key.D,ScreenId.Characters,"P1 highlight Aegis"),new Step(Key.Enter,ScreenId.Characters,"P1 choose partner"),
            new Step(Key.RightArrow,ScreenId.Characters,"P2 highlight Aegis"),new Step(Key.NumpadEnter,ScreenId.Characters,"P2 choose lead"),
            new Step(Key.RightArrow,ScreenId.Characters,"P2 highlight Jade"),new Step(Key.NumpadEnter,ScreenId.Settings,"Both teams > rules"),
            new Step(Key.DownArrow,ScreenId.Settings,"Tag rules timer"),new Step(Key.DownArrow,ScreenId.Settings,"Tag rules opponent"),
            new Step(Key.DownArrow,ScreenId.Settings,"Tag rules environment"),new Step(Key.DownArrow,ScreenId.Settings,"Tag rules elimination"),
            new Step(Key.DownArrow,ScreenId.Settings,"Tag rules P1 lead"),new Step(Key.DownArrow,ScreenId.Settings,"Tag rules P2 lead"),
            new Step(Key.DownArrow,ScreenId.Settings,"Tag rules continue"),new Step(Key.Enter,ScreenId.Stages,"Rules > tag arena"),
            new Step(Key.RightArrow,ScreenId.Stages,"Choose second arena"),new Step(Key.Enter,ScreenId.VS,"Arena > team VS"),
            new Step(Key.Enter,ScreenId.Fight,"VS > actual tag match")
        };
        static bool tagRun;
        static Step[] runSteps;
        static Step[] Steps=>runSteps;
        static Keyboard original,keyboard;
        static SuntukanGame game;
        static int step;
        static bool released;
        static double deadline;
        static int inputFrame;
        static int previousGalleryPreference;
        static readonly List<string> report=new List<string>();
        public static void Run(bool tag=false)
        {
            if(!EditorApplication.isPlaying)throw new Exception("Enter Play Mode before keyboard flow verification.");
            EditorApplication.isPaused=false;
            game=UnityEngine.Object.FindAnyObjectByType<SuntukanGame>();
            if(game==null || (game.screen!=ScreenId.Main && game.screen!=ScreenId.Title))throw new Exception("Keyboard flow requires the title or main menu.");
            var baseline=tag?TagSteps:ClassicSteps;
            if(game.screen==ScreenId.Title){runSteps=new Step[baseline.Length+1];runSteps[0]=new Step(Key.Enter,ScreenId.Main,"Title screen > main menu");Array.Copy(baseline,0,runSteps,1,baseline.Length);}else runSteps=baseline;
            tagRun=tag;original=Keyboard.current;keyboard=InputSystem.AddDevice<Keyboard>();
            previousGalleryPreference=PlayerPrefs.GetInt("SUNTUKAN_ROSTER_SPRITES",0);game.SendMessage("SetRosterView",false);
            report.Clear();step=-1;released=true;inputFrame=-1;deadline=EditorApplication.timeSinceStartup+.6;
            EditorApplication.update+=Tick;
        }
        static void Tick()
        {
            if(!EditorApplication.isPlaying || game==null){Finish("FAIL: Play Mode stopped");return;}
            // Editor updates can run ahead of game frames when imports or other editors are busy.
            // Keep each queued key state until the game has actually consumed it.
            if(Time.frameCount<=inputFrame){EditorApplication.QueuePlayerLoopUpdate();return;}
            if(EditorApplication.timeSinceStartup<deadline)return;
            if(!released)
            {
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());released=true;inputFrame=Time.frameCount+1;deadline=EditorApplication.timeSinceStartup+.25;return;
            }
            if(step>=0)
            {
                if(game.screen!=Steps[step].screen){Finish("FAIL: "+Steps[step].label+"; actual screen "+game.screen);return;}
                if(Steps[step].label=="Switch gallery to idle sprites" && (!game.RosterUsesSprites || PlayerPrefs.GetInt("SUNTUKAN_ROSTER_SPRITES")!=1)){Finish("FAIL: Sprite gallery choice was not applied and saved");return;}
                if(Steps[step].label=="Switch gallery to supplied pictures" && (game.RosterUsesSprites || PlayerPrefs.GetInt("SUNTUKAN_ROSTER_SPRITES")!=0)){Finish("FAIL: Picture gallery choice was not applied and saved");return;}
                report.Add("PASS: "+Steps[step].label);
            }
            if(++step>=Steps.Length)
            {
                if(tagRun)
                {
                    var legacy=UnityEngine.Object.FindAnyObjectByType<MatchDirector>();
                    if(legacy==null || !legacy.settings.tagTeam || legacy.teams[0].members.Length!=2){Finish("FAIL: Wrong tag match configuration after selection");return;}
                    Finish("PASS: Complete keyboard flow reaches a two-fighter team match");return;
                }
                var match=UnityEngine.Object.FindAnyObjectByType<ExamMatchDirector>();
                if(match==null || match.Hero(0)==null || match.Hero(1)==null){Finish("FAIL: Selected heroes did not enter the active match");return;}
                Finish("PASS: Complete keyboard flow reaches a playable historical-hero match");return;
            }
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(Steps[step].key));released=false;inputFrame=Time.frameCount+1;deadline=EditorApplication.timeSinceStartup+.1;
        }
        static void Finish(string message)
        {
            EditorApplication.update-=Tick;report.Add(message);Directory.CreateDirectory("Tools/Reports");File.WriteAllLines(tagRun?"Tools/Reports/tag-flow.txt":"Tools/Reports/keyboard-flow.txt",report);
            if(keyboard!=null){InputSystem.RemoveDevice(keyboard);keyboard=null;}if(original!=null)original.MakeCurrent();
            game.SendMessage("SetRosterView",previousGalleryPreference==1);
            if(message.StartsWith("FAIL"))Debug.LogError(message);else Debug.Log(message);
        }
    }
}
#endif
