using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        internal CastRig ImpactRig => runner;
    }

    internal sealed partial class CastRig
    {
        // Angular impulse in performer space. Apply on top of the fresh pose
        // before hand IK; don't move the controller, view direction or gun ray.
        Vector3 recoilDegrees, recoilSpeed;
        float shoulderLoad, shoulderSpeed;

        internal void ResetFlinch()
        {
            recoilDegrees=recoilSpeed=Vector3.zero;
            shoulderLoad=shoulderSpeed=0;
        }

        internal void HitReaction(Vector3 worldDirection,float heat,int side)
        {
            Vector3 d=root.InverseTransformDirection(worldDirection);
            float strength=Mathf.Lerp(.57f,1.24f,Mathf.InverseLerp(5,25,heat));
            float hand=Mathf.Abs(d.x)>.27f ? -Mathf.Sign(d.x) : side;
            var force=new Vector3(d.z,.46f*hand-.24f*d.x,-d.x);
            recoilSpeed=Vector3.ClampMagnitude(recoilSpeed+force*(452*strength),772);
            shoulderSpeed=Mathf.Clamp(shoulderSpeed+hand*(464*strength),-730,730);
        }

        internal void ApplyFlinch(float dt)
        {
            if(dt<=0 || recoilDegrees.sqrMagnitude+recoilSpeed.sqrMagnitude+
               shoulderLoad*shoulderLoad+shoulderSpeed*shoulderSpeed<.0001f)return;

            // Analytic damped spring. Multiple impacts keep the existing velocity.
            float decay=Mathf.Exp(-13.6f*dt);
            float c=Mathf.Cos(19*dt), s=Mathf.Sin(19*dt);
            var v=(recoilSpeed+13.6f*recoilDegrees)/19;
            recoilSpeed=decay*((recoilSpeed*c)-(19*recoilDegrees+13.6f*v)*s);
            recoilDegrees=decay*(recoilDegrees*c+v*s);
            float rail=(shoulderSpeed+13.6f*shoulderLoad)/19;
            shoulderSpeed=decay*(shoulderSpeed*c-(19*shoulderLoad+13.6f*rail)*s);
            shoulderLoad=decay*(shoulderLoad*c+rail*s);

            void Bend(int joint,Vector3 euler)
            {
                var t=bones[joint];
                Quaternion relative=Quaternion.Inverse(t.parent.rotation)*root.rotation;
                t.localRotation=relative*Quaternion.Euler(euler)*Quaternion.Inverse(relative)*t.localRotation;
            }
            Bend(52,recoilDegrees*.41f);
            Bend(50,recoilDegrees*.59f);
            Bend(1,-recoilDegrees*.34f);
            float lift=Mathf.Abs(shoulderLoad);
            for(int i=-1;i<=1;i+=2)
            {
                float power=lift*(i*shoulderLoad>0?1:.32f);
                Bend(i>0?49:25,new Vector3(0,i*power*.8f,i*power));
                Bend(i>0?48:24,new Vector3(-power*.35f,0,i*power*.78f));
            }
        }

        // Copy the exact skeletal state, including the current step and reach.
        // This second shared-mesh renderer survives deactivation of the fighter,
        // weapon and capsule without changing the authoritative actor position.
        internal Transform[] FallPose(Transform group)
        {
            var target=new CastRig(group,identity);
            group.SetPositionAndRotation(root.position,root.rotation);
            group.localScale=root.lossyScale;
            for(int i=bones.Length-1;i>=0;i--)
            {
                target.bones[i].SetLocalPositionAndRotation(bones[i].localPosition,bones[i].localRotation);
                target.bones[i].localScale=bones[i].localScale;
            }
            int count=body.sharedMesh.blendShapeCount;
            for(int i=0;i<count;i++)
                target.body.SetBlendShapeWeight(i,body.GetBlendShapeWeight(i));
            if(faceReady)
            {
                target.body.SetBlendShapeWeight((int)Expression.Blink,92);
                target.body.SetBlendShapeWeight((int)Expression.Smile,0);
                target.body.SetBlendShapeWeight((int)Expression.Open,54);
            }
            else
            {
                var fallen=beat;
                fallen.blink=.93f;fallen.hurt=.8f;fallen.smile=fallen.joy=0;
                target.Perform(fallen);
            }
            var tint=new MaterialPropertyBlock();
            tint.SetColor("_Color",new Color(1.24f,.81f,.74f));
            target.body.SetPropertyBlock(tint);
            target.body.localBounds=new Bounds(Vector3.zero,Vector3.one*18);
            Art.Layer(group,10);
            return target.bones;
        }
    }
}
