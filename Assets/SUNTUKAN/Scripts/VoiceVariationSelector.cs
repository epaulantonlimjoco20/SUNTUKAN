using System;
using System.Collections.Generic;

namespace Suntukan
{
    // Uses an independent RNG so voice variation cannot alter combat or AI randomness.
    public sealed class VoiceVariationSelector
    {
        readonly Random random;
        readonly Dictionary<string,float> nextAllowed=new Dictionary<string,float>();
        string lastId="";
        public VoiceVariationSelector(int seed){random=new Random(seed);}
        public bool Chance(float probability)=>random.NextDouble()<probability;
        public void Reset(){nextAllowed.Clear();lastId="";}
        public DialogueEntry Pick(IReadOnlyList<DialogueEntry> entries,float now,string target="",string intensity="any",bool requireClip=true)
        {
            // A strong hit should use its dedicated pain take once it exists.
            // Fall back to general takes while the directed clip is pending.
            if(intensity!="any")
            {
                bool exact=false;
                for(int i=0;i<entries.Count;i++)
                    if(entries[i]!=null && entries[i].intensity==intensity && Valid(entries[i],now,target,intensity,requireClip))
                    {exact=true;break;}
                if(exact)
                {
                    var filtered=new List<DialogueEntry>();
                    for(int i=0;i<entries.Count;i++)if(entries[i]!=null && entries[i].intensity==intensity)filtered.Add(entries[i]);
                    entries=filtered;
                }
            }
            bool alternate=false;float total=0;
            for(int i=0;i<entries.Count;i++)if(Valid(entries[i],now,target,intensity,requireClip) && entries[i].id!=lastId)alternate=true;
            for(int i=0;i<entries.Count;i++)if(Valid(entries[i],now,target,intensity,requireClip) && (!alternate||entries[i].id!=lastId))total+=Math.Max(.001f,entries[i].weight);
            if(total<=0)return null;
            double roll=random.NextDouble()*total;
            for(int i=0;i<entries.Count;i++)
            {
                var line=entries[i];if(!Valid(line,now,target,intensity,requireClip)||(alternate&&line.id==lastId))continue;
                roll-=Math.Max(.001f,line.weight);if(roll<=0)return line;
            }
            return null;
        }
        bool Valid(DialogueEntry line,float now,string target,string intensity,bool requireClip)
            =>line!=null && (!requireClip||line.Ready) && (string.IsNullOrEmpty(line.targetId)||line.targetId==target) &&
                (intensity=="any"||line.intensity=="any"||line.intensity==intensity) &&
                (!nextAllowed.TryGetValue(line.id,out float time)||time<=now);
        public void Commit(DialogueEntry line,float now){lastId=line.id;nextAllowed[line.id]=now+line.cooldown;}
    }
}
