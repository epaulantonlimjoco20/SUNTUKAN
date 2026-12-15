using UnityEngine;

namespace Suntukan
{
    public sealed class FighterVoiceController : MonoBehaviour
    {
        public CharacterVoiceProfile Profile {get;private set;}
        public FighterController Fighter {get;private set;}
        public string CharacterId=>Profile==null?"":Profile.CharacterId;
        public int Team {get;private set;}
        public bool Eliminated=>Fighter!=null && Fighter.knockedOut;
        VoiceVariationSelector selector;
        public System.Action<string> onVoiceEvent;
        public void Initialize(FighterController fighter,FighterData data,int team)
        {Fighter=fighter;Team=team;Profile=VoiceContent.Profile(VoiceContent.Id(data));selector=new VoiceVariationSelector(GetEntityId().GetHashCode());}
        public void ResetRound(){selector?.Reset();VoiceAudioManager.Instance?.StopActor(this);}
        public DialogueEntry Choose(string category,string target="",string intensity="any")
            =>Profile==null?null:selector.Pick(Profile.Category(category),Time.unscaledTime,target,intensity);
        public bool Cue(string category,string target="",string intensity="any",bool force=false)
        {
            if(!VoiceEventPolicy.AllowsCategory(category))return false;
            onVoiceEvent?.Invoke(category);
            if(Profile==null || VoiceSettingsManager.Volume<=0)return false;
            if(Eliminated && category!="MatchVictory")return false;
            var line=Choose(category,target,intensity);
            return Play(line);
        }
        public bool Play(DialogueEntry line)
        {
            if(!VoiceEventPolicy.Allows(line)||line.characterId!=CharacterId||!line.Ready)return false;
            if(Eliminated && line.category!="MatchVictory")return false;
            if(line.minDelay>0){VoiceAudioManager.Instance?.QueueLine(this,line);return VoiceAudioManager.Instance!=null;}
            if(!(VoiceAudioManager.Instance?.Play(this,line)??false))return false;
            return true;
        }
        public void PlaybackBegan(DialogueEntry line)=>selector?.Commit(line,Time.unscaledTime);
        [ContextMenu("Voice/Intentional Taunt")]
        public void Taunt()=>Cue("Taunt");
        public void Knockout(){}
        public void HealthChanged(float damage,bool guarded){}
        public void Attack(AttackKind kind,bool assist)
        {
            // Combat uses ArcadeAudio's nonverbal sound effects only.
        }
        public void Milestone(string milestone,bool contact){}
        void OnDestroy(){VoiceAudioManager.Instance?.StopActor(this);}
    }
}
