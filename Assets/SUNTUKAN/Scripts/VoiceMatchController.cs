using UnityEngine;
namespace Suntukan
{
    public sealed class VoiceMatchController : MonoBehaviour
    {
        MatchDirector match;
        bool victoryPlayed;
        public string LastVictorySpeakerId {get;private set;}="";
        public void Initialize(MatchDirector director){match=director;victoryPlayed=false;}
        public void BeginRound()
        {
            var manager=VoiceAudioManager.Instance;manager?.StopAll();
            foreach(var team in match.teams)foreach(var f in team.members)f.Voice?.ResetRound();
        }
        public void EndRound(int winner)
        {
            VoiceAudioManager.Instance?.EndCombat();
        }
        public void CompleteMatch(int winner)
        {
            if(victoryPlayed||winner<0||winner>=match.teams.Length)return;
            victoryPlayed=true;
            FighterController speaker=null;
            foreach(var fighter in match.teams[winner].members)
                if(fighter!=null && !fighter.knockedOut){speaker=fighter;break;}
            if(speaker==null)speaker=match.teams[winner].Active;
            LastVictorySpeakerId=speaker==null?"":VoiceContent.Id(speaker.data);
            VoiceAudioManager.Instance?.Queue(speaker?.Voice,"MatchVictory");
        }
    }
}
