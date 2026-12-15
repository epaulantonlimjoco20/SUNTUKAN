#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Suntukan.Editor
{
    public static class MidtermArtImport
    {
        [MenuItem("SUNTUKAN/Sharpen Current Hero Art")]
        public static void Configure()
        {
            string[] roots = {
                "Assets/SUNTUKAN/Resources/Midterm",
                "Assets/SUNTUKAN/Resources/UI/ExamArt"
            };
            int changed = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", roots))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null ||
                    importer.filterMode == FilterMode.Point &&
                    importer.textureCompression == TextureImporterCompression.Uncompressed &&
                    !importer.mipmapEnabled) continue;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
                changed++;
            }
            Debug.Log("SUNTUKAN: sharpened " + changed + " existing hero and stage textures.");
        }
    }
}
#endif
