using UnityEngine;
namespace Suntukan
{
    public sealed class TeamState
    {
        public FighterController[] members;
        public int activeIndex;
        public FighterController Active=>members[activeIndex];
        public FighterController Reserve=>members.Length<2?null:members[1-activeIndex];
        public float tagCooldown,assistCooldown,transition,assistTime;
        public bool Assisting=>assistTime>0;
        public bool Switching=>transition>0;
        public bool Eliminated{get{foreach(var f in members)if(!f.knockedOut)return false;return true;}}
        Vector2 entry;
        bool swapped,assistLaunched,assistLeaving;
        float assistEntry;
        public void Reset(float floor)
        {
            activeIndex=0;tagCooldown=assistCooldown=transition=assistTime=0;assistLaunched=assistLeaving=false;
            for(int i=0;i<members.Length;i++)
            {
                var f=members[i];f.gameObject.SetActive(true);f.ResetRound(new Vector2(f.slot==0?-2.3f:2.3f,floor),floor);f.gameObject.SetActive(i==0);
            }
        }
        public bool Tag(bool forced=false)
        {
            if(Reserve==null || Reserve.knockedOut || Switching || Assisting || (!forced && (tagCooldown>0 || !Active.CanTag)))return false;
            entry=Active.transform.position;transition=.32f;swapped=false;Active.CancelAttack();Active.TagPose(false);tagCooldown=3.5f;ArcadeAudio.PlayFighter(Active.data,"tag",.62f);return true;
        }
        public bool Assist()
        {
            if(Reserve==null || Reserve.knockedOut || Switching || Assisting || assistCooldown>0 || !Active.CanAssist)return false;
            Reserve.gameObject.SetActive(true);
            float spawn=Active.transform.position.x-Active.facing*1.15f;
            var director=Active.GetComponentInParent<MatchDirector>();
            if(director!=null)spawn=Mathf.Clamp(spawn,director.stage.data.leftBoundary+.6f,director.stage.data.rightBoundary-.6f);
            Reserve.EnterAt(new Vector2(spawn,Active.GroundY));Reserve.SetFacing(Active.facing);Reserve.TagPose(true);
            assistLaunched=assistLeaving=false;assistEntry=.1f;assistTime=1.65f;assistCooldown=6;ArcadeAudio.PlayFighter(Reserve.data,"assist",.62f);return true;
        }
        public void CancelAssist()
        {
            assistTime=0;assistLaunched=assistLeaving=false;
            if(Reserve!=null){Reserve.CancelAttack();Reserve.gameObject.SetActive(false);}
        }
        void LeaveAssist()
        {
            assistLeaving=true;assistTime=.18f;Reserve.CancelAttack();Reserve.TagPose(false);
        }
        void TickAssist(float dt,FighterController opponent)
        {
            assistTime-=dt;assistEntry=Mathf.Max(0,assistEntry-dt);
            if(assistLeaving)
            {
                Reserve.Tick(new FighterCommand{move=-Reserve.facing},opponent,dt,true);
                if(assistTime<=0)CancelAssist();return;
            }
            if(assistTime<=0){LeaveAssist();return;}
            if(Reserve.knockedOut){Reserve.Tick(default,opponent,dt,false);return;}
            if(!assistLaunched)
            {
                float distance=Mathf.Abs(opponent.transform.position.x-Reserve.transform.position.x);
                if(assistEntry<=0 && Reserve.StunRemaining<=0 && distance<=Reserve.data.assistAttack.range+.35f)
                {Reserve.SetFacing(opponent.transform.position.x>=Reserve.transform.position.x?1:-1);Reserve.BeginAssist();assistLaunched=true;}
                else
                {
                    float direction=Mathf.Sign(opponent.transform.position.x-Reserve.transform.position.x);
                    Reserve.Tick(new FighterCommand{move=direction},opponent,dt,true);return;
                }
            }
            Reserve.Tick(default,opponent,dt,false);
            if(!Reserve.IsAttacking && Reserve.StunRemaining<=0)LeaveAssist();
        }
        public void Tick(float dt,FighterController opponent)
        {
            tagCooldown=Mathf.Max(0,tagCooldown-dt);assistCooldown=Mathf.Max(0,assistCooldown-dt);
            if(transition>0)
            {
                transition=Mathf.Max(0,transition-dt);
                if(transition<.16f && !swapped)
                {
                    var old=Active;old.gameObject.SetActive(false);activeIndex=1-activeIndex;
                    Active.gameObject.SetActive(true);Active.EnterAt(entry);Active.TagPose(true);Active.AdoptCombo(old);swapped=true;
                }
            }
            if(Assisting)TickAssist(dt,opponent);
        }
        public float HealthFraction(){float total=0;foreach(var f in members)total+=f.health/f.data.maxHealth;return total/members.Length;}
    }
}
