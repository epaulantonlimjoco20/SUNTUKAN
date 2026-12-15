using UnityEngine;

namespace Suntukan
{
    [ExecuteAlways]
    public sealed class MenuEditorPreview : MonoBehaviour
    {
        void OnGUI()
        {
            if(Application.isPlaying)return;
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
            var before=GUI.matrix;
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2),Quaternion.identity,new Vector3(scale,scale,1));
            MainMenuView.Draw(0,false,null);GUI.matrix=before;
        }
    }
}
