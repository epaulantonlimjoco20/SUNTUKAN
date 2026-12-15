#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Suntukan.Editor
{
    [InitializeOnLoad]
    public static class FirstOpenSetup
    {
        static FirstOpenSetup()
        {
            EditorApplication.delayCall += BuildIfNeeded;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode)
                    EditorApplication.delayCall += BuildIfNeeded;
            };
        }
        static void BuildIfNeeded()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorApplication.isCompiling || EditorApplication.isUpdating) { EditorApplication.delayCall += BuildIfNeeded; return; }
            if (System.IO.File.Exists("Assets/SUNTUKAN/Resources/Midterm/Portraits/01_Jose_Rizal.png")) return;
            ConfigureReferenceArtwork();
            const string fighter = "Assets/SUNTUKAN/Resources/Fighters/Draven.asset";
            const string scene = "Assets/SUNTUKAN/Scenes/SUNTUKAN.unity";
            var configuredFighter = AssetDatabase.LoadAssetAtPath<FighterData>(fighter);
            var configuredStage = AssetDatabase.LoadAssetAtPath<StageData>("Assets/SUNTUKAN/Resources/Stages/Stage01.asset");
            var configuredPrefab = AssetDatabase.LoadAssetAtPath<UnityEngine.GameObject>("Assets/SUNTUKAN/Resources/Fighter.prefab");
            if (System.IO.File.Exists("Assets/SUNTUKAN/Resources/ContentVersion.txt") && System.IO.File.ReadAllText("Assets/SUNTUKAN/Resources/ContentVersion.txt").Trim() == "12" &&
                configuredFighter != null && !string.IsNullOrEmpty(configuredFighter.ultimateName) && configuredFighter.idle != null && configuredFighter.idle.Length > 0 && configuredFighter.portrait != null && configuredFighter.menuPortrait != null && configuredFighter.motionVersion==11 &&
                configuredFighter.rosterArtwork != null && configuredFighter.victoryFrames != null && configuredFighter.victoryFrames.Length==3 &&
                configuredStage != null && configuredStage.artwork != null &&
                configuredPrefab != null && configuredPrefab.GetComponent<FighterController>() != null &&
                AssetDatabase.LoadAssetAtPath<SceneAsset>(scene) != null &&
                System.IO.File.ReadAllText(scene).Contains("Main Menu Artwork Preview"))
            {
                var active=EditorSceneManager.GetActiveScene();
                if (string.IsNullOrEmpty(active.path) && !active.isDirty && active.rootCount<=2)EditorSceneManager.OpenScene(scene);
                return;
            }
            UnityEngine.Debug.Log("SUNTUKAN setup: rebuilding the playable scene and imported content.");
            ProjectBuilder.Build();
            EditorSceneManager.OpenScene(scene);
        }
        public static void ConfigureReferenceArtwork()
        {
            const string uiRoot = "Assets/SUNTUKAN/Resources/UI/";
            string[] paths = AssetDatabase.FindAssets("t:Texture2D", new[] { uiRoot });
            foreach (string guid in paths)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                bool isMenu = path.EndsWith("/MainMenu.png") || path.EndsWith("/MainMenuPreview.png");
                if (importer == null ||
                    (importer.textureType == (isMenu ? TextureImporterType.Sprite : TextureImporterType.Default) &&
                     importer.filterMode == FilterMode.Point && importer.textureCompression == TextureImporterCompression.Uncompressed &&
                     !importer.mipmapEnabled && importer.maxTextureSize >= 2048)) continue;
                importer.textureType = isMenu ? TextureImporterType.Sprite : TextureImporterType.Default;
                if (isMenu) importer.spriteImportMode = SpriteImportMode.Single;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = 2048;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.SaveAndReimport();
            }
        }
    }
}
#endif
