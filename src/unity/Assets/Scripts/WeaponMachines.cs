using UnityEngine;
using System.Collections.Generic;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        sealed class Machine
        {
            internal Round08 r;
            internal Vector3 p,front;
            internal Transform root;
            internal float began,until,next,paused,walk,lit,detonate;
            internal bool spent,extra;
            internal readonly float[] dwell=new float[16];
            internal Actor owner=>r.owner;
            internal Vector3 body=>p+Vector3.up*.29f;
            internal Vector3 right=>Vector3.Cross(Vector3.up,front);
        }
        readonly List<Machine> machines=new List<Machine>(32);
        void RevealDevices(Vector3 p,float radius,float duration,Actor owner)
        {
            if(owner!=hero)return;
            foreach(var m in machines)
                if(m.owner!=owner&&!m.spent&&(m.p-p).sqrMagnitude<radius*radius)
                    m.lit=Mathf.Max(m.lit,clock+duration);
        }
        void Disrupt(Vector3 p,float radius,float time,Actor except)
        {
            foreach(var m in machines)
            {
                if(m.owner==except||m.spent||(m.body-p).sqrMagnitude>radius*radius||!CanReach(p,m.body))continue;
                if(time<=0)DestroyMachine(m);
                else m.paused=clock+time;
            }
        }
        void DestroyMachine(Machine m)
        {
            if(m.spent)return;
            m.spent=true;if(m.root)m.root.gameObject.SetActive(false);
            Impact23(m.r,m.body,-m.r.direction,false);
        }
        bool Intercept(Round08 r,Vector3 start,Vector3 end,out Vector3 point)
        {
            point=end;
            Machine found=null;
            bool shield=false;
            foreach(var m in machines)
            {
                if(m.spent)continue;
                bool block=m.r.id==66&&m.paused<=clock&&Vector3.Dot(start-m.p,m.front)>0&&Vector3.Dot(end-start,m.front)<0;
                var center=block?m.p+Vector3.up*1.07f:m.body;
                if(ToSegment(center,start,point)>(block?1.21f:.39f))continue;
                shield=block;found=m;point=center;
            }
            if(found==null)return false;
            var b=found;
            DestroyMachine(b);
            if(shield)
            {
                foreach(var t in team)
                {
                    var d=t.Pos-b.p;
                    if(t==b.owner||!t.alive||d.sqrMagnitude>4||Vector3.Dot(d,b.front)<0||!CanReach(b.body,Chest(t)))continue;
                    Deliver(b.r,t,b.r.heat);
                }
                if(b.r.Epic)Beam(b.body,b.body+(start-b.body).normalized,b.r.color,5,1);
                if(b.r.Gold&&Arsenal.IsScope(r.id))Smoke(b.p,1.21f,2,b.r.color);
            }
            return true;
        }
        void Deploy(Round08 r)
        {
            var a=r.owner;
            var ray=new Ray(a.Eye,r.direction);
            bool hit=Trace(ray,a,r.range,out var h,out _);
            var target=hit?h.point-r.direction*.16f:ray.GetPoint(r.range);
            var p=Street(target);
            if(!CanReach(a.Eye,p+Vector3.up*.32f))
            {
                // A deployment must never materialise inside a wall or behind cover.
                for(float d=Mathf.Min(r.range,Vector3.Distance(a.Eye,target));d>0;d-=.4f)
                {
                    p=Street(ray.GetPoint(d));
                    if(CanReach(a.Eye,p+Vector3.up*.32f))break;
                }
            }
            if(!Physics.Raycast(p+Vector3.up*.32f,Vector3.down,.55f,Arena))
            {Impact23(r,target,-r.direction,false);return;}
            int count=0;Machine first=null;
            foreach(var existing in machines)
            {
                if(existing.spent||existing.owner!=a)continue;
                if(first==null)first=existing;
                count++;
                if(r.id==65&&r.Gold&&existing.r.id==65&&!existing.extra)
                {
                    existing.front=Horizontal(target-existing.p).normalized;
                    existing.extra=true;
                }
            }
            if(count>=2)DestroyMachine(first);
            var m=new Machine{r=r,p=p,began=clock,until=clock+8,front=Horizontal(r.direction).normalized};
            if(m.front.sqrMagnitude<.02f)m.front=Vector3.forward;
            MachineModel23(m);
            m.root.SetPositionAndRotation(p,Quaternion.LookRotation(m.front));
            machines.Add(m);
            TraceFX(r,r.muzzle,m.body,true);
            m.next=clock+(r.id==69?1.5f:2f);
        }
        void MachineModel23(Machine m)
        {
            var r=m.r;
            m.root=Art.Group(transform,"Deployable "+r.id);
            Art.Cylinder(m.root,"Pad",Vector3.up*.048f,new Vector3(.76f,.08f,.76f),"192844");
            Art.Cylinder(m.root,"Emitter",Vector3.up*.109f,new Vector3(.63f,.084f,.63f),Arsenal.Get(r.id).color);
            Art.Cylinder(m.root,"Sensor",Vector3.up*.19f,new Vector3(.33f,.09f,.33f),"FFF1AE");
            var body=ArsenalArt.Spawn(m.root,r.id,r.grade);
            body.localScale*=.41f;
            body.localPosition=new Vector3(0,.38f,-.23f);
            Art.Layer(m.root,10);
        }
        void MachineTick(float dt)
        {
            for(int i=machines.Count-1;i>=0;i--)
            {
                var m=machines[i];
                if(m.spent||m.until<=clock||!m.owner.alive)
                {Destroy(m.root.gameObject);machines.RemoveAt(i);continue;}
                var r=m.r;var a=m.owner;
                var c=r.color;
                if(m.lit>clock)Ping(m.p,coral,.12f);
                if(m.paused>clock){Hoop(m.p,.53f,snow);continue;}
                float age=clock-m.began;
                Vector3 cross=m.p+Vector3.up*.89f;
                Vector3 dir=Quaternion.Euler(0,age*120*(r.Epic&&r.ads?-1:1),0)*m.front;
                float ceiling=Physics.Raycast(m.p,Vector3.up,out var h,4,Arena)?h.distance:4;
                float radius=r.id==63?4:r.id==70?3:r.id==62?.83f:r.id==69?.72f:r.id==65?.75f:2;
                switch(r.id)
                {
                    case 61:Beam(cross-m.right,cross+m.right,c,5);break;
                    case 65:
                        if(m.walk<6)
                        {
                            float d=dt*2.45f;
                            var next=m.p+m.front*d;
                            if(CanReach(m.body,m.body+m.front*(d+.31f)))
                            {m.walk+=d;m.p=Street(next+Vector3.up*.21f);m.root.position=m.p;}
                            else m.walk=6;
                            if(r.Epic)RevealDevices(m.p+m.front,1.55f,.32f,a);
                        }
                        break;
                    case 66:
                        fx.trails.Signal(m.p-m.right*1.13f,m.p+m.right*1.13f,Op(c,.48f),2.17f,.035f,0,true);
                        Beam(m.p-m.right*1.13f+Vector3.up*2.17f,m.p+m.right*1.13f+Vector3.up*2.17f,c,4);
                        continue;
                    case 67:
                        var end=m.p+dir*3;
                        Beam(m.p,end,c,6);
                        if(r.Gold&&!m.extra)
                        {
                            foreach(var other in machines)
                            {
                                if(other==m||other.spent||other.r.id!=67)continue;
                                var otherDir=Quaternion.Euler(0,(clock-other.began)*120*(other.r.Epic&&other.r.ads?-1:1),0)*other.front;
                                var segment=other.p+otherDir*3;
                                for(int j=1;j<=8;j++)
                                {
                                    var spot=Vector3.Lerp(m.p,end,j/8f);
                                    if(ToSegment(spot,other.p,segment)>.22f)continue;
                                    m.extra=true;
                                    foreach(var t in team)if(t!=a&&t.alive&&(t.Pos-spot).sqrMagnitude<=4&&CanReach(spot,t.Eye))Beacon(t,c,1);
                                    break;
                                }
                            }
                        }
                        break;
                    case 68:
                        Ghost(m.p,Op(c,.68f),.034f);
                        if(r.Epic&&clock>=m.next)
                        {
                            Beam(cross,cross+Traits(a).facing*3,c,6,.18f);
                            Cue23(Effect23.Fire,r,cross,default,2);
                            fx.FireSound(r.id,r.grade,cross,true);m.next=clock+2;
                        }
                        if(r.Gold&&a.dash>0&&!m.extra&&(a.Pos-m.p).sqrMagnitude<16)
                        {m.extra=true;var p=m.p;var d=-a.dashDirection;During(.52f,(t,step)=>Ghost(p+d*t*5,Op(c,.57f),.08f));}
                        break;
                    case 69:
                        if(clock<m.next)continue;
                        Beam(m.p,m.p+Vector3.up*ceiling,c,15,.36f);m.next=clock+1.5f;break;
                    default:Hoop(m.p,radius,c);break;
                }
                if(r.id==70&&m.detonate>0)
                {
                    if(clock<m.detonate)continue;
                    Explosion(r,m.body);Splash(r,m.body,3);
                    if(r.Gold&&!m.extra&&r.count==0)
                    {m.detonate=0;m.extra=true;}
                    else DestroyMachine(m);
                    continue;
                }
                foreach(var t in team)
                {
                    if(!t.alive||r.Seen(t)||t==a&&r.id!=62&&r.id!=69)continue;
                    if(!CanReach(m.body,Chest(t)))continue;
                    Vector3 delta=t.Pos-m.p;
                    if(r.id==61)
                    {if(ToSegment(Chest(t),cross-m.right,cross+m.right)>.39f)continue;}
                    else if(r.id==67)
                    {if(!t.grounded||ToSegment(t.Pos,m.p,m.p+dir*3)>.42f)continue;}
                    else if(r.id==69)
                    {if(delta.y<-.3f||delta.y>=ceiling||Horizontal(delta).sqrMagnitude>.64f)continue;}
                    else if(delta.sqrMagnitude>radius*radius)
                    {m.dwell[t.id]=0;continue;}
                    if(r.id==63&&t.dash<=0)continue;
                    if(r.id==64)
                    {
                        if(t.velocity.sqrMagnitude>.29f){m.dwell[t.id]=0;continue;}
                        if(r.Epic&&r.Local&&m.dwell[t.id]==0)fx.Sound(7,m.body,false);
                        m.dwell[t.id]+=dt;
                        if(m.dwell[t.id]<1)continue;
                        if(r.Gold)Traits(t).root=clock+.5f;
                    }
                    if(r.id==62)
                    {
                        if(!t.grounded)continue;
                        t.KickUp(3);
                        if(t==a&&r.Epic&&a.velocity.sqrMagnitude>.1f)t.Steer(t.velocity);
                        if(t==a&&r.Gold)Traits(a).floatEnd=clock+.6f;
                    }
                    if(r.id==70)
                    {
                        if(!(t.sip>.87f||t.Reloading&&t.ReloadProgress<.12f))continue;
                        fx.Sound(r.Epic&&t.sip>0?19:14,m.body,true);m.detonate=clock+.5f;break;
                    }
                    if(t==a&&r.id==69)
                    {
                        if(r.Gold&&!t.grounded&&t.velocity.y>0)t.KickUp(4.1f);
                        continue;
                    }
                    if(t!=a)Deliver(r,t,r.heat);
                    if(r.id==61)
                    {
                        if(r.Epic)Beam(cross,cross+t.velocity.normalized,c,6,.72f);
                        if(r.Gold)Smoke(m.p,1.1f,1.5f,c);
                    }
                    if(r.id==63)
                    {
                        fx.Sound(19,m.body,true);
                        if(r.Epic)Later(.19f,()=>fx.Sound(14,t.Pos,true));
                        if(r.Gold)Beacon(t,c,2);
                    }
                    if(r.id!=67&&r.id!=69){DestroyMachine(m);break;}
                }
            }
        }
    }
}
