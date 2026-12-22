using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        // Presentation-only runner. The match controller, fall rig and the
        // selected player's gameplay pose are left untouched.
        public void Podium(bool victory,float age,float dt)
        {
            if(firstPerson)return;
            Equip(0); Show(gun,false); Show(drink,false);
            runner.Podium(victory,Mathf.Max(0,age),Mathf.Max(0,dt));
        }
    }

    internal sealed partial class CastRig
    {
        internal void Podium(bool won,float t,float dt)
        {
            // Keep the UAL idle's planted legs and small transfers of weight.
            // Apply samples from the clip each frame, so offsets never accumulate.
            Apply(t*.83f,dt,0,0,0,36.5f,false,true,null,0,0,won?6:7);
            float breath=Mathf.Sin((2.33f+.14f*look)*t+.73f*look);
            float sway=Mathf.Sin(1.74f*t+look*.8f);
            float beat=FaceEase(.06f,.37f,t)-.54f*FaceEase(.42f,.66f,t)+.36f*FaceEase(.66f,.94f,t);
            float crest=FaceEase(.12f,.39f,t)*(1-FaceEase(.53f,1.11f,t));
            float bow=FaceEase(.04f,.68f,t)-.51f*FaceEase(.78f,1.85f,t);
            float inhale=FaceEase(.72f,1.4f,t)*(1-FaceEase(1.4f,2.3f,t));
            float tilt=won?7-12*beat+breath:6+13*bow-3*inhale+1.55f*breath;
            float twist=won?-11-9*beat+1.8f*sway:-13+3*bow+1.8f*sway;
            float side=won?5*beat-1.7f+1.3f*sway:-3*bow+sway;
            var bend=new Vector3(tilt,twist,side);
            RotateInRig(52,bend*.34f);
            RotateInRig(51,bend*.36f);
            RotateInRig(50,bend*.30f);

            float chin=won?1-9*crest+.95f*breath:6+23*bow-2*inhale+breath;
            float turn=won?5+4*crest+lookYaw:3-13*bow+lookYaw;
            float cock=won?(look==2?3:-3)+1.4f*sway:-5*bow+1.4f*sway;
            RotateInRig(1,new Vector3(.33f*(chin-tilt),turn*.25f,cock*.34f));
            bones[0].rotation=root.rotation*Quaternion.Euler(chin+.36f*lookPitch,turn,cock+lookRoll*.7f)*rest[0];

            if(won)
            {
                // The collarbone elevates before the punch, then settles.
                // Give the elbow a complete bend and let the wrist lag.
                float rise=FaceEase(0,.27f,t)-.37f*FaceEase(.43f,.61f,t)+.25f*FaceEase(.62f,.82f,t);
                float reach=beat+.024f*breath;
                float fist=FaceEase(.12f,.405f,t)-.39f*FaceEase(.46f,.7f,t)+.28f*FaceEase(.71f,.982f,t);
                PodiumArm(1,new Vector3(1,-.06f+.39f*rise,-.07f),
                    Vector3.Slerp(new Vector3(.47f,-.8f,.32f),new Vector3(.59f,.80f,.09f),reach),
                    Vector3.Slerp(new Vector3(-.22f,.55f,.79f),new Vector3(-.11f,.94f,.31f),fist),
                    -57-47*fist,1);
                // A second fist draws back beside the waist, providing a
                // counterbalance. Keep it outside the pouch and chest sling.
                PodiumArm(-1,new Vector3(-1,-.16f,.19f),
                    new Vector3(-.53f,-.82f,-.28f+.08f*beat),
                    new Vector3(.34f,-.51f+.24f*beat,.78f+.025f*breath),
                    15,.91f);
            }
            else
            {
                // Arms trail the movement of the chest on the way down.
                // Gravity relaxes the hands independently of the upper spine.
                float drag=FaceEase(.18f,.84f,t)-.59f*FaceEase(1,2.1f,t);
                for(int s=-1;s<=1;s+=2)
                {
                    float lag=Mathf.Sin(2.72f*t+.68f*s);
                    PodiumArm(s,new Vector3(s,-.20f-.17f*bow+.045f*inhale,.14f+.18f*drag),
                        new Vector3(s*(.39f-.105f*drag),-1,-.26f+.116f*drag+.033f*lag),
                        new Vector3(-s*.068f,-1,.38f-.20f*drag+.034f*lag),
                        -8*s,.49f-.18f*drag);
                }
            }

        }

        void PodiumArm(int side,Vector3 shoulder,Vector3 upper,Vector3 lower,float roll,float curl)
        {
            int wrist=side==1?46:22;
            var clav=bones[wrist+3];
            var humerus=bones[wrist+2];
            var forearm=bones[wrist+1];
            // Work in model space, including Kai's nonuniform body scale.
            Vector3 collar=root.InverseTransformPoint(humerus.position)-root.InverseTransformPoint(clav.position);
            clav.rotation=root.rotation*Quaternion.FromToRotation(collar,shoulder)*Quaternion.Inverse(root.rotation)*clav.rotation;
            Vector3 hinge=Vector3.Cross(lower,upper).normalized*side;
            Vector3 back=Quaternion.AngleAxis(roll,lower)*hinge;
            Quaternion Axis(int joint,Vector3 direction,Vector3 top)
            {
                var bindAxis=Quaternion.LookRotation(rest[joint]*skin.bindPos[joint-1],Vector3.up);
                return root.rotation*Quaternion.LookRotation(direction,top)*Quaternion.Inverse(bindAxis)*rest[joint];
            }
            humerus.rotation=Axis(wrist+2,upper,hinge);
            forearm.rotation=Axis(wrist+1,lower,Vector3.Slerp(hinge,back,.68f));
            bones[wrist].rotation=root.rotation*Quaternion.LookRotation(lower,back)
                *Quaternion.AngleAxis(-90*side,Vector3.up)*rest[wrist];
            // The pack's idle sample is already a tight fist. Relax toward
            // the open bind pose slightly more at the fingertips on a loss.
            var fist=skin.clips[0].rotations[0];
            for(int j=wrist-20;j<wrist;j++)
            {
                if((wrist-j)%4==0)continue;
                bones[j].localRotation=Quaternion.Slerp(skin.bindRot[j],fist[j],curl);
            }
        }
    }
}
