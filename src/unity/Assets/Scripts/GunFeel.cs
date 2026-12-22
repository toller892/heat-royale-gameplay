using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Actor
    {
        internal float wallFold;
        internal void CheckClearance(float dt)
        {
            float wanted=0;
            if(IsGun&&armed)
            {
                var q=Quaternion.Euler(-Mathf.Clamp(pitch,-52,56),yaw,0);
                var start=Pos+Vector3.up*1.34f+q*Vector3.right*.088f;
                float reach=Arsenal.IsScope(WeaponId(weapon))?1.14f:1.035f;
                if(Physics.SphereCast(start,.13f,q*Vector3.forward,out var h,reach,1|(1<<11),QueryTriggerInteraction.Ignore))
                    wanted=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.4f,reach,h.distance));
            }
            wallFold=Mathf.Lerp(wallFold,wanted,1-Mathf.Exp(-dt*(wanted>wallFold?32:11)));
        }
    }

    public sealed partial class Showdown
    {
        int kickKind,alternating;
        float kickAge=1,kickYaw,kickRoll,kickStrength;
        void BeginKick(int kind)
        {
            kickKind=kind;kickAge=0;
            kickStrength=(1-.56f*zoom)*(1-hero.wallFold*.64f);
            alternating=1-alternating;
        }
        void SettleKick(float dt)
        {
            if(kickAge>=.49f)return;
            kickAge+=dt;
            bool air=kickKind==2,solar=kickKind==3;
            float u=kickAge/(air?.058f:solar?.024f:.034f);
            float amp=kickStrength*u*Mathf.Exp(1-u)*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.3f,.48f,kickAge)));
            kick=amp*(air?1.75f:solar?1.12f:.89f);
            kickYaw=amp*(alternating==0?-1:1)*(solar?.06f:air?.36f:.18f);
            kickRoll=amp*(air?-.81f:solar?.62f:.22f);
        }
    }

    public sealed partial class HeroModel
    {
        float GunImpulse(float shot)
        {
            if(shot<=0||weapon==4)return 0;
            float age=1-shot;
            float u=age/(Style==2?.31f:Style==3?.137f:.181f);
            float value=u*Mathf.Exp(1-u)*(1-Smooth(.62f,1,age));
            return value*(Style==2?1.19f:Style==3?.78f:1f);
        }
        void FoldBarrel()
        {
            if(owner==null||owner.wallFold<=.001f)return;
            float u=owner.wallFold;
            gun.localPosition=Vector3.Lerp(gun.localPosition,V(.485f,-.438f,1.014f),u);
            gun.localRotation=Quaternion.Slerp(gun.localRotation,Quaternion.Euler(34,-57,-15),u);
            gun.localScale*=1-.1f*u;
        }
    }
}
