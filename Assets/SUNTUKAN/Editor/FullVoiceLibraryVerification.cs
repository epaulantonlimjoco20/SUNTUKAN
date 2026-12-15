#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Suntukan.Editor
{
    public static class FullVoiceLibraryVerification
    {
        [MenuItem("SUNTUKAN/Voices/Validate Complete Recorded Library")]
        public static void Run()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Stop Play Mode before importing the full library.");
            VoiceAssetBuilder.Build();VoiceContent.Reload();
            var profiles=Resources.LoadAll<CharacterVoiceProfile>("Voices/Profiles");
            var results=new System.Collections.Generic.List<string>();int ready=0,nonverbal=0;
            foreach(var profile in profiles)
            {
                foreach(var line in profile.dialogue)
                {
                    if(!line.Ready){results.Add("MISSING: "+line.id+" / "+line.recordingStatus);continue;}
                    if(line.characterId!=profile.CharacterId||line.clip.length<=0||line.clip.samples<=0)throw new Exception("Invalid voice identity/audio: "+line.id);
                    if(!VoiceAssetBuilder.SafeAudioPath(AssetDatabase.GetAssetPath(line.clip)))throw new Exception("Invalid voice asset path: "+line.id);
                    ready++;if(line.nonverbal)nonverbal++;
                    results.Add("PASS: "+line.id+" / "+line.clip.length.ToString("0.000")+" s / "+AssetDatabase.GetAssetPath(line.clip));
                }
            }
            int expected=VoiceContent.Document.entries.Length;
            results.Add("TOTAL: "+profiles.Length+" profiles / "+ready+" ready of "+expected+" entries / "+nonverbal+" nonverbal clips");
            results.Add("REVIEW: Automated decode/association checks do not certify acting or whether each experimental nonverbal tag was performed correctly.");
            Directory.CreateDirectory("Tools/Reports");File.WriteAllLines("Tools/Reports/unity-full-voice-library.txt",results);
            if(profiles.Length!=8||ready!=expected||nonverbal!=52)throw new Exception("Full voice library is incomplete. See unity-full-voice-library.txt.");
        }
    }
}
#endif
