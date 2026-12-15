using UnityEngine;

namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        void DrawCodePageFrame()
        {
            Color gold=new Color(1f,.69f,.29f),ink=new Color(.012f,.014f,.023f,.69f);
            Fill(new Rect(0,0,1280,720),ink);
            Border(new Rect(14,14,1252,692),gold,3);
            Border(new Rect(23,23,1234,674),new Color(.55f,.28f,.12f,.72f),1);
            Fill(new Rect(31,31,38,4),gold);Fill(new Rect(31,31,4,38),gold);
            Fill(new Rect(1211,31,38,4),gold);Fill(new Rect(1245,31,4,38),gold);
            Fill(new Rect(31,685,38,4),gold);Fill(new Rect(31,651,4,38),gold);
            Fill(new Rect(1211,685,38,4),gold);Fill(new Rect(1245,651,4,38),gold);
        }

        void CodePageFooter(string text)
        {
            MenuText(new Rect(42,674,1196,28),text,14,true,new Color(1f,.93f,.78f));
        }

        void DrawApprovedOptions()
        {
            DrawCodePageFrame();
            Header("SUNTUKAN / MGA PAGPIPILIAN","MGA PAGPIPILIAN");
            Fill(new Rect(125,162,1030,447),new Color(.014f,.016f,.026f,.91f));
            Border(new Rect(125,162,1030,447),new Color(.67f,.47f,.24f),2);
            var resolution=resolutions[resolutionIndex];
            string[] names={"BUONG TABING","LAKI NG TABING","LAKAS NG TUNOG",
                "PAGTUTUGMA NG LARAWAN","MUSIKA","TUNOG NG LABAN"};
            string[] values={fullScreen?"BUKAS":"SARADO",resolution.x+" × "+resolution.y,
                Mathf.RoundToInt(volume*100)+"%",vsync?"BUKAS":"SARADO",
                Mathf.RoundToInt(VoiceSettingsManager.Music*100)+"%",
                Mathf.RoundToInt(VoiceSettingsManager.Effects*100)+"%"};
            Color gold=new Color(1f,.74f,.34f),red=new Color(.87f,.12f,.09f);
            for(int row=0;row<6;row++)
            {
                Rect r=new Rect(139,171+row*70,1002,61);
                bool selected=menuIndex==row;
                Fill(r,selected?new Color(.40f,.035f,.030f,1f):new Color(.027f,.028f,.035f,1f));
                Border(r,selected?gold:new Color(.58f,.48f,.36f),selected?3:2);
                Fill(new Rect(r.x+12,r.y+13,33,31),selected?red:new Color(.13f,.13f,.14f));
                MenuText(new Rect(r.x+13,r.y+15,30,27),(row+1).ToString(),18,true,gold,
                    TextAnchor.MiddleCenter);
                MenuText(new Rect(r.x+62,r.y+5,520,47),names[row],22,true,Color.white);
                if(row==2 || row==4 || row==5)
                {
                    float amount=row==2?volume:row==4?VoiceSettingsManager.Music:VoiceSettingsManager.Effects;
                    Rect rail=new Rect(r.x+660,r.y+25,155,8);
                    Fill(rail,new Color(.27f,.27f,.29f));
                    Fill(new Rect(rail.x,rail.y,rail.width*Mathf.Clamp01(amount),rail.height),red);
                    Rect knob=new Rect(rail.x+rail.width*Mathf.Clamp01(amount)-6,rail.y-4,15,16);
                    Fill(knob,gold);Border(knob,Color.white,2);
                }
                MenuText(new Rect(r.x+824,r.y+5,165,47),values[row],20,true,Color.white,
                    TextAnchor.MiddleRight);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))
                {
                    menuIndex=row;
                    AdjustOption(row,1);
                }
            }
            Rect back=new Rect(80,625,255,49);
            Fill(back,menuIndex==6?new Color(.56f,.04f,.035f):new Color(.025f,.029f,.039f,.94f));
            Border(back,menuIndex==6?gold:new Color(.53f,.40f,.27f),2);
            MenuText(back,"BUMALIK",21,true,Color.white,TextAnchor.MiddleCenter);
            if(GUI.Button(back,GUIContent.none,GUIStyle.none))AdjustOption(6,1);
            CodePageFooter("KALIWA / KANAN: BAGUHIN ANG NAPILING TAKDA     PANGUMPIRMA: PUMILI     PINDUTANG PAMBALIK");
        }
    }
}
