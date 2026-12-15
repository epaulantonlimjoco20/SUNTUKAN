#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Suntukan.Editor
{
    public static class WindowsBuilder
    {
        [MenuItem("SUNTUKAN/Build Windows x64")]
        public static void Build()
        {
            Directory.CreateDirectory("Builds/Windows");
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes=new[]{"Assets/SUNTUKAN/Scenes/SUNTUKAN.unity"},
                locationPathName="Builds/Windows/SUNTUKAN.exe",target=BuildTarget.StandaloneWindows64,
                options=BuildOptions.None
            });
            Directory.CreateDirectory("Tools/Reports");
            File.WriteAllText("Tools/Reports/windows-build.txt",report.summary.result+" / errors="+report.summary.totalErrors+" / size="+report.summary.totalSize);
            using (var details = new StreamWriter("Tools/Reports/windows-build-messages.txt"))
                foreach (var step in report.steps)
                    foreach (var message in step.messages)
                        if (message.type == LogType.Error || message.type == LogType.Exception)
                            details.WriteLine(step.name + ": " + message.content);
            if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Windows build failed: "+report.summary.result);
            File.WriteAllText("Builds/Windows/BuildVersion.txt","SUNTUKAN - GAWA NI EZEKEL LIMJOCO\nMga bayani: Jose Rizal, Gabriela Silang, Andres Bonifacio, Lapulapu, Tandang Sora, Antonio Luna, Gregorio del Pilar, Emilio Aguinaldo.\n");
            const string fontLicense="Assets/SUNTUKAN/Resources/UI/Fonts/OFL.txt";
            if(File.Exists(fontLicense))File.Copy(fontLicense,"Builds/Windows/Silkscreen-OFL.txt",true);
            const string readingLicense="Assets/SUNTUKAN/Resources/UI/Fonts/ChakraPetch-OFL.txt";
            if(File.Exists(readingLicense))File.Copy(readingLicense,"Builds/Windows/ChakraPetch-OFL.txt",true);
            const string notoLicense="Assets/SUNTUKAN/Resources/UI/Fonts/Noto-OFL.txt";
            if(File.Exists(notoLicense))File.Copy(notoLicense,"Builds/Windows/Noto-OFL.txt",true);
            Debug.Log("SUNTUKAN Windows x64 build ready: Builds/Windows/SUNTUKAN.exe");
        }
    }
}
#endif
