using UnityEngine;

namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        void DrawApprovedRoster()
        {
            if(roster==null || roster.Length==0)return;
            DrawCodePageFrame();
            int index=Mathf.Clamp(rosterIndex,0,roster.Length-1);
            var fighter=roster[index];var hero=historicalHeroes[index];
            Color gold=new Color(1f,.72f,.28f),red=new Color(.90f,.19f,.13f);
            Fill(new Rect(67,93,257,479),new Color(.015f,.018f,.028f,.9f));
            Border(new Rect(67,93,257,479),new Color(.63f,.43f,.25f),2);

            // Replace every baked reference thumbnail with the actual icon
            // for that roster ID. Both menu input and mouse clicks use the
            // same SetRosterCharacter path.
            for(int i=0;i<roster.Length;i++)
            {
                Rect r=new Rect(80+i%2*132,100+i/2*118,110,106);
                Fill(r,new Color(.025f,.020f,.026f,.98f));
                if(historicalHeroes[i].Avatar!=null)
                    GUI.DrawTexture(new Rect(r.x+5,r.y+3,100,100),historicalHeroes[i].Avatar,
                        ScaleMode.ScaleAndCrop,true);
                Border(r,i==index?gold:new Color(.64f,.49f,.31f),i==index?4:2);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))SetRosterCharacter(i);
            }
            Fill(new Rect(1101,24,139,43),new Color(.024f,.025f,.032f,1f));
            MenuText(new Rect(1122,28,108,32),(index+1).ToString("00")+" / 08",19,true,
                Color.white,TextAnchor.MiddleRight);

            Rect portrait=new Rect(329,44,418,537);
            Fill(portrait,new Color(.028f,.026f,.035f,.92f));
            if(rosterSprites)
            {
                GUI.BeginGroup(portrait);
                DrawFighter(new Rect(-30,0,478,530),fighter,0,true);
                GUI.EndGroup();
            }
            else if(hero.Portrait!=null)
                GUI.DrawTexture(new Rect(336,49,404,526),hero.Portrait,ScaleMode.ScaleToFit,true);
            Border(portrait,new Color(.74f,.44f,.21f,.75f),2);
            Fill(new Rect(119,39,206,54),new Color(.024f,.025f,.032f,.95f));
            Fill(new Rect(329,37,170,9),new Color(.024f,.025f,.032f,.95f));
            MenuText(new Rect(133,41,185,24),"SUNTUKAN",18,true,gold);
            MenuText(new Rect(133,64,185,25),"MGA BAYANI",18,true,Color.white);

            Rect info=new Rect(753,77,495,502);
            Fill(info,new Color(.026f,.027f,.035f,1f));
            Border(info,new Color(.65f,.42f,.23f,.65f),2);
            string[] tabs={"TALA NG BAYANI","PARAAN NG LABAN"};
            for(int tab=0;tab<2;tab++)
            {
                Rect r=new Rect(772+tab*229,87,219,35);
                bool chosen=rosterMoves==(tab==1);
                Fill(r,chosen?new Color(.42f,.035f,.035f,.9f):new Color(.035f,.035f,.044f,.9f));
                Border(r,chosen?red:new Color(.48f,.38f,.27f),2);
                MenuText(r,tabs[tab],16,true,chosen?Color.white:new Color(.80f,.78f,.72f),
                    TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))rosterMoves=tab==1;
            }
            MenuText(new Rect(774,132,460,51),fighter.fighterName,
                fighter.fighterName.Length>19?32:40,true,Color.white);
            Fill(new Rect(773,187,463,4),red);
            MenuText(new Rect(783,194,447,30),hero.Subtitle,18,true,gold);
            if(!rosterMoves)
            {
                MenuText(new Rect(780,232,447,124),hero.Description,19,false,Color.white,
                    TextAnchor.UpperLeft);
                Fill(new Rect(778,365,451,2),gold);
                MenuText(new Rect(779,378,445,38),"PARAAN NG LABAN",24,true,gold);
                MenuText(new Rect(786,429,435,31),"SUNTOK NANG TUWID",22,true,Color.white);
                MenuText(new Rect(786,468,435,62),"Limang magkakasunod na tama ang nakahihilo.",
                    18,false,Color.white,TextAnchor.UpperLeft);
                MenuText(new Rect(786,535,435,33),"ITULAK SA IMBURNAL UPANG MANALO",17,true,gold);
            }
            else
            {
                string[] action={"KALIWA / KANAN","SUNTOK NANG TUWID","LIMANG TAMA","PAGKAHULOG"};
                string[] detail={"Lumapit o umiwas sa kalaban.","Itulak ang kalaban nang isang hakbang.",
                    "Mahihilo ang kalaban sa ikalimang tama.","Ang mahulog sa imburnal ay talo."};
                for(int row=0;row<4;row++)
                {
                    float y=245+row*80;
                    MenuText(new Rect(784,y,440,31),action[row],21,true,gold);
                    MenuText(new Rect(784,y+32,440,35),detail[row],17,false,Color.white);
                    Fill(new Rect(782,y+71,442,1),new Color(.65f,.42f,.23f,.55f));
                }
            }
            Rect imageTab=new Rect(334,586,218,47),spriteTab=new Rect(560,586,229,47);
            Fill(new Rect(329,582,510,54),new Color(.023f,.023f,.030f,1f));
            DrawApprovedViewTab(imageTab,"LARAWAN",!rosterSprites);
            DrawApprovedViewTab(spriteTab,"ANYONG GALAW",rosterSprites);
            if(GUI.Button(imageTab,GUIContent.none,GUIStyle.none))SetRosterView(false);
            if(GUI.Button(spriteTab,GUIContent.none,GUIStyle.none))SetRosterView(true);
            Rect back=new Rect(75,650,245,47);
            Fill(back,new Color(.035f,.028f,.034f,.96f));Border(back,gold,2);
            MenuText(back,"BUMALIK",20,true,Color.white,TextAnchor.MiddleCenter);
            MenuText(new Rect(342,652,876,42),
                "KALIWA / KANAN: BAYANI    ITAAS / IBABA: LARAWAN O GALAW    PANGUMPIRMA: TALA O PARAAN",
                14,true,Color.white,TextAnchor.MiddleCenter);
            if(GUI.Button(back,GUIContent.none,GUIStyle.none))
            {
                screen=ScreenId.Main;
                menuIndex=1;
                ArcadeAudio.Play("move");
            }
        }
        void DrawApprovedViewTab(Rect r,string label,bool chosen)
        {
            Fill(r,chosen?new Color(.62f,.055f,.035f,1f):new Color(.02f,.022f,.031f,1f));
            Border(r,chosen?new Color(1f,.73f,.30f):new Color(.63f,.50f,.37f),2);
            MenuText(r,label,20,true,Color.white,TextAnchor.MiddleCenter);
        }
    }
}
