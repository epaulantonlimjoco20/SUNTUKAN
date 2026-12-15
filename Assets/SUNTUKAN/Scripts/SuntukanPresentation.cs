using UnityEngine;

namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        void DrawFighter(Rect area,FighterData fighter,int palette,bool animated,bool mirrored=false)
        {
            if(fighter==null || fighter.idle==null || fighter.idle.Length==0)return;
            int frame=animated?(int)(Time.unscaledTime*5)%fighter.idle.Length:0;
            Sprite pose=PaletteLibrary.Get(fighter.idle[frame],palette);
            Rect uv=fighter.previewUv;
            if(uv.width<=0 || uv.height<=0)uv=new Rect(0,0,1,1);
            float sourceW=pose.texture.width*uv.width,sourceH=pose.texture.height*uv.height;
            float scale=Mathf.Min(area.width/sourceW,area.height/sourceH);
            Rect fitted=new Rect(area.center.x-sourceW*scale*.5f,area.yMax-sourceH*scale,
                sourceW*scale,sourceH*scale);
            if(mirrored)uv=new Rect(uv.xMax,uv.y,-uv.width,uv.height);
            GUI.DrawTextureWithTexCoords(fitted,pose.texture,uv);
        }
        void DrawRoster()
        {
            if(roster!=null && roster.Length>0){DrawApprovedRoster();return;}
            if(roster==null || roster.Length==0)return;
            int index=Mathf.Clamp(rosterIndex,0,roster.Length-1);var fighter=roster[index];var hero=historicalHeroes[index];
            MenuText(new Rect(52,28,440,30),"SUNTUKAN / MGA BAYANI",19,true);
            MenuText(new Rect(52,68,480,60),fighter.fighterName,fighter.fighterName.Length>18?34:40,true);
            MenuText(new Rect(56,125,470,31),hero.Subtitle,18,true,new Color(1,.83f,.43f));
            Rect gallery=new Rect(60,158,438,425);
            Fill(gallery,new Color(.012f,.015f,.023f,.24f));
            if(rosterSprites)DrawFighter(gallery,fighter,0,true);
            else if(hero.Portrait!=null)GUI.DrawTexture(gallery,hero.Portrait,ScaleMode.ScaleToFit,true);
            Border(gallery,new Color(.80f,.59f,.31f,.68f),2);
            for(int view=0;view<2;view++)
            {
                Rect r=new Rect(60+view*224,591,214,40);bool active=rosterSprites==(view==1);
                Fill(r,active?new Color(.54f,.025f,.02f,.92f):MenuPaper);
                Fill(new Rect(r.x,r.yMax-2,r.width,2),active?new Color(1,.66f,.25f):MenuPencil);
                MenuText(r,view==0?"LARAWAN":"ANYONG GALAW",19,true,active?Color.white:MenuPencil,TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))SetRosterView(view==1);
            }
            MenuText(new Rect(475,27,80,29),(index+1).ToString("00")+" / 08",17,true);
            Fill(new Rect(567,86,660,497),new Color(.01f,.015f,.03f,.78f));
            string[] tabs={"TALA NG BAYANI","PARAAN NG LABAN"};
            for(int i=0;i<2;i++)
            {
                Rect r=new Rect(588+i*239,93,218,43);bool active=rosterMoves==(i==1);
                Fill(new Rect(r.x,r.yMax-2,r.width,active?3:1),active?MenuRust:new Color(.43f,.28f,.15f,.4f));
                MenuText(new Rect(r.x+8,r.y+1,r.width-16,r.height-4),tabs[i],23,true,active?MenuRust:MenuPencil);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))rosterMoves=i==1;
            }
            if(!rosterMoves)
            {
                MenuText(new Rect(590,157,600,30),"KASAYSAYAN",20,true,MenuRust);
                MenuText(new Rect(590,199,432,146),hero.Description,24,false,MenuInk,TextAnchor.UpperLeft);
                Rect avatar=new Rect(1040,155,151,151);
                Fill(avatar,new Color(.02f,.025f,.04f,.96f));
                if(hero.Avatar!=null)GUI.DrawTexture(new Rect(1045,160,141,141),hero.Avatar,ScaleMode.ScaleAndCrop,true);
                Border(avatar,new Color(1f,.74f,.36f,.86f),2);
                Fill(new Rect(590,350,605,1),new Color(.43f,.28f,.15f,.45f));
                MenuText(new Rect(590,367,600,31),"SUNTOK NANG TUWID",24,true,MenuRust);
                MenuText(new Rect(590,404,600,42),"Limang magkasunod na tama ang nakahihilo.",21,false,MenuInk,TextAnchor.UpperLeft);
                for(int hit=0;hit<5;hit++)
                {
                    Rect stamp=new Rect(590+hit*74,457,61,31);
                    Fill(stamp,new Color(.23f,.06f,.045f,.94f));
                    Border(stamp,new Color(.93f,.39f,.22f,.88f),2);
                    MenuText(stamp,(hit+1).ToString(),18,true,MenuInk,TextAnchor.MiddleCenter);
                }
                MenuText(new Rect(590,510,600,43),"ITULAK SA GILID UPANG MANALO",19,true,MenuPencil,TextAnchor.UpperLeft);
            }
            else
            {
                string[] names={"KUMILOS PAKALIWA","KUMILOS PAKANAN","SUNTOK NANG TUWID","LIMANG TAMA","PANALO"};
                string[] details={"A / PALASO PAKALIWA","D / PALASO PAKANAN","F / PINDUTAN SA IBABA","MAHIHILO ANG KALABAN","ITULAK SA LABAS NG LARANGAN"};
                for(int i=0;i<names.Length;i++)
                {
                    float y=153+i*75;
                    Fill(new Rect(590,y+67,605,1),new Color(.43f,.28f,.15f,.3f));
                    MenuText(new Rect(590,y,600,30),names[i],22,true,MenuInk);
                    MenuText(new Rect(590,y+31,600,27),details[i],18,false,MenuPencil);
                }
            }
            for(int i=0;i<roster.Length;i++)
            {
                Rect r=new Rect(52+i*146,646,134,42);bool selected=i==index;
                if(selected){Fill(r,MenuPaper);Fill(new Rect(r.x,r.yMax-3,r.width,3),MenuRust);}
                if(historicalHeroes[i].Avatar!=null)
                    GUI.DrawTexture(new Rect(r.x+3,r.y+4,34,34),historicalHeroes[i].Avatar,ScaleMode.ScaleToFit,true);
                string[] shortNames={"RIZAL","SILANG","BONIFACIO","LAPULAPU","T. SORA","LUNA","DEL PILAR","AGUINALDO"};
                MenuText(new Rect(r.x+40,r.y+2,r.width-43,38),shortNames[i],13,true,
                    selected?MenuInk:new Color(1,.95f,.83f),TextAnchor.MiddleCenter);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))SetRosterCharacter(i);
            }
            Footer("KALIWA / KANAN: BAYANI     ITAAS / IBABA: LARAWAN O GALAW     PANGUMPIRMA: TALA O PARAAN     PINDUTANG PAMBALIK");
        }
    }
}
