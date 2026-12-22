using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void SweepShot(Round08 r,float heat)
        {
            var a=r.owner;
            var s=Traits(a);
            int id=r.id;
            if(id==17&&r.boost){Direct(r,a.Eye,r.direction,r.range,heat);return;}
            var forward=r.direction;
            bool all=id==18||id==20;
            Vector3 p=a.Eye;
            bool fromTip=r.Local&&!all&&id!=17;
            if(fromTip)BarrelPath19(r,ref p,ref forward,r.range);
            var right=Vector3.Cross(Vector3.up,forward).normalized;
            var up=Vector3.Cross(forward,right);
            float width=SweepWidth(r);
            if(id==17){p=a.Pos+Vector3.up*.32f;forward=Horizontal(forward).normalized;}
            if(id==20){p=Chest(a);forward=Horizontal(forward).normalized;}
            int rays=id==12?5:all?14:id==17?3:7;
            bool leftHit=false,rightHit=false,front=false,back=false;
            for(int n=0;n<rays;n++)
            {
                float u=-1+n*2f/(rays-1);
                var d=all?Quaternion.Euler(0,n*360f/rays,0)*forward:
                    (forward+(id==12?up:right)*width*u).normalized;
                bool touched=Trace(new Ray(p,d),a,r.range,out var h,out var enemy);
                var end=touched?h.point:p+d*r.range;
                if(n==rays/2)
                {
                    var source=fromTip?p:r.muzzle;
                    if(Vector3.Dot(source-end,d)>-.035f)source=Vector3.Lerp(p,end,.31f);
                    TraceFX(r,source,end,touched,enemy,h.collider,h.normal);
                }
                else
                {
                    Vector3 source=all?p+d*.62f:fromTip?p:r.muzzle;
                    if(Vector3.Dot(source-end,d)>.01f)source=Vector3.Lerp(p,end,.27f);
                    Line23(r,source,end,true);
                }
            }
            if(id==13&&r.Gold&&s.nextUse<=clock)
            {
                foreach(var b in fruitPool)
                {
                    if(b.owner==null||b.owner==a||b.round.id!=84)continue;
                    Vector3 v=b.previous-p;
                    if(v.sqrMagnitude>64||Vector3.Dot(v.normalized,forward)<.95f||!CanReach(p,b.previous))continue;
                    b.goal=b.start;b.start=b.previous;b.time=0;s.nextUse=clock+4;break;
                }
            }
            if(id==18&&a.grounded&&forward.y<-.43f)
            {
                a.KickUp(1.65f);s.airStep=r.Gold;
                if(r.Epic)Hoop(Street(p+a.velocity*.74f),.57f,r.color,.8f);
            }
            foreach(var t in team)
            {
                if(!t.alive||t==a)continue;
                var delta=Chest(t)-p;
                float dist=delta.magnitude;
                if(dist>r.range+.33f)continue;
                float along=Vector3.Dot(forward,delta);
                float side=Vector3.Dot(right,delta);
                float y=Vector3.Dot(up,delta);
                if(!all&&along<0)continue;
                if(id==17&&(!t.grounded||Mathf.Abs(t.Pos.y-a.Pos.y)>.48f))continue;
                if(id==20&&Mathf.Abs(delta.y)>.88f)continue;
                if(!all)
                {
                    if(id==12)
                    {
                        if(Mathf.Abs(side)>.36f||Mathf.Abs(y)>width*along+.77f)continue;
                    }
                    else if(id==15)
                    {
                        if(Mathf.Abs(side)>2.52f||Mathf.Abs(y)>1.94f)continue;
                    }
                    else if(Mathf.Abs(side)>width*along+.29f||Mathf.Abs(y)>(id==11?.86f:1.02f+along*.24f))continue;
                }
                if(!CanReach(p,Chest(t))&&!CanReach(p,t.Eye))continue;
                if(id==13&&Mathf.Abs(side)<.45f+along*.12f)t.Slide(forward,1);
                if(id==14&&Mathf.Abs(side)>.28f)
                {
                    t.Slide(right*Mathf.Sign(side)*(r.boost?1:-1),.5f);
                    if(side>0)rightHit=true;else leftHit=true;
                    if(r.Epic)Beam(p+forward, p+forward*r.range,snow,5,.5f);
                }
                if(id==17&&Traits(t).upLock<=clock)
                {t.KickUp(1.04f);Traits(t).upLock=clock+2;if(r.Gold)s.extra=clock+1;}
                if(along>=0)front=true;
                else {back=true;if(r.Epic&&r.Local){Ping(t.Pos,r.color,.8f);s.wallA=t.Pos;s.alias=clock+.8f;}}
                Deliver(r,t,heat);
                Impact23(r,Chest(t),p-Chest(t));
            }
            if(id==14&&r.Gold&&leftHit&&rightHit&&!r.boost)s.extra=clock+2;
            if(id==20&&r.Gold&&front&&back&&!s.alternate)
            {a.cooldown=Mathf.Max(0,a.cooldown-1);s.alternate=true;}
            if(id==82&&r.Gold&&r.count>=2)
            {
                var origin=Street(a.Eye+forward*3);
                During(2,(age,dt)=>{
                    Hoop(origin+Vector3.up*(age*2%1),1.55f,r.color);
                    foreach(var t in team)
                        if(t.alive&&t.jumped&&(t.Pos-origin).sqrMagnitude<2.4f)t.KickUp(2.62f);
                });
            }
            // Resolve breakage only after visibility checks for the full wave.
            if(id==82){FanCover(new Ray(p,forward),a);return;}
            int count=0;
            foreach(var c in covers)
            {
                if(c.life<=0||count>=queuedBreaks.Length)continue;
                var target=c.box.ClosestPoint(p);
                var diff=target-p;float along=Vector3.Dot(forward,diff);
                if(diff.sqrMagnitude>r.range*r.range||!all&&along<0)continue;
                if(!all&&Mathf.Abs(Vector3.Dot(diff,right))>(id==15?2.6f:id==12?.36f:width*along+.3f))continue;
                if(Mathf.Abs(Vector3.Dot(diff,up))>(id==12?along*width:1.92f))continue;
                if(Physics.Linecast(p,target,out var hit,Arena)&&
                  (!coverByCollider.TryGetValue(hit.collider,out var other)||other!=c))continue;
                queuedBreaks[count]=c;queuedPoints[count++]=target;
            }
            for(int i=0;i<count;i++)
            {
                var c=queuedBreaks[i];
                HitCover(c,queuedPoints[i],forward,id==15?c.full:heat*r.scale,a);
                if(id==15&&r.Gold&&c.life==0)Smoke(Street(c.center),1.46f,1.2f,snow);
            }
        }
        static float SweepWidth(Round08 r)
            =>r.id==11?r.ads&&r.Epic?.31f:.62f:r.id==12?.46f:r.id==17?.29f:r.id==13?.54f:r.id==16?.35f:.45f;

        void BankShot(Round08 r)
        {
            var a=r.owner;
            var state=Traits(a);
            var p=a.Eye;var d=r.direction;
            int id=r.id;

            var side=Vector3.Cross(Vector3.up,d).normalized;
            if(id==44||id==49)
            {
                float sideMotion=Vector3.Dot(a.velocity,side);
                if(id==44&&Mathf.Abs(sideMotion)<.3f){Direct(r,p,d,r.range,r.heat);return;}
                var dir=id==49&&r.ads&&r.Epic?Vector3.up:side;
                float distance=r.Local?BarrelPath19(r,ref p,ref d,r.range):r.range;
                // Include the boundary when the final segment ends on a capsule.
                if(r.Local)distance=Mathf.Min(r.range,distance+.012f);
                r.boost=true;
                if(id==49)
                {
                    Bend(r,p,d,dir,distance,r.heat*.5f);
                    Bend(r,p,d,-dir,distance,r.heat*.5f);
                }
                else Bend(r,p,d,dir*Mathf.Sign(sideMotion),distance,r.heat);
                return;
            }
            if(id==46){if(r.Local)BarrelPath19(r,ref p,ref d,r.range);Bounce(r,p,d);return;}
            if(id==50)
            {
                var f=Horizontal(d).normalized;
                if(r.ads)side=-side;
                var prev=Chest(a)+side*1.35f;
                if(!CanReach(Chest(a),prev))prev=Chest(a);
                if(r.Local&&CanReach(r.muzzle,prev))Beam(r.muzzle,prev,r.color,3,.12f);
                for(int i=1;i<=12;i++)
                {
                    float theta=Mathf.PI*i/12;
                    var point=Chest(a)+(side*Mathf.Cos(theta)-f*Mathf.Sin(theta))*1.35f;
                    if(Segment(r,prev,point,r.heat))
                    {
                        if(r.Gold&&r.first!=null&&state.nextUse<=clock)
                        {r.first.Slide(r.first.Pos-a.Pos,1);state.nextUse=clock+3;}
                        return;
                    }
                    prev=point;
                }
                Direct(r,prev,d,r.range-4.3f,r.heat,false);return;
            }
            if(id==48||id==43){SteerShot(r);return;}
            if(r.Local)BarrelPath19(r,ref p,ref d,r.range);
            if(!Physics.Raycast(p,d,out var h,r.range,Arena)||coverByCollider.ContainsKey(h.collider))
            {Direct(r,p,d,r.range,r.heat,!r.Local);return;}
            if(id==45&&h.normal.y>-.5f){Direct(r,p,d,r.range,r.heat,!r.Local);return;}
            var edge=h.point+h.normal*.07f;
            if(Segment(r,p,edge,r.heat))return;
            Line23(r,r.Local?p:r.muzzle,edge);
            Impact23(r,edge,h.normal);
            float remaining=r.range-h.distance;
            var rebound=Vector3.Reflect(d,h.normal);
            if(id==41)
            {
                if(r.Gold&&state.extra>clock&&Physics.Raycast(edge,rebound,out var next,remaining,Arena)&&!coverByCollider.ContainsKey(next.collider))
                {
                    var q=next.point+next.normal*.07f;
                    if(Segment(r,edge,q,r.heat))return;
                    remaining-=next.distance;edge=q;
                    rebound=Vector3.Reflect(rebound,next.normal);
                }
                if(Direct(r,edge,rebound,remaining,r.heat,false)!=null&&r.Gold)state.extra=clock+1;
            }
            if(id==42)
            {
                var axis=r.Epic&&r.ads?Vector3.Cross(rebound,Vector3.up):Vector3.up;
                for(int i=-1;i<=1;i++)
                    Direct(r,edge,Quaternion.AngleAxis(i*16,axis)*rebound,remaining,r.heat/3,false);
                if(r.Gold&&Population(r.mask)>=2)Smoke(Street(edge),1.61f,2,r.color);
            }
            if(id==45)
            {
                if(Physics.Raycast(edge,Vector3.down,out var floor,remaining,Arena))
                {
                    var at=floor.point+Vector3.up*.07f;
                    float delay=Mathf.Min(.52f,floor.distance/13);
                    Beam(edge,at,r.color,4,delay);
                    Later(delay,()=>{
                        Splash(r,at,1.5f,true);
                        if(r.Gold)During(1.5f,(age,dt)=>{
                            Hoop(at,1.5f,r.color);
                            foreach(var t in team)if(t.alive&&(t.Pos-at).sqrMagnitude<2.25f)Traits(t).loud=clock+.43f;
                        });
                    });
                }
            }
            if(id==47)
            {
                var slide=Vector3.ProjectOnPlane(d,h.normal).normalized;
                slide=Horizontal(slide).normalized;
                if(slide==Vector3.zero)return;
                Vector3 normal=h.normal;
                bool turned=false;
                while(remaining>.32f)
                {
                    var q=edge+slide*.32f;
                    if(!turned&&!Physics.Raycast(q,-normal,.26f,Arena))
                    {
                        if(r.Gold&&Physics.Raycast(q+slide*2.3f,-normal,.34f,Arena))
                        {
                            if(Segment(r,edge,q+slide*2.3f,r.heat))return;
                            q+=slide*2.3f;remaining-=2.3f;
                        }
                        else {turned=true;Vector3 prev=normal;normal=slide;slide=-prev;}
                    }
                    if(Segment(r,edge,q,r.heat))return;
                    edge=q;remaining-=.32f;
                }
            }
        }
        // Split a curved path at contact, never damage through cover.
        bool Segment(Round08 r,Vector3 p,Vector3 q,float heat)=>Segment(r,p,q,heat,out _,true);
        bool Segment(Round08 r,Vector3 p,Vector3 q,float heat,out Vector3 end,bool beam)
        {
            end=q;
            var step=q-p;
            if(step.sqrMagnitude<.00001f)return false;
            bool hit=Trace(new Ray(p,step.normalized),r.owner,step.magnitude,out var h,out var target);
            end=hit?h.point:q;
            if(Intercept(r,p,end,out var cut)){end=cut;if(beam){Beam(p,cut,r.color,4,.17f);Cue23(Effect23.Line,r,p,cut,2);}return true;}
            if(beam){Beam(p,end,r.color,4,.19f);Cue23(Effect23.Line,r,p,end,2);}
            if(!hit)return false;
            Impact23(r,end,target==null?h.normal:-step);
            if(target!=null)Deliver(r,target,heat);
            else if(coverByCollider.TryGetValue(h.collider,out var c))
                HitCover(c,end,step.normalized,heat*r.scale,r.owner);
            return true;
        }
        void Bend(Round08 r,Vector3 p,Vector3 d,Vector3 normal,float reach,float power)
        {
            var prev=p;float left=r.range,dist=0;
            float amplitude=Mathf.Min(reach*.2f,2.05f);
            if(reach<.01f)return;
            float speed=r.id==49?35:52;
            var tail=BeginFlight23(r,r.Local?p:SafeBarrel(r,p,d,reach));
            bool done=false;
            During(reach/speed+.06f,(age,dt)=>{
                if(done)return;
                float limit=Mathf.Min(speed*age,reach);
                while(dist<limit)
                {
                    dist=Mathf.Min(dist+.48f,limit);
                    var next=p+d*dist+normal*(amplitude*Mathf.Sin(dist*Mathf.PI/reach));
                    var delta=r.Local?next-prev:Vector3.ClampMagnitude(next-prev,left);
                    left-=delta.magnitude;
                    bool hit=Segment(r,prev,prev+delta,power,out var end,false);
                    if(hit||!r.Local&&left<.01f||dist>=reach)
                    {
                        fx.trails.EndFlight(tail,end);done=true;return;
                    }
                    prev=end;
                    fx.trails.AdvanceFlight(tail,end,p,Mathf.Clamp01(dist/Mathf.Min(4,reach)));
                }
            });
        }
        void Bounce(Round08 r,Vector3 p,Vector3 d)
        {
            float peak=r.ads&&r.Epic?.28f:.77f;
            var forward=Horizontal(d).normalized;
            Vector3 floor=Street(p),prev=p;
            var tail=BeginFlight23(r,r.Local?p:SafeBarrel(r,p,d,r.range));
            float distance=0;const float speed=24;
            bool stopped=false;
            During(r.range/speed+.06f,(age,dt)=>{
                if(stopped)return;
                float limit=Mathf.Min(speed*age,r.range);
                while(distance<limit)
                {
                    float next=Mathf.Min(distance+.39f,limit);
                    Vector3 loc=floor+forward*(next-distance);
                    float wave=next*3/r.range;
                    float offset=peak*Mathf.Abs(Mathf.Sin(wave*Mathf.PI));
                    if(Physics.Raycast(loc+Vector3.up*.49f,Vector3.down,out var h,1.2f,Arena)&&h.normal.y>.67f)
                        floor=h.point+Vector3.up*.12f;
                    else floor=loc;
                    var point=floor+Vector3.up*offset;
                    point.y=Mathf.Lerp(p.y,point.y,Mathf.Clamp01(next/2.1f));
                    bool hit=Segment(r,prev,point,r.heat,out var end,false);
                    if(hit||next>=r.range)
                    {
                        fx.trails.EndFlight(tail,end);stopped=true;
                        if(!hit&&r.Gold)
                        {
                            Hoop(end,2,r.color,.32f);
                            foreach(var t in team)
                                if(t!=r.owner&&t.alive&&t.grounded&&(t.Pos-end).sqrMagnitude<4)Traits(t).frozen=clock+.2f;
                        }
                        return;
                    }
                    if((int)wave>(int)(distance*3/r.range))
                    {
                        Hoop(floor,.31f,r.color,.17f);
                        fx.HitSound(r.id,r.grade,floor,!r.Local);
                    }
                    prev=end;distance=next;
                    fx.trails.AdvanceFlight(tail,end,p,Mathf.Clamp01(distance/3));
                }
            });
        }
        void SteerShot(Round08 r)
        {
            var a=r.owner;
            bool returning=false,done=false,coast=false;
            float length=0;
            var d=r.direction;var p=a.Eye;
            if(r.Local)BarrelPath19(r,ref p,ref d,r.range);
            During(r.range/(r.id==43?37f:30f)+.07f,(age,dt)=>{
                if(done)return;
                bool loop=r.id==43;
                if(loop&&length>=r.range*.5f)returning=true;
                if(returning)
                {
                    d=(Chest(a)-p).normalized;
                    if(r.Epic&&r.Local)Beam(Street(p),a.Pos+Vector3.up*.1f,r.color,1);
                }
                if(!loop)
                {
                    if(!coast&&(age>.6f||r.Local&&!heldTrigger||a.WeaponId(a.weapon)!=48))
                    {
                        coast=true;
                        if(r.Gold&&Vector3.Angle(d,r.direction)>=60)Smoke(Street(p),1.22f,1,r.color);
                    }
                    if(!coast)
                    {
                        // A guided round tracks the aim point from its current
                        // position. An eye-parallel ray would reintroduce parallax.
                        var steering=Sightline(a);
                        if(r.Local&&Vector3.Dot(camTarget-p,steering)>.01f)steering=(camTarget-p).normalized;
                        d=Vector3.RotateTowards(d,steering,dt*3.7f,0);
                    }
                    if(!coast&&r.Epic&&r.Local)for(int j=1;j<=9;j++)Beam(p+d*j,p+d*(j+.38f),r.color,1.7f);
                }
                float len=Mathf.Min(dt*(loop?37:30),r.range-length);
                if(loop&&returning)len=Mathf.Min(len,Vector3.Distance(p,Chest(a)));
                var q=p+d*len;
                if(loop&&r.Gold&&returning)foreach(var b in fruitPool)
                {
                    if(b.owner==null||ToSegment(b.previous,p,q)>.68f)continue;
                    Impact23(r,b.previous,-d,false);Recycle(b);done=true;return;
                }
                length+=len;
                if(loop)
                {
                    if(Physics.Linecast(p,q,out var h,Arena))
                    {
                        q=h.point+h.normal*.06f;
                        if(returning)done=true;
                        returning=true;
                    }
                    foreach(var t in team)
                    {
                        if(t==a||!t.alive||r.Seen(t)||ToSegment(Chest(t),p,q)>.62f||!CanReach(q,Chest(t)))continue;
                        Deliver(r,t,r.heat);Impact23(r,q,-d);
                    }
                    Beam(p,q,r.color,5,.12f);Cue23(Effect23.Line,r,p,q,2);
                    if(returning&&(q-Chest(a)).sqrMagnitude<.09f)done=true;
                }
                else if(Segment(r,p,q,r.heat))done=true;
                fx.trails.Flying(r.id,r.grade,r.Local,q);
                p=q;
                if(length>=r.range-.01f)done=true;
            });
        }
    }
}
