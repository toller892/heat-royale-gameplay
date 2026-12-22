using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // One depth-tested, world-space batch. Animation follows simulation time
    // exclusively: pausing, slow motion and capture at 30 Hz all use the same clock.
    internal sealed class OracleFire21
    {
        const float Throw=2.4f, Impact=3.8f, Extinguish=8.8f, End=10.15f, Tau=PI*2;
        const int Sectors=96, Rings=9, Arena=1|(1<<11);
        readonly GameObject root;
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly Material paint;
        readonly List<Vector3> points=new List<Vector3>(10000);
        readonly List<Vector4> uv=new List<Vector4>(10000);
        readonly List<Color> color=new List<Color>(10000);
        readonly List<int> indices=new List<int>(37000);
        readonly Vector3[] ground=new Vector3[Sectors*(Rings+1)];
        readonly Vector2[] disk=new Vector2[Sectors*(Rings+1)];
        readonly float[] limits=new float[Sectors];
        readonly Vector3[] rays=new Vector3[Sectors];
        readonly Vector3[] path=new Vector3[84];
        readonly float[] width=new float[84];
        readonly float[] stamps=new float[84];
        static readonly int Age=Shader.PropertyToID("_OracleTime");
        Camera cam;
        Vector3 eye,right,up,view,site,normal,east,north;
        float t,radius,record=-1,groundStamp=-9;
        int count;
        bool frozen;
        static readonly Color Heart=new Color(1,.97f,.66f);
        static readonly Color Gold=new Color(1,.68f,.09f);
        static readonly Color Red=new Color(1,.156f,.018f);

        internal OracleFire21(Transform parent)
        {
            root=new GameObject("Oracle • descent and pyre"){layer=10};
            root.transform.SetParent(parent,true);
            mesh=new Mesh{name="Sun lance • plasma"};mesh.MarkDynamic();
            root.AddComponent<MeshFilter>().sharedMesh=mesh;
            renderer=root.AddComponent<MeshRenderer>();
            paint=new Material(Resources.Load<Shader>("OracleFire21")){name="Fire of Delphi"};
            renderer.sharedMaterial=paint;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;renderer.enabled=false;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
        }
        internal void Hide()
        {
            renderer.enabled=false;count=0;record=-1;groundStamp=-9;frozen=false;
        }
        internal void Dispose()
        {
            if(root)Object.Destroy(root);
            if(mesh)Object.Destroy(mesh);
            if(paint)Object.Destroy(paint);
        }
        internal void Pose(Vector3 orb,Vector3 site,Vector3 normal,float size,float radius,float seconds)
        {
            if(seconds<record)Hide();
            if(seconds<.99f||seconds>=End){Hide();return;}
            if(!cam)cam=Camera.main;
            if(!cam)return;
            eye=cam.transform.position;right=cam.transform.right;up=cam.transform.up;view=cam.transform.forward;
            t=record=seconds;
            points.Clear();uv.Clear();color.Clear();indices.Clear();
            if(t>=1.4f)
            {
                // Follow a moving lock, then take a final sample on contact.
                // A stationary pool never repeats its surface raycasts.
                if(!frozen && (groundStamp<0 || t>=Impact || t-groundStamp>.053f &&
                    ((this.site-site).sqrMagnitude>.004f||Vector3.Dot(this.normal,normal)<.992f)))
                    Terrain(site,normal,radius);
                frozen=t>=Impact;
                DrawDisk();
                if(t>=Impact)Burn();
            }
            if(t>=Throw&&t<Impact+.46f)
            {
                if(t<Impact)RecordFlight(orb,size,t);
                else if(count>0&&stamps[0]<Impact)RecordFlight(site+this.normal*.24f,1.1f,Impact);
                Comet();
            }
            if(t<Impact)Sun(orb,size);
            renderer.enabled=points.Count>0;
            if(!renderer.enabled)return;
            // Draw a fresh wind-up over older pools, even when its distant
            // charging orb pulls the combined mesh bounds behind them.
            int layer=t<Impact?2:t<Extinguish?1:0;
            if(renderer.sortingOrder!=layer)renderer.sortingOrder=layer;
            paint.SetFloat(Age,t);
            mesh.Clear(false);
            mesh.SetVertices(points);mesh.SetUVs(0,uv);mesh.SetColors(color);mesh.SetTriangles(indices,0,true);
        }
        static float Ramp(float a,float b,float x)=>SmoothStep(0,1,Clamp01((x-a)/(b-a)));
        static Color A(Color c,float alpha){c.a=Clamp01(alpha);return c;}
        static float Seed(int i){float x=Sin(i*73.213f+5.6f)*743.6f;return x-Floor(x);}
        void V(Vector3 pos,float x,float y,float kind,float seed,Color tint)
        {
            points.Add(pos);uv.Add(new Vector4(x,y,kind,seed));color.Add(tint);
        }
        // Connect two pairs of vertices, preserving endpoints shared with the next strip.
        void Join(int a,int b)
        {
            indices.Add(a);indices.Add(a+1);indices.Add(b);
            indices.Add(b);indices.Add(a+1);indices.Add(b+1);
        }
        void Quad(Vector3 p,Vector3 side,Vector3 axis,float style,Color tint)
        {
            int n=points.Count;
            V(p-side-axis,-1,-1,style,0,tint);V(p+side-axis,1,-1,style,0,tint);
            V(p-side+axis,-1,1,style,0,tint);V(p+side+axis,1,1,style,0,tint);
            Join(n,n+2);
        }
        void Spark(Vector3 p,Vector3 d,float w,Color tint)
        {
            if(tint.a<.012f||Vector3.Dot(p-eye,view)<.23f)return;
            var side=Vector3.Cross(view,d);
            if(side.sqrMagnitude<.00001f){side=right;d=up*w;}
            Quad(p,side.normalized*w,d,6,tint);
        }
        void Glow(Vector3 p,float size,Color c)=>Quad(p,right*size,up*size,2,c);

        // A projected annulus with a clipped radial profile. The marker
        // never climbs a vertical wall or floats over an unsupported edge.
        void Terrain(Vector3 center,Vector3 n,float r)
        {
            groundStamp=t;radius=Max(.08f,r);site=center;
            normal=n.sqrMagnitude>.01f?n.normalized:Vector3.up;
            if(normal.y<.36f)normal=Vector3.up;
            east=Vector3.ProjectOnPlane(Vector3.right,normal).normalized;
            north=Vector3.Cross(east,normal);
            bool grounded=Physics.Raycast(site+Vector3.up*.46f,Vector3.down,1.1f,Arena,QueryTriggerInteraction.Ignore);
            for(int j=0;j<Sectors;j++){
                float a=Tau*j/Sectors;var d=new Vector2(Cos(a),Sin(a));
                var dir=rays[j]=east*d.x+north*d.y;
                float limit=radius;
                if(Physics.Raycast(site+normal*.42f,dir,out var wall,radius,Arena,QueryTriggerInteraction.Ignore))
                    limit=Max(.012f,wall.distance-.06f);
                float last=0;
                Vector3 previous=site+normal*.05f;
                bool stopped=false;
                for(int k=0;k<=Rings;k++){
                    int slot=j*(Rings+1)+k;
                    float travel=limit*k/Rings;
                    Vector3 p=site+dir*travel;
                    if(k>0&&!stopped){
                        bool valid=Physics.Raycast(p+Vector3.up*.64f,Vector3.down,out var surface,1.47f,Arena,QueryTriggerInteraction.Ignore)
                            &&surface.normal.y>.38f&&Abs(surface.point.y-previous.y)<.76f;
                        // Some scenery has no collision mesh. Keep the local plane
                        // there, but skip a ledge after a successful floor sample.
                        if(valid){previous=surface.point+surface.normal*.046f;last=travel;}
                        else if(!grounded&&surface.collider==null){previous=p+normal*.046f;last=travel;}
                        else stopped=true;
                    }
                    ground[slot]=previous;
                    disk[slot]=d*(last/radius);
                }
                limits[j]=last;
            }
        }
        void DrawDisk()
        {
            int baseVertex=points.Count;
            for(int i=0;i<ground.Length;i++)
                V(ground[i],disk[i].x,disk[i].y,0,0,Color.white);
            for(int j=0;j<Sectors;j++)
            {
                int a=baseVertex+j*(Rings+1), b=baseVertex+((j+1)%Sectors)*(Rings+1);
                for(int k=0;k<Rings;k++)Join(a+k,b+k);
            }
        }

        // The core is an actual sphere, the glow and diffraction streaks
        // are facing the camera. Orbiting bands progressively tighten while charging.
        void Sun(Vector3 orb,float size)
        {
            float growing=Ramp(1,2.21f,t);
            float release=Exp(-Abs(t-Throw)*11);
            float r=Max(.001f,size)*(.1f+.9f*growing+.18f*release);
            float a=Ramp(1,1.28f,t);
            Vector3 axis=(eye-orb).normalized;
            Vector3 x=Vector3.Cross(up,axis).normalized,y=Vector3.Cross(axis,x);
            if(x.sqrMagnitude<.1f){x=right;y=up;}
            for(int j=0;j<3&&t<2.87f;j++)
            {
                float pulse=a*Ramp(2.87f,2.39f,t);
                Vector3 u=Quaternion.AngleAxis(j*60+t*51,axis)*x;
                Vector3 v=Quaternion.AngleAxis(65*Cos(j*3.35f),u)*Vector3.Cross(axis,u);
                float w=(1.25f+.15f*j+.51f*(1-growing))*r;
                for(int k=0;k<=50;k++)
                {
                    float f=k/50f;
                    float theta=f*Tau*.89f+j*2.39f+t*(j+5.1f);
                    Vector3 d=Cos(theta)*u+Sin(theta)*v;
                    float m=r*.064f*Sin(f*PI);
                    int start=points.Count;
                    Color c=A(j==1?Heart:Gold,pulse*.9f);
                    V(orb+d*(w-m),-1,f,6,0,c);V(orb+d*(w+m),1,f,6,0,c);
                    if(k>0)Join(start-2,start);
                }
            }
            Glow(orb,r*3.17f,A(Red,.86f*a));
            Quad(orb,right*r*(3.8f+release*2),up*r*.16f,2,A(Gold,a*.76f));
            const int bands=20,segments=40;

            for(int i=0;i<=bands;i++){
                float theta=PI*i/bands;
                for(int j=0;j<=segments;j++){
                    float phi=Tau*j/segments;
                    var n=new Vector3(Sin(theta)*Cos(phi),Cos(theta),Sin(theta)*Sin(phi));
                    V(orb+n*r,n.x,n.y,1,n.z,A(Heart,a));
                    if(i>0&&j>0&&Vector3.Dot(axis,n)>-.12f)
                    {
                        int k=points.Count-2;
                        Join(k-segments-1,k);
                    }
                }
            }
            for(int i=0;i<31;i++){
                float u=Repeat(.9f*t+i*.319f,1),angle=i*2.4f+t*2.6f+u;
                Vector3 d=x*Cos(angle)+y*Sin(angle);
                Vector3 off=d*(1.12f+1.6f*Pow(1-u,2))+axis*.075f;
                Spark(orb+off*r,(d+y*.26f)*r*.117f,r*.037f,A(Gold,a*Sin(u*PI)));
            }
        }
        void RecordFlight(Vector3 p,float size,float time)
        {
            if(count>0&&time<=stamps[0])return;
            int top=Min(count,path.Length-1);
            if(count>1&&time-stamps[1]<.008f)top=0;
            for(int i=top;i>0;i--){path[i]=path[i-1];stamps[i]=stamps[i-1];width[i]=width[i-1];}
            if(top>0||count==0)count=Min(count+1,path.Length);
            path[0]=p;width[0]=size;stamps[0]=time;
        }
        void Comet()
        {
            if(count<2)return;
            float alpha=1-Ramp(Impact,Impact+.44f,t);
            for(int j=0;j<4;j++)
            {
                int lastPair=-1;
                Vector3 prev=Vector3.zero;
                for(int i=0;i<count;i++)
                {
                    float f=Clamp01((t-stamps[i])/.44f);
                    float taper=Pow(1-f,1.45f);
                    Vector3 tangent=(path[Max(0,i-1)]-path[Min(count-1,i+1)]).normalized;
                    Vector3 p=path[i];
                    Vector3 side=Vector3.Cross(tangent,eye-p).normalized;
                    if(side.sqrMagnitude<.002f)side=right;
                    if(Vector3.Dot(side,prev)<0)side=-side;
                    prev=side;
                    float s=width[i]*taper;
                    float w=j==0?1.46f-.71f*Ramp(Impact-.3f,Impact+.05f,t):.144f;
                    float ph=j*Tau/3+t*11-f*8;
                    if(j>0)p+=(side*Cos(ph)+Vector3.Cross(side,tangent)*Sin(ph))*s*1.04f;
                    Color c=A(j==0?Red:j==1?Heart:Gold,alpha*Pow(1-f,.62f));
                    int pair=points.Count;
                    V(p-side*s*w,-1,f,j==0?3:6,ph,c);V(p+side*s*w,1,f,j==0?3:6,ph,c);
                    if(lastPair>=0)Join(lastPair,pair);
                    lastPair=pair;
                    if(j==0&&i%2==0&&i>0)
                    {
                        float angle=stamps[i]*107;
                        Vector3 seed=side*Sin(angle)+Vector3.Cross(side,tangent)*Cos(angle);
                        Spark(p+seed*(1.47f+f*3)*s,tangent*(.31f*s),.075f*s,A(Gold,taper*alpha));

                    }
                    if(f>=1)break;
                }
            }
        }

        // Several nested contours of fire break up the cylinder silhouette.
        // Elevation, leaning and cooling vary per sector; no billboard cloud.
        void Burn()
        {
            float age=t-Impact;
            float life=1-Ramp(Extinguish,End-.05f,t);
            float fire=1-Ramp(Extinguish,End-.23f,t);
            float burst=Exp(-3.9f*age);
            if(age<.77f)
            {
                float flash=1-Ramp(.05f,.76f,age);
                float wave=1-Pow(1-Clamp01(age/.68f),3);
                var p=site+normal*1.13f;
                Glow(p,radius*(1.28f+.42f*wave),A(Red,.75f*flash));
                Glow(p,radius*.91f,A(Heart,.85f*flash));
                Quad(p,right*radius*.145f,up*radius*1.85f,2,A(Gold,flash));
                Quad(p,right*radius*1.98f,up*radius*.18f,2,A(Heart,.88f*flash));
                for(int j=0;j<2;j++){
                    float size=wave*(j==1?.81f:.974f);
                    for(int i=0;i<=Sectors;i++){
                        int k=i%Sectors;
                        int idx=k*(Rings+1);
                        float f=Min(Rings-.001f,size*Rings);
                        int m=FloorToInt(f);
                        Vector3 at=Vector3.Lerp(ground[idx+m],ground[idx+m+1],f-m);
                        float lift=Sin(wave*PI)*(j==1?1.1f:.34f)+.11f;
                        int n=points.Count;Color c=A(j==1?Gold:Heart,flash);
                        V(at+normal*lift*.28f,0,0,5,0,c);
                        V(at+normal*lift*1.68f,0,1,5,0,c);
                        if(i>0)Join(n-2,n);
                    }
                }
            }
            if(fire>.005f){
                for(int band=0;band<4;band++)
                {
                    int index=band==0?9:band==1?7:band==2?4:2;
                    int levels=4;
                    for(int i=0;i<=Sectors;i++){
                        int k=i%Sectors;float a=i*Tau/Sectors;
                        float phase=Tau*k/Sectors;
                        int baseId=k*(Rings+1)+index;
                        float dist=limits[k];
                        float energy=Clamp01((dist-.18f)*1.5f)*fire*Ramp(0,.14f,age);
                        float tongue=Sin(phase*6f+band*4.6f+t*1.5f);
                        float jet=Pow(Abs(tongue),5f);
                        float openness=1-.42f*burst*(1-jet);
                        float bend=Sin(phase*4+t*3.5f+band*1.4f);
                        float height=.63f+.21f*bend+.17f*Cos(t*6.2f+phase*11)+.29f*Seed(13*band+3*k);
                        float h=height*(band==0?1.47f:band==1?1.11f:band==2?.86f:1.25f)+burst*(band==0?1.92f:1.38f)*(.26f+1.72f*jet);
                        var tilt=Vector3.Cross(normal,rays[k])*bend*.188f;
                        Vector3 anchor=ground[baseId];
                        for(int j=0;j<=levels;j++)
                        {
                            int n=points.Count;
                            float u=j/(float)levels;
                            var shift=(rays[k]*((band==0?-.11f:.12f)+burst*.21f)+tilt+east*.135f)*u*u*h;
                            var pt=anchor+(Vector3.up*u*h+shift)*energy;
                            V(pt,a*(band==3?.96f:2.24f)+band*8,u,4,band,A(Heart,energy*openness));
                            if(i>0&&j>0)Join(n-levels-2,n-1);
                        }
                    }
                }
            }
            // A burst of glowing airborne fragments, followed by small rising cinders.
            if(age<1.65f)for(int j=0;j<61;j++)
            {
                int k=j*43%Sectors;var dir=rays[k];
                float l=age/(.47f+Seed(j+8)*1.18f);
                if(l>=1)continue;
                float speed=limits[k]*(.48f+.5f*Seed(j+26));
                float lift=1.03f+3.49f*Seed(j+54);
                Vector3 p=site+dir*(speed*l)+normal*(.27f+4*lift*l*(1-l));
                Vector3 slope=dir*speed+normal*(4*lift*(1-2*l));
                Spark(p,slope*(.022f+.021f*Seed(j+9)),.044f+.049f*(1-l),A(j%2==0?Gold:Heart,1-l*l));
            }
            for(int j=0;j<97;j++){
                float f=Repeat(Seed(117+j)+age*(.48f+Seed(j+198)*.62f),1);
                int k=j*61%Sectors;
                int band=2+j*3%8;
                Vector3 p=ground[k*(Rings+1)+band]+Vector3.up*f*(1.5f+Seed(j+37)*1.64f);
                p+=east*(f*.46f)+north*(Sin(11*f+Seed(j)*9)*f*.22f);
                float glow=Sin(f*PI)*Sqrt(life)*Clamp01(limits[k]);
                float scale=.011f+.03f*Seed(j+21);
                Spark(p,(Vector3.up+east*.35f)*scale*2.37f,scale,A(f<.51f?Heart:j%2==0?Gold:Red,glow));
            }
        }
    }
}
