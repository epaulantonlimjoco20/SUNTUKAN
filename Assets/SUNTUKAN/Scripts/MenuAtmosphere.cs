using UnityEngine;
namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        static readonly Color MenuInk=new Color(.98f,.97f,.93f),MenuPencil=new Color(.78f,.81f,.85f),MenuPaper=new Color(.04f,.045f,.06f,.6f),MenuRust=new Color(.95f,.2f,.10f);
        Texture2D gymCleanBackdrop;
        bool MenuOnPaper=>false;
        void DrawMenuBackdrop()
        {
            if(gymCleanBackdrop==null)gymCleanBackdrop=Resources.Load<Sprite>("Midterm/PhilippinePlaza")?.texture;
            bool subdued=screen!=ScreenId.Title;
            if(gymCleanBackdrop!=null)GUI.DrawTextureWithTexCoords(new Rect(0,0,1280,720),gymCleanBackdrop,
                new Rect(.012f+.006f*Mathf.Sin(Time.unscaledTime*.22f),.01f,.97f,.98f));
            else if(mainMenuArt!=null)GUI.DrawTexture(new Rect(0,0,1280,720),mainMenuArt,ScaleMode.ScaleAndCrop);
            if(subdued)Fill(new Rect(0,0,1280,720),new Color(.005f,.009f,.025f,.57f));
        }
        Sprite MenuPortrait(FighterData fighter)=>fighter.menuPortrait!=null?fighter.menuPortrait:fighter.portrait;
        void PortraitView(Rect r,FighterData fighter,int palette,bool mirrored=false)
        {
            var sprite=PaletteLibrary.Get(MenuPortrait(fighter),palette);if(sprite==null)return;
            Rect uv=new Rect(0,0,1,1);float aspect=r.width/r.height,source=(float)sprite.texture.width/sprite.texture.height;
            if(source<aspect){float height=source/aspect;uv=new Rect(0,1-height,1,height);}
            else{float width=aspect/source;uv=new Rect((1-width)*.5f,0,width,1);}
            if(mirrored)uv=new Rect(uv.xMax,uv.y,-uv.width,uv.height);
            GUI.DrawTextureWithTexCoords(r,sprite.texture,uv);
        }
        void MenuText(Rect r,string text,int size=20,bool bold=false,Color? color=null,TextAnchor align=TextAnchor.MiddleLeft)
        {
            Color ink=color??MenuInk;var style=MakeStyle(size,ink,align,bold);
            style.hover.textColor=style.active.textColor=style.focused.textColor=ink;
            var outline=new GUIStyle(style);outline.normal.textColor=new Color(.01f,.012f,.02f,.98f);
            outline.hover.textColor=outline.active.textColor=outline.focused.textColor=outline.normal.textColor;
            Label(new Rect(r.x-1,r.y,r.width,r.height),text,outline);Label(new Rect(r.x+1,r.y,r.width,r.height),text,outline);
            Label(new Rect(r.x,r.y-1,r.width,r.height),text,outline);Label(new Rect(r.x,r.y+2,r.width,r.height),text,outline);Label(r,text,style);
        }
        void MenuFocus(Rect r,Color accent)
        {
            Border(r,accent,3);Border(Inset(r,4),new Color(1,1,1,.65f),1);
        }
        void NameRibbon(Rect r,string name,bool right=false)
        {
            HudPlate(r,new Color(.55f,.015f,.025f,.95f));Fill(new Rect(r.x+8,r.y+3,r.width-16,2),new Color(1,.34f,.2f));
            MenuText(Inset(r,8),name,36,true,Color.white,right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft);
        }
        void DrawTitle()
        {
            var titleLogo=Resources.Load<Sprite>("UI/ExamArt/SuntukanLogo")?.texture ?? Resources.Load<Texture2D>("UI/ExamArt/SuntukanLogo");
            const float centerX=640f;
            if(titleLogo!=null)GUI.DrawTexture(new Rect(centerX-369,114,738,214),titleLogo,ScaleMode.ScaleToFit,true);
            MenuText(new Rect(centerX-282.5f,323,565,39),"GAWA NI EZEKEL LIMJOCO",28,true,new Color(1,.84f,.52f),TextAnchor.MiddleCenter);
            Color glow=Color.Lerp(Color.white,new Color(1,.75f,.30f),.5f+.5f*Mathf.Sin(Time.unscaledTime*3));
            MenuText(new Rect(centerX-282.5f,426,565,68),"PINDUTIN UPANG MAGSIMULA",34,true,glow,TextAnchor.MiddleCenter);
            MenuText(new Rect(centerX-282.5f,498,565,35),"TIPAHAN O KONTROLER",18,true,MenuPencil,TextAnchor.MiddleCenter);
            if(GUI.Button(new Rect(centerX-300,405,600,150),GUIContent.none,GUIStyle.none))OpenMainFromTitle();
        }
        void OpenMainFromTitle(){screen=ScreenId.Main;menuIndex=0;ArcadeAudio.Play("confirm");}
    }
}
