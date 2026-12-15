using System;
using UnityEngine;

namespace Suntukan
{
    [CreateAssetMenu(menuName = "SUNTUKAN/Fighter")]
    public sealed class FighterData : ScriptableObject
    {
        public string fighterName;
        [TextArea] public string description;
        public Color accent = Color.white;
        public Sprite portrait;
        public Sprite menuPortrait;
        public Sprite rosterArtwork;
        public Sprite[] victoryFrames;
        public Rect victoryPreviewUv = new Rect(0,0,1,1);
        public Sprite specialArtwork;
        public Sprite[] idle, walk, punch, hurt, ko;
        public Sprite[] alternatePunch, kickFrames;
        public float visualHeight = 4.15f;
        public float moveSpeed = 4.8f;
        public float jumpSpeed = 10f;
        public float maxHealth = 100f;
        public SpecialStyle specialStyle;
        public string specialName;
        public string ultimateName;
        public int artVersion = 4;
        public float standingPixels = 80;
        public Rect previewUv = new Rect(.2f,0,.6f,1);
        public Sprite[] specialFrames, guardFrames, getUpFrames, jumpFrames;
        public Sprite[] crouchFrames,crouchAttackFrames;
        public int motionVersion;
        public Sprite profileArtwork;
        public AttackSpec[] attacks;
        public AttackSpec assistAttack;
        public RuntimeAnimatorController animatorController;
        public Sprite[] FramesForState(string state)
        {
            Sprite[] frames;
            switch(state)
            {
                case "Walk":case "Dash": case "TagEntrance": case "TagExit":frames=walk;break;
                case "Victory":frames=victoryFrames;break;
                case "Special":case "Ultimate":frames=specialFrames;break;
                case "Block":frames=guardFrames;break;
                case "Punch":frames=punch;break;
                case "PunchAlt":case "HeavyPunch":case "Grab":frames=alternatePunch!=null && alternatePunch.Length>0?alternatePunch:punch;break;
                case "Kick":case "JumpAttack":frames=kickFrames!=null && kickFrames.Length>0?kickFrames:punch;break;
                case "Assist":frames=specialFrames!=null && specialFrames.Length>0?specialFrames:punch;break;
                case "Crouch":case "CrouchRise":case "CrouchBlock":case "CrouchHurt":frames=crouchFrames;break;
                case "CrouchAttack":frames=crouchAttackFrames;break;
                case "GetUp":frames=getUpFrames;break;
                case "Jump":frames=jumpFrames;break;
                case "Hurt":frames=hurt;break;
                case "KO":case "Knockdown":case "Defeat":case "EnvironmentalFall":frames=ko;break;
                default:frames=idle;break;
            }
            return frames==null || frames.Length==0?idle:frames;
        }
        public Sprite GetFrame(string state,int index)
        {
            var frames=FramesForState(state);return frames==null || frames.Length==0?portrait:frames[Mathf.Abs(index)%frames.Length];
        }
        public int VictoryFrameIndex(float seconds)
        {
            int count=victoryFrames==null?0:victoryFrames.Length;
            if(count<2)return 0;
            if(seconds<.55f)return Mathf.Min(count-1,Mathf.FloorToInt(Mathf.Max(0,seconds)*4));
            return count-2+Mathf.FloorToInt((seconds-.55f)*2)%2;
        }
        public AttackSpec GetAttack(AttackKind kind)
        {
            if (kind == AttackKind.Ultimate)
            {
                var result = GetAttack(AttackKind.Special);
                result.kind = AttackKind.Ultimate; result.damage = FighterBalance.UltimateDamage; result.range += 1.2f;
                result.startup = .25f; result.active = .25f; result.recovery = .6f;
                result.knockback *= 1.25f; result.knockdown = true; result.hitStun = .8f;
                return result;
            }
            if (attacks != null) foreach (var attack in attacks) if (attack.kind == kind) return attack;
            return new AttackSpec(kind, 8, 1.5f, .1f, .12f, .2f, 3, .2f);
        }
    }
}
