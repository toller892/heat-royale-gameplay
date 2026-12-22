using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Swings belong to a particular wielder, never to the weapon slot.
        // Combo input starts a wind-up. Only the contact frame deals heat.
        struct SwingState19
        {
            internal int chain,step,slot;
            internal float chainEnd,recovery,contact;
            internal bool waiting;
            internal Vector3 facing;
        }
        readonly SwingState19[] blades19=new SwingState19[16];
        bool lunge19;
        void ResetBlade19()
        {
            lunge19=false;
            System.Array.Clear(blades19,0,blades19.Length);
            StopBlade19();
        }
        bool CanLunge19()=>hero.alive&&hero.IsMelee&&hero.grounded&&hero.cooldown<=0&&
            hero.sip<=0&&hero.trigger<=0&&!quickLob&&upgradeSlot==0&&scrapElapsed<=0;
        void RequestLunge19()
        {
            if(CanLunge19())lunge19=true;
            else if(hero.cooldown>0)Tell("DASH RECHARGING","突斩与冲刺共用冷却");
        }
        void StartBlade19(Actor a,Vector3 dir,int force=-1)
        {
            if(!a.alive||!a.IsMelee||a.trigger>0||a.sip>0)return;
            ref var b=ref blades19[a.id];
            if(a==hero){EndExam();ClearSight();}
            int n=force>=0?force:clock<=b.chainEnd?b.chain%3:0;
            b.waiting=true;b.slot=a.weapon;b.step=n;
            b.recovery=n==3?.8f:n==2?.72f:.48f;
            b.chain=n==3?0:n+1;b.chainEnd=clock+b.recovery+.54f;
            b.contact=clock+(n>=2?.22f:.14f);
            b.facing=Horizontal(dir).normalized;
            if(b.facing.sqrMagnitude<.5f)b.facing=a.body.transform.forward;
            // The hands have their own animation. Do not also fire the rifle recoil.
            a.trigger=b.recovery;
            a.model.Swing19(n);if(a==hero)arms.Swing19(n);
            if(EmitFX23)Cue23(Effect23.Swing,Cartridge(a,a.weapon,dir),Chest(a),default,n);
            BladeSound19(a,n,Chest(a));
        }
        void StepBlade19()
        {
            foreach(var a in team)
            {
                ref var b=ref blades19[a.id];
                if(b.chain==0&&!b.waiting)continue;
                if(!a.alive||a.weapon!=b.slot||!a.IsMelee||a.sip>0||
                    (a==hero&&(quickLob||examining!=0||scrapElapsed>0))){
                    b=default;continue;
                }
                if(!b.waiting||clock+.0001f<b.contact)continue;
                b.waiting=false;
                ResolveBlade19(a,b.step,b.facing);
            }
        }
        void ResolveBlade19(Actor a,int n,Vector3 forward)
        {
            bool spin=n==3;
            var center=Chest(a);
            var r=Cartridge(a,a.weapon,forward);
            float reach=spin?4.6f:r.range;
            float heat=n==3?32:n==2?30:n==1?20:r.heat;
            float cosine=n==2?.70f:.50f;
            bool touched=false;
            Cue23(Effect23.Cut,r,center,forward,n);
            fx.trails.Cut19(center,forward,n,reach);
            foreach(var t in team)
            {
                if(t==a||!t.alive)continue;
                Vector3 hit=Chest(t),v=hit-center;
                if(v.sqrMagnitude>reach*reach||Mathf.Abs(v.y)>1.48f)continue;
                var away=Horizontal(v).normalized;
                if(!spin&&Vector3.Dot(away,forward)<cosine)continue;
                if(!CanReach(center,hit))continue;
                if(t==hero&&a!=hero&&clock<10)continue;
                Deliver(r,t,heat);
                if(t.alive&&spin)t.Slide(away,2.1f);
                if(t.alive&&n==2)t.Slide(away,.8f);
                Cue23(Effect23.Impact,r,hit,-away,touched?0:1);
                ArsenalFX.Impact(hit,Arsenal.Keris,6,a==hero,-away);
                if(!touched)BladeSound19(a,4,hit);
                touched=true;
            }
            // Resolve soft cover last, so a cut cannot hit through intact cover.
            if(spin)
            {
                BlastCover(center,reach,a);
                if(r.count>0){
                    a.heat=Mathf.Max(36.5f,a.heat-Mathf.Min(12,6*r.count));
                    if(a==hero){ice=.68f;if(practice)rangeHeat=hero.heat;}
                }
            }
            else if(Physics.Raycast(center,forward,out var block,reach,Arena,QueryTriggerInteraction.Ignore))
            {
                if(coverByCollider.TryGetValue(block.collider,out var c))HitCover(c,block.point,forward,heat,a);
                Cue23(Effect23.Impact,r,block.point,block.normal,touched?0:1);
                ArsenalFX.Impact(block.point,90,6,a==hero,block.normal);
                if(!touched)BladeSound19(a,4,block.point);
            }
        }
    }
}
