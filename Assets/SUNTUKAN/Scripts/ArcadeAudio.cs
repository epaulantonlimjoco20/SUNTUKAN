using System.Collections.Generic;
using UnityEngine;

namespace Suntukan
{
    // UI stingers remain shared; combat effects are short prerecorded offline WAVs per fighter.
    public sealed class ArcadeAudio : MonoBehaviour
    {
        static ArcadeAudio instance;
        static readonly string[] combatCues={
            "light_swing","light_hit","heavy_swing","heavy_hit","kick_swing","kick_hit",
            "grab_swing","grab_hit","air_swing","air_hit","low_swing","low_hit",
            "special_swing","special_charge","special_hit","ultimate_swing","ultimate_hit",
            "guard","hurt","knockout","dash","dodge","jump","land","tag","assist"
        };
        AudioSource source;
        AudioClip move, confirm, punchSwing, punchImpact, dizzy, fall, victory;
        readonly Dictionary<string,AudioClip> combatClips=new Dictionary<string,AudioClip>();
        readonly Dictionary<string,int> nextVariant=new Dictionary<string,int>();
        void Awake()
        {
            instance = this; source = gameObject.AddComponent<AudioSource>(); source.spatialBlend = 0;
            move = Tone(570, .04f, .12f); confirm = Tone(880, .09f, .18f);
            punchSwing = Tone(310, .07f, .14f, true);
            punchImpact = Tone(145, .14f, .28f, true);
            dizzy = Tone(780, .36f, .13f);
            fall = Tone(105, .43f, .22f, true);
            victory = Tone(660, .48f, .18f);
        }
        void Update(){if(source!=null)source.volume=VoiceSettingsManager.Effects;}
        static AudioClip Tone(float frequency, float seconds, float gain, bool noise = false)
        {
            const int rate = 22050; var samples = new float[(int)(rate * seconds)];
            uint seed = 17;
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / samples.Length; seed = seed * 1664525 + 1013904223;
                float random = (seed & 65535) / 32768f - 1;
                samples[i] = (Mathf.Sin(i * frequency * (1 - t * .65f) * 2 * Mathf.PI / rate) * .7f + (noise ? random * .3f : 0)) * (1 - t) * gain;
            }
            var clip = AudioClip.Create("Temporary synthesized arcade feedback", samples.Length, 1, rate, false); clip.SetData(samples, 0); return clip;
        }
        public static void Play(string cue)
        {
            if (instance == null) return;
            var a = instance; var clip = cue == "move" ? a.move : cue == "confirm" ? a.confirm :
                cue == "punch_swing" ? a.punchSwing : cue == "punch_hit" ? a.punchImpact :
                cue == "dizzy" ? a.dizzy : cue == "fall" ? a.fall : cue == "victory" ? a.victory : null;
            if(clip!=null)a.source.PlayOneShot(clip);
        }
        static string FighterPath(FighterData fighter,string cue,int variant)
        {
            if(fighter==null || string.IsNullOrEmpty(fighter.fighterName))return null;
            string id=fighter.fighterName.ToLowerInvariant();
            string folder=char.ToUpperInvariant(id[0])+id.Substring(1);
            return "CombatSfx/"+folder+"/"+cue+"_"+variant.ToString("00");
        }
        AudioClip LoadFighter(FighterData fighter,string cue,int variant)
        {
            string path=FighterPath(fighter,cue,variant);
            if(path==null)return null;
            if(!combatClips.TryGetValue(path,out var clip))
            {
                clip=Resources.Load<AudioClip>(path);
                combatClips[path]=clip;
            }
            return clip;
        }
        public static void PreloadFighter(FighterData fighter)
        {
            if(instance==null || fighter==null)return;
            foreach(string cue in combatCues)for(int variant=0;variant<2;variant++)instance.LoadFighter(fighter,cue,variant);
        }
        public static bool HasFighterCue(FighterData fighter,string cue,int variant)
        {
            return instance!=null && instance.LoadFighter(fighter,cue,variant)!=null;
        }
        public static bool CompleteFighterSet(FighterData fighter)
        {
            if(instance==null || fighter==null)return false;
            foreach(string cue in combatCues)for(int variant=0;variant<2;variant++)
                if(instance.LoadFighter(fighter,cue,variant)==null)return false;
            return true;
        }
        public static void PlayFighter(FighterData fighter,string cue,float gain=1f)
        {
            if(instance==null || fighter==null || gain<=0)return;
            string key=fighter.fighterName+":"+cue;
            int variant=instance.nextVariant.TryGetValue(key,out int next)?next:0;
            instance.nextVariant[key]=1-variant;
            AudioClip clip=instance.LoadFighter(fighter,cue,variant)??instance.LoadFighter(fighter,cue,0);
            if(clip!=null)instance.source.PlayOneShot(clip,Mathf.Clamp01(gain));
        }
    }
}
