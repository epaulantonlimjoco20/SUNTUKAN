using System;
using UnityEngine;

namespace Suntukan
{
    public enum RoundPhase { IntroRound, IntroReady, IntroFight, Fighting, Ending, Complete }
    public sealed class FighterAI
    {
        readonly Difficulty difficulty;
        float decisionAt, defendUntil;
        int approach;
        FighterController previous;
        public FighterAI(Difficulty difficulty) { this.difficulty = difficulty; }
        public FighterCommand Think(FighterController self, FighterController enemy, float now)
        {
            if(previous!=self){previous=self;decisionAt=now;defendUntil=0;approach=0;}
            var cmd = new FighterCommand();
            float distance = Mathf.Abs(self.transform.position.x - enemy.transform.position.x);
            if (now >= decisionAt)
            {
                float pace = difficulty == Difficulty.Easy ? .7f : difficulty == Difficulty.Normal ? .32f : .14f;
                decisionAt = now + pace + UnityEngine.Random.Range(0, pace * .5f);
                approach = distance > 1.55f ? 1 : UnityEngine.Random.value < .2f ? -1 : 0;
                if (enemy.StrikePending && UnityEngine.Random.value < (difficulty == Difficulty.Hard ? .75f : .3f)) defendUntil = now + .25f;
                if (distance < 2.6f && now >= defendUntil)
                {
                    float r = UnityEngine.Random.value;
                    cmd.light = r < .34f; cmd.heavy = r >= .34f && r < .55f;
                    cmd.kick = r >= .55f && r < .78f; cmd.grab = r >= .78f && r < .9f && distance < 1.3f;
                    cmd.special = r >= .9f && self.meter >= 50; cmd.ultimate = self.meter >= 100;
                    cmd.crouch = difficulty == Difficulty.Hard && r < .2f;
                    cmd.assist = r > .82f; cmd.tag = self.health < self.data.maxHealth * .3f;
                }
                if (distance > 2.9f && UnityEngine.Random.value < .1f) cmd.jump = true;
            }
            cmd.move = approach * (enemy.transform.position.x > self.transform.position.x ? 1 : -1);
            cmd.block = now < defendUntil; return cmd;
        }
    }

    public sealed class MatchDirector : MonoBehaviour
    {
        public FighterController[] fighters { get; private set; } = new FighterController[2];
        public TeamState[] teams { get; private set; } = new TeamState[2];
        public StageRuntime stage { get; private set; }
        public MatchSettings settings { get; private set; }
        public MatchMode mode { get; private set; }
        public int[] wins { get; private set; } = new int[2];
        public int roundNumber { get; private set; } = 1;
        public float timeLeft { get; private set; }
        public RoundPhase phase { get; private set; }
        public string Banner { get; private set; }
        public string LastReason { get; private set; }
        public int LastRoundWinner { get; private set; } = -1;
        public int MatchWinner { get; private set; } = -1;
        public Action<int> OnMatchComplete;
        public FighterData specialFighter { get; private set; }
        public float specialUntil { get; private set; }
        public string SpecialLabel { get; private set; }
        public float SimulationTime { get; private set; }
        public bool HitStopped => hitStop > 0;
        public bool IsFinalRound => CombatRules.IsFinalRound(wins[0],wins[1],settings.totalRounds);
        public float PhaseTimeRemaining => phaseClock;
        float phaseClock, accumulator, hitStop;
        readonly FighterCommand[] pending = new FighterCommand[2];
        readonly FighterCommand[] tagBuffer = new FighterCommand[2];
        FighterAI ai;
        InputRouter input;
        FightCamera cameraRig;
        VoiceMatchController voiceMatch;

