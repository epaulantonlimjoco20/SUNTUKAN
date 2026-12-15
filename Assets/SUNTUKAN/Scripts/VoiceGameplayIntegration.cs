using UnityEngine;
namespace Suntukan
{
    public sealed partial class FighterController
    {
        public FighterVoiceController Voice {get;private set;}
        bool voiceActiveMilestone,voiceContactMilestone,voiceImpactMilestone,voiceAssist;
        float tagComboDeadline;
        float voiceEvadeUntil;
        float voiceEvadeOrigin;
        public bool VoiceComboActive=>ComboCount>0 && Now<ComboUntil;
        void InitializeVoice()
        {
            Voice=GetComponent<FighterVoiceController>();if(Voice==null)Voice=gameObject.AddComponent<FighterVoiceController>();
            Voice.Initialize(this,data,slot);
        }
        void VoiceStartAttack(bool assist)
        {
            voiceActiveMilestone=voiceContactMilestone=voiceImpactMilestone=false;voiceAssist=assist;
        }
        void VoiceActive()
        {
            if(!attacking||voiceActiveMilestone||attackClock<attack.startup)return;
            voiceActiveMilestone=true;if(PowerAttack&&!voiceAssist)ArcadeAudio.PlayFighter(data,"special_charge",.8f);
        }
        public void VoiceConnected(AttackSpec connected,bool guarded)
        {
            if(guarded)return;
            if(tagComboDeadline>Now)tagComboDeadline=0;
            if((connected.kind!=AttackKind.Special && connected.kind!=AttackKind.Ultimate)||voiceAssist)return;
            if(!voiceContactMilestone)voiceContactMilestone=true;
            if(!voiceImpactMilestone)voiceImpactMilestone=true;
        }
        public void ExpectVoiceTagCombo()=>tagComboDeadline=Now+1.4f;
        void VoiceComboTimeout()
        {if(tagComboDeadline>0&&Now>=tagComboDeadline)tagComboDeadline=0;}
        void MarkVoiceEvade(float direction)
        {
            if(Mathf.Abs(direction)>.2f && Mathf.Sign(direction)!=facing)
            {voiceEvadeOrigin=transform.position.x;voiceEvadeUntil=Now+.65f;}
        }
        public void VoiceEvaded(FighterController attacker,AttackSpec missed)
        {
            if(attacker!=null && !knockedOut && voiceEvadeUntil>Now && Mathf.Abs(attacker.transform.position.x-voiceEvadeOrigin)<=missed.range+1)
            {voiceEvadeUntil=0;ArcadeAudio.PlayFighter(data,"dodge",.48f);}
        }
    }
    public sealed partial class SuntukanGame
    {
        VoiceAudioManager voices;
        bool VoicePaused=>screen==ScreenId.Pause || (previousMenu=="Pause" && (screen==ScreenId.Options || screen==ScreenId.Controls));
    }
}
