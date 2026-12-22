using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void FireMythic(Round08 r)
        {
            switch(r.id)
            {
                case 85:case 88: LaunchOrb(r);break;
                case 86: IceArrow(r);break;
                case 87: StormChain(r);break;
                case 89: PeacockVolley(r);break;
                case 92:case 91: SendBolt(r,r.direction,r.heat);break;
            }
        }
        void MythImpact(Round08 r,Vector3 end,Vector3 normal)
        {
            Impact23(r,end,normal);
        }
        // The temporal effects share the same battle timeline as traps. A
        // pause freezes them, a restart clears them, swapping guns does neither.
        void LaunchOrb(Round08 r)
        {
            bool tide=r.id==88;
            Vector3 origin=r.owner.Eye;
            float focus=BarrelPath19(r,ref origin,ref r.direction,r.range);
            float speed=tide?24:48;
            if(r.Player23&&!tide)speed=Mathf.Max(speed,focus/1.1f);
            float duration=r.range/speed;
            int tail=BeginFlight23(r,r.Player23?origin:SafeBarrel(r,origin,r.direction,focus));
            Vector3 prior=origin;
            bool spent=false;
            During(duration,(age,dt)=>{
                if(spent)return;
                float travel=age*speed;
                float zero=r.Player23?focus:Mathf.Min(17,focus);
                float loft=Mathf.Min(8.5f,9f*speed*speed/Mathf.Max(1,zero*zero));
                float lift=tide?loft*age*(zero/speed-age):0;
                Vector3 p=origin+travel*r.direction+Vector3.up*lift;
                Vector3 delta=p-prior;
                bool struck=Trace(new Ray(prior,delta.normalized),r.owner,delta.magnitude+.001f,out var hit,out var victim);
                if(struck)p=hit.point;
                if(Intercept(r,prior,p,out var stop))
                {
                    spent=true;fx.trails.EndFlight(tail,stop);MythImpact(r,stop,-delta);return;
                }
                fx.trails.AdvanceFlight(tail,p,origin,Mathf.Clamp01(travel/Mathf.Max(1,Mathf.Min(7,focus))));
                prior=p;
                if(!struck&&age<duration-.0001f)return;
                spent=true;
                fx.trails.EndFlight(tail,p);
                Vector3 at=struck?p+hit.normal*.063f:p;
                var face=struck&&victim==null?hit.normal:-delta;
                if(tide)TideWell(r,at,face);
                else
                {
                    MythImpact(r,p,face);Hoop(Street(at),2.6f,r.color,.23f,4);
                    if(victim!=null)
                    {
                        Deliver(r,victim,r.heat-4,r.direction);
                        // Embers are attached to the struck character, not a
                        // ray fired again at their new location.
                        var target=victim;
                        void Ember()
                        {
                            if(!target.alive)return;
                            Deposit(r.owner,target,2,r.id,r.style,default,false,r.scale);
                            Hoop(Chest(target),.36f,r.color,.15f,3);
                        }
                        Later(.28f,Ember);Later(.56f,Ember);
                    }
                    foreach(var actor in team)
                    {
                        if(actor==r.owner||actor==victim||!actor.alive)continue;
                        var diff=Chest(actor)-at;
                        if(diff.magnitude>2.6f||!CanReach(at,Chest(actor)))continue;
                        Deliver(r,actor,Mathf.Lerp(11,3,diff.magnitude/2.6f),diff);
                    }
                    BlastCover(at,2.6f,r.owner);
                }
            });
        }
        void TideWell(Round08 r,Vector3 at,Vector3 normal)
        {
            Vector3 floor=Street(at);
            // A roof or a floor must stop the pull, even at point blank.
            var center=at;var owner=r.owner;
            During(.85f,(age,dt)=>{
                float k=age/.85f;
                Hoop(floor,5,r.color,.055f,2);
                Hoop(floor+Vector3.up*(.11f+.63f*k),5*(1-k),aqua,.05f,4);
                for(int n=0;n<3;n++)
                {
                    Vector3 ray=Quaternion.Euler(0,age*410+120*n,0)*Vector3.forward;
                    Beam(center+ray*.38f,center+Quaternion.Euler(0,53,0)*ray*(1.6f-k),r.color,4,.07f);
                }
                foreach(var t in team)
                {
                    if(!t.alive||t==owner||(Chest(t)-center).sqrMagnitude>25||!CanReach(center,Chest(t)))continue;
                    if(t==hero&&clock<10)continue;
                    if((t.Pos-floor).sqrMagnitude>.42f)t.Slide(center-t.Pos,.36f);
                }
            });
            Later(.85f,()=>{
                MythImpact(r,center,normal);Hoop(floor,4.95f,aqua,.24f,7);
                foreach(var t in team)
                {
                    if(!t.alive||t==owner)continue;
                    var d=Chest(t)-center;
                    if(d.sqrMagnitude>25||!CanReach(center,Chest(t)))continue;
                    Deliver(r,t,Mathf.Lerp(r.heat,7,Mathf.InverseLerp(1,5,d.magnitude)),d);
                }
                BlastCover(center,5,owner);
            });
        }
        void IceArrow(Round08 r)
        {
            Vector3 origin=r.owner.Eye;
            var axis=r.direction;
            float limit=r.range;
            // Converge from the actual gun to the entry wound. Continue on
            // the sight axis through the line of targets, not the steep,
            // near-field parallax angle of the first metre.
            if(r.Player23)
            {
                BarrelPath19(r,ref origin,ref r.direction,limit);
                if(Trace(new Ray(origin,r.direction),r.owner,limit,out var entry,out var victim)&&victim!=null)
                {
                    if(Intercept(r,origin,entry.point,out var shield))
                    {
                        Line23(r,origin,shield);
                        MythImpact(r,shield,-r.direction);
                        return;
                    }
                    Line23(r,origin,entry.point);
                    Freeze(victim);
                    origin=entry.point;
                    limit-=entry.distance;
                    r.direction=axis;
                }
            }
            var ray=new Ray(origin,r.direction);
            bool solid=Physics.Raycast(ray,out var wall,limit,Arena,QueryTriggerInteraction.Ignore);
            float max=solid?wall.distance:limit;
            Vector3 end=ray.GetPoint(max);
            if(Intercept(r,origin,end,out var device)){end=device;max=Vector3.Distance(origin,end);solid=false;}
            var contact=end;
            // Sort capsule hits before delivering heat; callbacks can use the
            // shared hit buffer themselves, so keep a private ordered list.
            var list=Physics.RaycastAll(ray,max,Actors,QueryTriggerInteraction.Ignore);
            System.Array.Sort(list,(a,b)=>a.distance.CompareTo(b.distance));
            foreach(var hit in list)
            {
                Actor target=null;
                foreach(var a in team)if(a!=r.owner&&a.alive&&hit.collider==a.body){target=a;break;}
                if(target==null||r.Seen(target))continue;
                if(r.count==0)contact=hit.point;
                Freeze(target);
                if(r.count>=3){end=hit.point;solid=false;break;}
            }
            if(solid&&coverByCollider.TryGetValue(wall.collider,out var cover))
                HitCover(cover,end,r.direction,30,r.owner);
            bool pierced=r.Player23&&r.first!=null;
            Line23(r,r.Player23?origin:SafeBarrel(r,origin,r.direction,max),end,pierced);
            MythImpact(r,pierced?origin:contact,r.first==null&&solid?wall.normal:-r.direction);

            void Freeze(Actor target)
            {
                Deliver(r,target,r.heat*Mathf.Pow(.74f,r.count),r.direction);
                if(target!=hero||clock>=10)Traits(target).frozen=clock+.78f;
                Hoop(Chest(target),.48f,r.color,.29f,4);
            }
        }
        void StormChain(Round08 r)
        {
            var origin=r.owner.Eye;
            if(r.Player23)BarrelPath19(r,ref origin,ref r.direction,r.range);
            var ray=new Ray(origin,r.direction);
            bool hit=Trace(ray,r.owner,r.range,out var h,out var current);
            Vector3 end=hit?h.point:ray.GetPoint(r.range);
            if(Intercept(r,origin,end,out var stop)){end=stop;current=null;hit=false;}
            Vector3 start=r.Player23?origin:SafeBarrel(r,origin,r.direction,Vector3.Distance(end,origin));
            Line23(r,start,end);
            if(hit)MythImpact(r,end,current==null?h.normal:-r.direction);
            if(current==null)
            {
                if(hit&&coverByCollider.TryGetValue(h.collider,out var cover))HitCover(cover,end,r.direction,r.heat,r.owner);
                return;
            }
            for(int hop=0;hop<4;hop++)
            {
                var p=Chest(current);
                Deliver(r,current,r.heat*Mathf.Pow(.76f,hop));
                if(hop==3)break;
                float best=64;Actor next=null;
                foreach(var other in team)
                {
                    if(other==r.owner||!other.alive||r.Seen(other))continue;
                    var d=(Chest(other)-p).sqrMagnitude;
                    if(d>best||!CanReach(p,Chest(other)))continue;
                    best=d;next=other;
                }
                if(next==null)break;
                Line23(r,p,Chest(next));
                Beam(p,Chest(next),r.color,3,.125f);
                current=next;
            }
        }
        void PeacockVolley(Round08 r)
        {
            var turn=Quaternion.LookRotation(r.direction);
            var firstImpact=Vector3.zero;
            var firstNormal=Vector3.zero;
            for(int i=-3;i<=3;i++)
            {
                var aim=turn*Quaternion.Euler(-i*i*(r.ads?.035f:.24f),i*(r.ads?.84f:4.15f),0)*Vector3.forward;
                var origin=r.owner.Eye;
                if(r.Player23)BarrelPath19(r,ref origin,ref aim,r.range);
                bool hit=Trace(new Ray(origin,aim),r.owner,r.range,out var h,out var target);
                Vector3 end=hit?h.point:origin+aim*r.range;
                if(Intercept(r,origin,end,out var device)){end=device;target=null;hit=false;}
                var from=r.Player23?origin:SafeBarrel(r,origin,aim,(end-origin).magnitude);
                Line23(r,from,end);
                if(!hit)continue;
                if(firstNormal==Vector3.zero||i==0)
                {
                    firstImpact=end;
                    firstNormal=target==null?h.normal:-aim;
                }
                if(target!=null)
                {
                    // Each actor has a separate five-quill damage cap.
                    int count=rippleCounts[target.id];
                    if(count<5){rippleCounts[target.id]++;Deliver(r,target,r.heat*.2f);}
                }
                else if(coverByCollider.TryGetValue(h.collider,out var cover))HitCover(cover,end,aim,6,r.owner);
            }
            System.Array.Clear(rippleCounts,0,rippleCounts.Length);
            if(firstNormal!=Vector3.zero)MythImpact(r,firstImpact,firstNormal);
        }
        readonly byte[] rippleCounts=new byte[16];
    }
}
