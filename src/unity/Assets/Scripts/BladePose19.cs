using UnityEngine;
using static UnityEngine.Mathf;
using Hold = HeatRoyale.CastRig.Hold;
using BladeGrip = HeatRoyale.CastRig.ViewHand.Grip;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Apply after the locomotion pose, before reaching for the hilt. The
        // planted feet remain on the ground and the eyes stay on the target.
        internal void BladeTurn19(Vector3 twist)
        {
            void Turn(int joint,float weight)
            {
                var q=root.rotation*Quaternion.Euler(twist*weight)*Quaternion.Inverse(root.rotation);
                bones[joint].rotation=q*bones[joint].rotation;
            }
            Turn(52,.31f);
            Turn(51,.35f);
            Turn(50,.34f);
            Turn(1,-.74f);
        }
    }
    public sealed partial class HeroModel
    {
        bool Keris19=>Arsenal.IsMelee(propId[weapon]);
        float cutAge19=2;
        int cut19;

        public void Swing19(int step)
        {
            cut19=Clamp(step,0,3);
            cutAge19=-1;
        }

        // The actor rig is advanced even with an overlay camera. Use that
        // timeline across a V switch, including on the frame of contact.
        void BladeTick19(float dt,bool armed)
        {
            if(!armed||!Keris19||Holding10>0){cutAge19=2;return;}
            if(firstPerson&&owner!=null)
            {
                cutAge19=owner.model.cutAge19;
                cut19=owner.model.cut19;
            }
            else cutAge19=cutAge19<0?0:Min(2,cutAge19+dt);
        }

        // Rotate the closed fist from its grip frame into the tang. The point
        // under the heel of the thumb stays fixed throughout each sword arc.
        Vector3 KerisMount19=>variant==1?V(.127f,.085f,-.167f):V(.184f,.089f,-.193f);
        Quaternion KerisPalm19=>Quaternion.Euler(79,0,0)*
            (variant==1?Quaternion.Euler(-7.74f,-23.45f,-80):Quaternion.Euler(-8.78f,-34.97f,-85));

        // Wrist and edge have different paths. The wrist leads, then the tip
        // sweeps across centre at the same instant as the damage window.
        float Slash19(ref Vector3 wrist,ref Vector3 angle,float pitch)
        {
            bool heavy=cut19>=2;
            float wind=heavy?.122f:.064f,contact=heavy?.22f:.14f;
            float through=cut19==3?.405f:heavy?.332f:.225f;
            float end=cut19==3?.785f:heavy?.694f:.467f;
            if(cutAge19>=end)return 0;
            float t=cutAge19;
            float reach=Smooth(0,wind,t)*(1-Smooth(through,end,t));
            float p=t<contact?.5f*InverseLerp(wind,contact,t):.5f+.5f*InverseLerp(contact,through,t);
            float sweep=SmoothStep(0,1,p);
            float drive=Sin(PI*sweep);
            bool back=cut19==1,over=cut19==2,circle=cut19==3;
            float side=(back?-1:1)*(1-2*sweep);
            Vector3 aim=over?V(-88+121*sweep,8-27*sweep,-21-13*drive)
                :circle?V(-16+25*sweep,103-211*sweep,-82+181*sweep)
                :back?V(22-46*sweep,-67+133*sweep,97-35*sweep)
                :V(-43+78*sweep,58-123*sweep,-73-42*sweep);
            Vector3 path;
            if(firstPerson)
            {
                // Lead with the edge, keeping the blade in silhouette as
                // it crosses the reticle instead of pointing down the lens.
                if(over)aim.x-=13*drive;
                else
                {
                    aim.y+=(back?27:-29)*drive;
                    aim.z=Lerp(aim.z,back?29:-32,drive);
                }
                path=over?V(.32f-.13f*sweep,.32f-.847f*sweep,1.01f+.318f*drive)
                    :circle?V(.112f+.61f*side,-.164f+.111f*drive,.91f+.35f*drive)
                    :V(.181f+.505f*side,-.207f+side*.156f+.11f*drive,1.00f+.353f*drive);
                if(!over)path.x+=drive*(back?-.15f:.148f);
            }
            else
            {
                float aimPitch=Clamp(pitch,-47,44)*Deg2Rad;
                aim.x-=pitch*(.3f+.6f*drive);
                path=over?V(.218f-.171f*sweep,.422f-.732f*sweep,.233f+.259f*drive)
                    :V(.142f+.269f*side,-.067f+.152f*side+.088f*drive,.284f+.202f*drive);
                path.y+=.286f*Sin(aimPitch)*drive;
                path.z*=Lerp(1,.26f+.74f*Cos(aimPitch),drive);
                // As the right shoulder comes through, the chest turns
                // towards the opposite hip. The heavy cut folds at the waist.
                float pull=over?Lerp(-9,15,sweep):6*drive+2;
                float twist=over?13*side:(circle?37:24)*side-5*drive;
                runner.BladeTurn19(V(pull,twist,-5*side)*reach);
            }
            wrist=Vector3.Lerp(wrist,path,reach);
            angle=Vector3.Lerp(angle,aim,reach);
            return reach;
        }

        void ViewBlade19(float step,float sway,float bob,float settle,float dip)
        {
            float tuck=Clamp01(owner?.wallFold??0);
            float aspect=Clamp(handLens.aspect/1.6f,.80f,1.14f);
            var wrist=V(.576f*aspect+.51f*sway,-.325f+settle+bob-.079f*lean-.53f*dip,1.025f-.103f*tuck);
            var angle=V(-50+3*step+9*lean+34*dip-17*tuck,-22-1.8f*step-7*tuck,-47+5*step+15*lean);
            float cutting=Slash19(ref wrist,ref angle,0);
            var q=Quaternion.Euler(angle);
            float scale=.703f;
            ApplyGun(wrist-q*(KerisMount19*scale),q,scale);
            // A guarding left hand clears the cutting plane on the backswing.
            var guard=V(-.424f*aspect-.088f*cutting,-.289f+.024f*step+.47f*bob-.129f*cutting-.075f*lean,.692f);
            leftHand.Ready(guard,variant==1?.95f:.86f,Quaternion.Euler(-24,25,-47),
                Quaternion.Euler(-19+5*step,36,-53-17*cutting),.018f+.13f*cutting);
        }
        void ViewHilt19()
        {
            var mount=KerisMount19;
            var p=gun.localPosition+gun.localRotation*(mount*gun.localScale.x);
            var wrist=KerisPalm19;
            var elbow=V(1.005f,-.885f,.096f);
            var toHand=Quaternion.Inverse(gun.localRotation)*(p-elbow);
            var arm=Quaternion.FromToRotation(wrist*Vector3.forward,toHand)*wrist;
            rightHand.Set(gun,mount,variant==1?1.982f:1.815f,arm,wrist,BladeGrip.Hilt,0);
        }
        void CarryBlade19(Vector3 spine,float pace,float dash,float pitch,float lift,float fold,
                         float breath,float sip,bool show)
        {
            float size=variant==1?.94f:1;
            float cycle=runner.StridePhase*Tau;
            float sway=Sin(cycle-.55f)*pace,bob=Sin(cycle*2-.95f)*pace;
            float run=Clamp01(pace+.51f*dash);
            float dip=show?0:1-Smooth(0,.85f,drawTime);
            Vector3 wrist=show?V(.209f,-.111f+.01f*breath,.349f):
                V(.304f+.044f*run-.102f*fold,-.167f+.035f*sway-.066f*run+.013f*breath-.096f*dip+.031f*fold,
                    .364f+.042f*sway-.046f*fold-.048f*lift);
            Vector3 angle=show?V(-25+2*breath,-74,4):
                V(-43-.38f*Clamp(pitch,-46,50)+27*run+5*bob-16*fold+18*dip,
                    22+26*run+7*sway-43*fold,-45+6*sway-12*run);
            float cutting=show?0:Slash19(ref wrist,ref angle,pitch);
            if(cutting>0)spine=runner.Chest;
            var q=Quaternion.Euler(angle+carryLag*(1-cutting));
            float scale=.474f*size;
            triggerPoint=KerisMount19;
            ApplyGun(spine+wrist*size-q*(triggerPoint*scale),q,scale);
            if(!show&&Holding10>0)PoseInspect10(spine);
            runner.Reach(1,gun,triggerPoint,KerisPalm19,Hold.Hilt,0,0,.16f+.57f*cutting);
            if(sip>0)return;
            Vector3 guard=spine+V(-.225f-.075f*cutting,-.044f-.142f*cutting-.057f*run+.021f*bob,
                .288f-.055f*sway-.088f*cutting)*size;
            runner.Reach(-1,Root,guard,Quaternion.Euler(-25,34,-45+9*sway),Hold.Fruit,.145f);
            saddlePoint=gun.InverseTransformPoint(Root.TransformPoint(guard));
        }
    }
}
