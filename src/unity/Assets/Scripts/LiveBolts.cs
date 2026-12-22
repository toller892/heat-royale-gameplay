using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Resolves against the world at arrival. Moving actors can dodge a round
        // already in flight, and fresh cover can absorb it. Aim never follows
        // the selected runner after launch.
        sealed class Bolt
        {
            internal Round08 shot;
            internal Vector3 start,forward,side,last;
            internal float speed,gravity,curve,lift,turns,focus,travel,spent,power;
            internal int tail;
        }
        readonly List<Bolt> bolts=new List<Bolt>(64);
        readonly Stack<Bolt> reserveBolts=new Stack<Bolt>(64);
        static bool IsBallistic(int id)=>
            id>=3&&id<=10&&id!=7||id>=21&&id<=30&&id!=26||
            id>=72&&id<=81&&id!=75;
        void ClearFlights()
        {
            foreach(var b in bolts){b.shot=null;reserveBolts.Push(b);}
            bolts.Clear();
        }
        void SendBolt(Round08 r,Vector3 dir,float damage)
        {
            var b=reserveBolts.Count==0?new Bolt():reserveBolts.Pop();
            b.shot=r;b.forward=dir.normalized;b.power=damage;
            b.start=b.last=r.owner.Eye;
            b.travel=b.spent=b.gravity=b.curve=b.lift=b.turns=0;
            b.speed=75;
            var s=Traits(r.owner);
            switch(r.id)
            {
                case 3:b.speed=37;b.lift=.52f;b.gravity=8;break;       // lantern
                case 4:b.speed=84;b.curve=s.sail>=1?0:.29f;break;
                case 5:b.speed=65;b.turns=1.3f;b.lift=.14f;break;
                case 6:b.speed=130;break;
                case 8:b.speed=54;b.curve=.22f;b.turns=1.1f;break;
                case 9:b.speed=62;b.curve=.13f;b.turns=2;break;
                case 10:b.speed=47;b.gravity=5;b.lift=.105f;break;
                case 21:b.speed=78;b.curve=(s.shots%2==0?-.13f:.13f);break;
                case 22:b.speed=106;break;
                case 23:b.speed=74;b.curve=s.side<0?-.27f:.27f;break;
                case 24:b.speed=61;b.curve=s.alternate?0:.23f;b.turns=1;break;
                case 25:b.speed=94;b.lift=.21f;break;
                case 27:b.speed=59;b.curve=.17f;b.turns=1.34f;break;
                case 28:b.speed=43;b.gravity=-6;b.lift=.19f;break;
                case 29:b.speed=68;b.curve=r.boost?.07f:.26f;b.lift=.14f;break;
                case 30:b.speed=89;b.gravity=4;break;
                case 92:b.speed=145;break;
                case 91:b.speed=115;b.turns=1;b.lift=.07f;break;
                case 72:b.speed=131;break;
                case 73:b.speed=r.boost?41:69;b.gravity=r.boost?-8:3;b.lift=.21f;break;
                case 74:b.speed=104;break;
                case 76:b.speed=57;b.curve=.32f;b.turns=1.17f;break;
                case 77:b.speed=42;b.gravity=9;b.lift=.31f;break;
                case 78:b.speed=52;b.gravity=6;break;
                case 79:b.speed=72;b.curve=-.15f;b.lift=.13f;break;
                case 80:b.speed=115;break;
                case 81:b.speed=67;b.gravity=7;b.lift=.11f;break;
            }
            float depth=BarrelPath19(r,ref b.start,ref b.forward,r.range);
            if(r.Player23)
            {
                b.last=b.start;
                b.focus=Mathf.Max(.02f,depth);
                // Give slow lanterns time to read at close range. In an open
                // lane, scale speed gently and bound the apex on long shots.
                b.speed=Mathf.Max(b.speed,Mathf.Min(1.95f*b.speed,b.focus/1.03f));
                float apex=.125f*Mathf.Abs(b.gravity)*b.focus*b.focus/(b.speed*b.speed);
                if(apex>.55f)b.gravity*=.55f/apex;
            }
            else b.focus=Mathf.Clamp(depth>=r.range?Mathf.Min(17,r.range):depth,1.6f,26);
            b.side=Vector3.Cross(Vector3.up,b.forward).normalized;
            var k=Mathf.Min(1,b.focus/7f)*(r.ads?.56f:1);
            b.curve*=k;b.lift*=k;
            var from=r.Player23?b.start:SafeBarrel(r,b.start,b.forward,b.focus);
            b.tail=BeginFlight23(r,from);
            bolts.Add(b);
        }
        static Vector3 SafeBarrel(Round08 r,Vector3 start,Vector3 d,float focus)
        {
            Vector3 muzzle=r.muzzle;
            return Vector3.Dot(muzzle-start,d)>focus-.05f||!CanReach(start,muzzle)?start+d*.15f:muzzle;
        }
        static Vector3 FlightPoint(Bolt b,float meters)
        {
            float f=meters/b.focus;
            float p=Mathf.Sin(Mathf.Clamp01(f)*Mathf.PI);
            float angle=f*b.turns*6.283185f;
            float side=p*b.curve*Mathf.Cos(angle);
            float up=p*(b.lift*Mathf.Cos(angle)+b.curve*Mathf.Sin(angle))+
                .5f*b.gravity*meters*((b.shot.Player23?b.focus:Mathf.Min(14,b.focus))-meters)/(b.speed*b.speed);
            return b.start+meters*b.forward+up*Vector3.up+side*b.side;
        }
        void TickFlights(float dt)
        {
            for(int i=bolts.Count-1;i>=0;i--)
            {
                var b=bolts[i];var r=b.shot;
                float left=b.speed*dt;
                bool done=false;
                while(!done&&left>.0001f)
                {
                    float step=Mathf.Min(left,b.turns>0?.48f:1.4f);
                    // Split at the zeroing point, even at low render rates.
                    // A curved shot has a slightly longer path than its rated
                    // downrange distance. Do not cut it short at the last metre.
                    if(r.Player23)
                    {
                        step=Mathf.Min(step,r.range-b.travel);
                        if(b.focus>b.travel+.001f)step=Mathf.Min(step,b.focus-b.travel+.012f);
                    }
                    left-=step;b.travel+=step;
                    var delta=FlightPoint(b,b.travel)-b.last;
                    if(!r.Player23)delta=Vector3.ClampMagnitude(delta,r.range-b.spent);
                    float len=delta.magnitude;
                    if(len<.0001f){fx.trails.EndFlight(b.tail,b.last);done=true;break;}
                    b.spent=r.Player23?b.travel:b.spent+len;
                    var ray=new Ray(b.last,delta/len);
                    bool hit=Trace(ray,r.owner,len+.001f,out var surface,out var victim);
                    Vector3 contact=hit?surface.point:b.last+delta;
                    bool precise=r.Player23&&PrecisionHit(ray,victim==null?(hit?surface.distance:len):Mathf.Min(len+.32f,surface.distance+.73f),ref victim,ref contact,r.owner);
                    hit|=precise;
                    bool intercepted=Intercept(r,b.last,contact,out var shield);
                    if(intercepted){contact=shield;hit=true;}
                    done=hit||b.spent>=r.range-.0001f;
                    if(done)
                    {
                        fx.trails.EndFlight(b.tail,contact);
                        TraceFX(r,b.last,contact,hit,intercepted?null:victim,intercepted||precise?null:surface.collider,
                            precise?-ray.direction:surface.normal,false);
                        if(!intercepted)
                        {
                            if(r.id==91&&hit)SolarSplash20(r,victim,contact-ray.direction*.06f);
                            if(r.id==77&&r.boost)
                            {
                                var floor=Street(contact-ray.direction*.1f);
                                Smoke(floor,1.45f,.68f,r.color);
                                if(r.Gold)CoolZone(floor,2.2f,r.color);
                            }
                            if(victim!=null)Deliver(r,victim,b.power+(r.id==92&&(contact-b.start).sqrMagnitude>400?6:0),default,precise);
                            else if(hit)
                            {
                                if(coverByCollider.TryGetValue(surface.collider,out var c))
                                    CoverRound(r,c,surface,ray.direction,b.power);
                                else WallRound(r,surface);
                            }
                        }
                        if(r.count==0&&r.owner.WeaponId(r.owner.weapon)==r.id&&(r.id==81||r.id>=21&&r.id<=30))
                        {var s=Traits(r.owner);s.streak=0;s.lastHit=null;}
                    }
                    else
                    {
                        fx.trails.AdvanceFlight(b.tail,contact,b.start,
                            r.Player23?1:Mathf.Clamp01(b.travel/b.focus));
                    }
                    b.last=contact;
                }
                if(done){b.shot=null;reserveBolts.Push(b);bolts.RemoveAt(i);}
            }
        }
    }
}
