using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Suntukan
{
    public enum ScreenId { Main, Roster, OptionsHub, Mode, Join, Characters, Settings, Stages, RandomReveal, VS, Fight, Pause, Results, Controls, Options, Opponent, QuitConfirm, Title }

    public sealed partial class SuntukanGame : MonoBehaviour
    {
        public const string SoundtrackResourcePath = "Music/KenTheme";
        const float SoundtrackMixGain = .25f;
        static SuntukanGame instance;
        public static bool CombatRunning => instance != null && instance.screen == ScreenId.Fight;
        public ScreenId screen { get; private set; } = ScreenId.Title;
        FighterData[] roster;
        MidtermHero[] historicalHeroes;
        StageData[] arenas;
        InputRouter input;
        MidtermInputRouter examInputs;
        internal MidtermInputRouter ExamInputs
        {
            get { if (examInputs == null) examInputs = new MidtermInputRouter(); return examInputs; }
        }
        MatchDirector match;
        ExamMatchDirector examMatch;
        public ExamMatchDirector ActiveExamMatch => examMatch;
        MatchSettings settings = new MatchSettings();
        MatchMode mode = MatchMode.SinglePlayer;
        int menuIndex, settingsRow, stageCursor, selectedStage, resolvedStage;
        int[] randomCandidates = Array.Empty<int>();
        int[] characterCursor = { 0, 1 };
        bool[] characterLocked = new bool[2];
        int[] joinIndex = new int[2];
        bool[] joinLocked = new bool[2];
        int joinRow, controlPlayer, controlRow;
        float transitionClock, randomTick, menuRepeat;
        float characterClock=15;
        string previousMenu = "Main";
        bool fullScreen;
        int resolutionIndex = 2;
        bool vsync;
        readonly Vector2Int[] resolutions = {new Vector2Int(1280,720),new Vector2Int(1600,900),new Vector2Int(1920,1080),new Vector2Int(2560,1440)};
        float volume;
        string toast = "";
        float toastUntil;
        Texture2D white;
        Texture2D mainMenuArt;
        Texture2D[] rosterSheets;
        int rosterIndex;
        RenderTexture pixelTarget;
        GUIStyle title, subtitle, body, small, button, centered, huge, hud;
        Font font;
        Font displayFont;
        readonly int[,] teamSelection = new int[2,2];
        readonly int[] pickCount = new int[2];
        readonly float[] characterRepeat = new float[2];
        bool rosterMoves;
        bool rosterSprites;
        public bool RosterUsesSprites=>rosterSprites;
        float resultsOpenedAt;
        int TeamSize => settings.tagTeam ? 2 : 1;
        Texture2D buttonRed, buttonDark;
        Texture2D[] menuIcons;
        int SettingsCount => settings.tagTeam ? 8 : 5;
        int ContinueRow => SettingsCount - 1;
        int ControlsCount => rebindActions.Length + 5;
        bool stylesReady;
        readonly ControlAction[] rebindActions = { ControlAction.Move, ControlAction.Move, ControlAction.Jump, ControlAction.Crouch, ControlAction.Light, ControlAction.Heavy, ControlAction.Kick, ControlAction.Special, ControlAction.Block, ControlAction.Grab, ControlAction.Tag, ControlAction.Assist, ControlAction.Ultimate, ControlAction.Dash, ControlAction.Pause, ControlAction.Confirm, ControlAction.Back, ControlAction.Taunt };
        readonly string[] rebindLabels = { "MOVE LEFT", "MOVE RIGHT", "JUMP", "CROUCH", "LIGHT", "HEAVY", "KICK", "SPECIAL", "BLOCK", "GRAB", "TAG (2V2)", "ASSIST (2V2)", "ULTIMATE", "DASH", "PAUSE", "CONFIRM", "BACK", "TAUNT" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            if (FindAnyObjectByType<SuntukanGame>() == null) new GameObject("SUNTUKAN Game").AddComponent<SuntukanGame>();
        }
        void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this; Application.runInBackground=true;
            var editorPreview = GameObject.Find("Editor Preview");
            if (editorPreview != null) editorPreview.SetActive(false);
            historicalHeroes = MidtermHeroCatalog.Create();
            roster = ExamRosterFactory.Create(historicalHeroes);
            arenas = Resources.LoadAll<StageData>("Stages").OrderBy(x => x.name).ToArray();
            var menuSprite = Resources.Load<Sprite>("UI/MainMenu");
            mainMenuArt = menuSprite != null ? menuSprite.texture : Resources.Load<Texture2D>("UI/MainMenu");
            rosterSheets = historicalHeroes.Select(x => x.Portrait).ToArray();
            if (mainMenuArt != null) mainMenuArt.filterMode = FilterMode.Point;
            buttonRed = Resources.Load<Texture2D>("UI/ButtonRed"); buttonDark = Resources.Load<Texture2D>("UI/ButtonDark");
            menuIcons = new[] { Resources.Load<Texture2D>("UI/IconPlay"), Resources.Load<Texture2D>("UI/IconRoster"), Resources.Load<Texture2D>("UI/IconOptions"), Resources.Load<Texture2D>("UI/IconOptions"), Resources.Load<Texture2D>("UI/IconExit") };
            gameObject.AddComponent<ArcadeAudio>(); Application.targetFrameRate = 60; Time.fixedDeltaTime = 1f / 60;
            examInputs = new MidtermInputRouter();
            fullScreen = PlayerPrefs.GetInt("SUNTUKAN_FULLSCREEN", 0) == 1;
            resolutionIndex = Mathf.Clamp(PlayerPrefs.GetInt("SUNTUKAN_RESOLUTION",2),0,3);
            ApplyDisplayMode();
            volume = PlayerPrefs.GetFloat("SUNTUKAN_VOLUME", .8f);
            rosterSprites=PlayerPrefs.GetInt("SUNTUKAN_ROSTER_SPRITES",0)==1;
            vsync = PlayerPrefs.GetInt("SUNTUKAN_VSYNC",0)==1; QualitySettings.vSyncCount=vsync?1:0;
            AudioListener.volume = volume;
            white = new Texture2D(1, 1, TextureFormat.RGBA32, false); white.SetPixel(0, 0, Color.white); white.Apply();
            var cam = Camera.main;
            if (cam == null) { var obj = new GameObject("Main Camera"); obj.tag = "MainCamera"; cam = obj.AddComponent<Camera>(); obj.AddComponent<AudioListener>(); obj.transform.position = new Vector3(0, 0, -10); }
            cam.clearFlags=CameraClearFlags.SolidColor;cam.orthographic = true; cam.orthographicSize = 4.5f; cam.backgroundColor = new Color(.015f, .02f, .045f);
            var soundtrack = Resources.Load<AudioClip>(SoundtrackResourcePath);
            if (soundtrack != null)
            {
                var musicObject = new GameObject("SUNTUKAN Music");
                musicObject.transform.SetParent(transform,false);
                var musicSource = musicObject.AddComponent<AudioSource>();
                musicSource.clip = soundtrack;
                musicSource.loop = true;
                musicSource.playOnAwake = false;
                musicSource.spatialBlend = 0;
                musicSource.volume = VoiceSettingsManager.Music * SoundtrackMixGain;
                musicObject.AddComponent<VoiceMusicVolume>().gain = SoundtrackMixGain;
                musicSource.Play();
            }
            else Debug.LogError("SUNTUKAN soundtrack asset is missing: "+SoundtrackResourcePath);
        }
        void OnDestroy() { if (white != null) Destroy(white); if (pixelTarget != null) { pixelTarget.Release(); Destroy(pixelTarget); } if (instance == this) instance = null; }
        void Update()
        {
            if (historicalHeroes == null) historicalHeroes = MidtermHeroCatalog.Create();
            if (roster == null) roster = ExamRosterFactory.Create(historicalHeroes);
            if (rosterSheets == null) rosterSheets = historicalHeroes.Select(x => x.Portrait).ToArray();
            if (arenas == null) arenas = Resources.LoadAll<StageData>("Stages").OrderBy(x => x.name).ToArray();
            ExamInputs.UpdatePairing();
            if(screen==ScreenId.Title){if(InputRouter.MenuConfirm() || Gamepad.all.Any(g=>g.startButton.wasPressedThisFrame))OpenMainFromTitle();return;}
            if (screen == ScreenId.Fight)
            {
                if ((Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) || Gamepad.all.Any(g=>g.startButton.wasPressedThisFrame)) { screen = ScreenId.Pause; menuIndex = 0; return; }
#if UNITY_EDITOR
                if(!reviewFrozen)examMatch?.Advance(Time.deltaTime);
#else
                examMatch?.Advance(Time.deltaTime);
#endif
                return;
            }
            if (screen == ScreenId.Pause) { if (InputRouter.MenuBack()) { screen = ScreenId.Fight; return; } NavigateVertical(4); if (InputRouter.MenuConfirm()) ActivatePause(menuIndex); return; }
            if (screen == ScreenId.RandomReveal)
            {
                transitionClock -= Time.deltaTime; randomTick -= Time.deltaTime;
                if (randomTick <= 0 && transitionClock > .65f) { selectedStage = randomCandidates[UnityEngine.Random.Range(0, randomCandidates.Length)]; randomTick = .08f; }
                if (transitionClock <= .65f) selectedStage = resolvedStage;
                if (transitionClock <= 0) { screen = ScreenId.VS; transitionClock = 2.0f; }
                return;
            }
            if (screen == ScreenId.VS)
            {
                transitionClock -= Time.deltaTime;
                if (InputRouter.MenuConfirm()) transitionClock = 0;
                if (transitionClock <= 0) StartFight();
                return;
            }
            if (screen == ScreenId.Main) UpdateMain();
            else if (screen == ScreenId.Roster) UpdateRoster();
            else if (screen == ScreenId.OptionsHub) UpdateOptionsHub();
            else if (screen == ScreenId.Mode) UpdateMode();
            else if (screen == ScreenId.Opponent) UpdateOpponent();
            else if (screen == ScreenId.QuitConfirm) { NavigateVertical(2); if (InputRouter.MenuBack()) screen = ScreenId.Main; else if (InputRouter.MenuConfirm()) { if (menuIndex == 0) Quit(); else { screen = ScreenId.Main; menuIndex = 4; } } }
            else if (screen == ScreenId.Join) UpdateJoin();
            else if (screen == ScreenId.Characters) UpdateCharacters();
            else if (screen == ScreenId.Settings) UpdateSettings();
            else if (screen == ScreenId.Stages) UpdateStages();
            else if (screen == ScreenId.Results) UpdateResults();
            else if (screen == ScreenId.Controls) UpdateExamControls();
            else if (screen == ScreenId.Options) UpdateOptions();
        }
        bool AllowedNavigate()
        {
            if (Time.unscaledTime < menuRepeat) return false;
            menuRepeat = Time.unscaledTime + .12f; return true;
        }
        void NavigateVertical(int count)
        {
            int previous=menuIndex;
            if (InputRouter.MenuUp() && AllowedNavigate()) menuIndex = (menuIndex + count - 1) % count;
            else if (InputRouter.MenuDown() && AllowedNavigate()) menuIndex = (menuIndex + 1) % count;
            if(previous!=menuIndex)ArcadeAudio.Play("move");
        }
        void UpdateMain()
        {
            NavigateVertical(5);
            if (InputRouter.MenuConfirm()) ActivateMain(menuIndex);
        }
        void UpdateRoster()
        {
            if (InputRouter.MenuBack()) { screen = ScreenId.Main; menuIndex = 1; return; }
            if (InputRouter.MenuConfirm()) rosterMoves = !rosterMoves;
            bool changeView=InputRouter.MenuUp() || InputRouter.MenuDown();
            foreach(var pad in Gamepad.all)changeView|=pad.buttonNorth.wasPressedThisFrame;
            if(changeView)SetRosterView(!rosterSprites);
            if (roster.Length == 0) return;
            if (InputRouter.MenuLeft() && AllowedNavigate()) SetRosterCharacter((rosterIndex + roster.Length - 1) % roster.Length);
            else if (InputRouter.MenuRight() && AllowedNavigate()) SetRosterCharacter((rosterIndex + 1) % roster.Length);
        }
        void SetRosterCharacter(int index)
        {
            if(roster==null||index<0||index>=roster.Length||rosterIndex==index)return;
            rosterIndex=index;
        }
        void SetRosterView(bool sprites)
        {
            if(rosterSprites==sprites)return;
            rosterSprites=sprites;PlayerPrefs.SetInt("SUNTUKAN_ROSTER_SPRITES",sprites?1:0);PlayerPrefs.Save();ArcadeAudio.Play("move");
        }
        void UpdateOptionsHub()
        {
            NavigateVertical(3);
            if (InputRouter.MenuBack()) { screen = ScreenId.Main; menuIndex = 2; return; }
            if (InputRouter.MenuConfirm()) ActivateOptionsHub(menuIndex);
        }
        void ActivateOptionsHub(int index)
        {
            if (index == 0) { previousMenu = "Hub"; screen = ScreenId.Controls; controlRow = 0; }
            else if (index == 1) { previousMenu = "Hub"; screen = ScreenId.Options; menuIndex = 0; }
            else { screen = ScreenId.Main; menuIndex = 2; }
        }
        void UpdateMode()
        {
            NavigateVertical(2);
            if((InputRouter.MenuLeft()||InputRouter.MenuRight()) && AllowedNavigate())menuIndex=InputRouter.MenuRight()?1:0;
            if(InputRouter.MenuBack()) {screen=ScreenId.Main;menuIndex=0;}
            else if(InputRouter.MenuConfirm()) ChooseMode(menuIndex==1);
        }
        void ChooseMode(bool local)
        {
            settings=new MatchSettings {tagTeam=false,totalRounds=1,timerSeconds=0,environmentalKOs=false};
            mode=local?MatchMode.Local:MatchMode.SinglePlayer;
            characterLocked[0]=characterLocked[1]=false;pickCount[0]=pickCount[1]=0;
            characterCursor[0]=0;characterCursor[1]=1;
            screen=ScreenId.Characters;ArcadeAudio.Play("confirm");
        }
        void UpdateOpponent()
        {
            NavigateVertical(2);
            if((InputRouter.MenuLeft()||InputRouter.MenuRight()) && AllowedNavigate())menuIndex=InputRouter.MenuRight()?1:0;
            if(InputRouter.MenuBack()) {screen=ScreenId.Mode;menuIndex=settings.tagTeam?1:0;}
            else if(InputRouter.MenuConfirm()) {mode=menuIndex==0?MatchMode.SinglePlayer:MatchMode.Local;EnterJoin();}
        }
        void EnterTraining()
        {
            mode = MatchMode.Training;
            settings = new MatchSettings { totalRounds = 1, timerSeconds = 0, difficulty = Difficulty.Easy, environmentalKOs = false };
            EnterJoin();
        }
        void EnterJoin()
        {
            screen = ScreenId.Join; joinRow = 0; joinIndex[0] = 0; joinIndex[1] = 0;
            joinLocked[0] = joinLocked[1] = false;
        }
        List<Gamepad> Pads() => Gamepad.all.ToList();
        int DeviceCount => 1 + Gamepad.all.Count;
        string DeviceLabel(int index) => index == 0 ? "TIPAHAN" : index - 1 < Gamepad.all.Count ? "KONTROLER " + index : "WALANG KONTROLER";
        void UpdateJoin()
        {
            int rows = mode == MatchMode.Local ? 3 : 2;
            if (InputRouter.MenuUp() && AllowedNavigate()) joinRow = (joinRow + rows - 1) % rows;
            if (InputRouter.MenuDown() && AllowedNavigate()) joinRow = (joinRow + 1) % rows;
            if (joinRow < (mode == MatchMode.Local ? 2 : 1) && !joinLocked[joinRow])
            {
                if (InputRouter.MenuLeft() && AllowedNavigate()) joinIndex[joinRow] = (joinIndex[joinRow] + DeviceCount - 1) % DeviceCount;
                if (InputRouter.MenuRight() && AllowedNavigate()) joinIndex[joinRow] = (joinIndex[joinRow] + 1) % DeviceCount;
            }
            if (InputRouter.MenuBack()) { screen = mode == MatchMode.Training ? ScreenId.Main : ScreenId.Mode; return; }
            if (InputRouter.MenuConfirm())
            {
                if (joinRow == rows - 1) CommitJoin();
                else joinLocked[joinRow] = !joinLocked[joinRow];
            }
        }
        void CommitJoin()
        {
            if (!joinLocked[0] || (mode == MatchMode.Local && !joinLocked[1])) { Toast("LOCK IN EACH PLAYER'S DEVICE FIRST"); return; }
            if (mode == MatchMode.Local && joinIndex[0] > 0 && joinIndex[0] == joinIndex[1]) { Toast("ONE CONTROLLER CANNOT CONTROL BOTH FIGHTERS"); return; }
            for (int i = 0; i < (mode == MatchMode.Local ? 2 : 1); i++)
            {
                Gamepad pad = joinIndex[i] > 0 && joinIndex[i] - 1 < Gamepad.all.Count ? Gamepad.all[joinIndex[i] - 1] : null;
                input.SetPlayer(i, joinIndex[i] == 0 ? DeviceChoice.Keyboard : DeviceChoice.Gamepad, pad);
            }
            characterLocked[0] = characterLocked[1] = false; pickCount[0] = pickCount[1] = 0;
            characterCursor[0] = 0; characterCursor[1] = 1;
            screen = ScreenId.Characters;characterClock=15;
        }
        void UpdateCharacters()
        {
            if(Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {screen=ScreenId.Mode;menuIndex=mode==MatchMode.Local?1:0;return;}
            int players=mode==MatchMode.Local?2:1;
            for(int side=0;side<players;side++)
            {
                var c=examInputs.Players[side];
                if(c.Back)
                {
                    if(pickCount[side]>0){pickCount[side]=0;characterLocked[side]=false;ArcadeAudio.Play("move");}
                    continue;
                }
                if(pickCount[side]>=TeamSize)continue;
                int delta=0;
                if(c.Move<-.6f)delta=-1;else if(c.Move>.6f)delta=1;
                else
                {
                    var keyboard=Keyboard.current;var pad=c.Pad;
                    bool up=keyboard!=null && (side==0?keyboard.wKey.wasPressedThisFrame:keyboard.upArrowKey.wasPressedThisFrame);
                    bool down=keyboard!=null && (side==0?keyboard.sKey.wasPressedThisFrame:keyboard.downArrowKey.wasPressedThisFrame);
                    if(pad!=null){up|=pad.dpad.up.wasPressedThisFrame;down|=pad.dpad.down.wasPressedThisFrame;}
                    if(up)delta=-4;else if(down)delta=4;
                }
                if(delta!=0 && Time.unscaledTime>=characterRepeat[side]) {characterCursor[side]=(characterCursor[side]+delta+roster.Length)%roster.Length;characterRepeat[side]=Time.unscaledTime+.16f;ArcadeAudio.Play("move");}
                if(c.Punch) PickChampion(side,characterCursor[side]);
            }
        }
        void PickChampion(int side,int champion)
        {
            if(pickCount[side]>=TeamSize)return;
            teamSelection[side,pickCount[side]++]=champion;characterCursor[side]=champion;ArcadeAudio.Play("confirm");
            if(mode!=MatchMode.Local) {for(int i=0;i<TeamSize;i++)teamSelection[1,i]=UnityEngine.Random.Range(0,roster.Length);pickCount[1]=TeamSize;characterCursor[1]=teamSelection[1,0];}
            if(pickCount[0]>=TeamSize && pickCount[1]>=TeamSize)
            {
                resolvedStage=selectedStage=0;
                screen=ScreenId.VS;transitionClock=2f;
                characterLocked[0]=characterLocked[1]=true;
            }
        }
        int SelectionPalette(int side,int champion)
        {
            int palette=0, member=Mathf.Min(pickCount[side],TeamSize-1);
            if(side==1)for(int i=0;i<pickCount[0];i++)if(teamSelection[0,i]==champion)palette++;
            for(int i=0;i<member;i++)if(teamSelection[side,i]==champion)palette++;
            return palette;
        }
        void Preview(Rect r,int index,int palette,bool mirrored=false) { DrawFighter(r,roster[index],palette,true,mirrored); }
        void UpdateSettings()
        {
            if(InputRouter.MenuUp() && AllowedNavigate())settingsRow=(settingsRow+SettingsCount-1)%SettingsCount;
            if(InputRouter.MenuDown() && AllowedNavigate())settingsRow=(settingsRow+1)%SettingsCount;
            int d=InputRouter.MenuLeft()?-1:InputRouter.MenuRight()?1:0;
            if(d!=0 && AllowedNavigate())AdjustSetting(settingsRow,d);
            if(InputRouter.MenuBack()){pickCount[0]=pickCount[1]=0;characterClock=15;screen=ScreenId.Characters;}
            else if(InputRouter.MenuConfirm()){if(settingsRow==ContinueRow){screen=ScreenId.Stages;stageCursor=0;}else AdjustSetting(settingsRow,1);}
        }
        void AdjustSetting(int row, int delta)
        {
            if (row == 0 && mode != MatchMode.Training) { int[] values = { 1, 3, 5, 7 }; int i = Array.IndexOf(values, settings.totalRounds); settings.totalRounds = values[(i + delta + 4) % 4]; }
            else if (row == 1) { int[] values = { 30, 60, 90, 0 }; int i = Array.IndexOf(values, settings.timerSeconds); settings.timerSeconds = values[(i + delta + 4) % 4]; }
            else if (row == 2 && mode != MatchMode.Local) settings.difficulty = (Difficulty)(((int)settings.difficulty + delta + 3) % 3);
            else if (row == 3) settings.environmentalKOs = !settings.environmentalKOs;
            else if (settings.tagTeam && row == 4) settings.teamRule = settings.teamRule == TeamRule.LastTeamStanding ? TeamRule.FirstKO : TeamRule.LastTeamStanding;
            else if (settings.tagTeam && (row == 5 || row == 6)) { int side = row - 5; int first = teamSelection[side,0]; teamSelection[side,0] = teamSelection[side,1]; teamSelection[side,1] = first; characterCursor[side] = teamSelection[side,0]; }
        }
        void UpdateStages()
        {
            if(InputRouter.MenuBack()){screen=ScreenId.Characters;pickCount[0]=pickCount[1]=0;return;}
            int tile=stageCursor==10?0:stageCursor+1,next=tile;
            if(InputRouter.MenuLeft() && AllowedNavigate())next=(tile+10)%11;
            else if(InputRouter.MenuRight() && AllowedNavigate())next=(tile+1)%11;
            else if((InputRouter.MenuUp()||InputRouter.MenuDown()) && AllowedNavigate())next=tile<6?Mathf.Min(tile+6,10):tile-6;
            if(next!=tile){stageCursor=next==0?10:next-1;ArcadeAudio.Play("move");}
            if(InputRouter.MenuConfirm())PickStage(stageCursor);
        }
        void PickStage(int index)
        {
            if (index == 10)
            {
                randomChosen = true;
                var candidates = Enumerable.Range(0, arenas.Length).Where(i => arenas[i].Playable).ToArray();
                if (candidates.Length == 0) { Toast("WALANG MAAARING PAGLABANAN"); return; }
                randomCandidates = candidates;
                resolvedStage = candidates[UnityEngine.Random.Range(0, candidates.Length)];
                selectedStage = resolvedStage; transitionClock = 1.9f; randomTick = 0; screen = ScreenId.RandomReveal;
            }
            else if (index < arenas.Length && arenas[index].Playable)
            {
                randomChosen = false;
                resolvedStage = selectedStage = index; screen = ScreenId.VS; transitionClock = 2f;
            }
        }
        void StartFight()
        {
            DestroyMatch();
            var obj = new GameObject("Active Match");
            examMatch = obj.AddComponent<ExamMatchDirector>();
            int a=teamSelection[0,0],b=teamSelection[1,0];
            examMatch.Initialize(roster[a],roster[b],historicalHeroes[a],historicalHeroes[b],arenas[resolvedStage],mode==MatchMode.SinglePlayer,examInputs);
            examMatch.OnMatchComplete = _ => { screen = ScreenId.Results; menuIndex = 0; resultsOpenedAt=Time.unscaledTime; };
            if (Camera.main != null) Camera.main.targetTexture = null;
            screen = ScreenId.Fight;
        }
        void UpdateResults()
        {
            if(Time.unscaledTime-resultsOpenedAt<1.2f)return;
            NavigateVertical(3);
            if (InputRouter.MenuConfirm()) ActivateResult(menuIndex);
            if (InputRouter.MenuBack()) ActivateResult(2);
        }
        void DestroyMatch() { voices?.StopAll(); if (Camera.main != null) Camera.main.targetTexture = null; if (match != null) Destroy(match.gameObject); match = null; if(examMatch != null) Destroy(examMatch.gameObject); examMatch=null; }
        void UpdateControls()
        {
            if(InputRouter.MenuBack()){screen=previousMenu=="Pause"?ScreenId.Pause:ScreenId.Main;menuIndex=2;return;}
            // The active exam control page is informational; old rebind
            // controls have no initialized InputRouter in this game flow.
            if(input==null){if(InputRouter.MenuConfirm())UpdateExamControlsFromButton();return;}
            if(InputRouter.MenuUp() && AllowedNavigate())controlRow=(controlRow+ControlsCount-1)%ControlsCount;
            if(InputRouter.MenuDown() && AllowedNavigate())controlRow=(controlRow+1)%ControlsCount;
            bool change=(InputRouter.MenuLeft()||InputRouter.MenuRight()) && AllowedNavigate();
            if(change && controlRow==0)controlPlayer=1-controlPlayer;
            else if(change && controlRow==1)ToggleControlDevice();
            if(InputRouter.MenuConfirm())ActivateControl(controlRow);
        }
        void ActivateControl(int row)
        {
            var c=input.Get(controlPlayer);
            if(row==0)controlPlayer=1-controlPlayer;
            else if(row==1)ToggleControlDevice();
            else if(row==rebindActions.Length+2){c.ResetDefaults();Toast("DEFAULT CONTROLS RESTORED");}
            else if(row==rebindActions.Length+3){c.Save();Toast("CONTROL SETTINGS SAVED");}
            else if(row==rebindActions.Length+4){screen=previousMenu=="Pause"?ScreenId.Pause:ScreenId.Main;menuIndex=2;}
            else {int i=row-2;Toast("PRESS NEW INPUT / ESC TO CANCEL");input.BeginRebind(controlPlayer,rebindActions[i],i==1,()=>{string conflict=c.ConflictWarning(input.Get(1-controlPlayer));Toast(string.IsNullOrEmpty(conflict)?"BINDING SAVED":conflict);});}
        }
        void ToggleControlDevice()
        {
            var player = input.Get(controlPlayer);
            if (player.choice == DeviceChoice.Keyboard)
            {
                var used = input.Get(1 - controlPlayer)?.gamepad;
                var pad = Gamepad.all.FirstOrDefault(g => g != used);
                input.SetPlayer(controlPlayer, DeviceChoice.Gamepad, pad);
                if (pad == null) Toast("CONTROLLER REFERENCE / CONNECT A PAD TO REMAP");
            }
            else input.SetPlayer(controlPlayer, DeviceChoice.Keyboard);
        }
        void UpdateOptions()
        {
            NavigateVertical(7);
            if (InputRouter.MenuBack()) { screen = previousMenu == "Pause" ? ScreenId.Pause : ScreenId.Main; menuIndex = 0; return; }
            bool adjust = InputRouter.MenuLeft() || InputRouter.MenuRight();
            if ((adjust && AllowedNavigate()) || InputRouter.MenuConfirm())
                AdjustOption(menuIndex,InputRouter.MenuLeft()?-1:1);
        }
        void ApplyDisplayMode()
        {
            if (fullScreen)
            {
                var display = Display.main;
                int width = display != null && display.systemWidth > 0 ? display.systemWidth : Screen.currentResolution.width;
                int height = display != null && display.systemHeight > 0 ? display.systemHeight : Screen.currentResolution.height;
                Screen.SetResolution(width, height, FullScreenMode.FullScreenWindow);
            }
            else
            {
                var window = resolutions[resolutionIndex];
                Screen.SetResolution(window.x, window.y, FullScreenMode.Windowed);
            }
        }
        void AdjustOption(int row,int delta)
        {
            if(row==0){fullScreen=!fullScreen;ApplyDisplayMode();PlayerPrefs.SetInt("SUNTUKAN_FULLSCREEN",fullScreen?1:0);}
            else if(row==1){resolutionIndex=(resolutionIndex+delta+4)%4;if(!fullScreen)ApplyDisplayMode();PlayerPrefs.SetInt("SUNTUKAN_RESOLUTION",resolutionIndex);}
            else if(row==2){volume=Mathf.Clamp01(Mathf.Round((volume+delta*.1f)*10)/10);AudioListener.volume=volume;PlayerPrefs.SetFloat("SUNTUKAN_VOLUME",volume);}
            else if(row==3){vsync=!vsync;QualitySettings.vSyncCount=vsync?1:0;PlayerPrefs.SetInt("SUNTUKAN_VSYNC",vsync?1:0);}
            else if(row==4)VoiceSettingsManager.Music+=delta*.1f;
            else if(row==5)VoiceSettingsManager.Effects+=delta*.1f;
            else if(row==6){screen=previousMenu=="Pause"?ScreenId.Pause:ScreenId.Main;menuIndex=3;}
            else if(row==7)VoiceSettingsManager.Subtitles=!VoiceSettingsManager.Subtitles;
            else if(row==8)VoiceSettingsManager.AllowSkip=!VoiceSettingsManager.AllowSkip;
            else{screen=previousMenu=="Pause"?ScreenId.Pause:ScreenId.Main;menuIndex=3;}
            PlayerPrefs.Save();
        }
        void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        void Toast(string message) { toast = message; toastUntil = Time.unscaledTime + 2.5f; }
        void PrepareStyles()
        {
            if (stylesReady && font!=null && displayFont!=null) return;
            font = Resources.Load<Font>("UI/Fonts/NotoSans-Regular") ?? Font.CreateDynamicFontFromOSFont("Arial", 26);
            displayFont = Resources.Load<Font>("UI/Fonts/NotoSerif-Bold") ?? font;
            title = MakeStyle(68, new Color(1f,.83f,.45f), TextAnchor.MiddleLeft, true);
            subtitle = MakeStyle(31, Color.white, TextAnchor.MiddleLeft, true);
            body = MakeStyle(22, Color.white, TextAnchor.MiddleLeft);
            small = MakeStyle(18, new Color(.78f,.82f,.93f), TextAnchor.MiddleLeft);
            centered = MakeStyle(21, Color.white, TextAnchor.MiddleCenter, true);
            huge = MakeStyle(64, Color.white, TextAnchor.MiddleCenter, true);
            hud = MakeStyle(24, Color.white, TextAnchor.MiddleCenter, true);
            button = new GUIStyle(GUI.skin.label) { font = displayFont, fontSize = 25, alignment = TextAnchor.MiddleLeft, padding = new RectOffset(22, 10, 3, 3) };
            button.normal.textColor = Color.white; button.hover.textColor = Color.white; button.active.textColor = Color.white;
            stylesReady = true;
        }
        GUIStyle MakeStyle(int size, Color color, TextAnchor alignment, bool bold = false)
        {
            var style = new GUIStyle(GUI.skin.label) { font = bold ? displayFont : font, fontSize = size, alignment = alignment, fontStyle = FontStyle.Normal, wordWrap = true };
            style.normal.textColor = color; return style;
        }
        void Fill(Rect rect, Color color) { GUI.color = color; GUI.DrawTexture(rect, white); GUI.color = Color.white; }
        void Border(Rect rect, Color color, float width = 3)
        {
            Fill(new Rect(rect.x, rect.y, rect.width, width), color); Fill(new Rect(rect.x, rect.yMax - width, rect.width, width), color);
            Fill(new Rect(rect.x, rect.y, width, rect.height), color); Fill(new Rect(rect.xMax - width, rect.y, width, rect.height), color);
        }
        void Label(Rect rect, string value, GUIStyle style)
        {
            ReadableText.Draw(rect,value,style);
        }
        void Art(Rect rect, Sprite sprite, float alpha = 1)
        {
            if (sprite == null || sprite.texture == null) { Fill(rect, new Color(.08f,.1f,.18f)); return; }
            Color prior = GUI.color; GUI.color = new Color(1,1,1,alpha);
            GUI.DrawTexture(rect, sprite.texture, ScaleMode.ScaleAndCrop);
            GUI.color = prior;
        }
        void SheetPortrait(Rect rect,int fighterIndex) { Art(rect,roster[fighterIndex].portrait); }
        bool ArcadeButton(Rect rect, string label, bool selected, Color accent)
        {
            if(screen==ScreenId.Controls || screen==ScreenId.Options || screen==ScreenId.OptionsHub || screen==ScreenId.Pause || screen==ScreenId.QuitConfirm)
                return FlowAction(rect,label,selected,accent);
            float pulse = .64f + .36f * Mathf.Sin(Time.unscaledTime * 6f);
            Fill(rect, selected ? new Color(accent.r * .33f, accent.g * .33f, accent.b * .33f, .98f) : new Color(.055f,.07f,.12f,.96f));
            Border(rect, selected ? Color.Lerp(accent, Color.white, pulse * .25f) : new Color(.2f,.23f,.31f), selected ? 4 : 2);
            Fill(new Rect(rect.x + 2, rect.y + 2, selected ? 8 : 3, rect.height - 4), selected ? accent : new Color(.27f,.31f,.4f));
            if (buttonDark != null) GUI.DrawTexture(rect, selected ? buttonRed : buttonDark, ScaleMode.StretchToFill);
            Label(new Rect(rect.x + 24, rect.y + 3, rect.width - 76, rect.height - 6), label, button);
            bool clicked = GUI.Button(rect, GUIContent.none, GUIStyle.none); if (clicked) ArcadeAudio.Play("confirm"); return clicked;
        }
        void Header(string overline,string headline)
        {
            MenuText(new Rect(40,13,750,30),overline,19,true,new Color(1,.93f,.79f));
            MenuText(new Rect(40,45,1200,78),headline,58,true);
            Fill(new Rect(40,121,1200,2),MenuRust);
        }
        void Footer(string detail="PALASO O A / D: LUMIPAT     PANGUMPIRMA: PUMILI     PINDUTANG PAMBALIK")
        {
            MenuText(new Rect(40,687,1200,24),detail,17,false,new Color(1,.95f,.83f));
        }
        void OnGUI()
        {
            float uiScale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 1280 * uiScale) / 2, (Screen.height - 720 * uiScale) / 2), Quaternion.identity, new Vector3(uiScale, uiScale, 1));
            PrepareStyles();
            if (screen == ScreenId.Fight || screen == ScreenId.Pause || screen == ScreenId.Results)
            {
                DrawExamCombatHUD();
                if (screen == ScreenId.Pause) DrawPause();
                if (screen == ScreenId.Results) DrawResults();
            }
            else
            {
                if(screen!=ScreenId.Main)DrawMenuBackdrop();
                Matrix4x4 pageMatrix=GUI.matrix;

                if (roster == null || roster.Length == 0 || arenas == null || arenas.Length == 0) DrawMissing();
                else if (screen == ScreenId.Title) DrawTitle();
                else if (screen == ScreenId.Main) DrawMain();
                else if (screen == ScreenId.Roster) DrawRoster();
                else if (screen == ScreenId.OptionsHub) DrawOptionsHub();
                else if (screen == ScreenId.Mode) DrawMode();
                else if (screen == ScreenId.Opponent) DrawOpponent();
                else if (screen == ScreenId.QuitConfirm) DrawExamQuit();
                else if (screen == ScreenId.Join) DrawJoin();
                else if (screen == ScreenId.Characters) DrawCharacters();
                else if (screen == ScreenId.Settings) DrawSettings();
                else if (screen == ScreenId.Stages) DrawStages();
                else if (screen == ScreenId.RandomReveal) DrawRandom();
                else if (screen == ScreenId.VS) DrawVS();
                else if (screen == ScreenId.Controls) DrawControls();
                else if (screen == ScreenId.Options) DrawOptions();
                GUI.matrix=pageMatrix;
            }
            if (Time.unscaledTime < toastUntil)
            {
                Fill(new Rect(230, 630, 820, 48), new Color(.58f,.09f,.1f,.95f));
                Label(new Rect(242,635,796,38), toast, centered);
            }
            GUI.matrix = Matrix4x4.identity;
        }
        void DrawMissing()
        {
            Header("KULANG ANG LARAWAN", "SUNTUKAN");
            Label(new Rect(90,200,1100,200), "Hindi pa handa ang mga larawan ng laro.", subtitle);
        }
        void DrawMain() { MainMenuView.Draw(menuIndex,true,ActivateMain); }
        void ActivateMain(int index)
        {
            ArcadeAudio.Play("confirm");
            if(index==0) {screen=ScreenId.Mode;menuIndex=0;}
            else if(index==1) {screen=ScreenId.Roster;rosterIndex=Mathf.Clamp(rosterIndex,0,roster.Length-1);rosterMoves=false;}
            else if(index==2) {previousMenu="Main";screen=ScreenId.Controls;controlRow=0;}
            else if(index==3) {previousMenu="Main";screen=ScreenId.Options;menuIndex=0;}
            else {screen=ScreenId.QuitConfirm;menuIndex=1;}
        }
        void DrawOptionsHub()
        {
            Header("SUNTUKAN / OPTIONS", "OPTIONS");
            string[] entries = { "CONTROLS", "DISPLAY & SOUND", "BACK TO MAIN MENU" };
            for (int i = 0; i < entries.Length; i++)
                if (ArcadeButton(new Rect(255, 237 + i * 105, 770, 77), entries[i], menuIndex == i, new Color(1, .12f, .15f))) { menuIndex = i; ActivateOptionsHub(i); }
            Footer("ARROWS / D-PAD: MOVE     PANGUMPIRMA / A / CROSS: SELECT     ESC / B / CIRCLE: BACK");
        }
        void DrawPause()
        {
            Fill(new Rect(0,0,1280,720),new Color(.004f,.007f,.02f,.68f));
            CombatText(new Rect(290,154,700,95),"NAKAHINTO",huge);
            string[] items={"MAGPATULOY","MGA KONTROL","MGA PAGPIPILIAN","PANGUNAHING MENU"};
            for(int i=0;i<4;i++) if(ArcadeButton(new Rect(390,265+i*83,500,67),items[i],menuIndex==i,new Color(1,.45f,.15f))) {menuIndex=i;ActivatePause(i);}
            Footer();
        }
        void ActivatePause(int i)
        {
            if(i==0) screen=ScreenId.Fight;
            else if(i==1){previousMenu="Pause";screen=ScreenId.Controls;controlRow=0;}
            else if(i==2){previousMenu="Pause";screen=ScreenId.Options;menuIndex=0;}
            else {DestroyMatch();screen=ScreenId.Main;menuIndex=0;}
        }
        void ActivateResult(int i)
        {
            DestroyMatch();
            if(i==0){screen=ScreenId.VS;transitionClock=1.7f;}
            else if(i==1){screen=ScreenId.Characters;characterClock=15;pickCount[0]=pickCount[1]=0;characterLocked[0]=characterLocked[1]=false;characterCursor[0]=teamSelection[0,0];characterCursor[1]=teamSelection[1,0];}
            else{DestroyMatch();screen=ScreenId.Main;menuIndex=0;}
        }
        void DrawControls()
        {
            DrawCodePageFrame();
            Header("SUNTUKAN / MGA KONTROL","MGA KONTROL");
            MenuText(new Rect(56,135,1168,32),"ISANG GALAW. ISANG SUNTOK. ITULAK ANG KALABAN SA GILID NG LARANGAN.",17,false,MenuInk);
            Color red=new Color(.94f,.29f,.18f), blue=new Color(.37f,.68f,.92f), gold=new Color(1,.78f,.43f);
            DrawControlCard(new Rect(56,180,566,190),"01","MANLALARO 1",red,
                new[]{"A","D","F"},new[]{"KALIWA","KANAN","SUNTOK"});
            DrawControlCard(new Rect(658,180,566,190),"02","MANLALARO 2",blue,
                new[]{"←","→","⇧"},new[]{"KALIWA","KANAN","SUNTOK"});
            MenuText(new Rect(1029,350,145,17),"KANANG PANG-ANGAT",11,true,MenuInk,TextAnchor.MiddleCenter);

            Rect pad=new Rect(56,389,1168,104);
            Fill(pad,new Color(.015f,.019f,.027f,.91f));Border(pad,new Color(.63f,.49f,.32f,.8f),2);
            Fill(new Rect(pad.x, pad.y,7,pad.height),gold);
            MenuText(new Rect(80,404,252,33),"KONTROLER",27,true,gold);
            MenuText(new Rect(340,400,435,34),"TUKOD O PALASO  /  KUMILOS",19,true,MenuInk);
            MenuText(new Rect(784,400,420,34),"PINDUTAN SA IBABA  /  SUNTOK",19,true,MenuInk);
            Fill(new Rect(340,441,850,1),new Color(1,.76f,.45f,.26f));
            MenuText(new Rect(340,448,845,30),"KALIWANG BALIKAT: MANLALARO 1     KANANG BALIKAT: MANLALARO 2",16,false,MenuInk);

            Rect rule=new Rect(56,511,1168,90);
            Fill(rule,new Color(.015f,.019f,.027f,.91f));Border(rule,new Color(.63f,.49f,.32f,.8f),2);
            Fill(new Rect(rule.x,rule.y,7,rule.height),gold);
            MenuText(new Rect(80,525,251,32),"TUNTUNIN SA LABAN",23,true,gold);
            MenuText(new Rect(340,518,860,29),"LIMANG MAGKAKASUNOD NA TAMA  /  HILO",21,true,MenuInk);
            MenuText(new Rect(340,555,860,28),"ANG MAHULOG SA GILID NG LARANGAN AY TALO",20,false,MenuInk);
            if(ArcadeButton(new Rect(442,622,396,50),"BUMALIK",true,MenuRust))UpdateExamControlsFromButton();
            CodePageFooter("MAAARING MAGPALIT NG KONTROL SA GITNA NG LABAN");
        }
        void DrawControlCard(Rect rect,string number,string heading,Color accent,string[] keys,string[] actions)
        {
            Fill(rect,new Color(.015f,.019f,.027f,.92f));Border(rect,new Color(.65f,.52f,.35f,.82f),2);
            Fill(new Rect(rect.x,rect.y,8,rect.height),accent);
            MenuText(new Rect(rect.x+26,rect.y+13,58,38),number,30,true,accent);
            MenuText(new Rect(rect.x+91,rect.y+15,442,36),heading,27,true,MenuInk);
            Fill(new Rect(rect.x+26,rect.y+60,515,1),new Color(1,.76f,.45f,.28f));
            float[] keyX={rect.x+31,rect.x+201,rect.x+371};
            for(int i=0;i<3;i++)
            {
                Rect key=new Rect(keyX[i],rect.y+78,145,57);
                Fill(key,new Color(.09f,.075f,.065f,.97f));Border(key,accent,2);
                MenuText(key,keys[i],26,true,MenuInk,TextAnchor.MiddleCenter);
                MenuText(new Rect(key.x-4,key.yMax+8,153,26),actions[i],16,true,MenuInk,TextAnchor.MiddleCenter);
            }
        }
        void DrawOptions()
        {
            if(resolutions!=null && resolutions.Length>0){DrawApprovedOptions();return;}
            Header("SUNTUKAN / MGA PAGPIPILIAN", "MGA PAGPIPILIAN");
            var r=resolutions[resolutionIndex];
            string[] entries={"BUONG TABING / "+(fullScreen?"BUKAS":"SARADO"),"LAKI NG TABING / "+r.x+" X "+r.y,
                "LAKAS NG TUNOG / "+Mathf.RoundToInt(volume*100)+"%","PAGTUTUGMA NG LARAWAN / "+(vsync?"BUKAS":"SARADO"),
                "MUSIKA / "+Mathf.RoundToInt(VoiceSettingsManager.Music*100)+"%","TUNOG NG LABAN / "+Mathf.RoundToInt(VoiceSettingsManager.Effects*100)+"%","BUMALIK"};
            for(int i=0;i<entries.Length;i++)
            {
                var rect=new Rect(178,155+i*71,920,59);
                if(ArcadeButton(rect,entries[i],menuIndex==i,Color.red)){menuIndex=i;AdjustOption(i,1);}
            }
            Footer();
        }
        bool randomChosen;
    }
}
