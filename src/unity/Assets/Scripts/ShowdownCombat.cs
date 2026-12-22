using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    public sealed partial class Actor
    {
        internal float weaponMove=1;
        internal void KickUp(float height)
        {
            if(!alive)return;
            speedY=Mathf.Sqrt(2*Mathf.Clamp(-Physics.gravity.y*2.35f,12,38)*height);
            takeoffY=Pos.y;grounded=false;grace=queued=dash=flight=0;takeoff=1;
        }
        internal void Descent(float cap){if(!grounded)speedY=Mathf.Min(speedY,cap);}
        internal void Glide(float cap){if(!grounded)speedY=Mathf.Max(speedY,cap);}
        internal void Slide(Vector3 direction,float meters)
        {
            if(!alive)return;
            direction.y=0;
            blastVelocity=direction.normalized*Mathf.Sqrt(36.8f*meters);
        }
        internal void Steer(Vector3 direction)
        {
            direction.y=0;horizontal=direction.normalized*Mathf.Max(horizontal.magnitude,5);
        }
    }

    public sealed partial class Showdown
    {
        // Each attack captures its calibre and launch conditions once. Delayed
        // pellets, traps and blasts keep their values after an inventory swap.
        sealed class Round08
        {
            internal Actor owner,first,previous;
            internal int id,grade,style,mask,count;
            internal float scale,heat,range;
            internal bool ads,boost;
            internal Vector3 direction,muzzle;
            internal Color color;
            internal bool Epic=>grade>=4;
            internal bool Gold=>grade==5;
            internal bool Local=>owner.id==0;
            internal bool guest;
            internal bool Player23=>Local||guest;
            internal bool Seen(Actor a)=>(mask&(1<<a.id))!=0;
            internal void Record(Actor enemy)
            {
                if(first==null)first=enemy;
                previous=enemy;count++;mask|=1<<enemy.id;
            }
        }
        Round08 Cartridge(Actor a,int slot,Vector3 direction)
        {
            int id=a.WeaponId(slot),q=a.Grade(slot);
            var level=Arsenal.Level(id,q);
            return new Round08{owner=a,guest=Human23(a),id=id,grade=q,style=Arsenal.Style(id),heat=level.heat,scale=a.PowerScale,
                range=a==hero||Human23(a)?level.reach:level.aiReach,ads=a==hero?aiming:Human23(a)?controls23[a.id].ads:a.pace<.73f||Arsenal.IsScope(id)||id==1,
                color=Art.Tint(Arsenal.Get(id).color),direction=direction.normalized};
        }
        // Compatibility entry point for the original four calibration shots.
        void Strike(Actor a,Actor enemy,float power,int gun,Vector3 impulse=default,bool precise=false,float launchScale=0)
            =>Deposit(a,enemy,power,80+gun,gun,impulse,precise,launchScale>0?launchScale:a.PowerScale);
        void Deposit(Actor a,Actor enemy,float power,int id,int style,Vector3 impulse,bool precise,float scale)
        {
            if(enemy==null||!enemy.alive||(enemy==hero&&a!=hero&&clock<10))return;
            float before=enemy.heat;
            Heat(enemy,a==enemy?null:a,power*scale*(precise?1.15f:1),style==4?.105f:0,impulse,id);
            if(enemy.heat<=before)return;
            DamageFX23(a,enemy,id,enemy.heat-before,power*scale*(precise?1.15f:1),impulse,precise);
            var v=Traits(enemy);
            v.attacker=a;v.attacked=clock;v.retort=6;
            if(a==hero && enemy!=hero)
            {
                if(enemy.alive)ConfirmImpact(precise?Cue.Precision:Cue.Body);
                HitTag(enemy,enemy.heat-before,style,!enemy.alive,precise);
            }
        }
        void Deliver(Round08 r,Actor victim,float amount,Vector3 impulse=default,bool precise=false)
        {
            if(victim==null||!victim.alive)return;
            if(victim==hero&&r.owner!=hero&&clock<10)return;
            Actor prior=r.previous;
            r.Record(victim);
            Deposit(r.owner,victim,amount,r.id,r.style,impulse,precise,r.scale);
            if(victim!=r.owner)OnContact(r,victim,prior,precise);
        }

        bool WeaponTrigger(bool held,float dt)
        {
            bool down=held&&!heldTrigger;
            heldTrigger=held;
            int id=hero.WeaponId(hero.weapon);
            if(down)
            {
                foreach(var b in fruitPool)
                {
                    if(b.owner!=hero)continue;
                    if(b.round.id==59){Detonate(b.round,b.previous,null);Recycle(b);return false;}
                    if(b.round.id==55&&b.round.Gold&&b.rolling&&!b.hopped){b.hopped=true;b.hop=b.roll;return false;}
                }
            }
            if(chargeGun!=id||hero.Reloading||quickLob||hero.sip>0)
            {charge=0;chargeGun=id;chargeExpiry=0;}
            if(id==2&&!held&&reeling)ReelBack();
            if(id!=31&&id!=75)return held;
            if(hero.trigger>0||hero.Loaded==0||hero.Reloading||hero.sip>0)return held;
            if(held)
            {
                float cap=id==31?.8f:.5f;
                float before=charge;
                charge=Mathf.Min(cap,charge+dt);
                if(id==31 && ((before<.4f&&charge>=.4f)||(before<cap&&charge>=cap)))
                    fx.Sound(19,hero.Eye,false);
                if(id==75&&charge>=cap)
                {
                    if(hero.heat>=99&&hero.Grade(hero.weapon)>=4)return false;
                    return true;
                }
                return false;
            }
            if(charge>0)
            {
                if(chargeExpiry>clock&&!aiming)return false;
                if(chargeExpiry>0&&chargeExpiry<=clock&&!aiming){charge=0;return false;}
                return true;
            }
            return false;
        }
        bool heldTrigger,reeling;
        int chargeGun;
        float charge,chargeExpiry;
        void Fire(Actor a,Vector3 direction)
        {
            if(!a.alive||!a.armed||a.sip>0||a.trigger>0||a.Reloading)return;
            int slot=a.weapon,id=a.WeaponId(slot);
            if(id<=0)return;
            if(Arsenal.IsMelee(id)){StartBlade19(a,direction);return;}
            if(Arsenal.IsThrow(id))
            {
                if(a.bombCD>0)return;
                Launch(a,direction);a.trigger=.3f;return;
            }
            if(!a.UseRound())
            {
                if(a.Spare>0)Reload(a,false);
                else if(a==hero&&clock>=emptyClick)
                {
                    emptyClick=clock+.58f;fx.Sound(13,a.Eye,false);
                    Tell("EMPTY   /   SEEK A YELLOW CASE","子弹用尽，寻找黄色弹药箱");
                }
                return;
            }
            var r=Cartridge(a,slot,direction);
            a.shot=1;
            a.trigger=Arsenal.Level(id,r.grade).interval;
            var source=r.Local&&fps?arms:a.model;
            source.SetArsenal(slot,id,r.grade);
            source.Equip(slot);
            r.muzzle=LaunchTip19(a);
            if(r.Local)BeginKick(r.style);
            Prime(r);
            if(!a.alive)return;
            if(id>=85)
            {
                FireMythic(r);
                if(r.Local)charge=chargeExpiry=0;
                return;
            }
            bool moving=IsBallistic(id);
            if(moving)
            {
                if(id==80&&r.boost)
                {
                    for(int i=-1;i<=1;i++)SendBolt(r,Quaternion.AngleAxis(5*i,Vector3.up)*r.direction,r.heat/3);
                }
                else SendBolt(r,r.direction,r.heat);
            }
            else switch(id)
            {
                case 1:case 19: Twin(r);break;
                case 7:case 16:case 35: Burst(r,0);break;
                case 11:case 12:case 13:case 14:case 15:case 17:case 18:case 20:case 82:
                    SweepShot(r,r.heat);break;
                case 41:case 42:case 43:case 44:case 45:case 46:case 47:case 48:case 49:case 50:
                    BankShot(r);break;
                case 61:case 62:case 63:case 64:case 65:case 66:case 67:case 68:case 69:case 70:
                    Deploy(r);break;
                default:Direct(r,a.Eye,r.direction,r.range,r.heat);break;
            }
            if(id==33)Snapshot(r,a.Eye,r.direction,true);
            if(id>=21&&id<=30||id==81)
            {
                var s=Traits(a);
                if(!moving&&r.count==0){s.streak=0;s.lastHit=null;}
                s.shots++;
            }
            if(r.Local){charge=0;chargeExpiry=0;}
        }

        void TraceFX(Round08 r,Vector3 start,Vector3 end,bool hit,Actor enemy=null,Collider wall=null,Vector3 normal=default,bool ribbons=true)
        {
            if((end-start).sqrMagnitude<.0001f)return;
            var finish=hit&&enemy==null&&wall?Surfaces.Kind(wall):Finish.None;
            if(hit&&finish!=Finish.None)fx.trails.Surface(start,end,r.style,r.Local,finish,normal);
            if(ribbons)Line23(r,start,end);
            if(hit)
            {
                Vector3 face=enemy==null&&wall?normal:start-end;
                Cue23(Effect23.Surface,r,end,face.normalized,(int)finish);
                ArsenalFX.Impact(end,r.id,r.grade,r.Local,face);
                fx.HitSound(r.id,r.grade,end,!r.Local);
                if(r.Local||(end-hero.Pos).sqrMagnitude<225)fx.Contact(end,finish,r.Local);
            }
        }
        Actor Direct(Round08 r,Vector3 start,Vector3 direction,float limit,float damage,bool primary=true,bool pierce=false)
        {
            if(limit<.02f)return null;
            Actor a=r.owner;
            // Hip-fired twins and the crossing lion deliberately use two
            // separate gameplay lanes. Their visible exit ports stay on the gun.
            bool paired=r.id==19||r.id==1&&!r.ads;
            bool fromBarrel=primary&&r.Player23&&!paired;
            if(fromBarrel)BarrelPath19(r,ref start,ref direction,limit);
            var ray=new Ray(start,direction);
            bool hit=Trace(ray,a,limit,out var h,out var enemy);
            Vector3 end=hit?h.point:ray.GetPoint(limit);
            bool precise=r.Player23&&r.style!=2&&PrecisionHit(ray,enemy==null?(hit?h.distance:limit):Mathf.Min(h.distance+.85f,limit),ref enemy,ref end,r.owner);
            if(precise)hit=true;
            Vector3 origin=primary&&!fromBarrel?r.muzzle:start;
            if(hit&&Vector3.Dot(origin-end,direction)>-.035f)origin=Vector3.Lerp(start,end,.34f);
            if(Intercept(r,start,end,out var interception))
            {TraceFX(r,origin,interception,true);return null;}
            TraceFX(r,origin,end,hit,enemy,precise?null:h.collider,precise?-direction:h.normal);
            if(r.id==77&&r.boost)
            {
                var p=Street(end-direction*.1f);
                Smoke(p,1.45f,.68f,r.color);
                if(r.Gold)CoolZone(p,2.2f,r.color);
            }
            if(enemy!=null)
            {
                Deliver(r,enemy,r.id==40?damage*.6f:damage,default,precise);
                if(pierce&&r.Gold)RefundShell(r,end);
            }
            else if(hit)
            {
                if(coverByCollider.TryGetValue(h.collider,out var c))
                {
                    if(r.id==75&&r.boost&&!pierce)
                    {
                        // Leave exactly this destructible before tracing again.
                        float depth=.045f;
                        while(depth<3&&h.collider.bounds.Contains(h.point+direction*depth))depth+=.065f;
                        HitCover(c,end,direction,damage*r.scale,a);
                        return Direct(r,end+direction*depth,direction,limit-h.distance-depth,damage,false,true);
                    }
                    CoverRound(r,c,h,direction,damage);
                }
                else WallRound(r,h);
            }
            if(r.id==38&&r.boost)fx.Sound(11,end,true);
            return enemy;
        }
        void Twin(Round08 r)
        {
            bool cross=r.id==19;
            float focus=cross?(r.ads&&r.Gold?8:5):r.ads?Mathf.Min(r.range,Vector3.Distance(r.owner.Eye,camTarget)):0;
            if(!r.Local&&!cross&&r.ads){
                focus=!r.guest?0:Trace(new Ray(r.owner.Eye,r.direction),r.owner,r.range,out var touch,out _)?touch.distance:r.range;
            }
            Vector3 side=Vector3.Cross(Vector3.up,r.direction).normalized*(cross?.85f:!r.Player23&&r.ads?.1f:.60f);
            Vector3 barrel=r.muzzle;
            for(int i=-1;i<=1;i+=2)
            {
                // Gameplay starts at the side of the twin emitter, but the
                // visual tracer leaves the visible barrel, never the near plane.
                r.muzzle=barrel+side.normalized*i*(r.Local&&fps?.021f:.046f);
                Vector3 offset=side*i,p=r.owner.Eye+offset;
                if(!CanReach(r.owner.Eye,p))continue;
                Vector3 d=focus>.05f?(r.direction*focus-offset).normalized:r.direction;
                Direct(r,p,d,r.range,r.heat*.5f);
            }
        }
        void Burst(Round08 r,int n)
        {
            if(!r.owner.alive||r.owner.WeaponId(r.owner.weapon)!=r.id)return;
            int total=r.id==35?2:3;
            if(n>0)
            {
                r.direction=Sightline(r.owner);
                r.muzzle=LaunchTip19(r.owner);
                if(r.Local)BeginKick(r.style);
                Cue23(Effect23.Fire,r,r.owner.Eye);
                fx.FireSound(r.id,r.grade,r.owner.Eye,!r.Local);
            }
            if(r.id==16)SweepShot(r,r.heat/total);
            else Direct(r,r.owner.Eye,r.direction,r.range,r.heat/total);
            if(++n<total)Later(r.id==35?.18f:r.id==7?.078f:.1f,()=>Burst(r,n));
        }
    }
}
