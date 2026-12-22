using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        sealed class Fruit
        {
            internal Transform root; internal Actor owner;
            internal Vector3 start,goal,previous;
            internal float flight,time,power,roll,hop;
            internal int trail;
            internal Round08 round;
            internal bool rolling,hopped;
        }
        readonly List<Fruit> fruitPool=new List<Fruit>();
        void ClearBombs()
        {
            lens.prowl=lens.glare=lens.dew=0;
            ClearFlights();
            foreach(var b in fruitPool)Recycle(b);
            foreach(var m in machines)if(m.root)Destroy(m.root.gameObject);
            machines.Clear();pulses.Clear();veils.Clear();ClearSkills12();
            System.Array.Clear(intel,0,intel.Length);
            System.Array.Clear(traits,0,traits.Length);
            heldTrigger=reeling=false;charge=chargeExpiry=0;chargeGun=0;
            foreach(var a in team)a.weaponMove=1;
        }
        void Recycle(Fruit b){if(b.owner!=null)fx.trails.EndFlight(b.trail,b.previous);b.owner=null;if(b.root)b.root.gameObject.SetActive(false);}
        // The thrown object and the HUD share a release point and one
        // trajectory. A quick throw has no held prop yet, so use the hand's
        // release offset, with a clearance check before moving away from eye.
        void LobPlan19(Actor a,Vector3 direction,float reach,out Vector3 start,out Vector3 goal,out float flight)
        {
            var ray=new Ray(a.Eye,direction);
            start=a.Eye;
            goal=Trace(ray,a,reach,out var h,out _)?h.point:ray.GetPoint(reach);
            Vector3 release=Quaternion.LookRotation(direction)*new Vector3(.43f,-.267f,.76f);
            if((a==hero||Human23(a))&&a.weapon==4)
            {
                var held=LaunchTip19(a)-start;
                if(held.sqrMagnitude<2.25f&&Vector3.Dot(held,direction)>.08f)release=held;
            }
            if((goal-start).sqrMagnitude>2.25f&&!Trace(new Ray(start,release.normalized),a,release.magnitude+.08f,out _,out _))
                start+=release;
            flight=Mathf.Max(.18f,Vector3.Distance(goal,a.Eye)/24f);
        }
        static Vector3 LobPoint19(Vector3 start,Vector3 goal,float flight,float t)
            =>Vector3.Lerp(start,goal,t)+Vector3.up*(4*t*(1-t)*Mathf.Min(1,flight*1.7f));

        void Launch(Actor a,Vector3 direction)
        {
            if(!a.Owns(4))return;
            var r=Cartridge(a,4,direction);
            Fruit b=null;
            foreach(var candidate in fruitPool)
            {
                if(candidate.owner!=null)continue;
                b=candidate;
                if(candidate.round.id==r.id&&candidate.round.grade==r.grade)break;
            }
            if(b==null){b=new Fruit();fruitPool.Add(b);}
            if(!b.root||b.round.id!=r.id||b.round.grade!=r.grade)
            {
                if(b.root)Destroy(b.root.gameObject);
                b.root=ArsenalArt.Spawn(transform,r.id,r.grade);
                Art.Layer(b.root,10);b.root.localScale*=.82f;
            }
            a.shot=1;a.bombCD=Arsenal.Level(r.id,r.grade).interval;
            b.round=r;b.owner=a;b.power=a.PowerScale;b.root.gameObject.SetActive(true);
            b.rolling=b.hopped=false;b.roll=b.hop=0;
            LobPlan19(a,direction,r.range,out b.start,out b.goal,out b.flight);
            b.root.position=b.previous=b.start;
            b.time=0;
            b.trail=BeginFlight23(r,b.start,false);
            Cue23(Effect23.Fire,r,a.Eye);
            fx.FireSound(r.id,r.grade,a.Eye,!r.Local);
        }
        void UpdateBombs(float dt)
        {
            PulseTick(dt);MachineTick(dt);TickFlights(dt);PreviewAbility();
            foreach(var b in fruitPool)
            {
                if(b.owner==null)continue;
                Round08 r=b.round;
                b.time=Mathf.Min(1,b.time+dt/b.flight);
                Vector3 point=LobPoint19(b.start,b.goal,b.flight,b.time);
                if(b.rolling)
                {
                    b.roll+=dt;
                    var next=b.previous+Horizontal(r.direction).normalized*dt*10;
                    point=Street(next+Vector3.up*.22f)+Vector3.up*.26f;
                    float t=Mathf.Clamp01((b.roll-b.hop)/.61f);
                    if(b.hopped&&t<1)point.y=Street(b.goal).y+.26f+7*t*(1-t);
                    if(r.Epic)RevealDevices(point,3,2,b.owner);
                }
                Vector3 d=point-b.previous;
                bool hit=Trace(new Ray(b.previous,d.normalized),b.owner,d.magnitude+.02f,out var wall,out _);
                if(hit)point=wall.point-d.normalized*.085f;
                b.root.SetPositionAndRotation(point,Quaternion.Euler(570*b.time,720*b.time,b.roll*320));
                if(r.id==52&&b.time>.5f)
                {
                    Vector3 prev=Street(b.previous),p=Street(point);
                    During(2,(age,step)=>{
                        Beam(prev,p,r.color,18);
                        foreach(var t in team)
                        {
                            if(!t.alive||!t.grounded||ToSegment(t.Pos,p,prev)>.84f)continue;
                            if(t==r.owner){if(r.Gold)Traits(t).swift=Mathf.Max(Traits(t).swift,clock+.06f);continue;}
                            if(r.Seen(t))continue;
                            Deliver(r,t,r.heat);
                            if(r.Epic)Footprints(t,r.color,1.5f);
                        }
                    });
                }
                if(r.id==59&&r.Epic&&r.Local)Hoop(Street(point),3,r.color);
                b.previous=point;
                fx.trails.AdvanceFlight(b.trail,point,b.start,1);
                if(!hit&&(b.rolling?b.roll<1.2f:b.time<1))continue;
                if(r.id==55&&!b.rolling)
                {
                    b.rolling=true;b.goal=Street(point);b.previous=b.goal+Vector3.up*.26f;continue;
                }
                Cover obstacle=null;
                if(hit)coverByCollider.TryGetValue(wall.collider,out obstacle);
                Detonate(r,point,obstacle);
                Recycle(b);
            }
        }
        void Explosion(Round08 r,Vector3 p,bool heavy=true)
        {
            if(heavy){Cue23(Effect23.Blast,r,p);BlastImpact(p);fx.blasts.Detonate(p,true);fx.Sound(12,p,true);}
            Impact23(r,p,-r.direction);
        }
        void Splash(Round08 r,Vector3 p,float radius,bool falloff=false,bool blast=false)
        {
            foreach(var t in team)
            {
                if(!t.alive||r.Seen(t)||t==r.owner&&r.id!=84)continue;
                var to=Chest(t);
                float dist=Vector3.Distance(p,to);
                if(dist>radius||!CanReach(p,to))continue;
                float heat=r.id==84?Mathf.Lerp(r.heat,9,Mathf.SmoothStep(0,1,(dist-1)/3.9f)):
                    falloff?Mathf.Lerp(r.heat,r.heat*.24f,dist/radius):r.heat;
                Deliver(r,t,t==r.owner?heat*.35f:heat,blast?to-p:Vector3.zero);
            }
            if(blast)Disrupt(p,radius,0,null);
        }
        void Detonate(Round08 r,Vector3 p,Cover obstacle)
        {
            var floor=Street(p);var a=r.owner;
            var axis=Horizontal(r.direction).normalized;
            if(axis.sqrMagnitude<.01f)axis=Vector3.forward;
            Vector3 side=Vector3.Cross(Vector3.up,axis);
            Explosion(r,p,r.id==84||r.id==59||r.id==55);
            switch(r.id)
            {
                case 51:
                    During(.84f,(age,dt)=>{
                        float radius=4*age/.84f;
                        Hoop(floor+Vector3.up*.065f,radius,r.color,.08f,6);
                        foreach(var t in team)
                        {
                            if(!t.alive||r.Seen(t))continue;
                            float d=Horizontal(t.Pos-floor).magnitude;
                            if(t==a)
                            {
                                if(r.Gold&&t.jumped&&d<1)Traits(t).updraft=clock+.6f;
                                continue;
                            }
                            if(Mathf.Abs(d-radius)>.36f||!CanReach(floor,Chest(t)))continue;
                            if(Mathf.Abs(t.Pos.y-floor.y)<.28f&&t.grounded)Deliver(r,t,r.heat);
                            else if(r.Epic&&!t.grounded&&t.Pos.y-floor.y<1.75f)Footprints(t,r.color,1);
                        }
                    });
                    break;
                case 52:break;
                case 53:
                    if(r.Gold&&r.Local&&heldTrigger)axis=Horizontal(Sightline(a)).normalized;
                    for(int j=0;j<5;j++)
                    {
                        float angle=r.Epic&&r.ads?-90+j*45:j*72;
                        var point=floor+Quaternion.AngleAxis(angle,Vector3.up)*axis*3;
                        if(!CanReach(floor,point))continue;
                        Hoop(point,1.64f,r.color,.55f);Explosion(r,point,false);
                        Splash(r,point+Vector3.up*.65f,1.68f);
                    }
                    fx.Sound(12,p,true);break;
                case 54:
                    if(r.Epic&&obstacle!=null)Hint(a,obstacle.life+" HP",obstacle.life+" 耐久",.8f);
                    BeaconPoint(p,r.color,.8f);
                    Later(.8f,()=>{
                        Explosion(r,p);
                        Splash(r,p,3.9f);
                        BlastCover(p,3.9f,a);BlastCover(p,3.9f,a);
                        if(r.Gold&&obstacle!=null&&obstacle.life<=0)Smoke(floor,1.65f,2,r.color);
                    });
                    break;
                case 55:Splash(r,p,3.8f,true,true);BlastCover(p,3.8f,a);break;
                case 56:
                    Smoke(floor,3.2f,2,r.color);
                    bool inFog=false,decoy=false;
                    During(2,(age,dt)=>{
                        var d=a.Pos-floor;
                        if(d.sqrMagnitude<10.24f)
                        {
                            inFog=true;
                            if(r.Epic&&r.Local)Beam(Chest(a),floor+Vector3.up+Horizontal(d).normalized*3.2f,snow,6);
                        }
                        else if(inFog&&r.Gold&&!decoy)
                        {
                            decoy=true;
                            var exit=floor-d.normalized*3;
                            fx.Step(exit,true,1,1);Later(.3f,()=>fx.Step(exit,true,-1,1));Later(.63f,()=>fx.Step(exit,true,1,1));
                        }
                    });
                    Later(2,()=>{Explosion(r,p);Splash(r,floor+Vector3.up,3.2f);});
                    break;
                case 57:
                    var offset=(r.Epic&&r.ads?axis:side)*1.83f;
                    Vector3 left=floor-offset+Vector3.up*.48f,right=floor+offset+Vector3.up*.48f;
                    if(CanReach(floor,left)){Explosion(r,left);Splash(r,left,2.17f);}
                    Hoop(right,2.1f,r.color,.6f);
                    if(r.Gold)During(.6f,(age,dt)=>{
                        var across=Vector3.Cross(Vector3.up,offset).normalized*2;
                        fx.trails.Signal(floor-across,floor+across,Op(snow,.82f),.81f,.04f,0,true);
                        foreach(var t in team)
                            if(t!=a&&t.alive&&ToSegment(t.Pos,floor-across,floor+across)<.45f)
                                t.Slide(-t.velocity,1);
                    });
                    Later(.6f,()=>{if(CanReach(floor,right)){Explosion(r,right);Splash(r,right,2.17f);}});
                    break;
                case 58:
                    During(.7f,(age,dt)=>{
                        Hoop(floor,Mathf.Lerp(3,1,age/.7f),r.color,.08f);
                        int n=0;
                        foreach(var t in team)
                        {
                            var d=floor-t.Pos;
                            if(!t.alive||t==a||d.sqrMagnitude>9||!CanReach(floor,Chest(t)))continue;
                            n++;if(d.sqrMagnitude>.13f)t.Slide(d,.46f);
                        }
                        if(r.Epic&&n>0)Hint(a,"PULL  × "+n,"卷入  × "+n,.3f);
                    });
                    Later(.7f,()=>{
                        Splash(r,floor+Vector3.up,1);Explosion(r,p);
                        if(r.Gold&&r.count>=2)
                            foreach(var t in team)if(r.Seen(t))t.Slide(t.Pos-floor,1.3f);
                    });
                    break;
                case 59:
                    if(p.y-floor.y>2&&r.Gold)Disrupt(p,3,1.5f,a);
                    Splash(r,p,3,false,true);BlastCover(p,3,a);break;
                case 60:
                    bool ended=false;
                    During(r.Gold?3.5f:2f,(age,dt)=>{
                        if(ended)return;
                        float h=Mathf.Min(6,age*3);
                        var head=floor+Vector3.up*h;
                        if(!CanReach(floor,head)){ended=true;return;}
                        Hoop(head,.42f,r.color);
                        Beam(head,head+Vector3.up*.46f,r.color,17);
                        for(int i=-1;i<=1;i++)Beam(head+side*i*.22f,head+side*i*.29f-Vector3.up*.56f,r.color,3);
                        if(h<=2)return;
                        float best=81;Actor target=null;
                        foreach(var t in team)
                        {
                            float d=(Chest(t)-head).sqrMagnitude;
                            if(t.alive&&t!=a&&d<best&&CanReach(head,Chest(t))){best=d;target=t;}
                        }
                        if(best<=4){Splash(r,head,2);Explosion(r,head);ended=true;}
                        else if(r.Epic&&target!=null)Beam(head,head+(Chest(target)-head).normalized*.72f,r.color,4);
                    });
                    break;
                case 84:
                    Splash(r,p,4.9f,true,true);
                    bool struck=obstacle!=null&&obstacle.life>0;
                    BlastCover(p,4.9f,a);
                    if(r.Gold&&struck&&obstacle.life<=0)
                    {
                        int sounded=0;
                        During(2,(age,dt)=>{
                            for(int i=-1;i<=1;i+=2)
                            {
                                var shell=floor+side*(age*2.5f*i);
                                Hoop(shell,.19f,r.color);
                                foreach(var t in team)
                                    if(t!=a&&t.alive&&(sounded&1<<t.id)==0&&(t.Pos-shell).sqrMagnitude<1)
                                    {sounded|=1<<t.id;fx.Sound(19,shell,true);}
                            }
                        });
                    }
                    break;
            }
        }
    }
}
