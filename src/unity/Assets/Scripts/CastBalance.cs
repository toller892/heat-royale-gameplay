using UnityEngine;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Secondary movement on the retargeted UAL poses. Integrated only in
        // visual space: neither a foot fixation nor the lean can pull a capsule.
        struct Balance
        {
            public Vector3 lean,rate;
            public float step,quiet,roll,trail;
            public int takeOffSide;

            // Exact solution for a critically damped angular spring. Reset with
            // the rest of the gait when a character is teleported or previewed.
            internal void Follow(Vector3 goal,float dt)
            {
                const float frequency=28;
                var offset=lean-goal;
                var drift=rate+frequency*offset;
                float decay=Mathf.Exp(-frequency*dt);
                lean=goal+(offset+dt*drift)*decay;
                rate=(rate-frequency*dt*drift)*decay;
            }
        }

        // Apply a bend in actor space, independent of the rest orientation
        // of each Quaternius bone. The head look and the two hands solve later.
        void RotateInRig(int joint,Vector3 angle)
        {
            Transform bone=bones[joint];
            var q=Quaternion.Inverse(bone.parent.rotation)*root.rotation;
            bone.localRotation=q*Quaternion.Euler(angle)*Quaternion.Inverse(q)*bone.localRotation;
        }

        void ShiftWeight(float dt,float support,float pivot,bool armed)
        {
            ref var bodyMotion=ref gait.balance;
            float speed=gait.velocity.magnitude;
            float sprint=EaseMotion(5.8f,14,speed);
            float bearing=gait.direction.x;
            float turn=gait.turn;
            float phase=(gait.phase-.5f*gait.duty)*Mathf.PI*2;
            float load=Mathf.Cos(phase)*gait.moving;
            float outside=Mathf.Sin(phase)*gait.moving;
            float step=(gait.left.tread||gait.right.tread)?1:0;
            bodyMotion.step=Mathf.Lerp(bodyMotion.step,step,1-Mathf.Exp(-dt*24));
            float quiet=gait.moving*(1-EaseMotion(2.1f,3.4f,speed));
            bodyMotion.quiet=Mathf.Lerp(bodyMotion.quiet,quiet,1-Mathf.Exp(-dt*15));

            // Running into a turn requires bank even at constant local forward
            // speed. A stationary yaw, by contrast, is a stepping hip pivot.
            float curve=turn*.0174533f*Mathf.Clamp(gait.velocity.z,-5.7f,5.7f);
            float lead=Mathf.Clamp(gait.force.z*.189f,-8,6)+gait.direction.z*(5*sprint+2.2f*gait.push);
            var style=Style14;
            float run=gait.jog*gait.moving;
            lead+=run*style.drive*gait.direction.z*(3.6f+3.2f*sprint);
            float bank=Mathf.Clamp(-.235f*gait.force.x-.39f*curve-2.4f*bearing*gait.moving,-14,14);
            float wind=Mathf.Clamp(-turn*.032f+gait.force.x*.135f,-13,13);
            var climb=root.TransformDirection(gait.velocity).z;
            float slope=bodyMotion.step*Mathf.Clamp(climb*.32f,-1,1);
            lead+=2.5f*bodyMotion.quiet+3.6f*slope;
            bodyMotion.Follow(new Vector3(lead,wind,bank),dt);
            float landing=gait.cushion;
            float give=landing*Mathf.Clamp01(.4f+support);
            float yaw=bodyMotion.lean.y*(.25f+.75f*support);
            float roll=bodyMotion.lean.z*(.30f+.70f*support);
            float pitch=bodyMotion.lean.x*(.26f+.74f*support);
            float brace=gait.air*gait.approach;
            float stability=armed?.75f:1;
            float beat=Mathf.Sin(gait.pivot*Mathf.PI*2)*pivot;
            bodyMotion.roll=roll;
            // Pelvis follows the outside foot, rib cage unwinds in the opposite
            // direction. The upper chest remains quiet when the weapon is up.
            RotateInRig(63,new Vector3(.26f*pitch,yaw,.26f*roll+1.6f*load*support));
            // A small phase delay carries the shoulders past the hip reversal.
            // The larger opposing trunk rotation already lives in Motion.bytes.
            float torsion=(outside*(armed?1.6f:2.1f)*style.swing-
                (style.swing-1)*7f*Mathf.Cos(gait.phase*Mathf.PI*2)*run)*support;
            RotateInRig(52,new Vector3(.51f*pitch+4.3f*give+1.9f*brace,
                -.52f*yaw+torsion,.51f*roll-load*support));
            RotateInRig(50,new Vector3((.24f*pitch+2.8f*give)*stability,
                -.39f*yaw+torsion,(.24f*roll-1.8f*beat)*stability));
            if(gait.air>.01f)
            {
                // The trailing shoe folds after push-off. The opposite thigh
                // leads; let the source landing animation take back both legs
                // as the measured distance to the floor closes.
                float tuck=gait.air*(1-gait.approach)*(.48f+.52f*gait.moving);
                int leg=bodyMotion.takeOffSide<0?57:62;
                int other=leg==57?62:57;
                RotateInRig(leg-1,new Vector3(14*tuck,0,0));
                RotateInRig(other,new Vector3(-11*tuck,0,0));
                RotateInRig(other-1,new Vector3(8*tuck,0,0));
            }
            if(support<.005f)return;
            float drop=.062f*gait.brake+.022f*gait.push+.024f*pivot+.024f*gait.cut
                 +.052f*bodyMotion.quiet+.021f*bodyMotion.step+.011f*Mathf.Abs(roll)/12;
            bodyMotion.trail=Mathf.Lerp(bodyMotion.trail,.049f*gait.push-.082f*gait.brake,
                1-Mathf.Exp(-dt*27));
            var transfer=gait.direction*bodyMotion.trail;
            transfer.x+=.045f*beat-.0035f*roll-(.011f+.012f*bodyMotion.quiet)*load;
            transfer.z+=.015f*slope+.024f*landing+.019f*run*gait.direction.z;
            bones[63].position+=(root.rotation*transfer-Vector3.up*drop)*support
                -Vector3.up*gait.compression*Mathf.Sqrt(support);
        }

    }

    public static partial class MarketWorld
    {
        // Use the same rise, run and landing positions as District.Stair. Only
        // that ramp represents flat steps; scenery ramps retain their normals.
        internal static bool OnKopiStairs(Vector3 p,Vector3 n)
        {
            return p.z>=Foot && p.z<=Top && Mathf.Abs(p.x)<HalfStair
                && Mathf.Abs(n.x)<.001f && Mathf.Abs(n.z*(Top-Foot)+n.y*Deck)<.01f;
        }
        const float CarpetHeight=.015f;
        internal static float TreadTop(float height)
        {
            const float rise=Deck/18;
            return Mathf.Clamp(Mathf.Floor(height/rise),0,17)*rise+rise*.5f+CarpetHeight;
        }
        internal static float TreadCentre(float height)=>Foot+(height-CarpetHeight)*((Top-Foot)/Deck);
    }
}
