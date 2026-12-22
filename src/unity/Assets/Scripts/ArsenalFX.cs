using UnityEngine;

namespace HeatRoyale
{
    // Grade embellishments share ShotFX's existing transparent mesh with
    // surface contacts. Only the legendary 3D clip needs another draw.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class ArsenalFX
    {
        internal enum Cue { Trail, Contact, Signature, Upgrade }
        internal struct Burst
        {
            internal Cue cue;
            internal bool own,secondary;
            internal int id,rank;
            internal Vector3 start,end;
            internal Quaternion orientation;
            internal float age,life;
        }
        // Keep visibility of local signature and crafting events independent
        // of the number of pellets or enemy ricochets in the same frame.
        internal static readonly Burst[] pool=new Burst[96];
        static int ownIndex,botIndex;
        static float personal,others;
        static int lastId;
        static readonly Color[] paints=new Color[Arsenal.Total+1];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            ownIndex=botIndex=lastId=0;
            others=personal=0;
            System.Array.Clear(pool,0,pool.Length);
        }
        internal static Color Swatch(int id)
        {
            if(paints[id].a==0)paints[id]=Art.Tint(Arsenal.Get(id).color);
            return paints[id];
        }
        internal const int FirstTrail=7;
        static int Seat(bool local)=>local?FirstTrail+ownIndex++%33:40+botIndex++%56;
        public static void Shot(Vector3 from,Vector3 to,int id,int rank,bool local,bool secondary=false)
        {
            pool[Seat(local)]=new Burst{secondary=secondary,cue=Cue.Trail,start=from,end=to,id=id,rank=rank,
                own=local,life=.21f+.031f*rank};
        }
        public static void Impact(Vector3 point,int id,int rank,bool local,Vector3 normal)
        {
            // Snapshot the contact plane once. Delayed projectiles can land
            // after the shooter has moved, swapped weapons or left the scene.
            Vector3 facing=normal.sqrMagnitude>.000001f?-normal.normalized:Vector3.forward;
            var frame=Quaternion.LookRotation(facing,Mathf.Abs(facing.y)>.98f?Vector3.forward:Vector3.up);
            pool[Seat(local)]=new Burst{cue=Cue.Contact,end=point,id=id,rank=rank,orientation=frame,
                own=local,life=.21f+.051f*rank};
            if(rank>=5&&(local?(lastId!=id||personal<=0):others<=0))
            {
                // A quick weapon change must not move the previous impact
                // to a new target. Keep it alive at its own point until expiry.
                if(local&&pool[1].life>0)
                {
                    int seat=3;
                    for(int i=4;i<FirstTrail;i++)
                        if(pool[i].life-pool[i].age<pool[seat].life-pool[seat].age)seat=i;
                    pool[seat]=pool[1];
                }
                pool[local?1:2]=new Burst{cue=Cue.Signature,end=point,id=id,rank=rank,orientation=frame,
                    own=local,life=local?1.33f:.82f};
                if(local){personal=1.37f;lastId=id;}else others=1.8f;
            }
        }
        public static void Awaken(Vector3 point,int id,int rank)
        {
            pool[0]=new Burst{cue=Cue.Upgrade,end=point,id=id,rank=rank,own=true,life=rank>=5?1.33f:.86f};
        }
        internal static void Tick(float dt)
        {
            for(int i=0;i<pool.Length;i++)if(pool[i].life>0)
            {
                pool[i].age+=dt;
                if(pool[i].age>=pool[i].life)pool[i].life=0;
            }
            personal-=dt;others-=dt;
        }
    }

    public sealed partial class ShotFX
    {
        partial void SampleCrest(int first);
        void RenderArsenal()
        {
            for(int i=0;i<ArsenalFX.pool.Length;i++)
            {
                ref var b=ref ArsenalFX.pool[i];
                if(b.life<=0)continue;
                if(i>=ArsenalFX.FirstTrail&&positions.Count>32000)break;
                float progress=b.age/b.life;
                if(b.cue==ArsenalFX.Cue.Trail)
                {
                    if(Z(b.end)>.24f||Z(b.start)>.18f)EnergyPath(b,progress);
                }
                else if(b.cue==ArsenalFX.Cue.Contact)
                {
                    if(Z(b.end)>.32f)Gems08(b,progress);
                }
                else if(b.cue==ArsenalFX.Cue.Signature)
                {
                    int first=positions.Count;
                    WorldCrest(b,progress);
                    if(i==1)SampleCrest(first);
                }
                else UpgradeCrest(b,progress);
            }
        }
        // All offsets and sizes below are in metres or in the saved surface
        // plane. No camera translation, yaw, FOV or reticle position enters
        // either the impact mesh transform or its surrounding sparks.
        readonly struct ImpactPlane
        {
            internal readonly Vector3 center,x,y,outward;
            internal readonly Quaternion rotation;
            internal readonly float span;
            internal ImpactPlane(ArsenalFX.Burst b)
            {
                rotation=b.orientation;
                x=rotation*Vector3.right;y=rotation*Vector3.up;outward=rotation*Vector3.back;
                span=b.own?(b.rank==6?.96f:.84f):.51f;
                // Thin raised relief prevents the wall clipping the baked 3D
                // mesh. Offset is along the original normal, not toward the eye.
                center=b.end+outward*.045f;
            }
            internal Vector3 Ray(float theta)=>x*Mathf.Cos(theta)+y*Mathf.Sin(theta);
        }
        void SurfaceArc(ImpactPlane f,Vector3 p,float radius,float w,Color color,float phase,float sweep)
        {
            if(color.a<.012f)return;
            var dir=f.Ray(phase);
            int steps=Mathf.Max(8,Mathf.CeilToInt(sweep*6));
            for(int k=1;k<=steps;k++)
            {
                var next=f.Ray(phase+sweep*k/steps);
                Quad(p+dir*(radius-w),p+dir*radius,p+next*(radius-w),p+next*radius,color,color);
                dir=next;
            }
        }
        void SurfaceStar(ImpactPlane f,Vector3 p,float radius,float angle,Color tint,float alpha)
        {
            for(int i=0;i<4;i++)
            {
                var tangent=f.Ray(angle+i*1.570796f);
                var side=Vector3.Cross(tangent,f.outward)*(radius*.26f);
                var tip=p+tangent*(radius*(i%2==0?1:.68f));
                Quad(p-side,p+side,tip,tip,C(Color.white,alpha),C(tint,alpha));
            }
        }
        void Gems08(ArsenalFX.Burst b,float u)
        {
            var f=new ImpactPlane(b);
            var p=f.center;
            float z=Z(p);if(z<=.22f||z>100||(!b.own&&z>48))return;
            float ease=1-(1-u)*(1-u);
            float scale=b.own?.011f:.0065f;
            float alpha=(1-u*u)*(b.own?.98f:.62f);
            var paint=ArsenalFX.Swatch(b.id);
            var color=Color.Lerp(paint,Arsenal.Tint(b.rank),b.rank==1?.15f:b.rank==6?.28f:.72f);
            float radius=(14+ease*(19+7*b.rank))*scale;
            if(b.rank>=3)
            {
                SurfaceArc(f,p,radius,4*scale,C(color,alpha),u*5,5.7f);
                SurfaceArc(f,p,radius-.7f*scale,1.2f*scale,C(Color.white,alpha),u*5+.14f,5.28f);
            }
            if(b.rank==3)return;
            int n=b.rank<=2?6:b.rank>=5?12:9;
            if(!b.own)n/=2;
            for(int j=0;j<n;j++)
            {
                float a=6.283185f*j/n+b.id*.27f+u*.64f;
                var axis=f.Ray(a);var normal=f.Ray(a+1.5708f);
                var place=p+axis*(radius*(.72f+.121f*(j*7%6)));
                float len=(j%2==0?12:7)*scale*(1-u);
                var tip=axis*len;
                var cross=normal*(len*(b.rank<=2?.17f:.39f));
                Quad(place-tip,place+cross,place+tip,place+tip,C(color,alpha),C(Color.white,alpha));
                Quad(place-tip,place-cross,place+tip,place+tip,C(color*.48f,alpha),C(color,alpha));
                if(b.rank>=5&&j%3==0)SurfaceStar(f,place+tip*1.4f,len*.7f,a,color,alpha);
            }
        }
        void WorldCrest(ArsenalFX.Burst b,float u)
        {
            var f=new ImpactPlane(b);
            var p=f.center;
            if(Z(p)<.48f||Z(p)>(b.own?105:36))return;
            ArsenalArt.Project(b.id,u,cam,p,f.span,f.rotation,10,.07f);
            float size=f.span;
            float bloom=Mathf.Clamp01(u*5);
            float fade=Mathf.Clamp01((1-u)*4)*bloom;
            float r=size*(.35f+.17f*bloom+.16f*u);
            var tint=Arsenal.Tint(b.rank);
            if(b.rank==6)
            {
                var signature=ArsenalFX.Swatch(b.id);
                for(int i=0;i<5;i++)
                    SurfaceArc(f,p,r+size*.08f,size*.03f,C(signature,fade),i*1.25664f-u*4,.78f);
            }
            if(b.own)
            {
                var pad=p-f.outward*.036f;
                float radius=size*bloom*.505f;
                var core=new Color(.03f,.076f,.155f,.63f*fade);
                var rim=new Color(.085f,.096f,.16f,.41f*fade);
                var prev=pad+f.x*radius;
                for(int i=1;i<=36;i++)
                {
                    var next=pad+f.Ray(i*6.283185f/36f)*radius;
                    Quad(pad,pad,prev,next,core,rim);
                    prev=next;
                }
                SurfaceArc(f,pad,radius,size*.018f,C(tint,fade),0,6.283185f);
            }
            for(int j=0;j<3;j++)
            {
                float a=j*2.0944f+u*2;
                SurfaceArc(f,p,r,size*.024f,C(tint,.92f*fade),a,1.69f);
                SurfaceArc(f,p,r+size*.03f,size*.012f,C(Color.white,.85f*fade),a+.15f,.67f);
            }
            for(int j=0;j<8;j++)
            {
                float a=j*6.283185f/8+u*.5f;
                var q=p+f.Ray(a)*(r*(1.08f+.12f*(j%4)));
                float s=.72f+.22f*Mathf.Cos(j+u*16);
                SurfaceStar(f,q,s*size*.075f,a,tint,fade);
            }
        }
        // Crafting and pickups deliberately celebrate the player, independently
        // of the world-fixed hit effects above.
        void UpgradeCrest(ArsenalFX.Burst b,float u)
        {
            var p=b.end;
            if((p-eye).sqrMagnitude<2.25f)
                p=eye+forward*1.27f+up*(pixel*1.27f*111)+right*(pixel*1.27f*82);
            else
            {
                float z=Z(p);
                if(z<.8f||z>105)return;
                p=eye+(p-eye)*.86f;
                p+=up*(1.13f+pixel*Z(p)*18);
            }
            float px=Z(p)*pixel;
            const float size=147;
            if(b.rank>=5)ArsenalArt.Project(b.id,u,cam,p,size*px);
            float bloom=Mathf.Clamp01(u*5);
            float fade=Mathf.Clamp01((1-u)*4)*bloom;
            float r=size*(.35f+.17f*bloom+.16f*u);
            var tint08=Arsenal.Tint(b.rank);
            if(b.rank==6)
            {
                var signature=ArsenalFX.Swatch(b.id);
                for(int i=0;i<5;i++)
                    Ring(p,r+9,3.5f,C(signature,fade),i*1.25664f-u*4,.78f);
            }
            if(b.own&&b.rank>=5)
            {
                // A smoky gold disc behind the opaque emblem gives the tiny
                // moving parts contrast against both signs and bright sky.
                var center=eye+(p-eye)*(1+pixel*size*.56f);
                float radius=Z(center)*pixel*size*bloom*.505f;
                var core=new Color(.03f,.076f,.155f,.82f*fade);
                var rim=new Color(.085f,.096f,.16f,.56f*fade);
                var prev=center+right*radius;
                for(int i=1;i<=36;i++)
                {
                    var next=center+Rad(i*6.283185f/36f)*radius;
                    Quad(center,center,prev,next,core,rim);
                    prev=next;
                }
                Ring(center,size*.505f*bloom,1.6f,C(tint08,fade));
            }
            for(int j=0;j<3;j++)
            {
                float a=j*2.0944f+u*2;
                Ring(p,r,2.2f,C(tint08,.92f*fade),a,1.69f);
                Ring(p,r+3,1,C(Color.white,.85f*fade),a+.15f,.67f);
            }
            const int stars=15;
            for(int j=0;j<stars;j++)
            {
                float a=j*6.283185f/stars+u*.5f;
                float len=r*(1.08f+.12f*(j%4));
                var q=p+Rad(a)*(px*len);
                float s=.72f+.22f*Mathf.Cos(j+u*16);
                Star(q,b.rank>=5?3:2,s*7,fade,a);
                if(u<.5f)Stroke(q,q+Rad(a)*(px*len*.54f),4,0,C(tint08,fade*(1-2*u)));
            }
        }
    }
}
