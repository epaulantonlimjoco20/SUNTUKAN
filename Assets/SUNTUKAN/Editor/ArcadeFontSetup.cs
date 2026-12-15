#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace Suntukan.Editor
{
    [InitializeOnLoad]
    public static class ArcadeFontSetup
    {
        const string Folder="Assets/SUNTUKAN/Resources/UI/Fonts";
        static UnityWebRequest request;
        static int index;
        static readonly string[] Files={"OFL.txt","ChakraPetch-Bold.ttf","ChakraPetch-Regular.ttf"};
        static ArcadeFontSetup(){EditorApplication.delayCall+=Begin;}
        public static void EnsureFonts(){if(request==null)Begin();}
        static void Begin()
        {
            if(File.Exists(Folder+"/ChakraPetch-Bold.ttf") && File.Exists(Folder+"/ChakraPetch-Regular.ttf"))return;
            Directory.CreateDirectory(Folder);index=0;Download();EditorApplication.update+=Poll;
        }
        static void Download()
        {
            request=UnityWebRequest.Get("https://raw.githubusercontent.com/google/fonts/main/ofl/chakrapetch/"+Files[index]);
            request.timeout=30;request.SendWebRequest();
        }
        static void Poll()
        {
            if(request==null || !request.isDone)return;
            if(request.result!=UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("SUNTUKAN pixel font download: "+request.error);request.Dispose();request=null;EditorApplication.update-=Poll;return;
            }
            File.WriteAllBytes(Folder+"/"+(index==0?"ChakraPetch-OFL.txt":Files[index]),request.downloadHandler.data);request.Dispose();request=null;
            if(++index<Files.Length){Download();return;}
            EditorApplication.update-=Poll;AssetDatabase.Refresh();Debug.Log("SUNTUKAN: Chakra Petch display and reading fonts installed.");
        }
    }
}
#endif
