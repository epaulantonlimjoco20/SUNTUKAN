using System;

namespace Suntukan
{
    // Engine-independent competitive rules, also exercised outside the Unity Editor.
    public static class CombatRules
    {
        public static bool IsFinalRound(int leftWins,int rightWins,int totalRounds)=>leftWins==WinsNeeded(totalRounds)-1 && rightWins==WinsNeeded(totalRounds)-1;
        public const int MaximumComboHits = 10;
        public static float DamageScale(int previousHits) => Math.Max(.2f, 1f - Math.Max(0,previousHits)*.12f);
        public static bool GuardCovers(bool crouching, AttackHeight height)
            => height != AttackHeight.Throw && (height == AttackHeight.Low ? crouching : height != AttackHeight.High || !crouching);
        public static int WinsNeeded(int bestOf)
        {
            if(bestOf!=1 && bestOf!=3 && bestOf!=5 && bestOf!=7)throw new ArgumentOutOfRangeException(nameof(bestOf));
            return bestOf/2+1;
        }
        public static bool CanCancel(AttackKind from, AttackKind to)
        {
            if(from==AttackKind.Light)return to==AttackKind.Heavy || to==AttackKind.Kick || to==AttackKind.Special || to==AttackKind.Ultimate;
            if(from==AttackKind.Heavy || from==AttackKind.Kick || from==AttackKind.Crouch || from==AttackKind.Jump)return to==AttackKind.Special || to==AttackKind.Ultimate;
            return false;
        }
        public static int TimeoutWinner(float leftHealth, float rightHealth)
            => Math.Abs(leftHealth-rightHealth)<.00001f ? -1 : leftHealth>rightHealth?0:1;
    }
}
