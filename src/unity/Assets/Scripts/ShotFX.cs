using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace HeatRoyale
{
    // Ribbons, particles and contact bursts share one depth-tested draw call.
    // Thickness is expressed at an 800px reference height, depth remains in world space.
    public sealed partial class ShotFX
    {
        struct Shot
        {
            public Vector3 start,end,normal; public Finish finish;
            public int gun;
            public float age,life;
            public bool own;
        }
        readonly Shot[] shots=new Shot[96];
        int personal,others;
        readonly Camera cam;
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly List<Vector3> positions=new List<Vector3>(20000);
        readonly List<Color32> tint=new List<Color32>(20000);
        readonly List<int> indices=new List<int>(30000);
        readonly Color[] edge={Color.white,Art.Tint("C72318"),Art.Tint("0562B7"),Art.Tint("FF6814"),Art.Tint("277107")};
        readonly Color[] glow={Color.white,Art.Tint("FF5015"),Art.Tint("16E5FF"),Art.Tint("FFBD09"),Art.Tint("AAFF15")};
        readonly Color[] fire={Color.white,Art.Tint("FFBD32"),Art.Tint("A4FFFF"),Art.Tint("FFED4F"),Art.Tint("EFFF7D")};
        Vector3 eye,up,right,forward;
        float pixel;
        public ShotFX(Transform parent,Camera camera)
        {
            cam=camera;
            var g=Art.Group(parent,"Ballistics").gameObject;
            g.layer=10;
            mesh=new Mesh{name="Tracer ribbons"};mesh.MarkDynamic();
            g.AddComponent<MeshFilter>().sharedMesh=mesh;
            renderer=g.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=new Material(Resources.Load<Shader>("Tracer"));
            renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            renderer.enabled=false;
        }
        // Keep the player's rounds independent of high crossfire.
        int Slot(bool own)=>own?personal++%16:16+others++%80;
        public void Surface(Vector3 start,Vector3 end,int gun,bool own,Finish finish,Vector3 normal)
        {
            shots[Slot(own)]=new Shot{start=start,end=end,gun=gun,own=own,finish=finish,normal=normal,life=.31f};
        }
        public void Clear(){ResetCuts19();ClearWarmth();ClearCombat();ClearFlightTraces();System.Array.Clear(travelBits,0,travelBits.Length);ArsenalFX.Clear();System.Array.Clear(shots,0,shots.Length);renderer.enabled=false;}
        public void Tick(float dt)
        {
            ArsenalFX.Tick(dt);FadeFlightTraces(dt);
            for(int i=0;i<shots.Length;i++)if(shots[i].life>0)
            {
                shots[i].age+=dt;
                if(shots[i].age>=shots[i].life)shots[i].life=0;
            }
        }
        public void Render()
        {
            eye=cam.transform.position;forward=cam.transform.forward;up=cam.transform.up;right=cam.transform.right;
            pixel=Mathf.Tan(cam.fieldOfView*Mathf.Deg2Rad*.5f)/400;
            positions.Clear();indices.Clear();tint.Clear();
            RenderWarmth();
            RenderArsenal();
            RenderCombat();RenderCuts19();RenderBurn20();
            DrawFlightTraces();DrawTravelBits();
            // Draw friendly tracers last for readability. All still respect opaque scenery.
            for(int i=shots.Length-1;i>=0;i--)
            {
                ref Shot s=ref shots[i];if(s.life<=0)continue;
                SurfaceHit(s);
            }
            renderer.enabled=positions.Count!=0;
            if(!renderer.enabled)return;
            mesh.Clear(false);mesh.SetVertices(positions);mesh.SetColors(tint);mesh.SetTriangles(indices,0,false);
            mesh.bounds=new Bounds(eye,Vector3.one*440);
        }
        float Z(Vector3 p)=>Vector3.Dot(p-eye,forward);
        static Color C(Color c,float a){c.a=Mathf.Clamp01(a);return c;}
        void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color ca,Color cb)
        {
            int n=positions.Count;if(n>=65000)return;
            positions.Add(a);positions.Add(b);positions.Add(c);positions.Add(d);
            tint.Add(ca);tint.Add(ca);tint.Add(cb);tint.Add(cb);
            indices.Add(n);indices.Add(n+1);indices.Add(n+2);
            indices.Add(n+2);indices.Add(n+1);indices.Add(n+3);
        }
        void Stroke(Vector3 a,Vector3 b,float wa,float wb,Color c)
        {
            if(c.a<.012f)return;
            float za=Z(a),zb=Z(b);
            const float near=.16f;
            if(za<near&&zb<near)return;
            if(za<near){a=Vector3.Lerp(a,b,(near-za)/(zb-za));za=near;}
            if(zb<near){b=Vector3.Lerp(b,a,(near-zb)/(za-zb));zb=near;}
            Vector3 tangent=(b-eye)*za-(a-eye)*zb;
            Vector3 normal=Vector3.Cross(forward,tangent).normalized*(pixel*.5f);
            Vector3 da=normal*(za*wa),db=normal*(zb*wb);
            Quad(a-da,a+da,b-db,b+db,c,c);
        }
        Vector3 Rad(float a)=>right*Mathf.Cos(a)+up*Mathf.Sin(a);
        void Ring(Vector3 p,float radius,float w,Color color,float phase=0,float sweep=6.283185f)
        {
            float z=Z(p);if(z<.25f||color.a<.012f)return;
            Vector3 dir=Rad(phase)*pixel*z;
            int steps=Mathf.Max(8,Mathf.CeilToInt(sweep*6));
            for(int k=1;k<=steps;k++)
            {
                Vector3 next=Rad(phase+sweep*k/steps)*pixel*z;
                Quad(p+dir*(radius-w),p+dir*radius,p+next*(radius-w),p+next*radius,color,color);
                dir=next;
            }
        }
        void Star(Vector3 p,int gun,float r,float alpha,float spin)
        {
            float z=Z(p);if(z<.17f)return;
            for(int i=0;i<4;i++)
            {
                Vector3 q=p+Rad(spin+i*Mathf.PI*.5f)*(r*pixel*z*(i%2==0?1:.74f));
                Stroke(p,q,r*.76f,0,C(glow[gun],alpha));
                Stroke(p,q,r*.36f,0,C(Color.white,alpha));
            }
        }
        // Uniform screen-space advance even when the near end is much closer to the camera.
        Vector3 Along(Vector3 a,Vector3 b,float t)
        {
            float za=Z(a),zb=Z(b);
            if(za<.1f||zb<.1f)return Vector3.Lerp(a,b,t);
            return Vector3.Lerp(a,b,t*za/Mathf.Lerp(zb,za,t));
        }
    }
}
