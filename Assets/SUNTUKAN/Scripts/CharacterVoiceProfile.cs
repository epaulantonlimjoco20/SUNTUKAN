using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Suntukan
{
    [CreateAssetMenu(menuName="SUNTUKAN/Character Voice Profile")]
    public sealed class CharacterVoiceProfile : ScriptableObject
    {
        public VoiceIdentity identity;
        public DialogueEntry[] dialogue=Array.Empty<DialogueEntry>();
        public AudioMixerGroup mixerGroup;
        public Color accent=Color.white;
        public string CharacterId=>identity==null?"":identity.characterId;
        Dictionary<string,List<DialogueEntry>> categories;
        public IReadOnlyList<DialogueEntry> Category(string category)
        {
            if(categories==null)
            {
                categories=new Dictionary<string,List<DialogueEntry>>(StringComparer.Ordinal);
                foreach(var line in dialogue)
                {
                    if(line.characterId!=CharacterId)continue;
                    if(!categories.TryGetValue(line.category,out var list))categories[line.category]=list=new List<DialogueEntry>();
                    list.Add(line);
                }
            }
            return categories.TryGetValue(category,out var result)?result:Array.Empty<DialogueEntry>();
        }
        public DialogueEntry Find(string id){foreach(var line in dialogue)if(line.id==id && line.characterId==CharacterId)return line;return null;}
        public void Invalidate()=>categories=null;
    }
    public static class VoiceContent
    {
        static Dictionary<string,CharacterVoiceProfile> profiles;
        static Dictionary<string,string> profilePaths;
        static DialogueDocument document;
        public static DialogueDocument Document { get { Ensure();return document; } }
        public static void Reload(){profiles=null;document=null;}
        static void Ensure()
        {
            if(profiles!=null)return;
            profiles=new Dictionary<string,CharacterVoiceProfile>(StringComparer.OrdinalIgnoreCase);
            profilePaths=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            var text=Resources.Load<TextAsset>("Voices/DialogueLibrary");
            document=text==null?new DialogueDocument():JsonUtility.FromJson<DialogueDocument>(text.text);
            var identities=Resources.Load<TextAsset>("Voices/VoiceIdentities");
            if(identities!=null)foreach(var identity in JsonUtility.FromJson<VoiceIdentityDocument>(identities.text).profiles)
                profilePaths[identity.characterId]="Voices/Profiles/"+identity.displayName;
        }
        public static CharacterVoiceProfile Profile(string characterId)
        {
            Ensure();if(string.IsNullOrEmpty(characterId))return null;
            if(profiles.TryGetValue(characterId,out var profile))return profile;
            if(!profilePaths.TryGetValue(characterId,out var path))return null;
            profile=Resources.Load<CharacterVoiceProfile>(path);
            if(profile!=null && !string.Equals(profile.CharacterId,characterId,StringComparison.OrdinalIgnoreCase))return null;
            profiles[characterId]=profile;return profile;
        }
        public static string Id(FighterData fighter)=>fighter==null?"":fighter.fighterName.ToLowerInvariant();
        public static VoiceConversation Conversation(string kind,string a,string b,string stage="",string mode="")
        {
            Ensure();foreach(var c in document.conversations)
                if(c.kind==kind && c.Matches(a,b) && (string.IsNullOrEmpty(c.stageRestriction)||c.stageRestriction==stage) &&
                    (string.IsNullOrEmpty(c.modeRestriction)||c.modeRestriction==mode))return c;
            return null;
        }
    }
}
