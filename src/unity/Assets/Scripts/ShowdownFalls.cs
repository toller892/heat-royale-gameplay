using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Native PhysX in its own scene. The match clock owns every substep,
        // including captured frames. Pausing never changes global simulation
        // settings and the limbs never enter gameplay queries or block players.
        Scene fallScene;
        PhysicsScene fallPhysics;
        readonly List<Fall> falls=new List<Fall>(16);

        // Dynamic geometry is represented by kinematic bodies in the debris
        // world. Drive their targets over the same substeps as loose fragments.
        sealed class MovingSurface {
            internal BoxCollider source,shape;
            internal Rigidbody body;
            internal Vector3 start,end;
            internal Quaternion from,to;
        }
        readonly List<MovingSurface> movingSurfaces=new List<MovingSurface>();
        void SampleSurfaces(){
            foreach(var s in movingSurfaces){
                var t=s.source.transform;
                s.shape.enabled=s.source.enabled&&s.source.gameObject.activeInHierarchy;
                s.start=s.body.position;s.end=t.TransformPoint(s.source.center);
                s.from=s.body.rotation;s.to=t.rotation;
                // No impulse across a reset, a spectator time jump, or a long
                // interval where there were no active bodies in the physics scene.
                if(!s.shape.enabled||(s.end-s.start).sqrMagnitude>1.44f){
                    s.body.position=s.start=s.end;s.body.rotation=s.from=s.to;
                }
            }
        }
        void MoveSurfaces(float u){
            foreach(var s in movingSurfaces){
                if(!s.shape.enabled)continue;
                s.body.MovePosition(Vector3.Lerp(s.start,s.end,u));
                s.body.MoveRotation(Quaternion.Slerp(s.from,s.to,u));
            }
        }
        void PrepareFalls()
        {
            if(fallScene.IsValid())return;
            fallScene=SceneManager.CreateScene("Kopi falls "+System.Guid.NewGuid().ToString("N"),
                new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            fallPhysics=fallScene.GetPhysicsScene();
            var shop=Art.Group(null,"Market collision");
            SceneManager.MoveGameObjectToScene(shop.gameObject,fallScene);
            // MarketWorld and MarketProps author the scenery as box colliders,
            // including the rotated stair ramp, rails, window sills and awnings.
            foreach(var source in decor.GetComponentsInChildren<BoxCollider>())
            {
                Transform t=source.transform;
                bool moving=MovingShelter(t);
                if((!source.enabled&&!moving)||source.isTrigger||(Arena&(1<<source.gameObject.layer))==0)continue;
                var child=Art.Group(shop,source.name);
                child.SetPositionAndRotation(t.TransformPoint(source.center),t.rotation);
                var block=child.gameObject.AddComponent<BoxCollider>();
                block.size=Vector3.Scale(source.size,t.lossyScale);
                block.sharedMaterial=source.sharedMaterial;
                if(moving){
                    var rb=child.gameObject.AddComponent<Rigidbody>();
                    rb.isKinematic=true;rb.useGravity=false;
                    block.enabled=source.enabled;
                    movingSurfaces.Add(new MovingSurface{source=source,shape=block,body=rb});
                }
                if(coverByCollider.TryGetValue(source,out var cover))cover.proxies.Add(block);
            }
            foreach(var source in decor.GetComponentsInChildren<CapsuleCollider>()){
                if(!source.enabled||source.isTrigger||(Arena&(1<<source.gameObject.layer))==0)continue;
                var t=source.transform;
                var branch=Art.Group(shop,source.name);
                branch.SetPositionAndRotation(t.position,t.rotation);branch.localScale=t.lossyScale;
                var cylinder=branch.gameObject.AddComponent<CapsuleCollider>();
                cylinder.center=source.center;cylinder.direction=source.direction;
                cylinder.radius=source.radius;cylinder.height=source.height;
                cylinder.sharedMaterial=source.sharedMaterial;
            }
            if(island16||shoal18)foreach(var source in decor.GetComponentsInChildren<MeshCollider>()){
                if(!source.enabled||source.isTrigger||(Arena&(1<<source.gameObject.layer))==0)continue;
                var t=source.transform;
                var c=Art.Group(shop,source.name);
                c.SetPositionAndRotation(t.position,t.rotation);c.localScale=t.lossyScale;
                c.gameObject.AddComponent<MeshCollider>().sharedMesh=source.sharedMesh;
            }
        }

        static Vector3 PushDirection(Actor victim,Actor source,Vector3 impulse)
        {
            Vector3 d=impulse;
            if(d.sqrMagnitude<.0001f && source!=null)d=victim.Pos-source.Pos;
            d.y=0;
            if(d.sqrMagnitude<.001f)d=-victim.body.transform.forward;
            return d.normalized;
        }

        void Flinch(Actor victim,Actor source,float heat,Vector3 impulse=default)
        {
            var push=PushDirection(victim,source,impulse);
            int hand=(victim.id&1)==0?1:-1;
            victim.model.ImpactRig.HitReaction(push,heat,hand);
        }

        void KnockOut(Actor victim,Actor source,float delay=0,Vector3 impulse=default)
        {
            PrepareFalls();
            Vector3 push=PushDirection(victim,source,impulse);
            bool explosive=impulse.sqrMagnitude>.0001f || delay>.001f;
            var fall=new Fall(fallScene,transform,victim,push,explosive,delay,source);
            falls.Add(fall);
        }

        void ClearFalls()
        {
            foreach(var f in falls)f.Remove();
            falls.Clear();
            foreach(var a in team)a.model.ImpactRig.ResetFlinch();
        }

        void ReleaseFalls()
        {
            ReleaseShards();
            movingSurfaces.Clear();
            foreach(var c in covers)c.proxies.Clear();
            if(fallScene.IsValid()&&fallScene.isLoaded)
                SceneManager.UnloadSceneAsync(fallScene);
            fallScene=default;
            fallPhysics=default;
        }

        void TickFalls(float dt)
        {
            if(dt<=0)return;
            fx.trails.StartWarmth(dt);
            foreach(var a in team)
            {
                if(!a.alive||a.heat<60||!a.model.Root.gameObject.activeInHierarchy)continue;
                fx.trails.Warmth(a.id,a.Eye,a.velocity,Mathf.InverseLerp(58,100,a.heat));
            }
            if(falls.Count==0 && shardCount==0)return;
            // At a normal 60 Hz render cadence the joints advance twice per
            // frame. A slow frame still respects the same collision step bound.
            int steps=Mathf.Max(1,Mathf.CeilToInt(dt*120-.0001f));
            SampleSurfaces();
            for(int i=1;i<=steps;i++){
                MoveSurfaces(i/(float)steps);
                fallPhysics.Simulate(dt/steps);
            }
            if(shardCount>0)AgeShards(dt);
            for(int i=falls.Count-1;i>=0;i--)
            {
                var f=falls[i];
                if(!f.Pose(dt)){f.Trail(fx.trails);continue;}
                Vector3 center=f.BurstPosition;
                f.Remove();
                falls.RemoveAt(i);
                fx.blasts.Detonate(center,false);
                BlastImpact(center);
                if(!Guest23&&(phase==Phase.Fight || !hero.alive))BurstHeat(center,f.credit);
                fx.Sound(6,center,!f.local);
            }
        }

        sealed class Fall
        {
            // Rigid proxies stay in a flat, unscaled transform hierarchy.
            // Only their rotations and the root position feed back into the
            // skinned copy. Joint projection can never stretch a mesh limb.
            sealed class Link
            {
                internal Transform bone;
                internal Rigidbody body;
                internal Quaternion bind;
                internal Vector3 offset;
                internal void Follow(bool pelvis)
                {
                    var q=body.rotation;
                    if(pelvis)bone.SetPositionAndRotation(body.position+q*offset,q*bind);
                    else bone.rotation=q*bind;
                }
            }

            readonly Link[] parts=new Link[15];
            int count;
            readonly Transform[] bones;
            readonly Transform model,frame;
            readonly Vector3 start;
            readonly float duration;
            readonly int actorId;
            float age;
            internal readonly bool local;
            internal readonly Actor credit;
            readonly Renderer skin;
            readonly MaterialPropertyBlock flash=new MaterialPropertyBlock();
            internal Vector3 BurstPosition {get;private set;}

            internal Fall(Scene scene,Transform parent,Actor actor,Vector3 push,bool explosive,float delay,Actor source)
            {
                credit=source;
                start=actor.Pos+Vector3.up;
                BurstPosition=start;
                local=actor.id==0;
                actorId=actor.id;
                duration=.415f+Mathf.Clamp(delay,0,.38f)*.40f;
                frame=Art.Group(null,"Fall physics");
                SceneManager.MoveGameObjectToScene(frame.gameObject,scene);
                model=Art.Group(parent,"Overheated "+actor.name);
                bones=actor.model.ImpactRig.FallPose(model);
                skin=model.GetComponentInChildren<SkinnedMeshRenderer>();

                Vector3 At(int id)=>bones[id].position;
                Vector3 across=(At(62)-At(57)).normalized;
                Vector3 up=(At(1)-At(63)).normalized;
                var hip=Body(63,At(63)-across*.088f,At(63)+across*.088f,.143f,12f);
                var spine=Body(52,At(52)+up*.032f,At(1)-up*.076f,.166f,16f);
                var head=Body(0,At(0)+up*.056f,At(0)+up*.139f,.116f,4f);
                Join(hip,spine,across,-30,32,23);
                Join(spine,head,across,-28,31,27);

                for(int s=0;s<2;s++)
                {
                    int shoulder=24+s*24,elbow=shoulder-1,wrist=elbow-1;
                    var arm=Body(shoulder,At(shoulder),At(elbow),.073f,3f);
                    var forearm=Body(elbow,At(elbow),At(wrist),.059f,2.1f);
                    var hand=Body(wrist,At(wrist),At(wrist-13),.052f,1.2f);
                    Vector3 axis=Vector3.Cross(At(elbow)-At(shoulder),At(wrist)-At(elbow));
                    if(axis.sqrMagnitude<.00005f)axis=across;
                    Join(spine,arm,across,-70,74,68);
                    Join(arm,forearm,axis,-44,65,14);
                    Join(forearm,hand,across,-35,42,28);

                    int leg=57+s*5,knee=leg-1,ankle=knee-1;
                    var thigh=Body(leg,At(leg),At(knee),.102f,7f);
                    var shin=Body(knee,At(knee),At(ankle),.073f,4.1f);
                    var shoe=Body(ankle,At(ankle),At(ankle-1),.066f,1.8f);
                    Join(hip,thigh,across,-60,41,37);
                    Join(thigh,shin,across,-12,83,10);
                    Join(shin,shoe,across,-24,30,16);
                }

                // Coherent tumbling velocity field about the pelvis. Drag the
                // feet back, lift one shoulder and carry some incoming momentum.
                float side=(actor.id&1)==0?1:-1;
                var lateral=Vector3.Cross(Vector3.up,push);
                var direction=(push+lateral*(side*.29f)).normalized;
                var omega=Vector3.Cross(Vector3.up,direction)*(explosive?4.38f:3.79f)
                          +Vector3.up*(1.47f*side);
                var carry=Vector3.ClampMagnitude(actor.velocity*.29f,1.82f);
                var kick=carry+direction*(explosive?2.46f:1.57f)+Vector3.up*(explosive?3.04f:2.06f);
                for(int i=0;i<count;i++)
                {
                    var rb=parts[i].body;
                    var offset=rb.position-hip.body.position;
                    var rise=side*Vector3.Dot(offset,lateral);
                    Vector3 extra=Vector3.up*(1.6f*rise);
                    if(i==5||i==11)extra+=lateral*(i==5?-1.4f:1.4f);
                    rb.linearVelocity=kick+Vector3.Cross(omega,offset)+extra;
                    rb.angularVelocity=omega+direction*(2.3f*rise);
                }
            }

            Link Body(int bone,Vector3 a,Vector3 b,float radius,float mass)
            {
                var target=bones[bone];
                var obj=Art.Group(frame,target.name);
                var axis=b-a;
                var q=Quaternion.FromToRotation(Vector3.up,axis.normalized);
                var center=(a+b)*.5f;
                obj.SetPositionAndRotation(center,q);
                var collider=obj.gameObject.AddComponent<CapsuleCollider>();
                collider.radius=radius;
                collider.height=Mathf.Max(2*radius,axis.magnitude+radius*.75f);
                var rb=obj.gameObject.AddComponent<Rigidbody>();
                rb.mass=mass;
                rb.linearDamping=.21f;
                rb.angularDamping=1.48f;
                rb.maxAngularVelocity=13;
                rb.maxDepenetrationVelocity=2.1f;
                rb.solverIterations=12;
                rb.solverVelocityIterations=4;
                rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
                var inverse=Quaternion.Inverse(q);
                var link=new Link{bone=target,body=rb,bind=inverse*target.rotation,
                    offset=inverse*(target.position-center)};
                parts[count++]=link;
                return link;
            }

            static void Join(Link parent,Link child,Vector3 axis,float min,float max,float swing)
            {
                var anchor=child.bone.position;
                var hinge=child.body.gameObject.AddComponent<CharacterJoint>();
                hinge.connectedBody=parent.body;
                hinge.autoConfigureConnectedAnchor=false;
                hinge.anchor=child.body.transform.InverseTransformPoint(anchor);
                hinge.connectedAnchor=parent.body.transform.InverseTransformPoint(anchor);
                hinge.axis=child.body.transform.InverseTransformDirection(axis).normalized;
                var pole=Mathf.Abs(hinge.axis.y)>.86f?Vector3.forward:Vector3.up;
                hinge.swingAxis=Vector3.ProjectOnPlane(pole,hinge.axis).normalized;
                hinge.lowTwistLimit=new SoftJointLimit{limit=min};
                hinge.highTwistLimit=new SoftJointLimit{limit=max};
                hinge.swing1Limit=new SoftJointLimit{limit=swing};
                hinge.swing2Limit=new SoftJointLimit{limit=swing};
                hinge.enableCollision=false;
                hinge.enableProjection=true;
                hinge.projectionDistance=.028f;
                hinge.projectionAngle=12;
                hinge.enablePreprocessing=false;
            }

            internal void Trail(ShotFX trails)
            {
                trails.Warmth(actorId,parts[1].body.position,parts[1].body.linearVelocity,1,age);
                trails.TossTrail(actorId,0,parts[2].body.position,age);
                trails.TossTrail(actorId,1,parts[5].body.position,age);
                trails.TossTrail(actorId,2,parts[11].body.position,age);
            }

            internal bool Pose(float dt)
            {
                age+=dt;
                Vector3 center=Vector3.Lerp(parts[0].body.position,parts[1].body.position,.56f);
                if(!((center-start).sqrMagnitude<89f))return true;
                model.localScale=Vector3.one;
                for(int i=0;i<count;i++)parts[i].Follow(i==0);
                BurstPosition=center+Vector3.up*.18f;
                // Scale the display about the chest, leaving the colliders and
                // launch velocity untouched. Restore it before applying poses.
                float p=Mathf.Clamp01(age/duration);
                float pump=p*p*(.70f+.30f*Mathf.Sin(p*14));
                model.localScale=Vector3.one*(1+.22f*pump);
                model.position+=center-Vector3.Lerp(bones[63].position,bones[52].position,.56f);
                if(skin){
                    flash.SetColor("_Color",new Color(1.31f,.81f,.70f));
                    flash.SetFloat("_Fuse",Mathf.Clamp01(.14f+.92f*pump));
                    skin.SetPropertyBlock(flash);
                }
                return age>=duration;
            }

            internal void Remove()
            {
                model.gameObject.SetActive(false);
                frame.gameObject.SetActive(false);
                Object.Destroy(model.gameObject);
                Object.Destroy(frame.gameObject);
            }
        }
    }
}
