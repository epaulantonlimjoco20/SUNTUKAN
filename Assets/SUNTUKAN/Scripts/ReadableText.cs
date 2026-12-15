using UnityEngine;

namespace Suntukan
{
    public static class ReadableText
    {
        public static string Normalize(string s) => (s??"").Replace('\u2014','-').Replace('\u2013','-').Replace('\u2022','/').Replace('\u25b6','>').Replace('\u25c0','<').Replace("\u221e","INF").Replace('\u25cf','*').Replace('\u25cb','-').Replace('\u2713','!');
        public static void Draw(Rect rect,string text,GUIStyle style)
        {
            text=FilipinoText.Translate(text);
            if(style.font==null){PixelText.Draw(rect,text,style);return;}
            text=Normalize(text);
            var fitted=new GUIStyle(style){fontStyle=FontStyle.Normal,padding=new RectOffset(),clipping=TextClipping.Clip};
            var content=new GUIContent(text);
            while(fitted.fontSize>16 && fitted.CalcHeight(content,rect.width)>rect.height)fitted.fontSize--;
            GUI.Label(rect,content,fitted);
        }
    }
}
