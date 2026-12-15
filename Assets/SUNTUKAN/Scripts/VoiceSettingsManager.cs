using UnityEngine;

namespace Suntukan
{
    public enum VoiceFrequency { Minimal, Standard, Full }
    public static class VoiceSettingsManager
    {
        public static float Volume { get=>PlayerPrefs.GetFloat("SUNTUKAN_VOICE_VOLUME",1);set=>PlayerPrefs.SetFloat("SUNTUKAN_VOICE_VOLUME",Mathf.Clamp01(value)); }
        public static float Music { get=>PlayerPrefs.GetFloat("SUNTUKAN_MUSIC_VOLUME",.65f);set=>PlayerPrefs.SetFloat("SUNTUKAN_MUSIC_VOLUME",Mathf.Clamp01(value)); }
        public static float Effects { get=>PlayerPrefs.GetFloat("SUNTUKAN_SFX_VOLUME",1);set=>PlayerPrefs.SetFloat("SUNTUKAN_SFX_VOLUME",Mathf.Clamp01(value)); }
        public static VoiceFrequency Frequency { get=>(VoiceFrequency)Mathf.Clamp(PlayerPrefs.GetInt("SUNTUKAN_VOICE_FREQUENCY",1),0,2);set=>PlayerPrefs.SetInt("SUNTUKAN_VOICE_FREQUENCY",(int)value); }
        // Menu and victory captions are opt-in. A new key preserves the player's prior request to hide subtitles.
        public static bool Subtitles { get=>PlayerPrefs.GetInt("SUNTUKAN_MENU_SUBTITLES",0)==1;set=>PlayerPrefs.SetInt("SUNTUKAN_MENU_SUBTITLES",value?1:0); }
        public static bool AllowSkip { get=>PlayerPrefs.GetInt("SUNTUKAN_DIALOGUE_SKIP",1)==1;set=>PlayerPrefs.SetInt("SUNTUKAN_DIALOGUE_SKIP",value?1:0); }
        public static void Save()=>PlayerPrefs.Save();
    }
    public sealed class VoiceMusicVolume : MonoBehaviour
    {
        public float gain { get; set; } = 1f;
        AudioSource source;
        void Awake(){source=GetComponent<AudioSource>();}
        void Update(){if(source!=null)source.volume=VoiceSettingsManager.Music*Mathf.Clamp01(gain);}
    }
}
