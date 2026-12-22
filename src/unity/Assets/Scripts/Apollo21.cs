using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        const float ThrowAt21=2.4f,LandAt21=3.8f,BurnEnd21=8.8f,FadeEnd21=10.15f,Radius21=5.5f;
        const int ShotCount21=5;
        const float Gap21=4,LastStart21=(ShotCount21-1)*Gap21,EndOracle21=LastStart21+FadeEnd21;
        sealed class Sunstrike21
        {
            internal Vector3 site,normal,tip;
            internal int hits;
            internal bool released,landed;
            internal readonly float[] tag=new float[16];
        }
        readonly Sunstrike21[] strikes21=new Sunstrike21[ShotCount21];
        readonly OracleFire21[] fields21=new OracleFire21[3];
        int oracleIndex21,balls21,impacts21;
        Vector3 deityAim21;
        double oracleClock21;
        float oracleAge21=-1,oracleYaw21,oraclePitch21,oracleUnit21;
        Vector3 oracleOrigin21,oracleSite21,oracleNormal21,oracleCast21,oracleOrb21,oracleHeading21;
        Actor oracleMark21,oracleOwner21;
        float oracleSample23;
        bool oracleWatch21,oracleFps21;
        ApolloFigure21 apparition21;
        float cameraFar21;
        int connected21;

        // Snap to a walkable surface, not a character collider or the sky. If a
        // runner takes shelter during the wind-up the last clear ground remains.
        bool OracleFoot21(Actor a,out Vector3 pos,out Vector3 normal)
        {
            pos=a.Pos;normal=Vector3.up;
            if(!a.alive||Climate.Inside(pos))return false;
            if(!Physics.Raycast(pos+Vector3.up*.28f,Vector3.down,out var h,12,Arena,QueryTriggerInteraction.Ignore)
                ||h.normal.y<.52f)return false;
            normal=h.normal;pos=h.point+normal*.04f;
            if(Climate.Inside(pos))return false;
            return !Physics.Raycast(pos+Vector3.up*.41f,Vector3.up,65,Arena,QueryTriggerInteraction.Ignore);
        }
        Actor SelectOracle21(Vector3 eye,Vector3 aim,Actor owner=null)
        {
            owner??=hero;
            Actor best=null;
            float nearest=999;
            foreach(var a in team)
            {
                if(a==owner||!a.alive)continue;
                Vector3 p=Chest(a),d=p-eye;
                if(d.sqrMagnitude>85*85||Vector3.Dot(aim,d.normalized)<.90f)continue;
                float score=Vector3.Angle(aim,d)+d.magnitude*.045f;
                if(score>=nearest||!CanReach(eye,p)||!OracleFoot21(a,out _,out _))continue;
                nearest=score;best=a;
            }
            return best;
        }
        void BeginOracle21(Actor owner,float age)
        {
            oracleOwner21=owner;
            oracleClock21=age;oracleAge21=age;oracleWatch21=owner==hero&&hero.alive;oracleFps21=fps;
            if(oracleWatch21)ClearSight();
            oraclePitch21=pitch;oracleYaw21=yaw;
            connected21=oracleIndex21=balls21=impacts21=0;
            for(int i=0;i<ShotCount21;i++){
                var strike=strikes21[i]??=new Sunstrike21();
                strike.hits=0;strike.released=false;strike.landed=false;
                System.Array.Clear(strike.tag,0,strike.tag.Length);
            }
            cameraFar21=world.farClipPlane;world.farClipPlane=Mathf.Max(cameraFar21,440);
            apparition21??=new ApolloFigure21(transform);
            for(int i=0;i<fields21.Length;i++)fields21[i]??=new OracleFire21(transform);
            PlayOracle21(age);
        }
        void InvokeApollo21(Actor focus,Actor owner=null)
        {
            owner??=hero;
            BeginOracle21(owner,0);
            oracleMark21=focus;
            OracleFoot21(focus,out oracleSite21,out oracleNormal21);
            deityAim21=strikes21[0].site=oracleSite21;strikes21[0].normal=oracleNormal21;
            // Place the avatar outside the playable square, on a fixed world
            // bearing. Distance and scale preserve its apparent height on the
            // far bank, even for the player standing at the edge of the map.
            Vector3 axis=Horizontal(oracleSite21-owner.Pos).normalized;
            if(axis.sqrMagnitude<.5f)axis=Quaternion.Euler(0,owner.yaw,0)*Vector3.forward;
            oracleHeading21=Quaternion.Euler(0,9,0)*axis;
            float dist=Mathf.Max(112,121-Vector3.Dot(owner.Pos,oracleHeading21));
            oracleUnit21=dist/81f;
            oracleOrigin21=owner.Eye+dist*(oracleHeading21+Vector3.up*.57f);
            owner.trigger=Mathf.Max(owner.trigger,.16f);
        }
        Vector3 Ascendant21=>oracleOrigin21+Vector3.up*(26*oracleUnit21);
        Vector3 Descent21(float u)
        {
            // Give the throw a high, curved apex and a steep last few metres.
            // Never re-target once the fireball has left the sceptre.
            Vector3 d=oracleSite21-oracleCast21;
            Vector3 bend=Vector3.Cross(Vector3.up,oracleHeading21);
            Vector3 b=oracleCast21+Horizontal(d)*.39f+Vector3.up*(5*oracleUnit21)+bend*10;
            Vector3 c=oracleSite21+Vector3.up*Mathf.Max(15,Mathf.Abs(d.y)*.23f)+oracleHeading21*13;
            float h=1-u;
            Vector3 raw=h*h*h*oracleCast21+3*h*h*u*b+3*h*u*u*c+u*u*u*oracleSite21;
            // Enter the clear vertical shaft over the mark above roof level.
            float pull=Mathf.SmoothStep(1,0,(raw.y-oracleSite21.y-18)/42f);
            return raw+Horizontal(oracleSite21-raw)*pull;
        }
        void PoseDeity21(float t)
        {
            var facing=Vector3.Lerp(oracleOrigin21-oracleHeading21*104,deityAim21,.74f);
            facing.y=deityAim21.y;
            apparition21.Pose(oracleOrigin21,facing,oracleUnit21,t);
        }
        // Choose one visible opponent at each wind-up, including a fresh
        // target after a KO. If nobody is exposed, strike the previous mark.
        Actor Relock21()
        {
            var owner=oracleOwner21;
            Actor a=SelectOracle21(owner.Eye,owner==hero?Sightline(hero):SkillAim23(owner),owner);
            if(a!=null)return a;
            float best=float.MaxValue;
            foreach(var other in team){
                if(other==owner||!other.alive)continue;
                float cost=(other.Pos-oracleSite21).sqrMagnitude;
                if(cost>=best||!OracleFoot21(other,out _,out _)||!CanReach(owner.Eye,Chest(other)))continue;
                a=other;best=cost;
            }
            return a;
        }
        static float SnapOracle21(float t,float at)=>Mathf.Abs(t-at)<.00024f?at:t;
        void UpdateOracleWatch21(bool fire)
        {
            if(fire||aiming||!hero.alive||fps!=oracleFps21||examining!=0||hero.dash>0||
                Mathf.Abs(Mathf.DeltaAngle(oracleYaw21,yaw))>3||Mathf.Abs(pitch-oraclePitch21)>2)
                oracleWatch21=false;
        }
        void AdvanceApollo21(float dt,bool fire)
        {
            if(oracleAge21<0||Guest23)return;
            oracleClock21+=dt;
            float prior=oracleAge21,t=(float)oracleClock21;
            for(int n=0;n<ShotCount21;n++){
                float start=n*Gap21;
                t=SnapOracle21(t,start);t=SnapOracle21(t,start+ThrowAt21);
                t=SnapOracle21(t,start+LandAt21);t=SnapOracle21(t,start+BurnEnd21);
            }
            t=SnapOracle21(t,EndOracle21);
            oracleAge21=t;
            UpdateOracleMix21();
            UpdateOracleWatch21(fire);
            int index=Mathf.Min(ShotCount21-1,(int)(t/Gap21));
            if(index!=oracleIndex21){
                oracleIndex21=index;
                oracleMark21=Relock21();
                strikes21[index].site=oracleSite21;strikes21[index].normal=oracleNormal21;
            }
            float beat=t-index*Gap21;
            var current=strikes21[index];
            if(!current.released){
                if(oracleMark21!=null&&OracleFoot21(oracleMark21,out var site,out var normal)){
                    oracleSite21=current.site=site;oracleNormal21=current.normal=normal;
                }
                deityAim21=Vector3.Lerp(deityAim21,oracleSite21,1-Mathf.Exp(-dt*6));
                if(oracleClock21+.000005>=index*Gap21+ThrowAt21){
                    PoseDeity21(index*Gap21+ThrowAt21);
                    oracleCast21=current.tip=apparition21.Tip;
                    current.released=true;balls21++;
                }
            }
            if(current.released)oracleOrb21=Descent21(Mathf.Clamp01((beat-ThrowAt21)/(LandAt21-ThrowAt21)));
            for(int i=0;i<=index;i++){
                float land=i*Gap21+LandAt21,end=i*Gap21+BurnEnd21;
                if(t+.000005f<land||prior+.000005f>=end)continue;
                var zone=strikes21[i];
                bool impact=!zone.landed;
                if(impact){impacts21++;zone.landed=true;}
                float dose=Mathf.Min(t,end)-Mathf.Max(prior,land);
                foreach(var a in team)
                {
                    if(a==oracleOwner21||!a.alive||!InPyre21(a,zone))continue;
                    if(impact){
                        Deposit(oracleOwner21,a,14,92,1,Vector3.zero,false,1);
                        connected21++;zone.hits++;
                    }
                    if(a.alive&&dose>0){
                        float heat=Mathf.Min(100-a.heat,6*dose);
                        a.heat+=heat;
                        zone.tag[a.id]+=heat;
                        if(a.heat>=99.999f)Pop(a,oracleOwner21,0);
                        if(!a.alive||zone.tag[a.id]>=5.999f||t>=end){
                            if(oracleOwner21==hero)HitTag(a,zone.tag[a.id],1,!a.alive);
                            DamageFX23(oracleOwner21,a,92,zone.tag[a.id],zone.tag[a.id],Vector3.zero,false);
                            zone.tag[a.id]=0;
                        }
                    }
                }
                if(impact&&zone.hits>0&&oracleOwner21==hero)ConfirmImpact(Cue.Body);
            }
            if(oracleClock21+.000005>=EndOracle21)ResetApollo21();
        }
        // Replicate the staff tip at release and the three still-visible ground
        // marks. Never extrapolate a runner's feet into a new impact location.
        void WriteApollo23(BinaryWriter w)
        {
            if(oracleAge21<0){w.Write((byte)0);return;}
            w.Write((byte)(oracleOwner21.id+1));
            w.Write((byte)(oracleMark21==null?0:oracleMark21.id+1));
            w.Write(oracleAge21);w.Write(oracleUnit21);
            Vec23(w,oracleOrigin21);Vec23(w,oracleHeading21);Vec23(w,deityAim21);
            var shot=strikes21[oracleIndex21];
            w.Write(shot.released);w.Write(shot.landed);
            if(shot.released)Vec23(w,shot.tip);
            for(int i=Mathf.Max(0,oracleIndex21-2);i<=oracleIndex21;i++){
                Vec23(w,strikes21[i].site);Vec23(w,strikes21[i].normal);
            }
        }
        void ReadApollo23(BinaryReader r)
        {
            int owner=r.ReadByte()-1;
            if(owner<0){
                if(oracleAge21>=0)ResetApollo21();
                return;
            }
            int mark=r.ReadByte()-1;
            float t=Number23(r,EndOracle21),unit=Number23(r,10);
            if(owner>=4||mark>=team.Count||mark==owner||t<0||unit<=0)
                throw new InvalidDataException("Invalid Apollo state");
            var caster=ByWire23(owner);
            if(oracleAge21<0||oracleOwner21!=caster||t<oracleSample23){
                if(oracleAge21>=0)ResetApollo21();
                BeginOracle21(caster,t);
            }
            oracleMark21=mark<0?null:ByWire23(mark);
            oracleSample23=t;oracleUnit21=unit;
            oracleOrigin21=Vec23(r);oracleHeading21=Vec23(r);deityAim21=Vec23(r);
            oracleIndex21=Mathf.Min(ShotCount21-1,(int)(t/Gap21));
            var shot=strikes21[oracleIndex21];
            shot.released=r.ReadBoolean();shot.landed=r.ReadBoolean();
            if(shot.landed&&!shot.released)throw new InvalidDataException("Invalid Apollo impact");
            if(shot.released)oracleCast21=shot.tip=Vec23(r);
            balls21=oracleIndex21+(shot.released?1:0);
            impacts21=oracleIndex21+(shot.landed?1:0);
            for(int i=Mathf.Max(0,oracleIndex21-2);i<=oracleIndex21;i++){
                var strike=strikes21[i];
                strike.site=Vec23(r);strike.normal=Vec23(r);
                if(i!=oracleIndex21)strike.released=strike.landed=true;
            }
            oracleSite21=shot.site;oracleNormal21=shot.normal;
            oracleAge21=Mathf.Max(oracleAge21,t);
            if(shot.released)oracleOrb21=Descent21(Mathf.Clamp01((oracleAge21-oracleIndex21*Gap21-ThrowAt21)/(LandAt21-ThrowAt21)));
        }
        void TickGuestApollo23(float dt,bool fire)
        {
            if(oracleAge21<0)return;
            UpdateOracleWatch21(fire);
            // Fill at most one interval between packets. Release, impact and the
            // next lock must all wait for the host even if frames arrive late.
            var shot=strikes21[oracleIndex21];
            float start=oracleIndex21*Gap21;
            float until=!shot.released?ThrowAt21:!shot.landed?LandAt21:
                oracleIndex21==ShotCount21-1?FadeEnd21:Gap21;
            float limit=Mathf.Min(oracleSample23+.04f,start+until-.0001f);
            oracleAge21=Mathf.Max(oracleAge21,Mathf.Min(limit,oracleAge21+dt));
            UpdateOracleMix21();
            if(shot.released)oracleOrb21=Descent21(Mathf.Clamp01((oracleAge21-start-ThrowAt21)/(LandAt21-ThrowAt21)));
        }
        bool InPyre21(Actor a,Sunstrike21 zone)
        {
            Vector3 v=a.Pos-zone.site;
            float above=Vector3.Dot(v,zone.normal);
            if(above>1.55f||above< -1.1f||Horizontal(v).sqrMagnitude>Radius21*Radius21)return false;
            return CanReach(zone.site+Vector3.up*.43f,Chest(a));
        }
        void FrameApollo21()
        {
            if(!oracleWatch21||oracleAge21<0||phase!=Phase.Fight||oracleAge21>4.65f)return;
            float t=oracleAge21;
            var cam=world.transform;
            Vector3 to=Ascendant21-cam.position;
            if(t>ThrowAt21){
                float u=Mathf.InverseLerp(ThrowAt21,LandAt21,t);
                Vector3 ball=oracleOrb21-cam.position;
                Vector3 ground=strikes21[0].site+Vector3.up*1.1f-cam.position;
                to=Vector3.Slerp(to.normalized,ball.normalized,Mathf.SmoothStep(0,1,u*3.3f));
                // A nearly vertical finish can put the orb just above the top
                // of the screen. Limit the look-ahead angle until touchdown.
                float blend=Mathf.SmoothStep(0,1,(u-.61f)/.39f);
                if(t<LandAt21){
                    float angle=Vector3.Angle(to,ground);
                    float k=world.fieldOfView*.295f;
                    if(angle>.02f)blend=k*(float)System.Math.Tanh(angle*blend/k)/angle;
                }
                to=Vector3.Slerp(to,ground.normalized,blend);
            }
            float w=Mathf.SmoothStep(0,1,(t-.15f)/.83f)*(1-Mathf.SmoothStep(0,1,(t-3.85f)/.8f));
            float zoomWeight=1-Mathf.SmoothStep(0,1,(t-2.28f)/1.13f);
            if(to.sqrMagnitude>.00001f)cam.rotation=Quaternion.Slerp(cam.rotation,Quaternion.LookRotation(to),w);
            world.fieldOfView=Mathf.Lerp(world.fieldOfView,44,w*zoomWeight);
        }
        void RenderApollo21()
        {
            RestoreApolloLight21();
            if(oracleAge21<0)return;
            if(armoryOpen||!(phase==Phase.Fight||phase==Phase.Paused)){
                Shader.SetGlobalVector(CrownID21,Vector4.zero);foreach(var field in fields21)field.Hide();apparition21.Hide();return;
            }
            float t=oracleAge21;
            if(t<=LastStart21+4.6f){
                PoseDeity21(t);
                if(!strikes21[oracleIndex21].released)oracleOrb21=apparition21.Tip;
            }
            else apparition21.Hide();
            for(int slot=0;slot<fields21.Length;slot++){
                int i=slot+((oracleIndex21>=slot+3)?3:0);
                float age=t-i*Gap21;
                if(age<0||age>=FadeEnd21){fields21[slot].Hide();continue;}
                float u=Mathf.Clamp01((age-ThrowAt21)/(LandAt21-ThrowAt21));
                float radius=Mathf.Lerp(6.2f*oracleUnit21,1.13f,1-Mathf.Pow(1-u,1.43f));
                var z=strikes21[i];
                fields21[slot].Pose(i==oracleIndex21?oracleOrb21:z.site,z.site,z.normal,radius,Radius21,age);
            }
            RelightApollo21();
        }
        void ResetApollo21()
        {
            if(oracleAge21>=0&&world&&cameraFar21>0)world.farClipPlane=cameraFar21;
            Shader.SetGlobalVector(CrownID21,Vector4.zero);oracleAge21=-1;oracleMark21=oracleOwner21=null;oracleWatch21=false;
            RestoreApolloLight21();
            apparition21?.Hide();foreach(var field in fields21)field?.Hide();
            StopOracle21();
        }
        void DisposeApollo21()
        {
            ResetApollo21();apparition21?.Dispose();foreach(var field in fields21)field?.Dispose();
            if(oracleMaterial21)Destroy(oracleMaterial21);
            if(oracleBus21){Destroy(oracleBus21.clip);Destroy(oracleBus21.gameObject);}
            if(oracleTheme21)Destroy(oracleTheme21.gameObject);
            fx?.DisposeOracle21();
        }
    }
}
