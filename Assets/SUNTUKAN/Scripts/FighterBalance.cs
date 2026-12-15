using UnityEngine;
namespace Suntukan
{
    // One shared gameplay baseline. Character identity lives in artwork and special behavior.
    public static class FighterBalance
    {
        public const float Health=100,MoveSpeed=4.8f,JumpSpeed=10.5f,UltimateDamage=42;
        public static AttackSpec[] Attacks()=>new[] {
            new AttackSpec(AttackKind.Light,6,1.43f,.07f,.11f,.17f,2,.18f),
            new AttackSpec(AttackKind.Heavy,13,1.75f,.2f,.14f,.3f,6.1f,.36f,true),
            new AttackSpec(AttackKind.Kick,10,1.9f,.14f,.12f,.23f,4.4f,.28f),
            new AttackSpec(AttackKind.Grab,13,1.13f,.1f,.1f,.34f,5.5f,.47f,true),
            new AttackSpec(AttackKind.Jump,10,1.65f,.1f,.12f,.22f,3.8f,.29f),
            new AttackSpec(AttackKind.Crouch,8,1.65f,.09f,.1f,.22f,3.1f,.23f),
            new AttackSpec(AttackKind.Special,24,2.8f,.16f,.22f,.4f,7,.6f)
        };
    }
}
