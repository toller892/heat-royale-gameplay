using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public static partial class ArsenalArt
    {
        static Texture2D bladeIcon19;
        static Form BladeShape19()
        {
            // Archive indices are signed offsets from the old art books.
            const int key=int.MinValue;
            if(shapes.TryGetValue(key,out var blade)&&blade.mesh)return blade;
            var forge=new Forge19();
            forge.Keris();
            if(!bladeIcon19)bladeIcon19=forge.Thumbnail();
            return shapes[key]=new Form{mesh=forge.Finish("HR-090 • Rift Keris"),tip=new Vector3(0,0,1.28f),stock=true};
        }
        public static void BladeIcon19(Rect area)
        {
            if(!bladeIcon19)BladeShape19();
            GUI.DrawTexture(area,bladeIcon19,ScaleMode.StretchToFill,true);
        }

        // An enamel seal for contacts. The central blade rises through two
        // opposed breakers and a ring of glints, all local to the impact.
        static Clip BladeSeal19()
        {
            var seal=new Forge19();
            seal.Breakers();
            var c=new Clip{nodes=11,frames=81,span=2.05f,mesh=seal.Finish("HR-090 • breakers",true)};
            c.palette=new Vector4[c.nodes*c.frames*3];
            for(int i=0;i<c.frames;i++)
            {
                float t=i/80f;
                float on=SmoothStep(0,1,InverseLerp(0,.16f,t))*SmoothStep(0,1,InverseLerp(1,.64f,t));
                float flare=Sin(t*PI);
                for(int j=0;j<c.nodes;j++)
                {
                    var rot=Quaternion.Euler(0,0,j==0?31-63*t:(j<3?(j-1)*180+t*200:j*45-82*t));
                    float size=on*(j==0?.92f+.12f*flare:j<3?.66f+.42f*t:.78f+.16f*Sin(t*15+j));
                    var origin=j<3?Vector3.zero:rot*new Vector3(0,.75f+.20f*t,0);
                    var m=Matrix4x4.TRS(origin,rot,Vector3.one*Max(.0001f,size));
                    for(int k=0;k<3;k++)c.palette[3*(i*c.nodes+j)+k]=m.GetRow(k);
                }
            }
            return c;
        }
        // A faceted spine flanked by recessed enamel, quenched bands and a
        // polished cutting edge. Vertex alpha selects a finish in ArsenalEnamel.
        sealed partial class Forge19
        {
            const int Ink=0x0C163A,Steel=0x263862,Sea=0x02768C,Jade=0x08D5C1,
                Light=0x94FFEB,Ice=0xDEFFFA,Brass=0xAF5313,Gold=0xFFAD20,Sun=0xFFEA94,
                Leather=0x181537,Braid=0x4B3073;
            static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
            readonly List<Vector3> points=new(), normals=new();
            readonly List<Color32> colors=new();
            readonly List<int> triangles=new();
            readonly List<Vector2> ids=new();
            int node=-1;

            void Quad(int tint,Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outward)
            {
                var n=Vector3.Cross(c-a,d-b);
                if(n.sqrMagnitude<1e-17f)return;
                if(Vector3.Dot(n,outward)<0){(b,d)=(d,b);n=-n;}
                n*=1/Sqrt(n.sqrMagnitude);
                byte surface=(byte)(tint==Light||tint==Jade||tint==Fusion||tint==Corona?200:tint==Leather||tint==Braid?16:110);
                var color=new Color32((byte)(tint>>16),(byte)(tint>>8),(byte)tint,surface);
                int start=points.Count;
                points.Add(a);points.Add(b);points.Add(c);points.Add(d);
                for(int k=0;k<4;k++){
                    normals.Add(n);colors.Add(color);
                    if(node>=0)ids.Add(new Vector2(node*3,0));
                }
                triangles.Add(start);triangles.Add(start+1);triangles.Add(start+2);
                triangles.Add(start);triangles.Add(start+2);triangles.Add(start+3);
            }
            // Profile along the blade's local Z axis, including bent sections
            // such as the hooked pommel. Bands are closed by zero radius rings.
            void Collar(int tint,float a,float b,float r,float q,float y=0,float h=0,int sides=16)
            {
                Vector3 Rim(float angle)=>V(Cos(angle),Sin(angle),0);
                var va=V(0,y,a);var vb=V(0,h,b);
                for(int i=0;i<sides;i++)
                {
                    var u=Rim(i*2*PI/sides);var v=Rim((i+1)*2*PI/sides);
                    Quad(tint,va+r*u,va+r*v,vb+q*v,vb+q*u,u+v);
                }
            }
            internal static float Wave(float t)=>.061f*Sin(6.8f*PI*t+.36f)*Pow(1-t,.62f);
            void Edge()
            {
                int[] bands={Light,Jade,Sea,Ink,Steel,Brass,Gold,Sun,Ice};
                float[] cuts={0,.075f,.237f,.348f,.475f,.653f,.694f,.84f,.925f,1};
                float[] bevel={1,.96f,.76f,.68f,.84f,.55f,.57f,.35f,.22f,.008f};
                // Width falls gently along the tang and rapidly at the tip.
                // Keep a dark line between the turquoise channel and the gilt.
                Vector3 Point(int side,int edge,int j,int k)
                {
                    float t=j/84f;
                    float taper=SmoothStep(1,.024f,InverseLerp(.78f,1,t));
                    float w=(.098f-.029f*t+.041f*Exp(-t*20))*taper;
                    return V(side*bevel[k]*(.046f-.022f*t)*taper,
                        Wave(t)+edge*cuts[k]*w,.136f+t*1.144f);
                }
                for(int s=-1;s<=1;s+=2)
                for(int e=-1;e<=1;e+=2)
                for(int j=0;j<84;j++)
                {
                    for(int k=0;k<bands.Length;k++)
                    {
                        int c=k==4&&e==1?Sea:k==5&&e<0?Steel:bands[k];
                        if(k==0&&j<74&&j%15>11)c=Sea;
                        Quad(c,Point(s,e,j,k),Point(s,e,j,k+1),
                            Point(s,e,j+1,k+1),Point(s,e,j+1,k),Vector3.right*s);
                    }
                    Quad(Ice,Point(s,e,j,9),Point(s,e,j+1,9),Point(0,e,j+1,9),Point(0,e,j,9),Vector3.up*e);
                }
            }
            // Inlaid twin sea curls sweep out of the mouth of the guard.
            void Quillon(int sign)
            {
                Vector3 Cut(int side,float t,float edge,float raised)
                {
                    float arch=Sin(t*PI);
                    float q=1-t;
                    return V(side*raised*(.044f*q+.008f),
                        sign*(.033f+.192f*Sin(PI*.71f*t)+.019f*edge*q),
                        .086f+.225f*t-.082f*arch+edge*(.082f*q+.027f*arch));
                }
                float[] cuts={-1,-.68f,-.53f,.34f,.52f,.74f,1};
                float[] bevel={.19f,.9f,.94f,1,1,.87f,.13f};
                int[] paint={Brass,Sun,Ink,Jade,Gold,Sun};
                for(int s=-1;s<=1;s+=2)
                for(int i=0;i<18;i++)
                {
                    float a=i/18f,b=(i+1)/18f;
                    Vector3 P(float t,int j)=>Cut(s,t,cuts[j],bevel[j]);
                    for(int j=0;j<paint.Length;j++)
                        Quad(paint[j],P(a,j),P(a,j+1),P(b,j+1),P(b,j),Vector3.right*s);
                    for(int j=0;j<=6;j+=6)
                        Quad(Gold,P(a,j),P(b,j),Cut(0,b,cuts[j],0),Cut(0,a,cuts[j],0),Vector3.forward*cuts[j]);
                }
            }
            void Jewel(int s,float z,float y,float rx,float w,float h)
            {
                // Rose-cut aquamarine with a stepped golden bezel.
                var center=V(0,y,z);
                Vector3 Point(int i,float r,float depth)
                {
                    float a=i*PI/4;
                    float sharp=i%2==0?r:r*.81f;
                    return center+V(s*rx*depth,w*sharp*Cos(a),h*sharp*Sin(a));
                }
                float[] ring={1,1,.88f,.74f,.62f,.51f,0};
                float[] relief={.13f,.64f,.82f,.75f,.77f,.91f,1.09f};
                int[] faces={Brass,Sun,Gold,Ink,Sea,Jade};
                for(int i=0;i<8;i++)for(int j=0;j<faces.Length;j++)
                {
                    Vector3 P(int k,int n)=>Point(k,ring[n],relief[n]);
                    var normal=j==0?P(i,0)+P(i+1,0)-2*center:Vector3.right*s;
                    int c=(j==1&&i>=2&&i<=5)?Gold:(j==5&&i<=1)?Light:faces[j];
                    Quad(c,P(i,j),P(i+1,j),P(i+1,j+1),P(i,j+1),normal);
                }
            }
            public void Keris()
            {
                Edge();
                // Leather core, overlapping two-colour grip lacing.
                Collar(Leather,-.284f,.012f,.049f,.049f);
                for(int k=0;k<7;k++)
                {
                    float z=-.266f+k*.037f;
                    Collar(k==0||k==6?Gold:Braid,z,z+.015f,.049f,.054f);
                    Collar(Ink,z+.015f,z+.033f,.054f,.049f);
                    for(int s=-1;s<=1;s+=2)
                    {
                        var a=V(.054f*s,0,z+.002f);var b=V(.051f*s,.019f,z+.017f);
                        Quad(k%2==0?Sun:Jade,a,b,a+V(0,0,.032f),b-V(0,.038f,0),Vector3.right*s);
                    }
                }
                Collar(Gold,-.303f,-.27f,.074f,.067f);
                Collar(Sun,-.27f,-.256f,.067f,.06f);
                Collar(Steel,-.337f,-.302f,.072f,.076f,-.028f,0);
                Collar(Brass,-.375f,-.337f,.039f,.072f,-.064f,-.028f);
                Collar(Sun,-.391f,-.375f,0,.039f,-.097f,-.064f);
                Collar(Gold,-.023f,.006f,.065f,.09f);
                Collar(Sun,.006f,.018f,.09f,.087f);
                Collar(Ink,.018f,.062f,.087f,.103f);
                Collar(Sea,.062f,.114f,.103f,.101f);
                Collar(Gold,.114f,.148f,.101f,.086f);
                Collar(Ink,.148f,.169f,.086f,0);
                for(int s=-1;s<=1;s+=2)
                {
                    Quillon(s);
                    Jewel(s,.095f,0,.118f,.127f,.132f);
                    Jewel(s,-.332f,-.031f,.08f,.046f,.054f);
                    Jewel(s,.252f,Wave(.1f),.053f,.055f,.107f);
                }
            }
            public void Breakers()
            {
                void Ribbon(int tint,Vector3 a,Vector3 b,Vector3 normal,float w,float v)
                    =>Quad(tint,a-normal*w,a+normal*w,b+normal*v,b-normal*v,Vector3.back);
                node=0;
                for(int k=0;k<24;k++)
                {
                    Vector3 P(float n)=>V(Wave(n)*1.6f,-.39f+1.19f*n,.13f);
                    float a=k/24f,b=(k+1)/24f;
                    Ribbon(Gold,P(a),P(b),Vector3.right,.151f*(1-a),.151f*(1-b));
                    Ribbon(Light,P(a)+Vector3.forward*.01f,P(b)+Vector3.forward*.01f,Vector3.right,.092f*(1-a),.092f*(1-b));
                }
                Ribbon(Gold,V(-.27f,-.38f,.1f),V(.27f,-.38f,.1f),Vector3.up,.046f,.046f);
                Ribbon(Sun,V(0,-.4f,.1f),V(0,-.7f,.1f),Vector3.right,.054f,.044f);
                for(node=1;node<=2;node++)for(int i=0;i<24;i++)
                {
                    float a=i/24f,b=(i+1)/24f;
                    Vector3 Ray(float t)=>V(Cos(2.95f*t),Sin(2.95f*t),0);
                    Vector3 P(float t)=>Ray(t)*(.81f+.15f*t);
                    Ribbon(node==1?Jade:Light,P(a),P(b),Ray(a),.117f*a,.117f*b);
                }
                for(node=3;node<11;node++)for(int i=-1;i<=1;i+=2)
                    Ribbon(i==1?Light:Sun,V(0,0,.04f),V(0,.168f*i,.04f),Vector3.right,.076f,0);
            }
            public Mesh Finish(string label,bool animated=false)
            {
                var mesh=new Mesh{name=label};
                mesh.SetVertices(points);mesh.SetNormals(normals);mesh.SetColors(colors);
                if(animated)mesh.SetUVs(0,ids);
                mesh.SetTriangles(triangles,0);
                if(animated)mesh.bounds=new Bounds(Vector3.zero,Vector3.one*4);
                mesh.UploadMeshData(true);
                return mesh;
            }

            // Rasterise the actual side profile once. It also works in the
            // inventory before the dedicated armory camera has been created.
            public Texture2D Thumbnail(bool helio=false,bool oracle=false)
            {
                const int w=256,h=128;
                var pixels=new Color32[w*h];
                var depth=new float[w*h];
                var rotation=Quaternion.Euler(-16,95,-8);
                var light=V(.15f,.83f,-.54f).normalized;
                Vector3 P(int i)
                {
                    var p=rotation*(points[i]-Vector3.forward*(helio?.311f:.45f));
                    if(oracle)return V(w*.5f+133*p.x,h*.5f+134*p.y,1-p.z);
                    return V(w*.5f+144*p.x,h*.5f+149*p.y,1-p.z);
                }
                for(int k=0;k<triangles.Count;k+=3)
                {
                    int j=triangles[k];
                    var a=P(j);var b=P(triangles[k+1]);var c=P(triangles[k+2]);
                    var u=b-a;var v=c-a;
                    float det=u.x*v.y-u.y*v.x;
                    if(Abs(det)<.00001f)continue;
                    float glow=colors[j].a>180?.31f:0;
                    Color lit=(Color)colors[j]*(.84f+.43f*Max(0,Vector3.Dot(rotation*normals[j],light))+glow);
                    lit.a=1;
                    Color32 col=lit;
                    int x0=Max(0,FloorToInt(Min(a.x,Min(b.x,c.x))));
                    int x1=Min(w-1,CeilToInt(Max(a.x,Max(b.x,c.x))));
                    int y0=Max(0,FloorToInt(Min(a.y,Min(b.y,c.y))));
                    int y1=Min(h-1,CeilToInt(Max(a.y,Max(b.y,c.y))));
                    for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)
                    {
                        float f=((x-a.x)*v.y-(y-a.y)*v.x)/det;
                        float g=((y-a.y)*u.x-(x-a.x)*u.y)/det;
                        if(f<0||g<0||f+g>1)continue;
                        float z=a.z+u.z*f+v.z*g;
                        int idx=y*w+x;
                        if(z>depth[idx]){depth[idx]=z;pixels[idx]=col;}
                    }
                }
                for(int y=3;y<h-3;y++)for(int x=3;x<w-3;x++)
                {
                    int idx=y*w+x;
                    if(depth[idx]>0)continue;
                    if(depth[idx-2]>0||depth[idx+2]>0||depth[idx+2*w]>0||depth[idx-2*w]>0)
                        pixels[idx]=helio?new Color32(63,20,63,235):new Color32(20,85,93,228);
                }
                var icon=new Texture2D(w,h,TextureFormat.RGBA32,true)
                    {name=oracle?"Oracle Spear • side":helio?"Solar Heart • side":"Rift Keris • side",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
                icon.SetPixels32(pixels);
                icon.Apply(true,true);
                return icon;
            }
        }
        internal static Vector3 Centre19(float s)
        {
            float t=Clamp01(s);
            return new Vector3(0,Forge19.Wave(t),.136f+t*1.144f);
        }
    }
}
