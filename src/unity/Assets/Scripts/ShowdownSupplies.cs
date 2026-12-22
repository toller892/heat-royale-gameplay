using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        AmmoDrops drops;
        float supplyFlash,emptyClick;
        void Reload(Actor a,bool manual)
        {
            if(a.StartLoad())
            {
                WeaponReload(a,manual);
                fx.Sound(13,a.Eye,a!=hero);
                if(a==hero)announceUntil=clock;
            }
            else if(manual && a==hero&&!a.Reloading)
            {
                if(a.IsMelee)Tell("BLADE   /   NO AMMO NEEDED","近战武器无需换弹");
                else if(!a.IsGun)Tell("EQUIP A BLASTER FIRST","先装备枪械");
                else if(a.Loaded==a.Size(a.weapon))Tell("FULL MAGAZINE","弹匣已满");
                else if(a.Spare==0)Tell("NO SPARES   /   FIND A YELLOW CASE","没有备弹，寻找黄色弹药箱");
            }
        }
        void Supplies(Actor a,float dt)
        {
            float before=a.ReloadProgress;
            if(a.LoadTick(dt,practice))
                fx.Sound(14,a.Eye,a!=hero);
            else if(before<.21f && a.ReloadProgress>=.21f)
                fx.Magazine(a.Eye,a!=hero,false);
            else if(before<.745f && a.ReloadProgress>=.745f)
                fx.Magazine(a.Eye,a!=hero,true);
            if(!practice&&a.armed&&(a==hero||Human23(a)||a.NeedAmmo))
            {
                foreach(var box in drops.points)
                {
                    if(!box.available || (a.Pos-box.pos).sqrMagnitude>1.66f)continue;
                    if(a!=hero&&!Human23(a)&&clock<13&&box==drops.points[0])continue;
                    if(Physics.Linecast(a.Pos+Vector3.up*.82f,box.pos+Vector3.up*.56f,Arena))continue;
                    int count=a.Resupply();
                    if(count==0)break;
                    box.Take(clock);WeaponSupply(a);
                    if(a==hero)
                    {
                        fx.Sound(18,a.Eye,false);supplyFlash=1;
                        Tell("AMMO   +"+count+"   /   RESERVE","弹药补给    +"+count+" 发备弹");
                    }
                    break;
                }
            }
            if(!a.Reloading&&a.IsGun && a.Loaded==0 && a.Spare>0 && a.shot<.25f && a.sip<=0 && a.trigger<.24f)
                Reload(a,false);
        }
        // First person landing response, with a damped return. The eye follows
        // actual stair height smoothly but never lags ballistic vertical travel.
        float stairY,eyeSpring,eyeSpeed;
        Vector3 ViewEye(float dt,bool first)
        {
            float y=hero.Eye.y;
            if(!hero.grounded||Mathf.Abs(y-stairY)>.48f)stairY=y;
            else stairY=Mathf.Lerp(stairY,y,1-Mathf.Exp(-dt*24));
            float pulse=hero.landed?hero.impact:0;
            if(pulse>0)eyeSpeed=-3.7f*pulse;
            if(hero.jumped)eyeSpeed=-.95f;
            float t=Mathf.Min(dt,.05f);
            float decay=Mathf.Exp(-t*16f),d=eyeSpeed+16*eyeSpring;
            eyeSpring=(eyeSpring+d*t)*decay;eyeSpeed=(eyeSpeed-16*d*t)*decay;
            bob+=dt*(hero.grounded?hero.pace*12:0);
            return new Vector3(hero.Pos.x,stairY+(first?1:.41f)*eyeSpring+
                (hero.grounded?.015f*hero.pace*Mathf.Sin(bob):0),hero.Pos.z);
        }
    }
}
