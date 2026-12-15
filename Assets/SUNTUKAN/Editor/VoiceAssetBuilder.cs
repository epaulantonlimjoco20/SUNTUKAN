#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace Suntukan.Editor
{
#pragma warning disable CS0649 // These DTO fields are assigned by Unity JsonUtility.
    [Serializable] sealed class RecordingRecord
    {
        public string line_id,character_id,voice_id,model_id,spoken_text,cache_key,path,status,sha256;
        public int voice_version;
        public float duration;
    }
    [Serializable] sealed class RecordingDocument { public RecordingRecord[] records=Array.Empty<RecordingRecord>(); }
    [Serializable] sealed class RecordingKey { public string id,key; }
    [Serializable] sealed class RecordingKeys { public RecordingKey[] entries=Array.Empty<RecordingKey>(); }
    [Serializable] sealed class PerformanceApprovedRecord
    {
        public string line_id,character_id,voice_id,model_id,spoken_text,path,sha256,status;
        public int performance_version;
    }
    [Serializable] sealed class PerformanceApprovedDocument { public PerformanceApprovedRecord[] records=Array.Empty<PerformanceApprovedRecord>(); }
    [Serializable] sealed class VoiceGenerationSession { public bool active;public int pid; }
#pragma warning restore CS0649
    [InitializeOnLoad]
    public static class VoiceAssetBuilder
    {
        const string Folder="Assets/SUNTUKAN/Resources/Voices";
        static bool building;
        public static bool IsBuilding=>building;
        static VoiceAssetBuilder(){EditorApplication.delayCall+=Build;}
        [MenuItem("SUNTUKAN/Voices/Import and Validate Local Recordings")]
        public static void Build()
        {
            if(building || EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling)return;
            building=true;
            try
            {
            // The production tool exports checkpoints; rebuild profile references after the serial batch finishes.
            const string sessionFile="Tools/ElevenLabs/generation_session.json";
            if(File.Exists(sessionFile))
            {
                try
                {
                    var session=JsonUtility.FromJson<VoiceGenerationSession>(File.ReadAllText(sessionFile));
                    if(session.active && !System.Diagnostics.Process.GetProcessById(session.pid).HasExited)return;
                }
                catch(ArgumentException){} // A crashed producer leaves a stale PID; import its completed recordings.
            }
            if(!File.Exists(Folder+"/DialogueLibrary.json")||!File.Exists(Folder+"/VoiceIdentities.json"))return;
            var dialogue=JsonUtility.FromJson<DialogueDocument>(File.ReadAllText(Folder+"/DialogueLibrary.json"));
            var identities=JsonUtility.FromJson<VoiceIdentityDocument>(File.ReadAllText(Folder+"/VoiceIdentities.json"));
            var manifest=File.Exists(Folder+"/RecordingManifest.json")?JsonUtility.FromJson<RecordingDocument>(File.ReadAllText(Folder+"/RecordingManifest.json")):new RecordingDocument();
            var keys=File.Exists(Folder+"/RecordingKeys.json")?JsonUtility.FromJson<RecordingKeys>(File.ReadAllText(Folder+"/RecordingKeys.json")):new RecordingKeys();
            var approved=File.Exists(Folder+"/PerformanceApproved.json")?JsonUtility.FromJson<PerformanceApprovedDocument>(File.ReadAllText(Folder+"/PerformanceApproved.json")):new PerformanceApprovedDocument();
            Directory.CreateDirectory(Folder+"/Profiles");int ready=0;var warnings=new System.Collections.Generic.List<string>();
            foreach(var identity in identities.profiles)
            {
                string path=Folder+"/Profiles/"+identity.displayName+".asset";
                var profile=AssetDatabase.LoadAssetAtPath<CharacterVoiceProfile>(path);
                if(profile==null){profile=ScriptableObject.CreateInstance<CharacterVoiceProfile>();AssetDatabase.CreateAsset(profile,path);}
                profile.identity=identity;ColorUtility.TryParseHtmlString(identity.accentHex,out profile.accent);
                profile.dialogue=dialogue.entries.Where(line=>line.characterId==identity.characterId).ToArray();
                foreach(var line in profile.dialogue)
                {
                    if(!VoiceEventPolicy.Allows(line))
                    {
                        line.clip=null;line.recordingStatus="retired";
                        continue;
                    }
                    var overrideRecord=approved.records.FirstOrDefault(r=>r.line_id==line.id && r.status=="approved" &&
                        r.character_id==line.characterId && r.voice_id==identity.voiceId && r.spoken_text==line.spokenText);
                    if(overrideRecord==null && !line.nonverbal && identity.approvalStatus=="approved")
                        overrideRecord=approved.records.FirstOrDefault(r=>r.status=="approved" &&
                            r.character_id==line.characterId && r.voice_id==identity.voiceId && r.spoken_text==line.spokenText);
                    if(overrideRecord!=null)
                    {
                        if(!SafeAudioPath(overrideRecord.path) ||
                           !File.Exists(overrideRecord.path) || string.IsNullOrEmpty(overrideRecord.sha256) ||
                           Hash(overrideRecord.path)!=overrideRecord.sha256)
                        {line.recordingStatus="corrupt";warnings.Add(line.id+": approved performance failed validation");continue;}
                        AssetDatabase.ImportAsset(overrideRecord.path,ImportAssetOptions.ForceSynchronousImport);
                        line.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(overrideRecord.path);
                        line.recordingStatus=line.clip!=null && line.clip.samples>0?"ready":"decode_failed";
                        if(line.Ready)ready++;else warnings.Add(line.id+": approved performance failed to decode");
                        continue;
                    }
                    var record=manifest.records.FirstOrDefault(r=>r.line_id==line.id);
                    if(record==null)continue;
                    var key=keys.entries.FirstOrDefault(k=>k.id==line.id);
                    if(key==null || record.cache_key!=key.key || record.spoken_text!=line.spokenText ||
                        record.voice_id!=identity.voiceId || record.voice_version!=identity.version)
                    {line.recordingStatus="outdated";warnings.Add(line.id+": outdated identity, delivery or transcript");continue;}
                    if(!SafeAudioPath(record.path) || !File.Exists(record.path))
                    {line.recordingStatus="missing";warnings.Add(line.id+": missing or invalid path");continue;}
                    if(string.IsNullOrEmpty(record.sha256)||Hash(record.path)!=record.sha256)
                    {line.recordingStatus="corrupt";warnings.Add(line.id+": recording hash differs");continue;}
                    AssetDatabase.ImportAsset(record.path,ImportAssetOptions.ForceSynchronousImport);
                    var importer=AssetImporter.GetAtPath(record.path) as AudioImporter;
                    if(importer!=null)
                    {
                        var settings=importer.defaultSampleSettings;
                        var load=record.duration<8?AudioClipLoadType.DecompressOnLoad:AudioClipLoadType.CompressedInMemory;
                        if(settings.loadType!=load||!importer.forceToMono)
                        {settings.loadType=load;settings.quality=.85f;importer.defaultSampleSettings=settings;importer.forceToMono=true;importer.SaveAndReimport();}
                    }
                    line.clip=AssetDatabase.LoadAssetAtPath<AudioClip>(record.path);
                    line.recordingStatus=line.clip!=null && line.clip.samples>0?"ready":"decode_failed";
                    if(line.Ready)ready++;else warnings.Add(line.id+": Unity audio decode failed");
                }
                profile.Invalidate();EditorUtility.SetDirty(profile);
            }
            AssetDatabase.SaveAssets();VoiceContent.Reload();Directory.CreateDirectory("Tools/Reports");
            int menuTotal=dialogue.entries.Count(VoiceEventPolicy.Allows);
            int menuReady=dialogue.entries.Count(line=>VoiceEventPolicy.Allows(line)&&line.Ready);
            File.WriteAllText("Tools/Reports/unity-voice-import.txt",identities.profiles.Length+" profiles / "+dialogue.entries.Length+
                " dialogue entries / "+ready+" actual AudioClips / "+menuReady+" of "+menuTotal+
                " allowed menu and victory clips ready\n"+string.Join("\n",warnings));
            }
            finally { building=false; }
        }
        public static bool SafeAudioPath(string path)
        {
            if(string.IsNullOrEmpty(path))return false;
            string full=Path.GetFullPath(path),root=Path.GetFullPath("Assets/Audio/Voices")+Path.DirectorySeparatorChar;
            return full.StartsWith(root,StringComparison.OrdinalIgnoreCase) && (full.EndsWith(".mp3",StringComparison.OrdinalIgnoreCase)||full.EndsWith(".wav",StringComparison.OrdinalIgnoreCase));
        }
        static string Hash(string path)
        {using(var hash=SHA256.Create())using(var stream=File.OpenRead(path))return BitConverter.ToString(hash.ComputeHash(stream)).Replace("-","").ToLowerInvariant();}
    }
    public sealed class VoiceRecordingImporter : AssetPostprocessor
    {
        static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] from)
        {
            if(VoiceAssetBuilder.IsBuilding)return;
            if(imported.Concat(deleted).Concat(moved).Any(path=>
                (path.StartsWith("Assets/Audio/Voices/")&&(path.EndsWith(".mp3")||path.EndsWith(".wav"))) ||
                (path.StartsWith("Assets/SUNTUKAN/Resources/Voices/")&&path.EndsWith(".json"))))
                EditorApplication.delayCall+=VoiceAssetBuilder.Build;
        }
    }
}
#endif
