using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Actor
    {
        const float MaxSpeed=5.7f;
        public float cameraLift,evadeAt;
        float takeoffY;
        float grace,queued,flight,fallPeak,oldYaw;
        Vector3 horizontal,blastVelocity;
        internal void Shove(Vector3 push,float heat)
        {
            float force=Mathf.InverseLerp(5,24,heat);
            blastVelocity=Vector3.ClampMagnitude(blastVelocity+push*(1.4f+force*3.2f),5);
            if(force>.54f && grounded)
            {
                dash=0;grace=0;grounded=false;speedY=2.2f+force*.9f;
                takeoffY=Pos.y;flight=0;
            }
        }
        public Vector3 velocity,acceleration;
        public float yawRate,takeoff,impact,cheer;
        public bool grounded,jumped,landed;
        public bool CanJump=>grace>0;
        public void QueueJump()=>queued=.115f;
        void ResetMotion()
        {
            velocity=horizontal=blastVelocity=acceleration=Vector3.zero;
            wallFold=flight=takeoff=impact=yawRate=cheer=oldYaw=fallPeak=queued=0;
            grounded=Physics.Raycast(Pos+Vector3.up*.1f,Vector3.down,.225f,1);
            jumped=landed=false;
            grace=grounded?.09f:0;cameraLift=0;evadeAt=5+id*.22f;takeoffY=Pos.y;
            body.stepOffset=.26f;
        }
        // The capsule is the authority for walls, moving over treads, ceiling
        // clearance and grounding. Substeps bound displacement during a dash.
        public bool Walk(Vector3 move,bool burst,float dt)
        {
            shot=Mathf.Max(0,shot-dt/.16f); sip=Mathf.Max(0,sip-dt/.85f);
            hit=Mathf.Max(0,hit-dt/.4f);cheer=Mathf.Max(0,cheer-dt/1.45f);
            bombCD=Mathf.Max(0,bombCD-dt);cooldown=Mathf.Max(0,cooldown-dt); trigger=Mathf.Max(0,trigger-dt);
            takeoff=Mathf.Max(0,takeoff-dt/.24f);impact=Mathf.Max(0,impact-dt/.30f);
            yawRate=Mathf.Lerp(yawRate,Mathf.Clamp(Mathf.DeltaAngle(oldYaw,yaw)/dt,-440,440),1-Mathf.Exp(-dt*14));
            oldYaw=yaw; body.transform.rotation=Quaternion.Euler(0,yaw,0);
            move=Vector3.ClampMagnitude(move,1);
            bool start=burst && cooldown<=0 && sip<=0 && grounded;
            if(start)
            {
                dash=1; cooldown=3f; heat+=1;
                dashDirection=move.sqrMagnitude>.01f?move.normalized:body.transform.forward;
            }
            jumped=landed=false;
            Vector3 from=Pos;
            var old=velocity;old.y=0;
            int steps=Mathf.Max(1,Mathf.CeilToInt(dt*90-.00001f));
            float h=dt/steps;
            for(int i=0;i<steps;i++) Advance(move,h);
            Vector3 actual=Pos-from;actual.y=0;
            var planar=Vector3.ClampMagnitude(actual/dt,18);
            var response=Vector3.ClampMagnitude((planar-old)/dt,65);
            acceleration=Vector3.Lerp(acceleration,response,1-Mathf.Exp(-dt*20));
            velocity=planar+Vector3.up*(grounded?0:speedY);
            pace=Mathf.Lerp(pace,Mathf.Clamp01(planar.magnitude/MaxSpeed),1-Mathf.Exp(-dt*18));
            if(jumped)takeoffY=from.y;
            float follow=grounded?0:Mathf.Clamp(Pos.y-takeoffY,0,1.35f)*.42f;
            cameraLift=Mathf.Lerp(cameraLift,follow,1-Mathf.Exp(-dt*25));
            return start;
        }
        void Advance(Vector3 input,float dt)
        {
            float gravity=Mathf.Clamp(-Physics.gravity.y*2.35f,12,38);
            bool wasGrounded=grounded;
            if(queued>0 && grace>0)
            {
                queued=grace=0;grounded=false;speedY=Mathf.Sqrt(2*gravity*(Semporna18.Active&&Pos.y<-.95f?3.14f:1.22f));
                takeoff=1;impact=0;jumped=true;
                if(dash>0){dash=0;horizontal=Vector3.ClampMagnitude(horizontal,8.8f);}
            }
            queued=Mathf.Max(0,queued-dt);
            grace=Mathf.Max(0,grace-dt);
            // Steer from current momentum. Preserve lateral motion in free fall.
            Vector3 desired=input*(MaxSpeed*SpeedScale);
            if(Semporna18.Active&&Semporna18.Submerged(Pos))desired*=.46f;
            if(dash>0)
            {
                float push=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.30f,0,dash));
                horizontal=dashDirection*(SpeedScale*Mathf.Lerp(MaxSpeed,16.2f,push));
                dash=Mathf.Max(0,dash-dt/.22f);
            }
            else
            {
                float drive=grounded?(input.sqrMagnitude<.01f?44:Vector3.Dot(input,horizontal)<0?52:36)
                    :(input.sqrMagnitude<.01f?1.5f:9f);
                horizontal=Vector3.MoveTowards(horizontal,desired,dt*drive);
            }
            float previous= speedY;
            speedY=grounded?-2f:Mathf.Max(-26,speedY-gravity*dt);
            float dy=grounded?-2f*dt:(previous+speedY)*.5f*dt;
            var before=Pos;
            float stepHeight=grounded?.26f:0f;
            if(body.stepOffset!=stepHeight)body.stepOffset=stepHeight;
            var flags=body.Move((horizontal+blastVelocity+(Semporna18.Active?Semporna18.Current(Pos):Vector3.zero))*dt+Vector3.up*dy);
            blastVelocity=Vector3.MoveTowards(blastVelocity,Vector3.zero,dt*18.4f);
            if((flags&CollisionFlags.Above)!=0&&speedY>0)speedY=0;
            grounded=(flags&CollisionFlags.Below)!=0&&speedY<=0;
            // Follow the next lower stair only when the last support was real.
            if(!grounded && wasGrounded && speedY<=0 && !jumped &&
               Physics.Raycast(Pos+Vector3.up*.13f,Vector3.down,out var floor,.415f,1)
               &&floor.normal.y>.62f&&floor.distance>=.13f)
            {
                body.Move(Vector3.down*(floor.distance-.105f));
                grounded=body.isGrounded;
            }
            if((flags&CollisionFlags.Sides)!=0)
            {
                Vector3 attained=Pos-before;attained.y=0;
                if(attained.sqrMagnitude<.87f*horizontal.sqrMagnitude*dt*dt)
                    horizontal=Vector3.ClampMagnitude(attained/dt,horizontal.magnitude);
            }
            if(grounded)
            {
                if(!wasGrounded&&flight>.095f&&fallPeak>2f)
                {
                    impact=Mathf.Clamp(fallPeak/9.4f,.32f,1);
                    landed=true;
                }
                grace=.085f;flight=fallPeak=0;speedY=-2;
            }
            else {flight+=dt;fallPeak=Mathf.Max(fallPeak,-speedY);}
        }
    }
}
