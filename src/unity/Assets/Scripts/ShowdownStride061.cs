using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void CheckStride061()
        {
            int oldLook=castIndex;
            bool oldView=fps;
            fps=false;
            for(int look=0;look<3;look++)
            {
                Title();ChooseCast(look);Range();
                hero.Select(1+look);
                hero.model.ImpactRig.ProbeMovement(hero,Expect);
                MoveTo(hero,new Vector3(0,0,2.1f));
                hero.model.ImpactRig.ProbeTreads(hero,Expect);
            }
            fps=oldView;Title();ChooseCast(oldLook);Begin();
        }
    }

    internal sealed partial class CastRig
    {
        // Exercise the native controller and the final solved skeleton together.
        // No hand-authored test poses or overrides of gravity / contact state.
        internal void ProbeMovement(Actor actor,System.Action<bool,string> expect)
        {
            float clock=0;
            const float dt=1/60f;
            bool stable=true;
            void Step(Vector3 move)
            {
                actor.Walk(move,false,dt);
                var p=actor.Pos;
                clock+=dt;
                actor.Animate(clock,dt);
                stable&=actor.Pos==p&&Chest.sqrMagnitude<4&&
                    (bones[55].position-bones[57].position).sqrMagnitude<1.35f&&
                    (bones[60].position-bones[62].position).sqrMagnitude<1.35f;
            }
            for(int i=0;i<8;i++)Step(Vector3.zero);
            float peak=0;
            int steps=0,contactFrames=0;
            float slip=0;
            var patch=new Vector3(0,look==1?-.071f:-.086f,.087f);
            Vector3 Point(int leg)=>bones[leg].position+(bones[leg].rotation*Quaternion.Inverse(rest[leg]))*patch;
            for(int i=0;i<52;i++)
            {
                Vector3 a=Point(55),b=Point(60);
                bool leftLoad=gait.left.plant>.95f,rightLoad=gait.right.plant>.95f;
                Step(Vector3.forward);
                peak=Mathf.Max(peak,gait.balance.lean.x);
                if(Footstep!=0)steps++;
                if(i<25)continue;
                void Observe(Vector3 delta)
                {
                    delta.y=0;
                    slip+=delta.magnitude;
                    contactFrames++;
                }
                if(leftLoad&&gait.left.plant>.95f)Observe(a-Point(55));
                if(rightLoad&&gait.right.plant>.95f)Observe(b-Point(60));
            }
            float drift=slip/Mathf.Max(1,contactFrames);
            expect(peak>2&&steps>=2&&contactFrames>=3&&drift<.027f,
                $"run {look} weight {peak:F2} steps {steps} planted frames {contactFrames} average slip {1000*drift:F1} mm");
            float brake=0;
            for(int i=0;i<31;i++){Step(Vector3.zero);brake=Mathf.Min(brake,gait.balance.lean.x);}
            expect(brake<-.8f&&gait.velocity.magnitude<.04f&&Mathf.Abs(gait.balance.lean.x)<.7f,
                $"stop {look} counter lean {brake:F2} returns to {gait.balance.lean.x:F2}");
            for(int i=0;i<31;i++)Step(Vector3.forward*.355f);
            expect(gait.balance.quiet>.91f&&actor.pace<.5f,"slow gait keeps low stance "+look);
            float bank=0;
            for(int i=0;i<22;i++)
            {
                actor.yaw+=3;
                Step(Quaternion.Euler(0,actor.yaw,0)*Vector3.forward);
                bank=Mathf.Min(bank,gait.balance.roll);
            }
            expect(bank< -2f,"curved run banks into turn "+look+" angle "+bank);
            actor.QueueJump();
            float air=0,cushion=0;
            bool silent=true;
            for(int i=0;i<90;i++)
            {
                Step(Vector3.zero);
                if(!actor.grounded)silent&=Footstep==0;
                air=Mathf.Max(air,gait.air);
                cushion=Mathf.Max(cushion,gait.compression);
            }
            expect(stable&&silent&&air>.97f&&cushion>.035f&&gait.compression<.001f&&actor.grounded,
                $"jump {look} flight {air:F2} landing compression {cushion:F3}m and recovery");
            actor.yaw=0;
        }

        internal void ProbeTreads(Actor actor,System.Action<bool,string> expect)
        {
            const float dt=1/60f;
            int strikes=0;
            float highest=-1,lowest=4,maximumTilt=0;
            for(int i=0;i<186;i++)
            {
                actor.Walk(i<93?Vector3.forward:Vector3.back,false,dt);
                actor.Animate(i*dt,dt);
                if(Footstep==0)continue;
                var sole=Footstep<0?gait.left:gait.right;
                if(!sole.tread)continue;
                strikes++;
                highest=Mathf.Max(highest,FootPosition.y);
                lowest=Mathf.Min(lowest,FootPosition.y);
                int joint=Footstep<0?55:60;
                var q=bones[joint].rotation*Quaternion.Inverse(rest[joint]);
                maximumTilt=Mathf.Max(maximumTilt,Vector3.Angle(Vector3.up,q*Vector3.up));
            }
            expect(strikes>=4&&highest-lowest>1.65f&&maximumTilt<15f&&actor.Pos.y<.2f,
                $"stairs {look} contacts {strikes} heights {lowest:F2} to {highest:F2} max tilt {maximumTilt:F1} end {actor.Pos.y:F2}");
        }
    }
}
