using System;
using UnityEngine;

namespace Suntukan
{
    public enum MatchMode { SinglePlayer, Local, Training }
    public enum Difficulty { Easy, Normal, Hard }
    public enum StageFeature { None, RingOut, WallBounce, WallBreak, FloorBreak }
    public enum AttackKind { Light, Heavy, Kick, Grab, Jump, Crouch, Special, Ultimate }
    public enum TeamRule { LastTeamStanding, FirstKO }
    public enum AttackHeight { Mid, Low, High, Throw }
    public enum SpecialStyle { ChainGrab, ShadowDash, DivineStrike, GaleRush, AbyssalRoar, MountainBreaker, GlacialStorm, EmptyPalm }

    [Serializable]
    public struct AttackSpec
    {
        public AttackKind kind;
        public float damage;
        public float range;
        public float startup;
        public float active;
        public float recovery;
        public float knockback;
        public float hitStun;
        public bool knockdown;
        public AttackHeight hitHeight;
        public float blockStun;
        public float launch;
        public AttackSpec(AttackKind kind, float damage, float range, float startup, float active, float recovery, float knockback, float hitStun, bool knockdown = false)
        {
            this.kind = kind; this.damage = damage; this.range = range; this.startup = startup;
            this.active = active; this.recovery = recovery; this.knockback = knockback;
            this.hitStun = hitStun; this.knockdown = knockdown;
            hitHeight = kind == AttackKind.Crouch ? AttackHeight.Low : kind == AttackKind.Jump ? AttackHeight.High : kind == AttackKind.Grab ? AttackHeight.Throw : AttackHeight.Mid;
            blockStun = hitStun * .65f; launch = kind == AttackKind.Heavy ? 5f : 0;
        }
    }






}
