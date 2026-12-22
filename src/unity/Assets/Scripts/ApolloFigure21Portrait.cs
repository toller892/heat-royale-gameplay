using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal sealed partial class ApolloFigure21
    {
        sealed partial class Sculpt
        {
            // Herm-like portrait modelled in horizontal sections. The relief
            // field cuts the sockets and sculpts brow, nose, jaw and cheekbones
            // into the surface itself to retain a credible three-quarter view.
            static float G(float a,float b)=>Exp(-(a*a+b*b));
            static float Relief(float x,float y){
                x=Abs(x);
                float bridge=.81f*G(x/.42f,(y-4.81f)/1.69f);
                float nose=1.07f*G(x/.56f,(y-3.95f)/.48f)+.48f*G((x-.55f)/.38f,(y-3.76f)/.27f);
                float lip=.31f*G(x/1.37f,(y-2.54f)/.49f);
                float brow=.37f*G((x-1.57f)/1.52f,(y-6.42f-.20f*x)/.63f);
                float socket=-.49f*G((x-1.68f)/1.05f,(y-5.89f-.08f*x)/.52f);
                float cheek=.31f*G((x-2.45f)/1.05f,(y-4.88f)/.88f);
                return bridge+nose+lip+brow+socket+cheek;
            }
            struct Profile
            {
                internal float h,x,f,b;
                internal Profile(float y,float width,float front,float back){h=y;x=width;f=front;b=back;}
            }
            static readonly Profile[] jaw={
                new Profile(.06f,.38f,3.94f,3.41f),new Profile(.25f,1.22f,4.38f,1.3f),
                new Profile(.68f,1.89f,4.6f,-.76f),new Profile(1.2f,2.61f,4.64f,-1.78f),
                new Profile(1.85f,3.26f,4.5f,-2.38f),new Profile(2.85f,3.63f,4.56f,-3.58f),
                new Profile(4.42f,4.02f,4.58f,-4.68f),new Profile(5.2f,4.13f,4.54f,-4.91f),
                new Profile(6.14f,4.06f,4.61f,-5.04f),new Profile(7.85f,4.19f,4.56f,-4.8f),
                new Profile(8.85f,4.12f,4.21f,-4.43f),new Profile(10.25f,3.56f,3.46f,-3.93f),
                new Profile(11.11f,2.64f,2.58f,-2.69f),new Profile(11.95f,.07f,.08f,-.08f)};
            static Profile Section(float y){
                int i=1;
                while(i<jaw.Length-1&&y>jaw[i].h)i++;
                var a=jaw[i-1];var b=jaw[i];
                float u=InverseLerp(a.h,b.h,y);
                return new Profile(y,Lerp(a.x,b.x,u),Lerp(a.f,b.f,u),Lerp(a.b,b.b,u));
            }
            static Vector3 Skull(float a,float y){
                var r=Section(y);
                float x=Sin(a)*r.x,f=Cos(a),m=(r.f+r.b)*.5f;
                float z=m+(r.f-m)*(f>0?Pow(f,.73f):f)+Max(0,f)*Relief(x,y);
                return V(x,y,z);
            }
            static Vector3 FaceAt(float x,float y,float extra=.07f){
                return Skull(Asin(Clamp(x/Section(y).x,-1,1)),y)+Vector3.forward*extra;
            }
            internal void Face()
            {
                joint=Head;
                for(int j=0;j<=58;j++){
                    float y=Lerp(.06f,11.95f,j/58f);
                    int start=p.Count;
                    for(int i=0;i<96;i++){
                        float a=i*Tau/96;
                        Vector3 normal=Vector3.Cross(Skull(a+.027f,y)-Skull(a-.027f,y),
                              Skull(a,y+.12f)-Skull(a,y-.12f));
                        Point(Skull(a,y),normal,Skin);
                    }
                    if(j!=0)Strip(start,96);
                }
                for(int s=-1;s<=1;s+=2){
                    Vector3 F(float x,float y,float extrude=.075f)=>FaceAt(s*x,y,extrude);
                    Ball(Skin,V(s*4,5.1f,.21f),V(.67f,1.24f,.67f),-s*17);
                    Ball(Shadow,V(s*4.22f,5.2f,.76f),V(.32f,.69f,.18f),-s*17);
                    Ball(Gold,V(s*4.25f,4.19f,1.06f),V(.29f,.38f,.21f));
                    // Almond sockets, a sharp ochre brow and shining eyes.
                    Tube(Dark,.022f,.018f,.39f,9,F(.58f,5.79f),F(1.24f,5.95f),F(1.9f,6.06f),F(2.61f,6.08f),F(2.97f,6.05f));
                    Tube(Core,.04f,.012f,.205f,8,F(.74f,5.81f,.31f),F(1.35f,5.92f,.38f),F(1.8f,5.98f,.39f),F(2.29f,6.04f,.34f),F(2.78f,6.08f,.15f));
                    Tube(Dark,.105f,.01f,.14f,7,F(.56f,6.31f),F(1.26f,6.59f),F(2.12f,6.93f),F(2.8f,6.94f),F(3.47f,6.51f));
                    Tube(Amber,.04f,.012f,.07f,5,F(2.65f,5.69f),F(2.88f,5.54f),F(3.17f,5.54f),F(3.56f,5.93f));
                    Tube(Shadow,.045f,.02f,.07f,6,F(.35f,3.61f),F(.62f,3.67f),F(.82f,3.65f));
                    Tube(Rose,.143f,.023f,.064f,6,F(0,2.58f),F(.32f,2.68f),F(.77f,2.58f),F(1.45f,2.42f));
                    Tube(Rose,.183f,.023f,.041f,6,F(0,2.19f),F(.51f,2.22f),F(1.1f,2.37f),F(1.38f,2.37f));
                    Tube(Dark,.08f,.012f,.025f,6,F(0,2.42f,.22f),F(.47f,2.46f,.19f),F(.85f,2.46f,.16f),F(1.47f,2.38f,.10f));
                }
                HairAndCrown();
            }
            void Curl(int baseColor,float thickness,params Vector3[] path){
                Tube(baseColor,thickness*.75f,.045f,thickness*.6f,10,path);
                for(int i=0;i<path.Length;i++)
                {
                    float t=i/(float)(path.Length-1);
                    path[i]+=Vector3.forward*thickness*(.7f*(1-t)+.63f*Sin(PI*t));
                }
                Tube(baseColor==Hair?Copper:Harvest,.08f,.01f,thickness*.135f,6,path);
            }
            void HairAndCrown(){
                Ball(Hair,V(0,8.25f,-1.08f),V(5.05f,4.62f,4.7f),0,22,14);
                for(int s=-1;s<=1;s+=2){
                    Vector3 H(float x,float y,float z)=>V(x*s,y,z);
                    for(int i=0;i<9;i++){
                        float x=4.04f+.55f*Sin(i*1.43f),a=i*.52f;
                        float z=1.88f-i*.79f;
                        float y=2.21f+1.37f*Cos(a*2.1f);
                        Curl(i%2==0?Hair:Copper,1.1f,H(x-.57f,9,z-.55f),H(x+.35f,6.8f,z),
                            H(x+1.05f,5.81f,z),H(x+.17f,4.19f,z),H(x+.27f,y,z+.58f),
                            H(x+1.07f,y-.31f,z+.93f),H(x+1.85f,y+.22f,z+.77f));
                    }
                    for(int i=0;i<6;i++){
                        float k=i*.68f,y=11.84f-k*.37f;
                        Curl(i%2==0?Copper:Hair,1.04f,H(k*.8f,y-1.54f,2.1f-i*.81f),H(k+.84f,y+.04f,3.54f-i*.93f),
                           H(k+1.89f,y-.61f,3.96f-i*.89f),H(k+2.47f,y-1.78f,4.09f-i*.85f),
                           H(k+3.22f,y-2.59f,3.93f-i*.82f),H(k+3.85f,y-2.23f,3.59f-i*.84f));
                    }
                    Curl(Copper,.98f,H(.5f,11.32f,3.55f),H(2.27f,11.63f,4.2f),H(3.63f,10.46f,4.38f),
                         H(4.32f,8.6f,3.48f),H(4.5f,7.14f,2.42f),H(3.91f,6.52f,2.39f));
                    Curl(Hair,.72f,H(.31f,11.67f,3.48f),H(1.45f,10.7f,4.7f),H(2.93f,10.1f,4.6f),H(3.12f,9.25f,4.27f),H(2.54f,8.64f,4.42f));
                    Line(Amber,.31f,.39f,H(0,7.66f,4.69f),H(2.26f,8.29f,4.46f),H(4.53f,9.06f,3.45f),H(5.15f,9.95f,1.31f));
                    Line(Sunlit,.11f,.095f,H(0,7.68f,4.98f),H(2.26f,8.29f,4.76f),H(4.53f,9.06f,3.73f),H(5.33f,9.95f,1.51f));
                    for(int k=0;k<7;k++){
                        Vector3 a=H(.43f+.76f*k,7.84f+.31f*k,5.13f-.062f*k*k);
                        Petal(a,a+H(.46f+.22f*k,2.4f+.18f*k,-.5f),V(0,0,.46f),.49f,k%2==0?Sunlit:Gold,Amber);
                        if(k>=2)Petal(a,a+H(2.23f,.01f+.19f*k,-.16f),V(0,0,.46f),.37f,Gold,Amber);
                    }
                }
                Curl(Harvest,.94f,V(-.08f,9.98f,4.32f),V(-1.02f,11.55f,4.78f),V(-.54f,12.77f,4.45f),V(1.45f,12.88f,4),V(2.32f,12,3.56f));
                Petal(V(0,7.11f,5.25f),V(0,11.48f,5.48f),V(0,0,.59f),.98f,Sunlit,Gold);
                Petal(V(0,7.62f,5.88f),V(0,9.95f,5.93f),V(0,0,.36f),.47f,Flame,Red);
            }
        }
    }
}
