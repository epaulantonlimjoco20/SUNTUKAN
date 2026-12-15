using System;
using UnityEngine;

namespace Suntukan
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed partial class FighterController : MonoBehaviour
    {
        public FighterData data { get; private set; }
        public int slot { get; private set; }
        public float health { get; private set; }
        public float meter { get; private set; }
        public int facing { get; private set; }
        public bool fallen { get; private set; }
        public bool knockedOut => health <= 0 || fallen;
        public bool grounded => transform.position.y <= floor + .025f;
        public float HitboxCenterY => transform.position.y + height*(crouching?.35f:.48f);
        public bool StrikePending => attacking && !hitApplied && attackClock >= nextStrikeTime && attackClock <= attack.startup + attack.active;
        bool PowerAttack => attack.kind == AttackKind.Special || attack.kind == AttackKind.Ultimate;
        public AttackSpec CurrentAttack => attack;
        public bool IsAttacking => attacking;
        public float GroundY => floor;
        public bool crouching { get; private set; }
        public float height = 4.15f;
        public int Palette { get; private set; }
        public int ComboCount { get; private set; }
        public float ComboDamage { get; private set; }
        public float ComboUntil { get; private set; }
        public bool CanTag => !knockedOut && stun <= 0 && knockdown <= 0 && (!attacking || hitApplied);
        public bool CanAssist => !knockedOut && stun <= 0 && knockdown <= 0;
        public bool Invulnerable { get; set; }
        public float StunRemaining => stun;
        public Action<FighterController, FighterController, AttackSpec, bool> onHit;
        public Action<FighterController> onSpecial;

        Rigidbody2D body;
        CapsuleCollider2D capsule;
        SpriteRenderer sprite;
        Animator animator;
        MatchDirector director;
        float Now => director != null ? director.SimulationTime : Time.time;
        Transform visual;
        float floor, verticalSpeed, pushSpeed, stun, knockdown, attackClock, nextStrikeTime, visualScale = 1f;
        float bufferUntil, comboReset, dashTime, dashCooldown, poseTime;
        string forcedPose;
        int receivedHits;
        Sprite paletteFrame, sourceFrame;
        bool attacking, hitApplied, blocking, celebrating, projectileLaunched, guardStun;
        bool alternateLight;
        int lightChainCount;
        AttackSpec attack;
        AttackKind? queued;
        string visualState = "";
        const float Gravity = 25f;

        public void Initialize(FighterData fighter, int playerSlot, Vector2 start, float stageFloor)
        {
            data = fighter; slot = playerSlot; floor = stageFloor; height = Mathf.Max(3.9f, fighter.visualHeight);
            director = GetComponentInParent<MatchDirector>();
            body = GetComponent<Rigidbody2D>(); capsule = GetComponent<CapsuleCollider2D>();
            body.bodyType = RigidbodyType2D.Kinematic; body.gravityScale = 0; body.freezeRotation = true;
            capsule.size = new Vector2(1.35f, height * .9f); capsule.offset = new Vector2(0, height * .45f);
            visual = transform.Find("Visual");
            if (visual == null) { visual = new GameObject("Visual").transform; visual.SetParent(transform, false); }
            sprite = visual.GetComponent<SpriteRenderer>();if(sprite==null)sprite=visual.gameObject.AddComponent<SpriteRenderer>();
            animator = visual.GetComponent<Animator>();if(animator==null)animator=visual.gameObject.AddComponent<Animator>();
            animator.runtimeAnimatorController = fighter.animatorController;animator.speed=0;
            if (animator.runtimeAnimatorController != null) { animator.Rebind(); animator.Update(0); }
            sprite.sortingOrder = 5 + playerSlot;
            if (fighter.idle != null && fighter.idle.Length > 0 && fighter.idle[0] != null)
                visualScale = height / Mathf.Max(.01f, fighter.standingPixels / fighter.idle[0].pixelsPerUnit);
            var grounding=gameObject.AddComponent<FighterGrounding>();grounding.Initialize(this);
            InitializeVoice();
            ResetRound(start, stageFloor);
        }
        public void ResetRound(Vector2 start, float stageFloor)
        {
            floor = stageFloor; transform.position = start;
            Voice?.ResetRound();tagComboDeadline=voiceEvadeUntil=0;
            walkVelocity=stateClock=walkPhase=attackTravelTaken=attackTravelTotal=crouchBlend=0;
            health = data.maxHealth; meter = 0; verticalSpeed = pushSpeed = stun = knockdown = 0;
            attacking = hitApplied = fallen = blocking = crouching = celebrating = projectileLaunched = false;
            alternateLight = false;lightChainCount = 0;
            guardStun = false; poseTime = 0;
            attackClock = nextStrikeTime = 0; queued = null; facing = slot == 0 ? 1 : -1;
            receivedHits = ComboCount = 0; ComboDamage = 0; comboReset = dashTime = dashCooldown = 0; Invulnerable = false;
            if (visual != null) { visual.localScale = new Vector3(facing * visualScale, visualScale, 1); visual.localRotation = Quaternion.identity; }
            UpdateCrouchBody(0);visual.localPosition=Vector3.zero;SetVisual("Idle", true);SampleVisualFrame(0,0);
        }
        public void SetFloor(float y)
        {
            bool wasGrounded = grounded; float diff = y - floor; floor = y;
            if (wasGrounded) transform.position += Vector3.up * diff;
        }
        public void Tick(FighterCommand cmd, FighterController opponent, float dt, bool combatEnabled)
        {
            stateClock+=dt;VoiceComboTimeout();
            if(Invulnerable && knockdown<=0)Invulnerable=false;
            comboReset = Mathf.Max(0, comboReset - dt); if (comboReset <= 0 && stun <= 0) receivedHits = 0;
            dashCooldown = Mathf.Max(0, dashCooldown - dt); dashTime = Mathf.Max(0, dashTime - dt);
            poseTime = Mathf.Max(0,poseTime-dt);
            if (fallen) { transform.position += Vector3.down * dt * 6f; if (visual != null) visual.Rotate(0, 0, dt * 290f);SampleVisualFrame(0,dt);return; }
            if (knockedOut)
            {
                if(transform.position.y>floor){verticalSpeed-=Gravity*dt;transform.position=new Vector3(transform.position.x,Mathf.Max(floor,transform.position.y+verticalSpeed*dt),0);}
                crouching=blocking=false;UpdateCrouchBody(dt);ApplyWeightShift(0);SetVisual("KO");SampleVisualFrame(0,dt);return;
            }
            if (opponent != null && !attacking && stun <= 0) facing = opponent.transform.position.x >= transform.position.x ? 1 : -1;
            if (stun > 0) stun = Mathf.Max(0, stun - dt);
            if (knockdown > 0){knockdown=Mathf.Max(0,knockdown-dt);if(!grounded)knockdown=Mathf.Max(knockdown,.3f);}
            crouching = (combatEnabled && cmd.crouch && grounded && (stun <= 0 || guardStun) && knockdown <= 0 && !attacking) || (attacking && attack.kind == AttackKind.Crouch);
            blocking = combatEnabled && cmd.block && grounded && (stun <= 0 || guardStun) && knockdown <= 0 && !attacking;
            if (combatEnabled)
            {
                AttackKind? request = null;
                if (cmd.ultimate && meter >= 100) request = AttackKind.Ultimate;
                else if (cmd.special && meter >= 50) request = AttackKind.Special;
                else if (cmd.grab) request = AttackKind.Grab;
                else if (cmd.heavy) request = crouching ? AttackKind.Crouch : grounded ? AttackKind.Heavy : AttackKind.Jump;
                else if (cmd.kick) request = crouching ? AttackKind.Crouch : grounded ? AttackKind.Kick : AttackKind.Jump;
                else if (cmd.light) request = crouching ? AttackKind.Crouch : grounded ? AttackKind.Light : AttackKind.Jump;
                if (request.HasValue)
                {
                    queued = request.Value; bufferUntil = Now + .18f;
                }
                bool quickSecondJab = attacking && hitApplied && attack.kind == AttackKind.Light &&
                    queued == AttackKind.Light && lightChainCount < 2 && attackClock >= attack.startup + attack.active * .45f;
                bool cancel = attacking && hitApplied && attackClock >= attack.startup && queued.HasValue &&
                    (ValidCancel(attack.kind, queued.Value) || quickSecondJab);
                if (queued.HasValue && Now <= bufferUntil && stun <= 0 && knockdown <= 0 && (!attacking || cancel))
                { var next = queued.Value; queued = null; StartAttack(next); }
                if (Now > bufferUntil) queued = null;
                if (cmd.jump && grounded && !attacking && !crouching && stun <= 0 && knockdown <= 0)
                {verticalSpeed = data.jumpSpeed;ArcadeAudio.PlayFighter(data,"jump",.45f);}
                if (cmd.dash && grounded && !attacking && stun <= 0 && dashCooldown <= 0)
                { dashTime = .14f; dashCooldown = .4f; pushSpeed = (Mathf.Abs(cmd.move) > .2f ? Mathf.Sign(cmd.move) : facing) * 11f;MarkVoiceEvade(cmd.move);ArcadeAudio.PlayFighter(data,"dash",.5f); }
            }
            if (attacking)
            {
                attackClock += dt;VoiceActive();
                if (PowerAttack && data.specialStyle == SpecialStyle.GlacialStorm && !projectileLaunched && attackClock >= attack.startup)
                {
                    SpecialProjectile.Launch(this, opponent, attack);
                    projectileLaunched = true; hitApplied = true;
                }
                if (attackClock >= attack.startup + attack.active + attack.recovery)
                {
                    if(!hitApplied && opponent!=null)opponent.VoiceEvaded(this,attack);
                    attacking = false;
                    if (queued.HasValue && combatEnabled && Now <= bufferUntil) { var next = queued.Value; queued = null; StartAttack(next); }
                }
            }
            UpdateCrouchBody(dt);
            bool mayWalk=combatEnabled && stun<=0 && knockdown<=0 && !attacking && !blocking && !crouching;
            float requestedMove=mayWalk?cmd.move*data.moveSpeed:0;
            walkVelocity=mayWalk?Mathf.MoveTowards(walkVelocity,requestedMove,dt*(Mathf.Abs(requestedMove)>.01f?55:85)):0;
            float move=walkVelocity;
            float x = transform.position.x + (move + pushSpeed) * dt + StepAttackTravel();
            pushSpeed = Mathf.MoveTowards(pushSpeed, 0, dt * (dashTime > 0 ? 2 : 13f));
            bool wasAirborne=transform.position.y>floor+.025f;
            verticalSpeed -= Gravity * dt;
            float y = transform.position.y + verticalSpeed * dt;
            if (y < floor) { y = floor; verticalSpeed = 0; if(wasAirborne)ArcadeAudio.PlayFighter(data,"land",.52f); }
            transform.position = new Vector3(x, y, 0);
            UpdateVisual(move);
            SampleVisualFrame(move,dt);
        }
        void StartAttack(AttackKind kind,bool support=false)
        {
            if (!support && ((kind == AttackKind.Special && meter < 50) || (kind == AttackKind.Ultimate && meter < 100))) return;
            if (kind == AttackKind.Light && !support)
            {
                lightChainCount = attacking && attack.kind == AttackKind.Light ? lightChainCount + 1 : 1;
                alternateLight = !alternateLight;
            }
            else lightChainCount = 0;
            attack = support?data.assistAttack:data.GetAttack(kind); attacking = true; hitApplied = false; blocking = false;
            if (kind != AttackKind.Crouch) crouching = false;
            attackClock = 0;attackTravelTaken=0;attackTravelTotal=kind==AttackKind.Heavy?.24f:kind==AttackKind.Kick?.18f:.08f;
            if(PowerAttack)attackTravelTotal=.16f;
            nextStrikeTime = attack.startup; projectileLaunched = false;
            if (!support && kind == AttackKind.Special) { meter -= 50; onSpecial?.Invoke(this); }
            if (!support && kind == AttackKind.Ultimate) { meter -= 100; onSpecial?.Invoke(this); }
            if (!support && PowerAttack && (data.specialStyle == SpecialStyle.ShadowDash || data.specialStyle == SpecialStyle.GaleRush))
                attackTravelTotal+=.65f;
            if (!support && PowerAttack && data.specialStyle == SpecialStyle.DivineStrike && grounded) verticalSpeed = data.jumpSpeed * .6f;
            SetVisual(AttackVisual(kind), true);
            ArcadeAudio.PlayFighter(data,CombatCue(kind,true),support?.6f:kind==AttackKind.Light?.48f:.7f);
            SampleVisualFrame(0,0);VoiceStartAttack(support);
        }
        public bool CanHit(FighterController target)
        {
            if (!StrikePending || target == null || target.knockedOut || target.Invulnerable) return false;
            if (PowerAttack && data.specialStyle == SpecialStyle.GlacialStorm) return false;
            float dx = (target.transform.position.x - transform.position.x) * facing;
            if (dx < -.22f || dx > attack.range + capsule.size.x * .5f) return false;
            float vertical = Mathf.Abs(target.HitboxCenterY - HitboxCenterY);
            return vertical <= (PowerAttack ? 2f : 1.4f);
        }
        public void ConfirmStrike(){hitApplied=true;}
        public void ReceiveHit(FighterController attacker, AttackSpec incoming)
        {
            if (knockedOut || Invulnerable || attacker == null) return;
            bool unblockable = incoming.kind == AttackKind.Grab ||
                ((incoming.kind == AttackKind.Special || incoming.kind == AttackKind.Ultimate) && attacker.data.specialStyle == SpecialStyle.ChainGrab);
            bool heightGuard = CombatRules.GuardCovers(crouching,incoming.hitHeight);
            bool guarded = blocking && !unblockable && heightGuard;
            guardStun = guarded;
            bool counterHit=attacking && !guarded;
            float scaling = CombatRules.DamageScale(receivedHits);
            float damage = guarded ? incoming.damage * .08f : incoming.damage * scaling;
            health = Mathf.Max(0, health - damage);
            meter = Mathf.Clamp(meter + (guarded ? 5 : 11), 0, 100);
            attacker.meter = Mathf.Clamp(attacker.meter + (guarded ? 5 : 9), 0, 100);
            pushSpeed = attacker.facing * incoming.knockback * (guarded ? .23f : 1f);
            if (!guarded)
            {
                receivedHits++; comboReset = incoming.hitStun + .3f;
                if (Now > attacker.ComboUntil) { attacker.ComboCount = 0; attacker.ComboDamage = 0; }
                attacker.ComboCount++; attacker.ComboDamage += damage; attacker.ComboUntil = Now + 1.4f;
                if (incoming.kind == AttackKind.Special && attacker.data.specialStyle == SpecialStyle.ChainGrab)
                {
                    transform.position = new Vector3(attacker.transform.position.x + attacker.facing * 1.1f, transform.position.y, 0);
                    pushSpeed = -attacker.facing * 2.5f;
                }
                stun = incoming.hitStun;
                if ((incoming.knockdown || receivedHits >= CombatRules.MaximumComboHits) && health > 0) knockdown = .65f;
                if (incoming.launch > 0 && health > 0) verticalSpeed = incoming.launch;
                if (receivedHits >= CombatRules.MaximumComboHits) { pushSpeed = attacker.facing * 9; stun = .2f; Invulnerable = true; }
                attacking = false; queued = null; SetVisual(health <= 0 ? "KO" : "Hurt", true);
            }
            else stun = incoming.blockStun;
            if(guarded)ArcadeAudio.PlayFighter(data,"guard",.72f);
            else
            {
                ArcadeAudio.PlayFighter(attacker.data,CombatCue(incoming.kind,false),incoming.kind==AttackKind.Light?.78f:1f);
                ArcadeAudio.PlayFighter(data,health<=0?"knockout":"hurt",health<=0?.7f:incoming.damage>=12?.3f:.18f);
            }
            ImpactBurst.Create(transform.position + Vector3.up * 2.0f, incoming.kind == AttackKind.Special ? attacker.data.accent : Color.white, incoming.kind == AttackKind.Special ? 1.5f : .8f);
            onHit?.Invoke(attacker, this, incoming, guarded);
            attacker.VoiceConnected(incoming,guarded);
            Voice?.HealthChanged(damage,guarded);
        }
        public void BounceFromWall()
        {
            pushSpeed = -pushSpeed * .65f;
            stun = Mathf.Max(stun, .32f);
            ImpactBurst.Create(transform.position + Vector3.up * 1.7f, new Color(.3f,.7f,1f), 1.2f);
        }
        public void EnvironmentalKO()
        {
            if (fallen) return;
            fallen = true; attacking = false; health = 0;
            ArcadeAudio.PlayFighter(data,"knockout",.7f);
            SetVisual("EnvironmentalFall", true);Voice?.Knockout();
        }
        public void Celebrate()
        {
            celebrating = true; attacking = false; stun = knockdown = 0;
            SetVisual("Victory", true);
        }
        void Update()
        {
            if(animator!=null)animator.speed=0;
            if(celebrating && director!=null && director.phase==RoundPhase.Complete)
            {stateClock+=Time.deltaTime;SampleVisualFrame(0,Time.deltaTime);}
        }
        public void ForceKO()
        {
            if(health>0)ArcadeAudio.PlayFighter(data,"knockout",.7f);
            health = 0; attacking = false; SetVisual("KO", true);Voice?.Knockout();
        }
        void UpdateVisual(float move)
        {
            if (visual == null) return;
            visual.localScale = new Vector3(facing * visualScale, visualScale, 1);
            ApplyWeightShift(move);
            if (knockedOut) SetVisual("KO");
            else if (knockdown>0) SetVisual(knockdown>.28f?"KO":"GetUp");
            else if(stun>0)SetVisual(guardStun?(crouching?"CrouchBlock":"Block"):(crouching?"CrouchHurt":"Hurt"));
            else if (attacking) SetVisual(AttackVisual(attack.kind));
            else if (poseTime > 0) SetVisual(forcedPose);
            else if (blocking) SetVisual(crouching?"CrouchBlock":"Block");
            else if (crouching) SetVisual("Crouch");
            else if (!grounded) SetVisual("Jump");
            else if(crouchBlend>.02f)SetVisual("CrouchRise");
            else if(dashTime>0)SetVisual("Dash");
            else if (Mathf.Abs(move) > .1f) SetVisual("Walk");
            else SetVisual("Idle");
            if (sprite != null) sprite.color = Color.white;
        }
        public void SetPalette(int palette) { Palette = palette; sourceFrame = paletteFrame = null; }
        void LateUpdate()
        {
            if (sprite == null || Palette == 0 || sprite.sprite == null) return;
            if (sprite.sprite != paletteFrame) sourceFrame = sprite.sprite;
            paletteFrame = PaletteLibrary.Get(sourceFrame, Palette); sprite.sprite = paletteFrame;
        }
        static bool ValidCancel(AttackKind from, AttackKind to)
        {
            return CombatRules.CanCancel(from,to);
        }
        public void EnterAt(Vector2 position) { transform.position = position;walkVelocity=0;attacking = false; queued = null; stun = knockdown = pushSpeed = verticalSpeed = 0; SetVisual("Idle", true); }
        public void SetFacing(int direction) { facing = direction >= 0 ? 1 : -1; }
        public void BeginAssist(){StartAttack(AttackKind.Special,true);}
        public void AdoptCombo(FighterController old)
        {
            if (Now > old.ComboUntil) return;
            ComboCount = old.ComboCount; ComboDamage = old.ComboDamage; ComboUntil = old.ComboUntil;
        }
        public void CancelAttack() { attacking = false; queued = null; SetVisual("Idle", true); }
        public void GrantMeter(float amount) { meter = Mathf.Clamp(meter + amount, 0, 100); }
        public void TagPose(bool entry) { forcedPose=entry?"TagEntrance":"TagExit";poseTime=.18f;SetVisual(forcedPose,true); }
        string AttackVisual(AttackKind kind)
        {
            switch(kind)
            {
                case AttackKind.Kick:return "Kick";case AttackKind.Grab:return "Grab";
                case AttackKind.Special:return "Special";case AttackKind.Ultimate:return "Ultimate";
                case AttackKind.Jump:return "JumpAttack";case AttackKind.Crouch:return "CrouchAttack";
                case AttackKind.Heavy:return "HeavyPunch";
                default:return alternateLight?"PunchAlt":"Punch";
            }
        }
        static string CombatCue(AttackKind kind,bool swing)
        {
            string move;
            switch(kind)
            {
                case AttackKind.Heavy:move="heavy";break;
                case AttackKind.Kick:move="kick";break;
                case AttackKind.Grab:move="grab";break;
                case AttackKind.Jump:move="air";break;
                case AttackKind.Crouch:move="low";break;
                case AttackKind.Special:move="special";break;
                case AttackKind.Ultimate:move="ultimate";break;
                default:move="light";break;
            }
            return move+(swing?"_swing":"_hit");
        }
        void SetVisual(string state, bool force = false)
        {
            if (!force && state == visualState) return;
            visualState = state;stateClock=0;
            if (animator != null && animator.runtimeAnimatorController != null && animator.HasState(0,Animator.StringToHash(state))){animator.speed=0;animator.Play(state, 0, 0);animator.Update(0);}
            else if (sprite != null && data != null) sprite.sprite = data.GetFrame(state, 0);

        }
    }
}
