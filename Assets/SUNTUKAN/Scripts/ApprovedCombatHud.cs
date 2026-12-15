using UnityEngine;

namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        static Texture2D hitDiamond;
        void DrawApprovedCombatHUD()
        {
            if(examMatch==null || examMatch.Hero(0)==null)return;
            // Build the HUD from live panels and text. The artwork behind it
            // remains the actual match scene, with no baked HUD screenshot.
            // The flag starts just below this compact rail in the stage art.
            // A taller full-width HUD concealed its upper half.
            Fill(new Rect(0,0,1280,112),new Color(.015f,.018f,.035f,.72f));
            Fill(new Rect(0,110,1280,2),new Color(.94f,.63f,.22f,.95f));
            Color gold=new Color(1f,.76f,.33f),dark=new Color(.025f,.026f,.045f,1f);
            for(int side=0;side<2;side++)
            {
                bool right=side==1;
                Color accent=right?new Color(.15f,.53f,.92f):new Color(.88f,.10f,.09f);
                Rect panel=right?new Rect(786,10,340,99):new Rect(154,10,340,99);
                Fill(panel,dark);Border(panel,gold,2);
                Fill(new Rect(panel.x+4,panel.yMax-8,panel.width-8,5),accent);
                var hero=historicalHeroes[teamSelection[side,0]];
                Rect avatar=right?new Rect(1137,10,111,99):new Rect(31,10,111,99);
                Fill(avatar,dark);
                if(hero.Avatar!=null)GUI.DrawTexture(new Rect(avatar.x+4,avatar.y+4,
                    avatar.width-8,avatar.height-8),hero.Avatar,ScaleMode.ScaleAndCrop,true);
                Border(avatar,gold,3);
                float textX=right?panel.x+8:panel.x+12;
                TextAnchor align=right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
                MenuText(new Rect(textX,panel.y+3,panel.width-20,18),
                    right?"MANLALARO 2":"MANLALARO 1",13,true,accent,align);
                string name=examMatch.Hero(side).fighterName;
                MenuText(new Rect(textX,panel.y+18,panel.width-20,29),name,
                    name.Length>17?22:25,true,Color.white,align);
                string status=examMatch.Dizzy(side)?"NAHILO":
                    "MAGKASUNOD NA TAMA  "+examMatch.HudStreak(side)+" / 5";
                MenuText(new Rect(textX,panel.y+45,panel.width-20,19),status,
                    13,false,Color.white,align);
                for(int hit=0;hit<5;hit++)
                {
                    float cx=right?1090-hit*58:190+hit*58;
                    DrawHitDiamond(new Vector2(cx,88),hit<examMatch.HudStreak(side),accent,gold);
                }
            }
            Rect center=new Rect(540,3,200,106);
            HudPlate(center,new Color(.045f,.025f,.045f,.98f));
            Border(center,gold,3);
            Fill(new Rect(center.x+8,center.y+6,center.width-16,24),new Color(.44f,.04f,.035f));
            MenuText(new Rect(center.x+9,center.y+6,center.width-18,24),"SUNTUKAN",19,true,
                Color.white,TextAnchor.MiddleCenter);
            MenuText(new Rect(center.x+12,center.y+27,center.width-24,53),"5",43,true,gold,
                TextAnchor.MiddleCenter);
            MenuText(new Rect(center.x+12,center.y+78,center.width-24,22),"TAMA / HILO",15,true,
                Color.white,TextAnchor.MiddleCenter);
        }

        void DrawHitDiamond(Vector2 center,bool filled,Color accent,Color gold)
        {
            if(hitDiamond==null)
            {
                hitDiamond=new Texture2D(32,32,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};
                var pixels=new Color[32*32];
                for(int y=0;y<32;y++)for(int x=0;x<32;x++)
                    pixels[y*32+x]=Mathf.Abs(x-15.5f)+Mathf.Abs(y-15.5f)<=15.5f?
                        Color.white:Color.clear;
                hitDiamond.SetPixels(pixels);hitDiamond.Apply();
            }
            Color previous=GUI.color;
            GUI.color=gold;
            GUI.DrawTexture(new Rect(center.x-16,center.y-16,32,32),hitDiamond);
            GUI.color=filled?accent:new Color(.045f,.050f,.065f);
            GUI.DrawTexture(new Rect(center.x-11,center.y-11,22,22),hitDiamond);
            GUI.color=previous;
        }
    }
}
