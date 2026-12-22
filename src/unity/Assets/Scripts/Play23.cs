using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        const int Shoot23=1,Dash23=2,Jump23=4,Drink23=8,Lob23=16,Reload23=32,Scope23=64,Lunge23=128,
            Use23=256,Hold23=512,Salvage23=1024,Tap23=2048,Cast23=4096;
        const int Edge23=Dash23|Jump23|Drink23|Lob23|Reload23|Lunge23|Use23|Tap23|Cast23;
        sealed class Control23
        {
            internal Vector3 move,castAim;
            internal float yaw,pitch,seen,lastHit=-10;
            internal bool ads;
            internal int flags,slot,gun,castId;
            internal float charge;
            internal bool held;
        }
        readonly Control23[] controls23=new Control23[4];
        float inputTime23;
        int switchSlot23,lastButtons23;
        static float Number23(BinaryReader r,float max=10000)
        {
            float v=r.ReadSingle();
            if(!(v>=-max&&v<=max))throw new InvalidDataException();
            return v;
        }
        static void Vec23(BinaryWriter w,Vector3 v){w.Write(v.x);w.Write(v.y);w.Write(v.z);}
        static Vector3 Vec23(BinaryReader r)=>new Vector3(Number23(r),Number23(r),Number23(r));
        void InputFrame23(float dt,Vector3 move,int buttons)
        {
            inputTime23+=dt;
            if(inputTime23<.027f&&buttons==lastButtons23&&(buttons&Edge23)==0&&switchSlot23==0)return;
            lastButtons23=buttons;inputTime23=0;
            // A direction is sufficient. Never trust a muzzle, target, position or
            // item from a client. The host resolves shots against its own world.
            Vector3 dir=(camTarget-hero.Eye).normalized;
            Send23(Input23,w=>{
                w.Write(move.x);w.Write(move.z);w.Write(Mathf.DeltaAngle(0,yaw));w.Write(pitch);
                w.Write((ushort)buttons);w.Write((byte)switchSlot23);Vec23(w,dir);
                if((buttons&Cast23)!=0)w.Write((byte)SkillId12());
            });
            switchSlot23=0;
        }
        readonly Vector3[] rays23=new Vector3[4];
        void ReadInput23(int slot,BinaryReader r)
        {
            var move=Vector3.ClampMagnitude(new Vector3(Number23(r,2),0,Number23(r,2)),1);
            float yawIn=Number23(r,181),pitchIn=Mathf.Clamp(Number23(r,90),-78,77);
            int flags=r.ReadUInt16(),weapon=r.ReadByte();
            Vector3 ray=Vec23(r).normalized;
            Vector3 forward=Quaternion.Euler(-pitchIn,yawIn,0)*Vector3.forward;
            rays23[slot]=Vector3.Dot(forward,ray)>.74f?ray:forward;
            var c=controls23[slot];c.seen=Time.realtimeSinceStartup;c.move=move;
            c.pitch=pitchIn;c.yaw=yawIn;c.ads=(flags&Scope23)!=0;
            if((flags&Cast23)!=0){
                c.castId=r.ReadByte();c.castAim=rays23[slot];
            }
            c.flags=flags|(c.flags&Edge23);
            if(weapon>=1&&weapon<=4)c.slot=weapon;
        }
        void StepGuest23(Actor a,float dt)
        {
            var c=controls23[a.id];
            if(Time.realtimeSinceStartup-c.seen>.45f){c.move=Vector3.zero;c.flags=0;c.ads=false;c.slot=0;c.charge=0;c.held=false;}
            int f=c.flags;c.flags&=~Edge23;
            bool down(int bit)=>(f&bit)!=0;
            a.yaw=c.yaw;a.pitch=c.pitch;
            if(c.slot!=0){a.Select(c.slot);c.slot=0;}
            if(down(Drink23))Sip(a);
            if(down(Jump23))a.QueueJump();
            if(down(Reload23))Reload(a,true);
            bool lunge=down(Lunge23)&&a.IsMelee&&a.sip<=0&&a.trigger<=0&&a.cooldown<=0;
            bool fire=down(Shoot23|Tap23),dash=down(Dash23)||lunge;
            a.model.aim01=Mathf.MoveTowards(a.model.aim01,c.ads?1:0,dt*7);
            GuestHolding23(a,down(Salvage23));
            Walk(a,Quaternion.Euler(0,a.yaw,0)*(lunge?Vector3.forward:c.move),dash,dt);
            if(!a.alive)return;
            if(lunge&&a.dash>0)StartBlade19(a,a.body.transform.forward,2);
            GuestWorkshop23(a,dt,down(Use23),down(Hold23),down(Salvage23),dash||fire);
            if(down(Cast23))CastSkill23(a,c.castId,down(Lob23)&&a.Owns(4)&&a.bombCD<=0);
            if(down(Lob23)&&a.Owns(4)&&a.bombCD<=0&&a.sip<=0){
                a.reload=0;a.model.QuickLob();Launch(a,rays23[a.id]);a.trigger=Mathf.Max(a.trigger,.27f);
            }
            int gun=a.WeaponId(a.weapon);
            bool pressed=fire&&!c.held;c.held=fire;
            if(pressed)foreach(var b in fruitPool){
                if(b.owner!=a)continue;
                if(b.round.id==59){Detonate(b.round,b.previous,null);Recycle(b);return;}
                if(b.round.id==55&&b.round.Gold&&b.rolling&&!b.hopped){b.hopped=true;b.hop=b.roll;return;}
            }
            if(c.gun!=gun||a.sip>0||a.Reloading||a.trigger>0){c.gun=gun;c.charge=0;}
            if((gun==31||gun==75)&&a.Loaded>0&&!a.Reloading&&a.sip<=0&&a.trigger<=0){
                if(fire){
                    c.charge=Mathf.Min(gun==31?.8f:.5f,c.charge+dt);
                    if(gun==31||c.charge<.5f||a.heat>=99&&a.Grade(a.weapon)>=4)return;
                }else fire=c.charge>0;
            }
            if(fire&&a.armed){Fire(a,rays23[a.id]);c.charge=0;}
        }
        int Buttons23()
        {
            int f=Input.GetMouseButton(0)?Shoot23:0;
            if(Input.GetMouseButtonDown(0))f|=Tap23;
            if(Input.GetKeyDown(KeyCode.LeftShift)||Input.GetKeyDown(KeyCode.RightShift))f|=Dash23;
            if(Input.GetKeyDown(KeyCode.Space))f|=Jump23;
            if(Input.GetKeyDown(KeyCode.F))f|=Drink23;
            if(Input.GetKeyDown(KeyCode.Q))f|=Lob23;
            if(Input.GetKeyDown(KeyCode.R))f|=Reload23;
            if(Input.GetKeyDown(KeyCode.C))f|=Cast23;
            if(aiming)f|=Scope23;
            if(Input.GetMouseButtonDown(1)&&hero.IsMelee)f|=Lunge23;
            if(Input.GetKeyDown(KeyCode.E))f|=Use23;
            if(Input.GetKey(KeyCode.E))f|=Hold23;
            if(Input.GetKey(KeyCode.X))f|=Salvage23;
            return f;
        }
        void PlayGuest23(float dt,Vector3 move,bool active,int forced=-1)
        {
            RestoreApolloLight21();RestoreSky20();
            int f=forced>=0?forced:active?Buttons23():0;
            Smooth23(dt);
            hero.yaw=yaw;hero.pitch=pitch;
            if(shoal18)Rig18.Tick(clock,hero);
            if(island16)TickCable16(dt);
            if(melaka13)TickRiver13(dt);
            weather.At(clock,hero.Pos,true);
            if(shoal18)Sun18(clock,clock);
            if(island16){Sky16(clock);AudioIsland16(dt);}
            if(melaka13)LightMelaka13(clock);
            fx.Showers(weather.rain,Climate.Inside(hero.Pos),dt);
            ice=Mathf.Max(0,ice-dt*.86f);supplyFlash=Mathf.Max(0,supplyFlash-dt*1.5f);
            TickFalls(dt);fx.Tick(dt);TickTags(dt);TickFX23(dt);
            StepWorld23(dt);GuestFocus23(dt);
            StepExam(dt,(f&Shoot23)!=0,(f&Dash23)!=0);AdvanceSight(dt);
            hero.model.aim01=zoom;
            TickGuestSun23(dt,(f&Shoot23)!=0);TickGuestApollo23(dt,(f&Shoot23)!=0);
            CameraPose(dt);
            InputFrame23(dt,move,f);
            foreach(var a in team){
                if(!a.alive)continue;
                a.CheckClearance(dt);a.Animate(clock,dt);
                int foot=a.model.Footstep;
                if(foot!=0&&a.grounded&&(a==hero||(a.Pos-hero.Pos).sqrMagnitude<324))
                    fx.Step(a.model.FootPosition,a!=hero,foot,a.pace);
                a.landed=a.jumped=false;
            }
            FeelWeather22(dt);
            arms.Drive(hero);arms.Equip(hero.weapon);arms.aim01=zoom;
            if(fps&&hero.alive)arms.Pose(clock,dt,hero.pace,hero.armed,hero.shot,hero.sip,hero.dash,pitch,hero.heat);
            lens.rain=weather.rain*(Climate.Inside(hero.Pos)?0:1);lens.heat=hero.heat;lens.ice=ice;lens.hit=hero.hit;
            if(!hero.alive)Watch23();
        }
    }
}
