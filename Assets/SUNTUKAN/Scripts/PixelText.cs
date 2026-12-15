using System;
using System.Collections.Generic;
using UnityEngine;

namespace Suntukan
{
    // Original block-pixel alphabet; an approximation, not the unidentified menu font.
    public static class PixelText
    {
        static Texture2D atlas;
        static readonly Dictionary<char, int> indices = new Dictionary<char, int>();
        const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 .,:;!?+-=/<>()[ ]%&'_*#|";
        static readonly string[] Glyphs = {
            "01110/11011/11011/11111/11011/11011/11011", "11110/11011/11011/11110/11011/11011/11110",
            "01111/11000/11000/11000/11000/11000/01111", "11110/11011/11011/11011/11011/11011/11110",
            "11111/11000/11000/11110/11000/11000/11111", "11111/11000/11000/11110/11000/11000/11000",
            "01111/11000/11000/11011/11011/11011/01111", "11011/11011/11011/11111/11011/11011/11011",
            "11111/00110/00110/00110/00110/00110/11111", "00111/00011/00011/00011/11011/11011/01110",
            "11011/11011/11110/11100/11110/11011/11011", "11000/11000/11000/11000/11000/11000/11111",
            "11011/11111/11111/11011/11011/11011/11011", "11011/11111/11111/11111/11011/11011/11011",
            "01110/11011/11011/11011/11011/11011/01110", "11110/11011/11011/11110/11000/11000/11000",
            "01110/11011/11011/11011/11111/01110/00011", "11110/11011/11011/11110/11100/11011/11011",
            "01111/11000/11000/01110/00011/00011/11110", "11111/00110/00110/00110/00110/00110/00110",
            "11011/11011/11011/11011/11011/11011/01110", "11011/11011/11011/11011/11011/01110/00100",
            "11011/11011/11011/11011/11111/11111/01010", "11011/11011/01110/00100/01110/11011/11011",
            "11011/11011/01110/00110/00110/00110/00110", "11111/00011/00110/01100/11000/11000/11111",
            "01110/11011/11111/11111/11011/11011/01110", "00110/01110/00110/00110/00110/00110/11111",
            "01110/11011/00011/00110/01100/11000/11111", "11110/00011/00011/01110/00011/00011/11110",
            "11011/11011/11011/11111/00011/00011/00011", "11111/11000/11000/11110/00011/00011/11110",
            "01111/11000/11000/11110/11011/11011/01110", "11111/00011/00110/00110/01100/01100/01100",
            "01110/11011/11011/01110/11011/11011/01110", "01110/11011/11011/01111/00011/00011/11110",
            "00000/00000/00000/00000/00000/00000/00000", "00000/00000/00000/00000/00000/00110/00110",
            "00000/00000/00000/00000/00110/00110/01100", "00000/00110/00110/00000/00110/00110/00000",
            "00000/00110/00110/00000/00110/00110/01100", "00110/00110/00110/00110/00110/00000/00110",
            "01110/11011/00011/00110/00110/00000/00110", "00000/00110/00110/11111/00110/00110/00000",
            "00000/00000/00000/11111/00000/00000/00000", "00000/00000/11111/00000/11111/00000/00000",
            "00001/00011/00110/01100/11000/10000/00000", "00011/00110/01100/11000/01100/00110/00011",
            "11000/01100/00110/00011/00110/01100/11000", "00110/01100/11000/11000/11000/01100/00110",
            "01100/00110/00011/00011/00011/00110/01100", "01110/01100/01100/01100/01100/01100/01110",
            "00000/00000/00000/00000/00000/00000/00000", "01110/00110/00110/00110/00110/00110/01110",
            "11001/11011/00110/01100/11000/11011/10011", "01100/11010/11100/01100/11011/11010/01101",
            "00110/00110/01100/00000/00000/00000/00000", "00000/00000/00000/00000/00000/00000/11111",
            "00000/10101/01110/11111/01110/10101/00000", "01010/11111/01010/01010/11111/01010/00000",
            "00110/00110/00110/00110/00110/00110/00110"
        };
        static void Initialize()
        {
            if (atlas != null) return;
            atlas = new Texture2D(512, 8, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[512*8];
            for (int i = 0; i < Math.Min(Alphabet.Length, Glyphs.Length); i++)
            {
                indices[Alphabet[i]] = i; var rows = Glyphs[i].Split('/');
                for (int y = 0; y < 7; y++) for (int x = 0; x < 5; x++) if (rows[y][x] == '1') pixels[(7-y)*512+i*8+x] = new Color32(255,255,255,255);
            }
            atlas.SetPixels32(pixels); atlas.Apply();
        }
        public static void Draw(Rect rect, string text, GUIStyle style)
        {
            if (string.IsNullOrEmpty(text)) return; Initialize();
            text = text.ToUpperInvariant().Replace('—','-').Replace('–','-').Replace('•','/').Replace('▶','>').Replace('◀','<').Replace('∞','*').Replace('●','*').Replace('○','-').Replace('✓','!');
            float size = Mathf.Max(8, style.fontSize * .82f), advance = size * 6 / 7;
            int columns = Mathf.Max(1, Mathf.FloorToInt(rect.width / advance));
            var lines = new List<string>();
            foreach (var paragraph in text.Split('\n'))
            {
                string line = "";
                foreach (var word in paragraph.Split(' '))
                {
                    if (line.Length > 0 && line.Length + word.Length + 1 > columns) { lines.Add(line); line = ""; }
                    line += (line.Length == 0 ? "" : " ") + word;
                }
                lines.Add(line);
            }
            // Shrink long announcements to fit their box rather than clipping.
            float required = lines.Count * size * 1.5f;
            if (required > rect.height) { float ratio = Mathf.Max(.35f, rect.height / required); size *= ratio; advance *= ratio; }
            bool middle = style.alignment == TextAnchor.MiddleCenter || style.alignment == TextAnchor.MiddleLeft || style.alignment == TextAnchor.MiddleRight;
            float y0 = rect.y + (middle ? Mathf.Max(0, (rect.height-lines.Count*size*1.45f)*.5f) : 0);
            Color before = GUI.color;
            for (int row = 0; row < lines.Count; row++)
            {
                string line = lines[row];
                float x0 = rect.x + (style.alignment == TextAnchor.MiddleCenter ? Mathf.Max(0, (rect.width-line.Length*advance)*.5f) : 0);
                for (int j = 0; j < line.Length; j++)
                {
                    if (!indices.TryGetValue(line[j], out int glyph)) continue;
                    var box = new Rect(Mathf.Round(x0+j*advance), Mathf.Round(y0+row*size*1.45f), size*5/7, size);
                    var uv = new Rect(glyph*8f/512, 1f/8, 5f/512, 7f/8);
                    GUI.color = new Color(0,0,0,.8f); GUI.DrawTextureWithTexCoords(new Rect(box.x+2,box.y+2,box.width,box.height),atlas,uv);
                    GUI.color = style.normal.textColor; GUI.DrawTextureWithTexCoords(box,atlas,uv);
                }
            }
            GUI.color = before;
        }
    }
}
