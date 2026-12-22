using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal sealed partial class ApolloFigure21
    {
        sealed partial class Sculpt
        {
            void Motif(Vector3 pos,float r,int rays)
            {
                Ball(Indigo,pos,V(r,r,.21f*r));
                Loop(Amber,pos+V(0,0,r*.09f),r,.16f*r,30);
                Loop(Sunlit,pos+V(0,0,r*.195f),r,.052f*r,30);
                pos+=V(0,0,r*.22f);
                for(int j=0;j<rays;j++){
                    var a=At(j*Tau/rays);
                    Petal(pos+a*r*.33f,pos+a*r*(j%2==0?.91f:.71f),V(0,0,r*.13f),.125f*r,Gold,Sunlit);
                }
                Ball(Flame,pos,V(.42f,.42f,.24f)*r);
                Ball(Core,pos+V(0,0,.18f*r),V(.29f,.29f,.13f)*r);
            }
            internal void Bust()
            {
                joint=Body;
                // Tapered gilded cuirass and exposed marble upper chest.
                var sections=new[]{V(5.4f,-4,3),V(7.16f,1,4.1f),V(7.27f,5,4.7f),V(8.4f,10,5.01f),
                    V(10,14,5.91f),V(10.63f,17,6.13f),V(10.28f,20.5f,5.38f),
                    V(9.42f,22,4.83f),V(7.04f,23.6f,4.28f),V(4.12f,25,3.35f),V(3.4f,26,3.01f),
                    V(3.12f,29,3.08f),V(3.54f,31,3.27f)};
                for(int i=0;i<sections.Length;i++){
                    var r=sections[i];
                    var d=sections[Min(i+1,sections.Length-1)]-sections[Max(i-1,0)];
                    int start=p.Count;
                    for(int j=0;j<40;j++){
                        float a=Tau*j/40;
                        var v=V(r.x*Sin(a),r.y,r.z*Cos(a));
                        var norm=V(Sin(a),-(d.x*Sin(a)*Sin(a)+d.z*Cos(a)*Cos(a))/d.y,Cos(a));
                        Point(v,norm,r.y>=17?Skin:Gold);
                    }
                    if(i>0)Strip(start,40);
                }
                for(int s=-1;s<=1;s+=2){
                    Vector3 F(float x,float y,float z)=>V(s*x,y,z);
                    Ball(Skin,F(4.61f,18.48f,3.76f),V(5.37f,3.76f,2.23f),s*-4);
                    Tube(Skin,.1f,.09f,.64f,9,F(.8f,22,4.81f),F(2.88f,22.71f,4.19f),F(6.24f,22.91f,3.32f),F(9.8f,21,2.6f));
                    Line(Shadow,.068f,.04f,F(.05f,22.13f,4.94f),F(2.6f,21.75f,4.72f),F(6.8f,22.17f,3.51f));
                    Tube(Skin,.09f,.58f,.08f,7,F(.84f,23,4.41f),F(2.12f,25.92f,2.45f),F(2.76f,29,1.51f));
                    Line(Indigo,.58f,.29f,F(0,20.05f,6.21f),F(3.46f,21.43f,5.42f),F(6.43f,23.5f,3.58f),F(7,24.27f,1));
                    Line(Gold,.34f,.25f,F(0,20.05f,6.68f),F(3.46f,21.43f,5.84f),F(6.43f,23.5f,3.78f),F(7,24.49f,1));
                    for(int k=0;k<5;k++)
                        Petal(F(.12f,9.88f-k*1.85f,5.32f),F(7.9f-.18f*k,13.2f-k*2.1f,3.2f),V(0,0,1.04f),1.22f,Amber,Gold);
                }
                // Pleats follow the path over the left shoulder to the right hip.
                Vector3 Fold(float u,float k)
                {
                    float s=Sin(PI*u);
                    return V(Lerp(-8+1.77f*k,8.8f,.6f*u+.4f*u*u),Lerp(24.7f-.57f*k,3.37f+1.89f*k,u)-s*(3.72f-.32f*k),
                              Lerp(.53f,1.83f,u)+s*(6.56f-.32f*k));
                }
                for(int j=0;j<6;j++){
                    var a=new Vector3[19];
                    for(int i=0;i<a.Length;i++)a[i]=Fold(i/18f,j);
                    Tube(j%2==0?Cloth:Silk,1.23f,.91f,.78f,10,a);
                }
                Tube(Gold,.74f,.38f,.32f,9,V(-5.36f,24.18f,3.4f),V(-1.4f,19,6.9f),V(4,15.5f,6.83f),V(9.9f,13.27f,2.39f));
                // A separate, deep-red fighting cloak flares across the sky.
                joint=Mantle;
                for(int s=-1;s<=1;s+=2){
                    Vector3 Cloak(float u,float v){
                        float x=(7+u*(13+17*v)+v*.81f)*s;
                        var wave=Sin(8*u+4*v+s);
                        return V(x,22.9f-v*13+5*Sin(u*6+s)-u*14+v*3.55f*wave,
                                 -1.1f-u*(12+v*7)+2.3f*Sin(v*17+u*7));
                    }
                    for(int j=0;j<=24;j++){
                        int k=p.Count;
                        float v=j/24f;
                        for(int i=0;i<=32;i++){
                            float u=i/32f;
                            var normal=s*Vector3.Cross(Cloak(u,v+.01f)-Cloak(u,v),Cloak(u+.01f,v)-Cloak(u,v));
                            int hue=j==1||j==23?Gold:j%8<4?Garnet:Red;
                            Point(Cloak(u,v),normal,hue,u);
                            if(i>0&&j>0)Link(k+i-1,k+i,k+i-33,k+i-34);
                        }
                    }
                }
                joint=Body;
                Ball(Garnet,V(-8.45f,22,1),V(5.08f,3.52f,4.65f),-9);
                for(int i=0;i<4;i++){
                    float h=i*.73f;
                    Tube(i==0?Gold:i==3?Garnet:Red,.49f,.69f,.37f,9,
                         V(-6.5f,23.64f-h,4.8f),V(-8.47f,24.6f-h*1.38f,5.21f),V(-11.45f,23.64f-h*1.22f,4.27f),V(-13.54f,21.4f-h*.87f,1.33f),V(-11.55f,20-h,-2));
                }
                Motif(V(-6.82f,21.77f,6.3f),2.61f,14);
                Motif(V(0,20.67f,6.72f),1.3f,10);
            }

            internal void Limbs()
            {
                for(int side=0;side<=1;side++){
                    joint=side==0?Arm:LeftArm;
                    Ball(Skin,V(0,.56f),V(3.62f,3.63f,3.36f),0,18,13);
                    Ball(Skin,V(0,5.42f),V(2.57f,5.9f,2.49f),0,16,12);
                    Ball(Skin,V(.2f,5.8f,1.4f),V(1.8f,4.05f,1.57f));
                    Ball(Skin,V(0,10.93f),V(2.13f,2.24f,2.06f));
                    for(int j=0;j<3;j++){
                        float y=2.84f+j*.64f;
                        Band(j==1?Indigo:Gold,y,y+.6f,3.31f-.13f*j,3.25f-.13f*j);
                    }
                    joint=side==0?Fore:LeftFore;
                    Ball(Skin,V(0,3.6f),V(2.39f,5.3f,2.27f));
                    Band(Skin,2.6f,9.75f,2.31f,1.5f);
                    Band(Indigo,2.25f,9.5f,2.69f,1.95f);
                    for(int j=0;j<2;j++){
                        float k=j*6.1f,r=2.94f-.71f*j;
                        Band(Amber,2.09f+k,2.68f+k,r-.25f,r);
                        Band(Sunlit,2.68f+k,2.88f+k,r,r);
                        Band(Gold,2.88f+k,3.59f+k,r,r-.28f);
                    }
                    for(int j=0;j<9;j++){
                        Vector3 radial=V(Sin(j*Tau/9),0,Cos(j*Tau/9));
                        var wing=Vector3.Cross(radial,Vector3.up)*.73f;
                        var a=V(0,3.31f)+radial*2.61f;
                        var b=V(0,8.86f)+radial*2.06f;
                        Vector3 c=V(0,5.4f)+radial*2.52f;
                        Facet(a,c+wing,b,Gold);Facet(a,b,c-wing,Amber);
                    }
                }
                joint=Grip;
                // Finger arcs wrap in front of, and around, the actual shaft.
                Ball(Skin,V(-.84f,.05f,-.16f),V(1.55f,2.35f,1.71f));
                for(int j=0;j<4;j++){
                    float y=1.54f-j*.95f;
                    Tube(Skin,.55f,.39f,.08f,9,V(-1.17f,y,.51f),V(.31f,y,1.23f),V(1.23f,y-.13f,.81f),V(1.25f,y-.21f,-.18f),V(.83f,y-.18f,-.89f));
                }
                Tube(Skin,.81f,.44f,.07f,10,V(-.57f,1.87f,-.66f),V(-.44f,2.44f,.53f),V(.22f,1.86f,1.56f),V(.85f,1.17f,1.48f));
                joint=Palm;
                Ball(Skin,V(-1.48f,0,.37f),V(2.74f,1.28f,2.07f),9);
                for(int j=0;j<4;j++){
                    float z=1.81f-j*.98f;
                    float k=1-Abs(j-1)*.12f;
                    Tube(Skin,.54f,.33f,.05f,8,V(-3,.45f,z),V(-4.74f*k,.07f,z+.15f),
                        V(-6.24f*k,.42f,z+.25f),V(-6.78f*k,1.12f,z+.42f));
                    Ball(Skin,V(-6.78f*k,1.12f,z+.42f),V(.36f,.38f,.34f));
                }
                Tube(Skin,.79f,.47f,.035f,9,V(-.92f,0,1.42f),V(-1.79f,.69f,2.39f),V(-2.56f,1.62f,2.72f),V(-3.56f,2.08f,2.56f));
            }
        }
    }
}
