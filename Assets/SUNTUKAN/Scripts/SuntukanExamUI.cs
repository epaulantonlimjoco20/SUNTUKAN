using UnityEngine;

namespace Suntukan
{
    // Filipino presentation for the original title, selection, stage and
    // results flow. Existing menu art, cards, sounds and ten stage assets stay.
    public sealed partial class SuntukanGame
    {
        void DrawExamMain()
        {
            if(mainMenuArt!=null) GUI.DrawTexture(new Rect(0,0,1280,720),mainMenuArt,ScaleMode.StretchToFill);
            Fill(new Rect(171,316,431,302),new Color(.024f,.028f,.035f));
            string[] entries={"MAGLARO","MGA BAYANI","MGA KONTROL","MGA PAGPIPILIAN","LUMABAS"};
            for(int i=0;i<entries.Length;i++)
            {
                Rect r=new Rect(174,319+i*59,426,55);
                var skin=menuIndex==i?buttonRed:buttonDark;
                if(skin!=null) GUI.DrawTexture(r,skin,ScaleMode.StretchToFill);
                else {Fill(r,menuIndex==i?new Color(.5f,0,0):new Color(.04f,.04f,.04f));Border(r,Color.gray,3);}
                if(menuIcons!=null && menuIcons[i]!=null && i!=2) GUI.DrawTexture(new Rect(205,r.y+12,53,33),menuIcons[i],ScaleMode.ScaleToFit);
                Label(new Rect(300,r.y+6,245,44),entries[i],MakeStyle(29,Color.white,TextAnchor.MiddleLeft,true));
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)) ActivateMain(i);
            }
            Fill(new Rect(785,604,446,61),new Color(.01f,.02f,.05f,.9f));
            Label(new Rect(790,610,438,45),"SUNTUKAN: LIKHA NI EZEKEL LIMJOCO",MakeStyle(19,Color.white,TextAnchor.MiddleCenter,true));
        }
        void UpdateExamControls()
        {
            if (!InputRouter.MenuBack() && !InputRouter.MenuConfirm()) return;
            screen = previousMenu == "Pause" ? ScreenId.Pause : ScreenId.Main;
            menuIndex = previousMenu == "Pause" ? 1 : 2;
        }

        void DrawHeroRoster()
        {
            if (roster == null || roster.Length == 0) return;
            int current=Mathf.Clamp(rosterIndex,0,roster.Length-1);
            var hero=historicalHeroes[current];
            MenuText(new Rect(52,28,440,30),"SUNTUKAN / MGA BAYANI",19,true);
            MenuText(new Rect(52,69,455,60),hero.Name,47,true);
            MenuText(new Rect(56,128,450,30),hero.Subtitle,18,true,MenuRust);
            Rect gallery=new Rect(60,164,438,432);
            Fill(gallery,new Color(.015f,.02f,.035f,.7f));
            if(rosterSprites) Preview(gallery,current,0);
            else if(rosterSheets[current]!=null) GUI.DrawTexture(gallery,rosterSheets[current],ScaleMode.ScaleToFit,true);
            for(int view=0;view<2;view++)
            {
                Rect r=new Rect(60+view*224,607,214,31);bool active=rosterSprites==(view==1);
                Fill(r,active?new Color(.54f,.025f,.02f,.92f):MenuPaper);
                Fill(new Rect(r.x,r.yMax-2,r.width,2),active?new Color(1,.66f,.25f):MenuPencil);
                MenuText(r,view==0?"LARAWAN":"ANYONG GALAW",18,true,active?Color.white:MenuPencil,TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))SetRosterView(view==1);
            }
            MenuText(new Rect(475,27,80,29),(current+1).ToString("00")+" / 08",17,true);
            Fill(new Rect(567,86,660,478),new Color(.01f,.015f,.03f,.70f));
            MenuText(new Rect(590,105,600,40),"TALA NG BAYANI",25,true,MenuRust);
            MenuText(new Rect(590,161,600,110),hero.Description,24,false,MenuInk,TextAnchor.UpperLeft);
            MenuText(new Rect(590,304,600,30),"KILALA BILANG",17,true,MenuPencil);
            MenuText(new Rect(590,340,600,74),hero.Subtitle,27,true,MenuInk);
            Fill(new Rect(590,431,605,1),new Color(.43f,.28f,.15f,.35f));
            MenuText(new Rect(590,447,600,35),"SUNTOK NANG TUWID",25,true,MenuRust);
            MenuText(new Rect(590,489,600,60),"Limang magkasunod na tama ang nakahihilo.",21,false,MenuInk);
            for(int i=0;i<roster.Length;i++)
            {
                Rect r=new Rect(52+i*146,654,134,30);bool selected=i==current;
                if(selected){Fill(r,MenuPaper);Fill(new Rect(r.x,r.yMax-3,r.width,3),MenuRust);}
                MenuText(new Rect(r.x+5,r.y+1,r.width-10,27),roster[i].fighterName,14,true,selected?MenuInk:new Color(1,.95f,.83f),TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))SetRosterCharacter(i);
            }
            Footer("KALIWA / KANAN: LUMIPAT     ITAAS / IBABA: LARAWAN O GALAW     ESC: BUMALIK");
        }
        void DrawExamMode()
        {
            Header("01 / URI NG LABAN","PUMILI NG LABAN");
            for (int i=0;i<2;i++)
            {
                Rect r=new Rect(100+i*600,180,480,410);
                Fill(r,new Color(.025f,.03f,.05f,.96f)); Border(r,menuIndex==i?Color.red:Color.gray,4);
                Preview(new Rect(r.x+35,r.y+24,170,220),0,0);
                Preview(new Rect(r.x+270,r.y+24,170,220),i==0?1:5,0);
                Label(new Rect(r.x+174,r.y+70,132,65),"1:1",huge);
                if (ArcadeButton(new Rect(r.x+12,r.y+268,456,72),i==0?"LABAN SA KOMPYUTER":"DALAWANG MANLALARO",menuIndex==i,Color.red)) ChooseMode(i==1);
                Label(new Rect(r.x+25,r.y+350,430,50),i==0?"Isang manlalaro laban sa kompyuter.":"Dalawang manlalaro sa iisang tabing.",body);
            }
            Footer();
        }
        void DrawExamCharacters()
        {
            Header("02 / MGA BAYANI","PUMILI NG BAYANI");
            for(int side=0;side<2;side++)
            {
                int selected=characterCursor[side];float x=side==0?20:970;
                Fill(new Rect(x,145,290,490),new Color(.015f,.02f,.03f,.9f));
                Label(new Rect(x+15,155,260,36),side==0?"MANLALARO 1":mode==MatchMode.Local?"MANLALARO 2":"KOMPYUTER",subtitle);
                Preview(new Rect(x-110,205,510,310),selected,SelectionPalette(side,selected));
                Label(new Rect(x+10,520,270,45),roster[selected].fighterName,MakeStyle(26,Color.white,TextAnchor.MiddleCenter,true));
                Label(new Rect(x+10,570,270,50),pickCount[side]>0?"NAPILI NA":"PUMILI NG BAYANI",body);
            }
            for(int i=0;i<roster.Length;i++)
            {
                Rect r=new Rect(340+i%4*153,211+i/4*175,140,156);
                if(historicalHeroes[i].Avatar!=null)
                    GUI.DrawTexture(new Rect(r.x+3,r.y+3,134,109),historicalHeroes[i].Avatar,ScaleMode.ScaleToFit,true);
                Fill(new Rect(r.x,r.y+111,140,45),new Color(.025f,.03f,.035f));
                Label(new Rect(r.x+4,r.y+113,132,42),roster[i].fighterName,MakeStyle(15,Color.white,TextAnchor.MiddleCenter,true));
                Border(r,new Color(.3f,.3f,.3f),2);
                if(characterCursor[0]==i) Border(r,new Color(1,.2f,.1f),4);
                if(characterCursor[1]==i) Border(new Rect(r.x+5,r.y+5,r.width-10,r.height-10),new Color(.1f,.7f,1),3);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)) PickChampion(pickCount[0]<1?0:1,i);
            }
            Label(new Rect(330,597,620,65),"MANLALARO 1: "+(pickCount[0]>0?roster[teamSelection[0,0]].fighterName:"PUMILI")+"\nMANLALARO 2: "+
                (pickCount[1]>0?roster[teamSelection[1,0]].fighterName:"PUMILI"),centered);
            Footer("M1: A / D AT PANGUMPIRMA     M2: KALIWA / KANAN AT KANANG PANG-ANGAT");
        }
        void DrawExamStages()
        {
            Header("03 / MGA LARANGAN","PUMILI NG LARANGAN");
            for(int i=0;i<arenas.Length;i++)
            {
                Rect card=new Rect(30+i%5*245,146+i/5*202,225,182);
                Art(new Rect(card.x+4,card.y+4,217,112),arenas[i].preview);
                Fill(new Rect(card.x,card.y+114,225,68),new Color(.012f,.018f,.046f,.97f));
                Border(card,stageCursor==i?new Color(1,.68f,.14f):new Color(.19f,.24f,.32f),stageCursor==i?4:2);
                Label(new Rect(card.x+9,card.y+119,209,37),arenas[i].stageName,MakeStyle(16,Color.white,TextAnchor.MiddleLeft,true));
                Label(new Rect(card.x+9,card.y+154,210,25),"DALAWANG BUTAS",small);
                if(GUI.Button(card,GUIContent.none,GUIStyle.none)){stageCursor=i;PickStage(i);}
            }
            if(ArcadeButton(new Rect(30,557,225,78),"?  BUNUTAN",stageCursor==10,new Color(1,.45f,.08f))){stageCursor=10;PickStage(10);}
            Fill(new Rect(275,557,973,79),new Color(.03f,.05f,.1f,.95f));
            var chosen=stageCursor<arenas.Length?arenas[stageCursor]:null;
            Label(new Rect(295,563,933,67),chosen==null?"Pantay ang pagkakataon ng bawat larangan sa bunutan.":chosen.atmosphere,body);
            Footer();
        }
        void DrawExamRandom()
        {
            Header("BUNUTAN NG LARANGAN","PINILING LARANGAN");
            Art(new Rect(228,165,825,424),arenas[Mathf.Clamp(selectedStage,0,arenas.Length-1)].artwork);
            Border(new Rect(228,165,825,424),new Color(1,.7f,.18f),7);
            Fill(new Rect(228,515,825,74),new Color(.025f,.03f,.07f,.96f));
            Label(new Rect(250,523,780,57),transitionClock>.65f?"???  "+arenas[selectedStage].stageName:arenas[resolvedStage].stageName,huge);
            Footer("IISA ANG LARANGAN HANGGANG MATAPOS ANG LABAN");
        }
        void DrawExamVS()
        {
            Header("SUSUNOD NA LABAN","HUMANDA");
            for(int side=0;side<2;side++)
            {
                int index=teamSelection[side,0];int palette=side==1 && index==teamSelection[0,0]?1:0;
                float x=side==0?70:820;
                Preview(new Rect(x-70,185,450,310),index,palette);
                Label(new Rect(x,510,350,55),roster[index].fighterName,subtitle);
            }
            Label(new Rect(480,260,320,125),"LABAN",huge);
            Label(new Rect(80,615,1120,42),arenas[resolvedStage].stageName,centered);
            Footer("PINDUTIN ANG PANGUMPIRMA UPANG MAGSIMULA AGAD");
        }
        void DrawExamHUD()
        {
            if(examMatch==null || examMatch.Hero(0)==null) return;
            Fill(new Rect(0,0,1280,131),new Color(.015f,.02f,.045f,.96f));
            if(historicalHeroes[teamSelection[0,0]].Avatar!=null)
                GUI.DrawTexture(new Rect(15,8,104,99),historicalHeroes[teamSelection[0,0]].Avatar,ScaleMode.ScaleToFit,true);
            if(historicalHeroes[teamSelection[1,0]].Avatar!=null)
                GUI.DrawTexture(new Rect(1161,8,104,99),historicalHeroes[teamSelection[1,0]].Avatar,ScaleMode.ScaleToFit,true);
            Label(new Rect(133,10,430,47),examMatch.Hero(0).fighterName,subtitle);
            Label(new Rect(717,10,430,47),examMatch.Hero(1).fighterName,subtitle);
            Label(new Rect(135,63,360,35),examMatch.Dizzy(0)?"NAHILO":"SUNOD NA TAMA: "+examMatch.Streak(0)+" / 5",body);
            Label(new Rect(790,63,360,35),examMatch.Dizzy(1)?"NAHILO":"SUNOD NA TAMA: "+examMatch.Streak(1)+" / 5",body);
            Label(new Rect(524,27,232,71),"SUNTUKAN",subtitle);
            if(screen==ScreenId.Fight) Label(new Rect(26,675,580,28),"ESC: ITIGIL MUNA ANG LABAN",small);
        }
        void DrawExamPause()
        {
            Fill(new Rect(0,131,1280,589),new Color(.01f,.012f,.03f,.77f));
            Label(new Rect(290,154,700,95),"NAKAHINTO",huge);
            string[] entries={"MAGPATULOY","MGA KONTROL","MGA PAGPIPILIAN","PANGUNAHING PAHINA"};
            for(int i=0;i<4;i++) if(ArcadeButton(new Rect(390,265+i*83,500,67),entries[i],menuIndex==i,new Color(1,.45f,.15f))) {menuIndex=i;ActivatePause(i);}
            Footer();
        }
        void DrawExamResults()
        {
            if(examMatch==null || examMatch.Winner<0) return;
            Fill(new Rect(0,131,1280,589),new Color(.01f,.013f,.033f,.82f));
            int winner=examMatch.Winner;
            if(historicalHeroes[teamSelection[winner,0]].Portrait!=null)
                GUI.DrawTexture(new Rect(54,200,360,360),historicalHeroes[teamSelection[winner,0]].Portrait,ScaleMode.ScaleToFit,true);
            Label(new Rect(460,166,760,65),"PANALO",title);
            Label(new Rect(460,240,760,69),"MANLALARO "+(winner+1),huge);
            Label(new Rect(460,310,760,55),examMatch.Hero(winner).fighterName,subtitle);
            Label(new Rect(460,360,750,38),"NAHULOG ANG KALABAN SA BUKAS NA GILID NG LARANGAN",body);
            string[] entries={"MULING LUMABAN","PALITAN ANG LARANGAN","PUMILI NG BAYANI","PANGUNAHING PAHINA"};
            for(int i=0;i<4;i++) if(ArcadeButton(new Rect(467,420+i*58,690,50),entries[i],menuIndex==i,new Color(1,.65f,.16f))) {menuIndex=i;ActivateResult(i);}
            Footer("MANANATILI ANG MGA NAPILING BAYANI SA MULING LABAN");
        }
        void DrawExamControls()
        {
            Header("SUNTUKAN / MGA KONTROL","MGA KONTROL");
            Fill(new Rect(95,151,1090,475),new Color(.025f,.035f,.06f,.95f));
            Label(new Rect(135,178,1010,51),"MANLALARO 1: A / D — KUMILOS; F — SUMUNTOK",subtitle);
            Label(new Rect(135,250,1010,70),"MANLALARO 2: KALIWA / KANAN — KUMILOS; KANANG PANG-ANGAT — SUMUNTOK",body);
            Label(new Rect(135,337,1010,70),"KONTROLER: KALIWANG TUKOD O PALASO — KUMILOS; IBABANG PINDUTAN — SUMUNTOK",body);
            Label(new Rect(135,420,1010,90),"KALIWANG BALIKAT: MANLALARO 1; KANANG BALIKAT: MANLALARO 2. MAAARING MAGPALIT NG GAMIT HABANG NAGLALABAN.",body);
            Label(new Rect(135,533,1010,70),"LIMANG MAGKAKASUNOD NA TAMA ANG NAKAHIHILO. ITULAK ANG KALABAN SA BUKAS NA GILID NG LARANGAN UPANG MANALO.",body);
            if(ArcadeButton(new Rect(420,638,440,47),"BUMALIK",true,Color.red)) UpdateExamControlsFromButton();
            Footer("ESC: BUMALIK");
        }
        void UpdateExamControlsFromButton()
        {
            screen=previousMenu=="Pause"?ScreenId.Pause:ScreenId.Main;menuIndex=2;
        }
        void DrawExamOptions()
        {
            Header("TABING AT TUNOG","MGA PAGPIPILIAN");
            var resolution=resolutions[resolutionIndex];
            string[] entries={"BUONG TABING / "+(fullScreen?"BUKAS":"SARADO"),
                "LAKI NG LARAWAN / "+resolution.x+" × "+resolution.y,
                "LAKAS NG TUNOG / "+Mathf.RoundToInt(volume*100)+"%",
                "PAGTUTUGMA NG LARAWAN / "+(vsync?"BUKAS":"SARADO"),
                "MUSIKA / "+Mathf.RoundToInt(VoiceSettingsManager.Music*100)+"%",
                "TUNOG SA LABAN / "+Mathf.RoundToInt(VoiceSettingsManager.Effects*100)+"%","BUMALIK"};
            for(int i=0;i<entries.Length;i++) if(ArcadeButton(new Rect(178,151+i*74,920,65),entries[i],menuIndex==i,Color.red)){menuIndex=i;AdjustOption(i,1);}
            Footer();
        }
        void DrawExamQuit()
        {
            Fill(new Rect(0,0,1280,720),new Color(0,0,0,.68f));Header("SUNTUKAN","LUMABAS SA LARO?");
            for(int i=0;i<2;i++) if(ArcadeButton(new Rect(350,280+i*110,580,80),i==0?"LUMABAS":"MAGPATULOY",menuIndex==i,Color.red))
            {if(i==0) Quit();else {screen=ScreenId.Main;menuIndex=4;}}
        }
    }
}
