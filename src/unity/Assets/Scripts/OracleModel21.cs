using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public static partial class ArsenalArt
    {
        static Texture2D oracleIcon21;
        static Form OracleShape21()
        {
            const int key=int.MinValue+2;
            if(shapes.TryGetValue(key,out var shape)&&shape.mesh)return shape;
            var forge=new Forge19();
            forge.Oracle();
            if(!oracleIcon21)oracleIcon21=forge.Thumbnail(false,true);
            return shapes[key]=new Form{mesh=forge.Finish("HR-092 • Oracle Spear"),tip=new Vector3(0,.024f,1.353f),stock=true};
        }
        public static void OracleIcon21(Rect area)
        {
            if(!oracleIcon21)OracleShape21();
            GUI.DrawTexture(area,oracleIcon21,ScaleMode.StretchToFill,true);
        }

        // Animated contact signature. A winged arrow splits the laurel boughs.
        static Clip OracleSeal21()
        {
            var forge=new Forge19();
            forge.LaurelSeal21();
            var clip=new Clip{nodes=15,frames=81,span=2.3f,mesh=forge.Finish("HR-092 • Laurel",true)};
            clip.palette=new Vector4[clip.nodes*clip.frames*3];
            for(int i=0;i<clip.frames;i++)
            {
                float t=i/80f;
                for(int j=0;j<clip.nodes;j++)
                {
                    float rise=SmoothStep(0,1,InverseLerp(0,.36f,t));
                    int s=(j&1)==0?1:-1,k=(j-1)/2;
                    float angle=j==0?0:s*(17+23*k)*(1.18f-.18f*rise);
                    float scale=SmoothStep(0,1,InverseLerp(.03f*k,.26f+.03f*k,t))*SmoothStep(0,1,InverseLerp(1,.68f,t));
                    var stem=Quaternion.Euler(0,0,angle);
                    var origin=j==0?Vector3.up*((rise-1)*.53f+.019f*Sin(t*PI)):stem*Vector3.down*(.66f+.08f*rise);
                    var rot=j==0?Quaternion.identity:Quaternion.Euler(0,0,angle-s*(112f-36f*rise));
                    var m=Matrix4x4.TRS(origin,rot,Vector3.one*Max(.0001f,scale));
                    for(int row=0;row<3;row++)clip.palette[(i*clip.nodes+j)*3+row]=m.GetRow(row);
                }
            }
            return clip;
        }
        sealed partial class Forge19
        {
            const int Cobalt=0x103D85, Enamel21=0x0057B3, Glaze21=0x00BEE4,
                Crystal21=0x79E7FF, Linen21=0xFFF9E6, Pearl21=0xB6D9FF, Bronze21=0xBA5B12;
            public void Oracle()
            {
                // Continuous fluted shaft, a counterweight of cut blue glass and
                // an ivory flared stock. Z is the long axis, positive at the tip.
                void S(int c,float a,float b,float r,float w)=>Collar(c,a,b,r,w,.024f,.024f,20);
                Collar(Gold,-.455f,-.407f,0,.077f,-.043f,-.028f);
                Collar(Ink,-.407f,-.398f,.077f,.086f,-.028f,-.021f);
                Collar(Gold,-.398f,-.368f,.086f,.094f,-.021f,-.007f);
                Collar(Sun,-.368f,-.361f,.094f,.092f,-.007f,-.005f);
                Collar(Pearl21,-.361f,-.259f,.092f,.072f,-.005f,.024f);
                S(Cobalt,-.259f,-.185f,.072f,.093f);
                S(Sun,-.185f,-.17f,.093f,.108f);
                S(Gold,-.17f,-.139f,.108f,.105f);
                S(Ink,-.139f,-.129f,.105f,.094f);
                S(Linen21,-.129f,.19f,.094f,.108f);
                S(Gold,.19f,.205f,.108f,.122f);
                S(Bronze21,.205f,.224f,.122f,.099f);
                S(Sun,.224f,.254f,.099f,.096f);
                S(Ink,.254f,.269f,.096f,.081f);
                S(Cobalt,.269f,.597f,.081f,.063f);
                S(Gold,.597f,.637f,.063f,.077f);
                S(Linen21,.637f,.75f,.077f,.096f);
                S(Gold,.75f,.778f,.096f,.108f);
                S(Sun,.778f,.798f,.108f,.103f);
                S(Cobalt,.798f,.879f,.103f,.081f);
                S(Sun,.879f,.9f,.081f,.07f);
                S(Enamel21,.90f,.911f,.07f,0);
                for(int i=0;i<10;i++)
                {
                    float q=PI*i/5;
                    Vector3 P(float z,float radius,float a)=>V(Cos(a)*radius,.024f+Sin(a)*radius,z);
                    for(int j=0;j<9;j++)
                    {
                        float f=j/9f,h=(j+1)/9f;
                        Vector3 A(float u,float side)=>P(.268f+u*.328f,.082f-.017f*u,q+u*1.4f+side*.064f);
                        Quad(i%2==0?Sun:Glaze21,A(f,-1),A(h,-1),A(h,1),A(f,1),P(0,1,q+f*1.4f));
                    }
                    Quad(i%2==0?Gold:Ice,P(.654f,.086f,q),P(.785f,.113f,q-.135f),P(.84f,.106f,q),P(.785f,.113f,q+.135f),P(0,1,q));
                }
                // The leather core lies directly under the trigger seat. Fine
                // brass wires bind it in the same direction as the shaft.
                for(int i=0;i<16;i++)
                {
                    float a=i*PI/8,b=a+PI/8;
                    Vector3 H(float h,float f)=>V(Cos(h)*(.069f+.012f*Cos(f*6.28f)),-.017f-f*.289f,Sin(h)*.067f-.054f*f);
                    for(int j=0;j<14;j++)
                    {
                        float u=j/14f,v=(j+1)/14f;
                        Quad(j==1||j==13?Gold:j==12?Sun:j%2==0?Leather:Cobalt,H(a,u),H(a,v),H(b,v),H(b,u),V(Cos(a),0,Sin(a)));
                    }
                    Quad(Brass,H(a,1),H(b,1),V(0,-.306f,-.054f),V(0,-.306f,-.054f),Vector3.down);
                }
                Collar(Ink,.004f,.197f,.062f,.078f,-.072f,-.095f);
                Collar(Gold,.197f,.236f,.078f,.08f,-.095f,-.097f);
                Collar(Cobalt,.236f,.437f,.08f,.075f,-.097f,-.049f);
                Collar(Brass,.437f,.469f,.075f,.078f,-.049f,-.033f);
                Collar(Linen21,.469f,.592f,.078f,.036f,-.033f,.015f);
                for(int side=-1;side<=1;side+=2)
                {
                    // Gilt and glazed pennons. Each leaf is a bent solid with
                    // an indented vein and bright knife edge on its upper face.
                    void Leaf(int y,float start,float end,float root,float bend,float rise,float spread,float x,float flare,int body,bool swept)
                    {
                        float[] edge={-1,-.77f,-.18f,0,.12f,.68f,.89f,1};
                        float[] relief={0,.48f,.77f,1,.87f,.62f,.31f,0};
                        int[] palette={Bronze21,body,Gold,Sun,body,Linen21,Gold};
                        Vector3 Vane(float u,int k,float top)
                        {
                            float f=Sin(PI*u);
                            float arc=Pow(Max(.0001f,f),.72f)*(1.24f-.63f*u);
                            float w=spread*edge[k]*arc;
                            return V(side*(x+flare*u+.017f*f+top*.023f*relief[k]*arc),
                                .024f+y*(root+rise*u+bend*f+w),Lerp(start,end,u)+(swept?w*.57f:0));
                        }
                        for(int j=0;j<11;j++)
                        {
                            float a=j/11f,b=(j+1)/11f;
                            for(int k=0;k<7;k++)
                            {
                                Quad(palette[k],Vane(a,k,1),Vane(b,k,1),Vane(b,k+1,1),Vane(a,k+1,1),Vector3.right*side);
                                Quad(k==0||k>4?Gold:Pearl21,Vane(a,k,-.54f),Vane(b,k,-.54f),Vane(b,k+1,-.54f),Vane(a,k+1,-.54f),Vector3.left*side);
                            }
                        }
                    }
                    for(int y=-1;y<=1;y+=2)
                    {
                        // The two ribbons rise away from the barrel, curving
                        // back into a lyre shape around the faceted head.
                        for(int j=0;j<4;j++)
                            Leaf(y,.82f-.024f*j,.29f+.087f*j,.063f,-.037f-.014f*j,.264f-.043f*j,.054f-.002f*j,
                                .045f+.022f*j,.132f+.023f*j,j==2?Crystal21:j==0?Gold:Linen21,true);
                        Leaf(y,.756f,1.118f,.06f,.067f,.092f,.042f,.049f,.044f,Gold,false);
                        Leaf(y,.734f,1.059f,.043f,.049f,.045f,.027f,.083f,.031f,Ice,false);
                        // Palm-sized laurels enclosing a rear blue lens.
                        for(int k=0;k<4;k++)
                            Leaf(y,.085f-.059f*k,-.064f-.069f*k,.052f,.006f,.09f+.017f*k,.029f,
                                .086f+.008f*k,.041f,k%2==0?Linen21:Gold,true);
                    }
                    Jewel(side,.049f,.022f,.137f,.124f,.151f);
                    Jewel(side,.786f,.024f,.143f,.139f,.133f);
                    Jewel(side,-.296f,.015f,.103f,.074f,.069f);
                    float[] along={.824f,.935f,1.025f,1.343f};
                    float[] width={.019f,.135f,.099f,0};
                    float[] thick={.026f,.088f,.066f,0};
                    float[] band={0,.08f,.56f,.78f,.91f,1};
                    int[] colour={Ice,Glaze21,Enamel21,Sun,Crystal21};
                    for(int y=-1;y<=1;y+=2)
                    for(int i=0;i<3;i++)
                    for(int j=0;j<5;j++){
                        Vector3 EdgePoint(int l,int k)=>V(side*(1-band[k])*thick[l],.024f+y*band[k]*width[l],along[l]);
                        Quad(j==1&&y>0?Crystal21:colour[j],EdgePoint(i,j),EdgePoint(i+1,j),EdgePoint(i+1,j+1),EdgePoint(i,j+1),Vector3.right*side);
                    }
                }
            }
            public void LaurelSeal21()
            {
                node=0;
                Quad(Sun,V(-.036f,-.84f,0),V(.036f,-.84f,0),V(.036f,.69f,0),V(-.036f,.69f,0),Vector3.back);
                for(int s=-1;s<=1;s+=2)
                {
                    Quad(s>0?Glaze21:Ice,V(0,.28f,0),V(.206f*s,.128f,0),V(0,1,0),V(0,1,0),Vector3.back);
                    for(int k=0;k<3;k++){
                        var a=V(0,-.64f+.105f*k,0);
                        Quad(Gold,a,a+V(.16f*s,-.16f,0),a+V(.144f*s,-.077f,0),a+V(0,.076f,0),Vector3.back);
                    }
                }
                for(node=1;node<15;node++)
                for(int s=-1;s<=1;s+=2)
                    Quad(s==1?Gold:Linen21,V(0,-.036f,0),V(.074f*s,.165f,0),V(0,.37f,0),V(0,.37f,0),Vector3.back);
            }
        }
    }
}
