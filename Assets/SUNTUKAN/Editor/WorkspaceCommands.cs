#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Suntukan.Editor
{
    // Workspace-local, allowlisted commands let the current editor run verification/builds.
    [InitializeOnLoad]
    public static class WorkspaceCommands
    {
        [Serializable] class Command { public string id = ""; public string action = ""; public int index=0,other=1,stage=0; public bool moves=false,tag=false; }
        [Serializable] class Result { public string id, action, status, detail; public bool playing; }
        static double nextPoll;
        static WorkspaceCommands()
        {
            EditorApplication.update += Poll;
            EditorApplication.playModeStateChanged += state =>
            {
                if(state!=PlayModeStateChange.EnteredEditMode || !SessionState.GetBool("SUNTUKAN_REPAIR_WORKFLOW",false))return;
                SessionState.SetBool("SUNTUKAN_REPAIR_WORKFLOW",false);
                EditorApplication.delayCall += FinishRepair;
            };
        }
        static void FinishRepair()
        {
            var command=new Command{id="repair-workflow",action="repair"};
            try
            {
                if(SessionState.GetInt("SUNTUKAN_VERIFY_EXIT",1)!=0)throw new Exception("Native verification failed. See Tools/Reports/unity-verification.txt.");
                WindowsBuilder.Build();
                EditorSceneManager.OpenScene("Assets/SUNTUKAN/Scenes/SUNTUKAN.unity");
                Write(command,"ok","Native checks passed; Builds/Windows/SUNTUKAN.exe created. Scene ready for Play.");
            }
            catch(Exception e){Write(command,"error",e.ToString());Debug.LogException(e);}
        }
        static void Poll()
        {
            if (EditorApplication.timeSinceStartup < nextPoll || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
            nextPoll=EditorApplication.timeSinceStartup+.4;
            const string path="Tools/editor-command.json";
            if (!File.Exists(path)) return;
            Command command;
            try { command=JsonUtility.FromJson<Command>(File.ReadAllText(path)); File.Delete(path); }
            catch(Exception e) { Debug.LogException(e);return; }
            try
            {
                Directory.CreateDirectory("Tools/Reports");
                switch(command.action)
                {
                    case "setup":ProjectBuilder.Build();EditorSceneManager.OpenScene("Assets/SUNTUKAN/Scenes/SUNTUKAN.unity");break;
                    case "play":if(!EditorApplication.isPlaying)EditorApplication.EnterPlaymode();break;
                    case "stop":if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();break;
                    case "verify":VerificationRunner.Run();break;
                    case "tag-flow":KeyboardFlowCheck.Run(true);break;
                    case "keyboard-flow":KeyboardFlowCheck.Run();break;
                    case "repair":SessionState.SetBool("SUNTUKAN_REPAIR_WORKFLOW",true);VerificationRunner.Run();break;
                    case "build":if(EditorApplication.isPlaying)throw new Exception("Stop Play Mode before building.");WindowsBuilder.Build();break;
                    case "capture-size":VisualReview.ConfigureView(command.index>0?command.index:1920,command.other>0?command.other:1080);break;
                    case "capture":if(!EditorApplication.isPlaying)throw new Exception("Capture requires Play Mode.");ScreenCapture.CaptureScreenshot(Path.GetFullPath("Tools/Reports/live-game.png"));break;
                    case "visual-review":VisualReview.Run();break;
                    case "font":ArcadeFontSetup.EnsureFonts();break;
                    case "review-pause":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewPause();break;
                    case "review-final":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewFinalRound(command.tag);break;
                    case "review-crouch":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewCrouch(command.index,command.tag);break;
                    case "review-action":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewAction(command.index);break;
                    case "review-step":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewStep(command.index);break;
                    case "review-hit":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewHit();break;
                    case "review-setup":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewSetup((ScreenId)command.index,command.tag);break;
                    case "review-characters":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewCharacterPair(command.index,command.other);break;
                    case "review-opponent":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewOpponent(command.index==1,command.tag);break;
                    case "review-menu":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewMenu((ScreenId)command.index);break;
                    case "ready":
                        if(EditorApplication.isPlaying)throw new Exception("Stop Play Mode before preparing the editor.");
                        EditorSceneManager.OpenScene("Assets/SUNTUKAN/Scenes/SUNTUKAN.unity");
                        typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.LogEntries")?.GetMethod("Clear",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public)?.Invoke(null,null);
                        Debug.Log("SUNTUKAN: Windows build, player smoke and keyboard walkthrough verified. Open PLAY-SUNTUKAN.cmd to play.");break;
                    case "review-roster":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewRoster(command.index,command.moves,command.tag);break;
                    case "review-victory":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewVictory(command.index,command.tag,command.moves);break;
                    case "review-fight":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewMatch(command.index,command.other,command.stage,command.tag);break;
                    case "review-fall":UnityEngine.Object.FindAnyObjectByType<SuntukanGame>().ReviewFall(command.index,command.other/100f);break;
                    case "status":
                        Write(command,"ok","playing="+EditorApplication.isPlaying+
                            ", changing="+EditorApplication.isPlayingOrWillChangePlaymode+
                            ", compiling="+EditorApplication.isCompiling+
                            ", updating="+EditorApplication.isUpdating);
                        return;
                    case "voice-import":VoiceAssetBuilder.Build();break;
                    case "refresh":AssetDatabase.Refresh();break;
                    case "voice-verify":VoiceSystemVerification.Run();break;
                    case "voice-auditions":VoiceAuditionVerification.Run();break;
                    case "voice-demo":VoiceAuditionVerification.Demo(command.index);break;
                    case "voice-studio":VoicePreviewWindow.OpenCharacter("draven");break;
                    case "voice-full":FullVoiceLibraryVerification.Run();break;
                    case "exam-verify":ExamRuntimeVerification.Run();break;
                    case "crisp-art":MidtermArtImport.Configure();break;
                    default:throw new Exception("Unknown workspace command");
                }
                Write(command,"ok",EditorSceneManager.GetActiveScene().path);
            }
            catch(Exception e) {Write(command,"error",e.ToString());Debug.LogException(e);}
        }
        static void Write(Command c,string status,string detail)
        {
            File.WriteAllText("Tools/Reports/editor-command-status.json",JsonUtility.ToJson(new Result{id=c.id,action=c.action,status=status,detail=detail,playing=EditorApplication.isPlaying},true));
        }
    }
}
#endif
