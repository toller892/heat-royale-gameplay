using UnityEngine;
using Hold = HeatRoyale.CastRig.Hold;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        readonly CastRig runner;
        public int Look {get;}
        internal int previewMood;
        // In third person a runner lets the stock leave the shoulder between
        // bursts. Stage the complete receiver first, then solve both wrists on
        // its actual mount points so the support hand never swings independently.
        int carriedId14;
        float lowered14,raiseLeft14,raiseFrom14;
        Vector3 releaseCenter14;
        Quaternion releaseRotation14;

        void BeginRaise14(float dt,bool armed,bool show,float shot,float sip)
        {
            // Fire and mythic skills sample the visible muzzle before Pose. Keep
            // that entire local pose on release, then shoulder the gun about
            // the moving runner. Never drag the hands to a stale world point.
            int id=armed&&!show&&requested<4&&quickLob<=0&&sip<=0&&Holding10<=0
                &&owner!=null&&!owner.Reloading?propId[requested]:0;
            if(id==0||id!=carriedId14||requested!=weapon)raiseLeft14=0;
            else if(shot>=.999f&&lowered14>0)
            {
                releaseCenter14=gun.localPosition;
                releaseRotation14=gun.localRotation;
                raiseFrom14=lowered14;
                raiseLeft14=1;
            }
            else raiseLeft14=Mathf.Max(0,raiseLeft14-dt/(Style==2?.104f:.088f));
            carriedId14=id;
            lowered14=0;
        }

        float RunCarry14(Vector3 spine,float pace,float dash,float pitch,float ads,
            float swap,float lift,float fold,float scale,float size)
        {
            if(raiseLeft14>0)
            {
                float hold=raiseLeft14*raiseLeft14;
                var q=Quaternion.Slerp(gun.localRotation,releaseRotation14,hold);
                var p=Vector3.Lerp(gun.localPosition,releaseCenter14,hold);
                stockSeat=p+q*(carryHeel*scale);
                ApplyGun(p,q,scale);
                return raiseFrom14*hold;
            }
            float free=Smooth(.27f,.93f,pace)*Smooth(.08f,.92f,drawTime)
                *(1-Smooth(0,.76f,ads))*(1-Smooth(0,.82f,ringDown))
                *(1-fold)*(1-swap)*(1-lift)*(1-Holding10);
            if(free<.001f)return 0;

            bool wide=Style==2,lens=Style==3;
            float cycle=runner.StridePhase*Tau;
            float sway=Mathf.Sin(cycle-.55f),rise=Mathf.Sin(cycle*2-.96f);
            float drive=Mathf.Sqrt(Mathf.Clamp01(dash));
            float shortBarrel=1-Smooth(.65f,1.12f,forms[weapon].tip.z);
            float weight=wide?.78f:lens?.84f:1;
            float sweep=(variant==1?1.08f:variant==2?.92f:1)*weight;
            float bank=Mathf.Clamp(owner.yawRate/230f,-1,1);
            var angles=V((wide?14:lens?16:19)+7*drive-.26f*Mathf.Clamp(pitch,-40,43)
                            +sweep*(2.6f*rise+1.4f*sway),
                         -65-6*shortBarrel-5*drive+5.5f*sway*sweep,
                         6+3.8f*sway*sweep-4*bank);
            var rotation=Quaternion.Slerp(gun.localRotation,Quaternion.Euler(angles+carryLag),free);
            // Tuck the stock outside the ribs. The fore-end leads the trailing
            // shoulder slightly on each step, with a shorter swing for heavy guns.
            var carry=spine+V(-.031f-.027f*shortBarrel+.022f*sway*sweep-.018f*bank,
                          -.056f-.018f*drive+.012f*rise*weight-.019f*owner.impact,
                          (wide?.331f:.309f)+.019f*Mathf.Cos(cycle-.4f)*sweep)*size;
            var center=Vector3.Lerp(gun.localPosition,carry,free);
            stockSeat=center+rotation*(carryHeel*scale);
            ApplyGun(center,rotation,scale);
            return free;
        }
        void RunPose(float time,float dt,float pace,bool armed,float shot,float sip,float dash,float pitch,float temp,bool show)
        {
            lastPitch=pitch;
            armed &= requested>0;
            BeginRaise14(dt,armed,show,shot,sip);
            if(armed)SelectWeapon(quickLob>0?4:requested);
            quickLob=Mathf.Max(0,quickLob-dt);
            Show(gun,armed);Show(drink,sip>0);
            runner.Apply(time,dt,pace,dash,pitch,temp,armed,show,show?null:owner,shot,sip,show?previewMood:0);
            // Never freeze an old match's half-completed reload in the menu.
            BladeTick19(dt,armed&&!show);
            bool parked=show&&armed&&weapon<4&&!Keris19&&owner?.Reloading==true;
            float swap=Cycle(!parked&&armed&&weapon<4&&!Keris19);
            if(parked)Show(cartridge,true);
            float kick=GunImpulse(shot);
            if(armed)AnimateWeapon(time,dt,shot,kick,temp);
            CarryDynamics(dt,shot,show,armed);
            previousShot=shot;
            if(!armed&&sip<=0){if(show)runner.CoolBrow22();WipeBrow22(time,dt,temp,show);return;}

            // The upper spine is the reference for each prop. A stride, lean
            // or landing moves both wrist targets together with the torso.
            bool suri=variant==1;
            float breath=Mathf.Sin(time*2.31f+variant*1.3f);
            Vector3 spine=runner.Chest;
            float t=1-sip;
            float lift=Smooth(0,.25f,t)*(1-Smooth(.74f,1,t));
            float fold=show?0:Mathf.Clamp01(owner?.wallFold??0);
            float ads=show?0:Mathf.Clamp01(aim01)*(1-fold)*(1-lift)*(1-swap);
            if(armed&&Keris19)CarryBlade19(spine,pace,dash,pitch,lift,fold,breath,sip,show);
            else if(armed&&weapon==4)
            {
                float toss=Smooth(0,.105f,throwTime)*(1-Smooth(.118f,.38f,throwTime));
                float open=Smooth(.027f,.112f,throwTime)*(1-Smooth(.144f,.35f,throwTime));
                float drive=show?0:pace*Mathf.Sin(runner.StridePhase*Tau)*(1-toss);
                float recover=Smooth(.11f,.225f,throwTime)*(1-Smooth(.225f,.385f,throwTime));
                var position=spine+V(.283f-.121f*toss-.094f*recover,-.053f+.18f*toss+.094f*ads+.01f*breath-.082f*recover,
                    .32f+.18f*toss-.123f*fold+.035f*drive);
                ApplyGun(position,Quaternion.Euler(2+63*toss+6*drive,-5-12*toss,6*breath-14*recover),suri?.386f:.433f);
                if(!show&&Holding10>0){PoseInspect10(spine);PropSpin10();open=Mathf.Max(open,Holding10*gesture.open);}
                runner.Reach(1,gun,PropMount10(V(.244f,-.266f,suri?-.153f:-.188f)),
                    Quaternion.Euler(1,-26,-145+open*27),Hold.Fruit,open);
            }
            else if(armed)
            {
                bool wide=Style==2,lens=Style==3;
                float scale=(wide?.467f:.487f)*(suri?.94f:1);
                float across=show?1:fold;
                float size=suri?.94f:1;
                ShoulderPose(spine,time,pace,dash,pitch,ads,swap,lift,fold,breath,kick,show,size,scale);
                if(!show&&owner!=null){
                    lowered14=RunCarry14(spine,pace,dash,pitch,ads,swap,lift,fold,scale,size);
                    across=Mathf.Lerp(across,1,lowered14);
                }
                if(!show&&Holding10>0)
                {
                    PoseInspect10(spine);
                    across=Mathf.Lerp(across,1,Holding10);
                }
                float brace=show?0:Mathf.Max(ads,ringDown*(1-lowered14))*(1-fold);
                triggerPoint=V((suri?.099f:.126f)-.014f*across,suri?-.258f:-.269f,suri?-.168f:-.191f);
                runner.Reach(1,gun,triggerPoint,
                    Quaternion.Euler(-6,(suri?-5:-10)+5*across,-83),Hold.Trigger,Mathf.Clamp01(shot*2.5f),0,brace);
                if(sip<=0)
                {
                    // Coils, square ducts and the round pressure vessel have
                    // different lower surfaces and different balance points.
                    var support=V((wide?-.17f:-.181f)+(suri?.023f:0),wide?-.265f:lens?-.194f:-.222f,
                        (lens?.263f:wide?.219f:.222f)+(wide?.006f:.059f)*across);
                    // Support broad ducts from below. Move the off-hand
                    // forward on the narrow solar barrel, short of its lens.
                    support.z+=(wide?.023f:lens?.038f:.012f)*(1-across);
                    var bearing=Quaternion.Euler(wide?3:6,(wide?48:lens?57:53)+19*across,wide?173:lens?161:166);
                    if(propId[weapon]==82)support+=V(.009f,.042f,.022f);
                    if(propId[weapon]==83)support+=V(0,.014f,0);
                    if(propId[weapon]==21)
                    {
                        support=V(-.416f,-.108f,.045f);
                        bearing=Quaternion.Euler(-6,10,82);
                    }
                    float squeeze=0;
                    if(swap>0)
                    {
                        // Roll the hand around the cell as it leaves the well.
                        // Both wrist offset and palm follow the same pivot.
                        float down=Mathf.InverseLerp(-.203f,-.721f,cartridge.localPosition.y);
                        var grip=cartridge.localRotation*Quaternion.Euler(-20+17*down,16+16*down,0);
                        var mount=cartridge.localPosition+grip*V(-.135f,-.018f,suri?-.128f:-.161f);
                        float progress=owner.ReloadProgress;
                        float reach=CellReach(progress);
                        float arc=4*reach*(1-reach);
                        support=Vector3.Lerp(support,mount,reach)+V(-.074f,-.075f,.012f)*arc;
                        bearing=Quaternion.Slerp(bearing,grip*Quaternion.Euler(4,14,96),reach);
                        squeeze=CellGrip(progress);
                    }
                    if(!show)SlidePalm10(ref support,ref bearing);
                    saddlePoint=support;
                    runner.Reach(-1,gun,support,bearing,Hold.Support,shot,squeeze,brace);
                }
            }
            if(show)runner.CoolBrow22();
            if(!show&&armed&&Holding10>0)Perform11(spine);
            WipeBrow22(time,dt,temp,show);
            if(sip>0)
            {
                drink.localPosition=spine+V(-.302f+.267f*lift,-.348f+.448f*lift,.282f-.037f*lift);
                drink.localRotation=Quaternion.Euler(-33*lift,12,0);
                drink.localScale=Vector3.one*(suri?.386f:.423f);
                runner.Reach(-1,drink,V(-.208f,-.06f,-.173f),Quaternion.Euler(-12,16,103),Hold.Drink);
            }
        }
    }
}
