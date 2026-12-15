#if UNITY_STANDALONE_WIN
using System;
using System.Collections;
using UnityEngine;

namespace Suntukan
{
    // Runs only when the packaged player receives -suntukan-exam-smoke.
    public sealed class ExamPlayerSmokeCheck : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Begin()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-suntukan-exam-smoke") >= 0)
                new GameObject("SUNTUKAN player smoke check").AddComponent<ExamPlayerSmokeCheck>();
        }

        IEnumerator Start()
        {
            yield return null;
            yield return null;
            int result = 0;
            try
            {
                var game = FindAnyObjectByType<SuntukanGame>();
                if (game == null || game.screen != ScreenId.Title) throw new Exception("Original title screen did not start");
                var stages = Resources.LoadAll<StageData>("Stages");
                if (stages.Length != 10) throw new Exception("Original ten stages are missing");
                var plaza=Resources.Load<StageData>("Stages/Stage01");
                if(plaza==null || plaza.artwork==null || !plaza.artwork.name.Contains("SunsetManholePlaza"))
                    throw new Exception("The new sunset manhole plaza is missing from the packaged game");
                var heroes = MidtermHeroCatalog.Create();
                if (heroes.Length != 8) throw new Exception("Historical roster is incomplete");
                foreach (var hero in heroes)
                    if (hero.Portrait == null || hero.Avatar == null || hero.Frames[0][0] == null || hero.Frames[2][2] == null)
                        throw new Exception("Missing approved art for " + hero.Id);
                Debug.Log("SUNTUKAN_EXAM_SMOKE_PASS: original title, sunset manhole plaza, ten stages, eight historical heroes and fight frames loaded.");
            }
            catch (Exception error)
            {
                result = 1;
                Debug.LogError("SUNTUKAN_EXAM_SMOKE_FAIL: " + error);
            }
            Application.Quit(result);
        }
    }
}
#endif
