using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // Each segment is modelled in its own rest frame. One draw mesh and one
    // silhouette depth pass keep the apparition translucent without showing
    // the reverse side of its armour, skull or fingers through the front.
    internal sealed partial class ApolloFigure21
    {
        const int Body=0,Head=1,Sun=2,Outer=3,Arm=4,Fore=5,Grip=6,LeftArm=7,LeftFore=8,Palm=9,Mantle=10;
        const int Skin=0xEDA56B,Shadow=0xAE4F37,Rose=0xB6573A,Dark=0x4E1C29,
                  Hair=0x943322,Copper=0xCC5520,Harvest=0xF78822,Gold=0xFFB729,
                  Amber=0xCE6319,Sunlit=0xFFEB8A,Core=0xFFFFE2,Flame=0xFF6421,
                  Silk=0xFFF1CC,Cloth=0xE2B288,Garnet=0xAB2440,Red=0xEE3F26,Indigo=0x462041;
        const float Tau=2*PI;
        readonly Transform root;
        readonly Mesh mesh;
        bool onPalm;
        readonly Material mat;
        readonly Vector4[] joints=new Vector4[33];
        static readonly int RigId=Shader.PropertyToID("_ApolloRig21"), ClockId=Shader.PropertyToID("_ApolloBeat21");
        static Vector3 V(float x,float y,float z=0)=>new Vector3(x,y,z);
        static Vector3 At(float a)=>V(Cos(a),Sin(a));
        static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static Vector3 Unit(Vector3 p)=>p.normalized;
        internal Vector3 Tip{get;private set;}
        internal ApolloFigure21(Transform parent)
        {
            var node=new GameObject("Phoebus • chryselephantine apparition");
            root=node.transform;root.SetParent(parent,false);
            var sculpt=new Sculpt();
            sculpt.Face();sculpt.Bust();sculpt.Limbs();sculpt.Sceptre();sculpt.Corona();
            mesh=sculpt.Bake();
            node.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=node.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.lightProbeUsage=LightProbeUsage.Off;
            renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
            mat=new Material(Resources.Load<Shader>("ApolloFigure21"));
            renderer.sharedMaterial=mat;
            Hide();
        }
        // Head, mantle, sceptre and aureole share this single renderer.
        // Inspection cameras are closer to eye level than the world camera.
        internal void SetLayer21(int layer)
        {
            if(!root)return;
            if(root.gameObject.layer!=layer)root.gameObject.layer=layer;
            onPalm=layer==9||layer==10;
        }
        internal void Dispose()
        {
            if(root)Object.Destroy(root.gameObject);
            if(mat)Object.Destroy(mat);
            if(mesh)Object.Destroy(mesh);
        }
        internal void Hide(){if(root&&root.gameObject.activeSelf)root.gameObject.SetActive(false);}
        void Set(int j,Vector3 p,Quaternion q,float size=1){
            var m=Matrix4x4.TRS(p,q,Vector3.one*size);
            for(int i=0;i<3;i++)joints[j*3+i]=m.GetRow(i);
        }
        void Bone(int j,Vector3 a,Vector3 b,Vector3 reference)
        {
            var y=Unit(b-a);
            var z=Unit(reference-y*Vector3.Dot(reference,y));
            Set(j,a,Quaternion.LookRotation(z,y));
        }
        // Law-of-cosines elbow solve. The biceps and vambrace are rigid,
        // with ball-shaped overlapping ends for the radius and humerus.
        Vector3 Reach(int id,Vector3 shoulder,Vector3 destination,Vector3 pole)
        {
            Vector3 v=destination-shoulder,f=Unit(v);
            float d=Clamp(v.magnitude,2,20.2f);
            var end=shoulder+d*f;
            float a=(d*d+11*11-9.5f*9.5f)/(2*d);
            Vector3 elbow=shoulder+a*f+Sqrt(Max(0,121-a*a))*Unit(pole-f*Vector3.Dot(pole,f));
            Bone(id,shoulder,elbow,Vector3.forward);
            Bone(id+1,elbow,end,Vector3.up);
            return end;
        }
        internal void Pose(Vector3 origin,Vector3 target,float unit,float seconds)
        {
            if(seconds<0||seconds>=20.6f){Hide();return;}
            if(!root.gameObject.activeSelf)root.gameObject.SetActive(true);
            // Global time animates the cloth, corona, breath and lifetime.
            // The local score is a closed four-second movement that settles
            // back into the same resting pose before the next solar cast.
            float t=seconds,cycle=Repeat(t,4),offset=Sin(Floor(t*.25f)*2.37f);
            float emerge=Ease(0,.87f,t),lift=Ease(.64f,1.74f,cycle),gather=Ease(1.74f,2.04f,cycle),
                  lash=Ease(2.04f,2.4f,cycle),settle=Ease(2.48f,3.84f,cycle),fade=Ease(19.13f,20.6f,t);
            Vector3 dir=target-origin;
            if(!onPalm)dir.y=0;
            if(dir.sqrMagnitude<(onPalm?1e-9f:.01f))dir=Vector3.forward;
            unit=Max(onPalm?.00001f:.001f,unit);
            root.localScale=Vector3.one*unit;
            var orientation=Quaternion.LookRotation(dir);
            root.SetPositionAndRotation(origin+(orientation*Vector3.up)*unit*(.48f*Sin(2.85f*t)-11*(1-emerge)+4*fade),
                orientation);
            float draw=lift-lash,drive=lash-settle;
            var turn=Quaternion.Euler(3.2f*drive,-5+19*draw-8*drive,1+5*draw-5*drive);
            var body=V(0,17,0)-turn*V(0,17,0);
            var neck=body+turn*V(0,27,.6f);
            Set(Body,body,turn);
            Set(Mantle,body,turn);
            float incline=onPalm?8:40;
            Set(Head,neck,Quaternion.Euler(incline-(onPalm?8:21)*(1-emerge)-5*draw+7*drive,1+8*draw-6*drive,(3+2*offset)*draw-3*drive));
            var center=onPalm?V(0,34,-7):V(0,43,-8);
            float size=.48f+.52f*Ease(.04f,.96f,t)+.07f*Sin(t*2.9f);
            Set(Sun,center,Quaternion.Euler(incline,0,17*t+11*drive),size);
            Set(Outer,center,Quaternion.Euler(incline,0,-7*t-8*drive),size);
            Vector3 r=body+turn*V(9.8f,21,.04f);
            Vector3 aim=Vector3.Lerp(V(20,12,10),V(21.8f+offset,31.3f-1.05f*offset,7+offset),lift)+V(-1.57f,1.24f,-1)*gather;
            aim=Vector3.Lerp(aim,V(17.1f,13.6f+offset,16.3f),lash);
            aim=Vector3.Lerp(aim,V(20,12,10),settle);
            var hand=Reach(Arm,r,aim,V(1,-1,-.88f));
            var axis=Quaternion.Euler(22+7*(lift-settle)-11*(gather-settle)+91*drive,
                                      -7*drive,-23+10*(lift-settle)-4*(gather-settle)+19*drive+4*offset*draw);
            Set(Grip,hand,axis);
            Tip=root.TransformPoint(hand+axis*V(0,14.7f,0));
            Vector3 l=body+turn*V(-9.8f,21,0);
            var command=Vector3.Lerp(V(-16,12,8),V(-16-offset,17+1.4f*offset,15),lift-settle);
            command=Vector3.Lerp(command,V(-24,16,10),drive);
            var palm=Reach(LeftArm,l,command,V(-1,-1,-.44f));
            Set(Palm,palm,Quaternion.Euler(21+13*(lift-settle),26-24*draw,13+19*draw-23*drive));
            mat.SetVectorArray(RigId,joints);
            mat.SetVector(ClockId,new Vector4(t,emerge,fade,Exp(-20*(cycle-2.4f)*(cycle-2.4f))));
        }

        sealed partial class Sculpt
        {
            readonly List<Vector3> p=new List<Vector3>(),n=new List<Vector3>();
            readonly List<Vector2> uv=new List<Vector2>();
            readonly List<Color32> color=new List<Color32>();
            readonly List<int> indices=new List<int>();
            int joint;
            static float Finish(int c)=>c==Sunlit||c==Core||c==Flame?2:
                c==Gold||c==Amber||c==Harvest?1:0;
            int Point(Vector3 v,Vector3 normal,int c,float flow=0)
            {
                int i=p.Count;p.Add(v);n.Add(normal.normalized);
                uv.Add(new Vector2(joint,flow));
                color.Add(new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,(byte)(Finish(c)*100)));
                return i;
            }
            void Link(int a,int b,int c,int d){
                indices.Add(a);indices.Add(b);indices.Add(c);
                indices.Add(a);indices.Add(c);indices.Add(d);
            }
            void Strip(int first,int count)
            {
                for(int j=0;j<count;j++){
                    int a=first+j,b=first+(j+1)%count;
                    Link(a,b,b-count,a-count);
                }
            }
            void Facet(Vector3 a,Vector3 b,Vector3 c,int hue){
                Vector3 normal=Vector3.Cross(b-a,c-a);
                if(normal.z<0)normal=-normal;
                indices.Add(Point(a,normal,hue));indices.Add(Point(b,normal,hue));indices.Add(Point(c,normal,hue));
            }
            void Petal(Vector3 a,Vector3 b,Vector3 bulge,float fat,int hue,int underside){
                var side=Unit(Vector3.Cross(Vector3.forward,b-a))*fat;
                Vector3 center=Vector3.Lerp(a,b,.39f),peak=center+bulge;
                Facet(a,center+side,peak,hue);Facet(center+side,b,peak,hue);
                Facet(a,peak,center-side,underside);Facet(peak,b,center-side,underside);
            }
            void Ball(int hue,Vector3 pos,Vector3 size,float angle=0,int slices=14,int steps=9)
            {
                var q=Quaternion.Euler(0,0,angle);
                for(int i=0;i<=steps;i++){
                    float t=(i/(float)steps-.5f)*PI;
                    int start=p.Count;
                    for(int j=0;j<slices;j++){
                        float a=Tau*j/slices;
                        Vector3 v=V(Sin(a)*Cos(t),Sin(t),Cos(a)*Cos(t));
                        Point(pos+q*Vector3.Scale(v,size),q*V(v.x/size.x,v.y/size.y,v.z/size.z),hue);
                    }
                    if(i!=0)Strip(start,slices);
                }
            }
            void Loop(int hue,Vector3 m,float r,float w,int segments=52,float a=0,float arc=Tau)
            {
                for(int j=0;j<=segments;j++){
                    var v=At(a+arc*j/segments);
                    int start=p.Count;
                    for(int i=0;i<6;i++){
                        float b=Tau*i/6;
                        var norm=v*Sin(b)+Vector3.forward*Cos(b);
                        Point(m+v*r+norm*w,norm,hue);
                    }
                    if(j!=0)Strip(start,6);
                }
            }
            void Band(int hue,float y1,float y2,float r1,float r2,int count=18)
            {
                for(int i=0;i<2;i++){
                    int start=p.Count;
                    for(int j=0;j<count;j++){
                        float a=j*Tau/count;
                        Vector3 v=V(Sin(a),0,Cos(a));
                        Vector3 normal=v+Vector3.up*((r1-r2)/(y2-y1));
                        Point((i==0?r1:r2)*v+V(0,i==0?y1:y2),normal,hue);
                    }
                    if(i>0)Strip(start,count);
                }
            }
            void Line(int hue,float a,float b,params Vector3[] pts){Tube(hue,a,b,0,6,pts);}
            void Tube(int hue,float a,float b,float swell,int sides,params Vector3[] pts)
            {
                Vector3 axis=Vector3.forward;
                for(int j=0;j<pts.Length;j++){
                    float t=j/(float)(pts.Length-1);
                    Vector3 tangent=Unit(pts[Min(j+1,pts.Length-1)]-pts[Max(j-1,0)]);
                    if(Abs(Vector3.Dot(tangent,axis))>.991f)axis=Vector3.up;
                    var v=Unit(Vector3.Cross(axis,tangent));axis=Vector3.Cross(tangent,v);
                    float radius=Max(.003f,Lerp(a,b,t)+swell*Sin(t*PI));
                    int k=p.Count;
                    for(int i=0;i<sides;i++){
                        var z=axis*Cos(i*Tau/sides)+v*Sin(i*Tau/sides);
                        Point(pts[j]+z*radius,z,hue);
                    }
                    if(j>0)Strip(k,sides);
                }
            }
            internal Mesh Bake(){
                var mesh=new Mesh{name="Phoebus • citharoedus",indexFormat=IndexFormat.UInt32};
                mesh.SetVertices(p);mesh.SetNormals(n);mesh.SetColors(color);mesh.SetUVs(0,uv);
                mesh.SetTriangles(indices,0,false);
                mesh.bounds=new Bounds(V(0,22,8),V(110,98,99));
                return mesh;
            }
        }
    }
}
