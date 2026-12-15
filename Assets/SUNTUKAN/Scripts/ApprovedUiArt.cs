using UnityEngine;

namespace Suntukan
{
    // The approved screen images stay intact. Live names, settings, icons,
    // and hit markers are drawn over them by the existing menu controllers.
    public static class ApprovedUiArt
    {
        static Texture2D menu, settings, controls, roster, matchHud;
        static Texture2D Load(ref Texture2D cache, string name)
        {
            if (cache == null)
            {
                cache = Resources.Load<Texture2D>("UI/Approved/" + name);
                if (cache != null) cache.filterMode = FilterMode.Point;
            }
            return cache;
        }
        public static Texture2D MainMenu => Load(ref menu, "MainMenu");
        public static Texture2D Settings => Load(ref settings, "Settings");
        public static Texture2D Controls => Load(ref controls, "Controls");
        public static Texture2D Roster => Load(ref roster, "Roster");
        public static Texture2D MatchHud => Load(ref matchHud, "MatchHudReference");
        public static bool DrawPage(Texture2D artwork)
        {
            if (artwork == null) return false;
            GUI.DrawTexture(new Rect(0, 0, 1280, 720), artwork, ScaleMode.StretchToFill, true);
            return true;
        }
    }
}
