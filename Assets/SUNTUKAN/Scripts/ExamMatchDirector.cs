using System;
using UnityEngine;

namespace Suntukan
{
    public static class ExamCombatRules
    {
        public const float KnockbackStep = .58f;
        public const float Reach = 2.65f;
        public static bool CanHit(float attackerX, float targetX, int facing)
        {
            float delta = targetX - attackerX;
            return delta * facing > 0 && Mathf.Abs(delta) <= Reach;
        }
        public static float StepTarget(float targetX, float attackerX)
            => targetX + Mathf.Sign(targetX - attackerX) * KnockbackStep;
        public static bool OffPlatform(float x, float leftFall, float rightFall)
            => x <= leftFall || x >= rightFall;
    }

    // Simple exam rules inside the existing SUNTUKAN match and stage flow.
    public sealed class ExamMatchDirector : MonoBehaviour
    {
        sealed class Combatant
        {
            public FighterData data;
            public MidtermHero hero;
            public Transform root;
            public SpriteRenderer renderer;
            public SpriteRenderer playerMarker;
            public SpriteRenderer[] stars;
            public Sprite[] victory;
            public MidtermStreak streak = new MidtermStreak();
            public float fifthHitAt = -100f;
            public float x, timer, animationTime, fallDistance, fallElapsed, fallStartX, fallTargetX;
            public int facing, frame;
            public bool attackResolved;
            public MidtermFighterState state;
            public void Set(MidtermFighterState next, float duration = 0)
            { state = next; timer = duration; animationTime = 0; frame = 0; }
        }

        public const float KnockbackStepDistance = ExamCombatRules.KnockbackStep;
        public const float PunchReach = ExamCombatRules.Reach;
        public const float DizzinessDuration = 1.15f;
        const float MoveSpeed = 3.4f, Startup = .12f, Active = .10f, Recovery = .22f;
        const float FighterVisualScale = 2.65f;
        const float MinimumSpacing = 2.28f;
        const float FallDuration = 1.1f;
        readonly Combatant[] combatants = new Combatant[2];
        static Sprite playerMarkerSprite;
        static Sprite manholeMaskSprite;
        MidtermInputRouter controls;
        bool computerOpponent;
        float aiCooldown;
        Camera fightCamera;
        float cameraVelocity, cameraZoomVelocity;
        float leftFall, rightFall, floor;
        public StageRuntime stage { get; private set; }
        public int Winner { get; private set; } = -1;
        public Action<int> OnMatchComplete;
        public FighterData Hero(int slot) => combatants[slot]?.data;
        public int Streak(int slot) => combatants[slot]?.streak.Count ?? 0;
        public int HudStreak(int slot) => combatants[slot] != null &&
            Time.unscaledTime - combatants[slot].fifthHitAt < .52f ? 5 : Streak(slot);
        public bool Dizzy(int slot) => combatants[slot] != null && combatants[slot].state == MidtermFighterState.Dizzy;
        public bool Falling(int slot) => combatants[slot] != null && combatants[slot].state == MidtermFighterState.Falling;

#if UNITY_EDITOR
        public Vector3 EditorPosition(int slot) => combatants[slot].root.position;
        public Sprite EditorVisibleSprite(int slot) => combatants[slot].renderer.sprite;
        public Color EditorSpriteColor(int slot) => combatants[slot].renderer.color;
        public Color EditorMarkerColor(int slot) => combatants[slot].playerMarker.color;
        public float EditorRepeatedHitDistance { get; private set; }
        public float EditorStrike(int attackerSlot, bool inRange)
        {
            if (attackerSlot < 0 || attackerSlot > 1 || Winner >= 0) throw new InvalidOperationException("Invalid test fighter");
            var attacker = combatants[attackerSlot];
            var target = combatants[1 - attackerSlot];
            attacker.x = attackerSlot == 0 ? -1f : 1f;
            target.x = attacker.x + (attackerSlot == 0 ? 1f : -1f) * (inRange ? MinimumSpacing : 3.2f);
            attacker.root.position = new Vector3(attacker.x, floor, 0);
            target.root.position = new Vector3(target.x, floor, 0);
            attacker.Set(MidtermFighterState.Idle);
            target.Set(MidtermFighterState.Idle);
            Tick(attacker, target, 0, true, 0);
            Tick(attacker, target, 0, false, Startup + .001f);
            float before = target.x;
            ResolveHits();
            float afterFirstHit = target.x;
            ResolveHits();
            EditorRepeatedHitDistance = target.x - afterFirstHit;
            Tick(attacker, target, 0, false, Active + .001f);
            Tick(attacker, target, 0, false, Recovery + .001f);
            return target.x - before;
        }

