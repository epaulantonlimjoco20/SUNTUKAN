using System.Collections.Generic;
using UnityEngine;

namespace Suntukan
{
    // Creates FighterData for the existing menus from the supplied hero art.
    // Legacy FighterData assets remain in Resources/Fighters as rollback data.
    public static class ExamRosterFactory
    {
        static readonly Dictionary<Texture2D, Texture2D> cleanedFrames = new Dictionary<Texture2D, Texture2D>();
        static readonly Color[] Colors =
        {
            new Color(.84f,.75f,.42f), new Color(.83f,.21f,.23f), new Color(.88f,.38f,.21f),
            new Color(.77f,.45f,.20f), new Color(.88f,.78f,.60f), new Color(.48f,.55f,.86f),
            new Color(.32f,.61f,.87f), new Color(.87f,.82f,.65f)
        };
        public static FighterData[] Create(MidtermHero[] heroes)
        {
            var roster = new FighterData[heroes.Length];
            for (int i = 0; i < heroes.Length; i++)
            {
                var h = heroes[i];
                var data = ScriptableObject.CreateInstance<FighterData>();
                data.name = h.Id;
                data.fighterName = h.Name;
                data.description = h.Description;
                data.accent = Colors[i];
                data.portrait = MakeSprite(h.Portrait, h.Id + "Portrait", new Vector2(.5f,.5f));
                data.idle = Frames(h, 0); data.walk = Frames(h, 1); data.punch = Frames(h, 2);
                data.hurt = Frames(h, 3); data.ko = Frames(h, 4);
                data.victoryFrames = Frames(h, 5);
                // Each imported pose has its own outline inside a 192px cell.
                // Keep a little air around the shared four-frame silhouette,
                // including the head and both shoes, without shrinking it to
                // the full transparent sheet.
                data.previewUv = new Rect(0,0,1,1);
                data.victoryPreviewUv = new Rect(0,0,1,1);
                data.specialArtwork = data.portrait;
                data.visualHeight = 4f; data.moveSpeed = 3.4f;
                data.jumpSpeed = 0; data.maxHealth = 1;
                data.specialName = ""; data.ultimateName = "";
                roster[i] = data;
            }
            return roster;
        }
        public static Sprite MakeSprite(Texture2D texture, string name, Vector2 pivot)
        {
            if (texture == null) return null;
            var sprite = Sprite.Create(texture, new Rect(0,0,texture.width,texture.height), pivot, 100f, 0, SpriteMeshType.FullRect);
            sprite.name = name; return sprite;
        }
        static Rect PreviewBounds(string id)
        {
            switch (id)
            {
                case "JoseRizal": return Bounds(41,36,150,186);
                case "GabrielaSilang": return Bounds(37,36,154,186);
                case "AndresBonifacio": return Bounds(32,37,160,186);
                case "Lapulapu": return Bounds(39,28,152,186);
                case "TandangSora": return Bounds(35,34,156,185);
                case "AntonioLuna": return Bounds(36,33,155,186);
                case "GregorioDelPilar": return Bounds(36,35,151,185);
                case "EmilioAguinaldo": return Bounds(30,36,161,186);
                default: return new Rect(0,0,1,1);
            }
        }
        static Rect Bounds(int left,int top,int right,int bottom) =>
            new Rect(left/192f,(192-bottom)/192f,(right-left)/192f,(bottom-top)/192f);
        static Sprite[] Frames(MidtermHero hero, int state)
        {
            var output = new Sprite[4];
            for (int i = 0; i < output.Length; i++)
                output[i] = MakeSprite(hero.Frames[state][i], hero.Id + state + i, new Vector2(.5f, .035f));
            return output;
        }
        // Several supplied sheets include a flat blue ground strip. Remove only
        // its pixels in a runtime copy; the approved source PNGs remain intact.
        static Texture2D CleanGroundPlatform(string heroId, Texture2D original)
        {
            if (original == null || original.width != 192 || original.height != 192) return original;
            int leftA, rightA, leftB, rightB;
            switch (heroId)
            {
                case "JoseRizal": leftA=59;rightA=89;leftB=103;rightB=130;break;
                case "AndresBonifacio": leftA=48;rightA=79;leftB=112;rightB=150;break;
                case "EmilioAguinaldo": leftA=46;rightA=82;leftB=106;rightB=146;break;
                // Gregorio's newly extracted frames already omit the old
                // platform; removing their bottom pixels would cut his boots.
                default: return original;
            }
            if (cleanedFrames.TryGetValue(original, out var cached)) return cached;
            var temporary=RenderTexture.GetTemporary(192,192,0,RenderTextureFormat.ARGB32);
            var previous=RenderTexture.active;
            Graphics.Blit(original,temporary);
            RenderTexture.active=temporary;
            var copy=new Texture2D(192,192,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            copy.ReadPixels(new Rect(0,0,192,192),0,0);
            RenderTexture.active=previous;
            RenderTexture.ReleaseTemporary(temporary);
            var pixels=copy.GetPixels32();
            // The feet stay in their original pixels; only the horizontal
            // platform outside the two shoe regions is made transparent.
            for(int y=0;y<18;y++)for(int x=0;x<192;x++)
            {
                int index=y*192+x;var color=pixels[index];
                bool shoe=(x>=leftA && x<=rightA)||(x>=leftB && x<=rightB);
                bool coolBlue=color.b>color.g+4 && color.g>color.r+2;
                if(color.a==0)continue;
                if(!shoe) pixels[index]=new Color32(0,0,0,0);
                else if(coolBlue && color.r<50 && color.g<70 && color.b<105)
                    pixels[index]=new Color32(0,0,0,0);
            }
            copy.SetPixels32(pixels);copy.Apply(false,true);
            cleanedFrames.Add(original,copy);
            return copy;
        }
    }
}
