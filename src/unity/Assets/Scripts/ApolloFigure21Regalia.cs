using UnityEngine;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    internal sealed partial class ApolloFigure21
    {
        sealed partial class Sculpt
        {
            internal void Sceptre()
            {
                joint=Grip;
                Band(Indigo,-12,11.5f,.51f,.77f);
                for(int q=0;q<4;q++){
                    float a=Tau*q/4;
                    Vector3 d=V(Sin(a),0,Cos(a));
                    Line(Gold,.14f,.21f,V(0,-11.8f)+d*.46f,V(0,11)+d*.73f);
                }
                foreach(float u in new[]{-11.5f,-6.4f,-2.92f,2.88f,7.57f,9.46f}){
                    Band(Amber,u-.64f,u,.64f,1.21f);
                    Band(Sunlit,u,u+.18f,1.21f,1.21f);
                    Band(Gold,u+.18f,u+.73f,1.21f,.76f);
                }
                Band(Amber,-15,-11.47f,.02f,.98f);
                Vector3 orb=V(0,14.7f);
                for(int s=-1;s<=1;s+=2){
                    Tube(Gold,.39f,.013f,.69f,10,V(0,8.21f,0),V(s*2.67f,10.78f),V(s*4.12f,13.36f),V(s*3.98f,16.35f),V(s*2.88f,18.61f),V(s*1.36f,20.2f));
                    Line(Sunlit,.26f,.07f,V(0,8.21f,.85f),V(s*2.67f,10.78f,1.04f),V(s*4.12f,13.36f,1.04f),V(s*3.98f,16.35f,.96f),V(s*2.88f,18.61f,.55f),V(s*1.36f,20.2f));
                }
                Loop(Flame,orb,3.12f,.18f);
                Loop(Sunlit,orb,3.42f,.11f);
                Loop(Gold,orb,5.11f,.09f);
                for(int j=0;j<16;j++){
                    Vector3 a=At(j*Tau/16);
                    Petal(orb+a*4.34f,orb+a*(j==4?8.9f:j%4==0?7.5f:j%2==0?6.43f:5.46f),V(0,0,.43f),.49f,Gold,Sunlit);
                }
                Ball(Flame,orb,Vector3.one*2.19f);
                Ball(Core,orb+V(0,0,.8f),Vector3.one*1.79f);
                Petal(orb+V(0,-3.95f,2.75f),orb+V(0,5.11f,2.75f),V(0,0,.44f),.73f,Core,Core);
            }
            internal void Corona()
            {
                joint=Sun;
                var m=Vector3.zero;
                Loop(Sunlit,m,8.26f,.18f,72);
                Loop(Gold,m,9.01f,.12f,72);
                Loop(Amber,m,9.45f,.15f,72);
                Loop(Sunlit,m,12.24f,.13f,80);
                for(int j=0;j<48;j++){
                    var d=At(j*Tau/48);
                    float r=j%4==0?16.2f:j%2==0?13.78f:11.64f;
                    Petal(d*9.22f,d*r,V(0,0,.38f),j%2==0?.62f:.29f,j%2==0?Sunlit:Gold,Amber);
                }
                joint=Outer;
                Loop(Gold,m,15.56f,.087f,96);
                for(int i=0;i<12;i++){
                    float a=i*Tau/12;
                    var d=At(a);
                    Loop(Sunlit,m,16.32f,.14f,10,a+.105f,Tau/12-.21f);
                    Petal(d*14.05f,d*18.75f,V(0,0,.48f),.68f,Core,Gold);
                    for(int j=1;j<6;j++){
                        var v=At(a+Tau*j/72);
                        Line(Sunlit,.112f,.067f,v*14.64f,v*(j==3?15.92f:15.44f));
                    }
                }
                // Rear veil contains the atmospheric bloom, orbital dust and
                // descending radiant shafts. Negative finish marks this surface.
                int first=p.Count;
                foreach(Vector3 q in new[]{V(-30,-43,-1),V(30,-43,-1),V(30,30,-1),V(-30,30,-1)}){
                    Point(q,Vector3.forward,Core,-1);
                }
                Link(first,first+1,first+2,first+3);
            }
        }
    }
}
