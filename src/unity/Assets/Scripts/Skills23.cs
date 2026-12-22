using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Authority uses seat ids. A guest keeps just its own timers in local
        // slot zero. Remote effects always translate their owner via ByWire23.
        struct Cooldown23
        {
            internal float remaining,span,guard;
            internal byte reply;
        }
        readonly Cooldown23[] skills23=new Cooldown23[4];
        float skillCD12 {get=>skills23[0].remaining;set=>skills23[0].remaining=value;}
        float guard12 {get=>skills23[0].guard;set=>skills23[0].guard=value;}
        float skillSpan20 {get=>skills23[0].span;set=>skills23[0].span=value;}
        enum Refusal23:byte { Empty=1,Charging,Busy,Aim,Exposed,Star,Oracle,Changed }
        bool Guarded23(Actor a)=>(a==hero||EmitFX23&&a.id<skills23.Length)&&skills23[a.id].guard>0;
        Vector3 SkillAim23(Actor a)
        {
            Vector3 dir=Human23(a)?rays23[a.id]:Sightline(a);
            return dir.sqrMagnitude<.5f?Facing(a):dir;
        }
        bool BusySkill23(Actor a)
        {
            var shop=shops23[a.id];
            return a.Reloading||a.sip>0||a.dash>0||shop.slot!=0||shop.held>0||
                (a==hero&&quickLob)||(a.IsMelee&&a.trigger>0);
        }
        void SkillMessage23(Refusal23 reason)
        {
            switch(reason)
            {
                case Refusal23.Empty:
                    if(inBattle23)Tell("EQUIP A MYTHIC FROM AN AIRDROP","先从神话空投获取并装备神话武器");
                    else Tell("EQUIP LEGENDARY OR MYTHIC","装备传奇或神话武器后可释放技能");
                    break;
                case Refusal23.Charging:Tell("SKILL RECHARGING","技能冷却中");break;
                case Refusal23.Busy:Tell("FINISH CURRENT ACTION","当前动作结束后再释放");break;
                case Refusal23.Aim:Tell("AIM AT A VISIBLE OPPONENT","将准星移向视野内的对手");break;
                case Refusal23.Exposed:Tell("AIM AT AN EXPOSED RIVAL","请瞄准露天的对手");break;
                case Refusal23.Star:Tell("STARFALL ACTIVE","恒星仍在场，结束后再释放");break;
                case Refusal23.Oracle:Tell("APOLLO ACTIVE","阿波罗仍在场，结束后再释放");break;
                case Refusal23.Changed:Tell("WEAPON CHANGED   /   TRY AGAIN","武器已切换，请重新释放");break;
            }
        }
        bool RefuseSkill23(Actor actor,Refusal23 reason)
        {
            if(actor==hero)SkillMessage23(reason);
            else if(!Arsenal.IsMythic(skills23[actor.id].reply))skills23[actor.id].reply=(byte)reason;
            return false;
        }
        void SkillCue23(Actor actor,int id)
        {
            if(checking&&inBattle23)qaSkills23|=1<<(id-85);
            if(actor==hero&&hero.alive){
                EndExam();
                if(id!=Arsenal.Oracle)BeginPanorama20(id);
                if(id==Arsenal.Keris)ClearSight();
                if(id==88)ice=.75f;
                Tell(SkillName12(id),SkillName12(id));
            }
            if(id<=89)SkillSound12(id,actor.Eye,actor);
        }

        // TCP carries each successful cast and strike once. World-space
        // anchors are captured on the host, even for the three late bolts.
        readonly SkillPose12[] newPoses23=new SkillPose12[16];
        int poseCount23;
        void WriteSkills23(BinaryWriter w)
        {
            for(int i=0;i<skills23.Length;i++){
                ref var s=ref skills23[i];
                w.Write(s.remaining);w.Write(s.span);w.Write(s.guard);w.Write(s.reply);
                s.reply=0;
            }
            w.Write((byte)poseCount23);
            for(int i=0;i<poseCount23;i++){
                ref var p=ref newPoses23[i];
                w.Write((byte)p.owner.id);w.Write((byte)p.id);
                Vec23(w,p.from);Vec23(w,p.to);Vec23(w,p.forward);
                w.Write(p.start);w.Write(p.life);p=default;
            }
            poseCount23=0;
            WriteSun23(w);WriteApollo23(w);
        }
        void ReadSkills23(BinaryReader r)
        {
            for(int i=0;i<skills23.Length;i++){
                float leftTime=Number23(r,40),span=Number23(r,40),guard=Number23(r,3.01f);
                int reply=r.ReadByte();
                if(leftTime<0||leftTime>span||guard<0||reply>(int)Refusal23.Changed&&!Arsenal.IsMythic(reply))
                    throw new InvalidDataException("Skill state");
                if(i==self23){
                    skillCD12=leftTime;skillSpan20=span;guard12=guard;
                    if(reply>0&&!Arsenal.IsMythic(reply))SkillMessage23((Refusal23)reply);
                }
                if(Arsenal.IsMythic(reply))SkillCue23(ByWire23(i),reply);
            }
            int n=r.ReadByte();
            if(n>newPoses23.Length)throw new InvalidDataException("Skill count");
            for(int i=0;i<n;i++){
                int seat=r.ReadByte(),id=r.ReadByte();
                if(seat>=4||id<85||id>89)throw new InvalidDataException("Skill owner");
                var p=new SkillPose12{owner=ByWire23(seat),id=id,from=Site23(r),to=Site23(r),
                    forward=Vec23(r).normalized,start=Number23(r,400),life=Number23(r,4)};
                if(p.life<=0||p.start>clock+.001f)throw new InvalidDataException("Skill time");
                if(id==85||id==86)p.from=VisibleMuzzle23(p.owner,id,p.from,p.to);
                if(p.start+p.life>clock)skillCast12.Add(p);
            }
            ReadSun23(r);ReadApollo23(r);
        }
    }
}
