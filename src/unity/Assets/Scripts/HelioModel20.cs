using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public static partial class ArsenalArt
    {
        static Texture2D helioIcon20;
        internal static readonly Vector3 Core20=new Vector3(0,.046f,.286f);
        static Form HelioShape20()
        {
            const int key=int.MinValue+1;
            if(shapes.TryGetValue(key,out var helio)&&helio.mesh)return helio;
            var forge=new Forge19();
            forge.Helio();
            if(!helioIcon20)helioIcon20=forge.Thumbnail(true);
            return shapes[key]=new Form{mesh=forge.Finish("HR-091 • Solar Heart"),tip=new Vector3(0,.046f,1.105f),stock=true};
        }
        public static void HelioIcon20(Rect area)
        {
            if(!helioIcon20)HelioShape20();
            GUI.DrawTexture(area,helioIcon20,ScaleMode.StretchToFill,true);
        }
        static Clip HelioSeal20()
        {
            var seal=new Forge19();
            seal.Starburst();
            var c=new Clip{nodes=14,frames=81,span=2.17f,mesh=seal.Finish("HR-091 • equinox",true)};
            c.palette=new Vector4[c.nodes*c.frames*3];
            for(int i=0;i<c.frames;i++)
            {
                float t=i/80f;
                float power=SmoothStep(0,1,InverseLerp(0,.13f,t))*SmoothStep(0,1,InverseLerp(1,.75f,t));
                for(int j=0;j<c.nodes;j++)
                {
                    float u=SmoothStep(0,1,InverseLerp(.013f*j,.31f+.013f*j,t));
                    float size=power*(j<2?1+.23f*Sin(t*PI):u*(j%3==0?1.18f:.85f));
                    var rot=Quaternion.Euler(0,0,j==0?0:j==1?55-160*t:30*j-46+114*t);
                    var origin=j<2?Vector3.zero:rot*new Vector3(0,.36f+.17f*u+.085f*t,0);
                    var m=Matrix4x4.TRS(origin,rot,Vector3.one*Max(.0001f,size));
                    for(int k=0;k<3;k++)c.palette[3*(i*c.nodes+j)+k]=m.GetRow(k);
                }
            }
            return c;
        }

        // A brass armillary sphere suspended between a ceramic receiver and
        // a pair of tapered emitter vanes. The bevels are real edge geometry.
        sealed partial class Forge19
        {
            const int Fusion=0xFFF36A,Corona=0xFF510E,Porcelain=0xFFF0CE,
                Plum=0x451C52,Maroon=0x8C1836,Rose=0xF03935,Shade=0x371B2C;
            public void Helio()
            {
                void Shaft(int c,float z,float end,float r,float r2)=>
                    Collar(c,z,end,r,r2,.046f,.046f,24);
                // Offset shoulder heel leaves the rear crystal free.
                Collar(Leather,-.483f,-.482f,0,.068f,-.09f,-.09f);
                Collar(Leather,-.482f,-.449f,.068f,.074f,-.09f,-.09f);
                Collar(Gold,-.449f,-.432f,.074f,.07f,-.09f,-.09f);
                Collar(Plum,-.432f,-.32f,.07f,.051f,-.09f,-.085f);
                Collar(Maroon,-.32f,-.267f,.051f,.076f,-.085f,-.044f);
                Collar(Brass,-.267f,-.23f,.076f,.058f,-.044f,-.033f);
                // Stepped rear lens and barrel housing
                Shaft(Sun,-.326f,-.327f,0,.052f);
                Shaft(Corona,-.326f,-.338f,.052f,.067f);
                Shaft(Leather,-.338f,-.338f,.067f,.088f);
                Shaft(Gold,-.338f,-.304f,.088f,.113f);
                Shaft(Plum,-.304f,-.213f,.113f,.136f);
                Shaft(Brass,-.213f,-.181f,.136f,.149f);
                Shaft(Sun,-.181f,-.167f,.149f,.147f);
                Shaft(Shade,-.167f,-.136f,.147f,.142f);
                Shaft(Porcelain,-.136f,-.015f,.142f,.151f);
                Shaft(Gold,-.015f,.024f,.151f,.145f);
                Shaft(Plum,.024f,.101f,.145f,.081f);
                Shaft(Brass,.101f,.101f,.081f,0);
                Shaft(Shade,.475f,.49f,0,.121f);
                Shaft(Gold,.49f,.537f,.121f,.122f);
                Shaft(Leather,.537f,.715f,.122f,.09f);
                for(int k=0;k<5;k++){
                    float z=.54f+k*.036f,r=.124f-k*.006f;
                    Shaft(k%2==0?Brass:Corona,z,z+.012f,r,r);
                }
                Shaft(Plum,.715f,.89f,.09f,.071f);
                Shaft(Sun,.89f,.914f,.076f,.084f);
                Shaft(Gold,.914f,.941f,.084f,.113f);
                Shaft(Maroon,.941f,.976f,.113f,.12f);
                Shaft(Leather,.976f,1.054f,.12f,.127f);
                Shaft(Brass,1.054f,1.089f,.127f,.119f);
                Shaft(Sun,1.089f,1.101f,.119f,.094f);
                // Recessed muzzle faces inwards. Keeping the outward normals
                // of the barrel here would cull the bore in the orbit view.
                for(int i=0;i<24;i++)
                {
                    Vector3 Nozzle(int k,float r,float z)=>V(Cos(k*PI/12)*r,.046f+Sin(k*PI/12)*r,z);
                    void Bore(int tint,float a,float z,float b,float q)=>Quad(tint,
                        Nozzle(i,a,z),Nozzle(i+1,a,z),Nozzle(i+1,b,q),Nozzle(i,b,q),Vector3.forward);
                    Bore(Shade,.094f,1.101f,.078f,1.066f);
                    Bore(Corona,.078f,1.066f,.046f,1.05f);
                    Bore(Fusion,.046f,1.05f,.029f,1.05f);
                    Bore(Leather,.029f,1.05f,0,1.033f);
                }
                // Flared handgrip with a hooked heel, brass crossbands,
                // and an underbarrel rail that follows the support hand.
                for(int i=0;i<14;i++)
                {
                    float a=i*PI/7,b=(i+1)*PI/7;
                    Vector3 Grip(float q,float t,float w)=>V(.063f*w*Cos(q),-.03f-.277f*t,
                        .011f-.055f*t+.078f*w*Sin(q));
                    for(int j=0;j<11;j++)
                    {
                        float t=j/11f,u=(j+1)/11f;
                        float W(float f)=>.83f+.33f*f+.22f*Cos(6*f);
                        Quad(j==10?Gold:j==2?Brass:j%2==0?Ink:Plum,
                            Grip(a,t,W(t)),Grip(b,t,W(t)),Grip(b,u,W(u)),Grip(a,u,W(u)),V(Cos(a),0,Sin(a)));
                    }
                    Quad(Leather,Grip(a,1,1.37f),Grip(b,1,1.37f),Grip(a,1,0),Grip(a,1,0),Vector3.down);
                }
                Collar(Plum,-.01f,.215f,.067f,.073f,-.061f,-.151f);
                Collar(Shade,.215f,.536f,.073f,.07f,-.151f,-.105f);
                Collar(Gold,.536f,.639f,.07f,.024f,-.105f,.012f);
                Collar(Sun,.639f,.665f,.024f,0,.012f,.044f);

                // Small faceted fusion chamber floating clear of the rim.
                for(int j=0;j<16;j++)
                {
                    float a=j*PI/16,b=(j+1)*PI/16;
                    Shaft(j<3||j>12?Corona:j<6||j>9?0xFF9716:Fusion,
                        .286f-.124f*Cos(a),.286f-.124f*Cos(b),.124f*Sin(a),.124f*Sin(b));
                }
                for(int sign=-1;sign<=1;sign+=2)
                {
                    // Calibrated two-sided dial, divided into 12 houses.
                    Vector3 Arm(float angle,float r,float side)=>
                        Core20+V(sign*side,r*Cos(angle),r*Sin(angle));
                    for(int k=0;k<72;k++){
                        float a=k*PI/36,b=(k+1)*PI/36;
                        void Rim(int c,float r,float x,float q,float y,Vector3 n)=>
                            Quad(c,Arm(a,r,x),Arm(b,r,x),Arm(b,q,y),Arm(a,q,y),n);
                        var up=V(0,Cos(a),Sin(a));var side=Vector3.right*sign;
                        Rim(Plum,.211f,0,.211f,.039f,up);
                        Rim(Sun,.211f,.039f,.197f,.069f,side);
                        Rim(k%6==0?Fusion:Maroon,.197f,.069f,.175f,.072f,side);
                        Rim(Gold,.175f,.072f,.156f,.056f,side);
                        Rim(Brass,.156f,.056f,.156f,0,-up);
                        if(k%6!=0)continue;
                        float h=k%12==0?.27f:.234f;
                        var tip=Arm(a,h,.031f);
                        var l=Arm(a-.108f,.209f,.031f);var r=Arm(a+.108f,.209f,.031f);
                        var root=Arm(a,.207f,.067f);
                        Quad(Gold,l,root,tip,tip,side);Quad(Sun,root,r,tip,tip,side);
                        Quad(Brass,l,tip,r,r,-side);
                    }
                    // Three swept vanes on each side, with gold piping.
                    for(int k=0;k<3;k++)
                    {
                        float h=.128f-.084f*k;
                        Vector3 Fan(float v,float t,float w)=>V(sign*(.109f+.066f*Sin(PI*t)+w),
                            h+(.135f-.111f*k)*t-.06f*Sin(PI*t)+v*.101f*(1-t),
                            .423f+t*(.57f-.042f*k)+v*.035f*(1-t));
                        for(int j=0;j<12;j++){
                            float a=j/12f,b=(j+1)/12f;
                            void Feather(int c,float v,float w,float x,float y)=>
                                Quad(c,Fan(v,a,x),Fan(v,b,x),Fan(w,b,y),Fan(w,a,y),Vector3.right*sign);
                            Feather(Brass,0,.17f,-.04f,.012f);
                            Feather(k==1?Rose:Porcelain,.17f,.71f,.012f,.033f);
                            Feather(k==1?Fusion:Gold,.71f,1,.033f,-.012f);
                            Quad(Shade,Fan(0,a,-.04f),Fan(0,b,-.04f),Fan(1,b,-.012f),Fan(1,a,-.012f),Vector3.left*sign);
                        }
                    }
                    for(int k=0;k<3;k++)
                    {
                        var root=V(sign*.14f,.105f-.063f*k,-.022f);
                        var end=V(sign*.113f,.254f-.113f*k,-.36f-.037f*k);
                        var mid=Vector3.Lerp(root,end,.42f)+V(.032f*sign,0,0);
                        var edge=Vector3.up*.036f;
                        Quad(Sun,root+edge,end,mid,root,Vector3.right*sign);
                        Quad(Gold,root-edge,end,mid,root,Vector3.right*sign);
                        Quad(Brass,root+edge,end,root-edge,root,Vector3.left*sign);
                    }
                }
            }
            public void Starburst()
            {
                Vector3 Polar(int k,float r)=>V(Cos(k*PI/20)*r,Sin(k*PI/20)*r,0);
                for(node=0;node<=1;node++)for(int i=0;i<40;i++){
                    var r=node==0?0:.391f;var q=node==0?.32f:.421f;
                    Quad(node==0?(i%10<5?Fusion:Sun):(i%10==0?Corona:Gold),
                       Polar(i,r),Polar(i+1,r),Polar(i+1,q),Polar(i,q),Vector3.back);
                }
                for(node=2;node<14;node++){
                    Quad(Sun,V(-.062f,.087f,0),V(0,-.051f,0),V(0,.386f,0),V(0,.386f,0),Vector3.back);
                    Quad(Corona,V(.062f,.087f,0),V(0,-.051f,0),V(0,.386f,0),V(0,.386f,0),Vector3.back);
                }
            }
        }
    }
}
