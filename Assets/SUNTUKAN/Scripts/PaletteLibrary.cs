using System.Collections.Generic;
using UnityEngine;

namespace Suntukan
{
    // Selective HSV remap preserves luminance, outlines and neutral costume details.
    public static class PaletteLibrary
    {
        static readonly Dictionary<(Sprite, int), Sprite> cache = new Dictionary<(Sprite, int), Sprite>();
        public static Sprite Get(Sprite original, int palette)
        {
            if (original == null || palette == 0) return original;
            if (cache.TryGetValue((original, palette), out var result)) return result;
            var rect = original.rect;
            Color[] colors;
            if (original.texture.isReadable)
                colors = original.texture.GetPixels((int)rect.x, (int)rect.y, (int)rect.width, (int)rect.height);
            else
            {
                // Imported hero sprites are deliberately kept GPU-only. Read
                // the requested region through a temporary render texture
                // only when an alternate costume is actually requested.
                var source = original.texture;
                var target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
                var previous = RenderTexture.active;
                var copy = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);
                try
                {
                    Graphics.Blit(source, target);
                    RenderTexture.active = target;
                    copy.ReadPixels(rect, 0, 0);
                    copy.Apply();
                    colors = copy.GetPixels();
                }
                finally
                {
                    RenderTexture.active = previous;
                    RenderTexture.ReleaseTemporary(target);
                    Object.Destroy(copy);
                }
            }
            for (int i = 0; i < colors.Length; i++)
            {
                var c = colors[i]; Color.RGBToHSV(c, out float h, out float s, out float v);
                bool skin = h > .035f && h < .12f && v > .48f && s < .7f;
                if (c.a > 0 && s > .3f && v > .12f && !skin)
                {
                    var shifted = Color.HSVToRGB(Mathf.Repeat(h + palette * .29f, 1), s, v);
                    shifted.a = c.a; colors[i] = shifted;
                }
            }
            var tex = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels(colors); tex.Apply();
            result = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), original.pivot / rect.size, original.pixelsPerUnit,0,SpriteMeshType.FullRect);
            result.name = original.name + "_PAL_" + palette;
            cache[(original, palette)] = result;
            return result;
        }
    }
}
