using System;
using UnityEngine;

namespace Suntukan
{
    [Serializable] public sealed class DialogueEntry
    {
        public string id, characterId, category, subtitleText, spokenText, direction, targetId;
        public string emotionalDelivery, recordingStatus, intensity;
        public AudioClip clip;
        public int priority;
        public float cooldown=5, weight=1, minDelay, durationOverride;
        public bool interruptible=true, nonverbal;
        public bool Ready => clip!=null && clip.samples>0 && clip.length>0 && recordingStatus=="ready";
        public bool HasSubtitle => !nonverbal && category!="LightAttack" && category!="Hurt" && category!="HeavyAttack" && !string.IsNullOrEmpty(subtitleText);
    }
    [Serializable] public sealed class DialogueTurn { public string characterId,lineId; }
    [Serializable] public sealed class VoiceConversation
    {
        public string id,kind,firstId,secondId,stageRestriction,modeRestriction;
        public DialogueTurn[] turns;
        public bool Matches(string a,string b)=>a!=b && ((a==firstId && b==secondId)||(a==secondId && b==firstId));
    }
    [Serializable] public sealed class SpecialVoiceEvent { public string milestone,category,sfxCue; public bool requiresContact; }
    [Serializable] public sealed class SpecialVoiceTimeline { public string characterId; public SpecialVoiceEvent[] events; }
    [Serializable] public sealed class DialogueDocument
    {
        public int version;
        public DialogueEntry[] entries=Array.Empty<DialogueEntry>();
        public VoiceConversation[] conversations=Array.Empty<VoiceConversation>();
        public SpecialVoiceTimeline[] timelines=Array.Empty<SpecialVoiceTimeline>();
    }
    [Serializable] public sealed class VoiceParameters { public float stability=.5f,similarity_boost=.75f,speed=1; }
    [Serializable] public sealed class CategoryModel { public string category,modelId; }
    [Serializable] public sealed class VoiceIdentity
    {
        public string characterId,displayName,title,fightingStyle,specialMove,voiceId,voiceName,source,description,backstory;
        public string modelId,deliveryStyle,approvalStatus,configuredAt,notes,accentHex,processing;
        public int version=1;
        public float defaultVolume=1,combatFrequency=.5f;
        public VoiceParameters settings;
        public CategoryModel[] categoryModels;
        public string[] pronunciationDictionaries;
    }
    [Serializable] public sealed class VoiceIdentityDocument { public int version; public VoiceIdentity[] profiles; }
}
