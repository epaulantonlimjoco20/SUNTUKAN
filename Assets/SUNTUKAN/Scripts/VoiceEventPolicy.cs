using System;
using UnityEngine;

namespace Suntukan
{
    // One runtime gate for every voice playback path, including old profile assets.
    public static class VoiceEventPolicy
    {
        public static bool AllowsCategory(string category)
        {
            return category=="Selection" || category=="RosterPreview" ||
                   category=="SpritePreview" || category=="MatchVictory";
        }
        public static bool Allows(DialogueEntry line)
        {
            if(line==null || !AllowsCategory(line.category))return false;
            bool monster=string.Equals(line.characterId,"gorath",StringComparison.OrdinalIgnoreCase);
            return monster ? line.nonverbal && string.IsNullOrWhiteSpace(line.spokenText) &&
                             string.IsNullOrWhiteSpace(line.subtitleText)
                           : !line.nonverbal && !string.IsNullOrWhiteSpace(line.spokenText);
        }
    }
}
