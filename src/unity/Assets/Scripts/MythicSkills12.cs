using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Cooldown follows the player, never the slot, so swapping or salvaging cannot reset it.
        bool requestSkill12;
        bool SkillBusy12=>BusySkill23(hero);
        float SkillCooldown12(int id)=>id==Arsenal.Oracle?(practice?26.2f:38f):id==Arsenal.Solar?(practice?10f:32f):practice?4f:id<=Arsenal.Count?12f:16f;
        int SkillId12()=>SkillId12(hero);
        int SkillId12(Actor actor)
        {
            if(actor==null||!actor.alive||!actor.armed||actor.Grade(actor.weapon)<5)return 0;
            int id=actor.WeaponId(actor.weapon);
            return (Arsenal.IsMythic(id)&&actor.Grade(actor.weapon)==6)||(!inBattle23&&id>0&&id<=Arsenal.Count&&actor.Grade(actor.weapon)==5)?id:0;
        }
        string SkillName12(int id)=>id switch {
            85=>T("Dragon Rush","赤龙破阵"),86=>T("Frost Moon","霜月结界"),87=>T("Triple Thunder","天雷三响"),
            88=>T("Tidal Surge","星鲸回潮"),89=>T("Plume Guard","孔雀羽屏"),90=>T("Tide Cut","回澜斩"),
            92=>T("Apollo’s Wrath","神罚之焰"),91=>T("Starfall","恒星降临"),_=>id>0&&id<=84?LegendName20(id):""};
        string SkillDescription12(int id)=>id switch {
            85=>T("Rush 18 m and shatter cover","火龙直冲18米，击碎掩体"),
            86=>T("Slow a 4.5 m zone for 3.6s","冰域持续3.6秒，减速升温"),
            87=>T("Lock on and strike 3 times","锁定准星附近目标，落雷三次"),
            88=>T("Cool 18°C and repel nearby foes","降温18°C，震退6米内对手"),
            90=>T("4.6 m spin. Cool 6°C per hit, max 12°C","旋斩 4.6 米，每命中一人降 6°C，最多 12°C"),
            89=>T("Take 60% less hit heat for 3s","3秒内受到的攻击热量降低60%"),
            92=>T("5 fireballs · 4s apart · 5s burn","每隔 4 秒投一颗，共 5 颗，灼烧 5 秒"),
            91=>T("10s sun · 4°C/s outside · 3s immunity","恒星 10 秒，室外每秒 +4°C，自身免疫 3 秒"),_=>id>0&&id<=84?LegendDescription20(id):""};
        void ClearSkills12()
        {
            ResetApollo21();ResetBlade19();ResetSun20();ResetLegends20();ClearPanorama20();
            System.Array.Clear(skills23,0,skills23.Length);
            System.Array.Clear(newPoses23,0,newPoses23.Length);
            poseCount23=0;requestSkill12=false;
            skillCast12.Clear();StopSkillSound12();
        }
        void AdvanceSkills12(float dt)
        {
            StepLegends20(dt);
            for(int i=0;i<(inBattle23?skills23.Length:1);i++){
                ref var s=ref skills23[i];
                s.remaining=s.remaining<=dt+.0001f?0:s.remaining-dt;
                s.guard=s.guard<=dt+.0001f?0:s.guard-dt;
            }
        }
        bool CastSkill12()=>CastSkill23(hero);
        bool CastSkill23(Actor owner,int requested=-1,bool busy=false)
        {
            if(phase!=Phase.Fight||flying||armoryOpen||Guest23||!owner.alive||
                (owner!=hero&&!Human23(owner))||inBattle23&&(countdown23!=0||finished23))return false;
            int id=SkillId12(owner);
            if(id==0)return RefuseSkill23(owner,Refusal23.Empty);
            if(requested>=0&&id!=requested)return RefuseSkill23(owner,Refusal23.Changed);
            ref var state=ref skills23[owner.id];
            if(state.remaining>0)return RefuseSkill23(owner,Refusal23.Charging);
            if(busy||BusySkill23(owner))return RefuseSkill23(owner,Refusal23.Busy);
            if(inBattle23&&id==91&&starAge20>=0)return RefuseSkill23(owner,Refusal23.Star);
            if(inBattle23&&id==92&&oracleAge21>=0)return RefuseSkill23(owner,Refusal23.Oracle);
            // Later motion packets must not change the crosshair at the C edge.
            Vector3 eye=owner.Eye,dir=requested>=0?controls23[owner.id].castAim:SkillAim23(owner);
            Actor focus=id==87?ThunderTarget12(eye,dir,owner):id==92?SelectOracle21(eye,dir,owner):null;
            if(id==92&&focus==null)return RefuseSkill23(owner,Refusal23.Exposed);
            if(id==87&&focus==null)return RefuseSkill23(owner,Refusal23.Aim);
            if(id<=Arsenal.Count){
                if(!LegendCast20(id,eye,dir))return false;
                EndExam();skillSpan20=skillCD12=SkillCooldown12(id);
                Tell(SkillName12(id),SkillName12(id));return true;
            }
            state.span=state.remaining=SkillCooldown12(id);
            if(EmitFX23)state.reply=(byte)id;
            SkillCue23(owner,id);
            if(id==92){InvokeApollo21(focus,owner);return true;}
            if(id==Arsenal.Solar){SummonSun20(owner);return true;}
            if(id==Arsenal.Keris){StartBlade19(owner,dir,3);return true;}
            owner.trigger=Mathf.Max(owner.trigger,.16f);
            owner.shot=1;
            float scale=owner.PowerScale;
            var muzzle=LaunchTip19(owner);
            switch(id)
            {
                case 85: DragonRush12(owner,eye,muzzle,dir,scale);break;
                case 86: FrostMoon12(owner,eye,muzzle,dir,scale);break;
                case 87:
                    for(int i=0;i<3;i++){
                        int beat=i;
                        Later(.04f+beat*.38f,()=>{
                            if(!owner.alive)return;
                            var victim=focus;
                            if(!victim.alive||(victim.Eye-eye).sqrMagnitude>32*32||!CanReach(eye,Chest(victim)))
                                victim=ThunderTarget12(eye,dir,owner);
                            if(victim==null)return;
                            var hit=Chest(victim);
                            SkillVisual12(owner,87,eye,hit,dir,.43f);
                            Deposit(owner,victim,11,87,Arsenal.Style(87),Vector3.zero,false,scale);
                        });
                    }
                    break;
                case 88:
                    owner.heat=Mathf.Max(36.5f,owner.heat-18);
                    if(practice)rangeHeat=owner.heat;
                    Vector3 center=Chest(owner);
                    SkillVisual12(owner,88,eye,Street(center),dir,.75f);
                    foreach(var a in team){
                        if(a==owner||!a.alive)continue;
                        var d=Chest(a)-center;
                        if(d.sqrMagnitude>36||!CanReach(center,Chest(a)))continue;
                        Deposit(owner,a,8,id,Arsenal.Style(id),d,false,scale);
                        if(a.alive)a.Slide(d,Mathf.Lerp(4.8f,2,d.magnitude/6));
                    }
                    break;
                case 89:
                    state.guard=3;
                    SkillVisual12(owner,89,eye,Chest(owner),dir,state.guard);
                    break;
            }
            return true;
        }
        Actor ThunderTarget12(Vector3 origin,Vector3 direction,Actor owner)
        {
            Actor choice=null;
            float best=999;
            foreach(var a in team){
                if(a==owner||!a.alive)continue;
                Vector3 v=Chest(a)-origin;
                float dist=v.magnitude,angle=Vector3.Angle(direction,v);
                if(dist>30||angle>21||!CanReach(origin,Chest(a)))continue;
                float score=angle+dist*.14f;
                if(score<best){best=score;choice=a;}
            }
            return choice;
        }
        void DragonRush12(Actor owner,Vector3 origin,Vector3 muzzle,Vector3 dir,float scale)
        {
            const float duration=.65f;
            bool wall=Physics.Raycast(origin,dir,out var hit,18,Arena,QueryTriggerInteraction.Ignore);
            float length=wall?Mathf.Max(.01f,hit.distance-.06f):18;
            var stop=origin+dir*length;
            SkillVisual12(owner,85,muzzle,stop,dir,duration);
            int touched=0;float tail=0;
            During(duration,(age,dt)=>{
                float head=length*Mathf.Clamp01(age/duration);
                foreach(var a in team){
                    if(a==owner||!a.alive||(touched&(1<<a.id))!=0)continue;
                    var v=Chest(a)-origin;
                    float z=Vector3.Dot(v,dir);
                    if(z<0||z>length+.05f)continue;
                    var delta=v-dir*Mathf.Clamp(z,tail,head);
                    if(delta.sqrMagnitude>1.9f*1.9f||!CanReach(origin,Chest(a)))continue;
                    touched|=1<<a.id;
                    Deposit(owner,a,29,85,Arsenal.Style(85),dir,false,scale);
                }
                tail=head;
                if(age<duration-.0001f)return;
                if(wall&&coverByCollider.TryGetValue(hit.collider,out var cover)&&cover.life>0)
                    HitCover(cover,stop,dir,cover.full,owner);
                BlastCover(stop,2.4f,owner);
            });
        }
        void FrostMoon12(Actor owner,Vector3 eye,Vector3 muzzle,Vector3 dir,float scale)
        {
            var at=eye+dir*26;
            if(Trace(new Ray(eye,dir),owner,26,out var hit,out var victim))
                at=victim!=null?Chest(victim):hit.point+hit.normal*.18f;
            var ground=Street(at);
            var center=ground+Vector3.up*.63f;
            SkillVisual12(owner,86,muzzle,ground,dir,3.6f);
            int beat=0;
            During(3.6f,(age,dt)=>{
                bool pulse=beat<6&&age>=beat*.6f;
                if(pulse)beat++;
                foreach(var a in team){
                    if(a==owner||!a.alive)continue;
                    var v=a.Pos-ground;
                    if(Mathf.Abs(v.y)>1.75f||v.x*v.x+v.z*v.z>20.25f||!CanReach(center,Chest(a)))continue;
                    var traits=Traits(a);
                    traits.frozen=Mathf.Max(traits.frozen,clock+.13f);
                    if(pulse)Deposit(owner,a,4,86,Arsenal.Style(86),Vector3.zero,false,scale);
                }
            });
        }
    }
}