        public void EditorElapseDizziness(int slot)
        {
            var fighter = combatants[slot];
            Tick(fighter, combatants[1 - slot], 0, false, DizzinessDuration + .01f);
        }

        public void EditorSimulateManholeFall(int loser)
        {
            if (loser < 0 || loser > 1 || Winner >= 0) return;
            Receive(combatants[loser], loser == 0 ? leftFall - .1f : rightFall + .1f, false);
            for (int i = 0; i < 24 && Winner < 0; i++) Advance(.05f);
        }

        public void EditorPreviewManholeFall(int loser,float progress)
        {
            var c=combatants[Mathf.Clamp(loser,0,1)];
            c.Set(MidtermFighterState.Falling,FallDuration);
            c.fallStartX=c.x=c.fallTargetX=stage.ManholeCenter(loser==0);
            c.fallElapsed=Mathf.Clamp01(progress)*FallDuration;
            c.fallDistance=FallDepth(progress);
            c.root.position=new Vector3(c.x,floor-c.fallDistance,0);
            if(fightCamera!=null)
            {
                fightCamera.transform.position=new Vector3(0,0,-10);
                fightCamera.orthographicSize=5.55f;
            }
            UpdateVisual(c,0);
        }

        public bool EditorPunchIntoManhole(int attackerSlot,bool? intoLeft=null)
        {
            var attacker = combatants[attackerSlot];
            var target = combatants[1 - attackerSlot];
            bool left=intoLeft ?? attackerSlot==1;
            target.x = left ? leftFall + .25f : rightFall - .25f;
            attacker.x = target.x + (left ? MinimumSpacing : -MinimumSpacing);
            attacker.root.position = new Vector3(attacker.x, floor, 0);
            target.root.position = new Vector3(target.x, floor, 0);
            attacker.Set(MidtermFighterState.Idle);
            target.Set(MidtermFighterState.Idle);
            Tick(attacker, target, 0, true, 0);
            Tick(attacker, target, 0, false, Startup + .001f);
            ResolveHits();
            bool falling = target.state == MidtermFighterState.Falling && Winner < 0;
            for (int i = 0; i < 24 && Winner < 0; i++) Advance(.05f);
            return falling;
        }

        public bool EditorWalkIntoManhole(int loser,bool left)
        {
            var c=combatants[loser];
            var opponent=combatants[1-loser];
            c.x=left?leftFall+.1f:rightFall-.1f;
            opponent.x=c.x+(left?1f:-1f)*(MinimumSpacing+.2f);
            c.root.position=new Vector3(c.x,floor,0);
            opponent.root.position=new Vector3(opponent.x,floor,0);
            c.Set(MidtermFighterState.Idle);
            opponent.Set(MidtermFighterState.Idle);
            Tick(c,opponent,0,false,.05f);
            bool safeInside=c.state!=MidtermFighterState.Falling;
            Tick(c,opponent,left?-1f:1f,false,.05f);
            bool fellAfterCrossing=c.state==MidtermFighterState.Falling;
            for(int i=0;i<24 && Winner<0;i++)Advance(.05f);
            return safeInside && fellAfterCrossing && Winner==1-loser;
        }

        public bool EditorInsideManholeFalls(int loser,bool left)
        {
            var c=combatants[loser];
            var opponent=combatants[1-loser];
            c.x=stage.ManholeCenter(left);
            opponent.x=0;
            c.root.position=new Vector3(c.x,floor,0);
            opponent.root.position=new Vector3(opponent.x,floor,0);
            c.Set(MidtermFighterState.Idle);
            opponent.Set(MidtermFighterState.Idle);
            Tick(c,opponent,0,false,.05f);
            bool fellImmediately=c.state==MidtermFighterState.Falling;
            for(int i=0;i<24 && Winner<0;i++)Advance(.05f);
            return fellImmediately && Winner==1-loser;
        }
#endif

