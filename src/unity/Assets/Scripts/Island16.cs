using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // The five panels form one continuous walking surface. The mountains, shade,
    // mangroves and currents are built in district coordinates, not camera space.
    internal static class Island16
    {
        internal static void Build(Transform parent) => new Landscape(Art.Group(parent,"Machinchang • watershed")).Build();
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static Vector3 Dir(float a)=>V(Sin(a),0,Cos(a));
        static float Height(float x)=>Clamp((Abs(x)-16)*.5f,0,14);
        static Vector3 Floor(float x,float z)=>V(x,Height(x),z);
        static readonly Vector3 up=Vector3.up;
        static Color Hex(uint rgb)=>new Color((rgb>>16)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f);
        sealed class Batch
        {
            readonly List<Vector3> positions=new List<Vector3>(),normals=new List<Vector3>();
            readonly List<Color32> colors=new List<Color32>();
            readonly List<int> tris=new List<int>();
            bool hasFoliage;
            public int Add(Vector3 v,Vector3 n,Color c,int type=0)
            {
                int i=positions.Count;positions.Add(v);normals.Add(n);
                hasFoliage|=type==1;
                c.a=type/10f;colors.Add(c);return i;
            }
            public void Tri(int a,int b,int c){tris.Add(a);tris.Add(b);tris.Add(c);}
            public void Connect(int a,int b,int c,int d){Tri(a,b,c);Tri(a,c,d);}
            public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color shade,int type=0)
            {
                var n=Vector3.Cross(b-a,c-a).normalized;
                Connect(Add(a,n,shade,type),Add(b,n,shade,type),Add(c,n,shade,type),Add(d,n,shade,type));
            }
            public void Submit(Transform root,string label,Material mat,bool shadow=true)
            {
                if(positions.Count==0)return;
                var mesh=new Mesh{name=label,indexFormat=positions.Count>65534?IndexFormat.UInt32:IndexFormat.UInt16};
                mesh.SetVertices(positions);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetTriangles(tris,0);
                if(label=="Seven pools • spray")mesh.bounds=new Bounds(V(0,1.6f,33),V(13,8,10));
                mesh.UploadMeshData(true);
                var go=Art.Group(root,label).gameObject;
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;
                if(!shadow)renderer.shadowCastingMode=ShadowCastingMode.Off;
                else if(hasFoliage)renderer.shadowCastingMode=ShadowCastingMode.TwoSided;
                hasFoliage=false;
                positions.Clear();normals.Clear();colors.Clear();tris.Clear();
            }
        }
        sealed class Landscape
        {
            readonly Transform root;
            readonly System.Random gen=new System.Random(56016);
            readonly Batch land=new Batch(),water=new Batch();
            readonly Material soil=new Material(Resources.Load<Shader>("Island16Land"));
            readonly Material tide=new Material(Resources.Load<Shader>("Island16Water"));
            readonly List<Vector3> patches=new List<Vector3>();
            public Landscape(Transform r){root=r;}
            float R(float a=0,float b=1)=>a+(b-a)*(float)gen.NextDouble();
            void Box(Vector3 p,Vector3 size){
                var box=root.gameObject.AddComponent<BoxCollider>();box.center=p;box.size=size;
            }
            public void Build()
            {
                // The secondary ragdoll scene mirrors box colliders. Use the
                // same five walkable planes in both scenes, even on the slopes.
                Box(V(0,-.5f,0),V(32,1,150));
                foreach(int side in new[]{-1,1}){
                    Box(V(side*59.5f,13.5f,0),V(31,1,150));
                    var slope=Art.Group(root,"Forest track",V(side*30,7,0));
                    slope.localRotation=Quaternion.Euler(0,0,side*Atan(.5f)*Rad2Deg);
                    var col=slope.gameObject.AddComponent<BoxCollider>();
                    col.center=Vector3.down*.5f;
                    col.size=V(Sqrt(28*28+14*14),1,150);
                }
                foreach(int s in new[]{-1,1}){
                    Box(V(s*71,16,0),V(2,40,144)); Box(V(0,16,s*71),V(144,40,2));
                }
                Sea();
                Falls();
                Jungle();
                Understorey();
                Ground();
                land.Submit(root,"Valley floor • gravel and grass",soil,false);
                water.Submit(root,"Andaman • currents and waterfall",tide,false);
            }
            void Ground()
            {
                // Bake local canopy contact into the ground grid before uploading.
                const int count=151;
                var shade=new float[count,count];
                foreach(var p in patches){
                    int x0=RoundToInt(p.x)+75,z0=RoundToInt(p.z)+75,r=CeilToInt(p.y+1);
                    for(int i=Max(0,x0-r);i<=Min(150,x0+r);i++)
                    for(int j=Max(0,z0-r);j<=Min(150,z0+r);j++){
                        float a=i-75-p.x,b=j-75-p.z;
                        shade[i,j]=Max(shade[i,j],Clamp01(1-(a*a+b*b)/(p.y*p.y)));
                    }
                }
                for(int i=0;i<count;i++)for(int j=0;j<count;j++){
                    int x=i-75,z=j-75;
                    var n=V(-Sign(x)*.5f*Clamp01(Min(Abs(x)-15,45-Abs(x))*.75f),1,0).normalized;
                    int ix=land.Add(Floor(x,z),n,Color.white*(1-.46f*shade[i,j]),2);
                    if(i*j!=0)land.Connect(ix-count-1,ix-count,ix,ix-1);
                }
            }
            // Independent seed keeps tree, cover and collider placement deterministic.
            readonly System.Random foliage=new System.Random(1707);
            float J(float a=0,float b=1)=>a+(b-a)*(float)foliage.NextDouble();
            // Leaf blades use actual geometry so the shadow atlas sees the same gaps.
            void Blade(Vector3 foot,Vector3 end,Vector3 wing,Vector3 normal,Color tint,float fold)
            {
                var knee=Vector3.Lerp(foot,end,.52f)+up*fold;
                int k=land.Add(foot,normal,tint*.59f,1);
                land.Add(knee-wing,normal,tint*.94f,1);
                land.Add(end,normal,tint*1.17f,1);
                land.Add(knee+wing,normal,tint,1);
                land.Connect(k,k+1,k+2,k+3);
            }
            void Crown(Vector3 center,Vector3 extent,Color pigment,float phase)
            {
                bool far=Max(Abs(center.x),Abs(center.z))>65;
                int number=far?11:extent.x<1.25f?13:23;
                for(int j=0;j<number;j++){
                    float y=J(-.43f,.93f),angle=phase+j*2.39996f;
                    var d=Dir(angle);
                    var radial=d*Sqrt(1-y*y)+up*y;
                    var foot=center+Vector3.Scale(radial,extent)*J(.39f,.62f);
                    var tint=pigment*J(.78f,1.27f)*(.97f+.26f*y);
                    float len=J(.38f,.67f);
                    for(int i=-1;i<=1;i++){
                        var outwards=Dir(angle+i*.46f);
                        var span=(outwards*(1-.43f*y*y)+up*(y+J(-.33f,.38f)))*len;
                        var end=foot+Vector3.Scale(span,extent);
                        var wing=(Dir(angle+i*.46f+1.57f)+up*J(-.53f,.53f))*extent.x*J(.105f,.21f);
                        Blade(foot,end,wing,(outwards*.76f+up*(.67f+y)).normalized,tint*J(.85f,1.18f),extent.y*.09f);
                    }
                }
            }
            void Grass(Vector3 patch)
            {
                for(int k=0;k<14;k++){
                    var v=patch+Dir(J(0,6.28f))*J(.48f,2.61f);
                    if(Reserved(v.x,v.z,.15f))continue;
                    var foot=Floor(v.x,v.z)-up*.035f;
                    Color tint=Color.Lerp(Hex(0x42682a),Hex(0xb5be43),J());
                    for(int j=0;j<7;j++){
                        float angle=j*2.4f;
                        var d=Dir(angle);
                        var end=foot+d*J(.07f,.27f)+up*J(.13f,.39f);
                        Blade(foot,end,Dir(angle+1.57f)*J(.017f,.045f),(d+up).normalized,tint,.046f);
                    }
                }
            }
            // Irregular crowns and ledges sit on existing mesh vertices. This
            // stream may vary their silhouette without changing forest placement.
            readonly System.Random geology=new System.Random(1720);
            float G(float a=0,float b=1)=>a+(b-a)*(float)geology.NextDouble();
            void Outcrop(Vector3 p,float width,float height,Color tint,bool canopy)
            {
                int first=land.Add(p-up*height*.77f,Vector3.down,tint*.62f,canopy?3:0);
                float phase=G(0,6.28f),lean=G(-.43f,.43f);
                const int count=7;
                for(int row=0;row<2;row++)for(int i=0;i<count;i++){
                    var d=Dir(phase+(i+.24f*row)*(2*PI/count));
                    var xz=d*G(.65f,1.19f)*(1-.32f*row)+Vector3.right*(lean*row);
                    var v=p+xz*width+up*(height*(row*.95f+G(-.54f,-.09f)));
                    var normal=(d+up*(row-.32f)).normalized;
                    int j=land.Add(v,normal,tint*G(.61f+.24f*row,.94f+.24f*row),canopy?3:0);
                    int next=i==count-1?j-count+1:j+1;
                    if(row==0)land.Tri(first,next,j);
                    else land.Connect(j-count,next-count,next,j);
                }
                int tip=land.Add(p+up*height+Vector3.right*(lean*width),up,tint*1.12f,canopy?3:0);
                for(int i=0;i<count;i++)land.Tri(tip,tip-count+i,tip-count+(i+1)%count);
            }
            void Mass(Vector3 center,Vector3 extent,Color pigment,int type,int side=8,int rows=4)
            {
                float phase=R(0,6.28f);
                bool cliff=type==0&&rows==7;
                var ledges=cliff?new List<Vector3>():null;
                bool crown=type==1&&extent.x<7&&extent.y>extent.x*.28f;
                if(crown)Crown(center,extent,pigment,phase);
                for(int row=0;row<=rows;row++){
                    float a=(float)row/rows,h=-Cos(a*PI),rad=Sin(a*PI);
                    for(int i=0;i<side;i++){
                        var d=Dir(phase+(i+.19f*row)*2*PI/side);
                        var local=d*rad*R(.84f,1.16f)+up*(h+R(-.105f,.105f)*rad);
                        if(crown){
                            local*=J(.55f,.81f);
                            local.y*=.78f;
                        }else if(cliff&&rad>.01f){
                            local.x+=h*.29f*Cos(phase);
                            local.z+=G(-.19f,.14f)*rad;
                            local.y+=G(-.11f,.11f)*rad;
                        }else if(type==0&&rows<=5&&extent.x>.32f){
                            // Flatten the top plane and shear fractured blocks sideways.
                            local.x+=.16f*h*Cos(phase);
                            local.z+=.16f*h*Sin(phase);
                            local.y=Clamp(local.y*1.39f,-.93f,.87f)+.12f*local.x;
                        }
                        var n=V(local.x,local.y*(type==1?1.6f:1),local.z).normalized;
                        var pos=center+Vector3.Scale(local,extent);
                        if(cliff&&Abs(pos.x)>4.7f&&pos.y>0&&local.z<-.35f)ledges.Add(pos);
                        var tint=pigment*(.61f+.54f*a)*R(.87f,1.12f);
                        int k=land.Add(pos,n,tint,type);
                        if(row>0){int next=i==side-1?k-side+1:k+1;land.Connect(k-side,next-side,next,k);}
                    }
                }
                if(cliff)foreach(var p in ledges){
                    if(G()>.72f)continue;
                    float width=G(.53f,1.49f);
                    Outcrop(p,width,G(.46f,1.57f),Color.Lerp(pigment,Hex(0x968475),G(0,.54f)),false);
                }
            }
            void Sea()
            {
                water.Face(V(-420,-22,-420),V(-420,-22,420),V(420,-22,420),V(420,-22,-420),Color.white,0);
                for(int j=0;j<2;j++)for(int i=0;i<21;i++){
                    float a=(i+.2f+j*.5f)*PI*2/21;
                    if(j==0&&Abs(Sin(a))<.48f)continue;
                    var p=Dir(a)*R(113+j*56,135+j*56);
                    float width=R(18,37),h=R(20,49)+j*8;
                    Mountain(p,width,h);
                    for(int k=0;k<4;k++)Mountain(p+Dir(R(0,6.28f))*R(7,19),width*R(.39f,.81f),h*R(.31f,.86f));
                }
                foreach(int s in new[]{-1,1}){
                    Mountain(V(s*27,0,s*108),10,18);
                    Mountain(V(s*34,0,s*106),9,12);
                    Mountain(V(-s*37,0,s*135),17,24);
                    for(int i=-78;i<=78;i+=7){
                        foreach(var p in new[]{V(i,0,80*s),V(80*s,0,i)}){
                            float top=Height(p.x)+R(-1.4f,3);
                            Mass(p+up*(top*.5f-13),V(9,top*.5f+14,9),Hex(0x577669),0,10,6);
                            Mass(p+up*top,V(8,2.3f,7),Hex(0x407b49),1,8,4);
                        }
                    }
                    land.Face(V(-75,-24,s*75),V(75,-24,s*75),V(75,0,s*75),V(-75,0,s*75),Hex(0x335756));
                }
                land.Submit(root,"Straits • limestone islands",soil,false);
            }
            void Mountain(Vector3 p,float width,float height)
            {
                const int steps=21;
                var ridge=new List<Vector3>();
                float phase=R(0,5),lean=R(-.24f,.24f);
                for(int j=0;j<=9;j++){
                    float u=j/9f;
                    for(int i=0;i<steps;i++){
                        float a=2*PI*i/steps;
                        var d=Dir(a);
                        float h=Sin(phase+4*a)*.14f+Cos(phase+7*a)*.09f;
                        float r=Pow(1-u,.32f)*(1+h+R(-.115f,.115f));
                        float knoll=Sin(phase*3.7f+a*3)*.11f+.084f*Cos(phase+a*5);
                        var pos=p+(d*r+Vector3.right*lean*u)*width+up*(height*u*(1+knoll*Min(1,(1-u)*5))-24);
                        if(j>=6&&j<9){
                            pos.y+=height*G(-.028f,.038f);
                            if(pos.y>-7)ridge.Add(pos);
                        }
                        var tint=Color.Lerp(Hex(0x193a3b),Hex(0x2e6a39),Clamp01(u+.14f*h))*R(.86f,1.06f);
                        if(u<.10f)tint=Hex(0xc9c99d);
                        int k=land.Add(pos,(d*(1-u)+up*.41f).normalized,tint,3);
                        if(j>0){int next=i==steps-1?k-steps+1:k+1;land.Connect(k-steps,next-steps,next,k);}
                    }
                }
                foreach(var v in ridge){
                    if(G()>.68f)continue;
                    float r=G(.058f,.123f)*width;
                    var shade=Color.Lerp(Hex(0x204e34),Hex(0x578541),G());
                    Outcrop(v,r,r*G(.66f,1.58f),shade,true);
                }
            }
            void Falls()
            {
                // A horseshoe of basalt supports the cataract. The wading line
                // stays continuous through the pool with no step or hidden ledge.
                Box(V(0,5.3f,41.6f),V(16,10.8f,9.2f));
                for(int x=-10;x<=10;x+=2){
                    float y=R(10.8f,14.1f)-.048f*x*x;
                    var p=V(x,y*.38f,40.9f-.025f*x*x);
                    Mass(p,V(3.7f,y*.65f,4.18f),Hex(0x596664),0,9,7);
                    Mass(p+up*(y*.56f),V(3.1f,1.2f,3.4f),Hex(0x55802c),1);
                    if(Abs(x)>3)Fern(V(x,y,38.5f),2.9f);
                }
                // Shared vertices along the whole lip avoid depth discontinuities
                // between the seven channels when seen through the contact pass.
                var hues=new Color[7];
                for(int i=0;i<hues.Length;i++)
                    hues[i]=Color.Lerp(Hex(0xa9f2ef),Hex(0x25a7bc),R(.12f,.75f));
                const int cols=49;
                for(int j=0;j<=64;j++){
                    float a=j/64f;
                    for(int i=0;i<cols;i++){
                        float u=(i-24)/24f;
                        float h=12.57f-2.13f*u*u+.144f*Sin(u*7.4f);
                        float x=3.33f*u*(1+.13f*a)+.063f*Sin(6*a+3*u);
                        float z=36.02f+3.83f*Pow(1-a,6)-1.28f*a+.09f*Cos(5.74f*u)+.038f*Sin(19*u+1.4f*a);
                        var pos=V(x,h*(1-a*a),z);
                        float blend=3*(1+u);
                        int v=Min(FloorToInt(blend),5);
                        var shade=Color.Lerp(hues[v],hues[v+1],blend-v);
                        int k=water.Add(pos,Vector3.back,shade,2);
                        if(j>0&&i>0)water.Connect(k-cols-1,k-cols,k,k-1);
                    }
                }
                // Impact foam now lives on the pool surface, without overlapping
                // opaque caps. Advance the original seed sequence for the forest.
                for(int i=0;i<15;i++){R();R();}
                // Stream winds through the deep part of the valley.
                for(int z=-76;z<=37;z++){
                    float cx=Stream(z),w=1.45f+.25f*Cos(z*.8f)+6.8f*SmoothStep(0,1,InverseLerp(19,29,z));
                    int ix=water.Add(V(cx-w,.018f,z),up,Color.white,1);
                    water.Add(V(cx+w,.018f,z),up,Color.white,1);
                    if(z>-76)water.Connect(ix-2,ix,ix+1,ix-1);
                }
                foreach(int side in new[]{-1,1}){
                    for(int j=0;j<6;j++){
                        float x=side*R(5.7f,10.4f),z=R(35.7f,39.3f);
                        Rock(x,z,R(1,2.15f));Fern(V(x,.4f,z-.6f),R(.8f,1.75f));
                    }
                    for(int i=0;i<19;i++){
                        float z=R(-68,17);
                        float x=Stream(z)+side*R(1.58f,1.95f);
                        if(Abs(z+11)<3||Abs(z+43)<4||Abs(z-8)<3||Reserved(x,z,1))continue;
                        Mass(V(x,.03f,z),V(.42f,.18f,.39f),Hex(0x777d6e),0,6,3);
                        if(i%2==0)Fern(V(x,0,z),.54f);
                    }
                }
                var timber=Art.Group(root,"Mangrove • crossings");
                foreach(float center in new[]{-43f,-4f,17f}){
                    float x=Stream(center);
                    // One continuous tread below the slats instead of
                    // grounding characters on the stream bed through the wood.
                    var deck=Art.Group(timber,"Stream bridge",V(x,.024f,center)).gameObject.AddComponent<BoxCollider>();
                    deck.size=V(6.97f,.084f,3.2f);
                    for(int i=-8;i<=8;i++)Art.Box(timber,"Teak",V(x+i*.41f,.034f,center),V(.4f,.064f,3.2f+R(-.1f,.1f)),i%2==0?"C68349":"AB6D3F");
                    foreach(int s in new[]{-1,1}){
                        Art.Box(timber,"Edge",V(x,.11f,center+1.44f*s),V(7.05f,.123f,.16f),"845132");
                        foreach(float dx in new[]{-3.1f,3.1f}){
                            Art.Box(timber,"Bollard",V(x+dx,.43f,center+1.45f*s),V(.25f,.86f,.25f),"5E4534",true);
                            Art.Box(timber,"Band",V(x+dx,.68f,center+1.45f*s),V(.27f,.127f,.27f),"FFCA4A");
                        }
                    }
                }
                Art.Batch(timber,true);
                land.Submit(root,"Seven pools • basalt terraces",soil);
            }
            static float Stream(float z)=>4.5f*Sin(z*.12f)*SmoothStep(0,1,InverseLerp(27,10,z));
            static bool Reserved(float x,float z,float radius)
            {
                float a=Abs(x);
                bool Near(float px,float pz,float r)=>Abs(a-px)<r+radius&&Abs(z-pz)<r+radius;
                return a+radius>42||Abs(z-29)<3+radius||Near(0,30,8)||Near(11,18,2.6f)
                    ||Near(10,-43,2.6f)||Near(9,55,2.6f)||Near(0,-11,2.6f)||Near(12,-18,2.6f)
                    ||Near(10,-8,3)||Near(0,40,10)||Near(0,17,3)||Near(0,-4,3)||Near(0,-43,3)
                    ||(a>32&&Abs(z+29)<7+radius)||Abs(x-Stream(z))<radius+1.8f;
            }
            void Rock(float x,float z,float r)
            {
                var p=Floor(x,z);
                float h=r*R(.68f,1.37f);
                Mass(p+up*(h*.18f),V(r,h,r*.97f),Hex(0x787464),0,7,5);
                Box(p+up*(h*.35f),V(r*1.49f,h*1.5f,r*1.46f));
                patches.Add(V(x,r*1.75f,z));
                if(r>1.4f)Mass(p+up*h*.95f,V(r*.68f,h*.225f,r*.61f),Hex(0x6c8e37),1,7,3);
            }
            void Trunk(Vector3 a,Vector3 b,float r0,float r1,Color col)
            {
                for(int j=0;j<7;j++){
                    var d=Dir(j*2*PI/7);var e=Dir((j+1)*2*PI/7);
                    land.Face(a+d*r0,a+e*r0,b+e*r1,b+d*r1,col*R(.84f,1.15f),r0>.05f?5:1);
                }
            }
            void Leaf(Vector3 p,float a,float span,float rise,float droop,float w,Color tint,bool split)
            {
                var d=Dir(a);var side=Dir(a+PI*.5f);
                if(split){
                    // Arching palm rachis with separate, twisting pairs of pinnae.
                    int count=Max(Abs(p.x),Abs(p.z))>65?10:16;
                    Vector3 prev=p;
                    for(int j=1;j<=count;j++){
                        float u=(float)j/count,slope=(rise-droop*2*u)/span;
                        var c=p+d*(span*u)+up*(rise*u-droop*u*u);
                        var half=side*(w*(.09f-.064f*u));
                        var nrm=(up-d*slope).normalized;
                        land.Face(prev-half,prev+half,c+half,c-half,tint*1.19f,1);
                        for(int sign=-1;sign<=1;sign+=2){
                            float len=w*Pow(Sin(PI*u*.976f),.66f)*J(.91f,1.26f);
                            var tangent=d+up*slope;
                            var end=c+(side*sign+tangent*(.28f+.65f*u)-up*J(.34f,.84f))*len;
                            var wing=tangent*(span/count)*J(.58f,.95f);
                            Blade((c+prev)*.5f,end,wing,(nrm+side*sign*.48f).normalized,tint*J(.73f,1.09f),len*.13f);
                        }
                        prev=c;
                    }
                    return;
                }
                const int n=8;
                for(int i=0;i<=n;i++){
                    float t=i/(float)n;
                    var c=p+d*(span*t)+up*(rise*t-droop*t*t);
                    float width=w*Pow(Max(0,Sin(PI*t)),.7f);
                    int ix=0;
                    for(int k=-1;k<=1;k++){
                        float f=Abs(k)*width;
                        var pos=c+side*(k*width)+d*(f*.37f)-up*(f*.48f);
                        var normal=(up+side*k*.38f-d*((rise-droop*2*t)/span)).normalized;
                        var shade=tint*((k==0?1.09f:.81f)*(.66f+t*.52f));
                        ix=land.Add(pos,normal,shade,1);
                        if(i>0&&k>-1)land.Connect(ix-4,ix-1,ix,ix-3);
                    }
                }
            }
            void Fern(Vector3 p,float scale)
            {
                float phase=R(0,6);
                for(int i=0;i<8;i++){
                    float s=R(.74f,1.17f)*scale;
                    var tint=Color.Lerp(Hex(0x1a7451),Hex(0x89b837),R());
                    Leaf(p,phase+i*2.4f,s*R(.5f,1),s*R(1.55f,2.5f),s*1.16f,s*.164f,tint,false);
                }
                if(R()<.4f){
                    float h=scale*1.03f;
                    Trunk(p,p+up*h,.016f,.012f,Hex(0x7c8e25));
                    for(int i=0;i<5;i++)
                        Leaf(p+up*(h+i*scale*.065f),i*PI+phase,scale*.17f,scale*.21f,scale*.06f,scale*.058f,i<3?Hex(0xff5230):Hex(0xffb72b),false);
                }
            }
            void Tree(float x,float z,float h,bool palm,bool solid=true)
            {
                var basePos=Floor(x,z)-up*.24f;
                float thickness=h*(palm?.033f:.054f);
                var tip=basePos+up*h+Dir(R(0,6.28f))*h*R(.04f,.16f);
                var mid=Vector3.Lerp(basePos,tip,.44f);
                var bark=Hex(palm?0x8b6548u:0x6d543bu);
                Trunk(basePos,mid,thickness*1.52f,thickness,bark);
                Trunk(mid,tip,thickness,thickness*.62f,bark);
                if(solid){
                    // Match the lean and taper of the visible trunk, especially
                    // where the camera or a player can pass beside a leaning palm.
                    void Stem(Vector3 a,Vector3 b,float radius){
                        var node=Art.Group(root,"Sloping trunk",(a+b)*.5f);
                        node.localRotation=Quaternion.FromToRotation(up,b-a);
                        var col=node.gameObject.AddComponent<CapsuleCollider>();
                        col.radius=radius;col.height=(b-a).magnitude+radius*1.7f;
                    }
                    Stem(basePos,mid,thickness*1.26f);
                    Stem(mid,tip,thickness*.81f);
                    patches.Add(V(x,h*.31f,z));
                    for(int j=0;j<6;j++){
                        var d=Dir(1.05f*j+.32f);
                        var edge=basePos+d*thickness*J(2.3f,3.46f);
                        var foot=Floor(edge.x,edge.z)-up*.055f;
                        var crest=basePos+d*thickness+up*(thickness*J(1.81f,3.3f)+.24f);
                        var side=Vector3.Cross(d,up)*thickness*.63f;
                        land.Face(basePos+side,foot,crest,crest,bark*.78f,5);
                        land.Face(basePos-side,crest,foot,foot,bark*.89f,5);
                    }
                }
                if(palm){
                    for(int i=0;i<14;i++){
                        float a=i*2.39996f;
                        float length=h*R(.35f,.51f);
                        Leaf(tip,a,length,length*(1.46f-.081f*i),length*1.01f,length*.171f,Color.Lerp(Hex(0x9cc534),Hex(0x147050),i/13f),true);
                    }
                    for(int i=0;i<4;i++)Mass(tip+Dir(i*1.57f)*.22f-up*R(.05f,.32f),V(.19f,.25f,.19f),Hex(0xb59434),0,5,3);
                }else{
                    var tint=Color.Lerp(Hex(0x207455),Hex(0x8fb638),R());
                    for(int i=0;i<5;i++){
                        var branch=tip+Dir(i*2.4f)*h*(i==0?0:R(.18f,.29f))+up*(i==0?.09f:R(-.21f,-.02f))*h;
                        if(i!=0)Trunk(mid,branch,thickness*.6f,.06f,bark);
                        float radius=h*R(.19f,.31f);
                        Mass(branch,V(radius,radius*.74f,radius),tint*R(.85f,1.13f),1,8,5);
                        // Small, overlapping leaf fans break up the silhouette.
                        // Keep the gameplay PRNG sequence unchanged.
                        if(solid)for(int fan=0;fan<11;fan++){
                            float a=fan*2.4f+i*1.13f;
                            float r=radius*(.34f+.078f*(fan%3));
                            var bud=branch+Dir(a)*(.8f*radius)+up*(radius*(.31f-.13f*(fan%5)));
                            for(int j=-1;j<=1;j++)
                                Leaf(bud,a+j*.62f,r,r*(.88f+.21f*j),r*.94f,r*.30f,
                                    tint*(1.22f-.07f*(fan%5)+j*.08f),false);
                        }
                    }
                }
            }
            void Understorey()
            {
                // Add foliage only after all gameplay positions are chosen. This
                // pass does not generate obstacles or change the traversal grid.
                var planted=patches.ToArray();
                foreach(var patch in planted){
                    if(Abs(patch.x)>40||patch.z>32&&Abs(patch.x)<12)continue;
                    Grass(patch);
                    for(int k=0;k<6;k++){
                        var v=patch+Dir(R(0,2*PI))*R(.35f,1.94f);
                        if(Reserved(v.x,v.z,.28f))continue;
                        float r=R(.46f,1.25f);
                        var c=Color.Lerp(Hex(0x134c36),Hex(0x96ae38),R());
                        Mass(Floor(v.x,v.z)+up*r*.18f,V(r,r*.48f,r*.83f),c,1,7,3);
                    }
                }
                land.Submit(root,"Gingers • understory",soil);
                for(int side=-1;side<=1;side+=2){
                    for(int j=0;j<109;j++){
                        float x=side*R(17,41),z=R(-68,67);
                        bool over=Abs(z-8+18*Pow(x/44f,2))<11||Abs(z+29)<12;
                        if(over||Abs(z-29)<5.8f||Reserved(x,z,.86f))continue;
                        float h=R(4,13);
                        var p=Floor(x,z);
                        Trunk(p-up*.18f,p+up*h,.158f,.077f,Hex(0x6f5543));
                        var tint=Color.Lerp(Hex(0x1a5940),Hex(0x739e31),R());
                        for(int k=0;k<5;k++){
                            var v=Dir(k*2.4f)*h*.125f;
                            float r=R(.16f,.27f)*h;
                            Mass(p+v+up*h*R(.68f,1.02f),V(r,r*.87f,r),tint,1,7,4);
                        }
                        patches.Add(V(x,h*.25f,z));
                    }
                    for(int i=-78;i<=78;i+=4){
                        foreach(var p in new[]{V(i,0,side*R(73,81)),V(side*R(73,82),0,i)}){
                            float h=Height(p.x)+R(4,10);
                            for(int k=0;k<3;k++){
                                var q=p+Dir(R(0,6.28f))*R(1,5);
                                var c=Color.Lerp(Hex(0x18543c),Hex(0x56863a),R());
                                var r=R(3.2f,6.9f);
                                Mass(q+up*(h+R(-6,1)),V(r,r*.92f,r),c,1,7,4);
                            }
                        }
                    }
                    land.Submit(root,"Rainforest • crowns "+side,soil);
                    for(int i=-69;i<=34;i++){
                        float z=i+R(-.5f,.5f);
                        if(Abs(z+43)<2||Abs(z+4)<2||Abs(z-17)<2||Abs(z+11)<2)continue;
                        float w=1.45f+.25f*Cos(z*.8f)+6.8f*SmoothStep(0,1,InverseLerp(19,29,z));
                        float x=Stream(z)+side*(w+R(-.2f,.37f));
                        if(Abs(x-10*side)<1.58f&&Abs(z-18)<1.68f)continue;
                        float r=R(.19f,.68f);
                        Mass(V(x,-.04f,z),V(r,.48f*r,r*.76f),Hex(0x857d68),0,6,3);
                        if(R()<.42f)Fern(V(x+side*.28f,0,z),R(.19f,.71f));
                    }
                }
                for(int i=0;i<80;i++){
                    float x=R(4.38f,11.16f)*(i%2==0?1:-1),z=R(34.9f,37.2f);
                    float h=11.6f-x*x*.048f;
                    float r=R(.72f,1.59f);
                    Mass(V(x,h+R(-.4f,1.28f),z),V(r,r*.84f,r*1.05f),Color.Lerp(Hex(0x215936),Hex(0x709233),R()),1,7,4);
                    if(i%3==0)Fern(V(x,0,z-1.18f),R(.73f,1.75f));
                }
                land.Submit(root,"Seven pools • riverbank",soil);
                for(int i=0;i<182;i++){
                    bool droplet=i>=64;
                    var anchor=V(R(-4.05f,4.05f),.125f,R(33.49f,34.33f));
                    var seed=new Color(R(),R(),R());
                    int j=waterMist.Add(anchor,V(-1,-1,0),seed,droplet?1:0);
                    waterMist.Add(anchor,V(1,-1,0),seed,droplet?1:0);
                    waterMist.Add(anchor,V(1,1,0),seed,droplet?1:0);
                    waterMist.Add(anchor,V(-1,1,0),seed,droplet?1:0);
                    waterMist.Connect(j,j+1,j+2,j+3);
                }
                waterMist.Submit(root,"Seven pools • spray",new Material(Resources.Load<Shader>("Island16Mist")),false);
            }
            readonly Batch waterMist=new Batch();
            void Jungle()
            {
                foreach(int side in new[]{-1,1}){
                    for(int j=0;j<28;j++){
                        float a=R(-71,71),b=side*R(68.5f,75);
                        Tree(a,b,R(4,9),j%4==0,false);
                        Tree(b,a,R(5,10),j%3==0,false);
                    }
                    land.Submit(root,"Canopy • ridge "+side,soil);
                    for(int i=0;i<76;i++){
                        float x=R(4,41)*side,z=R(-65,65);
                        if(Reserved(x,z,1.9f))continue;
                        bool nearBridge=Abs(z-8+18*Pow(x/44f,2))<10;
                        bool underCab=Abs(z+29)<12;
                        bool palm=R()<.48f;
                        float h=R(4.4f,10.3f);
                        if(nearBridge||underCab)h=Min(h,(11.5f-Height(x))*.71f);
                        if(h>=4.2f)Tree(x,z,h,palm);
                        else if(h>1.3f)Rock(x,z,Min(h*.5f,1.3f));
                        else continue;
                        for(int k=0;k<3;k++){
                            var offset=Dir(R(0,6.28f))*R(.58f,2.28f);
                            Fern(Floor(x+offset.x,z+offset.z),R(.42f,1.26f));
                        }
                    }
                    land.Submit(root,"Canopy • lower forest "+side,soil);
                    for(int i=0;i<64;i++){
                        float x=R(4,41)*side,z=R(-65,65),r=R(.67f,2.21f);
                        if(Reserved(x,z,r)||Height(x)+r*1.65f>12&&Abs(z)<39)continue;
                        Rock(x,z,r);
                        Fern(Floor(x+r*.7f,z+.7f*r),R(.49f,.98f));
                    }
                    land.Submit(root,"Limestone • outcrops "+side,soil);
                }
            }
        }
    }
}
