using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class Semporna18
    {
        internal static bool Active;
        internal static float Level, Ebb;
        internal static readonly Vector3 Start=new Vector3(-58,0,0),Prize=new Vector3(0,5,0);
        internal static readonly Vector3[] Starts=new Vector3[15],Guns=new Vector3[15];
        internal static readonly Vector3[] Ends={new Vector3(0,0,0),new Vector3(-48,0,18),new Vector3(46,0,0),new Vector3(0,0,40)};
        internal static float Shoal(float x)=>-40+4*Cos(.105f*x);
        internal static bool Submerged(Vector3 p)=>p.y<Level-.1f;
        internal static float Tide(float t){
            float s=Repeat(t,86);
            return 1-SmoothStep(0,1,InverseLerp(32,44,s))+SmoothStep(0,1,InverseLerp(67,79,s));
        }
        internal static void Set(float seconds,float waterClock){
            Ebb=Tide(seconds);Level=Lerp(-1.05f,-1.97f,Ebb);
            Shader.SetGlobalVector("_Tide18",new Vector4(1,Level,Ebb,waterClock));
        }
        // Flood current splits at the centre and carries stranded players to
        // the nearest bank. Elevated boardwalks and the other channels stay open.
        internal static Vector3 Current(Vector3 p){
            if(p.y>-.45f || Abs(p.x)>29 || Abs(p.z-Shoal(p.x))>7.8f)return Vector3.zero;
            float vx=Sign(p.x)*SmoothStep(0,1,InverseLerp(.54f,.29f,Ebb))*5.1f;
            return new Vector3(vx,0,-.42f*Sin(.105f*p.x)*vx);
        }
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static void Block(Transform t,string name,Vector3 pos,Vector3 size){
            var b=Art.Group(t,name,pos).gameObject.AddComponent<BoxCollider>();b.size=size;
        }
        static void Beach(Transform t){
            // One continuous triangulated floor lets feet follow the wet sand,
            // sandy sloping banks, and the rise from the seabed to the boardwalk.
            const int N=289;
            var v=new Vector3[N*N];var indices=new int[(N-1)*(N-1)*6];int k=0;
            for(int iz=0;iz<N;iz++)for(int ix=0;ix<N;ix++){
                float x=ix*.5f-72,z=iz*.5f-72;
                float a=Max(Abs(x+48)-18,0),b=Max(Abs(z)-46,0);
                float beach=-.48f*Sqrt(a*a+b*b);
                float lateral=Abs(z-Shoal(x));
                float bar=-1.54f-.055f*lateral-.53f*Max(0,lateral-4.5f);
                if(x< -32||x>34)bar=-3;
                float ramp=Min(-.01f,-.42f*(30.85f-x))-.51f*Max(0,Abs(z+42.5f)-2.8f);
                if(x<24 || x>34)ramp=-3;
                int n=iz*N+ix;
                v[n]=V(x,Max(-2.57f,Max(beach,Max(bar,ramp))),z);
                if(iz>0&&ix>0){
                    indices[k++]=n-N-1;indices[k++]=n-1;indices[k++]=n;
                    indices[k++]=n-N-1;indices[k++]=n;indices[k++]=n-N;
                }
            }
            var mesh=new Mesh{name="Sulawesi • tidal flats",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
            mesh.vertices=v;mesh.triangles=indices;mesh.RecalculateNormals();
            var bank=Art.Group(t,"Mabul tidal shelf").gameObject;
            bank.AddComponent<MeshFilter>().sharedMesh=mesh;
            bank.AddComponent<MeshRenderer>().sharedMaterial=new Material(Resources.Load<Shader>("PearlSand18"));
            bank.AddComponent<MeshCollider>().sharedMesh=mesh;
            foreach(int s in new[]{-1,1}){
                Block(t,"Marine perimeter",V(0,4,s*70.5f),V(144,16,1));
                Block(t,"Marine perimeter",V(70.5f*s,4,0),V(1,16,144));
            }
        }
        // Openings in the two kerbs are expressed along the long axis in
        // world metres. Keep the load-bearing beam continuous below the deck.
        static void Walk(Transform t,float x,float z,float length,float width,bool north=false,
                         Vector2[] left=null,Vector2[] right=null){
            Transform b=Art.Group(t,"Ironwood causeway",V(x,0,z));
            if(north)b.localRotation=Quaternion.Euler(0,-90,0);
            Block(b,"Boardwalk",V(0,-.115f,0),V(length,.23f,width));
            var timber=new[]{"AC7046","B37D52","BE895C","CB935F","B98251","C89261"};
            int n=RoundToInt(length/.39f);
            float step=length/n;
            for(int i=0;i<n;i++)
                Art.Box(b,"Plank",V((i+.5f)*step-length/2,-.115f,0),V(step-.009f,.23f,width),timber[(i*5+i/4)%6]);
            foreach(int sign in new[]{-1,1}){
                var gaps=sign<0?left:right;
                float origin=north?z:x;
                float e=(width/2-.15f)*sign;
                Art.Box(b,"Truss",V(0,-.29f,e),V(length,.26f,.24f),"613832");
                void Rim(float a,float end){
                    if(end-a<.06f)return;
                    Art.Box(b,"Salt line",V((a+end)*.5f,.002f,e),V(end-a,.022f,.135f),"D8B371");
                }
                float start=-length/2;
                if(gaps!=null)foreach(var span in gaps){
                    Rim(start,span.x-origin);start=span.y-origin;
                }
                Rim(start,length/2);
                int posts=Max(2,RoundToInt(length/4.6f));
                for(int j=0;j<posts;j++){
                    float u=(j+.5f)*length/posts-length/2;
                    bool open=false;
                    if(gaps!=null)foreach(var span in gaps)
                        if(u+origin>span.x-.26f&&u+origin<span.y+.26f)open=true;
                    // Seabed can be over three metres below the deck.
                    Art.Cylinder(b,"Piling",V(u,-2.12f,e),V(.29f,3.97f,.29f),"503C36",true);
                    // Diagonal knees transfer the load into the pile. A short
                    // through-bolt secures the shoe, clear of the walking plane.
                    float brace=u<0?1:-1;
                    Art.Box(b,"Knee",V(u+.42f*brace,-.784f,e),V(1.22f,.128f,.144f),"6F4536",
                        false,V(0,0,44*brace));
                    Art.Cylinder(b,"Shoe bolt",V(u,-.29f,e+sign*.139f),V(.095f,.103f,.095f),
                        "403B37",false,V(90,0,0));
                    Art.Cylinder(b,"Iron strap",V(u,-.52f,e),V(.315f,.116f,.315f),"304448");
                    if(open||j%3!=1)continue;
                    Art.Box(b,"Cleat",V(u,.32f,e),V(.32f,.64f,.32f),"144554",true);
                    Art.Box(b,"Brass",V(u,.61f,e),V(.37f,.12f,.37f),"FFC351");
                    Art.Box(b,"Foot",V(u,.04f,e),V(.371f,.08f,.37f),"443831");
                }
            }
        }
        static void Boardwalks(Transform root){
            var t=Art.Group(root,"Kapalai • coral walk");
            Vector2 Gap(float center,float span)=>new Vector2(center-span*.5f,center+span*.5f);
            Walk(t,-22,0,16,7,left:new[]{Gap(-20,3.6f)});
            Walk(t,22.25f,0,16.5f,7,left:new[]{Gap(22,3.6f)});
            Walk(t,.25f,40,60.5f,7,left:new[]{Gap(0,7)},right:new[]{Gap(-22,3.6f),Gap(0,3.6f)});
            Walk(t,0,25.25f,22.5f,7,true);
            var resort=new[]{Gap(0,86)};
            Walk(t,34,0,92,7,true,resort,new[]{Gap(-42.5f,5),Gap(0,7),Gap(40,7)});
            Walk(t,58,0,92,7,true,new[]{Gap(-21,10),Gap(21,10)},resort);
            // Villa decks occupy z = ±[2,18] and ±[22,38].
            for(int j=-2;j<=2;j++){
                bool outer=Abs(j)==2;
                var join=new[]{Gap(46,17)};
                Walk(t,46,j*20+(outer?.5f*Sign(j):0),17,outer?5:4,false,
                     outer&&j<0?null:join,outer&&j>0?null:join);
            }
            // Short east and south landings and stairs back from the lagoon.
            Walk(t,0,-16,4,7,true);
            foreach(var p in new[]{V(0,0,-18),V(0,0,43.5f),V(-20,0,-3.5f),V(22,0,-3.5f),V(34,0,-46),V(58,0,-46),V(34,0,46),V(58,0,46),V(-22,0,43.5f)}){
                int side=p.z>0?1:-1;
                for(int j=0;j<13;j++){
                    float y=-(j+1)*.194f;
                    Art.Box(t,"Sea steps",p+V(0,y-.107f,(j+.5f)*side*.42f),V(3.6f,.21f,.42f),j%3==0?"D4AC79":"986646",true);
                }
                for(int j=-1;j<=1;j+=2){
                    Art.Box(t,"Swim ladder",p+V(j*1.7f,.51f,0),V(.2f,1.24f,.2f),"146277",true);
                    Art.Box(t,"Buoy",p+V(j*1.7f,1.12f,0),V(.33f,.24f,.33f),"F4743D");
                }
            }
            Art.Batch(t,true,true);
        }
        internal static void Build(Transform t){
            Beach(t);Lagoon18.Build(t);Boardwalks(t);Villas18.Build(t);Rig18.Build(t);ShoalArt18.Build(t);
        }
    }
}
