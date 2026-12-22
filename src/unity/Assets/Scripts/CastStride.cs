using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        // Read once after Animate. Negative is left, positive right, zero no strike.
        public int Footstep=>runner==null?0:runner.Footstep;
        public Vector3 FootPosition=>runner==null?Root.position:runner.FootPosition;
        public float StridePhase=>runner==null?0:runner.StridePhase;
    }

    internal sealed partial class CastRig
    {
        internal int Footstep{get;private set;}
        internal Vector3 FootPosition{get;private set;}
        internal float StridePhase=>gait.phase;
        const int MotionCount=36;
        int BankOffset=>look==1?MotionCount:0;

        // Matching contact times in all 32 cycles let us crossfade bearings and
        // speed without losing track of the planted shoe. The phase advances
        // by actual ground distance, even if the camera hides the player rig.
        void StrideClock(float dt,Vector3 planar,bool grounded,float impact,bool armed)
        {
            float speed=planar.magnitude;
            float filtered=gait.velocity.magnitude;
            float move=EaseMotion(.15f,1.31f,filtered);
            float moving=EaseMotion(.08f,.76f,speed);
            float jog=EaseMotion(1.95f,4.7f,filtered);
            float input=Mathf.Atan2(planar.x,planar.z)*Mathf.Rad2Deg;
            if(!gait.travelling&&speed>.14f)
            {
                gait.travelling=true;
                gait.bearing=input;
                if(gait.idleTime>.26f||!gait.started)
                {
                    gait.phase=planar.x>.28f?.295f:.795f;
                    gait.started=true;
                }
            }
            if(speed<.11f)
            {
                gait.idleTime+=dt;
                if(filtered<.16f)gait.travelling=false;
            }
            else gait.idleTime=0;
            gait.reversal=Mathf.Max(0,gait.reversal-dt*8.5f);
            float change=Mathf.DeltaAngle(gait.bearing,input);
            // During a direct reversal let the old leg finish braking, then
            // leave in the new direction without a phantom 180-degree turn.
            if(speed>.11f)
            {
                if(Mathf.Abs(change)>139)
                {
                    gait.oldBearing=gait.bearing;
                    gait.reversal=1;
                    gait.bearing=input;
                }
                else gait.bearing+=Mathf.Clamp(change*(1-Mathf.Exp(-dt*23)),-dt*840,dt*840);
                gait.bearing=Mathf.Repeat(gait.bearing,360);
            }
            float radians=gait.bearing*Mathf.Deg2Rad;
            float side=Mathf.Sin(radians),front=Mathf.Cos(radians);
            gait.direction=new Vector3(side,0,front);
            float backwards=Mathf.Min(0,front);
            float scale=1-.24f*side*side-.13f*backwards*backwards;
            // Gather the trailing foot as we cut. Bearing advances continuously,
            // while actual displacement drives the timing on pavement and slopes.
            float cut=Mathf.Clamp01(Mathf.Abs(gait.force.x)/29+Mathf.Abs(gait.turn)/410)*move;
            gait.cut=Mathf.Lerp(gait.cut,cut,1-Mathf.Exp(-dt*(cut>gait.cut?26:12)));
            float length=1+(Style14.stride-1)*jog-.051f*gait.cut;
            float distance=Mathf.Lerp(1.42f,1.69f,Mathf.InverseLerp(0,1.9f,speed));
            distance=Mathf.Lerp(distance,3.48f,EaseMotion(1.95f,4.85f,speed));
            distance=Mathf.Lerp(distance,5.8f,Mathf.InverseLerp(6,16,speed))*scale*length;
            gait.duty=Mathf.Lerp(.394f,.191f,jog)*(1-.19f*side*side);
            // The foot clock follows displacement exactly. Damp the pose
            // weight separately, so a one-frame reversal does not insert an
            // idle pose between two opposite moving samples.
            gait.moving=Mathf.Lerp(gait.moving,move,1-Mathf.Exp(-dt*(move>gait.moving?24:14)));
            if(Mathf.Abs(gait.moving-move)<.001f)gait.moving=move;
            gait.jog=jog;
            float along=Vector3.Dot(gait.direction,gait.force);
            float braking=Mathf.Clamp01(-along/33)*EaseMotion(.07f,.8f,filtered);
            gait.brake=Mathf.Lerp(gait.brake,braking,1-Mathf.Exp(-dt*(braking>gait.brake?30:11)));
            gait.push=Mathf.Lerp(gait.push,Mathf.Clamp01(along/30)*moving,1-Mathf.Exp(-dt*21));
            gait.equip=Mathf.MoveTowards(gait.equip,armed?1:0,dt*7);
            gait.sinceStep+=dt;
            if(!grounded){gait.sinceStep=0;return;}
            float before=gait.phase;
            gait.phase=AdvanceStride(before,speed*dt,distance,gait.duty,
                                     3.48f*scale*length);
            if(impact>.55f||gait.sinceStep<.11f||speed<.29f)return;
            if(gait.phase<before)Footstep=-1;
            else if(before<.5f&&gait.phase>=.5f)Footstep=1;
            if(Footstep!=0)
            {
                gait.sinceStep=0;
                FootPosition=root.TransformPoint(new Vector3(.15f*Footstep,0,.16f));
            }
        }

        // During a dash cover the extra distance in flight. A longer
        // contact would drag the planted leg past its physical reach.
        static float AdvanceStride(float phase,float travel,float distance,float duty,float nominal)
        {
            if(distance<=nominal)return Mathf.Repeat(phase+travel/distance,1);
            float start=phase>=.5f?.5f:0;
            float local=phase-start;
            float loaded=duty*nominal;
            float flight=(.5f*distance-loaded)/(.5f-duty);
            float at=local<duty?local*nominal:loaded+(local-duty)*flight;
            // Remap from the current pose each frame so changing speed does
            // not jump a shoe backwards when the burst comes to an end.
            at+=travel;
            float halves=Mathf.Floor(at/(.5f*distance));
            at-=halves*.5f*distance;
            local=at<loaded?at/nominal:duty+(at-loaded)/flight;
            return Mathf.Repeat(start+.5f*halves+local,1);
        }

        // Four adjacent poses, already in the correct skeleton's local space.
        // Most frames need only a single track (straight walking or jogging).
        struct StrideSample
        {
            readonly Quaternion[] from,to;
            readonly float blend;
            public readonly Vector3 motion;
            public StrideSample(int index,float phase)
            {
                var clip=motionBank.clips[index];
                float at=phase*(clip.count-1);
                int a=(int)at,b=Mathf.Min(a+1,clip.count-1);
                blend=at-a;
                from=clip.rotations[a];to=clip.rotations[b];
                motion=Vector3.Lerp(clip.moves[a],clip.moves[b],blend);
            }
            public Quaternion Read(int i)=>Quaternion.Lerp(from[i],to[i],blend);
        }

        void DirectionalPose(bool armed,float weight,float bearing)
        {
            if(weight<.001f)return;
            float octant=bearing/45f;
            int left=(int)octant&7,right=(left+1)&7;
            float t=octant-Mathf.Floor(octant);
            float jog=gait.jog;
            int index=BankOffset+4+(armed?16:0);
            if(jog>.999f){index+=8;jog=0;}
            if(t>.999f){left=right;t=0;}
            bool turn=t>.001f,run=jog>.001f;
            var a=new StrideSample(index+left,gait.phase);
            var b=turn?new StrideSample(index+right,gait.phase):a;
            var c=run?new StrideSample(index+8+left,gait.phase):a;
            var d=run&&turn?new StrideSample(index+8+right,gait.phase):c;
            var move=Vector3.Lerp(Vector3.Lerp(a.motion,b.motion,t),Vector3.Lerp(c.motion,d.motion,t),jog);
            bones[63].localPosition=Vector3.Lerp(bones[63].localPosition,skin.bindPos[63]+move,weight);
            for(int j=0;j<motionBank.channels.Length;j++)
            {
                int i=motionBank.channels[j];
                Quaternion q=a.Read(j);
                if(turn)q=Quaternion.Lerp(q,b.Read(j),t);
                if(run)
                {
                    var fast=c.Read(j);
                    if(turn)fast=Quaternion.Lerp(fast,d.Read(j),t);
                    q=Quaternion.Lerp(q,fast,jog);
                }
                bones[i].localRotation=weight>.999f?q:Quaternion.Slerp(bones[i].localRotation,q,weight);
            }
        }

        void SampleStride()
        {
            float weight=gait.moving;
            if(gait.reversal>.001f)
            {
                float incoming=weight*(1-EaseMotion(0,1,gait.reversal));
                DirectionalPose(gait.equip>.5f,(weight-incoming)/Mathf.Max(.001f,1-incoming),gait.oldBearing);
                weight=incoming;
            }
            if(gait.equip<=.001f)DirectionalPose(false,weight,gait.bearing);
            else if(gait.equip>=.999f)DirectionalPose(true,weight,gait.bearing);
            else
            {
                float hold=weight*gait.equip;
                DirectionalPose(false,(weight-hold)/Mathf.Max(.001f,1-hold),gait.bearing);
                DirectionalPose(true,hold,gait.bearing);
            }
        }
    }
}
