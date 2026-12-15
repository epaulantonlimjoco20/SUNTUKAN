using System;
using UnityEngine;
namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        static readonly Color FlowRed=new Color(.95f,.17f,.10f),FlowBlue=new Color(.22f,.7f,1),FlowWhite=new Color(.98f,.98f,.96f),FlowMuted=new Color(.79f,.83f,.88f),FlowFocus=new Color(1,.79f,.37f);
        void FlowText(Rect r,string text,int size=20,bool bold=false,Color? color=null,TextAnchor align=TextAnchor.MiddleLeft)=>MenuText(r,text,size,bold,color??FlowWhite,align);
        void FlowHeader(int step,string text,string caption="")
        {
            if(screen==ScreenId.Results)DrawMenuBackdrop();
            FlowText(new Rect(48,20,500,30),"SUNTUKAN / MGA BAYANI",18,true,FlowFocus);
            FlowText(new Rect(48,59,1184,76),text,51,true);
            Fill(new Rect(48,141,1184,2),new Color(.83f,.86f,.90f,.8f));
            if(caption.Length>0)FlowText(new Rect(50,152,1178,36),caption,19,false,FlowMuted);
        }
        void FlowFooter(string detail="PALASO: PUMILI",string confirm="PANGUMPIRMA: TIYAKIN     PINDUTANG PAMBALIK")
        {
            FlowText(new Rect(40,686,750,28),detail,16,false,FlowMuted);
            FlowText(new Rect(802,686,438,28),confirm,16,true,FlowWhite,TextAnchor.MiddleRight);
        }
        void FlowPanel(Rect r,bool selected=false,Color? accent=null)
        {
            Fill(r,new Color(.015f,.02f,.035f,.48f));Border(r,selected?(accent??FlowRed):new Color(.55f,.60f,.67f,.7f),selected?3:1);
        }
        bool FlowAction(Rect r,string text,bool selected,Color? accent=null)
        {
            if(buttonDark!=null)GUI.DrawTexture(r,selected?buttonRed:buttonDark,ScaleMode.StretchToFill);
            else{FlowPanel(r,selected,accent);FlowText(new Rect(r.xMax-47,r.y+3,30,r.height-6),">",28,true,Color.white,TextAnchor.MiddleCenter);}
            FlowText(new Rect(r.x+25,r.y+3,r.width-77,r.height-6),text,25,true);
            bool clicked=GUI.Button(r,GUIContent.none,GUIStyle.none);if(clicked)ArcadeAudio.Play("confirm");return clicked;
        }
        int TeamPalette(int side,int member)
        {
            // Historical hero artwork keeps its approved colors. Player
            // identity comes from the red and blue UI and arena markers.
            return 0;
        }
        void SidePreview(Rect r,int fighter,int palette,bool right=false)
        {
            PortraitView(r,roster[fighter],palette,right);Border(r,new Color(.83f,.87f,.92f),2);
        }
        void DrawMode()
        {
            FlowHeader(0,"PUMILI NG LABAN","Suntukan ng dalawang bayani.");
            string[] labels={"LABAN SA KOMPYUTER","DALAWANG MANLALARO"};
            for(int i=0;i<2;i++)if(FlowAction(new Rect(60,273+i*93,498,75),labels[i],menuIndex==i)){menuIndex=i;ChooseMode(i==1);}
            string imagePath=menuIndex==0?"UI/ExamArt/VersusComputer":"UI/ExamArt/TwoControllers";
            var modeImage=Resources.Load<Sprite>(imagePath)?.texture ?? Resources.Load<Texture2D>(imagePath);
            Rect art=new Rect(644,217,547,330);
            if(modeImage!=null)GUI.DrawTexture(art,modeImage,ScaleMode.ScaleAndCrop,true);
            Border(art,new Color(.92f,.74f,.43f),2);
            NameRibbon(new Rect(644,554,547,63),menuIndex==0?"HAMON NG KOMPYUTER":"LABAN NG DALAWANG MANLALARO");
            FlowText(new Rect(65,497,485,105),menuIndex==0?"Pumili ng bayani at labanan ang kompyuter.":"Pumili ng tig-isang bayani. Magkalaban sa iisang tabing.",24,true);
            FlowFooter("ITAAS / IBABA: URI NG LABAN");
        }
        void DrawOpponent()
        {
            FlowHeader(1,"PUMILI NG KALABAN",settings.tagTeam?"Isang manlalaro sa bawat pangkat ng dalawang bayani.":"Labanan ng dalawang bayani.");
            string[] labels={"LABAN SA KOMPYUTER","DALAWANG MANLALARO"};
            for(int i=0;i<2;i++)if(FlowAction(new Rect(60,280+i*94,500,76),labels[i],menuIndex==i)){mode=i==0?MatchMode.SinglePlayer:MatchMode.Local;EnterJoin();}
            DrawOpponentArtwork(new Rect(678,210,494,398),menuIndex==0);
            NameRibbon(new Rect(678,607,494,52),menuIndex==0?"HAMON NG KOMPYUTER":"LABAN NG DALAWANG MANLALARO",true);
            FlowText(new Rect(65,507,490,93),menuIndex==0?"Piliin ang hirap ng laban sa mga takda.":"Gumamit ng iisang teklado o magkahiwalay na kontroler.",25,true);
            FlowFooter("ITAAS / IBABA: KALABAN");
        }
        void DrawJoin()
        {
            FlowHeader(1,"PAGHAHANDA NG MANLALARO","Piliin ang kontroler ng bawat panig at tiyakin ang pagpili.");
            int humans=mode==MatchMode.Local?2:1;
            for(int side=0;side<2;side++)
            {
                bool cpu=side>=humans;float y=222+side*155;Rect r=new Rect(60,y,1160,125);Color color=side==0?FlowRed:FlowBlue;
                FlowPanel(r,!cpu && joinRow==side,color);FlowText(new Rect(87,y+20,285,42),cpu?"KOMPYUTER":"MANLALARO "+(side+1),29,true,color);
                FlowText(new Rect(87,y+69,285,31),settings.tagTeam?"DALAWANG BAYANI":"ISANG BAYANI",16,true,FlowMuted);
                FlowText(new Rect(384,y+27,570,65),cpu?"KOMPYUTER":DeviceLabel(joinIndex[side]),30,true);
                FlowText(new Rect(974,y+30,218,61),cpu||joinLocked[side]?"HANDA NA":"TIYAKIN ANG PILI",23,true,cpu||joinLocked[side]?FlowFocus:FlowWhite,TextAnchor.MiddleRight);
                if(!cpu && GUI.Button(r,GUIContent.none,GUIStyle.none)){joinRow=side;joinLocked[side]=!joinLocked[side];}
            }
            if(FlowAction(new Rect(654,574,565,64),"PUMILI NG BAYANI",joinRow==humans))CommitJoin();
            FlowFooter("ITAAS / IBABA: MANLALARO     KALIWA / KANAN: KONTROLER");
        }
        void DrawPickSlots(int side,float x)
        {
            for(int i=0;i<TeamSize;i++)
            {
                float width=TeamSize==1?416:202;Rect r=new Rect(x+i*214,634,width,36);bool chosen=i<pickCount[side];
                if(chosen)Art(new Rect(r.x+2,r.y+1,31,34),PaletteLibrary.Get(MenuPortrait(roster[teamSelection[side,i]]),TeamPalette(side,i)));
                FlowText(new Rect(r.x+(chosen?40:8),r.y,r.width-(chosen?44:12),35),chosen?roster[teamSelection[side,i]].fighterName:(i==0?"PUMILI NG UNA":"PUMILI NG KASAMA"),18,true,chosen?Color.white:FlowMuted);
            }
        }
        void SelectionFighter(float root,FighterData data,int palette,bool right)
        {
            if(data.idle==null || data.idle.Length==0)return;
            var frame=PaletteLibrary.Get(data.idle[(int)(Time.unscaledTime*6)%data.idle.Length],palette);
            DrawFighter(new Rect(root-210,195,420,460),data,palette,true,right);
        }
        void SelectionInfo(Rect area,string label,string value,Color accent,bool right)
        {
            Rect tag=new Rect(right?area.xMax-112:area.x,area.y,112,21);Fill(tag,accent);
            FlowText(tag,label,11,true,Color.white,TextAnchor.MiddleCenter);
            FlowText(new Rect(area.x,area.y+24,area.width,46),value,17,false,FlowWhite,right?TextAnchor.UpperRight:TextAnchor.UpperLeft);
        }
        void SelectionName(Rect r,string text,bool right)
        {
            Matrix4x4 original=GUI.matrix;Matrix4x4 slant=Matrix4x4.identity;slant.m01=-.14f;
            GUI.matrix=original*Matrix4x4.Translate(new Vector3(r.center.x,r.center.y,0))*slant*Matrix4x4.Translate(new Vector3(-r.center.x,-r.center.y,0));
            FlowText(r,text,36,true,Color.white,right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft);GUI.matrix=original;
        }
        void SelectionBackdrop(Rect area,FighterData fighter,int palette,bool right)
        {
            Sprite portrait=PaletteLibrary.Get(MenuPortrait(fighter),palette);
            if(portrait==null)return;
            Fill(area,new Color(.015f,.018f,.028f,.88f));
            GUI.DrawTexture(area,portrait.texture,ScaleMode.ScaleToFit,true);
        }
        void DrawCharacters()
        {
            FlowText(new Rect(30,20,1220,56),"PUMILI NG BAYANI",40,true,Color.white,TextAnchor.MiddleCenter);
            for(int side=0;side<2;side++)
            {
                bool right=side==1,locked=pickCount[side]>=TeamSize;
                int index=locked?teamSelection[side,0]:characterCursor[side];
                var fighter=roster[index];var hero=historicalHeroes[index];
                Color accent=right?new Color(.18f,.62f,.94f):new Color(.90f,.23f,.19f);
                float x=right?858:38;
                Rect panel=new Rect(x,101,384,517);
                FlowPanel(panel,true,accent);
                SelectionBackdrop(new Rect(x+10,112,364,498),fighter,locked?TeamPalette(side,0):0,right);
                // Selection uses the official large portrait. Animated
                // gameplay poses remain available in the Roster's GALAW tab.
                Fill(new Rect(x+10,112,364,34),new Color(.015f,.020f,.030f,.88f));
                FlowText(new Rect(x+22,114,340,30),right && mode!=MatchMode.Local?"KOMPYUTER":"MANLALARO "+(side+1),19,true,Color.white);
                Fill(new Rect(x+10,512,364,98),new Color(.015f,.020f,.030f,.98f));
                Fill(new Rect(x+10,512,364,4),accent);
                FlowText(new Rect(x+22,517,340,35),fighter.fighterName,26,true,Color.white);
                FlowText(new Rect(x+22,554,340,27),hero.Subtitle,16,false,FlowMuted);
                if(locked)Fill(new Rect(x+211,582,151,24),accent);
                FlowText(new Rect(x+22,582,340,25),locked?"NAPILI NA":"PUMILI PA",17,true,locked?Color.white:accent);
            }
            FlowPanel(new Rect(444,163,392,455));
            FlowText(new Rect(457,179,366,45),"WALONG BAYANI",23,true,FlowFocus,TextAnchor.MiddleCenter);
            FlowText(new Rect(457,215,366,28),"PULA: M1    ASUL: M2",17,false,FlowMuted,TextAnchor.MiddleCenter);
            for(int i=0;i<roster.Length;i++)
            {
                Rect r=new Rect(457+i%4*91,251+i/4*111,87,102);
                Fill(r,new Color(.01f,.014f,.023f,.96f));
                if(historicalHeroes[i].Avatar!=null)GUI.DrawTexture(new Rect(r.x+2,r.y+2,83,83),historicalHeroes[i].Avatar,ScaleMode.ScaleToFit,true);
                Border(r,new Color(.56f,.59f,.62f),1);
                for(int side=0;side<2;side++)if(characterCursor[side]==i && (side==0 || mode==MatchMode.Local))
                {
                    Color color=side==0?new Color(.98f,.24f,.20f):new Color(.18f,.64f,1);
                    Border(side==0?r:Inset(r,4),color,3);
                    Rect mark=new Rect(side==0?r.x:r.xMax-25,r.y,25,20);
                    Fill(mark,color);FlowText(mark,(side+1).ToString(),13,true,Color.white,TextAnchor.MiddleCenter);
                }
                Fill(new Rect(r.x+5,r.y+85,r.width-10,15),new Color(.01f,.014f,.023f,.96f));
                FlowText(new Rect(r.x+5,r.y+85,r.width-10,15),(i+1).ToString("00"),14,true,FlowMuted,TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))PickChampion(pickCount[0]<TeamSize?0:1,i);
            }
            FlowText(new Rect(455,494,369,70),"F: MANLALARO 1\nKANANG PANG-ANGAT: MANLALARO 2",18,true,FlowWhite,TextAnchor.MiddleCenter);
            FlowFooter("M1: A / D AT F     M2: PALASO AT KANANG PANG-ANGAT","PINDUTANG PAMBALIK");
        }
        void RuleLineup()
        {
            for(int side=0;side<2;side++)
            {
                float x=815+side*202;FlowText(new Rect(x,225,188,26),"MANLALARO "+(side+1),18,true,side==0?FlowRed:FlowBlue,TextAnchor.MiddleCenter);
                for(int slot=0;slot<TeamSize;slot++)
                {
                    int index=teamSelection[side,slot];float y=265+slot*179;
                    float width=TeamSize==1?188:106,height=TeamSize==1?254:143;
                    Rect frame=new Rect(x+(188-width)*.5f,y,width,height);
                    RulePortrait(frame,roster[index],TeamPalette(side,slot),side==1);
                    FlowText(new Rect(x,y+height+6,188,27),roster[index].fighterName+(slot==0?" / UNA":""),16,true,FlowWhite,TextAnchor.MiddleCenter);
                }
            }
        }
        void RulePortrait(Rect frame,FighterData fighter,int palette,bool mirrored)
        {
            Fill(frame,new Color(.015f,.02f,.035f,.7f));
            var sprite=PaletteLibrary.Get(MenuPortrait(fighter),palette);
            if(sprite!=null)
            {
                Rect source=sprite.rect;float scale=Mathf.Min((frame.width-4)/source.width,(frame.height-4)/source.height);
                float width=source.width*scale,height=source.height*scale;
                var image=new Rect(frame.center.x-width*.5f,frame.center.y-height*.5f,width,height);
                var uv=new Rect(source.x/sprite.texture.width,source.y/sprite.texture.height,source.width/sprite.texture.width,source.height/sprite.texture.height);
                if(mirrored)uv=new Rect(uv.xMax,uv.y,-uv.width,uv.height);
                GUI.DrawTextureWithTexCoords(image,sprite.texture,uv);
            }
            Border(frame,new Color(.83f,.87f,.92f),2);
        }
        void DrawSettings()
        {
            FlowHeader(3,"MGA TAKDA NG LABAN","Itakda ang laban at piliin ang larangan.");RuleLineup();
            string[] labels=settings.tagTeam?new[]{"MGA YUGTO","ORAS",mode==MatchMode.Local?"KALABAN":"HIRAP","PAGKATALO SA GILID","TAKDA NG PANGKAT","UNANG BAYANI NG M1","UNANG BAYANI NG M2"}:new[]{"MGA YUGTO","ORAS",mode==MatchMode.Local?"KALABAN":"HIRAP","PAGKATALO SA GILID"};
            string[] values={"PINAKAMAHUSAY SA "+settings.totalRounds,settings.timerSeconds==0?"WALANG HANGGAN":settings.timerSeconds+" SEGUNDO",mode==MatchMode.Local?"DALAWANG MANLALARO":FilipinoText.Translate(settings.difficulty.ToString().ToUpperInvariant()),settings.environmentalKOs?"BUKAS":"SARADO",settings.teamRule==TeamRule.LastTeamStanding?"HULING PANGKAT":"UNANG PAGKATALO",roster[teamSelection[0,0]].fighterName,roster[teamSelection[1,0]].fighterName};
            float height=settings.tagTeam?49:81;
            for(int i=0;i<labels.Length;i++)
            {
                Rect r=new Rect(60,215+i*height,710,settings.tagTeam?43:65);bool selected=settingsRow==i,editable=!(i==2 && mode==MatchMode.Local);
                if(selected && buttonRed!=null)
                {
                    GUI.DrawTexture(r,buttonRed,ScaleMode.StretchToFill);
                    // This row edits a value rather than opening a submenu; remove the baked arrow.
                    GUI.DrawTextureWithTexCoords(new Rect(r.xMax-100,r.y+7,87,r.height-14),buttonRed,new Rect(.40f,.15f,.16f,.70f));
                }
                else Fill(r,new Color(.01f,.015f,.03f,.48f));
                FlowText(new Rect(r.x+20,r.y+2,275,r.height-4),labels[i],19,true);
                FlowText(new Rect(r.x+290,r.y+2,377,r.height-4),values[i],settings.tagTeam?20:23,true,FlowWhite,TextAnchor.MiddleRight);
                if(editable && GUI.Button(r,GUIContent.none,GUIStyle.none)){settingsRow=i;AdjustSetting(i,1);}
            }
            if(FlowAction(new Rect(60,597,710,61),"PUMILI NG LARANGAN",settingsRow==ContinueRow)){settingsRow=ContinueRow;screen=ScreenId.Stages;stageCursor=0;}
            FlowFooter("ITAAS / IBABA: TAKDA     KALIWA / KANAN: BAGUHIN");
        }
        void DrawStages()
        {
            bool random=stageCursor==10;int focus=random?(int)(Time.unscaledTime*2)%arenas.Length:stageCursor;var arena=arenas[focus];
            FlowText(new Rect(40,23,1200,59),"PUMILI NG LARANGAN",43,true,Color.white,TextAnchor.MiddleCenter);
            Rect preview=new Rect(348,98,792,386);Border(new Rect(341,91,806,400),new Color(.88f,.92f,.96f),6);Art(preview,arena.preview);
            Fill(new Rect(preview.x,preview.yMax-64,preview.width,64),new Color(0,0,0,.48f));
            FlowText(new Rect(preview.x+20,preview.yMax-60,preview.width-40,53),random?"BUNUTAN":arena.stageName,36,true,Color.white,TextAnchor.MiddleCenter);
            if(random)FlowText(new Rect(548,156,390,210),"?",170,true,FlowFocus,TextAnchor.MiddleCenter);
            FlowText(new Rect(60,121,253,39),random?"BUNUTAN":"LARANGAN",24,true,FlowFocus);
            FlowText(new Rect(60,178,253,140),random?"Bunutin ang susunod na larangan.":arena.atmosphere,21,true,FlowWhite,TextAnchor.UpperLeft);
            FlowText(new Rect(60,359,250,75),"ITULAK ANG KALABAN SA GILID",18,true,FlowMuted);
            for(int tile=0;tile<11;tile++)
            {
                int index=tile==0?10:tile-1;Rect r=new Rect(50+tile%6*198,518+tile/6*80,188,70);bool selected=stageCursor==index;
                if(index<10)Art(Inset(r,3),arenas[index].preview);else{Fill(r,new Color(.42f,.01f,.025f));FlowText(r,"?",49,true,FlowFocus,TextAnchor.MiddleCenter);}
                Border(r,selected?new Color(1,.30f,.42f):new Color(.85f,.9f,.94f),selected?4:2);
                if(selected){Border(Inset(r,-3),new Color(1,.70f,.70f,.7f),1);}
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){stageCursor=index;PickStage(index);}
            }
            FlowFooter("PALASO: PUMILI NG LARANGAN");
        }
        void DrawRandom()
        {
            bool spinning=transitionClock>.65f;int index=spinning?selectedStage:resolvedStage;
            FlowText(new Rect(40,28,1200,64),spinning?"BUMUBUNOT NG LARANGAN":"HUMANDA SA LABAN",40,true,Color.white,TextAnchor.MiddleCenter);
            Art(new Rect(240,117,800,450),arenas[index].artwork);Border(new Rect(234,111,812,462),new Color(.87f,.93f,1),5);
            FlowText(new Rect(235,589,810,64),spinning?"BUNUTAN":arenas[index].stageName,40,true,FlowFocus,TextAnchor.MiddleCenter);
            FlowFooter("BUNUTAN NG LARANGAN", "HUMANDA");
        }
        void DrawVS()
        {
            FlowText(new Rect(40,25,1200,65),"HUMANDA SA LABAN",40,true,FlowFocus,TextAnchor.MiddleCenter);
            for(int side=0;side<2;side++)
            {
                int index=teamSelection[side,0];float x=side==0?45:815;
                Color accent=side==0?FlowRed:FlowBlue;
                FlowText(new Rect(x,91,420,31),"MANLALARO "+(side+1),21,true,accent,TextAnchor.MiddleCenter);
                SidePreview(new Rect(x,126,420,415),index,TeamPalette(side,0),side==1);
                Fill(new Rect(x,550,420,63),new Color(.025f,.035f,.05f,.94f));
                Fill(new Rect(x,550,420,5),accent);
                Border(new Rect(x,550,420,63),accent,2);
                FlowText(new Rect(x+13,553,394,55),roster[index].fighterName,roster[index].fighterName.Length>19?25:30,true,Color.white,TextAnchor.MiddleCenter);
            }
            FlowText(new Rect(470,232,340,144),"LABAN",70,true,FlowRed,TextAnchor.MiddleCenter);
            FlowText(new Rect(469,389,342,36),"LARANGAN",17,true,FlowFocus,TextAnchor.MiddleCenter);
            FlowText(new Rect(469,425,342,62),arenas[resolvedStage].stageName,25,true,FlowWhite,TextAnchor.MiddleCenter);
            FlowFooter("ITULAK ANG KALABAN SA LABAS NG LARANGAN","PANGUMPIRMA: MAGSIMULA AGAD");
        }
        void DrawResults()
        {
            if(examMatch==null || examMatch.Winner<0)return;int winner=examMatch.Winner;var fighter=roster[teamSelection[winner,0]];
            float age=Time.unscaledTime-resultsOpenedAt;
            DrawMenuBackdrop();
            if(age>=.85f)FlowHeader(5,"NANALO ANG MANLALARO "+(winner+1), "Nahulog sa imburnal ang kalaban.");
            else FlowText(new Rect(48,30,750,50),"PANALO / "+fighter.fighterName,27,true,FlowFocus);
            DrawVictorySprite(new Rect(50,183,650,410),fighter,TeamPalette(winner,0),age,false);
            Color winnerColor=winner==0?FlowRed:FlowBlue;
            Fill(new Rect(50,608,650,55),new Color(.025f,.035f,.05f,.96f));
            Fill(new Rect(50,608,7,55),winnerColor);
            Border(new Rect(50,608,650,55),winnerColor,2);
            FlowText(new Rect(70,612,610,47),fighter.fighterName,30,true,Color.white);
            if(age<1.2f)return;
            string[] actions={"MULING LUMABAN","PUMILI NG BAYANI","PANGUNAHING MENU"};
            for(int i=0;i<actions.Length;i++)if(FlowAction(new Rect(781,278+i*94,427,68),actions[i],menuIndex==i))ActivateResult(i);
            FlowFooter("HANDA NA ANG SUSUNOD NA LABAN");
        }
    }
}
