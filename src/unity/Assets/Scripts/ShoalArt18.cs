using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // Static world-space batches with vertex motion reserved for frond ends,
    // the rigging and boats, and the tips of the gulls' wings.
    internal static class ShoalArt18
    {
        internal static void Build(Transform parent)=>new Builder(Art.Group(parent,"Mabul • strand and moorings")).Build();
        sealed class Builder
        {
            readonly Transform root;
            readonly System.Random rng=new System.Random(99183);
            readonly Material mat=new Material(Resources.Load<Shader>("Lagoon18Shore"));
            readonly List<Vector3> pts=new List<Vector3>();
            readonly List<Vector3> normals=new List<Vector3>();
            readonly List<Color32> colors=new List<Color32>();
            readonly List<Vector4> motion=new List<Vector4>();
            readonly List<int> tris=new List<int>();
            static readonly Vector3 up=Vector3.up;
            static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
            static Vector3 D(float a)=>new Vector3(Sin(a),0,Cos(a));
            static Color C(uint n)=>new Color((n>>16&255)/255f,(n>>8&255)/255f,(n&255)/255f);
            float J(float lo,float hi)=>Lerp(lo,hi,(float)rng.NextDouble());
            int tag;float seed;Vector3 origin,forward;
            public Builder(Transform r){root=r;}
            void Add(Vector3 p,Vector3 n,Color c,float weight){
                pts.Add(p);normals.Add(n);colors.Add(c);
                motion.Add(tag==3
                    ?new Vector4(tag,weight,p.x-origin.x,p.z-origin.z)
                    :new Vector4(tag,seed,weight,Vector3.Dot(p-origin,forward)));
            }
            void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color tint,float low=0,float high=0){
                int k=pts.Count;
                var n=Vector3.Cross(b-a,c-a).normalized;
                if(n.sqrMagnitude<.2f)return;
                Add(a,n,tint,low);Add(b,n,tint,low);Add(c,n,tint,high);Add(d,n,tint,high);
                tris.Add(k);tris.Add(k+1);tris.Add(k+2);
                tris.Add(k);tris.Add(k+2);tris.Add(k+3);
            }
            void Flush(string name,float expand=2f){
                tag=0;seed=0;origin=forward=Vector3.zero;
                if(pts.Count==0)return;
                var mesh=new Mesh{name=name,indexFormat=pts.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
                mesh.SetVertices(pts);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetUVs(0,motion);mesh.SetTriangles(tris,0);
                var bounds=mesh.bounds;bounds.Expand(expand);
                mesh.bounds=bounds;mesh.UploadMeshData(true);
                var obj=Art.Group(root,name).gameObject;
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;
                renderer.shadowCastingMode=ShadowCastingMode.TwoSided;
                pts.Clear();tris.Clear();normals.Clear();colors.Clear();motion.Clear();
            }
            void Pole(Vector3 a,Vector3 b,float r,float end,Color tint,int segments=6,float w0=0,float w1=0){
                var axis=(b-a).normalized;
                Vector3 x=Vector3.Cross(axis,Abs(axis.y)>.85f?Vector3.forward:up).normalized,z=Vector3.Cross(axis,x);
                Vector3 prev=x;
                for(int j=1;j<=segments;j++){
                    float ang=j*PI*2/segments;
                    var next=x*Cos(ang)+z*Sin(ang);
                    Face(a+prev*r,a+next*r,b+next*end,b+prev*end,tint*(tag==4&&segments==6?.974f:J(.92f,1.04f)),w0,w1);
                    prev=next;
                }
            }
            void Boulder(Vector3 p,float w,float h,Color tint,int count=6){
                float spin=J(0,3);
                Vector3 last=D(spin)*w;
                for(int i=1;i<=count;i++){
                    Vector3 next=D(spin+i*PI*2/count)*w;
                    var a=p+last*.82f+up*h*.55f;var b=p+next*.82f+up*h*.55f;
                    Face(p+last-up*h*.43f,p+next-up*h*.43f,b,a,tint*J(.81f,1.03f));
                    Face(a,b,p+up*h,p+up*h,tint*J(1,1.17f));last=next;
                }
            }
            // A curved coconut trunk, branch scars, ridged midribs and individual
            // feather leaflets. All edges move with a common bend at the crown.
            void Palm(Vector3 basePos,float h,float facing){
                float size=Clamp(h/8,.61f,1.3f);
                var lean=D(facing);var across=D(facing+PI*.5f);
                Vector3 Axis(float u)=>basePos+up*(u*h-.13f)+lean*(h*.255f*Sin(u*1.77f))+across*(.27f*Sin(u*5));
                // Segment the tilted stem at the same samples used by the mesh.
                // The thin canopy still lets actors and shots through.
                for(int k=0;k<4;k++){
                    var a=Axis(k*.25f);var b=Axis((k+1)*.25f);
                    var tr=Art.Group(root,"Coconut trunk",(a+b)*.5f);
                    tr.localRotation=Quaternion.FromToRotation(up,b-a);
                    var col=tr.gameObject.AddComponent<CapsuleCollider>();
                    col.radius=size*(.248f-.025f*k);
                    col.height=Vector3.Distance(a,b)+col.radius*1.5f;
                }
                Color bark=C(0x8B5637);
                tag=4;
                // Flared root heel planted slightly under the sandy slope.
                for(int r=0;r<9;r++){
                    var foot=basePos+D(r*2.39996f)*size*(.44f+.09f*(r%3))-up*.147f;
                    Pole(foot,Axis(.043f),size*.082f,size*.109f,bark*.73f,6);
                }
                for(int j=0;j<15;j++){
                    float a=j/15f,b=(j+1)/15f;
                    float r=size*(.15f+.102f*(1-a)+.106f*Exp(-a*33));
                    Pole(Axis(a),Axis(b),r*1.03f,r*.936f,bark*J(.85f,1.22f),8);
                    Pole(Axis(b-.009f),Axis(b),r*1.042f,r*.975f,bark*.64f,8);
                }
                tag=0;Vector3 crown=Axis(1);
                for(int j=0;j<5;j++){
                    Vector3 p=crown+D(j*2.38f)*size*.235f-up*J(.08f,.43f);
                    Boulder(p,.16f*size,.24f*size,Color.Lerp(C(0xA66E1E),C(0x719528),J(0,1)));
                }
                seed=J(0,6);tag=1;
                for(int j=0;j<13;j++){
                    var a=j*2.39996f+facing;
                    var dir=D(a);var side=D(a+PI*.5f);
                    float reach=J(3.12f,4.42f)*size*(j>=10?.61f:1);
                    float bend=j<5?J(1.76f,2.91f):j<10?J(.96f,1.64f):-.21f;
                    Vector3 Leaf(float t)=>crown+dir*(t*reach)+up*((2.12f*t-bend*t*t)*size)+side*(.19f*Sin(t*3)*size);
                    Color tint=Color.Lerp(C(0x157043),C(0x8DC62D),J(.04f,.57f)+j*.031f);
                    int steps=11;
                    for(int k=0;k<steps;k++){
                        float f=k/(float)steps,g=(k+1)/(float)steps;
                        var p=Leaf(f);var q=Leaf(g);
                        var mid=side*(.054f*size*(1-f)+.012f);
                        Face(p-mid,p+mid,q+mid,q-mid,Color.Lerp(tint,C(0xD8CB59),.42f),f,g);
                        for(int n=-1;n<=1;n+=2){
                            float width=size*(.14f+.58f*Sin(PI*Pow(g,.78f)))*J(.84f,1.06f);
                            Vector3 tip=side*(width*n)+dir*size*(.38f+.24f*g)-up*(width*.56f+J(.06f,.24f));
                            var calyx=Vector3.Lerp(p,q,.95f);
                            Face(p,calyx,calyx+tip,p+tip*.96f+dir*.128f,tint*J(.72f,1.17f),f,g+.091f);
                            if(k>0&&k<10)Face(p+tip*.96f+dir*.128f,calyx+tip,p+tip+dir*.307f-up*.121f,
                                p+tip+dir*.307f-up*.121f,tint*J(.67f,1.01f),g+.091f,g+.14f);
                        }
                    }
                }
                tag=0;
            }
            void Fern(Vector3 p,float s){
                float spin=J(.01f,5f);
                for(int i=0;i<10;i++){
                    var dir=D(i*2.39996f+spin);var wing=Vector3.Cross(up,dir);
                    var belly=p+dir*J(.11f,.29f)*s+up*.49f*s;
                    var q=p+dir*J(.41f,.86f)*s+up*J(.43f,1.21f)*s;
                    var tint=Color.Lerp(C(0x0D5736),C(0x82BD31),J(.12f,.99f));
                    for(int n=-1;n<=1;n+=2){
                        var edge=belly+wing*(n*.116f*s)-up*.072f*s;
                        Face(p,belly,edge,edge,tint*(n<0?.86f:.67f));
                        Face(belly,q,edge,edge,tint*(n<0?1.06f:.84f));
                    }
                }
            }
            void Shell(Vector3 p){
                var c=Color.Lerp(C(0xFF9286),C(0xFFF1CD),J(.12f,.97f));
                float a=J(0,2*PI);
                for(int j=0;j<9;j++){
                    Vector3 pt=p+D(a+j*.26f)*.157f;
                    Vector3 end=p+D(a+(j+1)*.26f)*.157f;
                    Face(pt,end,p+up*.061f,p+up*.061f,c*(j%2==0?.76f:1f));
                }
            }
            void Grove(){
                foreach(int n in new[]{-1,1}){
                    foreach(float z in new[]{7.6f,16.8f,25.8f,34.2f,44.8f}){
                        Palm(V(-65.69f,0,z*n),J(7.36f,11.57f),-PI*.5f+J(-1,1));
                        if(z<40)Palm(V(-30.12f,0,z*n),J(7.13f,10.84f),PI*.5f+J(-.86f,.86f));
                    }
                    foreach(float x in new[]{-59.51f,-55.04f,-44.19f,-36.18f})
                        Palm(V(x,0,45.3f*n),J(6.4f,10.7f),(n==1?0:PI)+J(-.65f,.56f));
                    foreach(float z in new[]{11,31}){
                        Palm(V(-49,0,z*n),J(6.2f,9.7f),J(-.4f,.4f)+(n==-1?PI:0));
                        for(int k=0;k<6;k++)Fern(V(-49+J(-.86f,.86f),0,z*n+J(-.86f,.86f)),J(.38f,1));
                    }
                    for(int k=0;k<71;k++){
                        float z=J(5.94f,44.82f)*n;
                        float x=(k%2==1?-65.61f:-30.39f)+J(-.34f,.34f);
                        if(Abs(Abs(z)-40)<4.29f&&x> -31)continue;
                        if(k%4==0)Boulder(V(x,0,z),J(.12f,.51f),J(.19f,.5f),Color.Lerp(C(0x725B49),C(0xB4A278),J(.12f,.92f)));
                        else Fern(V(x,0,z),J(.33f,.88f));
                    }
                    for(int k=0;k<29;k++){
                        var pos=V(J(-64,-32),0,n*J(44,45.87f));
                        if(k%3==0)Shell(pos);
                        else Fern(pos,J(.34f,.94f));
                    }
                    Flush("Coconut fringe "+n);
                }
            }
            void Boat(Vector3 p,float yaw,bool longboat,Color hull,Color canopy){
                tag=2;seed=J(0,9);
                origin=p;forward=D(yaw);
                var right=Vector3.Cross(up,forward);
                float l=longboat?5.38f:3.58f,b=longboat?1.06f:1.23f;
                Color wood=C(0x724025),ivory=C(0xFFF2C6),amber=C(0xFFB72F),night=C(0x183A47);
                Vector3 F(float x,float y,float z)=>p+right*x+up*y+forward*z;
                Vector3 Rib(int side,float u,float v){
                    float narrow=Pow(Abs(u),longboat?3f:4.1f);
                    float width=b*(1-(longboat?.99f:u<0?.19f:.992f)*narrow)*side;
                    float tip=longboat?.58f:.36f;
                    return F(width*(.77f+.23f*v),-.41f+v*(1.17f+tip*narrow),u*l);
                }
                for(int i=0;i<18;i++){
                    float a=i/9f-1,c=(i+1)/9f-1;
                    for(int side=-1;side<=1;side+=2){
                        void Strip(float bottom,float top,Color shade){
                            Face(Rib(side,a,bottom),Rib(side,c,bottom),Rib(side,c,top),Rib(side,a,top),shade);
                        }
                        Strip(.02f,.54f,hull);Strip(.54f,.61f,amber);
                        Strip(.61f,.85f,longboat?hull:ivory);Strip(.85f,.94f,longboat?ivory:hull);
                        Strip(.94f,1,wood);
                    }
                    Face(Rib(-1,a,.58f),Rib(1,a,.58f),Rib(1,c,.58f),Rib(-1,c,.58f),longboat?wood:ivory);
                }
                Face(Rib(-1,-1,.01f),Rib(1,-1,.01f),Rib(1,-1,1),Rib(-1,-1,1),hull);
                for(int k=0;k<5;k++){
                    float z=l*(k*.275f-.60f);
                    Face(F(-b*.89f,.69f,z-.125f),F(b*.89f,.69f,z-.125f),F(b*.89f,.69f,z+.125f),F(-b*.89f,.69f,z+.125f),ivory);
                }
                float reach=l*(longboat?.52f:.48f);
                for(int n=-1;n<=1;n+=2){
                    for(int k=-1;k<=1;k+=2)Pole(F(n*b*.79f,.49f,k*reach),F(n*b*.79f,2.09f,k*reach),.043f,.034f,wood);
                    if(!longboat&&n==1)Face(F(-.94f,1,.83f),F(.94f,1,.83f),F(.84f,1.72f,.63f),F(-.84f,1.72f,.63f),C(0x53A5B5));
                    for(int k=0;k<10;k++){
                        float z=reach*(k*.2f-1),q=z+.203f*reach;
                        Color hue=k%3==0?ivory:canopy;
                        float x=b*1.05f*n;
                        Face(F(0,2.42f,z),F(0,2.42f,q),F(x,2.064f,q),F(x,2.064f,z),hue);
                        Face(F(x,2.065f,z),F(x,2.065f,q),F(x,1.88f,q),F(x,1.88f,z),hue*.88f);
                        Face(F(x,1.88f,z),F(x,1.88f,q),F(x,1.74f,(z+q)*.5f),F(x,1.74f,(z+q)*.5f),amber);
                    }
                }
                var mast=F(0,.66f,l*.81f);
                Pole(mast,mast+up*2.56f,.052f,.033f,wood);
                for(int i=0;i<3;i++){
                    var top=mast+up*(2.59f-i*.295f);
                    Face(top,top+forward*(1.26f-i*.11f)-up*.121f,top-up*.24f,top-up*.24f,i==0?hull:i==1?ivory:amber);
                }
                if(!longboat)Pole(F(0,-.19f,-l),F(0,1.08f,-l),.34f,.284f,night,8);
            }
            void Moorings(){
                var tar=C(0x263845);var fiber=C(0xE0B371);var timber=C(0x71422B);
                foreach(float x in new[]{30.54f,61.49f}){
                    float outward=x<40?-1:1;
                    foreach(float z in new[]{-34f,-10f,10f,34f}){
                        for(int n=-1;n<=1;n+=2){
                            var p=V(x,-1.99f,z+n*2.15f);
                            var bollard=Art.Group(root,"Mooring post",p+up*1.27f).gameObject.AddComponent<CapsuleCollider>();
                            bollard.radius=.147f;bollard.height=2.57f;
                            Pole(p,p+up*2.52f,.132f,.147f,timber,8);
                            Pole(p+up*2.51f,p+up*2.545f,.153f,.001f,fiber,8);
                            Pole(p+up*2.32f,p+up*2.46f,.161f,.161f,fiber,8);
                            Vector3 c=p+up*1.51f+Vector3.right*outward*.25f;
                            Vector3 Tire(float angle)=>c+V(0,.438f*Sin(angle),.438f*Cos(angle));
                            for(int j=0;j<15;j++){
                                float a=j*2*PI/15;
                                Pole(Tire(a),Tire(a+2*PI/15),.138f,.138f,tar,6);
                            }
                            Pole(Tire(PI*.5f),p+up*2.33f,.042f,.039f,fiber);
                        }
                        Vector3 Cord(float t)=>V(x,.35f-1.61f*t*(1-t),z+4.3f*(t-.5f));
                        for(int j=0;j<9;j++)Pole(Cord(j/9f),Cord((j+1)/9f),.044f,.044f,fiber);
                    }
                }
                Flush("Coir mooring lines and tyre fenders");
                Boat(V(-72.9f,0,-11),.055f,true,C(0x0B93A6),C(0xEF5031));
                Boat(V(-74,0,21),-.17f,false,C(0xDB3929),C(0x1BA1D5));
                Boat(V(73.49f,0,-34),.22f,true,C(0xD44037),C(0x03A590));
                Boat(V(78.6f,0,-26),-.18f,false,C(0x005CBD),C(0xFC8725));
                Boat(V(74.7f,0,13),.12f,true,C(0x2162CA),C(0xFF9A17));
                Boat(V(91,0,51),.74f,true,C(0xEC5340),C(0x037BAD));
                Boat(V(19,0,77),1.78f,true,C(0x047BAD),C(0xF85B23));
                Boat(V(-14,0,-79),1.74f,true,C(0xED502D),C(0xE5457A));
                Boat(V(17,0,-88),-.66f,false,C(0x317EAF),C(0xEB631C));
                Flush("Lepa-inspired canopied boats and day launches",6);
            }
            void Markers(){
                for(int j=0;j<56;j++){
                    float a=2*PI*j/56;
                    var p=D(a)*(74/Max(Abs(Cos(a)),Abs(Sin(a))));
                    if((Abs(p.x)>72&&p.z> -42&&p.z<30)||(p.z< -71&&Abs(p.x)<21)||(p.z>71&&Abs(p.x-19)<9))continue;
                    origin=p;forward=D(a);seed=J(0,6);tag=2;
                    var c=j%3==1?C(0xF8C126):C(0xF44A31);
                    Pole(p-up*.25f,p+up*.26f,.57f,.43f,c,9);
                    Pole(p+up*.26f,p+up*.56f,.43f,.24f,C(0xFFF7D1),9);
                    Pole(p+up*.56f,p+up*.85f,.24f,.021f,c,9);
                }
                Flush("Channel markers",6);
                for(int j=0;j<15;j++){
                    var center=V(j<6?-28:j<11?49:-68,J(7.18f,16.7f),j<6?-32:j<11?39:-2)+D(2.4f*j)*J(2,9);
                    tag=3;origin=center;seed=.53f*center.x+.23f*center.z;
                    var dir=D(seed);var side=Vector3.Cross(up,dir);
                    var white=C(0xFFFAEE);var dark=C(0x153041);
                    Pole(center-dir*.29f,center+dir*.24f,.102f,.048f,white);
                    Pole(center+dir*.23f,center+dir*.365f,.047f,.001f,C(0xFFA83B));
                    for(int k=-1;k<=1;k+=2){
                        Vector3 Wing(float u)=>center+side*(k*u)+up*.224f*Sin(u*PI*1.24f)-dir*u*u*.22f;
                        for(int t=0;t<6;t++){
                            float u=t*.15f,v=u+.15f;
                            Face(Wing(u)+dir*(.12f-u*.11f),Wing(u)-dir*.096f,Wing(v)-dir*.096f,Wing(v)+dir*(.12f-v*.11f),t<5?white:dark,u,v);
                        }
                    }
                }
                Flush("Gulls over the reef",29);
            }
            internal void Build(){Grove();Moorings();Markers();}
        }
    }
}
