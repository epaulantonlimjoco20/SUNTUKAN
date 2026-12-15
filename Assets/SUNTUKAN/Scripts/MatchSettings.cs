using System;
using UnityEngine;

namespace Suntukan
{
    [Serializable]
    public sealed class MatchSettings
    {
        public int totalRounds = 3;
        public int timerSeconds = 60; // 0 = unlimited
        public Difficulty difficulty = Difficulty.Normal;
        public bool environmentalKOs = true;
        public bool tagTeam;
        public TeamRule teamRule = TeamRule.LastTeamStanding;
        public int WinsNeeded => CombatRules.WinsNeeded(totalRounds);
        public MatchSettings Copy() => new MatchSettings
        {
            totalRounds = totalRounds, timerSeconds = timerSeconds,
            difficulty = difficulty, environmentalKOs = environmentalKOs,
            tagTeam = tagTeam, teamRule = teamRule
        };
    }
}