        public void Initialize(FighterData left, FighterData right, MidtermHero leftHero, MidtermHero rightHero,
            StageData arena, bool ai, MidtermInputRouter playerControls)
        {
            computerOpponent = ai;
            var stageObject = new GameObject("Stage - " + arena.stageName);
            stageObject.transform.SetParent(transform);
            stage = stageObject.AddComponent<StageRuntime>();
            stage.Initialize(arena, false); // Preserve the selected map artwork; disable old K.O. hazards.
            // The original game soundtrack already loops globally. Avoid layering stage music over it.
            var stageMusic = stageObject.GetComponent<AudioSource>();
            if (stageMusic != null) { stageMusic.Stop(); stageMusic.enabled = false; }
            floor = stage.floor;
            leftFall = arena.leftBoundary;
            rightFall = arena.rightBoundary;
            if (stage.HasManholes)
            {
                leftFall = stage.ManholeCenter(true)+stage.ManholeRadius;
                rightFall = stage.ManholeCenter(false)-stage.ManholeRadius;
                CreateManholeMask(true);
                CreateManholeMask(false);
            }
            fightCamera = Camera.main;
            if (fightCamera != null)
            {
                fightCamera.orthographic = true; fightCamera.orthographicSize = 5.55f;
                fightCamera.allowMSAA = false;
                fightCamera.transform.position = new Vector3(0, 0, -10);
                fightCamera.backgroundColor = new Color(.255f,.455f,.91f);
            }
            combatants[0] = CreateCombatant(left, leftHero, 0, -1.8f);
            combatants[1] = CreateCombatant(right, rightHero, 1, 1.8f);
            controls = playerControls;
        }

        void CreateManholeMask(bool left)
        {
            // Hide only falling fighters below the curved foreground rim. The source art is untouched.
            const float width=5f, height=7f;
            if(manholeMaskSprite==null)
            {
                var texture=new Texture2D(256,256,TextureFormat.RGBA32,false){filterMode=FilterMode.Bilinear};
                for(int y=0;y<256;y++)for(int x=0;x<256;x++)
                {
                    float dx=((x+.5f)/256f-.5f)*width/stage.ManholeRadius;
                    float rim=-.02f-.55f*Mathf.Sqrt(Mathf.Max(0,1-dx*dx));
                    float worldY=(y+.5f)/256f*height-height+.2f;
                    texture.SetPixel(x,y,worldY<=rim?Color.white:Color.clear);
                }
                texture.Apply();
                manholeMaskSprite=Sprite.Create(texture,new Rect(0,0,256,256),new Vector2(.5f,1),256f);
            }
            var obj=new GameObject(left?"Labi ng kaliwang imburnal":"Labi ng kanang imburnal");
            obj.transform.SetParent(transform);
            obj.transform.position=new Vector3(stage.ManholeCenter(left),floor+.2f,0);
            obj.transform.localScale=new Vector3(width,height,1);
            var mask=obj.AddComponent<SpriteMask>();mask.sprite=manholeMaskSprite;
            mask.isCustomRangeActive=true;mask.backSortingOrder=9;mask.frontSortingOrder=11;
        }

