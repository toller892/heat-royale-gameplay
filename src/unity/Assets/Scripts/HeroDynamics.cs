using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        Actor owner;
        Transform cartridge,spent,fresh;
        Vector3 lag,lagVelocity,twist,twistRate;
        internal void Drive(Actor actor)
        {
            owner=actor;
            if(!actor.armed && actor.velocity.sqrMagnitude==0 && actor.pace==0)
            {lag=lagVelocity=twist=twistRate=Vector3.zero;stride=0;lean=0;pitchVelocity=0;}
        }
        // The overlay follows the same displacement as the capsule. Its local
        // inertial offset lags the eye when taking a step, jumping or braking.
        void CarrySpring(float dt)
        {
            if(owner==null)return;
            var q=Quaternion.Inverse(owner.body.transform.rotation);
            var accel=q*owner.acceleration;
            // The forearm yields to the landing, then springs back toward
            // shoulder height. Use the measured speed, not the movement key.
            var local=q*owner.velocity;
            float turn=Mathf.Clamp(owner.yawRate/220,-1,1);
            float side=Mathf.Clamp(local.x/5.7f,-1,1);
            float height=owner.takeoff*.057f+owner.impact*.092f;
            var goal=V(-accel.x*.00069f-turn*.025f-side*.015f,
                -.007f*local.y-height,-accel.z*.00106f-.013f*Mathf.Abs(side));
            goal=Vector3.ClampMagnitude(goal,.136f);
            float response=equipped&&Style==2?.113f:Style==3?.094f:.081f;
            lag=Vector3.SmoothDamp(lag,goal,ref lagVelocity,response,4,dt);
            var target=V(-local.y*.48f+owner.impact*6.8f+accel.z*.054f,
                -2.16f*turn-1.28f*side,3.6f*side-3.2f*turn-accel.x*.037f);
            twist=Vector3.SmoothDamp(twist,target,ref twistRate,response*1.17f,110f,dt);
            float free=1-.87f*focus;
            Root.localPosition=lag*free*(equipped?1:.39f);
            Root.localRotation=Quaternion.Euler(twist*(free*(equipped?1:.4f)));
        }
        void CreateMagazine()
        {
            Transform Cell(string label,bool full)=>HeroSculpt.Part(gun,label,b=>
            {
                b.Box(Ink,V(0,0,0),V(.123f,.258f,.145f),.028f,default,3);
                b.Box(Steel,V(0,.081f,0),V(.126f,.056f,.144f),.013f);
                b.Box(full?Gold:Steel,V(0,-.094f,0),V(.136f,.058f,.152f),.016f);
                b.Box(Navy,V(0,-.124f,0),V(.145f,.029f,.161f),.011f);
                for(int i=0;i<3;i++)
                {
                    b.Box(full?(i==0?Tangerine:Lemon):Steel,V(-.061f,.038f-.033f*i,0),
                           V(.012f,.019f,.086f),.005f,V(12,0,0));
                    b.Box(full?Lemon:Steel,V(-.021f,.036f-.033f*i,-.074f),V(.061f,.017f,.012f),.004f);
                    b.Rod(full?Gold:Steel,V(0,.109f,.044f-.044f*i),V(0,.153f,.044f-.044f*i),.019f);
                }
            },firstPerson);
            fresh=Cell("Battery • charged",true);
            spent=Cell("Battery • reserve",false);
            cartridge=fresh;
            Show(fresh,false);Show(spent,false);
        }
        // Wrist transfer and finger closure are separate. The palm arrives
        // before the fingers squeeze, then opens before leaving the catch.
        static float CellReach(float t)=>Smooth(.024f,.172f,t)*(1-Smooth(.799f,.959f,t));
        static float CellGrip(float t)=>Smooth(.105f,.203f,t)*(1-Smooth(.764f,.856f,t))
            *(1-.84f*Smooth(.415f,.46f,t)*(1-Smooth(.476f,.521f,t)));
        static float CellImpulse(float t)=>Smooth(.709f,.749f,t)*(1-Smooth(.749f,.812f,t))
            -.49f*Smooth(.207f,.264f,t)*(1-Smooth(.264f,.347f,t))
            -.27f*Smooth(.758f,.823f,t)*(1-Smooth(.823f,.91f,t));

        float Cycle(bool enabled)
        {
            float t=enabled&&owner!=null&&owner.Reloading?owner.ReloadProgress:0;
            bool take=t>=.18f&&t<.47f;
            Show(fresh,enabled&&!take);
            Show(spent,enabled&&take);
            cartridge=take?spent:fresh;
            // The energy cartridge slides into a recessed port beneath the
            // receiver. Keep the second pistol clear of the support wrist.
            bool dual=propId[weapon]==21;
            if(dual&&t<=0)Show(fresh,false);
            var socket=dual?V(.004f,-.228f,-.02f):
                propId[weapon]==92?V(-.004f,-.189f,.286f):
                propId[weapon]==91?V(-.008f,-.218f,.469f):V(-.052f,-.123f,.222f);
            var axis=Quaternion.Euler(-4,0,-7);
            cartridge.localPosition=socket;
            cartridge.localRotation=axis;
            if(t<=0)return 0;
            float lift=Smooth(0,.2f,t)*(1-Smooth(.784f,1,t));
            if(firstPerson)TiltForLoad(t,lift);

            // Clear the straight guide before turning the wrist. On the
            // return the top of the new cell lines up before the final push.
            float guide=Smooth(.201f,.309f,t)-Smooth(.655f,.746f,t);
            float belt=Smooth(.263f,.444f,t)-Smooth(.501f,.683f,t);
            float turn=Smooth(.305f,.473f,t)-Smooth(.515f,.653f,t);
            float sweep=4*belt*(1-belt);
            float side=t<.47f?1:-1;
            float depth=Style==2?.283f:Style==3?.235f:.253f;
            var exit=socket+axis*Vector3.down*(depth*guide);
            // The view arms reach below the lens, even with the gun folded
            // at a wall. The full-body arm instead travels back toward the hip.
            var pocket=firstPerson
                ?Quaternion.Inverse(gun.localRotation)*(V(-.376f,-.947f,.77f)-gun.localPosition)/gun.localScale.x
                :socket+V(-.177f,-.535f,-.245f);
            cartridge.localPosition=Vector3.Lerp(exit,pocket,belt)
                +V(-.08f-.042f*side,.036f*side,-.06f*side)*sweep;
            cartridge.localRotation=axis*Quaternion.Euler(-14*belt+24*turn,
                18*turn-22*sweep*side,-17*belt+9*sweep*side);
            return lift;
        }
        void TiltForLoad(float t,float u)
        {
            float seat=CellImpulse(t);
            float weight=Smooth(.245f,.447f,t)-Smooth(.503f,.692f,t);
            float arc=4*u*(1-u);
            float roll=Style==2?39:Style==3?44:42;
            // The gun briefly sags when unsupported, with a distinct
            // upward tap as the new cell locks and a smaller rebound.
            gun.localPosition+=V(-.161f,.368f,.082f)*u
                +V(.024f*arc+.019f*seat,-.045f*weight+.039f*seat,-.063f*arc-.038f*weight);
            gun.localRotation*=Quaternion.Euler(-4*u+3.6f*weight-2.3f*seat,
                9*u-3*weight,-roll*u-4*weight+3.3f*seat);
        }
    }
}
