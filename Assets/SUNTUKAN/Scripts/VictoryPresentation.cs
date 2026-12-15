using UnityEngine;

namespace Suntukan
{
    public sealed partial class SuntukanGame
    {
        void DrawVictorySprite(Rect area,FighterData fighter,int palette,float seconds,bool mirrored)
        {
            if(fighter.victoryFrames==null || fighter.victoryFrames.Length==0){DrawFighter(area,fighter,palette,true,mirrored);return;}
            // The last imported pose raises several fists into the top of
            // their frame. Settle on the preceding full silhouette in results.
            int frame=Mathf.Min(fighter.VictoryFrameIndex(seconds),2);
            var sprite=PaletteLibrary.Get(fighter.victoryFrames[frame],palette);
            Rect uv=fighter.victoryPreviewUv;
            float w=sprite.texture.width*uv.width,h=sprite.texture.height*uv.height;
            float scale=Mathf.Min(area.width/w,area.height/h)*.92f;
            Rect fitted=new Rect(area.center.x-w*scale*.5f,area.yMax-h*scale,
                w*scale,h*scale);
            if(mirrored)uv=new Rect(uv.xMax,uv.y,-uv.width,uv.height);
            GUI.DrawTextureWithTexCoords(fitted,sprite.texture,uv);
        }

        Texture2D classicModeArtwork,tagModeArtwork;
        Texture2D computerOpponentArtwork,localOpponentArtwork;
        void DrawOpponentArtwork(Rect area,bool computer)
        {
            if(computerOpponentArtwork==null)computerOpponentArtwork=Resources.Load<Texture2D>("UI/OpponentV14/Computer");
            if(localOpponentArtwork==null)localOpponentArtwork=Resources.Load<Texture2D>("UI/OpponentV14/Local");
            var artwork=computer?computerOpponentArtwork:localOpponentArtwork;
            GUI.BeginGroup(area);
            FlowText(new Rect(0,0,area.width,52),computer?"LABAN SA KOMPYUTER":"DALAWANG MANLALARO",24,true,FlowFocus,TextAnchor.MiddleCenter);
            if(artwork!=null)
            {
                // Reviewed alpha bounds plus two source pixels of padding: keep complete props,
                // remove only empty canvas from the view, and preserve uniform proportions.
                Rect uv=computer?new Rect(142/1402f,33/1122f,1203/1402f,1007/1122f):new Rect(19/1402f,286/1122f,1364/1402f,509/1122f);
                Rect content=new Rect(10,52,area.width-20,area.height-87);
                float w=artwork.width*uv.width,h=artwork.height*uv.height;
                float scale=Mathf.Min(content.width/w,content.height/h);
                Rect fitted=new Rect(content.center.x-w*scale*.5f,content.center.y-h*scale*.5f,w*scale,h*scale);
                GUI.DrawTextureWithTexCoords(fitted,artwork,uv);
            }
            FlowText(new Rect(14,area.height-34,area.width-28,32),"SUNTOK NANG TUWID / ITULAK SA GILID NG LARANGAN",14,true,FlowMuted,TextAnchor.MiddleCenter);
            GUI.EndGroup();
        }
        void DrawBattleFormat(Rect area,bool tag)
        {
            if(classicModeArtwork==null)classicModeArtwork=Resources.Load<Texture2D>("UI/ModeV15/Classic");
            if(tagModeArtwork==null)tagModeArtwork=Resources.Load<Texture2D>("UI/ModeV15/TagTeam");
            var artwork=tag?tagModeArtwork:classicModeArtwork;
            GUI.BeginGroup(area);
            FlowText(new Rect(0,0,area.width,52),tag?"DALAWA LABAN SA DALAWA":"ISA LABAN SA ISA",29,true,FlowFocus,TextAnchor.MiddleCenter);
            if(artwork!=null)
            {
                // Reviewed solid-alpha bounds with edge padding; fit complete gloves uniformly.
                Rect uv=tag?new Rect(54/1402f,220/1122f,1328/1402f,602/1122f):new Rect(19/1402f,325/1122f,1365/1402f,456/1122f);
                Rect content=new Rect(10,52,area.width-20,area.height-87);
                float w=artwork.width*uv.width,h=artwork.height*uv.height;
                float scale=Mathf.Min(content.width/w,content.height/h);
                Rect fitted=new Rect(content.center.x-w*scale*.5f,content.center.y-h*scale*.5f,w*scale,h*scale);
                GUI.DrawTextureWithTexCoords(fitted,artwork,uv);
            }
            FlowText(new Rect(14,area.height-34,area.width-28,32),tag?"PALITAN ANG KAKAMPI / HUMINGI NG TULONG":"ISANG BAYANI / ISANG KALABAN",14,true,FlowMuted,TextAnchor.MiddleCenter);
            GUI.EndGroup();
        }
    }
}
