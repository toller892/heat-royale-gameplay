using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        // History belongs to the flight, not the camera. A turning player sees
        // the same arc laid out in the street. Critically this also preserves
        // the rolling, deflected and bouncing portions of a thrown trajectory.
        sealed class Trail09
        {
            public const int Cap=23;
            internal readonly Vector3[] points=new Vector3[Cap];
            internal int count,write,stamp,weapon,tier;
            internal bool owned,flying,head;
            internal float fade,age;
            internal Vector3 muzzle;
            internal void Remember(Vector3 p)
            {
                if(count>0&&(Back(0)-p).sqrMagnitude<.00032f)return;
                // Store distance, not just simulation steps. At 120 fps, or
                // during range slow-motion, keep a readable length of path.
                if(owned&&head&&count>1&&(Back(1)-p).sqrMagnitude<.20f)
                {
                    points[(write+Cap-1)%Cap]=p;return;
                }
                points[write]=p;write=(write+1)%Cap;
                if(count<Cap)count++;
            }
            internal Vector3 Back(int i)=>points[(write+Cap-1-i)%Cap];
        }
        readonly Trail09[] wakes=new Trail09[128];
        int ownedWakes,remoteWakes;
        void ClearFlightTraces()
        {
            foreach(var t in wakes)if(t!=null){t.count=0;t.flying=false;t.fade=0;}
        }
        internal int BeginFlight(int id,int rank,bool local,Vector3 muzzle,bool head=true)
        {
            int slot=local?ownedWakes++%28:28+remoteWakes++%100;
            var t=wakes[slot]??(wakes[slot]=new Trail09());
            t.muzzle=muzzle;t.count=t.write=0;t.weapon=id;t.owned=local;t.tier=rank;t.head=head;
            t.flying=true;t.age=0;t.fade=1;
            t.stamp=(t.stamp+128)&0x7fffff80|slot;
            t.Remember(muzzle);
            return t.stamp;
        }
        internal void AdvanceFlight(int token,Vector3 p,Vector3 origin,float focus)
        {
            var t=wakes[token&127];if(t==null||t.stamp!=token)return;
            t.Remember(p+(t.muzzle-origin)*((1-focus)*(1-focus)));
        }
        internal void EndFlight(int token,Vector3 p)
        {
            var t=wakes[token&127];if(t==null||t.stamp!=token)return;
            t.Remember(p);t.flying=false;
        }
        void FadeFlightTraces(float dt)
        {
            foreach(var t in wakes)
            {
                if(t==null||t.fade<=0)continue;
                t.age+=dt;
                if(!t.flying)t.fade=Mathf.Max(0,t.fade-dt*(t.head?(t.owned?4.65f:6.8f):4.3f));
            }
        }
        void DrawFlightTraces()
        {
            for(int i=0;i<wakes.Length;i++)
            {
                var t=wakes[i];if(t==null||t.fade<=0||t.count==0)continue;
                if(!t.owned&&positions.Count>41400)break;
                float scale=t.owned?1:.59f;
                float fade=t.fade*scale;
                int id=t.weapon,g=t.tier;
                var paint=ArsenalFX.Swatch(id);
                var light=Color.Lerp(paint,Color.white,.68f);
                var edge=id==92?Art.Tint("28E9FA"):id==91?Art.Tint("FF5220"):id==85?Art.Tint("FFDB49"):id==88?Art.Tint("38ADFF"):g>=2?Arsenal.Tint(g):paint*.65f;
                int pattern=(int)FlightForm(id);
                float weight=(t.owned?1:.67f)*(t.head?5.2f:7.9f)*(1+.075f*g);
                int count=Mathf.Min(t.head&&!t.owned?9+id%4:Trail09.Cap,t.count);
                for(int j=count-1;j>0;j--)
                {
                    float u=1-j/(float)count;
                    var a=t.Back(j);var b=t.Back(j-1);
                    if(Z(a)<.18f&&Z(b)<.18f)continue;
                    float w=weight*(.34f+.83f*u);
                    float alpha=(.52f+.48f*u)*fade;
                    if(pattern%5==0&&j%3==0)alpha*=.3f;
                    if(t.owned)Stroke(a,b,w*1.49f,w*1.65f,C(paint*.27f,alpha*.54f));
                    Stroke(a,b,w*1.8f,w*2,C(edge,alpha*.36f));
                    Stroke(a,b,w*.82f,w,C(paint,alpha));
                    Stroke(a,b,w*.27f,w*.45f,C(light,alpha));
                    if(!t.owned||Z(b)<.21f)continue;
                    float radius=pixel*Z(b)*(2+u*5)*scale;
                    float phase=t.age*9+j*(pattern%4+1)*.54f;
                    if(j%3==1&&(t.tier>=3||id==28||id==73))
                    {
                        var mote=b+Rad(phase)*radius*1.45f;
                        if(id==28||id==73||id==52)Ring(mote,4,1.7f,C(edge,alpha));
                        else Spark09(mote,edge,4*scale,alpha,phase);
                    }
                    if(id==85||id==88)
                    {
                        float phi=t.age*13+j*.98f;
                        for(int hand=-1;hand<=1;hand+=2)
                        {
                            float r=hand*(id==85?2.4f:1.8f)*radius;
                            var strand=hand==1?edge:light;
                            Stroke(a+Rad(phi)*r,b+Rad(phi-.98f)*r,1.6f,3.8f,C(strand,alpha));
                            if(id==88&&j%3==1)Ring(b+Rad(phi-.98f)*r,4*scale,2,C(light,alpha));
                        }
                    }
                    else if(g>=2)
                    {
                        float k=pattern%2==0?.42f:.84f;
                        var v=Rad(t.age*6+j*k);
                        var wv=Rad(t.age*6+(j-1)*k);
                        Stroke(a+v*radius,b+wv*radius,1.2f,2,C(edge,alpha*.9f));
                        if(g>=4)Stroke(a-v*radius,b-wv*radius,1.1f,2,C(light,alpha*.87f));
                    }
                }
                if(t.head&&t.flying)
                    Body09(id,g,t.owned,t.Back(0),t.age,1);
            }
        }
        // One-frame body for effects with their own authored flight controller.
        struct Spark09Point
        {
            internal int id,grade;
            internal float stop;
            internal bool own;
            internal Vector3 p;
        }
        readonly Spark09Point[] travelBits=new Spark09Point[128];
        int pointWrite;
        internal void Flying(int id,int rank,bool isLocal,Vector3 point)
        {
            travelBits[pointWrite++%travelBits.Length]=new Spark09Point{
                id=id,grade=rank,own=isLocal,p=point,stop=combatClock+.013f};
        }
        void DrawTravelBits()
        {
            foreach(var s in travelBits)
                if(s.stop>combatClock)Body09(s.id,s.grade,s.own,s.p,combatClock,1);
        }
    }
}
