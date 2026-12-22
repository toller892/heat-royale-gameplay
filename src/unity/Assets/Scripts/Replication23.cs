using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Actor
    {
        internal void SyncAmmo23(int slot,int rounds,int stock)
        {
            mag[slot]=rounds;reserve[slot]=stock;
        }
        internal int Reserve23(int slot)=>reserve[slot];
    }
    public sealed partial class Showdown
    {
        readonly Vector3[] goal23=new Vector3[16];
        float lastSnapshot23;
        void Broadcast23(float dt,bool force)
        {
            nextFrame23-=dt;
            if(!force&&!refresh23&&nextFrame23>0)return;
            if(refresh23){refresh23=false;nextFrame23=0;}
            nextFrame23=Mathf.Max(0,nextFrame23+.04f);
            Send23(State23,w=>{
                w.Write(clock);w.Write(countdown23);w.Write(finished23);w.Write((byte)(winner23+1));
                foreach(var a in team)WriteActor23(w,a);
                WriteShop23(w);WriteWorld23(w);WriteSkills23(w);WriteFX23(w);
            });
        }
        void WriteActor23(BinaryWriter w,Actor a)
        {
            w.Write((byte)((a.alive?1:0)|(a.grounded?2:0)|(a.jumped?4:0)|(a.landed?8:0)));
            Vec23(w,a.Pos);Vec23(w,a.velocity);Vec23(w,a.acceleration);
            w.Write(Mathf.DeltaAngle(0,a.yaw));w.Write(a.pitch);w.Write(a.heat);
            w.Write(a.cameraLift);w.Write(a.takeoff);w.Write(a.impact);w.Write(a.yawRate);
            w.Write(a.pace);w.Write(a.hit);w.Write(a.sip);w.Write(a.dash);w.Write(a.cooldown);
            w.Write(a.bombCD);w.Write(a.cheer);w.Write(a.model.aim01);
            w.Write((byte)a.drinks);w.Write((byte)a.eliminations);w.Write((ushort)a.parts);w.Write((ushort)a.cores);
            for(int j=1;j<=4;j++){
                int id=a.WeaponId(j);w.Write((byte)id);
                if(id==0)continue;
                w.Write((byte)a.Grade(j));w.Write((ushort)a.Rounds(j));w.Write((ushort)a.Reserve23(j));
            }
            w.Write((byte)a.weapon);w.Write(a.reload);w.Write(a.shot);w.Write(a.trigger);
        }
        void ReadActor23(BinaryReader r,Actor a)
        {
            bool first=!received23,wasAlive=a.alive,oldFloor=a.grounded;
            float priorSip=a.sip,priorReload=a.reload,priorHeat=a.heat;
            int priorWeapon=a.WeaponId(a.weapon),priorDrinks=a.drinks,priorCores=a.cores,supply=0;
            int flags=r.ReadByte();
            a.alive=(flags&1)!=0;a.grounded=(flags&2)!=0;
            a.jumped=(flags&4)!=0||oldFloor&&!a.grounded;
            a.landed=(flags&8)!=0||!oldFloor&&a.grounded;
            var p=goal23[a.id]=Vec23(r);
            a.velocity=Vec23(r);a.acceleration=Vec23(r);
            float heading=Number23(r,181),tilt=Number23(r,100);
            a.heat=Number23(r,250);
            if(a!=hero||first){a.yaw=heading;a.pitch=tilt;}
            if(a==hero&&first){yaw=heading;pitch=tilt;stairY=p.y+1.58f;}
            a.cameraLift=Number23(r);a.takeoff=Number23(r);a.impact=Number23(r);a.yawRate=Number23(r,1000000);
            a.pace=Number23(r);a.hit=Number23(r);a.sip=Number23(r);a.dash=Number23(r);a.cooldown=Number23(r);
            a.bombCD=Number23(r);a.cheer=Number23(r);float ads=Number23(r);
            if(a!=hero)a.model.aim01=ads;
            a.drinks=r.ReadByte();a.eliminations=r.ReadByte();a.parts=r.ReadUInt16();a.cores=r.ReadUInt16();
            for(int j=1;j<=4;j++){
                int id=r.ReadByte();
                if(id==0){if(a.Owns(j))a.RemoveGun(j);continue;}
                int rank=r.ReadByte(),rounds=r.ReadUInt16(),spare=r.ReadUInt16();
                if(id>Arsenal.Total||(Arsenal.IsMythic(id)?rank!=6:rank<1||rank>5)||(j==4)!=Arsenal.IsThrow(id))
                    throw new InvalidDataException("Gear");
                if(id!=a.WeaponId(j)||rank!=a.Grade(j))ArmSlot(a,j,id,rank);
                else supply+=Mathf.Max(0,spare-a.Reserve23(j));
                a.SyncAmmo23(j,rounds,spare);
            }
            int slot=r.ReadByte();
            if(slot>4||slot!=0&&!a.Owns(slot))throw new InvalidDataException("Inventory");
            a.weapon=slot;a.reload=Number23(r,30);a.shot=Number23(r);a.trigger=Number23(r);
            if(first||!a.alive||(a.Pos-p).sqrMagnitude>9)
                a.body.transform.SetPositionAndRotation(p,Quaternion.Euler(0,a.yaw,0));
            if(wasAlive&&!a.alive){
                a.body.enabled=false;a.model.Root.gameObject.SetActive(false);
                KnockOut(a,null);
                if(a==hero){EndExam();ClearSight();Release();}
            }
            if(a.alive)left++;
            if(!first&&a.alive){
                if(a==hero&&priorHeat-a.heat>4&&priorWeapon==Arsenal.Keris)ice=.68f;
                if(a.sip>priorSip+.2f){fx.Sound(3,a.Eye,a!=hero);if(a==hero)ice=1;}
                if(a.reload>priorReload+.1f)fx.Sound(13,a.Eye,a!=hero);
                if(a==hero&&priorWeapon!=a.WeaponId(slot)){
                    ClearSight();EndExam();
                    if(slot>0){Tell(GunName(slot)+"   /   READY",GunName(slot)+" 已装备");fx.Sound(0,a.Eye,false);}
                }
                if(a==hero&&a.cores>priorCores){fx.DropCue(false,true);Tell("CORE   +1","拾取传奇核心");}
                if(a==hero&&supply>0){supplyFlash=1;fx.Sound(18,a.Eye,false);Tell("AMMO   +"+supply,"弹药补给   +"+supply);}
                if(a==hero&&a.drinks>priorDrinks)fx.Sound(0,a.Eye,false);
            }
        }
        void ReadState23(BinaryReader r)
        {
            float nextClock=Number23(r,400),nextCountdown=Number23(r,4);
            bool done=r.ReadBoolean();
            lastWire23=Time.realtimeSinceStartup;
            // TCP is ordered. A repeated state cannot move the game forward.
            // During the countdown only the decreasing timer denotes progress.
            if(nextClock<0||nextCountdown<0)throw new InvalidDataException("Match time");
            if(received23&&(nextClock<clock||nextCountdown>countdown23||
               !done&&nextClock==clock&&nextCountdown==countdown23)){
                stale23++;
                return;
            }
            bool firstFight=countdown23!=0&&nextCountdown==0;
            clock=nextClock;countdown23=nextCountdown;
            winner23=r.ReadByte()-1;
            if(winner23>=16)throw new InvalidDataException("Winner");
            left=0;
            for(int i=0;i<16;i++)ReadActor23(r,ByWire23(i));
            ReadShop23(r);ReadWorld23(r);ReadSkills23(r);ReadFX23(r);
            if(!received23){Physics.SyncTransforms();RefreshView();CameraPose(0);}
            received23=true;states23++;stage23="received";
            lastComplete23=lastSnapshot23=Time.realtimeSinceStartup;
            if(firstFight)TraceMatch23("fight");
            if(done)Finish23();
        }
        void Smooth23(float dt)
        {
            // Smooth display only, never predict through cover or run client hits.
            float age=Mathf.Clamp(Time.realtimeSinceStartup-lastSnapshot23,0,.045f);
            foreach(var a in team){
                if(!a.alive)continue;
                float alpha=1-Mathf.Exp(-(a==hero?56:32)*dt);
                var pivot=a.body.transform;
                float y=a==hero?yaw:Mathf.LerpAngle(pivot.eulerAngles.y,a.yaw,alpha);
                var target=goal23[a.id]+a.velocity*age;
                pivot.SetPositionAndRotation(Vector3.Lerp(a.Pos,target,alpha),Quaternion.Euler(0,y,0));
            }
            Physics.SyncTransforms();
        }
    }
}
