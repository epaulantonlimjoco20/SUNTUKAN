#if UNITY_EDITOR
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Suntukan.Editor
{
    public sealed class VoicePreviewWindow : EditorWindow
    {
        CharacterVoiceProfile[] profiles=Array.Empty<CharacterVoiceProfile>();
        int selected,categoryIndex,lineIndex;
        Vector2 scroll;
        Vector2 pageScroll;
        string message="",approval="";
        [MenuItem("SUNTUKAN/Voices/Voice Studio")]
        public static void Open()=>GetWindow<VoicePreviewWindow>("SUNTUKAN Voice Studio");
        void OnEnable(){Refresh();FocusSelection();minSize=new Vector2(610,560);}
        void FocusSelection()
        {
            if(profiles.Length==0)return;
            var categories=profiles[selected].dialogue.Select(d=>d.category).Distinct().OrderBy(c=>c).ToArray();
            categoryIndex=Mathf.Max(0,Array.IndexOf(categories,"Selection"));lineIndex=0;
        }
        public static void OpenCharacter(string characterId)
        {
            var window=GetWindow<VoicePreviewWindow>("SUNTUKAN Voice Studio");window.Refresh();
            window.selected=Mathf.Max(0,Array.FindIndex(window.profiles,p=>p.CharacterId==characterId));window.FocusSelection();window.Show();
        }
        void Refresh(){profiles=Resources.LoadAll<CharacterVoiceProfile>("Voices/Profiles").OrderBy(p=>p.CharacterId).ToArray();selected=Mathf.Clamp(selected,0,Mathf.Max(0,profiles.Length-1));}
        void OnDisable()=>Stop();
        void OnGUI()
        {
            pageScroll=EditorGUILayout.BeginScrollView(pageScroll);
            try{DrawStudio();}finally{EditorGUILayout.EndScrollView();}
        }
        void DrawStudio()
        {
            EditorGUILayout.LabelField("SUNTUKAN / VOICE STUDIO",EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Local recordings only. Opening this window never generates audio. Missing recordings stay silent during gameplay.",MessageType.Info);
            if(GUILayout.Button("Import / validate local recordings")){VoiceAssetBuilder.Build();Refresh();}
            if(profiles.Length==0){EditorGUILayout.HelpBox("Profiles are not imported yet. Click Import above.",MessageType.Warning);return;}
            selected=EditorGUILayout.Popup("Character",selected,profiles.Select(p=>p.identity.displayName).ToArray());
            var profile=profiles[selected];var identity=profile.identity;
            var fighter=Resources.LoadAll<FighterData>("Fighters").FirstOrDefault(f=>VoiceContent.Id(f)==identity.characterId);
            if(fighter?.menuPortrait!=null)GUILayout.Label(fighter.menuPortrait.texture,GUILayout.Height(95),GUILayout.Width(95));
            EditorGUILayout.LabelField(identity.title,EditorStyles.boldLabel);
            EditorGUILayout.SelectableLabel("Voice: "+identity.voiceName+"\nID: "+identity.voiceId+" / "+identity.approvalStatus,GUILayout.Height(38));
            EditorGUILayout.LabelField(identity.description,EditorStyles.wordWrappedLabel);
            var categories=profile.dialogue.Select(d=>d.category).Distinct().OrderBy(c=>c).ToArray();
            categoryIndex=Mathf.Clamp(categoryIndex,0,categories.Length-1);
            categoryIndex=EditorGUILayout.Popup("Category",categoryIndex,categories);
            var entries=profile.dialogue.Where(d=>d.category==categories[categoryIndex]).ToArray();
            lineIndex=EditorGUILayout.Popup("Line",Mathf.Clamp(lineIndex,0,entries.Length-1),entries.Select(d=>d.id).ToArray());
            var line=entries[lineIndex];
            scroll=EditorGUILayout.BeginScrollView(scroll,GUILayout.Height(80));
            EditorGUILayout.LabelField(line.nonverbal?line.direction:line.spokenText,EditorStyles.wordWrappedLabel);EditorGUILayout.EndScrollView();
            EditorGUILayout.LabelField("Recording",line.recordingStatus+(line.clip!=null?" / "+line.clip.length.ToString("0.00")+" seconds":" / no audio file"));
            EditorGUILayout.BeginHorizontal();
            using(new EditorGUI.DisabledScope(!line.Ready))if(GUILayout.Button("Play existing recording"))Preview(line.clip);
            if(GUILayout.Button("Stop"))Stop();EditorGUILayout.EndHorizontal();
            EditorGUILayout.BeginHorizontal();
            if(GUILayout.Button("Check connection (read only)"))Run("check");
            if(GUILayout.Button("List accessible voices"))Run("list-voices");EditorGUILayout.EndHorizontal();
            if(GUILayout.Button("Prepare generation request / cost only"))Run("prepare --line "+line.id+" --auditions");
            approval=EditorGUILayout.TextField("Approved batch ID",approval);
            if(GUILayout.Button("Generate prepared line after exact approval"))
            {
                string batch="Tools/ElevenLabs/Batches/"+line.id.ToLowerInvariant()+".json";
                if(approval.Length!=64||!approval.All(Uri.IsHexDigit))message="Enter the exact authorized batch ID first. Preparation does not authorize spending.";
                else if(EditorUtility.DisplayDialog("Generate real ElevenLabs audio?","Only the exact prepared/authorized batch can run. Its credit cap is enforced by the production tool. This performs a paid generation request.","Generate authorized batch","Cancel"))
                    Run("generate --batch "+batch+" --approval "+approval+" --execute");
            }
            if(GUILayout.Button("Import an authorized manual recording"))
            {
                string file=EditorUtility.OpenFilePanel("Import authorized MP3 / WAV", "", "");
                if(!string.IsNullOrEmpty(file) && EditorUtility.DisplayDialog("Authorized recording","Confirm that this recording is authorized for this character and matches the displayed line. Existing recordings will be preserved.","Import","Cancel"))
                    Run("import-audio --line "+line.id+" --file \""+file+"\" --source manual-editor-import");
            }
            if(GUILayout.Button("Validate all imported recordings"))Run("validate-assets");
            if(GUILayout.Button("Validate voice configuration (offline)"))Run("validate-config");
            EditorGUILayout.HelpBox(message.Length>0?message:"Output is saved to Tools/Reports/voice-tool-output.txt. Run SETUP-VOICES.cmd once if SDK dependencies are missing.",MessageType.None);
        }
        void Run(string arguments)
        {
            string python=File.Exists("Tools/ElevenLabs/.venv/Scripts/python.exe")?Path.GetFullPath("Tools/ElevenLabs/.venv/Scripts/python.exe"):"python.exe";
            var start=new ProcessStartInfo(python,"\""+Path.GetFullPath("Tools/ElevenLabs/main.py")+"\" "+arguments)
            {WorkingDirectory=Path.GetFullPath("."),UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
            try
            {
                var process=new Process{StartInfo=start};
                process.Start();var output=process.StandardOutput.ReadToEndAsync();var errors=process.StandardError.ReadToEndAsync();
                message="Voice tool running. Existing gameplay is not blocked.";
                EditorApplication.CallbackFunction poll=null;
                poll=()=>
                {
                    if(!process.HasExited||!output.IsCompleted||!errors.IsCompleted)return;EditorApplication.update-=poll;
                    Directory.CreateDirectory("Tools/Reports");File.WriteAllText("Tools/Reports/voice-tool-output.txt",output.Result+errors.Result);
                    message=process.ExitCode==0?"Completed. See voice-tool-output.txt; local recordings refreshed.":"Tool stopped. See voice-tool-output.txt for the controlled error.";
                    process.Dispose();AssetDatabase.Refresh();VoiceAssetBuilder.Build();Refresh();Repaint();
                };
                EditorApplication.update+=poll;
            }
            catch{message="Could not start the development Python tool. Run SETUP-VOICES.cmd from the project folder.";}
        }
        static void Preview(AudioClip clip)
        {
            Stop();var audio=typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
            audio?.GetMethod("PlayPreviewClip",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic,null,new[]{typeof(AudioClip),typeof(int),typeof(bool)},null)?.Invoke(null,new object[]{clip,0,false});
        }
        static void Stop()
        {typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil")?.GetMethod("StopAllPreviewClips",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic)?.Invoke(null,null);}
    }
}
#endif
