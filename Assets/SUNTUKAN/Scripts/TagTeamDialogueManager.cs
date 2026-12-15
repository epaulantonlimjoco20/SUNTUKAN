using UnityEngine;
namespace Suntukan
{
    public static class TagTeamDialogueManager
    {
        static FighterController Partner(FighterController fighter)
        {
            if(fighter==null)return null;var match=fighter.GetComponentInParent<MatchDirector>();
            if(match==null||!match.settings.tagTeam)return null;
            foreach(var f in match.teams[fighter.slot].members)if(f!=fighter&&!f.knockedOut)return f;
            return null;
        }
        public static void PartnerHealth(FighterController fighter,bool critical)
        {var partner=Partner(fighter);if(partner!=null)VoiceAudioManager.Instance?.Queue(partner.Voice,critical?"PartnerCritical":"PartnerInjured");}
        public static void PartnerKnockout(FighterController fighter)
        {
            var partner=Partner(fighter);if(partner==null)return;
            VoiceAudioManager.Instance?.Queue(partner.Voice,"PartnerKO");
            VoiceAudioManager.Instance?.Queue(partner.Voice,"FinalSurvivor");
        }
        public static void Intro(TeamState team)
        {
            if(team.members.Length!=2)return;
            var a=team.members[0].Voice;var b=team.members[1].Voice;
            if(a==null||b==null)return;
            RivalDialogueManager.Enqueue(VoiceContent.Conversation("TeamIntro",a.CharacterId,b.CharacterId),a,b,true);
        }
        public static void TagOut(FighterController fighter,bool combo)
        {if(!fighter.knockedOut)fighter.Voice?.Cue(combo?"TagComboStart":"TagOut");}
        public static void TagIn(FighterController fighter,bool combo)
        {VoiceAudioManager.Instance?.Queue(fighter.Voice,"TagIn");if(combo)fighter.ExpectVoiceTagCombo();}
    }
}
