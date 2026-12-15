using System;
using UnityEngine;

namespace Suntukan
{
    public static class MainMenuView
    {
        public static readonly string[] Entries={"MAGLARO","MGA BAYANI","MGA KONTROL","MGA PAGPIPILIAN","LUMABAS"};
        static Texture2D white,logo,plaza,red,dark;
        static Texture2D[] icons;
        public static void Draw(int selected,bool interactive,Action<int> activate)
        {
            if(white==null){white=new Texture2D(1,1);white.SetPixel(0,0,Color.white);white.Apply();}
            if(logo==null)logo=Resources.Load<Sprite>("UI/ExamArt/SuntukanLogo")?.texture ?? Resources.Load<Texture2D>("UI/ExamArt/SuntukanLogo");
            if(plaza==null)plaza=Resources.Load<Sprite>("Midterm/PhilippinePlaza")?.texture;
            if(red==null)red=Resources.Load<Texture2D>("UI/ButtonRed");if(dark==null)dark=Resources.Load<Texture2D>("UI/ButtonDark");
            if(icons==null)icons=new[]{Resources.Load<Texture2D>("UI/IconPlay"),Resources.Load<Texture2D>("UI/IconRoster"),null,Resources.Load<Texture2D>("UI/IconOptions"),Resources.Load<Texture2D>("UI/IconExit")};
            if(plaza!=null)GUI.DrawTextureWithTexCoords(new Rect(0,0,1280,720),plaza,
                new Rect(.012f+.006f*Mathf.Sin(Time.unscaledTime*.22f),.01f,.97f,.98f));
            // Center the visible wordmark over the existing menu column.
            if(logo!=null)GUI.DrawTexture(new Rect(24,57,730,206),logo,ScaleMode.ScaleToFit,true);
            Fill(new Rect(171,316,431,302),new Color(.024f,.028f,.035f));
            var font=Resources.Load<Font>("UI/Fonts/NotoSerif-Bold");
            var style=new GUIStyle{font=font,fontSize=26,alignment=TextAnchor.MiddleLeft,wordWrap=false};style.normal.textColor=Color.white;
            var credit=new GUIStyle(style){fontSize=27,alignment=TextAnchor.MiddleCenter};
            credit.normal.textColor=new Color(.09f,.035f,.025f,1f);
            ReadableText.Draw(new Rect(42,274,690,35),"GAWA NI EZEKEL LIMJOCO",credit);
            for(int i=0;i<Entries.Length;i++)
            {
                Rect r=new Rect(174,319+i*59,426,55);var skin=selected==i?red:dark;
                if(skin!=null)GUI.DrawTexture(r,skin,ScaleMode.StretchToFill);else Fill(r,selected==i?Color.red:Color.black);
                if(icons[i]!=null)GUI.DrawTexture(new Rect(205,r.y+12,53,33),icons[i],ScaleMode.ScaleToFit);
                if(i==2){Fill(new Rect(211,r.y+18,43,24),Color.white);Fill(new Rect(214,r.y+21,37,18),Color.black);for(int k=0;k<4;k++)Fill(new Rect(219+k*8,r.y+26,4,4),Color.white);}
                ReadableText.Draw(new Rect(300,r.y+3,245,49),Entries[i],style);
                if(interactive && GUI.Button(r,GUIContent.none,GUIStyle.none))activate?.Invoke(i);
            }
        }
        static void Fill(Rect rect,Color color){GUI.color=color;GUI.DrawTexture(rect,white);GUI.color=Color.white;}
    }
}
