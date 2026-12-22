using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        AirPlumes22 airPlumes22;
        void WorldThermal22(float dt,float sun,float shelter,float water,float mist,float rain,float cool,float heat)
        {
            if(!world||hero==null||!hero.alive||flying||previewSequence||armoryOpen){
                HideWorldThermal22();
                return;
            }
            airPlumes22??=new AirPlumes22();
            airPlumes22.Step(world,hero.Pos,dt,clock,shoal18?3:island16?2:melaka13?1:0,
                Max(sun,hotAir22*.82f),shelter,water,mist,Max(rain,weather.rain),weather.sky==3,
                cool,heat,zoom,examining!=0);
        }
        void HideWorldThermal22()=>airPlumes22?.Hide();
        void DisposeWorldThermal22(){airPlumes22?.Dispose();airPlumes22=null;}

        // A single transparent batch. Effects are attached to surfaces in world
        // coordinates. Nothing here participates in physics or the weapon RNG.
        sealed class AirPlumes22
        {
            const int Width=11;
            const float Cell=3.1f,Turn=2*PI;
            readonly Mesh mesh;
            readonly MeshRenderer renderer;
            readonly Material material;
            readonly Texture2D noise;
            readonly List<Vector3> vertices=new List<Vector3>(4608);
            readonly List<Vector4> uv=new List<Vector4>(4608);
            readonly List<Color32> colors=new List<Color32>(4608);
            readonly List<int> indices=new List<int>(6912);
            readonly Ground[] cells=new Ground[Width*Width];
            readonly Splash[] splashes=new Splash[8];
            struct Ground{internal Vector3 at;internal float seed;internal int x,z;internal bool valid,known;}
            struct Splash{internal Vector3 at;internal float start,power,seed;internal bool active;}
            Vector3 eye,right,up,forward,feet,lastSplash;
            int map=-1,refresh,ring;
            float now,elapsed,wetAge=30,stepTimer,visibility,groundWarmth,rainSteam;
            bool wading,wasRaining;
            static readonly Vector3 Y=Vector3.up;
            static readonly Color steam=new Color(.95f,.953f,.90f),spray=new Color(.789f,.951f,1),
                ice=new Color(.569f,.969f,1),glint=new Color(1,.915f,.647f);

            internal AirPlumes22()
            {
                mesh=new Mesh{name="Sun shafts • condensation and spray"};
                mesh.MarkDynamic();
                noise=CloudMap();
                var go=new GameObject("Weather • ground air"){layer=2};
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                renderer=go.AddComponent<MeshRenderer>();
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
                renderer.reflectionProbeUsage=ReflectionProbeUsage.Off;
                renderer.lightProbeUsage=LightProbeUsage.Off;
                material=new Material(Resources.Load<Shader>("BreathingGround22"));
                material.SetTexture("_Cloud",noise);
                renderer.sharedMaterial=material;
                renderer.enabled=false;
            }
            internal void Dispose(){
                if(renderer)Object.Destroy(renderer.gameObject);
                if(mesh)Object.Destroy(mesh);
                if(material)Object.Destroy(material);
                if(noise)Object.Destroy(noise);
            }
            internal void Hide(){
                if(renderer)renderer.enabled=false;
                map=-1;
            }
            static float Hash(int x,int y)
            {
                unchecked{
                    uint a=(uint)x*0x86e20111u+(uint)y*0x92d68ca3u+0x16be41c9u;
                    a=(a^(a>>16))*0x7feb352du;
                    a=(a^(a>>15))*0x846ca68bu;
                    return ((a^(a>>16))&0xffffff)*(1f/16777216);
                }
            }
            static Texture2D CloudMap()
            {
                const int N=64;
                var tex=new Texture2D(N,N,TextureFormat.RGBA32,true,true){name="Vapor eddies",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
                var pixels=new Color32[N*N];
                float Noise(int x,int y,int size)
                {
                    int i=x*size/N,j=y*size/N,k=(i+1)%size,l=(j+1)%size;
                    float u=SmoothStep(0,1,x*size/(float)N-i),v=SmoothStep(0,1,y*size/(float)N-j);
                    return Lerp(Lerp(Hash(i,j),Hash(k,j),u),Lerp(Hash(i,l),Hash(k,l),u),v);
                }
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    float a=.64f*Noise(x,y,5)+.23f*Noise(x,y,11)+.13f*Noise(x,y,23);
                    float b=.68f*Noise(y,x,8)+.22f*Noise(x,y,17)+.10f*Hash(x,y);
                    pixels[y*N+x]=new Color(a,b,0,1);
                }
                tex.SetPixels32(pixels);tex.Apply(true,true);
                return tex;
            }
            static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
            void Quad(Vector3 p,Vector3 x,Vector3 y,Color col,float alpha,float seed,float style)
            {
                if(alpha<.003f)return;
                int i=vertices.Count;
                vertices.Add(p-x-y);vertices.Add(p+x-y);vertices.Add(p-x+y);vertices.Add(p+x+y);
                uv.Add(new Vector4(-1,-1,seed,style));uv.Add(new Vector4(1,-1,seed,style));
                uv.Add(new Vector4(-1,1,seed,style));uv.Add(new Vector4(1,1,seed,style));
                col.a=alpha;
                Color32 tint=col;
                colors.Add(tint);colors.Add(tint);colors.Add(tint);colors.Add(tint);
                indices.Add(i);indices.Add(i+1);indices.Add(i+2);
                indices.Add(i+1);indices.Add(i+3);indices.Add(i+2);
            }
            void Puff(Vector3 p,float w,float h,Color tint,float strength,float seed,int style=0){
                float z=Vector3.Dot(p-eye,forward);
                if(z<.2f)return;
                float fade=Ease(.24f,style==0?1.54f:.58f,z);
                Quad(p,w*right,h*up,tint,fade*strength*visibility,seed,style);
            }
            bool Near(Vector3 p,float d,float margin){
                var delta=p-eye;
                float z=Vector3.Dot(delta,forward);
                return delta.sqrMagnitude<d*d&&z> -margin&&Abs(Vector3.Dot(delta,right))<z*1.53f+margin;
            }
            void Probe(ref Ground g,int x,int z)
            {
                g.known=true;g.valid=false;g.x=x;g.z=z;g.seed=Hash(x,z);
                Vector3 start=new Vector3(Cell*(x+.77f*(Hash(z,x+71)-.5f)),28,Cell*(z+.77f*(Hash(x+3,z)-.5f)));
                if(!Physics.Raycast(start,Vector3.down,out var hit,29,Arena,QueryTriggerInteraction.Ignore)||hit.normal.y<.86f)return;
                var pos=hit.point;
                // Reject moving boats, tides, tree crowns, steep slopes and
                // furnishings. Only persistent, level surfaces should steam.
                if(map==2){
                    if(Abs(pos.y-14)>.16f&&Abs(pos.y)>.15f)return;
                    if(pos.y<1&&!IslandRoute16.SafePad(pos))return;
                }else if(Abs(pos.y)>.14f && (map!=3||Abs(pos.y-5)>.14f))return;
                if(map==1&&Abs(pos.z)<5.2f)return;
                if(Climate.Inside(pos))return;
                Vector3 towardSun=RenderSettings.sun?-RenderSettings.sun.transform.forward:Y;
                if(Physics.Raycast(pos+Y*.16f,towardSun,39,Arena,QueryTriggerInteraction.Ignore))return;
                g.at=pos;g.valid=true;
            }
            void Street(float hot,float rainy)
            {
                int cx=RoundToInt(feet.x/Cell),cz=RoundToInt(feet.z/Cell);
                int revisit=refresh++%cells.Length;
                for(int z=cz-Width/2;z<=cz+Width/2;z++)
                for(int x=cx-Width/2;x<=cx+Width/2;x++){
                    int n=((z+110)%Width)*Width+(x+110)%Width;
                    ref Ground g=ref cells[n];
                    if(!g.known||g.x!=x||g.z!=z||n==revisit)Probe(ref g,x,z);
                    if(!g.valid||!Near(g.at,17,2))continue;
                    var origin=g.at;
                    float weight=Ease(16,11,(origin-feet).magnitude);
                    float seed=g.seed;
                    if(hot>.02f){
                        float h=Repeat(elapsed*(.31f+.19f*seed)+seed,1);
                        Vector3 flow=origin+new Vector3(.24f*h+.14f*Sin(4*h+9*seed),.18f+.52f*h,.21f*h);
                        Puff(flow,1.17f+.67f*seed,.27f+.38f*h,glint,.118f*Sin(PI*h)*hot*weight,seed);
                        for(int j=0;j<2;j++){
                            float u=Repeat(.22f*elapsed+seed+j*.52f,1);
                            var speck=origin+new Vector3(.53f*Sin(12*seed+u*5+j),.14f+1.75f*u,.48f*Cos(seed*11+u*7));
                            float size=Max(.008f,Vector3.Dot(speck-eye,forward)*.0022f);
                            Puff(speck,size,size*1.47f,glint,.69f*weight*hot*Sin(u*PI),seed,1);
                        }
                    }
                    if(rainy>.02f){
                        for(int k=0;k<3;k++){
                            float age=Repeat(wetAge*(.49f+.17f*seed)+seed+k*.321f,1);
                            float a=5*seed+2.1f*k+.8f*age;
                            var p=origin+new Vector3(.54f*Sin(a)+age*.4f,.071f+age*(.91f+.56f*seed),.51f*Cos(a)+.1f*age);
                            Puff(p,.34f+.73f*age,.28f+.84f*age,steam,
                                .445f*weight*rainy*Sin(PI*age),seed+k*1.37f);
                        }
                    }
                }
            }
            // An air curtain follows each storefront's lintel. Its plumes fall
            // along the door plane and spread outdoors across the threshold.
            void Draft(Vector3 top,Vector3 outwards,float width,float strength)
            {
                if(!Near(top,16,2.5f))return;
                Vector3 across=Vector3.Cross(Y,outwards);
                float opacity=strength*Ease(16,8,(eye-top).magnitude);
                var lip=top-Y*.025f;
                // Thin recessed cyan louvre with a silver leading edge.
                Quad(lip,across*width,outwards*.112f,new Color(.055f,.19f,.246f),.95f,0,4);
                Quad(lip-Y*.012f,across*width*.95f,outwards*.042f,ice,.87f,0,4);
                Quad(lip+outwards*.113f+Y*.015f,across*width,Y*.028f,new Color(.74f,.83f,.86f),1,0,4);
                for(int k=0;k<13;k++){
                    float seed=Hash(k+761,RoundToInt(top.x));
                    float u=Repeat(seed+elapsed*(.49f+.14f*seed),1);
                    float x=(k/6f-1)*width;
                    var point=lip+across*(x+.071f*Sin(8*seed+6*u))+outwards*(.11f*u+.39f*u*u);
                    point.y-=.039f+u*(1.18f+.97f*seed);
                    Puff(point,.16f+.42f*u,.26f+.71f*u,ice,opacity*.176f*Sin(u*PI),seed);
                    if(k%2==0)Puff(point,.015f,.073f,ice,opacity*.425f*Sin(PI*u),seed,3);
                }
            }
            void Thresholds(float intensity)
            {
                if(map==0){
                    Draft(new Vector3(0,2.796f,0),Vector3.back,1.77f,intensity);
                    Draft(new Vector3(0,2.796f,13),Vector3.forward,1.77f,intensity);
                }else if(map==1){
                    for(int side=-1;side<=1;side+=2){
                        Draft(new Vector3(8.7f*side,2.854f,-21.91f),Vector3.back,1.12f,intensity);
                        Draft(new Vector3(8.7f*side,2.854f,-10.09f),Vector3.forward,1.12f,intensity);
                    }
                }else if(map==3){
                    for(int side=-1;side<=1;side+=2)
                        for(int j=-3;j<=3;j+=2)
                            Draft(new Vector3(-48+side*5.32f,3.052f,j>0?j*10+1:j*10-1),
                                Vector3.left*side,1.32f,intensity);
                }
            }

            void Falls(float strength)
            {
                if((feet-new Vector3(0,0,29)).sqrMagnitude>24*24)return;
                // The existing waterfall spray occupies z=32..36. The cooler
                // mist here rolls downriver and dissipates above the pool.
                for(int j=0;j<31;j++){
                    float seed=Hash(j,309);
                    float u=Repeat(seed+elapsed*(.159f+.113f*seed),1);
                    var v=new Vector3((j/30f-.5f)*9+.56f*Sin(6*u+9*seed),.18f+u*(.66f+seed),33.8f-u*9);
                    Puff(v,1.07f+u*.44f,.45f+.68f*u,spray,Sin(PI*u)*(.218f+.11f*strength),seed);
                    for(int k=0;k<2;k++){
                        float age=Repeat(seed*22+elapsed*.82f+k*.55f,1);
                        var point=v+new Vector3(.37f*Cos(10*seed+k),age*.82f,-.81f*age);
                        Puff(point,.018f,.027f,spray,.62f*Sin(age*PI),seed,1);
                    }
                }
            }

            void Wade(float dt,float water,float mist,float heat,float cool)
            {
                float surface=map==3?Semporna18.Level:.018f;
                bool inWater=map==3?Semporna18.Submerged(feet):IslandRoute16.MistPool(feet)&&feet.y<.21f;
                stepTimer-=dt;
                // Every ring and ballistic droplet stays at the footfall as
                // the character moves on. Follow the tide's height only.
                if(inWater&&(!wading||stepTimer<0&&(feet-lastSplash).sqrMagnitude>.44f)){
                    float power=wading?.47f:1;
                    splashes[ring]=new Splash{at=feet,start=elapsed,power=power,seed=Hash(ring,4),active=true};
                    ring=(ring+1)%splashes.Length;
                    stepTimer=.265f;lastSplash=feet;
                }
                wading=inWater;
                for(int i=0;i<splashes.Length;i++){
                    ref Splash s=ref splashes[i];
                    if(!s.active)continue;
                    float age=elapsed-s.start;
                    if(age>1.72f){s.active=false;continue;}
                    var p=s.at;p.y=surface+.061f;
                    float r=.25f+1.22f*age;
                    float a=s.power*Ease(1.38f,.085f,age);
                    Quad(p,Vector3.right*r,Vector3.forward*r,spray,.78f*a*visibility,s.seed,2);
                    if(age>.26f)Quad(p,Vector3.right*(r-.37f),Vector3.forward*(r-.37f),ice,.46f*a*visibility,s.seed,2);
                    float u=age/1.72f;
                    for(int j=0;j<18;j++){
                        float seed=Hash(j,i);
                        float theta=Turn*(s.seed+j/18f);
                        var dir=new Vector3(Cos(theta),0,Sin(theta));
                        float v=(2.73f+1.92f*seed)*Sqrt(s.power);
                        float y=age*(v-4.905f*age);
                        if(y>0){
                            var drop=p+dir*(.205f+age*(.62f+seed))+Y*y;
                            float size=.024f+.026f*seed;
                            Puff(drop,size,size*(1.21f+.32f*Abs(v-9.81f*age)),spray,.96f,seed,1);
                            Puff(drop+Y*size*.37f,size*.48f,size*.61f,Color.white,.91f,seed,1);
                        }
                        if(j%3!=0)continue;
                        var vapor=p+dir*(.416f+.69f*u)+Y*u*(1.13f+1.06f*seed);
                        float body=.37f+.31f*Ease(40,86,heat)+.14f*cool+.11f*Max(water,mist);
                        Puff(vapor,.325f+.65f*u,.325f+.84f*u,spray,body*s.power*Sin(PI*u),seed);
                    }
                }
            }

            internal void Step(Camera view,Vector3 pos,float dt,float time,int level,float sun,float shelter,
                float water,float mist,float rain,bool raining,float cool,float heat,float aim,bool inspecting)
            {
                if(map!=level||time<now){
                    map=level;elapsed=0;wetAge=30;stepTimer=0;wading=wasRaining=false;
                    groundWarmth=raining?.63f:sun;
                    refresh=ring=0;
                    System.Array.Clear(cells,0,cells.Length);
                    System.Array.Clear(splashes,0,splashes.Length);
                }
                eye=view.transform.position;forward=view.transform.forward;
                right=view.transform.right;up=view.transform.up;
                now=time;elapsed+=dt;feet=pos;
                visibility=inspecting?.26f:Lerp(1,.24f,Clamp01(aim));
                vertices.Clear();uv.Clear();colors.Clear();indices.Clear();
                // Store a short history of the sun on the pavement. Re-entering
                // shelter during a shower must never restart the evaporation.
                if(raining&&!wasRaining){wetAge=0;rainSteam=Ease(0,.46f,groundWarmth);}
                wasRaining=raining;wetAge+=dt;
                groundWarmth=Lerp(groundWarmth,raining?0:sun,1-Exp(-dt*(raining?.22f:.11f)));
                float firstRain=rain*rainSteam*Ease(8.5f,1.6f,wetAge);
                if(sun>.02f||firstRain>.02f)Street(sun,firstRain);
                Thresholds(.72f+.34f*shelter);
                if(map==2)Falls(mist);
                if(map==2||map==3)Wade(dt,water,mist,heat,cool);
                renderer.enabled=vertices.Count>0;
                if(!renderer.enabled)return;
                mesh.Clear();
                mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0,true);
                material.SetFloat("_Flow",elapsed);
            }
        }
    }
}
