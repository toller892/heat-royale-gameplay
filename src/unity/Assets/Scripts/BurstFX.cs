using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    // All concurrent detonations share a dynamic mesh and a single transparent pass.
    public sealed class BurstFX
    {
        const float Tau = 6.2831853f, Lifetime = 1.08f;
        struct Burst
        {
            public Vector3 origin;
            public float age, rotation, distance;
            public bool fruit;
        }

        readonly Burst[] active = new Burst[12];
        readonly List<Vector3> vertices = new List<Vector3>(24576);
        readonly List<Color32> colors = new List<Color32>(24576);
        readonly List<int> indices = new List<int>(73728);
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly Transform camera;
        int count, seed;
        float opacity;
        Vector3 right, up, front;

        public BurstFX(Transform root, Camera camera)
        {
            this.camera = camera.transform;
            var obj = Art.Group(root,"Burst trails").gameObject;
            obj.layer = 10;
            mesh = new Mesh { name="Festival bursts", indexFormat=IndexFormat.UInt32 };
            mesh.MarkDynamic();
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = new Material(Resources.Load<Shader>("Blast"));
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.enabled = false;
        }

        public void Detonate(Vector3 at, bool durian, float delay=0)
        {
            int slot = 0;
            if(count < active.Length) slot = count++;
            else for(int i=1;i<count;i++)
                if(active[i].age>active[slot].age) slot=i;
            active[slot] = new Burst { origin=at, fruit=durian, age=-delay, rotation=(++seed%97)*2.4f };
        }

        public void Clear()
        {
            count=0;
            renderer.enabled=false;
            mesh.Clear();
        }

        public void Tick(float dt)
        {
            if(count==0) return;
            Vector3 eye=camera.position;
            for(int i=count-1;i>=0;i--)
            {
                active[i].age+=dt;
                if(active[i].age>=Lifetime) active[i]=active[--count];
                else active[i].distance=Vector3.Distance(eye,active[i].origin);
            }
            // Draw explosions back to front, including a chain triggered in the same frame.
            for(int i=1;i<count;i++)
            {
                var b=active[i];
                int j=i;
                while(j>0 && active[j-1].distance<b.distance) {active[j]=active[j-1];j--;}
                active[j]=b;
            }
            vertices.Clear(); colors.Clear(); indices.Clear();
            right=camera.right; up=camera.up; front=-camera.forward;
            for(int i=0;i<count;i++)
            {
                var b=active[i];
                if(b.age<0||Vector3.Dot(eye-b.origin,front)<-5f)continue;
                opacity=Mathf.Lerp(.16f,1f,Mathf.SmoothStep(0,1,(b.distance-.35f)/3.15f));
                Draw(b);
            }
            renderer.enabled=vertices.Count!=0;
            mesh.Clear();
            if(vertices.Count==0)return;
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(indices,0,true);
        }

        int Point(Vector3 p,Color c,float strength)
        {
            c.a=opacity*strength;
            colors.Add(c);
            vertices.Add(p);
            return vertices.Count-1;
        }
        void Tri(int a,int b,int c)
        {
            indices.Add(a);indices.Add(b);indices.Add(c);
        }
        void Quad(int a,int b,int c,int d)
        {
            Tri(a,b,c);Tri(c,d,a);
        }
        static float Ease(float t)
        {
            float f=1-Mathf.Clamp01(t);
            return 1-f*f*f;
        }
        static float Fade(float t,float start,float end) => 1-Mathf.SmoothStep(0,1,(t-start)/(end-start));
        static Vector3 Ray(float angle,Vector3 x,Vector3 y) => x*Mathf.Cos(angle)+y*Mathf.Sin(angle);
        static Color RGB(int r,int g,int b) => new Color32((byte)r,(byte)g,(byte)b,255);

        // Three rings of a faceted rising dome. The bright top lobe rolls up as the rim cools.
        void Puff(Vector3 p,float size,float angle,Color edge,Color heart,float alpha)
        {
            if(alpha<.015f || size<=0)return;
            int center=Point(p+(front+up*.18f)*size,heart,alpha);
            int rim=vertices.Count;
            for(int i=0;i<9;i++)
            {
                Vector3 radial=Ray(angle+i*Tau/9,right,up);
                float sun=.38f+.29f*Vector3.Dot(radial,up);
                Point(p+radial*size,edge,alpha);
                Point(p+(radial*.73f+front*.68f)*size,Color.Lerp(edge,heart,sun),alpha);
                Point(p+(radial*.43f+front*.9f+up*.12f)*size,heart,alpha);
            }
            for(int i=0;i<9;i++)
            {
                int a=rim+i*3, b=rim+(i+1)%9*3;
                Quad(a,a+1,b+1,b);
                Quad(a+1,a+2,b+2,b+1);
                Tri(center,a+2,b+2);
            }
        }

        void Ring(Vector3 at,Vector3 x,Vector3 y,float radius,float width,Color tint,float alpha)
        {
            if(alpha<=0)return;
            int previous=0;
            for(int i=0;i<=48;i++)
            {
                Vector3 n=Ray(i*Tau/48,x,y);
                int v=Point(at+n*(radius-width*2),tint,0);
                Point(at+n*(radius-width*.35f),tint,alpha);
                Point(at+n*radius,Color.white,alpha);
                if(i>0)
                {
                    Quad(previous,previous+1,v+1,v);
                    Quad(previous+1,previous+2,v+2,v+1);
                }
                previous=v;
            }
        }

        // Trihedral fruit skins / flame points. Rotating cross sections catch alternating light.
        void Spike(Vector3 root,Vector3 axis,float width,float roll,Color shadow,Color mid,Color edge,float alpha)
        {
            Vector3 side=Vector3.Cross(axis,front).normalized;
            Vector3 other=Vector3.Cross(side,axis).normalized;
            int end=Point(root+axis,edge,alpha);
            int a=Point(root+Ray(roll,side,other)*width,shadow,alpha);
            int b=Point(root+Ray(roll+Tau/3,side,other)*width,mid,alpha);
            int c=Point(root+Ray(roll-Tau/3,side,other)*width,edge,alpha);
            Tri(a,b,end);Tri(b,c,end);Tri(c,a,end);Tri(a,b,c);
        }

        void Draw(Burst b)
        {
            float t=b.age;
            bool fruit=b.fruit;
            Color dark=fruit?RGB(7,93,46):RGB(183,24,58);
            Color shell=fruit?RGB(83,192,15):RGB(254,63,12);
            Color light=fruit?RGB(211,255,39):RGB(255,179,13);
            Color core=fruit?RGB(255,211,11):RGB(255,239,105);
            Color white=RGB(255,255,222);
            Color soot=fruit?RGB(48,112,84):RGB(90,58,84);
            Color steam=fruit?RGB(202,250,127):RGB(244,185,147);
            float open=Ease((t+.018f)/.21f);
            Vector3 at=b.origin+Vector3.up*((fruit?.32f:.04f)*open+t*.6f);

            Ring(b.origin+Vector3.up*.08f,Vector3.right,Vector3.forward,
                .65f+(fruit?4.15f:3.55f)*Ease(t/.71f),.26f-.22f*Ease(t/.85f),light,Fade(t,.2f,.63f));
            Ring(at,right,up,.32f+2.71f*Ease(t/.45f),.19f-.12f*Ease(t/.38f),light,.87f*Fade(t,.09f,.41f));

            // A dark rolling edge survives the flash and then separates into small puffs.
            for(int i=0;i<10;i++)
            {
                float a=b.rotation+Tau*i/10;
                float u=t-.06f-(i%4)*.023f;
                if(u<0)continue;
                Vector3 outwards=Ray(a+u*.3f,right,up);
                Vector3 p=at+outwards*((1.09f+.19f*(i%3))*Ease(u/.52f))
                    +Vector3.up*(u*u*1.65f)-front*.33f;
                float size=(.52f+(i%4)*.085f)*Ease(u/.28f)*Fade(u,.39f,.99f);
                Puff(p,size,a-u,Color.Lerp(dark,soot,Ease(u/.5f)),steam,.87f*Fade(u,.21f,.9f));
            }

            float blast=open*Fade(t,.25f,.61f);
            if(blast>0)
            {
                int points=fruit?17:11;
                for(int i=0;i<points;i++)
                {
                    float a=i*Tau/points+b.rotation;
                    Vector3 radial=Ray(a,right,up);
                    Vector3 axis=radial+front*Mathf.Sin(i*9.13f)*.48f;
                    float len=(fruit?1.49f:1.87f)+.18f*(i%4);
                    Spike(at+radial*(blast*.73f),axis*(blast*len),blast*(fruit?.46f:.245f),
                        a+t*4,dark,shell,light,Fade(t,.22f,.49f));
                }
                for(int i=0;i<8;i++)
                {
                    float a=i*Tau/8+b.rotation;
                    Vector3 p=at+Ray(a+t*.65f,right,up)*(.93f*blast)+front*((i%2)*.15f);
                    float scale=(.66f+.08f*(i%3))*blast;
                    Puff(p,scale,a+t*2,dark,Color.Lerp(light,shell,Ease(t/.59f)),Fade(t,.29f,.59f));
                }
                Vector3 heart=at+front*(blast*.53f);
                Puff(heart,blast*1.18f,b.rotation,shell,core,Fade(t,.3f,.52f));
                Puff(heart+front*(blast*.57f),blast*.81f,-b.rotation,core,white,Fade(t,.11f,.35f));
                // A short-lived star of yellow-white light crosses the core.
                float flash=Fade(t,.055f,.235f);
                if(flash>0)
                {
                    int c=Point(heart+front*blast,white,flash);
                    for(int i=0;i<=24;i++)
                    {
                        Vector3 dir=Ray(Tau*i/24,right,up);
                        float length=i%12==0?3.28f:i%3==0?1.47f:.51f;
                        int v=Point(heart+dir*(length*flash),white,flash);
                        if(i>0)Tri(c,v-1,v);
                    }
                }
            }

            // Tapered ballistic streamers, their tips keep climbing after the smoke separates.
            for(int i=0;i<26;i++)
            {
                float age=t-.01f*(i%7);
                if(age<0)continue;
                float life=.62f+.075f*(i%7);
                float alpha=Fade(age,life-.24f,life);
                if(alpha<=0)continue;
                float a=i*2.399963f+b.rotation;
                Vector3 velocity=Ray(a,Vector3.right,Vector3.forward)*(3.15f+.72f*(i%6));
                velocity.y=1.65f+(i*7%13)*.506f;
                Vector3 pos=b.origin+velocity*age-Vector3.up*(age*age*6.2f);
                float width=(.031f+.009f*(i%4))*alpha;
                int prev=0;
                for(int j=0;j<=6;j++)
                {
                    float f=j/6f, u=Mathf.Max(0,age-(1-f)*.19f);
                    Vector3 point=b.origin+velocity*u-Vector3.up*(u*u*6.2f);
                    Vector3 across=Vector3.Cross(front,velocity-Vector3.up*(12.4f*u)).normalized*(width*f);
                    Color color=Color.Lerp(shell,white,f*f);
                    int v=Point(point+across,color,alpha*f);
                    Point(point-across,color,alpha*f);
                    if(j>0)Quad(prev,prev+1,v+1,v);
                    prev=v;
                }
                Vector3 axis=Ray(a+age*7,right,up);
                if(fruit && i%2==0)
                    Spike(pos,axis*(width*8),width*3.5f,a+age*11,dark,shell,light,alpha);
                else
                {
                    Vector3 side=Vector3.Cross(axis,front)*width*1.29f;
                    int v=Point(pos+axis*width*2.9f,light,alpha);
                    Point(pos+side,white,alpha);
                    Point(pos-axis*width*2.9f,light,alpha);
                    Point(pos-side,white,alpha);
                    Quad(v,v+1,v+2,v+3);
                }
            }
        }
    }
}
