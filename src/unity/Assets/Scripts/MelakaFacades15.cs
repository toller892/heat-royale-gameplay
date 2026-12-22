using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public static partial class MarketWorld
    {
        sealed partial class District
        {
            // All trim is baked into the existing colour buckets. The playable
            // windows and stair landings retain their complete clear aperture.
            void Arcade15(string trim, int side)
            {
                // Overhanging terracotta half-rounds, rafters and underside.
                Box(Cocoa,0,6.995f,-.418f,12.22f,.078f,.15f);
                for(int i=0;i<47;i++)
                {
                    float x=(i-23)*.258f;
                    Box(i%4==1?Teak:Clay,x,7.255f,-.255f,.105f,.104f,.816f,false,-18);
                    if(i%3==1)Box(Cedar,x,6.955f,-.25f,.11f,.14f,.485f);
                }
                Box(Cocoa,0,3.544f,-.136f,12.17f,.107f,.39f);
                Box(Ivory,0,3.59f,-.173f,12.22f,.071f,.46f);
                Box(Ivory,0,2.864f,-.113f,12.13f,.082f,.371f);
                Box(Cedar,0,4.068f,-.121f,12f,.082f,.337f);

                foreach(int s in Sides)
                {
                    // Open paired shutters fold back onto the end piers.
                    float u=s*5.105f;
                    Box(Cedar,u,5.072f,-.096f,1.485f,1.728f,.112f);
                    foreach(int d in Sides){
                        float cx=u+d*.364f;
                        Box(trim,cx,5.075f,-.168f,.692f,1.692f,.092f);
                        Panel(Deep,cx,5.075f,-.219f,.556f,1.485f);
                        for(int i=-5;i<=5;i++)
                            Box(trim,cx,5.075f+i*.131f,-.241f,.552f,.107f,.049f,false,27);
                    }
                    foreach(float y in new[]{4.53f,5.6f}){
                        Box(Night13,u-.55f*s,y,-.297f,.282f,.041f,.042f);
                        Box(Night13,u-.714f*s,y,-.275f,.068f,.16f,.122f);
                    }
                    Box(Ivory,u,5.997f,-.078f,1.687f,.095f,.27f);
                    // Ventilation grilles, set into the plaster above the sill.
                    for(int i=0;i<3;i++){
                        float x=s*(.65f+i*2.14f);
                        Box(Custard13,x,6.416f,-.044f,1.14f,.393f,.102f);
                        Panel(trim,x,6.416f,-.105f,1.042f,.302f);
                        for(int j=-2;j<=2;j++)
                        {
                            Panel(Ivory,x+j*.191f,6.416f,-.114f,.143f,.143f,45);
                            Panel(trim,x+j*.191f,6.416f,-.122f,.067f,.067f,45);
                        }
                    }
                    foreach(float xx in new[]{2.35f,5.48f}){
                        Box(Cocoa,s*xx,2.92f,-.292f,.059f,.073f,.584f);
                        Beam(Cocoa,V(s*xx,2.68f,-.05f),V(s*xx,2.914f,-.32f),.04f,.04f);
                    }
                    // Enamel skirting ends against the jamb, below player height.
                    foreach(float cx in new[]{2.244f,5.436f}){
                        float x=cx*s;
                        Box(Deep,x,.134f,-.054f,.948f,.267f,.14f);
                        Box(trim,x,.521f,-.021f,.932f,.518f,.081f);
                        Box(Ivory,x,.808f,-.047f,.949f,.065f,.131f);
                        for(int i=0;i<3;i++)for(int j=0;j<2;j++){
                            float a=x+(i-1)*.294f,b=.396f+j*.243f;
                            Panel(Ivory,a,b,-.069f,.279f,.229f);
                            Panel(trim,a,b,-.076f,.135f,.135f,45);
                            Panel(side<0?Teak:Honey,a,b,-.082f,.065f,.065f);
                        }
                    }
                    if(s==side)FlowerTrough15(u,4.245f,side);
                }
            }

            void FlowerTrough15(float x,float y,int seed)
            {
                Box(Cedar,x,y,-.354f,1.54f,.235f,.37f);
                Box(Teak,x,y+.12f,-.366f,1.62f,.074f,.425f);
                Box(Cocoa,x,y+.16f,-.355f,1.485f,.034f,.317f);
                foreach(int d in Sides){
                    Box(Night13,x+.517f*d,y,-.55f,.058f,.283f,.057f);
                    Box(Night13,x+.517f*d,y-.125f,-.321f,.061f,.054f,.486f);
                }
                // Two-sided, folded leaves. Long sprigs cascade over the sill.
                for(int j=0;j<25;j++){
                    float t=j*2.4f+seed;
                    Vector3 a=V(x+.659f*Sin(j*4.13f),y+.164f,-.371f);
                    Vector3 b=a+V(.216f*Cos(t),j%3==0?-.23f-.16f*Sin(t):.25f+.163f*Sin(t),-.23f-.091f*Cos(t));
                    Vector3 mid=(a+b)*.5f+V(0,.122f,-.081f);
                    Vector3 span=V(.075f,.052f*Cos(t),0);
                    Face(j%3==0?Pine:Leaf,a,mid-span,b,mid+span,Vector3.back);
                    Face(Pine,a,mid-span,b,mid+span,Vector3.forward);
                    if(j%4==1)
                        Gem(seed==1?Ivory:Coral,b.x,b.y,b.z,.159f,.124f,.143f);
                }
            }
        }
    }
}
