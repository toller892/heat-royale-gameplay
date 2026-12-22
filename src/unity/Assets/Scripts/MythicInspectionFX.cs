using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // A single transient mesh per frame. A shared draw call for projected
    // geometry, true 3D surfaces, moving hand contacts and receiver sockets.
    // Deliberately separate from the shot pool, combat clock and world decals.
    internal sealed partial class MythicInspectionFX
    {
        readonly List<Vector3> vertices=new List<Vector3>(16384);
        readonly List<Color32> colors=new List<Color32>(16384);
        readonly List<int> indices=new List<int>(32768);
        internal int VertexCount=>vertices.Count;
        Mesh mesh;
        Material material;
        float alpha,t;
        Vector3 hub,muzzle,stock,crown,grip,eyeLocal;
        Matrix4x4 barrel;
        const float Tau=2*PI;
        const int Milk=0xFFFFEF,Ink=0x132645,Sun=0xFFCE4B,Gold=0xFF922B,Sky=0x61F5FF;
        static Vector3 P(float x,float y,float z=0)=>new Vector3(x,y,z);
        static Vector3 R(float angle)=>P(Cos(angle),Sin(angle));
        static Vector3 Normal(Vector3 d)=>P(-d.y,d.x).normalized;
        static float S(float a,float b,float v)=>SmoothStep(0,1,InverseLerp(a,b,v));
        static Vector3 Mix(Vector3 a,Vector3 b,float x)=>Vector3.LerpUnclamped(a,b,x);
        Color32 Shade(int c,float v=1)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(Clamp01(v*alpha)*255));
        void Vertex(Vector3 p,Color32 tint){vertices.Add(p);colors.Add(tint);}
        void Face(int a,int b,int c){indices.Add(a);indices.Add(b);indices.Add(c);}
        void Tri(Vector3 a,Vector3 b,Vector3 c,int body,int tip,float v=1)
        {
            int n=vertices.Count;
            var baseColor=Shade(body,v);
            Vertex(a,baseColor);Vertex(b,baseColor);Vertex(c,Shade(tip,v));Face(n,n+1,n+2);
        }
        void Line(Vector3 a,Vector3 b,float ra,float rb,int color,float v=1)
        {
            if(v<.003f)return;
            Vector3 axis=Normal(b-a);
            int n=vertices.Count;
            var col=Shade(color,v);
            Vertex(a-axis*ra,col);Vertex(a+axis*ra,col);
            Vertex(b-axis*rb,col);Vertex(b+axis*rb,col);
            Face(n,n+1,n+2);Face(n+2,n+3,n+1);
        }
        void Ray(Vector3 a,Vector3 b,float r,int c,float v=1)
        {
            Line(a,b,2.8f*r,2.8f*r,c,.21f*v);
            Line(a,b,r,r,c,v);
            Line(a,b,r*.38f,r*.38f,Milk,v);
        }
        void Oval(Vector3 p,Vector3 x,Vector3 y,int c,int edge,float a=1,float e=1,int steps=18)
        {
            int n=vertices.Count;
            Vertex(p,Shade(c,a));
            var col=Shade(edge,a*e);
            for(int j=0;j<steps;j++)
            {
                float u=j*Tau/steps;
                Vertex(p+x*Cos(u)+y*Sin(u),col);
                Face(n,n+j+1,n+1+((j+1)%steps));
            }
        }
        void Disc(Vector3 p,float radius,int c,float v=1,int steps=16)
            =>Oval(p,P(radius,0),P(0,radius),c,c,v,1,steps);
        void Glow(Vector3 p,float radius,int c,float v=.45f)
            =>Oval(p,P(radius,0),P(0,radius),c,c,v,0,22);
        void Ring(Vector3 p,float r,float stroke,int c,float v=1,float start=0,float sweep=Tau,float ratio=1)
        {
            if(v<.003f||r<.001f)return;
            int n=vertices.Count,steps=Clamp(CeilToInt(7*r*sweep),12,52);
            var col=Shade(c,v);
            for(int j=0;j<=steps;j++)
            {
                float a=start+sweep*j/steps;
                Vector3 d=P(Cos(a),Sin(a)*ratio);
                Vertex(p+d*(r-stroke),col);Vertex(p+d*(r+stroke),col);
                if(j>0){Face(n,n+1,n+2);Face(n+2,n+1,n+3);n+=2;}
            }
        }
        void Star(Vector3 p,float size,int c,float angle=0)
        {
            Glow(p,size*1.5f,c,.42f);
            for(int j=0;j<4;j++)
            {
                var axis=R(angle+j*PI*.5f)*size;
                var side=Normal(axis)*(.16f*size);
                Tri(p+side,p-side,p+axis*(j%2==0?1:.7f),Milk,c);
            }
        }
        void Jewel(Vector3 p,Vector3 axis,float width,int c,int edge)
        {
            var side=Normal(axis)*width;
            Tri(p-side,p,p+axis,Milk,c);
            Tri(p+side,p,p+axis,c,edge);
            Tri(p-side,p,p-axis,c,edge);
            Tri(p+side,p,p-axis,edge,c);
        }
        Vector3 Socket(float along,float radius=0,float phase=0)
            =>barrel.MultiplyPoint3x4(P(Cos(phase)*radius,.052f+Sin(phase)*radius,Lerp(stock.z,muzzle.z,along)));
        internal void Clear()
        {
            miniature21?.Hide();
            ResetDraw21();
        }
        void ResetDraw21()
        {
            PalmVisible21=false;Landed21=0;
            vertices.Clear();colors.Clear();indices.Clear();
        }
        internal void Dispose()
        {
            miniature21?.Dispose();miniature21=null;
            if(mesh)Object.Destroy(mesh);
            if(material)Object.Destroy(material);
            Clear();
        }
        internal void Draw(int id,float progress,Camera cam,Transform item,bool firstPerson,Vector3? contactWorld=null)
        {
            ResetDraw21();
            DrawMesh21(id,progress,cam,item,firstPerson,contactWorld);
            if(!PalmVisible21)miniature21?.Hide();
        }
        void DrawMesh21(int id,float progress,Camera cam,Transform item,bool firstPerson,Vector3? contactWorld)
        {
            if(!cam||!item||!Arsenal.IsMythic(id)||progress<=0||progress>=1)return;
            if(!mesh)
            {
                mesh=new Mesh{name="Mythic inspection • hand-driven reveal"};
                mesh.MarkDynamic();
                material=new Material(Resources.Load<Shader>("Tracer")){renderQueue=3031};
            }
            var form=ArsenalArt.Shape(id,6);
            stock=form.mesh.bounds.min;muzzle=form.tip;
            var socket=item.TransformPoint(P(0,.06f,form.mesh.bounds.center.z));
            Vector3 view=cam.transform.InverseTransformPoint(socket);
            if(view.z<=.09f)return;
            float port=2*Tan(.5f*cam.fieldOfView*Deg2Rad)*view.z;
            // Camera space keeps the silhouette stable while the wrist turns.
            // Every contact still starts in the receiver/hand's true 3D frame.
            float unit=port*(firstPerson?.224f:.107f);
            if(!firstPerson)unit=Min(unit,item.lossyScale.z*.91f);
            Matrix4x4 basis=Matrix4x4.TRS(socket,cam.transform.rotation,Vector3.one*unit);
            barrel=basis.inverse*item.localToWorldMatrix;
            hub=Socket(.48f,.18f,PI*.5f);
            grip=contactWorld.HasValue?basis.inverse.MultiplyPoint3x4(contactWorld.Value):hub;
            eyeLocal=-view/unit;
            crown=firstPerson?P(-view.x/unit,.76f-view.y/unit,-.028f):P(-2.57f,1.44f,0);
            if(!firstPerson&&id==86)
            {
                // The bowstring faces the third-person lens and clears the
                // stock even when the character rolls the receiver inwards.
                grip.z-=.31f;
                crown+=P(-.24f,.19f,-.58f);
            }
            t=progress;
            alpha=S(.112f,.223f,t)*S(.964f,.889f,t);
            if(alpha<.001f)return;
            if(id==92)PalmWrath21(firstPerson,basis,unit);
            else if(id==91)Orrery20(firstPerson);
            else if(id==90)Manta19(firstPerson);
            else Stage11(id,firstPerson);
            if(vertices.Count==0)return;
            mesh.Clear(false);
            mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(indices,0,true);
            var pass=new RenderParams(material){camera=cam,layer=item.gameObject.layer,
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false,
                worldBounds=new Bounds(socket,Vector3.one*(unit*10+2))};
            Graphics.RenderMesh(pass,mesh,0,basis);
        }
    }
}
