#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Suntukan.Editor
{
    public static class ExamRuntimeVerification
    {
        static void Require(bool condition, string name, StreamWriter report)
        {
            if (!condition) throw new Exception("FAILED: " + name);
            report.WriteLine("PASS: " + name);
        }

        public static void Run()
        {
            if (!UnityEditor.EditorApplication.isPlaying) throw new Exception("Enter Play Mode before the exam runtime check.");
            Directory.CreateDirectory("Tools/Reports");
            using (var report = new StreamWriter("Tools/Reports/exam-runtime-check.txt", false))
            {
                var game = UnityEngine.Object.FindAnyObjectByType<SuntukanGame>();
                Require(game != null, "original SUNTUKAN scene is active", report);
                game.ReviewMatch(0,1,0);
                var plaza=game.ActiveExamMatch.stage;
                Require(plaza.HasManholes && plaza.data.artwork.texture.width>=1600,
                    "new sunset plaza is the active full-resolution fight map",report);
                Require(plaza.InsideManhole(plaza.ManholeCenter(true)) &&
                    plaza.InsideManhole(plaza.ManholeCenter(false)) && !plaza.InsideManhole(0) &&
                    !plaza.InsideManhole(plaza.data.leftBoundary) && !plaza.InsideManhole(plaza.data.rightBoundary),
                    "only the two painted openings are fall zones; center and outside ground remain safe",report);
                Require(game.ActiveExamMatch.GetComponentsInChildren<SpriteMask>().Length==2,
                    "both manholes have foreground rim masks for falling fighters",report);
                Require(UnityEngine.Object.FindAnyObjectByType<InputRouter>() == null &&
                    UnityEngine.Object.FindAnyObjectByType<MatchDirector>() == null,
                    "obsolete input and combat controllers are inactive", report);
                string[] heroNames = {"JOS\u00c9 RIZAL", "GABRIELA SILANG", "ANDR\u00c9S BONIFACIO", "LAPULAPU",
                    "TANDANG SORA", "ANTONIO LUNA", "GREGORIO DEL PILAR", "EMILIO AGUINALDO"};
                Require(game.EditorRoster.Length == 8, "active roster has eight heroes", report);
                for (int i = 0; i < heroNames.Length; i++)
                {
                    var hero = game.EditorRoster[i];
                    Require(hero.fighterName == heroNames[i] && hero.portrait != null &&
                        hero.idle?.Length == 4 && hero.walk?.Length == 4 &&
                        hero.punch?.Length == 4 && hero.hurt?.Length == 4 &&
                        hero.ko?.Length == 4 && hero.victoryFrames?.Length == 4,
                        "hero " + (i + 1) + " has matching name, portrait, and fight sprites", report);
                }
                for(int i=3;i<=6;i++)
                {
                    var hero=game.EditorRoster[i];
                    Require(hero.idle[0].texture!=hero.idle[3].texture &&
                        hero.walk[0].texture!=hero.walk[3].texture &&
                        hero.punch[0].texture!=hero.punch[2].texture,
                        hero.fighterName+" uses distinct restored movement and punch poses",report);
                }
                var selectionKeyboard = InputSystem.AddDevice<Keyboard>();
                try
                {
                    game.ReviewSetup(ScreenId.Characters, false);
                    selectionKeyboard.MakeCurrent();
                    InputSystem.QueueStateEvent(selectionKeyboard, new KeyboardState(Key.F));
                    InputSystem.Update();
                    selectionKeyboard.MakeCurrent();
                    game.EditorTickSelection();
                    Require(game.EditorSelectionCount(0) == 1 && game.EditorSelectionCount(1) == 0 &&
                        game.screen == ScreenId.Characters,
                        "F confirms only player one's selected hero", report);
                    InputSystem.QueueStateEvent(selectionKeyboard, new KeyboardState());
                    InputSystem.Update();
                    InputSystem.QueueStateEvent(selectionKeyboard, new KeyboardState(Key.G));
                    InputSystem.Update();
                    selectionKeyboard.MakeCurrent();
                    game.EditorTickSelection();
                    Require(game.EditorSelectionCount(0)==0 && game.EditorSelectionCount(1)==0,
                        "player one cancels only their own locked selection", report);
                    InputSystem.QueueStateEvent(selectionKeyboard, new KeyboardState());
                    InputSystem.Update();
                    InputSystem.QueueStateEvent(selectionKeyboard, new KeyboardState(Key.F));
                    InputSystem.Update();
                    selectionKeyboard.MakeCurrent();
                    game.EditorTickSelection();
                    Require(game.EditorSelectionCount(0)==1 && game.screen==ScreenId.Characters,
                        "player one can reconfirm after cancelling", report);
                    InputSystem.QueueStateEvent(selectionKeyboard, new KeyboardState());
                    InputSystem.Update();
                    InputSystem.QueueStateEvent(selectionKeyboard, new KeyboardState(Key.RightShift));
                    InputSystem.Update();
                    selectionKeyboard.MakeCurrent();
                    game.EditorTickSelection();
                    Require(game.EditorSelectionCount(1) == 1 && game.screen == ScreenId.VS,
                        "Right Shift confirms player two and opens the versus screen", report);
                }
                finally { InputSystem.RemoveDevice(selectionKeyboard); }
                Require(PaletteLibrary.Get(game.EditorRoster[0].idle[0], 1) != null &&
                    PaletteLibrary.Get(game.EditorRoster[0].victoryFrames[0], 1) != null,
                    "alternate costume reads imported fight and victory sprites", report);
                Require(PaletteLibrary.Get(game.EditorRoster[0].portrait, 1) != null,
                    "duplicate selection can tint an imported roster portrait", report);
                game.ReviewSetup(ScreenId.Characters, false);
                game.EditorSelectHero(0, 2);
                Require(game.screen == ScreenId.Characters, "player one locks without confirming player two", report);
                game.EditorSelectHero(1, 4);
                Require(game.screen == ScreenId.VS, "both confirmed selections open the current versus screen", report);
                game.EditorStartSelectedMatch();
                Require(game.screen == ScreenId.Fight &&
                    game.ActiveExamMatch.Hero(0).fighterName == heroNames[2] &&
                    game.ActiveExamMatch.Hero(1).fighterName == heroNames[4],
                    "selected heroes spawn in the original fight flow", report);
                for (int i = 0; i < heroNames.Length; i++)
                {
                    game.ReviewMatch(i, (i + 1) % heroNames.Length, 0);
                    Require(game.ActiveExamMatch.Hero(0).fighterName == heroNames[i],
                        "hero " + (i + 1) + " spawns with the correct identity", report);
                    var active=game.ActiveExamMatch;
                    Require(Mathf.Abs(active.EditorStrike(0,true)-ExamCombatRules.KnockbackStep)<.0001f,
                        "hero " + (i + 1) + " lands a straight punch", report);
                    Require(Mathf.Abs(active.EditorStrike(1,true)+ExamCombatRules.KnockbackStep)<.0001f,
                        "hero " + ((i + 1) % heroNames.Length + 1) + " counters from player two", report);
                    game.ReviewMatch(i,(i+1)%heroNames.Length,0);
                    active=game.ActiveExamMatch;
                    bool left=i%2==0;
                    Require(active.EditorPunchIntoManhole(0,left) && active.Winner==0,
                        "hero " + (i + 1) + " wins by the " + (left?"left":"right") + " manhole", report);
                }
                game.ReviewMatch(0, 5, 0);
                var match = game.ActiveExamMatch;
                Require(match != null && match.stage != null, "existing stage runs with new rules", report);
                var movementKeyboard = InputSystem.AddDevice<Keyboard>();
                try
                {
                    movementKeyboard.MakeCurrent();
                    var leftBefore = match.EditorPosition(0);
                    var rightBefore = match.EditorPosition(1);
                    InputSystem.QueueStateEvent(movementKeyboard, new KeyboardState(Key.D, Key.LeftArrow));
                    InputSystem.Update();
                    match.Advance(.05f);
                    Require(match.EditorPosition(0).x > leftBefore.x &&
                        match.EditorPosition(1).x < rightBefore.x &&
                        Mathf.Approximately(match.EditorPosition(0).y, leftBefore.y) &&
                        Mathf.Approximately(match.EditorPosition(1).y, rightBefore.y),
                        "both fighters move horizontally with separate keys", report);
                    InputSystem.QueueStateEvent(movementKeyboard, new KeyboardState(Key.W, Key.UpArrow, Key.Space));
                    InputSystem.Update();
                    match.Advance(.05f);
                    Require(Mathf.Approximately(match.EditorPosition(0).y, leftBefore.y) &&
                        Mathf.Approximately(match.EditorPosition(1).y, rightBefore.y),
                        "jump keys cannot move either fighter vertically", report);
                    InputSystem.QueueStateEvent(movementKeyboard,new KeyboardState(Key.A,Key.RightArrow));
                    InputSystem.Update();
                    float beforeLongStep=match.EditorPosition(0).x;
                    match.Advance(.2f);
                    Require(Mathf.Abs((match.EditorPosition(0).x-beforeLongStep)+.68f)<.001f,
                        "a 200 ms frame keeps full horizontal movement instead of slowing gameplay",report);
                    InputSystem.QueueStateEvent(movementKeyboard, new KeyboardState(Key.D, Key.RightArrow));
                    InputSystem.Update();
                    for(int frame=0;frame<15;frame++)match.Advance(.05f);
                    Require(Mathf.Abs(Camera.main.transform.position.x)<.05f,
                        "fight camera keeps both manholes visible while fighters move right", report);
                    InputSystem.QueueStateEvent(movementKeyboard, new KeyboardState(Key.A, Key.LeftArrow));
                    InputSystem.Update();
                    for(int frame=0;frame<15;frame++)match.Advance(.05f);
                    Require(Mathf.Abs(Camera.main.transform.position.x)<.05f,
                        "fight camera keeps both manholes visible while fighters move left", report);
                }
                finally { InputSystem.RemoveDevice(movementKeyboard); }
                Require(match.Hero(0).fighterName == "JOSÉ RIZAL" && match.Hero(1).fighterName == "ANTONIO LUNA",
                    "chosen historical heroes are spawned", report);
                Require(Mathf.Abs(match.EditorStrike(0, false)) < .0001f && match.Streak(0) == 0,
                    "out-of-range punch misses and resets streak", report);
                for (int hit = 1; hit <= 4; hit++)
                    Require(Mathf.Abs(match.EditorStrike(0, true) - ExamCombatRules.KnockbackStep) < .0001f &&
                        match.Streak(0) == hit && !match.Dizzy(1), "hit " + hit + " knocks back once without dizziness", report);
                Require(Mathf.Abs(match.EditorStrike(0, true) - ExamCombatRules.KnockbackStep) < .0001f && match.Dizzy(1),
                    "fifth hit knocks back once and causes dizziness", report);
                Require(match.HudStreak(0)==5,
                    "HUD displays all five markers when the fifth punch causes dizziness", report);
                Require(Mathf.Abs(match.EditorRepeatedHitDistance) < .0001f,
                    "same active punch cannot register a second hit", report);
                match.EditorElapseDizziness(1);
                Require(!match.Dizzy(1), "dizziness ends and the fighter regains control", report);
                for (int hit = 0; hit < 4; hit++) match.EditorStrike(0, true);
                Require(Mathf.Abs(match.EditorStrike(0, false)) < .0001f && match.Streak(0) == 0,
                    "miss after four hits resets the streak", report);
                Require(Mathf.Abs(match.EditorStrike(1, true) + ExamCombatRules.KnockbackStep) < .0001f,
                    "right-side fighter knocks the opponent left", report);
                Require(match.Winner < 0, "punches and dizziness do not end the match", report);
                Require(match.EditorPunchIntoManhole(0),
                    "a straight punch pushes player two into the right manhole", report);
                Require(match.Winner == 0, "right manhole fall awards victory to player one", report);
                Require(game.screen == ScreenId.Results, "result screen follows match victory", report);
                game.ReviewMatch(5, 0, 0);
                match = game.ActiveExamMatch;
                Require(match.EditorPunchIntoManhole(1),
                    "a straight punch pushes player one into the left manhole", report);
                Require(match.Winner == 1 && game.screen == ScreenId.Results,
                    "left manhole fall awards victory to player two", report);
                for(int loser=0;loser<2;loser++)
                for(int side=0;side<2;side++)
                {
                    bool left=side==0;
                    game.ReviewMatch(0,1,0);
                    match=game.ActiveExamMatch;
                    Require(match.EditorWalkIntoManhole(loser,left),
                        "player "+(loser+1)+" stays safe beside the "+(left?"left":"right")+
                        " manhole, then falls after walking into it",report);
                    game.ReviewMatch(0,1,0);
                    match=game.ActiveExamMatch;
                    Require(match.EditorInsideManholeFalls(loser,left),
                        "player "+(loser+1)+" falls immediately inside the "+(left?"left":"right")+
                        " manhole opening",report);
                }
                game.ReviewMatch(1, 6, 0);
                match = game.ActiveExamMatch;
                Require(match.EditorPunchIntoManhole(0,true) && match.Winner==0,
                    "player two may fall into the left manhole while player one wins", report);
                game.ReviewMatch(6, 1, 0);
                match = game.ActiveExamMatch;
                Require(match.EditorPunchIntoManhole(1,false) && match.Winner==1,
                    "player one may fall into the right manhole while player two wins", report);
                game.ReviewSetup(ScreenId.Characters, false);
                game.EditorSelectHero(0, 0);
                game.EditorSelectHero(1, 0);
                game.EditorStartSelectedMatch();
                Require(game.ActiveExamMatch.Hero(0).fighterName == heroNames[0] &&
                    game.ActiveExamMatch.Hero(1).fighterName == heroNames[0],
                    "both players may select the same hero", report);
                Require(game.ActiveExamMatch.EditorVisibleSprite(0) == game.ActiveExamMatch.EditorVisibleSprite(1) &&
                    game.ActiveExamMatch.EditorSpriteColor(1) == Color.white &&
                    game.ActiveExamMatch.EditorMarkerColor(0) != game.ActiveExamMatch.EditorMarkerColor(1),
                    "duplicate hero keeps approved art with distinct player markers", report);
                game.ReviewVictory(0);
                game.EditorResultAction(0);
                Require(game.screen==ScreenId.VS && game.ActiveExamMatch==null,
                    "rematch clears the completed match before the versus screen", report);
                game.EditorStartSelectedMatch();
                Require(game.screen==ScreenId.Fight && game.ActiveExamMatch.Streak(0)==0 &&
                    game.ActiveExamMatch.Streak(1)==0 && game.ActiveExamMatch.Winner<0,
                    "rematch starts with fresh fighters and hit counters", report);
                game.ReviewVictory(0);
                game.EditorResultAction(1);
                Require(game.screen==ScreenId.Characters && game.ActiveExamMatch==null &&
                    game.EditorSelectionCount(0)==0 && game.EditorSelectionCount(1)==0,
                    "victory menu returns to the existing character selector", report);
                game.ReviewVictory(0);
                game.EditorResultAction(2);
                Require(game.screen==ScreenId.Main && game.ActiveExamMatch==null,
                    "victory menu returns to the existing main menu", report);

                var simulatedPad = InputSystem.AddDevice<Gamepad>();
                bool removed = false;
                try
                {
                    var router = new MidtermInputRouter();
                    router.Claim(simulatedPad.deviceId, 0);
                    router.UpdatePairing();
                    Require(router.Players[0].GamepadId == simulatedPad.deviceId &&
                        router.Players[1].GamepadId != simulatedPad.deviceId,
                        "virtual controller belongs exclusively to player one", report);
                    router.Claim(simulatedPad.deviceId, 1);
                    router.UpdatePairing();
                    Require(router.Players[1].GamepadId == simulatedPad.deviceId &&
                        router.Players[0].GamepadId != simulatedPad.deviceId,
                        "virtual controller transfers to player two without overlap", report);
                    InputSystem.RemoveDevice(simulatedPad);
                    removed = true;
                    router.UpdatePairing();
                    Require(router.Players[0].GamepadId != simulatedPad.deviceId &&
                        router.Players[1].GamepadId != simulatedPad.deviceId,
                        "disconnect clears ownership of the removed controller", report);
                    if (Gamepad.all.Count == 0)
                    {
                        var reconnected = InputSystem.AddDevice<Gamepad>();
                        try
                        {
                            router.UpdatePairing();
                            Require(router.Players[1].GamepadId == reconnected.deviceId &&
                                router.Players[0].GamepadId != reconnected.deviceId,
                                "virtual reconnect restores the prior player slot", report);
                        }
                        finally { InputSystem.RemoveDevice(reconnected); }
                    }
                }
                finally { if (!removed) InputSystem.RemoveDevice(simulatedPad); }

                if (Gamepad.all.Count == 0)
                {
                    var first = InputSystem.AddDevice<Gamepad>();
                    var second = InputSystem.AddDevice<Gamepad>();
                    try
                    {
                        var router = new MidtermInputRouter();
                        router.Claim(first.deviceId, 0);
                        router.Claim(second.deviceId, 1);
                        InputSystem.RemoveDevice(first);
                        InputSystem.RemoveDevice(second);
                        router.UpdatePairing();
                        var firstReturn = InputSystem.AddDevice<Gamepad>();
                        var secondReturn = InputSystem.AddDevice<Gamepad>();
                        try
                        {
                            router.UpdatePairing();
                            Require(router.Players[0].GamepadId == firstReturn.deviceId &&
                                router.Players[1].GamepadId == secondReturn.deviceId,
                                "two disconnected controllers reclaim separate player slots", report);
                        }
                        finally { InputSystem.RemoveDevice(firstReturn); InputSystem.RemoveDevice(secondReturn); }
                    }
                    finally
                    {
                        if (InputSystem.GetDeviceById(first.deviceId) != null) InputSystem.RemoveDevice(first);
                        if (InputSystem.GetDeviceById(second.deviceId) != null) InputSystem.RemoveDevice(second);
                    }
                }

                var testKeyboard = InputSystem.AddDevice<Keyboard>();
                var testPad = InputSystem.AddDevice<Gamepad>();
                try
                {
                    var router = new MidtermInputRouter();
                    router.Claim(testPad.deviceId, 0);
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(Key.D, Key.LeftArrow, Key.F, Key.RightShift));
                    InputSystem.Update();
                    Require(router.Players[0].Move > .9f && router.Players[1].Move < -.9f &&
                        router.Players[0].Punch && router.Players[1].Punch,
                        "two keyboard players move and punch independently", report);
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState());
                    InputSystem.Update();
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(Key.F));
                    InputSystem.Update();
                    Require(router.Players[0].Punch && !router.Players[1].Punch,
                        "player one punch key does not trigger player two", report);
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState());
                    InputSystem.QueueStateEvent(testPad, new GamepadState());
                    InputSystem.Update();
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(Key.LeftArrow));
                    InputSystem.QueueStateEvent(testPad, new GamepadState { leftStick = Vector2.right }.WithButton(GamepadButton.South));
                    InputSystem.Update();
                    Require(router.Players[0].Move > .9f && router.Players[0].Punch &&
                        router.Players[1].Move < -.9f && !router.Players[1].Punch,
                        "gamepad player one and keyboard player two have isolated actions", report);
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(Key.D, Key.F));
                    InputSystem.Update();
                    Require(router.Players[0].Move > .9f && router.Players[0].Punch && !router.Players[0].UsingGamepad,
                        "player one switches from gamepad to keyboard during play", report);
                    router.Claim(testPad.deviceId, 1);
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState());
                    InputSystem.QueueStateEvent(testPad, new GamepadState { leftStick = Vector2.left });
                    InputSystem.Update();
                    InputSystem.QueueStateEvent(testPad, new GamepadState { leftStick = Vector2.left }.WithButton(GamepadButton.South));
                    InputSystem.Update();
                    Require(router.Players[1].Move < -.9f && router.Players[1].Punch &&
                        !router.Players[0].Punch,
                        "gamepad action is owned only by player two after transfer", report);
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(Key.RightArrow, Key.RightShift));
                    InputSystem.Update();
                    Require(router.Players[1].Move > .9f && router.Players[1].Punch && !router.Players[1].UsingGamepad,
                        "player two switches from gamepad to keyboard during play", report);
                    InputSystem.QueueStateEvent(testKeyboard, new KeyboardState(Key.Enter));
                    InputSystem.Update();
                    Require(InputRouter.MenuConfirm(),
                        "existing menus accept keyboard confirmation without the old input component", report);
                }
                finally
                {
                    InputSystem.RemoveDevice(testPad);
                    InputSystem.RemoveDevice(testKeyboard);
                }
            }
            Debug.Log("SUNTUKAN exam runtime checks passed. See Tools/Reports/exam-runtime-check.txt");
        }
    }
}
#endif