        public void Initialize(FighterData left, FighterData right, StageData arena, MatchSettings chosen, MatchMode chosenMode, InputRouter router)
            => Initialize(new[] { left }, new[] { right }, arena, chosen, chosenMode, router);
        public void Initialize(FighterData[] left, FighterData[] right, StageData arena, MatchSettings chosen, MatchMode chosenMode, InputRouter router)
        {
            settings = chosen.Copy(); mode = chosenMode; input = router;
            foreach(var fighter in left)ArcadeAudio.PreloadFighter(fighter);
            foreach(var fighter in right)ArcadeAudio.PreloadFighter(fighter);
            var stageObj = new GameObject("Stage - " + arena.stageName); stageObj.transform.SetParent(transform);
            stage = stageObj.AddComponent<StageRuntime>(); stage.Initialize(arena, settings.environmentalKOs);
            var cam = Camera.main;
            if (cam == null) { var go = new GameObject("Fight Camera"); go.tag = "MainCamera"; cam = go.AddComponent<Camera>(); go.AddComponent<AudioListener>(); }
            cam.clearFlags=CameraClearFlags.SolidColor;cam.orthographic = true; cam.orthographicSize = 4.1f; cam.transform.position = new Vector3(0, -.2f, -10);
            cameraRig = cam.GetComponent<FightCamera>();if(cameraRig==null)cameraRig=cam.gameObject.AddComponent<FightCamera>();cameraRig.Initialize(this);
            for (int side = 0; side < 2; side++)
            {
                var data = side == 0 ? left : right;
                teams[side] = new TeamState { members = new FighterController[data.Length] };
                for (int n = 0; n < data.Length; n++)
                {
                    var obj = new GameObject("P" + (side + 1) + " - " + data[n].fighterName); obj.transform.SetParent(transform);
                    var f = obj.AddComponent<FighterController>(); f.Initialize(data[n], side, new Vector2(side == 0 ? -2.3f : 2.3f, stage.floor), stage.floor);
                    f.onHit = OnHit; f.onSpecial = OnSpecial;
                    int palette = 0;
                    if (side == 1) foreach (var opponent in left) if (opponent == data[n]) palette++;
                    for (int previous = 0; previous < n; previous++) if (data[previous] == data[n]) palette++;
                    f.SetPalette(palette); teams[side].members[n] = f;
                }
            }
            ai = new FighterAI(settings.difficulty);voiceMatch=gameObject.AddComponent<VoiceMatchController>();voiceMatch.Initialize(this);StartRound();
        }
        void StartRound()
        {
            stage.ResetRound(); foreach (var team in teams) team.Reset(stage.floor);
            RefreshActive(); timeLeft = settings.timerSeconds;
            phase = RoundPhase.IntroRound; phaseClock = .8f; Banner = IsFinalRound ? "FINAL ROUND" : "ROUND " + roundNumber;
            pending[0] = pending[1] = default;tagBuffer[0]=tagBuffer[1]=default;hitStop = 0;
            voiceMatch?.BeginRound();
        }
        void RefreshActive() { fighters[0] = teams[0].Active; fighters[1] = teams[1].Active; }
        public void Advance(float dt)
        {
            if (input != null)
            {
                Accumulate(ref pending[0], FighterCommand.From(input.Get(0)));
                if (mode == MatchMode.Local) Accumulate(ref pending[1], FighterCommand.From(input.Get(1)));
            }
            accumulator += Mathf.Min(dt, .15f);
            const float step = 1f / 60;
            while (accumulator >= step) { Tick(step); accumulator -= step; }
        }
        static void Accumulate(ref FighterCommand p, FighterCommand c)
        {
            p.move = c.move; p.block = c.block; p.crouch = c.crouch;
            p.jump |= c.jump; p.light |= c.light; p.heavy |= c.heavy; p.kick |= c.kick;
            p.grab |= c.grab; p.special |= c.special; p.ultimate |= c.ultimate;
            p.tag |= c.tag; p.assist |= c.assist; p.dash |= c.dash;p.taunt|=c.taunt;
        }
        static FighterCommand HeldOnly(FighterCommand c) => new FighterCommand { move = c.move, block = c.block, crouch = c.crouch };
        public void Tick(float dt)
        {
            if (phase == RoundPhase.Complete) return;
            SimulationTime += dt;
            if (hitStop > 0) { hitStop -= dt; return; }
            if (phase == RoundPhase.IntroRound || phase == RoundPhase.IntroReady || phase == RoundPhase.IntroFight)
            {
                if(phase==RoundPhase.IntroRound)Banner=(VoiceAudioManager.Instance?.IntroPlaying??false)?"":IsFinalRound?"FINAL ROUND":"ROUND "+roundNumber;
                if(!(VoiceAudioManager.Instance?.IntroPlaying??false))phaseClock -= dt;
                if (phaseClock <= 0)
                {
                    if (phase == RoundPhase.IntroRound) { phase = RoundPhase.IntroReady; Banner = "READY"; phaseClock = .65f; }
                    else if (phase == RoundPhase.IntroReady) { phase = RoundPhase.IntroFight; Banner = "FIGHT!"; phaseClock = .4f; }
                    else { phase = RoundPhase.Fighting; Banner = ""; }
                }
                foreach (var f in fighters) f.Tick(default, fighters[1 - f.slot], dt, false);
                if (phase == RoundPhase.IntroFight && settings.timerSeconds > 0) timeLeft -= dt;
                pending[0] = pending[1] = default; return;
            }
            if (phase == RoundPhase.Ending)
            {
                phaseClock -= dt;
                foreach (var f in fighters) f.Tick(default, fighters[1 - f.slot], dt, false);
                if(phaseClock<=0 && phaseClock>-4 && (VoiceAudioManager.Instance?.RoundSpeechPlaying??false))return;
                if (phaseClock <= 0)
                {
                    if (wins[0] >= settings.WinsNeeded || wins[1] >= settings.WinsNeeded)
                    {
                        MatchWinner = wins[0] > wins[1] ? 0 : 1; phase = RoundPhase.Complete;
                        for(int n=0;n<teams[MatchWinner].members.Length;n++)
                        {
                            var f=teams[MatchWinner].members[n];f.gameObject.SetActive(true);
                            f.transform.position=new Vector3(-1.3f+n*2.6f,stage.floor,0);if(!f.knockedOut)f.Celebrate();
                        }
                        voiceMatch?.CompleteMatch(MatchWinner);OnMatchComplete?.Invoke(MatchWinner);
                    }
                    else { roundNumber++; StartRound(); }
                }
                return;
            }
            var commands = new[] { pending[0], mode == MatchMode.Local ? pending[1] : ai.Think(fighters[1], fighters[0], SimulationTime) };
            pending[0] = HeldOnly(pending[0]); pending[1] = HeldOnly(pending[1]);
            for (int side = 0; side < 2; side++)
            {
                if (settings.tagTeam)
                {
                    if (commands[side].tag && teams[side].Tag()) stage.ShowEvent("TAG!  " + teams[side].Reserve.data.fighterName);
                    if (commands[side].assist && teams[side].Assist()) stage.ShowEvent("ASSIST!");
                }
                if(teams[side].Switching)
                {
                    var buffered=commands[side];buffered.tag=buffered.assist=false;
                    Accumulate(ref tagBuffer[side],buffered);
                }
                teams[side].Tick(dt, fighters[1-side]);
                if(!teams[side].Switching)
                {
                    var buffered=tagBuffer[side];Accumulate(ref buffered,commands[side]);commands[side]=buffered;tagBuffer[side]=default;
                }
            }
            RefreshActive();
            for (int side = 0; side < 2; side++) fighters[side].Tick(commands[side], fighters[1-side], dt, !teams[side].Switching);
            Separate();
            // Collect active strikes before damage so trades and double KOs are symmetric.
            bool a = fighters[0].CanHit(fighters[1]), b = fighters[1].CanHit(fighters[0]);
            var attackA = fighters[0].CurrentAttack; var attackB = fighters[1].CurrentAttack;
            if (a) fighters[0].ConfirmStrike(); if (b) fighters[1].ConfirmStrike();
            if (a) fighters[1].ReceiveHit(fighters[0], attackA); if (b) fighters[0].ReceiveHit(fighters[1], attackB);
            for (int side = 0; side < 2; side++)
            {
                var team = teams[side]; var enemy = teams[1-side];
                if (team.Assisting && team.Reserve.CanHit(enemy.Active)) { var spec = team.Reserve.CurrentAttack; team.Reserve.ConfirmStrike(); enemy.Active.ReceiveHit(team.Reserve, spec); }
                if (enemy.Assisting && team.Active.CanHit(enemy.Reserve)) { var spec = team.Active.CurrentAttack; team.Active.ConfirmStrike(); enemy.Reserve.ReceiveHit(team.Active, spec); }
                stage.Constrain(team.Active); if (team.Assisting) stage.Constrain(team.Reserve);
            }
            foreach (var projectile in GetComponentsInChildren<SpecialProjectile>()) projectile.Tick(dt);
            bool[] defeated = new bool[2];
            for (int side = 0; side < 2; side++)
            {
                var team = teams[side]; bool anyKO = false; foreach (var f in team.members) anyKO |= f.knockedOut;
                defeated[side] = team.Eliminated || (settings.teamRule == TeamRule.FirstKO && anyKO);
                if (!defeated[side] && team.Active.knockedOut && !team.Switching)
                {
                    if (team.Assisting) { team.CancelAssist(); }
                    team.Tag(true); stage.ShowEvent("PARTNER CONTINUES!");
                }
            }
            if (defeated[0] || defeated[1])
            {
                EndRound(defeated[0] && defeated[1] ? -1 : defeated[0] ? 1 : 0, fighters[0].fallen || fighters[1].fallen ? "RING OUT" : "K.O."); return;
            }
            if (settings.timerSeconds > 0)
            {
                timeLeft = Mathf.Max(0, timeLeft - dt);
                if (timeLeft <= 0)
                {
                    float h0 = teams[0].HealthFraction(), h1 = teams[1].HealthFraction();
                    EndRound(CombatRules.TimeoutWinner(h0,h1), "TIME UP");
                }
            }
        }
        void Separate()
        {
            var a = fighters[0]; var b = fighters[1]; if (!a.grounded || !b.grounded || a.knockedOut || b.knockedOut) return;
            float gap = b.transform.position.x - a.transform.position.x, overlap = 1.7f - Mathf.Abs(gap);
            if (overlap <= 0) return;
            float direction = gap >= 0 ? 1 : -1;
            a.transform.position += Vector3.left * direction * overlap * .5f; b.transform.position += Vector3.right * direction * overlap * .5f;
        }
        void OnSpecial(FighterController fighter)
        {
            specialFighter = fighter.data; specialUntil = Time.unscaledTime + .8f;
            SpecialLabel = fighter.CurrentAttack.kind == AttackKind.Ultimate ? "ULTIMATE: " + fighter.data.ultimateName : fighter.data.specialName;
            cameraRig?.Impact(.8f, true);
        }
        void OnHit(FighterController attacker, FighterController target, AttackSpec attack, bool guarded)
        {
            if (!guarded) stage.ReactToHit(target, attack, fighters);
            float strength = guarded ? .2f : attack.kind == AttackKind.Ultimate ? 1 : attack.damage >= 12 ? .7f : .3f;
            cameraRig?.Impact(strength); hitStop = Mathf.Max(hitStop, guarded ? .025f : attack.damage >= 12 ? .065f : .025f);
        }
        public void EndRound(int winner, string reason)
        {
            if (phase != RoundPhase.Fighting) return;
            LastRoundWinner = winner; LastReason = reason;
            foreach (var projectile in GetComponentsInChildren<SpecialProjectile>()) Destroy(projectile.gameObject);
            foreach (var t in teams) { if (t.Assisting) { t.CancelAssist(); } }
            if (winner >= 0) wins[winner]++; else roundNumber--;
            Banner = winner < 0 ? "DRAW" : settings.tagTeam ? "TEAM " + (winner+1) + " WINS!" : fighters[winner].data.fighterName + " WINS!";
            stage.ShowEvent(reason); phase = RoundPhase.Ending; phaseClock = 2; voiceMatch?.EndRound(winner);
        }
    }
}
