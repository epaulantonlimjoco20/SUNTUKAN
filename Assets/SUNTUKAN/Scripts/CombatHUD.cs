using UnityEngine;
namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        GUIStyle hudPlateStyle;
        readonly FighterController[] hudOwner=new FighterController[2];
        readonly float[] hudLastHealth=new float[2],hudTrail=new float[2],hudDamageAt=new float[2];
        int hudReadFrame=-1;
        static readonly Color Metal=new Color(.82f,.86f,.90f),Charcoal=new Color(.025f,.03f,.045f,.94f);
        void HudPlate(Rect r,Color color)
        {
            if(Event.current.type!=EventType.Repaint || r.width<=0 || r.height<=0)return;
            if(hudPlateStyle==null)
            {
                var texture=new Texture2D(32,32,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};var pixels=new Color[1024];
                for(int y=0;y<32;y++)for(int x=0;x<32;x++){bool inside=x+y>=8 && 31-x+y>=8 && x+31-y>=8 && 62-x-y>=8;pixels[y*32+x]=inside?Color.white:Color.clear;}
                texture.SetPixels(pixels);texture.Apply();hudPlateStyle=new GUIStyle{border=new RectOffset(8,8,8,8)};hudPlateStyle.normal.background=texture;
            }
            Color previous=GUI.color;GUI.color=color;hudPlateStyle.Draw(r,GUIContent.none,false,false,false,false);GUI.color=previous;
        }
        static Rect Inset(Rect r,float pixels)=>new Rect(r.x+pixels,r.y+pixels,r.width-pixels*2,r.height-pixels*2);
        void CombatText(Rect r,string text,GUIStyle original)
        {
            var style=new GUIStyle(original);style.hover.textColor=style.active.textColor=style.focused.textColor=style.normal.textColor;
            var shadow=new GUIStyle(style);shadow.normal.textColor=new Color(.005f,.005f,.015f,.98f);shadow.hover.textColor=shadow.active.textColor=shadow.focused.textColor=shadow.normal.textColor;
            Label(new Rect(r.x+2,r.y+2,r.width,r.height),text,shadow);Label(new Rect(r.x-1,r.y,r.width,r.height),text,shadow);Label(r,text,style);
        }
        void UpdateHudReadouts()
        {
            if(hudReadFrame==Time.frameCount)return;hudReadFrame=Time.frameCount;
            for(int side=0;side<2;side++)
            {
                var f=match.fighters[side];float hp=f.health/f.data.maxHealth;
                if(hudOwner[side]!=f || hp>hudLastHealth[side]){hudOwner[side]=f;hudTrail[side]=hp;hudDamageAt[side]=-10;}
                else if(hp<hudLastHealth[side])hudDamageAt[side]=match.SimulationTime;
                hudLastHealth[side]=hp;
                if(screen==ScreenId.Fight && match.SimulationTime>hudDamageAt[side]+.4f)hudTrail[side]=Mathf.MoveTowards(hudTrail[side],hp,Time.unscaledDeltaTime*.7f);
            }
        }
        Texture2D[] wingMask=new Texture2D[2],wingGold=new Texture2D[2];
        Texture2D roundOrb;
        void Wing(Rect r,Color tint,bool right,bool gold=false)
        {
            if(r.width<=0 || r.height<=0)return;int side=right?1:0;
            if(wingMask[side]==null)
            {
                wingMask[side]=new Texture2D(512,40,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                wingGold[side]=new Texture2D(512,40,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                var mask=new Color[512*40];var fill=new Color[512*40];
                for(int y=0;y<40;y++)for(int x=0;x<512;x++)
                {
                    int cut=Mathf.RoundToInt(21*y/39f);bool inside=right?x>=cut:x<512-cut;
                    mask[y*512+x]=inside?Color.white:Color.clear;
                    fill[y*512+x]=inside?Color.Lerp(new Color(1,.39f,.025f),new Color(1,.98f,.62f),y/39f):Color.clear;
                }
                wingMask[side].SetPixels(mask);wingMask[side].Apply();wingGold[side].SetPixels(fill);wingGold[side].Apply();
            }
            Color old=GUI.color;GUI.color=tint;GUI.DrawTexture(r,gold?wingGold[side]:wingMask[side]);GUI.color=old;
        }
        void HealthRail(Rect rail,float hp,float trail,bool right)
        {
            Wing(new Rect(rail.x,rail.y+3,rail.width,rail.height),new Color(0,0,0,.85f),right);
            Wing(Inset(rail,-2),new Color(.56f,.045f,.045f,.8f),right);Wing(rail,new Color(.78f,.79f,.82f),right);
            Wing(Inset(rail,1),new Color(.20f,.045f,.055f),right);Wing(Inset(rail,3),new Color(.015f,.018f,.025f),right);
            Rect inner=Inset(rail,4);hp=Mathf.Clamp01(hp);trail=Mathf.Clamp01(trail);
            // Keep the bevel fixed; scaling a partial mask lets it overlap the outside frame.
            LifeFill(inner,Mathf.Max(hp,trail),new Color(.91f,.13f,.06f),right,false);
            LifeFill(inner,hp,hp<.2f?new Color(1,.40f,.25f):Color.white,right,true);
        }
        void LifeFill(Rect inner,float fraction,Color tint,bool right,bool gold)
        {
            float width=inner.width*Mathf.Clamp01(fraction);if(width<=0)return;
            Rect clip=new Rect(right?inner.x:inner.xMax-width,inner.y,width,inner.height);
            GUI.BeginGroup(clip);
            Wing(new Rect(inner.x-clip.x,0,inner.width,inner.height),tint,right,gold);
            GUI.EndGroup();
        }
        void Orb(Rect r,Color color)
        {
            if(roundOrb==null)
            {
                roundOrb=new Texture2D(20,20,TextureFormat.RGBA32,false){filterMode=FilterMode.Point};var pixels=new Color[400];
                for(int y=0;y<20;y++)for(int x=0;x<20;x++)pixels[y*20+x]=(x-9.5f)*(x-9.5f)+(y-9.5f)*(y-9.5f)<=90?Color.white:Color.clear;
                roundOrb.SetPixels(pixels);roundOrb.Apply();
            }
            Color old=GUI.color;GUI.color=color;GUI.DrawTexture(r,roundOrb);GUI.color=old;
        }
        void WinStamps(float x,int won,int count,bool right)
        {
            for(int i=0;i<count;i++)
            {
                float px=x+(right?1:-1)*i*18;Rect r=new Rect(px,20,13,13);bool earned=i<won;
                if(earned)Orb(Inset(r,-2),new Color(1,.47f,.12f,.3f));Orb(r,new Color(.73f,.74f,.78f));
                Orb(Inset(r,1),new Color(.16f,.13f,.16f));Orb(Inset(r,3),earned?new Color(1,.81f,.30f):new Color(.035f,.04f,.05f));
                if(earned)Fill(new Rect(px+4,23,4,2),new Color(1,1,.87f));
            }
        }
        void TimerDigits(Rect r,string text,Color ink)
        {
            var edge=MakeStyle(73,new Color(.77f,.78f,.83f),TextAnchor.MiddleCenter,true);
            edge.hover.textColor=edge.active.textColor=edge.focused.textColor=edge.normal.textColor;
            for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)if(x!=0 || y!=0)Label(new Rect(r.x+x*2,r.y+y*2,r.width,r.height),text,edge);
            var face=MakeStyle(73,ink,TextAnchor.MiddleCenter,true);face.hover.textColor=face.active.textColor=face.focused.textColor=ink;Label(r,text,face);
        }
        void FightName(Rect r,string name,bool right)
        {
            Matrix4x4 original=GUI.matrix;Matrix4x4 slant=Matrix4x4.identity;slant.m01=-.13f;
            GUI.matrix=original*Matrix4x4.Translate(new Vector3(r.center.x,r.center.y,0))*slant*Matrix4x4.Translate(new Vector3(-r.center.x,-r.center.y,0));
            CombatText(r,name,MakeStyle(20,Color.white,right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft,true));GUI.matrix=original;
        }
        void DrawExamCombatHUD()
        {
            if(examMatch!=null && examMatch.Hero(0)!=null){DrawApprovedCombatHUD();return;}
            if(examMatch==null || examMatch.Hero(0)==null)return;
            HudPlate(new Rect(20,12,522,93),Charcoal);
            HudPlate(new Rect(738,12,522,93),Charcoal);
            HudPlate(new Rect(550,24,180,66),new Color(.16f,.025f,.035f,.94f));
            for(int side=0;side<2;side++)
            {
                bool right=side==1;float edge=right?1174:30;
                var hero=historicalHeroes[teamSelection[side,0]];
                Rect avatar=new Rect(edge,22,66,66);
                if(hero.Avatar!=null)GUI.DrawTexture(avatar,hero.Avatar,ScaleMode.ScaleAndCrop,true);
                Border(avatar,Metal,2);
                float textX=right?756:105;
                Color accent=right?new Color(.24f,.68f,.96f):new Color(.95f,.36f,.18f);
                CombatText(new Rect(textX,15,400,20),right?"MANLALARO 2":"MANLALARO 1",MakeStyle(13,accent,right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft,true));
                FightName(new Rect(textX,32,400,28),examMatch.Hero(side).fighterName,right);
                float railX=right?759:106;
                string streakLabel=examMatch.Dizzy(side)?"NAHILO":"MAGKASUNOD NA TAMA   "+examMatch.HudStreak(side)+" / 5";
                CombatText(new Rect(railX,57,395,20),streakLabel,MakeStyle(13,examMatch.Dizzy(side)?new Color(1,.78f,.30f):Metal,right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft,false));
                for(int i=0;i<5;i++)
                {
                    float x=right?1112-i*59:railX+i*59;
                    Rect cell=new Rect(x,79,51,24);
                    bool landed=i<examMatch.HudStreak(side);
                    Fill(cell,landed?accent:new Color(.06f,.09f,.13f,.97f));
                    Border(cell,landed?new Color(1f,.88f,.62f):new Color(accent.r,accent.g,accent.b,.75f),2);
                    Fill(new Rect(x+3,79,8,3),Charcoal);
                    Fill(new Rect(x+40,100,8,3),Charcoal);
                    CombatText(new Rect(x,79,51,24),(i+1).ToString(),MakeStyle(15,landed?Color.white:accent,TextAnchor.MiddleCenter,true));
                }
            }
            CombatText(new Rect(556,30,168,39),"SUNTUKAN",MakeStyle(21,Color.white,TextAnchor.MiddleCenter,true));
            CombatText(new Rect(558,67,164,17),"UNANG MAHULOG, TALO",MakeStyle(10,new Color(1,.79f,.46f),TextAnchor.MiddleCenter,false));
        }
        void SuperGauge(int side,FighterController f)
        {
            bool right=side==1;float x=right?952:28;float ratio=Mathf.Clamp01(f.meter/100);Color color=ratio>=1?new Color(1,.74f,.25f):new Color(.26f,.72f,.95f);
            CombatText(new Rect(x,660,300,22),ratio>=1?"SUPER / MAX":ratio>=.5f?"SPECIAL READY":"SUPER",MakeStyle(14,Color.white,right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft,true));
            Rect r=new Rect(x,686,300,13);HudPlate(r,Metal);HudPlate(Inset(r,2),Charcoal);
            Fill(new Rect(right?r.xMax-3-294*ratio:r.x+3,r.y+3,294*ratio,7),color);Fill(new Rect(x+149,688,2,9),new Color(.05f,.09f,.14f));
        }
        void ReserveHUD(int side)
        {
            bool right=side==1;float x=right?907:90;var team=match.teams[side];var f=team.Reserve;
            PortraitView(new Rect(x,116,39,43),f.data,f.Palette,right);Border(new Rect(x,116,39,43),new Color(.7f,.75f,.82f),1);
            CombatText(new Rect(x+48,111,231,25),f.data.fighterName+(f.knockedOut?" / OUT":""),MakeStyle(17,Color.white,TextAnchor.MiddleLeft,true));
            HealthRail(new Rect(x+48,140,216,12),f.health/f.data.maxHealth,f.health/f.data.maxHealth,right);
            string tag=f.knockedOut?"OUT":team.tagCooldown<=0?"TAG READY":"TAG "+Mathf.CeilToInt(team.tagCooldown);
            CombatText(new Rect(x,163,270,22),tag+" / ASSIST "+(team.assistCooldown<=0 && !f.knockedOut?"READY":Mathf.CeilToInt(team.assistCooldown).ToString()),MakeStyle(11,new Color(.9f,.9f,.86f),right?TextAnchor.MiddleRight:TextAnchor.MiddleLeft,true));
        }
        void ArcadeAnnouncement(string text,bool red=false)
        {
            float duration=match.phase==RoundPhase.IntroRound?.8f:match.phase==RoundPhase.IntroReady?.65f:.4f;
            float age=duration-match.PhaseTimeRemaining;float scale=match.phase==RoundPhase.Ending?1:Mathf.Lerp(1.16f,1,Mathf.Clamp01(age/.13f));
            Matrix4x4 previous=GUI.matrix;var shear=Matrix4x4.identity;shear.m01=-.12f;
            GUI.matrix=previous*Matrix4x4.TRS(new Vector3(640,338,0),Quaternion.identity,new Vector3(scale,scale,1))*shear*Matrix4x4.Translate(new Vector3(-640,-338,0));
            Rect r=new Rect(95,278,1090,130);int size=text.Length>18?64:text.Length>12?82:104;
            var style=MakeStyle(size,new Color(.015f,.005f,.005f),TextAnchor.MiddleCenter,true);
            for(int i=0;i<8;i++){float dx=i%3-1,dy=i/3-1;Label(new Rect(r.x+dx*3,r.y+dy*3,r.width,r.height),text,style);}
            for(int band=0;band<8;band++)
            {
                float start=band*r.height/8,height=r.height/8+1;Color color=Color.Lerp(red?new Color(1,.9f,.68f):new Color(1,1,.86f),red?new Color(.95f,.025f,.015f):new Color(1,.38f,.025f),band/7f);
                style.normal.textColor=style.hover.textColor=style.active.textColor=style.focused.textColor=color;
                GUI.BeginGroup(new Rect(r.x,r.y+start,r.width,height));Label(new Rect(0,-start,r.width,r.height),text,style);GUI.EndGroup();
            }
            GUI.matrix=previous;
        }
        void DrawHUD()
        {
            if(match==null || match.fighters[0]==null)return;UpdateHudReadouts();
            for(int side=0;side<2;side++)
            {
                var f=match.fighters[side];bool right=side==1;float x=right?705:90,portrait=right?1198:22;Color color=right?new Color(.28f,.76f,1):new Color(1,.27f,.13f);
                PortraitView(new Rect(portrait,13,60,58),f.data,f.Palette,right);Border(new Rect(portrait,13,60,58),Metal,2);
                HealthRail(new Rect(x,41,485,28),f.health/f.data.maxHealth,hudTrail[side],right);
                FightName(new Rect(right?x+150:x+4,75,330,27),f.data.fighterName,right);
                CombatText(new Rect(portrait,89,60,20),side==1 && mode==MatchMode.SinglePlayer?"CPU":"P"+(side+1),MakeStyle(13,color,TextAnchor.MiddleCenter,true));
                WinStamps(right?710:554,match.wins[side],settings.WinsNeeded,right);
                if(settings.tagTeam)ReserveHUD(side);SuperGauge(side,f);
                if(screen==ScreenId.Fight && f.ComboCount>1 && match.SimulationTime<f.ComboUntil)
                {
                    float cx=right?1052:40;CombatText(new Rect(cx,230,190,66),f.ComboCount+" HITS",MakeStyle(38,Color.white,TextAnchor.MiddleLeft,true));
                }
            }
            Color clock=match.timeLeft<=10 && settings.timerSeconds>0?new Color(.55f,.025f,.035f):new Color(.12f,.015f,.035f);
            TimerDigits(new Rect(580,13,120,78),settings.timerSeconds==0?"INF":Mathf.CeilToInt(match.timeLeft).ToString("00"),clock);
            CombatText(new Rect(567,93,146,24),match.IsFinalRound?"FINAL ROUND":"ROUND "+match.roundNumber,MakeStyle(14,match.IsFinalRound?new Color(1,.69f,.28f):Color.white,TextAnchor.MiddleCenter,true));
            if(screen!=ScreenId.Fight)return;
            if(match.phase==RoundPhase.Ending)ArcadeAnnouncement(match.PhaseTimeRemaining>1?match.LastReason:match.Banner,match.PhaseTimeRemaining>1);
            else if(!string.IsNullOrEmpty(match.Banner))ArcadeAnnouncement(match.Banner,match.phase==RoundPhase.IntroFight);
            if(match.specialFighter!=null && Time.unscaledTime<match.specialUntil)CombatText(new Rect(300,164,680,48),match.SpecialLabel,MakeStyle(30,new Color(1,.79f,.38f),TextAnchor.MiddleCenter,true));
            if(match.stage!=null && Time.unscaledTime<match.stage.eventUntil && match.phase!=RoundPhase.Ending)CombatText(new Rect(290,220,700,52),match.stage.eventMessage,MakeStyle(32,Color.white,TextAnchor.MiddleCenter,true));
        }
    }
}
