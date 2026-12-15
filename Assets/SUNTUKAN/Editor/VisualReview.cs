#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
namespace Suntukan.Editor
{
    public static class VisualReview
    {
        static int step;
        static double next;
        static SuntukanGame game;
        static string file;
        public static void Run()
        {
            if(!EditorApplication.isPlaying)throw new Exception("Visual review requires Play Mode.");
            game=UnityEngine.Object.FindAnyObjectByType<SuntukanGame>();
            ConfigureView();step=-1;next=EditorApplication.timeSinceStartup+1;
            Directory.CreateDirectory("Tools/Reports/VisualV5");EditorApplication.update-=Tick;EditorApplication.update+=Tick;
        }
        public static void ConfigureView()
        {
            ConfigureView(1920,1080);
        }
        public static void ConfigureView(int width,int height)
        {
            try
            {
                var assembly=typeof(UnityEditor.Editor).Assembly;var sizes=assembly.GetType("UnityEditor.GameViewSizes");
                var singleton=typeof(ScriptableSingleton<>).MakeGenericType(sizes);
                object instance=singleton.GetProperty("instance",BindingFlags.Static|BindingFlags.Public|BindingFlags.FlattenHierarchy).GetValue(null);
                var group=sizes.GetMethod("GetGroup").Invoke(instance,new object[]{0});var groupType=group.GetType();
                var sizeType=assembly.GetType("UnityEditor.GameViewSize");var kind=assembly.GetType("UnityEditor.GameViewSizeType");
                object size=Activator.CreateInstance(sizeType,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new object[]{Enum.ToObject(kind,1),width,height,"SUNTUKAN REVIEW "+width+"x"+height},null);
                int count=(int)groupType.GetMethod("GetTotalCount").Invoke(group,null);groupType.GetMethod("AddCustomSize").Invoke(group,new[]{size});
                var view=EditorWindow.GetWindow(assembly.GetType("UnityEditor.GameView"));
                view.GetType().GetProperty("selectedSizeIndex",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic).SetValue(view,count);view.Repaint();
            }
            catch(Exception e){Debug.LogWarning("Review capture keeps current Game view: "+e.Message);}
        }
        static void Tick()
        {
            if(!EditorApplication.isPlaying || game==null){EditorApplication.update-=Tick;return;}
            if(EditorApplication.timeSinceStartup<next)return;
            if(file!=null){ScreenCapture.CaptureScreenshot(Path.GetFullPath("Tools/Reports/VisualV5/"+file+".png"));file=null;next=EditorApplication.timeSinceStartup+.5;return;}
            step++;
            if(step<8){game.ReviewRoster(step,false);file="roster-"+step;}
            else if(step==8){game.ReviewRoster(2,true);file="aegis-moves";}
            else if(step==9){game.ReviewMatch(1,2,0);file="shinra-aegis";}
            else if(step==10){game.ReviewMatch(5,0,1);file="titan-draven";}
            else if(step==11){game.ReviewMatch(3,6,2);file="jade-frost";}
            else if(step==12){game.ReviewMatch(4,7,9,true);file="tag-gorath-senji";}
            else if(step==13){game.ReviewMatch(0,0,1);file="mirror-draven";}
            else if(step<20){var menus=new[]{ScreenId.Main,ScreenId.Mode,ScreenId.Characters,ScreenId.Stages,ScreenId.Controls,ScreenId.Options};game.ReviewMenu(menus[step-14]);file="menu-"+menus[step-14].ToString().ToLowerInvariant();}
            else {EditorApplication.update-=Tick;File.WriteAllText("Tools/Reports/visual-review.txt","Captured eight profiles, move list, four match compositions, mirror palette and six menus in native Unity. Manual image review still required.");return;}
            next=EditorApplication.timeSinceStartup+1.5;
        }
    }
}
#endif
