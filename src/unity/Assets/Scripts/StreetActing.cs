using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    // New facial surfaces are bound into each runner's own imported head. Mesh
    // assembly is performed once per distinct character, never on a live copy.
    // Only the per-renderer weights change on the lobby, match and podium rigs.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal sealed class StreetActing
    {
        internal enum Target
        {
            Smile, Frown, Jaw, Teeth, Lift, Concentrate, Worry, Smirk, OtherSide,
            Lid, Alert, Narrow, Left, Right, Up, Down, Count
        }
        static Mesh mangoFace,kayaFace;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear()
        {
            if(mangoFace)Object.Destroy(mangoFace);
            if(kayaFace)Object.Destroy(kayaFace);
            mangoFace=kayaFace=null;
        }

        readonly SkinnedMeshRenderer runner;
        readonly bool mango;
        readonly float[] current=new float[(int)Target.Count];

        internal static StreetActing Create(Transform root,Transform[] bones,int slot)
        {
            if(slot!=3 && slot!=4)return null;
            return new StreetActing(root.Find("Runner").GetComponent<SkinnedMeshRenderer>(),slot==3);
        }

        StreetActing(SkinnedMeshRenderer body,bool isMango)
        {
            runner=body;mango=isMango;
            if(mango)
            {
                if(!mangoFace)mangoFace=new BindFace(body.sharedMesh,true).Bake();
                body.sharedMesh=mangoFace;
            }
            else
            {
                if(!kayaFace)kayaFace=new BindFace(body.sharedMesh,false).Bake();
                body.sharedMesh=kayaFace;
            }
        }
        void Weight(Target id,float weight)
        {
            int i=(int)id;
            weight=Mathf.Clamp01(weight);
            if(Mathf.Abs(current[i]-weight)<.0002f)return;
            current[i]=weight;
            runner.SetBlendShapeWeight(i,100*weight);
        }

        internal void Apply(in FaceBeat f)
        {
            // The sprinter's grin favours one corner. Kaya's eyes lead a much
            // smaller lift at the mouth, with a little cheek compression.
            float frown=Mathf.Clamp01(f.sad+.76f*f.hurt+.15f*f.warm);
            float smile=Mathf.Clamp01(f.smile+.22f*f.joy)*(1-frown);
            float jaw=Mathf.Clamp01(f.open*(mango?1.13f:.94f)+f.joy*(mango?.21f:.13f));
            float slant=Mathf.Clamp(f.slant+(mango?.42f*smile:.09f*f.gazeX),-1,1);
            Weight(Target.Smile,smile);
            Weight(Target.Frown,frown);
            Weight(Target.Jaw,jaw);
            Weight(Target.Teeth,jaw*Mathf.Clamp01(f.joy*1.3f+smile*.28f));
            Weight(Target.Lift,f.lift*(1-.74f*f.focus)+.12f*f.bright);
            Weight(Target.Concentrate,Mathf.Max(f.focus,.74f*f.hurt));
            Weight(Target.Worry,Mathf.Max(f.sad,.47f*f.warm));
            Weight(Target.Smirk,slant);
            Weight(Target.OtherSide,-slant);
            if(mango)return;
            // The lids roll over a round iris. Neither pupil changes size
            // during a blink. Slightly raise the lower lid on a genuine smile.
            float closure=Mathf.Clamp01(f.blink);
            float narrow=Mathf.Clamp01(.88f*f.squint+.19f*smile+.19f*f.warm+.22f*f.hurt);
            Weight(Target.Lid,closure);
            Weight(Target.Alert,(1-closure)*(1-narrow)*f.bright);
            Weight(Target.Narrow,(1-closure)*narrow);
            Weight(Target.Left,-f.gazeX);
            Weight(Target.Right,f.gazeX);
            Weight(Target.Up,f.gazeY);
            Weight(Target.Down,-f.gazeY);
        }

        // Author in millimetres relative to the model's bind pose. Each
        // expression is a sparse record of the surfaces it actually drives.
        sealed class BindFace
        {
            struct Offset { internal int index; internal Vector3 delta; }
            readonly List<Offset>[] offsets=new List<Offset>[(int)Target.Count];
            readonly List<Vector3> points=new List<Vector3>(),normals=new List<Vector3>();
            readonly List<Color32> paint=new List<Color32>();
            readonly List<Vector2> uv=new List<Vector2>(),ao=new List<Vector2>();
            readonly List<BoneWeight> joints=new List<BoneWeight>();
            readonly List<int> triangles=new List<int>();
            readonly Mesh source;
            readonly bool mango;
            readonly float seam;

            internal BindFace(Mesh src,bool isMango)
            {
                source=src;mango=isMango;
                seam=mango?1571:1565;
                src.GetVertices(points);src.GetNormals(normals);src.GetColors(paint);
                src.GetUVs(0,uv);src.GetUVs(2,ao);
                joints.AddRange(src.boneWeights);src.GetTriangles(triangles,0);
                for(int j=0;j<offsets.Length;j++)offsets[j]=new List<Offset>();
            }
            internal Mesh Bake()
            {
                Skin();
                Mouth();
                for(int s=-1;s<=1;s+=2)
                {
                    Brow(s);
                    if(!mango)Eye(s);
                }
                var mesh=new Mesh{name=source.name+" / facial rig"};
                mesh.SetVertices(points);mesh.SetNormals(normals);mesh.SetColors(paint);
                mesh.SetUVs(0,uv);mesh.SetUVs(1,points);mesh.SetUVs(2,ao);
                mesh.bindposes=source.bindposes;mesh.boneWeights=joints.ToArray();
                mesh.SetTriangles(triangles,0);
                var delta=new Vector3[points.Count];
                int count=mango?(int)Target.Lid:(int)Target.Count;
                for(int j=0;j<count;j++)
                {
                    foreach(var change in offsets[j])delta[change.index]+=change.delta;
                    mesh.AddBlendShapeFrame(((Target)j).ToString(),100f,delta,null,null);
                    foreach(var change in offsets[j])delta[change.index]=Vector3.zero;
                }
                return mesh;
            }

            int Add(float x,float y,float z,int rgb,float tilt=0,byte material=64)
            {
                int index=points.Count;
                points.Add(new Vector3(x,y,z)*.001f);
                normals.Add(new Vector3(.0103f*x,tilt,1).normalized);
                paint.Add(new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,material));
                uv.Add(new Vector2(x,y)*.001f);ao.Add(Vector2.zero);
                joints.Add(new BoneWeight{boneIndex0=0,weight0=1});
                return index;
            }
            void Move(int i,Target id,float x,float y,float z=0)
            {
                offsets[(int)id].Add(new Offset{index=i,delta=new Vector3(x,y,z)*.001f});
            }
            void Asymmetry(int i,float x,float y,float z)
            {
                Move(i,Target.Smirk,x,y,z);Move(i,Target.OtherSide,-x,-y,-z);
            }
            void Tri(int a,int b,int c)
            {
                triangles.Add(a);triangles.Add(b);triangles.Add(c);
            }
            void Strip(int begin,int cols)
            {
                for(int j=begin;j<points.Count-cols;j++)
                    if((j-begin)%cols!=cols-1)
                    {
                        Tri(j,j+cols,j+1);
                        Tri(j+1,j+cols,j+cols+1);
                    }
            }

            float Depth(float x)=>mango?153.3f-.0081f*x*x:148.8f-.0083f*x*x;
            void Skin()
            {
                for(int i=0;i<points.Count;i++)
                {
                    var v=points[i]*1000;
                    float x=Mathf.Abs(v.x),y=v.y;
                    // The source auto-skin lets the spine pull as much as a
                    // quarter of the lower face. Keep the features seated when
                    // turning the head and taper back into the original neck.
                    if(joints[i].boneIndex0==0 && v.z>37 && y>1495)
                    {
                        float pin=Mathf.SmoothStep(0,1,Mathf.InverseLerp(37,103,v.z))*
                                  Mathf.SmoothStep(0,1,Mathf.InverseLerp(1495,1532,y));
                        var weight=joints[i];
                        weight.weight0=Mathf.Lerp(weight.weight0,1,pin);
                        weight.weight1*=1-pin;weight.weight2*=1-pin;weight.weight3*=1-pin;
                        joints[i]=weight;
                    }
                    // A downward, nearly tangent normal is flipped by the
                    // double-sided costume shader. Round the shading across
                    // the chin silhouette into the neck and occlude its underside.
                    if(paint[i].a==26 && y>1500 && y<1600 && v.z>15)
                    {
                        float beneath=Mathf.InverseLerp(1594,1539,y)*Mathf.InverseLerp(15,68,v.z);
                        float edge=beneath*Mathf.InverseLerp(-.17f,-.85f,normals[i].y);
                        var forward=new Vector3(v.x*.009f,-.76f,.86f).normalized;
                        normals[i]=Vector3.Lerp(normals[i],forward,.91f*edge).normalized;
                        ao[i]=new Vector2(Mathf.Max(ao[i].x,.69f*edge),0);
                    }
                    if(v.z<90 || y<1510 || y>1720)continue;
                    // Stock eyebrows are thick rectangular wedges. Sink just
                    // those two disconnected islands behind the new tapered arches.
                    if(paint[i].a==255 && v.z>126 && x<85 &&
                       (mango?y>1675 && y<1696:y>1699 && y<1718))
                    {
                        points[i]-=Vector3.forward*.025f;
                        continue;
                    }
                    if(paint[i].a!=26)continue;
                    float d=y-seam;
                    float falloff=Mathf.InverseLerp(52,32,x)*Mathf.InverseLerp(25,10,Mathf.Abs(d));
                    if(falloff>0)
                    {
                        v.z=Mathf.Lerp(v.z,Depth(v.x),falloff);
                        points[i]=v*.001f;
                        var soft=new Vector3(v.x*.0125f,-.03f,1).normalized;
                        normals[i]=Vector3.Lerp(normals[i],soft,falloff).normalized;
                        ao[i]*=1-.9f*falloff;
                    }
                    float jaw=Mathf.InverseLerp(9,-11,d)*Mathf.InverseLerp(90,35,x)*
                              Mathf.InverseLerp(1510,1531,y);
                    if(jaw>0)Move(i,Target.Jaw,0,-jaw*(mango?13:10),-jaw*2.8f);
                    float cheek=Mathf.InverseLerp(13,49,x)*Mathf.InverseLerp(96,62,x)*
                        Mathf.InverseLerp(-21,21,d)*Mathf.InverseLerp(88,48,d);
                    if(cheek>0)Move(i,Target.Smile,Mathf.Sign(v.x)*cheek*2,cheek*4,cheek*1.6f);
                }
            }

            // Joined upper lip, enamel, inner mouth and lower lip. The jaw
            // hinge draws the lower contour back, leaving the philtrum still.
            void Mouth()
            {
                int start=points.Count;
                int upper=mango?0xA95041:0xC85455,lower=mango?0xC16C4E:0xDF776B;
                int crease=mango?0x572731:0x752D3B;
                for(int j=0;j<=32;j++)
                {
                    float u=j/16f-1,x=u*(mango?36:31),a=Mathf.Abs(u);
                    float taper=1-a*a,curve=u*u;
                    float baseY=seam+curve*(mango?2.1f+1.8f*u:2.7f)+.42f*a;
                    float bow=mango?4.1f:4.6f+1.8f*Mathf.Exp(-40*(a-.28f)*(a-.28f));
                    float z=Depth(x)+2.6f-3.1f*curve*curve*curve;
                    float spread=u*(mango?8f:6f);
                    float arc=curve*(mango?10.8f+2.7f*u:7.2f);
                    float tilt=(mango?5.3f:2.4f)*u*a;
                    float inner=mango?17*taper:12.8f*taper*(1+.38f*curve);
                    float white=(mango?6.5f:4.2f)*Mathf.Max(0,1-1.65f*curve);
                    void Lip(int rgb,float dy,float dz,float normalY,float hinge,float teeth=0)
                    {
                        // Tuck the border back into the cheek, including both corners.
                        float depth=z+dz*taper-(dz < -3f?3.5f*curve:0);
                        int i=Add(x,baseY+dy*taper,depth,rgb,normalY);
                        Move(i,Target.Smile,spread,arc+1.1f*hinge*taper,
                             -.016f*x*spread-.008f*spread*spread+1.2f*curve);
                        Move(i,Target.Frown,-u*2.8f,-curve*(mango?9:8),1.3f*curve);
                        Move(i,Target.Jaw,0,(.13f-hinge)*inner,-2.45f*hinge*taper);
                        if(teeth>0)Move(i,Target.Teeth,0,-white);
                        Asymmetry(i,.9f*curve,tilt,-.6f*u);
                    }
                    Lip(upper,bow+1,-3.3f,.26f,0);
                    Lip(upper,bow*.8f,1,.26f,0);
                    Lip(upper,1.1f,1.4f,-.38f,0);
                    Lip(crease,1.1f,1.4f,-.38f,0);
                    Lip(crease,.5f,.08f,0,0);
                    Lip(0xFFEBD4,.5f,.08f,0,0);
                    Lip(0xFFEBD4,.5f,.08f,0,0,1);
                    Lip(0x4E1C2D,.5f,.08f,0,0,1);
                    Lip(0x662534,-.5f,.18f,0,1);
                    Lip(crease,-1.35f,1.3f,.12f,1);
                    Lip(lower,-1.35f,1.3f,.28f,1);
                    Lip(lower,-3.8f,1.6f,.24f,1);
                    Lip(lower,-6.3f,-.2f,-.32f,1);
                    Lip(lower,-7.6f,-4.6f,-.64f,1);
                }
                Strip(start,14);
            }

            void Brow(int s)
            {
                int start=points.Count;
                for(int j=0;j<=16;j++)
                {
                    float t=j/16f,arc=4*t*(1-t);
                    float x=s*(mango?24+60*t:25+56*t);
                    float y=mango?1703+6*arc+1.5f*t:1687+4.5f*arc+1.9f*t;
                    float z=(mango?155:155.5f)-.00335f*x*x;
                    float size=(mango?4.3f:3.3f)*Mathf.Min(1,18*t)*Mathf.Min(1,2.05f*(1-t));
                    for(int k=-1;k<=1;k++)
                    {
                        int i=Add(x,y+size*k,z+(k==0?2:0),mango?0x39202D:0x42273B,k*.21f,255);
                        Move(i,Target.Lift,0,(mango?6:5)*(.45f+.55f*arc));
                        Move(i,Target.Concentrate,-2*s*(1-t),-(mango?6:8)*(1-t)+2*t);
                        Move(i,Target.Worry,0,7*(1-t)-3*t);
                        Asymmetry(i,0,s*(mango?5.3f:3.4f)*(.5f+.5f*arc),0);
                    }
                }
                Strip(start,3);
            }

            // The cornea and iris remain round beneath two separate arched
            // lids. Both lid margins meet just below the pupil, with the upper
            // margin travelling further. The eyelash follows its own lid edge.
            static float Socket(float x)=>154.3f-.00364f*x*x;
            void Eye(int s)
            {
                int begin=points.Count;
                for(int j=0;j<=24;j++)
                {
                    float t=j/24f,a=4*t*(1-t),x=s*(23+54*t),z=Socket(x)-6.3f*Mathf.Pow(1-a,6);
                    float y=1664+5.5f*t;
                    Add(x,y+17*a,z+1.4f,0xE8D8CF);
                    Add(x,y,z+1.4f,0xFFF0E1);
                    Add(x,y-14*a,z+1.4f,0xF4E3D9);
                }
                Strip(begin,3);
                Disc(s,49,1667,12.6f,2.1f,0x3D222A);
                Disc(s,49,1666,10.9f,2.5f,0x95512D);
                Disc(s,49,1663,7.3f,2.9f,0xC5813C);
                Disc(s,49,1668,7.3f,3.3f,0x1F1825);
                Disc(s,49+s*4,1672,3.1f,3.7f,0xFFFFEF);
                Disc(s,49-s*4,1662,1.3f,3.8f,0xFFD6AA);

                begin=points.Count;
                for(int j=0;j<=24;j++)
                {
                    float t=j/24f,a=4*t*(1-t),x=s*(23+54*t),z=Socket(x)-6.3f*Mathf.Pow(1-a,6);
                    float y=1664+5.5f*t;
                    float up=y+a*11.9f;
                    float lash=a*(2.7f+2.6f*t);
                    void Rim(int rgb,float h,float offset,float tilt,float travel,float quiet,float wide)
                    {
                        int i=Add(x,h,z+offset,rgb,tilt);
                        Move(i,Target.Lid,0,travel*a);
                        Move(i,Target.Narrow,0,quiet*a);
                        Move(i,Target.Alert,0,wide*a);
                    }
                    // Skin covering the iris, folded beneath the brow.
                    Rim(0xEFAB72,up+13,-7,.32f,0,0,0);
                    Rim(0xEB9F6F,up+8,4.7f,.1f,0,0,0);
                    Rim(0xC57A5B,up+lash,5.15f,-.22f,-13.7f,-6,2.8f);
                    Rim(0x392032,up+lash,5.2f,-.12f,-13.7f,-6,2.8f);
                    Rim(0x2D1D2B,up,5.2f,0,-13.7f,-6,2.8f);
                    // The eye opening is filled by separately layered irises.
                }
                Strip(begin,5);
                begin=points.Count;
                for(int j=0;j<=24;j++)
                {
                    float t=j/24f,a=4*t*(1-t),x=s*(23+54*t),z=Socket(x)-6.3f*Mathf.Pow(1-a,6);
                    float low=1664+5.5f*t-a*9.6f;
                    for(int k=0;k<4;k++)
                    {
                        float dy=k==0?0:k==1?-1.5f:k==2?-7:-12;
                        int i=Add(x,low+dy,z+(k==3?-8:4.5f),k==0?0xB67057:k==1?0xEFA479:0xEFAB72,.05f);
                        if(k<2)
                        {
                            Move(i,Target.Lid,0,8.08f*a);
                            Move(i,Target.Narrow,0,6.9f*a);
                            Move(i,Target.Alert,0,-1.3f*a);
                        }
                    }
                }
                Strip(begin,4);
            }

            void Disc(int s,float centre,float height,float radius,float z,int rgb)
            {
                int start=points.Count;
                const int steps=22;
                for(int j=-1;j<steps;j++)
                {
                    float a=j*2*Mathf.PI/steps;
                    float x=s*(centre+(j<0?0:radius*Mathf.Cos(a)));
                    float y=height+(j<0?0:radius*Mathf.Sin(a));
                    int i=Add(x,y,Socket(x)+z,rgb,0,(byte)(rgb==0xFFFFEF?191:64));
                    Move(i,Target.Left,-7.1f,0,Socket(x-7.1f)-Socket(x));
                    Move(i,Target.Right,7.1f,0,Socket(x+7.1f)-Socket(x));
                    Move(i,Target.Up,0,3.15f);
                    Move(i,Target.Down,0,-3.6f);
                    if(j>=0)Tri(start,i,start+1+(j+1)%steps);
                }
            }
        }
    }
}
