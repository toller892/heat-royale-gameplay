using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Shared supplemental clips use the same rest-space conversion as Runner0..2.
        // Only animated torso and limb channels are stored, not fingers or face.
        sealed class MotionBank
        {
            public readonly byte[] channels;
            public readonly Clip[] clips=new Clip[MotionCount*2];
            public MotionBank()
            {
                var asset=Resources.Load<TextAsset>("Cast/Motion");
                using var reader=new BinaryReader(new MemoryStream(asset.bytes));
                if(reader.ReadInt32()!=0x35304d43)throw new InvalidDataException("Cast motion format");
                channels=reader.ReadBytes(reader.ReadByte());
                for(int i=0;i<clips.Length;i++)
                {
                    var clip=clips[i]=new Clip{count=reader.ReadInt32()};
                    clip.moves=new Vector3[clip.count];clip.rotations=new Quaternion[clip.count][];
                    for(int j=0;j<clip.count;j++)
                        clip.moves[j]=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                    for(int j=0;j<clip.count;j++)
                    {
                        var frame=clip.rotations[j]=new Quaternion[channels.Length];
                        for(int k=0;k<frame.Length;k++)
                            frame[k]=new Quaternion(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                    }
                }
                Resources.UnloadAsset(asset);
            }
        }

        static MotionBank motionBank;
        static Camera motionCamera;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ClearMotionBank(){motionBank=null;motionCamera=null;}

        void BlendMotion(int index,float phase,float weight,bool armed)
        {
            if(weight<.001f)return;
            var clip=motionBank.clips[BankOffset+index];
            float frame=Mathf.Clamp01(phase)*(clip.count-1);
            int a=(int)frame,b=Mathf.Min(clip.count-1,a+1);
            float t=frame-a;
            var move=Vector3.Lerp(clip.moves[a],clip.moves[b],t);
            bones[63].localPosition=Vector3.Lerp(bones[63].localPosition,skin.bindPos[63]+move,weight);
            for(int j=0;j<motionBank.channels.Length;j++)
            {
                int i=motionBank.channels[j];
                if(armed&&i>=22&&i<=49)continue;
                var q=Quaternion.Lerp(clip.rotations[a][j],clip.rotations[b][j],t);
                bones[i].localRotation=Quaternion.Slerp(bones[i].localRotation,q,weight);
            }
        }

        struct Sole
        {
            public Vector3 target,anchor,normal,probe;
            public Quaternion plantedFacing;
            public Quaternion rotation;
            public bool locked,valid,tread;
            public float top;
            public float surface,plant,age;
        }
        struct Locomotion
        {
            public Sole left,right;
            public Balance balance;
            public Vector3 origin,velocity,force,direction;
            public float bearing,oldBearing,reversal,phase,sinceStep,jog,moving,idleTime,brake,push,duty,equip,cut;
            public float fallSpeed,landTime,landing,compression;
            public bool travelling,started;
            public float turn,pivot,flight,air,approach,cushion,sink;
            public bool launched,initialized,wasAirborne;
        }
        Locomotion gait;
        static float EaseMotion(float a,float b,float x)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,x));

        // Drive vertical pose with capsule flight, not elapsed clip time. A low ceiling,
        // walking off a ledge and a full jump can therefore share the same animations.
        void FlightMotion(float dt,float vertical,bool grounded,float takeoff,float impact,bool armed)
        {
            if(!grounded)
            {
                if(!gait.wasAirborne)
                {
                    gait.flight=gait.approach=gait.fallSpeed=0;
                    gait.launched=takeoff>.01f;
                    gait.balance.takeOffSide=gait.phase<.5f?-1:1;
                }
                gait.flight+=dt;
                gait.fallSpeed=Mathf.Max(gait.fallSpeed,-vertical);
                gait.landing=0;
                float delay=gait.launched?0:.045f;
                gait.air=Mathf.Max(gait.air,EaseMotion(delay,delay+.13f,gait.flight));
                if(vertical<-.3f)
                {
                    float reach=Mathf.Clamp(-vertical*.164f+.24f,.68f,2.84f);
                    float proximity=0;
                    if(Physics.Raycast(gait.origin+Vector3.up*.1f,Vector3.down,out var hit,
                        reach+.1f,1,QueryTriggerInteraction.Ignore))
                        proximity=1-EaseMotion(.06f,reach,hit.distance-.1f);
                    gait.approach=Mathf.Lerp(gait.approach,proximity,1-Mathf.Exp(-dt*27));
                }
            }
            else
            {
                if(gait.wasAirborne&&gait.flight>.087f&&impact>0)
                {
                    gait.landing=Mathf.Max(impact,EaseMotion(2,11,gait.fallSpeed));
                    gait.landTime=0;
                }
                gait.air=Mathf.MoveTowards(gait.air,0,dt*10);
                gait.approach=Mathf.Lerp(gait.approach,1,1-Mathf.Exp(-dt*21));
            }
            if(gait.air>.001f)
            {
                float hang=gait.launched?EaseMotion(.12f,.37f,gait.flight):1;
                float brace=gait.approach*gait.air;
                float loop=hang*gait.air*(1-gait.approach);
                float lift=gait.air-brace-loop;
                // Renormalise sequential blends so the base stride retains (1-air).
                BlendMotion(1,(2+7*EaseMotion(0,.27f,gait.flight))/40f,
                    lift/Mathf.Max(.0001f,1-loop-brace),armed);
                BlendMotion(2,Mathf.Repeat(gait.flight*.45f,1),loop/Mathf.Max(.0001f,1-brace),armed);
                BlendMotion(3,1f/38,brace,armed);
            }
            gait.wasAirborne=!grounded;
            // Landings have a quick compression stroke followed by a longer
            // extension. Keep momentum after a running hop, absorb a drop more deeply.
            gait.landTime+=dt;
            float duration=.225f+.216f*gait.landing-.057f*gait.moving;
            float progress=Mathf.Clamp01(gait.landTime/duration);
            float soften=EaseMotion(0,.235f,progress)*(1-EaseMotion(.24f,1,progress));
            gait.cushion=gait.landing*soften;
            float squat=gait.cushion*(.54f-.23f*gait.moving);
            BlendMotion(3,(2+18*progress)/38f,squat,armed);
            gait.compression=gait.cushion*(.071f+.025f*gait.landing);
        }

        internal void MotionPose(float dt,Vector3 velocity,Vector3 acceleration,bool grounded,
            float takeoff,float impact,float yawRate,bool armed,bool show)
        {
            Footstep=0;
            if(show){gait=default;return;}
            var origin=root.position;
            if((origin-gait.origin).sqrMagnitude>4)gait=default;
            var planar=new Vector3(velocity.x,0,velocity.z);
            if(!gait.initialized)
            {
                gait.velocity=planar;gait.initialized=true;
                gait.equip=armed?1:0;gait.sinceStep=1;
            }
            gait.origin=origin;
            float response=1-Mathf.Exp(-dt*16);
            gait.velocity=Vector3.Lerp(gait.velocity,planar,1-Mathf.Exp(-dt*24));
            gait.force=Vector3.Lerp(gait.force,acceleration,response);
            gait.turn=Mathf.Lerp(gait.turn,yawRate,response);
            StrideClock(dt,planar,grounded,impact,armed);
            if(!root.gameObject.activeInHierarchy)
            {
                gait.left=gait.right=default;
                gait.flight=gait.air=gait.sink=0;gait.balance=default;
                gait.wasAirborne=false;
                return;
            }
            if(motionBank==null)motionBank=new MotionBank();
            SampleStride();
            FlightMotion(dt,velocity.y,grounded,takeoff,impact,armed);
            float support=1-gait.air;
            float pivot=EaseMotion(32,145,Mathf.Abs(gait.turn))*(1-gait.moving);
            gait.pivot=Mathf.Repeat(gait.pivot+Mathf.Abs(gait.turn)*dt/118,1);
            bool solve=support>.005f;
            if(solve)
            {
                if(!motionCamera)motionCamera=Camera.main;
                bool near=!motionCamera||(motionCamera.transform.position-origin).sqrMagnitude<27*27;
                float raise=Mathf.Sin(gait.pivot*Mathf.PI*2)*.068f*pivot;
                FootGoal(ref gait.left,55,-1,raise,near,dt);
                FootGoal(ref gait.right,60,1,-raise,near,dt);
            }
            else {gait.left=default;gait.right=default;}
            ShiftWeight(dt,support,pivot,armed);
            if(!solve)return;
            var pelvis=bones[63];
            float lower=Mathf.Max(HipDrop(55,gait.left),HipDrop(60,gait.right));
            gait.sink=Mathf.Lerp(gait.sink,Mathf.Clamp(lower,0,.145f),1-Mathf.Exp(-dt*28));
            pelvis.position-=Vector3.up*(gait.sink*support);
            SolveLeg(55,-1,gait.left,support);
            SolveLeg(60,1,gait.right,support);
            if(Footstep!=0)
            {
                var sole=Footstep<0?gait.left:gait.right;
                FootPosition=new Vector3(sole.target.x,origin.y+sole.surface,sole.target.z);
            }
        }

        // Height of the ankle over the lowest of the heel and the toe box.
        float Clearance(Quaternion shoe,Vector3 normal)
        {
            float h=look==1?.071f:.086f;
            float forward=Vector3.Dot(shoe*Vector3.forward,normal);
            float low=-h*Vector3.Dot(shoe*Vector3.up,normal)
                +Mathf.Min(-.055f*forward,.208f*forward)
                -.049f*Mathf.Abs(Vector3.Dot(shoe*Vector3.right,normal));
            return (.003f-low)/normal.y;
        }

        void FootGoal(ref Sole sole,int id,int side,float raise,bool near,float dt)
        {
            Transform ankle=bones[id];
            Quaternion shoe=ankle.rotation*Quaternion.Inverse(rest[id]);
            float lift=Mathf.Max(0,ankle.position.y-gait.origin.y-Clearance(shoe,Vector3.up));
            // Heel shape is per runner, independent of the contact interval.
            float sprint=EaseMotion(6,13,gait.velocity.magnitude);
            lift*=1-.28f*gait.balance.quiet+(Style14.recovery-1)*gait.moving+.18f*sprint-.17f*gait.cut;
            float turnLift=Mathf.Max(0,raise);
            float phase=Mathf.Repeat(gait.phase+(side>0?.5f:0),1);
            float contact=1-EaseMotion(gait.duty-.026f,gait.duty+.055f,phase);
            // Swing is already decelerating at the end of each authored cycle.
            // Avoid latching an overextended foot before actual ground contact.
            float approach=.951f+.031f*sprint;
            if(phase>approach)contact=EaseMotion(approach,1,phase);
            float plant=Mathf.Lerp(1-EaseMotion(.014f,.089f,lift),contact,gait.moving);
            sole.plant=plant*(1-EaseMotion(.006f,.047f,turnLift))*(1-gait.air);
            var target=ankle.position;
            if(gait.cut>.002f&&gait.moving>.01f)
            {
                // Shorten the free swing *before* the sole is anchored. Never
                // pull the loaded foot inward or move the gameplay capsule.
                var offset=target-gait.origin;
                float across=Vector3.Dot(root.right,offset);
                float wide=Mathf.Max(0,side*across-.108f);
                target-=root.right*(side*wide*gait.cut*.46f*(1-sole.plant));
            }
            target.y=gait.origin.y;
            // Anchor a sole point, not just the ankle, so the heel can rise
            // without moving the ball of the foot across the surface.
            Vector3 shoeOffset=new Vector3(0,look==1?-.071f:-.086f,.087f);
            Vector3 roll=shoe*shoeOffset;
            roll.y=0;
            Vector3 contactPoint=target+roll;
            if(sole.plant<.16f)sole.locked=false;
            if(!sole.locked&&sole.plant>.57f)
            {
                sole.anchor=contactPoint;
                sole.plantedFacing=shoe;
                sole.locked=true;
            }
            if(sole.locked)
            {
                sole.anchor.y=target.y;
                float pin=EaseMotion(.16f,.87f,sole.plant);
                float limit=Mathf.Lerp(.084f,.218f,gait.moving);
                // On a hard reversal keep the supporting shoe in place until
                // toe-off, instead of swivelling both feet through the ground.
                float hold=Mathf.Max(1-gait.moving,gait.reversal);
                var swivel=Quaternion.RotateTowards(shoe,sole.plantedFacing,34);
                shoe=Quaternion.Slerp(shoe,swivel,pin*hold*.83f);
                roll=shoe*shoeOffset;roll.y=0;
                contactPoint=target+roll;
                sole.anchor=contactPoint+Vector3.ClampMagnitude(sole.anchor-contactPoint,limit);
                target=Vector3.Lerp(target,sole.anchor-roll,pin);
            }
            lift*=1-sole.plant*.89f;
            // Two short support queries per nearby moving rig. Reuse the result
            // for a stationary foot; distant opponents use capsule height instead.
            sole.age+=dt;
            if(!sole.valid||sole.age>.105f||(target-sole.probe).sqrMagnitude>.0012f)
            {
                Vector3 n=Vector3.up;
                float top=target.y;
                bool wasTread=sole.tread;
                sole.tread=false;
                if(near&&Physics.Raycast(target+roll+Vector3.up*.535f,Vector3.down,out var hit,1.09f,
                    1,QueryTriggerInteraction.Ignore)&&hit.normal.y>.64f)
                {
                    n=hit.normal;
                    top=hit.point.y;
                    if(n.y<.995f && MarketWorld.OnKopiStairs(hit.point,n))
                    {
                        sole.tread=true;
                        n=Vector3.up;
                        top=MarketWorld.TreadTop(top);
                    }
                    else top-=Vector3.Dot(roll,n)/n.y;
                }
                float response=sole.valid?1-Mathf.Exp(-sole.age*36):1;
                sole.normal=Vector3.Lerp(sole.normal,n,response).normalized;
                // The supporting foot is fixed in world height even while the
                // controller continues climbing. Only the free foot moves up.
                if(!sole.valid || sole.tread!=wasTread)sole.top=top;
                else if(!sole.tread || !sole.locked || Mathf.Abs(sole.top-top)>.27f)
                    sole.top=Mathf.Lerp(sole.top,top,sole.tread?Mathf.Max(.69f,response):response);
                else if(sole.plant<.77f)sole.top=top;
                sole.probe=target;sole.valid=true;sole.age=0;
            }
            sole.surface=Mathf.Clamp(sole.top-target.y,-.39f,.39f);
            if(sole.tread)
            {
                float air=Mathf.InverseLerp(gait.duty,1,phase);
                float swing=Mathf.Sin(Mathf.PI*air);
                lift+=.107f*swing*gait.moving*(1-sole.plant);
                var flat=Quaternion.FromToRotation(shoe*Vector3.up,Vector3.up)*shoe;
                shoe=Quaternion.Slerp(shoe,flat,.89f*sole.plant);
                // A shift of at most a few centimetres centres the ball of the
                // planted shoe on the tread and keeps toes clear of the riser.
                float z=MarketWorld.TreadCentre(sole.top);
                float diff=z-(target.z+(shoe*shoeOffset).z);
                target.z+=Mathf.Clamp(diff,-.128f,.128f)*sole.plant;
            }
            var tilt=Quaternion.FromToRotation(Vector3.up,sole.normal);
            shoe=Quaternion.Slerp(Quaternion.identity,tilt,.32f+.68f*sole.plant)*shoe;
            float height=Clearance(shoe,sole.normal);
            target.y+=height+lift+turnLift+sole.surface*Mathf.Lerp(sole.tread?.85f:.6f,1,sole.plant);
            sole.target=target;
            sole.rotation=shoe*rest[id];
        }

        float HipDrop(int id,Sole sole)
        {
            Vector3 hip=bones[id+2].position,knee=bones[id+1].position;
            float reach=(knee-hip).magnitude+(bones[id].position-knee).magnitude-.006f;
            Vector3 offset=hip-sole.target;
            float height=Mathf.Sqrt(Mathf.Max(0,reach*reach-offset.x*offset.x-offset.z*offset.z));
            return (offset.y-height)*sole.plant;
        }

        void SolveLeg(int id,int side,Sole sole,float weight)
        {
            var thigh=bones[id+2];var calf=bones[id+1];var ankle=bones[id];
            Vector3 hip=thigh.position,knee=calf.position;
            Vector3 target=Vector3.Lerp(ankle.position,sole.target,weight);
            Quaternion footRotation=Quaternion.Slerp(ankle.rotation,sole.rotation,weight);
            float a=(knee-hip).magnitude,b=(ankle.position-knee).magnitude;
            var axis=target-hip;
            if(axis.sqrMagnitude<.0001f)return;
            float d=Mathf.Clamp(axis.magnitude,Mathf.Abs(a-b)+.005f,a+b-.002f);
            axis.Normalize();
            float along=(d*d+a*a-b*b)/(2*d);
            float sideMotion=gait.direction.x*gait.moving;
            float yaw=side*(3.3f+3.75f*Mathf.Abs(sideMotion))+sideMotion*26;
            var pole=Vector3.ProjectOnPlane(root.rotation*Quaternion.Euler(0,yaw,0)*Vector3.forward,axis).normalized;
            var natural=Vector3.ProjectOnPlane(knee-hip,axis);
            // Keep the authored bend if it is already aligned. A firm plant
            // gets more guidance than the folded leg in flight.
            pole=Vector3.Lerp(natural.normalized,pole,weight*(.34f+.5f*sole.plant)).normalized;
            var bend=axis*along+pole*Mathf.Sqrt(Mathf.Max(0,a*a-along*along));
            thigh.rotation=Quaternion.FromToRotation(knee-hip,bend)*thigh.rotation;
            calf.rotation=Quaternion.FromToRotation(ankle.position-calf.position,target-calf.position)*calf.rotation;
            ankle.rotation=footRotation;
        }
    }
}
