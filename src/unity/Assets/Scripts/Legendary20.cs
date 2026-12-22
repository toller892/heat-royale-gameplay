using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Derived from the selected tier at cast time. A delayed note, salve,
        // rocket or trap must not inherit the next weapon's power or perks.
        enum LegendHit20 { Heat, Push, Pull, Trip, Slow, Launch, Mark, Drop, Drag, Ram, Bind }
        float legendAura20;
        int legendBuff20;
        void ResetLegends20(){legendAura20=0;legendBuff20=0;}
        void StepLegends20(float dt)
        {
            if(legendBuff20==0)return;
            legendAura20=Mathf.Max(0,legendAura20-dt);
            if(!hero.alive||legendAura20<=0){ResetLegends20();return;}
            var s=Traits(hero);
            float end=clock+legendAura20;
            // Prime clears ordinary movement perks on firing. A timed cast
            // remains active for its advertised duration even after a shot.
            switch(legendBuff20)
            {
                case 4:case 30:case 72:s.swift=Mathf.Max(s.swift,end);break;
                case 6:s.quiet=Mathf.Max(s.quiet,end);break;
                case 26:s.quiet=Mathf.Max(s.quiet,end);s.swift=Mathf.Max(s.swift,end);break;
                case 25:case 39:s.updraft=Mathf.Max(s.updraft,end);break;
                case 66:Deflect20(Chest(hero),2.25f);break;
            }
            if(legendBuff20==72)s.weatherSafe=Mathf.Max(s.weatherSafe,end);
            if(legendBuff20==66||legendBuff20==72||legendBuff20==39)
            {
                float height=legendBuff20==66?.4f:1.2f;
                var p=Chest(hero)+Vector3.up*height;
                var c=SkillAccent12(legendBuff20);
                float scale=Mathf.Min(1,legendAura20*4);
                Hoop(p,scale,Op(c,.68f));
                for(int i=0;i<6;i++)
                {
                    float a=clock*3+i*1.047198f;
                    var tip=p+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*scale;
                    Beam(tip,p+Vector3.up*.24f,Op(c,.55f),2);
                }
            }
        }
        void Deflect20(Vector3 p,float radius)
        {
            foreach(var b in fruitPool)
            {
                if(b.owner==null||b.owner==hero||(p-b.previous).sqrMagnitude>radius*radius||!CanReach(p,b.previous))continue;
                ArsenalFX.Impact(b.previous,b.round.id,b.round.grade,true,Vector3.up);
                Recycle(b);
            }
        }

        // Etch a rotating open seal into the world using the existing
        // depth-tested tracer mesh. Marks stay at the origin of each beat.
        void LegendSeal20(Round08 r,Vector3 at,float radius,float life=.47f)
        {
            var p=Street(at)+Vector3.up*.035f;
            var n=4+(r.id-1)%5;
            During(life,(age,dt)=>{
                float u=age/life,fade=1-u*u;
                float range=radius*(1-Mathf.Pow(1-u,4));
                Hoop(p,range,Op(r.color,fade),.05f,4);
                Hoop(p+Vector3.up*.042f,.82f*range,Op(gold,fade*.85f),.05f,2);
                for(int i=0;i<n;i++)
                {
                    float a=(r.id%2==0?u:-u)*1.45f+i*6.283185f/n;
                    var spoke=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a));
                    var tangent=Vector3.Cross(Vector3.up,spoke);
                    var tip=p+spoke*range+Vector3.up*(u*.6f);
                    var wing=p+spoke*(range*.76f);
                    Beam(wing+tangent*.15f,tip,Op(r.color,fade),3);
                    Beam(tip,wing-tangent*.15f,Op(gold,fade),2);
                }
            });
        }
        void LegendHitTarget20(Round08 r,Actor t,Vector3 from,float heat,LegendHit20 effect)
        {
            if(t==null||t==hero||!t.alive)return;
            Vector3 at=Chest(t),normal=(at-from).normalized;
            if(normal.sqrMagnitude<.1f)normal=r.direction;
            if(heat>0)
            {
                // Direct deposit deliberately bypasses OnContact: a skill
                // never triggers a free extra bullet or fills a shot counter.
                Deposit(r.owner,t,heat,r.id,r.style,Vector3.zero,false,r.scale);
                fx.HitSound(r.id,5,at,false);
            }
            ArsenalFX.Impact(at,r.id,5,true,-normal);
            if(!t.alive)return;
            var s=Traits(t);
            switch(effect)
            {
                case LegendHit20.Push:t.Slide(normal,3);break;
                case LegendHit20.Ram:t.Slide(r.direction,2);break;
                case LegendHit20.Pull:t.Slide(-normal,Mathf.Min(3,Horizontal(at-from).magnitude));break;
                case LegendHit20.Drag:t.Slide(-r.direction,Mathf.Min(3,Horizontal(at-from).magnitude));break;
                case LegendHit20.Trip:s.root=Mathf.Max(s.root,clock+.82f);break;
                case LegendHit20.Bind:s.root=Mathf.Max(s.root,clock+1.3f);break;
                case LegendHit20.Drop:t.Descent(-8);s.frozen=Mathf.Max(s.frozen,clock+1);break;
                case LegendHit20.Slow:s.frozen=Mathf.Max(s.frozen,clock+1);break;
                case LegendHit20.Launch:t.KickUp(1.45f);break;
                case LegendHit20.Mark:Beacon(t,r.color,4);Ping(at,r.color,4,true);break;
            }
        }
        // Tight aim assistance only for named lock-on techniques. It cannot
        // find targets through walls, stalls, closed windows or smoke.
        Actor LegendLock20(Vector3 at,Vector3 dir,float range,bool hottest)
        {
            Actor best=null;float score=float.MaxValue;
            foreach(var t in team)
            {
                if(t==hero||!t.alive)continue;
                var delta=Chest(t)-at;
                float angle=Vector3.Angle(dir,delta);
                if(angle>(hottest?46:16)||delta.sqrMagnitude>range*range||!CanReach(at,Chest(t))||Obscured(at,Chest(t)))continue;
                float q=hottest?-t.heat:angle+.075f*delta.magnitude;
                if(q<score){score=q;best=t;}
            }
            return best;
        }

        bool LegendCast20(int id,Vector3 eye,Vector3 dir)
        {
            if(id<1||id>Arsenal.Count||hero.WeaponId(hero.weapon)!=id||hero.Grade(hero.weapon)!=5)return false;
            var r=Cartridge(hero,hero.weapon,dir);
            r.muzzle=LaunchTip19(hero);
            bool thrown=Arsenal.IsThrow(id);
            if(!CanReach(eye,r.muzzle))r.muzzle=eye;
            var at=Chest(hero);
            var front=Horizontal(dir).normalized;
            if(front.sqrMagnitude<.1f)front=hero.body.transform.forward;
            var right=Vector3.Cross(Vector3.up,front);
            bool needLock=id==2||id==6||id==8||id==19||id==21||id==28||id==32||id==35||id==40||id==65||id==74||id==81;
            float reach=id>=31&&id<=40||id==83?Mathf.Min(95,r.range):
                id>=11&&id<=20?12:thrown?Mathf.Min(24,r.range):Arsenal.IsDevice(id)?13:30;
            var aim=eye+dir*reach;
            Cover cover=null;
            if(Trace(new Ray(eye,dir),hero,reach,out var h,out var struck))
            {
                aim=struck!=null?Chest(struck):h.point+h.normal*.105f;
                coverByCollider.TryGetValue(h.collider,out cover);
            }
            Actor target=null;
            if(needLock)
            {
                target=LegendLock20(eye,dir,reach,id==74);
                if(target==null)
                {
                    Tell("AIM AT A VISIBLE RIVAL","请将准星移向可见的对手");
                    return false;
                }
                aim=Chest(target);
            }
            // Cast animation and audio start only after target validation.
            hero.trigger=Mathf.Max(hero.trigger,.16f);
            hero.shot=1;
            fx.FireSound(id,5,eye,false);
            LegendSeal20(r,hero.Pos+Vector3.up*.2f,1.5f);
            if(thrown)
            {
                hero.model.QuickLob();arms.QuickLob();
                LobPlan19(hero,dir,reach,out var start,out var goal,out var time);
                // Sweep the same arc as normal throws. Stop at the first
                // awning or wall. Switching gear does not move the payload.
                Vector3 prev=start;bool spent=false;
                During(time,(age,dt)=>{
                    if(spent)return;
                    float u=Mathf.Clamp01(age/time);
                    var p=LobPoint19(start,goal,time,u);
                    var step=p-prev;
                    bool blocked=Trace(new Ray(prev,step.normalized),r.owner,step.magnitude+.002f,out var hit,out var victim);
                    if(blocked)p=victim!=null?Chest(victim):hit.point+hit.normal*.1f;
                    Beam(prev,p,r.color,6,.135f);Hoop(p,.23f,gold,.07f,4);prev=p;
                    if(!blocked&&u<.9999f)return;
                    spent=true;
                    PlayLegend20(r,at,eye,p,front,right,null,null);
                });
                return true;
            }
            PlayLegend20(r,at,eye,aim,front,right,target,cover);
            return true;
        }
    }
}