        Combatant CreateCombatant(FighterData data, MidtermHero hero, int slot, float x)
        {
            var root = new GameObject("Manlalaro " + (slot + 1) + " - " + data.fighterName).transform;
            root.SetParent(transform); root.position = new Vector3(x, floor, 0);
            var art = new GameObject("Anyo").transform;
            art.SetParent(root); art.localPosition = Vector3.zero;
            art.localScale = new Vector3(FighterVisualScale,FighterVisualScale,1);
            var renderer = art.gameObject.AddComponent<SpriteRenderer>();
            renderer.sortingOrder = 10; renderer.sprite = data.idle[0];
            var markerObject=new GameObject("Tanda ng manlalaro").transform;
            markerObject.SetParent(root);markerObject.localPosition=new Vector3(0,4.75f,0);
            markerObject.localScale=Vector3.one*.32f;
            var marker=markerObject.gameObject.AddComponent<SpriteRenderer>();
            marker.sprite=CreatePlayerMarker();marker.sortingOrder=9;
            marker.color=slot==0?new Color(1f,.26f,.18f,.88f):new Color(.23f,.69f,1f,.88f);
            var c = new Combatant { data = data, hero = hero, root = root, renderer = renderer,
                x = x, facing = slot == 0 ? 1 : -1, state = MidtermFighterState.Idle,
                victory = data.victoryFrames, playerMarker=marker, stars = new SpriteRenderer[3] };
            Sprite star = CreateStar();
            for (int i = 0; i < 3; i++)
            {
                var child = new GameObject("Hilo " + (i + 1)).transform;
                child.SetParent(root); child.localScale = Vector3.one * .35f;
                c.stars[i] = child.gameObject.AddComponent<SpriteRenderer>();
                c.stars[i].sprite = star; c.stars[i].sortingOrder = 12;
                c.stars[i].enabled = false;
            }
            return c;
        }
        static Sprite CreateStar()
        {
            var texture = new Texture2D(25,25,TextureFormat.RGBA32,false) { filterMode = FilterMode.Point };
            for (int y = 0; y < 25; y++) for (int x = 0; x < 25; x++)
            {
                int dx = Mathf.Abs(x-12), dy = Mathf.Abs(y-12);
                texture.SetPixel(x,y,dx+dy<=7 || dx<=1 && dy<=12 || dy<=1 && dx<=12 ?
                    new Color(1f,.85f,.22f,1f) : Color.clear);
            }
            texture.Apply();
            return Sprite.Create(texture,new Rect(0,0,25,25),new Vector2(.5f,.5f),25f);
        }
        static Sprite CreatePlayerMarker()
        {
            if(playerMarkerSprite!=null)return playerMarkerSprite;
            var texture=new Texture2D(15,15,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
            for(int y=0;y<15;y++)for(int x=0;x<15;x++)
                texture.SetPixel(x,y,Mathf.Abs(x-7)+Mathf.Abs(y-7)<=6?Color.white:Color.clear);
            texture.Apply();
            playerMarkerSprite=Sprite.Create(texture,new Rect(0,0,15,15),new Vector2(.5f,.5f),15f);
            return playerMarkerSprite;
        }
        public void Advance(float deltaTime)
        {
            if (Winner >= 0 || combatants[0] == null || combatants[1] == null) return;
            if (controls == null) controls = FindAnyObjectByType<SuntukanGame>()?.ExamInputs;
            if (controls == null) return;
            controls.UpdatePairing();
            // Read each player's actions once per rendered frame. Advance the
            // full elapsed time in small steps so low frame rates do not slow
            // movement, punches, dizziness, or the manhole fall.
            float move0=controls.Players[0].Move;
            float move1=computerOpponent?0:controls.Players[1].Move;
            bool press0=controls.Players[0].Punch;
            bool press1=!computerOpponent && controls.Players[1].Punch;
            float remaining=Mathf.Min(Mathf.Max(0,deltaTime),.25f);
            bool firstStep=true;
            while(remaining>0 && Winner<0)
            {
                float dt=Mathf.Min(.05f,remaining);
                remaining-=dt;
                bool falling=combatants[0].state==MidtermFighterState.Falling || combatants[1].state==MidtermFighterState.Falling;
                for (int i = 0; i < 2; i++)
                {
                    float move=i==0?move0:move1;
                    bool punch=firstStep && (i==0?press0:press1);
                    if (i == 1 && computerOpponent)
                    {
                        float delta = combatants[0].x - combatants[1].x;
                        move = Mathf.Abs(delta) > 1.45f ? Mathf.Sign(delta) : 0;
                        aiCooldown -= dt;
                        punch = Mathf.Abs(delta) < PunchReach && aiCooldown <= 0;
                        if (punch) aiCooldown = .58f;
                    }
                    Tick(combatants[i],combatants[1-i],falling?0:move,falling?false:punch,dt);
                }
                ResolveHits();
                foreach (var c in combatants) UpdateVisual(c,dt);
                UpdateCamera(dt);
                firstStep=false;
            }
        }
        void UpdateCamera(float dt)
        {
            if(fightCamera==null)return;
            float midpoint=(combatants[0].x+combatants[1].x)*.5f;
            float spread=Mathf.Abs(combatants[0].x-combatants[1].x);
            bool official=stage.HasManholes || stage.data.artwork!=null && stage.data.artwork.name.Contains("OpenEdgeStage");
            float targetX=official ? 0 : Mathf.Clamp(midpoint*.35f,-.8f,.8f);
            float targetSize=official ? 5.55f : Mathf.Clamp(5.55f+Mathf.Max(0,spread-4f)*.035f,5.55f,5.85f);
            var position=fightCamera.transform.position;
            float x=Mathf.SmoothDamp(position.x,targetX,ref cameraVelocity,.28f,Mathf.Infinity,dt);
            float size=Mathf.SmoothDamp(fightCamera.orthographicSize,targetSize,ref cameraZoomVelocity,.34f,Mathf.Infinity,dt);
            fightCamera.transform.position=new Vector3(x,0,-10);
            fightCamera.orthographicSize=size;
        }
        static float FallDepth(float progress)
        {
            if(progress<=.82f)return Mathf.SmoothStep(0,1.25f,progress/.82f);
            return Mathf.SmoothStep(1.25f,4f,(progress-.82f)/.18f);
        }
        void Tick(Combatant c, Combatant opponent, float movement, bool punch, float dt)
        {
            if (c.state == MidtermFighterState.Falling)
            {
                c.fallElapsed=Mathf.Min(FallDuration,c.fallElapsed+dt);
                float progress=c.fallElapsed/FallDuration;
                c.fallDistance=FallDepth(progress);
                c.x=Mathf.Lerp(c.fallStartX,c.fallTargetX,Mathf.SmoothStep(0,1,Mathf.Clamp01(progress*3f)));
                c.root.position = new Vector3(c.x,floor-c.fallDistance,0);
                c.timer=FallDuration-c.fallElapsed;
                if (c.timer <= 0 && Winner < 0)
                {
                    Winner = 1 - Array.IndexOf(combatants,c);
                    combatants[Winner].Set(MidtermFighterState.Victory);
                    ArcadeAudio.Play("victory"); OnMatchComplete?.Invoke(Winner);
                }
                return;
            }
            if (c.state == MidtermFighterState.Victory || opponent.state==MidtermFighterState.Falling) return;
            c.facing = opponent.x >= c.x ? 1 : -1;
            c.animationTime += dt; c.frame = Mathf.FloorToInt(c.animationTime*9f)%4;
            if (c.state == MidtermFighterState.Idle || c.state == MidtermFighterState.Walk)
            {
                float next = Mathf.Clamp(c.x+movement*MoveSpeed*dt,stage.data.leftBoundary,stage.data.rightBoundary);
                if (Mathf.Abs(next-opponent.x)>=MinimumSpacing || Mathf.Abs(next-opponent.x)>Mathf.Abs(c.x-opponent.x))
                    c.x = next;
                c.root.position = new Vector3(c.x,floor,0);
                if(stage.InsideManhole(c.x))
                {
                    BeginFall(c,c.x);
                    return;
                }
                c.state = Mathf.Abs(movement)>.12f ? MidtermFighterState.Walk : MidtermFighterState.Idle;
                if (punch) { c.attackResolved=false; c.Set(MidtermFighterState.PunchStartup,Startup); ArcadeAudio.Play("punch_swing"); }
                return;
            }
            c.timer -= dt;
            if (c.state == MidtermFighterState.PunchStartup && c.timer<=0) c.Set(MidtermFighterState.PunchActive,Active);
            else if (c.state == MidtermFighterState.PunchActive && c.timer<=0)
            {
                if (!c.attackResolved) c.streak.Resolve(false);
                c.Set(MidtermFighterState.PunchRecovery,Recovery);
            }
            else if ((c.state == MidtermFighterState.PunchRecovery || c.state == MidtermFighterState.Hurt ||
                c.state == MidtermFighterState.Dizzy) && c.timer<=0) c.Set(MidtermFighterState.Idle);
        }
        bool CanHit(Combatant attacker, Combatant target)
        {
            return attacker.state==MidtermFighterState.PunchActive && !attacker.attackResolved &&
                target.state!=MidtermFighterState.Falling && target.state!=MidtermFighterState.Victory &&
                ExamCombatRules.CanHit(attacker.x,target.x,attacker.facing);
        }
        void ResolveHits()
        {
            Combatant one=combatants[0], two=combatants[1];
            bool hitOne=CanHit(one,two), hitTwo=CanHit(two,one);
            if (!hitOne && !hitTwo) return;
            float oneX=one.x,twoX=two.x;
            bool dizzyTwo=hitOne && one.streak.Resolve(true);
            bool dizzyOne=hitTwo && two.streak.Resolve(true);
            if(dizzyTwo)one.fifthHitAt=Time.unscaledTime;
            if(dizzyOne)two.fifthHitAt=Time.unscaledTime;
            if (hitOne) { one.attackResolved=true; two.streak.Reset(); }
            if (hitTwo) { two.attackResolved=true; one.streak.Reset(); }
            if (hitOne) Receive(two,ExamCombatRules.StepTarget(twoX,oneX),dizzyTwo);
            if (hitTwo) Receive(one,ExamCombatRules.StepTarget(oneX,twoX),dizzyOne);
        }
        void Receive(Combatant target,float destination,bool fifth)
        {
            target.x=destination;target.root.position=new Vector3(destination,floor,0);
            ArcadeAudio.Play("punch_hit");
            if (stage.InsideManhole(destination))
                BeginFall(target,destination);
            else if (fifth) {target.Set(MidtermFighterState.Dizzy,DizzinessDuration); ArcadeAudio.Play("dizzy");}
            else target.Set(MidtermFighterState.Hurt,.20f);
        }
        void BeginFall(Combatant target,float crossingX)
        {
            target.x=crossingX;
            target.root.position=new Vector3(crossingX,floor,0);
            target.Set(MidtermFighterState.Falling,FallDuration);
            target.fallDistance=target.fallElapsed=0;
            target.fallStartX=crossingX;
            target.fallTargetX=stage.ManholeCenter(crossingX<0);
            target.streak.Reset();
            ArcadeAudio.Play("fall");
        }
        void UpdateVisual(Combatant c,float dt)
        {
            Sprite[] frames = c.state==MidtermFighterState.Walk?c.data.walk:
                c.state==MidtermFighterState.PunchStartup || c.state==MidtermFighterState.PunchActive ||
                c.state==MidtermFighterState.PunchRecovery?c.data.punch:
                c.state==MidtermFighterState.Hurt || c.state==MidtermFighterState.Dizzy?c.data.hurt:
                c.state==MidtermFighterState.Falling?c.data.ko:
                c.state==MidtermFighterState.Victory?c.victory:c.data.idle;
            int frame=c.frame;
            if (c.state==MidtermFighterState.PunchStartup) frame=1;
            else if (c.state==MidtermFighterState.PunchActive) frame=2;
            else if (c.state==MidtermFighterState.PunchRecovery) frame=3;
            float fallProgress=c.state==MidtermFighterState.Falling?c.fallElapsed/FallDuration:0;
            if(c.state==MidtermFighterState.Falling) frame=Mathf.Min(3,Mathf.FloorToInt(fallProgress*4));
            c.renderer.sprite=frames[Mathf.Clamp(frame,0,frames.Length-1)];
            c.renderer.maskInteraction=c.state==MidtermFighterState.Falling?
                SpriteMaskInteraction.VisibleOutsideMask:SpriteMaskInteraction.None;
            float visualScale=FighterVisualScale*Mathf.Lerp(1f,.55f,fallProgress*fallProgress);
            c.renderer.transform.localScale=new Vector3(c.facing*visualScale,visualScale,1);
            c.renderer.transform.localRotation=Quaternion.identity;
            Color tint=c.renderer.color;tint.a=1;c.renderer.color=tint;
            c.renderer.transform.localPosition=c.state==MidtermFighterState.Dizzy?
                new Vector3(Mathf.Sin(Time.time*22f)*.08f,0,0):
                Vector3.zero;
            c.playerMarker.enabled=c.state!=MidtermFighterState.Falling || fallProgress<.15f;
            for (int i=0;i<c.stars.Length;i++)
            {
                c.stars[i].enabled=c.state==MidtermFighterState.Dizzy;
                if (c.stars[i].enabled)
                {
                    float angle=Time.time*6f+i*Mathf.PI*2/3f;
                    c.stars[i].transform.localPosition=new Vector3(Mathf.Cos(angle)*.62f,4.95f+Mathf.Sin(angle)*.18f,0);
                }
            }
        }
    }
}
