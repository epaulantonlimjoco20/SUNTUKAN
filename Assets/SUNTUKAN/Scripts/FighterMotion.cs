using UnityEngine;
namespace Suntukan
{
    public sealed partial class FighterController
    {
        float walkVelocity,stateClock,walkPhase,attackTravelTaken,attackTravelTotal,crouchBlend;
        public float CrouchBlend=>crouchBlend;
        public float HurtboxHeight=>capsule!=null?capsule.size.y:height*.9f;
        public string VisualState => visualState;
        public float AnimationClock => stateClock;
        public float MoveVelocity => walkVelocity;
        float StepAttackTravel()
        {
            if(!attacking)return 0;
            float progress=Mathf.SmoothStep(0,1,Mathf.Clamp01(attackClock/Mathf.Max(.01f,attack.startup+attack.active*.3f)));
            float distance=attackTravelTotal*progress;
            float delta=distance-attackTravelTaken;attackTravelTaken=distance;
            return facing*delta;
        }
        int ContactFrame(int count)
        {
            if(data.motionVersion>=11 && !PowerAttack)return Mathf.Min(2,count-1);
            int contact=Mathf.Clamp(Mathf.CeilToInt(count*.5f),1,Mathf.Max(1,count-2));
            if(!PowerAttack && data.specialStyle==SpecialStyle.GaleRush)
                contact=attack.kind==AttackKind.Light?1:attack.kind==AttackKind.Kick?Mathf.Min(3,count-2):Mathf.Min(2,count-2);
            return contact;
        }
        void SampleVisualFrame(float move,float dt)
        {
            if(data==null || sprite==null)return;
            var frames=data.FramesForState(visualState);if(frames==null || frames.Length==0)return;
            int count=frames.Length,index;
            if(attacking)
            {
                int contact=ContactFrame(count);float cursor;
                if(data.motionVersion>=11 && !PowerAttack)
                {
                    if(attackClock<attack.startup)index=attackClock/Mathf.Max(.001f,attack.startup)<.35f?0:1;
                    else if(attackClock<attack.startup+attack.active)index=contact+((attackClock-attack.startup)/Mathf.Max(.001f,attack.active)<.45f?0:1);
                    else index=(attackClock-attack.startup-attack.active)/Mathf.Max(.001f,attack.recovery)<.55f?count-2:count-1;
                    index=Mathf.Clamp(index,0,count-1);AssignVisualFrame(frames,index);return;
                }
                if(attackClock<attack.startup)
                    cursor=Mathf.Clamp01(attackClock/Mathf.Max(.001f,attack.startup))*Mathf.Max(0,contact-1);
                else if(attackClock<attack.startup+attack.active)
                {
                    float active=(attackClock-attack.startup)/Mathf.Max(.001f,attack.active);
                    cursor=contact+Mathf.Clamp01((active-.55f)/.45f)*Mathf.Max(0,count-2-contact);
                }
                else cursor=Mathf.Max(contact,count-2)+Mathf.Clamp01((attackClock-attack.startup-attack.active)/Mathf.Max(.001f,attack.recovery));
                index=Mathf.Clamp(Mathf.FloorToInt(cursor+.35f),0,count-1);
            }
            else if(visualState=="Victory")index=data.VictoryFrameIndex(stateClock);
            else if(visualState=="Crouch" || visualState=="CrouchRise" || visualState=="CrouchBlock" || visualState=="CrouchHurt")
                index=crouchBlend<.48f?0:crouchBlend<.95f?Mathf.Min(1,count-1):count-1;
            else if(visualState=="Walk" || visualState=="Dash")
            {
                walkPhase=Mathf.Repeat(walkPhase+(visualState=="Dash"?pushSpeed:move)*facing*dt/Mathf.Max(.5f,height*.45f),1);
                index=Mathf.Min(count-1,Mathf.FloorToInt(walkPhase*count));
            }
            else
            {
                bool loop=visualState=="Idle";
                float fps=loop?7:visualState=="KO"?10:12;
                int frame=Mathf.FloorToInt(stateClock*fps);
                index=loop?frame%count:Mathf.Min(frame,count-1);
            }
            AssignVisualFrame(frames,index);
        }
        void AssignVisualFrame(Sprite[] frames,int index)
        {
            if(animator!=null && animator.runtimeAnimatorController!=null && animator.HasState(0,Animator.StringToHash(visualState)))
            {
                animator.speed=0;animator.Play(visualState,0,(index+.05f)/frames.Length);animator.Update(0);
            }
            sprite.sprite=frames[index];sourceFrame=sprite.sprite;paletteFrame=null;
            if(Palette>0){paletteFrame=PaletteLibrary.Get(sourceFrame,Palette);sprite.sprite=paletteFrame;}
        }
        void ApplyWeightShift(float move)
        {
            // Authored knee/hip poses supply the movement; never sink standing sprites into the floor.
            float offset=0;
            if(attacking)
            {
                if(attackClock<attack.startup)offset=-.025f*Mathf.Sin(Mathf.Clamp01(attackClock/Mathf.Max(.001f,attack.startup))*Mathf.PI);
                else if(attackClock<attack.startup+attack.active)offset=.045f;
                else offset=.045f*(1-Mathf.Clamp01((attackClock-attack.startup-attack.active)/Mathf.Max(.001f,attack.recovery)));
            }
            else if(stun>0)offset=-.035f;
            visual.localPosition=Vector3.Lerp(visual.localPosition,new Vector3(facing*offset,0,0),.55f);
            visual.localRotation=Quaternion.identity;
        }
        void UpdateCrouchBody(float dt)
        {
            crouchBlend=Mathf.MoveTowards(crouchBlend,crouching?1:0,dt/ .12f);
            float size=height*(crouching?.70f:.90f);
            capsule.size=new Vector2(1.35f,size);capsule.offset=new Vector2(0,size*.5f);
        }
    }
}
