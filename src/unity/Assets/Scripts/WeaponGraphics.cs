using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    // Lines, range indicators and volumetric screens share the tracer batch.
    // A single gameplay clock freezes their geometry on pause.
    public sealed partial class ShotFX
    {
        struct Sign
        {
            internal Vector3 a,b;
            internal Color tint;
            internal float width,radius,until;
            internal bool curtain;
        }
        readonly Sign[] signs=new Sign[1536];
        int pen,sticky;
        internal float combatClock;
        void ClearCombat(){System.Array.Clear(signs,0,signs.Length);pen=sticky=0;combatClock=0;}
        internal void Signal(Vector3 a,Vector3 b,Color tint,float width,float life,float radius=0,bool curtain=false)
        {
            // Frequent short-lived guides cannot overwrite a long-lived
            // tactical mark, even with many active devices.
            int slot=life>.24f?1024+sticky++%512:pen++%1024;
            signs[slot]=new Sign{a=a,b=b,tint=tint,width=width,until=combatClock+life,radius=radius,curtain=curtain};

        }
        void RenderCombat()
        {
            for(int i=0;i<signs.Length;i++)
            {
                ref Sign s=ref signs[i];
                if(s.until<=combatClock)continue;
                if(positions.Count>61500)break;
                var c=s.tint;
                if(s.curtain)
                {
                    var delta=Vector3.up*s.width;
                    Quad(s.a,s.b,s.a+delta,s.b+delta,c,C(c,c.a*.45f));
                    continue;
                }
                if(s.radius<=0){Stroke(s.a,s.b,s.width,s.width,c);continue;}
                var last=s.a+Vector3.right*s.radius;
                int n=s.radius<.65f?12:28;
                for(int step=1;step<=n;step++)
                {
                    float angle=6.283185f*step/n;
                    var p=s.a+new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle))*s.radius;
                    Stroke(last,p,s.width,s.width,c);
                    last=p;
                }
            }
        }
    }

    public sealed partial class Showdown
    {
        struct Pulse
        {
            internal float start,end;
            internal System.Action<float,float> emit;
        }
        readonly List<Pulse> pulses=new List<Pulse>(64);
        // Small timeline for delayed rounds, stationary effects and environmental skills.
        // A callback may schedule new pulses but never edits the active one.
        void During(float duration,System.Action<float,float> emit,float delay=0)
            =>pulses.Add(new Pulse{start=clock+delay,end=clock+delay+duration,emit=emit});
        void Later(float delay,System.Action emit)=>During(0,(age,dt)=>emit(),delay);
        void PulseTick(float dt)
        {
            fx.trails.combatClock=clock;
            for(int n=pulses.Count-1;n>=0;n--)
            {
                Pulse q=pulses[n];
                if(clock<q.start)continue;
                if(clock>=q.end)pulses.RemoveAt(n);
                q.emit(Mathf.Min(clock,q.end)-q.start,dt);
            }
        }

        void Beam(Vector3 p,Vector3 q,Color c,float size=2.5f,float life=.039f)
            =>fx.trails.Signal(p,q,c,size,life);
        void Hoop(Vector3 p,float radius,Color c,float life=.039f,float width=2.5f)
            =>fx.trails.Signal(p,default,c,width,life,Mathf.Max(.01f,radius));
        void Ghost(Vector3 p,Color c,float life)
        {
            var spine=p+Vector3.up*1.33f;
            Beam(spine,spine+Vector3.up*.32f,c,14,life);
            Beam(spine,p+Vector3.up*.65f,c,20,life);
            for(int s=-1;s<=1;s+=2)
            {
                Beam(spine,p+Vector3.up*.78f+Vector3.right*(s*.32f),c,7,life);
                Beam(p+Vector3.up*.68f,p+Vector3.right*(s*.24f),c,8,life);
            }
        }
        struct Intel { internal Vector3 point; internal float stop; internal Color color; internal bool high; }
        readonly Intel[] intel=new Intel[36];
        int intelIndex;
        void Ping(Vector3 at,Color tint,float life=2,bool height=false)
        {
            intel[intelIndex]=new Intel{point=at,stop=clock+life,color=tint,high=height};
            intelIndex=(intelIndex+1)%intel.Length;
        }
        partial void CombatPings(float x,float y,float scale)
        {
            foreach(var spot in intel)
            {
                if(spot.stop<=clock)continue;
                var p=DistrictPin(spot.point,x,y,scale);
                Tile(p.x-4,p.y-4,8,8,ink,4);
                Tile(p.x-3,p.y-3,6,6,spot.color,3);
                if(spot.high&&Mathf.Abs(spot.point.y-hero.Pos.y)>1.8f)
                    Text(p.x-7,p.y-17,14,15,spot.point.y>hero.Pos.y?"▲":"▼",11,spot.color);
            }
        }
        sealed class Veil {internal Vector3 at;internal float radius;}
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
        static class ObstructionCache
        {
            internal static readonly List<Veil> Items=new List<Veil>();
        }
        static List<Veil> veils=>ObstructionCache.Items;
        internal static bool Obscured(Vector3 from,Vector3 to)
        {
            foreach(var v in veils)
                if(ToSegment(v.at,from,to)<v.radius)return true;
            return false;
        }
        static float ToSegment(Vector3 p,Vector3 from,Vector3 to)
        {
            var step=to-from;
            float t=Vector3.Dot(step,p-from)/Mathf.Max(.0001f,step.sqrMagnitude);
            return Vector3.Distance(p,from+step*Mathf.Clamp01(t));
        }
        void Smoke(Vector3 p,float radius,float life,Color c)
        {
            var v=new Veil{at=p+Vector3.up*.83f,radius=radius};veils.Add(v);
            During(life,(age,dt)=>{
                float blend=Mathf.Clamp01(Mathf.Min(age,life-age)*6);
                var prev=p+Vector3.right*radius;
                for(int i=1;i<=14;i++)
                {
                    float theta=i*6.283185f/14;
                    var next=p+new Vector3(Mathf.Cos(theta),0,Mathf.Sin(theta))*radius;
                    fx.trails.Signal(prev,next,Op(c,.96f*blend),2.72f+.3f*Mathf.Sin(i+age*6),.039f,0,true);
                    if(i%3==0)fx.trails.Signal(p,prev,Op(c,.84f*blend),2.55f,.036f,0,true);
                    prev=next;
                }
            });
            Later(life,()=>veils.Remove(v));
        }
        static Vector3 Horizontal(Vector3 d){d.y=0;return d;}
        static Vector3 Street(Vector3 p)
            =>Physics.Raycast(p+Vector3.up*.08f,Vector3.down,out var h,36,Arena)?
                h.point+Vector3.up*.045f:p;
        static bool CanReach(Vector3 from,Vector3 to)=>!Physics.Linecast(from,to,Arena);
        static Vector3 Chest(Actor a)=>a.Pos+Vector3.up*1.02f;
        static Vector3 Facing(Actor a)=>Quaternion.Euler(-a.pitch,a.yaw,0)*Vector3.forward;
        Vector3 Sightline(Actor a)=>a==hero?(camTarget-a.Eye).normalized:Facing(a);
        void Footprints(Actor target,Color color,float life,bool height=false,bool bubbles=false)
        {
            float next=0;
            During(life,(age,dt)=>{
                if(!target.alive||!target.grounded||next>age)return;
                next=age+.14f;
                var p=Street(target.Pos+Vector3.up*.21f);
                Hoop(p,.13f,height&&p.y>2?gold:color,.74f,3);
                if(bubbles&&target.dash>.3f)Beam(p,p+target.dashDirection*.7f+Vector3.up*.45f,color,5,.78f);
            });
        }
        void Beacon(Actor target,Color c,float duration)
        {
            During(duration,(age,dt)=>{
                if(!target.alive)return;
                var pos=target.Eye+Vector3.up*.38f;
                Hoop(pos,.23f,c);
                Beam(pos,pos+Vector3.up*(.21f+.12f*Mathf.Sin(age*12)),c,6);
                if(weather.rain>.2f&&!Climate.Inside(target.Pos))Hoop(target.Pos+Vector3.up*.05f,.54f,c);
            });
        }
    }
}
