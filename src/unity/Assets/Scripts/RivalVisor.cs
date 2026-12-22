using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Detail = HeatRoyale.VisorActing.Detail;

namespace HeatRoyale
{
    // One opaque draw for shell and eyes. Cache the original mesh and optical
    // sweep per design. A live performer only writes its own vertex buffer.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal static class RivalVisor
    {
        internal sealed class Design
        {
            internal Mesh source;
            internal VisorActing.Patch[] patches;
            internal Vector3[] rest;
            internal float y, z, sweep;
        }
        static readonly Dictionary<int, Design> cache=new Dictionary<int, Design>();
        internal static Design Original(int slot)=>cache[slot];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() => cache.Clear();

        // Call while the rig is still in its bind pose, after assigning body.paint.
        internal static void Fit(Transform root,Transform[] bones,int slot)
        {
            if(!cache.TryGetValue(slot,out var design) || !design.source)
            {
                var b=new Optics();
                switch(slot)
                {
                    case 5: b.Pepper(); break;
                    case 7: b.Basil(); break;
                    case 9: b.Lychee(); break;
                    case 10: b.Mochi(); break;
                    case 12: b.Pandan(); break;
                    case 13: b.Wasabi(); break;
                    case 15: b.Coco(); break;
                    default: return;
                }
                cache[slot]=design=b.Bake(Roster.Names[slot]);
            }
            var node=Art.Group(root,"Optical face");
            node.SetParent(bones[0],true);
            node.gameObject.AddComponent<MeshFilter>().sharedMesh=design.source;
            var visor=node.gameObject.AddComponent<MeshRenderer>();
            visor.sharedMaterial=root.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMaterial;
            visor.shadowCastingMode=ShadowCastingMode.Off;
        }

        sealed class Optics
        {
            const int Light=0x1000000, Night=0x111631, Slate=0x2B3155, Brass=0xE99337;
            const int Gold=0xFFD572, Pearl=0xFFFADE, Glint=Light|0xE8FFFF;
            readonly List<Vector3> positions=new List<Vector3>();
            readonly List<int> indices=new List<int>();
            readonly List<Color32> colors=new List<Color32>();
            readonly List<Vector2> uv=new List<Vector2>();
            // Millimetres in bind space. A positive depth is toward the viewer.
            // Each mount is swept to match its own underlying cheek and temple.
            float eyeY, noseZ, slope;
            int side=1;

            void Profile(float eyeHeight,float depth,float sweep)
            {
                eyeY=eyeHeight; noseZ=depth; slope=sweep;
            }
            Vector3 Point(float x,float y,float d) =>
                new Vector3(side*x,eyeY+y,noseZ-slope*Mathf.Abs(x)+d);

            int Add(Vector3 mm,int rgb,float shade=1f)
            {
                var p=mm*.001f;
                positions.Add(p);
                uv.Add(new Vector2(p.x,p.y));
                colors.Add(new Color32((byte)(((rgb>>16)&255)*shade),
                    (byte)(((rgb>>8)&255)*shade),(byte)((rgb&255)*shade),
                    (byte)((rgb&Light)==0 ? 128 : 191)));
                return positions.Count-1;
            }
            void Tri(int a,int b,int c)
            {
                indices.Add(a); indices.Add(b); indices.Add(c);
            }

            // Front, bevel and buried mounting lip. A separate front ring gives
            // the lens a clean specular highlight regardless of the lip depth.
            void Panel(int color,float d,float depth,params float[] outline)
            {
                int n=outline.Length/2;
                float x=0,y=0,area=0;
                for(int k=0;k<n;k++)
                {
                    int a=2*k,b=2*((k+1)%n);
                    x+=outline[a];y+=outline[a+1];
                    area+=outline[a]*outline[b+1]-outline[b]*outline[a+1];
                }
                x/=n; y/=n;
                int centre=Add(Point(x,y,d),color);
                int step=depth>0?3:1;
                for(int k=0;k<n;k++)
                {
                    int a=2*(area*side<0?n-k-1:k);
                    float u=outline[a],v=outline[a+1];
                    Add(Point(u,v,d),color);
                    if(depth<=0)continue;
                    Add(Point(u,v,d),color,.89f);
                    Add(Point(x+(u-x)*1.025f,y+(v-y)*1.025f,d-depth),color,.39f);
                }
                for(int k=0;k<n;k++)
                {
                    int a=centre+1+k*step,b=centre+1+((k+1)%n)*step;
                    Tri(centre,a,b);
                    if(depth<=0)continue;
                    Tri(a+1,a+2,b+2); Tri(a+1,b+2,b+1);
                }
            }

            void Disc(int color,float d,float depth,float x,float y,float rx,float ry,int count=20)
            {
                var ring=new float[count*2];
                for(int k=0;k<count;k++)
                {
                    float a=2*Mathf.PI*k/count;
                    ring[k*2]=x+rx*Mathf.Cos(a);
                    ring[k*2+1]=y+ry*Mathf.Sin(a);
                }
                Panel(color,d,depth,ring);
            }
            void Tube(int color,float r,Vector3 a,Vector3 b)
            {
                const int count=8;
                var axis=(b-a).normalized;
                var u=Vector3.Cross(axis,Mathf.Abs(axis.y)<.85f?Vector3.up:Vector3.forward).normalized;
                var v=Vector3.Cross(axis,u);
                int start=positions.Count;
                for(int k=0;k<count;k++)
                {
                    float angle=k*Mathf.PI*2/count;
                    var delta=r*(Mathf.Cos(angle)*u+Mathf.Sin(angle)*v);
                    Add(a+delta,color); Add(b+delta,color);
                }
                for(int k=0;k<count;k++)
                {
                    int i=start+2*k,j=start+2*((k+1)%count);
                    Tri(i,j,j+1);Tri(i,j+1,i+1);
                }
            }

            readonly List<VisorActing.Patch> patches=new List<VisorActing.Patch>();

            // A flat fan would buckle as the lid arches. A strip of narrow
            // quads can instead follow the lash line all the way to a wink.
            void Strip(Detail type,int color,float d,float x,float y,float rx,float ry,
                       int steps=18,float taper=.5f)
            {
                int first=positions.Count;
                var samples=new Vector2[steps+1];
                for(int k=0;k<=steps;k++)
                {
                    float u=2f*k/steps-1;
                    float h=taper==0?1:Mathf.Pow(Mathf.Max(.0001f,1-u*u),taper);
                    samples[k]=new Vector2(u,h);
                    Add(Point(x+rx*u,y+ry*h,d),color);
                    Add(Point(x+rx*u,y-ry*h,d),color);
                    if(k==0)continue;
                    int a=first+(k-1)*2;
                    if(side>0){Tri(a,a+1,a+2);Tri(a+2,a+1,a+3);}
                    else{Tri(a,a+2,a+1);Tri(a+2,a+3,a+1);}
                }
                patches.Add(new VisorActing.Patch{
                    kind=type,side=side,first=first,profile=samples,x=x,y=y,d=d,rx=rx,ry=ry
                });
            }
            // Articulated metal brow plates use the same rigid vertices as
            // the frame, with a small pivot around the nose bridge.
            void Hinge(Detail type,int first)
            {
                patches.Add(new VisorActing.Patch{kind=type,first=first,side=side,end=positions.Count});
            }

            public Design Bake(string identity)
            {
                var mesh=new Mesh { name=identity+" / optics" };
                mesh.SetVertices(positions);
                mesh.SetColors(colors);
                mesh.SetUVs(0,uv);
                mesh.SetTriangles(indices,0);
                mesh.RecalculateNormals();
                mesh.RecalculateBounds();
                return new Design{source=mesh,patches=patches.ToArray(),rest=positions.ToArray(),
                                  y=eyeY,z=noseZ,sweep=slope};
            }

            // A deep navy wraparound instrument cluster on the red sprinter.
            public void Pepper()
            {
                Profile(1663,151,.92f);
                for(side=-1;side<=1;side+=2)
                {
                    Tube(Night,13,Point(91,2,-4),Point(109,3,-42));
                    Panel(0x671434,0,36, 0,42, 76,39, 98,20, 95,-14, 75,-33, 0,-42);
                    Panel(Night,4,7, 0,35, 76,32, 92,18, 89,-11, 72,-27, 0,-35);
                    Panel(0x153457,6,3, 0,28, 74,25, 84,16, 83,5, 0,-1);
                    Panel(0x3381A0,8,2, 0,28, 72,25, 80,19, 0,24);
                    Strip(Detail.Lid,Light|0x28D8F2,10,39,0,18,23,22,.40f);
                    Strip(Detail.Iris,0x0A4A72,11.5f,39,0,10.4f,14);
                    Strip(Detail.Spark,Glint,13,39,0,5.1f,6,12);
                    Panel(Light|0x6AF7FF,9,2, 69,-6, 80,-4, 77,-11, 68,-13);
                    Disc(Brass,3,5,85,22,4,4,8);
                    for(int k=0;k<3;k++)
                    {
                        float x=10+12*k;
                        Panel(0x701737,-26,12, x,-51, x+6,-50, x+6,-65, x,-68);
                    }
                }
            }

            // Two illuminated leaves sit in the shadow of the hood.
            public void Basil()
            {
                Profile(1663,124,.5f);
                for(side=-1;side<=1;side+=2)
                {
                    Panel(0x0B3F45,0,14, 14,1, 56,17, 83,20, 72,-5, 49,-15, 24,-13);
                    Panel(0x0A2429,2,4, 17,1, 62,15, 79,16, 67,-3, 46,-12, 24,-10);
                    Strip(Detail.Lid,Light|0xFFBF34,4,46,1.5f,26,8.2f,20,.81f);
                    Strip(Detail.Iris,0x4C2437,5.4f,46,1.5f,5,7.5f,12,.68f);
                    Strip(Detail.Spark,Glint,6.6f,46,1.5f,3.2f,2.7f,10);
                    Panel(0x3AE1AB,1,7, 57,-22, 72,-13, 60,-30, 44,-36);
                    Panel(Gold,1,6, 38,-39, 46,-36, 39,-44, 31,-46);
                }
                side=1;
                Panel(0x0D7767,2,14, 0,-44, 17,-57, 0,-78, -17,-57);
                Panel(Light|0x68FDD6,4,3, 0,-49, 8,-57, 0,-66, -8,-57);
            }

            // Faceted butterfly mask, with pearl tips and a pink centre jewel.
            public void Lychee()
            {
                Profile(1676,141,.32f);
                for(side=-1;side<=1;side+=2)
                {
                    Panel(0x57B2BD,-3,25, 75,18, 139,57, 126,17, 93,-10, 71,-9);
                    Panel(0xC2FFF7,0,5, 78,18, 134,51, 113,15, 92,-2);
                    Panel(0xFFDFE9,1,6, 93,-2, 136,12, 112,-15, 83,-23);
                    Panel(0xFFF7F1,4,23, 3,14, 60,29, 114,26, 104,-13, 76,-34, 36,-36, 9,-14);
                    Panel(0x962251,7,4, 11,12, 60,23, 105,21, 96,-10, 70,-28, 39,-29, 17,-13);
                    Panel(0x42234D,10,5, 18,9, 63,18, 100,17, 86,-11, 65,-23, 40,-24, 22,-13);
                    Panel(0x903573,12,3, 31,-10, 83,-5, 65,-21, 43,-21);
                    Strip(Detail.Lid,Light|0x87E4FF,14,56,-2,31,10.6f,24,.70f);
                    Strip(Detail.Iris,0x553278,15.4f,56,-2,9.7f,9.1f);
                    Strip(Detail.Spark,Glint,16.6f,56,-2,4.7f,4.2f,14);
                    Disc(Light|0xB7FFFF,9,5,103,29,5,5,10);
                    Disc(0xF0578C,-14,9,62,-47,4,4,8);
                }
                side=1;
                Panel(Gold,11,19, 0,39, 17,14, 0,-13, -17,14);
                Panel(0xD42961,14,5, 0,32, 12,14, 0,-6, -12,14);
                Panel(Light|0xFF88AD,16,3, 0,29, 9,14, 0,9, -7,14);
            }

            // Wide polished shades and a stepped bridge above the moustache.
            public void Mochi()
            {
                Profile(1669,153,.39f);
                for(side=-1;side<=1;side+=2)
                {
                    Tube(Brass,8,Point(119,14,-4),Point(144,14,-71));
                    Tube(Night,10,Point(142,14,-65),Point(146,3,-115));
                    Panel(Brass,0,27, 15,21, 111,29, 131,19, 119,-23, 101,-32, 38,-35, 20,-21);
                    Panel(Gold,2,4, 16,23, 113,30, 129,21, 123,11, 18,7);
                    Panel(0x2A1238,5,6, 23,17, 112,23, 120,16, 111,-18, 97,-26, 41,-28, 28,-18);
                    Panel(0x592054,7,2, 30,-4, 115,1, 110,-17, 98,-23, 40,-25);
                    Panel(0xAA4071,9,2, 37,-15, 108,-11, 98,-21, 43,-24);
                    Strip(Detail.Lid,Light|0xEEA653,10,61,-1,27,7,20,.44f);
                    Strip(Detail.Iris,0x3B1A47,11.3f,61,-1,8,6.5f);
                    Strip(Detail.Spark,Glint,12.5f,61,-1,3.7f,2.8f,12);
                    int glass=positions.Count;
                    Panel(0xFFE3AA,11,1, 85,-6, 98,16, 106,16, 93,-6);
                    Panel(0xDD92B8,11,1, 97,-6, 110,16, 113,16, 100,-6);
                    Hinge(Detail.Reflection,glass);
                    Disc(Pearl,6,4,121,16,3,3,8);
                }
                side=1;
                Panel(Gold,4,13, -23,19, 23,19, 24,5, -24,5);
                Panel(Brass,5,6, -19,0, 19,0, 20,-5, -20,-5);
            }

            // A swept gilded brow and segmented jade face guard.
            public void Pandan()
            {
                Profile(1670,133,.55f);
                for(side=-1;side<=1;side+=2)
                {
                    Panel(0x0B3B49,0,20, 0,12, 55,27, 85,23, 76,-17, 39,-32, 0,-20);
                    int brow=positions.Count;
                    Panel(Gold,4,6, 0,14, 87,41, 78,20, 25,3, 0,3);
                    Panel(0xCA7927,7,6, 0,3, 26,4, 78,20, 65,10, 0,-7);
                    Hinge(Detail.Brow,brow);
                    Strip(Detail.Lid,Light|0x34DEBC,7.6f,41,-5,25,7.6f,20,.68f);
                    Strip(Detail.Iris,Glint,9.3f,41,-5,9.6f,5.6f,12,.42f);
                    Panel(0x116B6B,-1,23, 0,-15, 41,-35, 62,-32, 41,-76, 0,-99);
                    Panel(0x164356,2,4, 2,-39, 43,-53, 35,-73, 2,-94);
                    Panel(Gold,5,8, 66,-25, 78,-16, 43,-80, 22,-87);
                    Panel(0x4FBE9E,4,4, 7,-48, 34,-58, 31,-63, 8,-57);
                    Panel(0xCE892D,10,12, 0,35, 15,11, 0,-39);
                }
                side=1;
                Panel(0xFFF1A7,13,5, 0,28, 8,11, 0,2, -8,11);
            }

            // The hood has only a narrow eye opening. Recess the scanner and
            // keep a separate vent below its lower edge for side views.
            public void Wasabi()
            {
                Profile(1661,151,.45f);
                for(side=-1;side<=1;side+=2)
                {
                    Panel(0x201944,-2,33, 0,14, 110,9, 90,-19, 0,-17);
                    Panel(0x4E378B,2,6, 0,11, 97,7, 90,-10, 0,-10);
                    Panel(0x202442,4,2, 0,8, 83,6, 74,-6, 0,-9);
                    for(int k=0;k<3;k++)
                    {
                        float x=55+k*14;
                        Panel(Night,7,2, x,-7, x+5,7, x+10,7, x+5,-7);
                    }
                    Panel(0x302150,-11,20, 0,-19, 72,-35, 61,-75, 26,-99, 0,-103);
                    Panel(0x63499D,-7,6, 0,-23, 65,-37, 47,-48, 0,-37);
                    Panel(0xBEDE26,-5,7, 63,-41, 70,-36, 55,-78, 34,-89);
                    for(int k=0;k<3;k++)
                    {
                        float x=8+k*12;
                        Panel(0x100E2A,-6,5, x,-46, x+6,-48, x+6,-75+4*k, x,-76+4*k);
                    }
                }
                side=1;
                Strip(Detail.Lid,Light|0x94CE25,5,0,-1,80,5.1f,48,.18f);
                Strip(Detail.Iris,Light|0xD8F932,6,0,-1,24,6.3f,28,.57f);
                Strip(Detail.Spark,Glint,7.7f,0,-1,9,5.1f,18,.39f);
            }

            // Antique clockwork monocle, smaller companion lens and gold chain.
            public void Coco()
            {
                Profile(1671,130,.36f);
                for(side=-1;side<=1;side+=2)
                {
                    float r=side==1?42:34, x=62;
                    Tube(Brass,5,Point(x+r-3,6,-6),Point(127,12,-62));
                    Disc(Night,-1,22,x,0,r+3,r+3,32);
                    Disc(Brass,4,8,x,0,r,r,32);
                    Disc(Gold,7,5,x,0,r-3,r-3,32);
                    Disc(0x24274A,9,4,x,0,r-7,r-7,32);
                    Disc(0x35699D,11,3,x,0,r-10,r-10,28);
                    Disc(0x17335A,13,2,x,-3,r-13,r-15,28);
                    if(side==1)
                    {
                        Strip(Detail.Lid,Light|0x66D5FF,15,x,-1,17,17,28);
                        Strip(Detail.Iris,0x17507F,16.5f,x,-1,12,12,24);
                        Strip(Detail.Spark,Glint,18,x,-1,5.2f,5.2f,14);
                        int dial=positions.Count;
                        for(int j=0;j<4;j++)
                        {
                            float a=j*Mathf.PI*.5f;
                            Disc(Pearl,16,4,x+24*Mathf.Cos(a),24*Mathf.Sin(a),2.5f,2.5f,8);
                        }
                        Hinge(Detail.Dial,dial);
                        for(int j=0;j<8;j++)
                            Disc(Gold,0,20,95+2*j,-23-7*j,3.8f,4.3f,8);
                    }
                    else
                    {
                        int glass=positions.Count;
                        Panel(0x8BD6FF,15,2, 47,-6, 57,16, 67,18, 56,-7);
                        Panel(Glint,16,2, 60,-7, 71,18, 75,15, 64,-8);
                        Hinge(Detail.Reflection,glass);
                    }
                }
                side=1;
                Tube(Brass,5,Point(-29,8,1),Point(0,13,2));
                Tube(Brass,5,Point(0,13,2),Point(24,8,1));
            }
        }
    }
}
