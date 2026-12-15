#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Suntukan.Editor
{
    public static class CombatSfxAssetImporter
    {
        const string Root="Assets/SUNTUKAN/Resources/CombatSfx";
        public static void Configure()
        {
            if(!Directory.Exists(Root))throw new DirectoryNotFoundException("Combat effects are missing: "+Root);
            int count=0;
            foreach(string file in Directory.GetFiles(Root,"*.wav",SearchOption.AllDirectories))
            {
                string path=file.Replace('\\','/');
                var importer=AssetImporter.GetAtPath(path) as AudioImporter;
                if(importer==null)throw new IOException("Unity did not import combat audio: "+path);
                var settings=importer.defaultSampleSettings;
                if(settings.loadType!=AudioClipLoadType.DecompressOnLoad || settings.compressionFormat!=AudioCompressionFormat.PCM ||
                   !settings.preloadAudioData || importer.loadInBackground || !importer.forceToMono)
                {
                    settings.loadType=AudioClipLoadType.DecompressOnLoad;
                    settings.compressionFormat=AudioCompressionFormat.PCM;
                    settings.sampleRateSetting=AudioSampleRateSetting.PreserveSampleRate;
                    settings.preloadAudioData=true;
                    importer.defaultSampleSettings=settings;
                    importer.loadInBackground=false;
                    importer.forceToMono=true;
                    importer.SaveAndReimport();
                }
                count++;
            }
            if(count!=416)throw new IOException("Expected 416 character combat effects; found "+count);
        }
    }
}
#endif
