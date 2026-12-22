using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal static class MelakaSouth13
    {
        internal static void Build(Transform root)=>MarketWorld.Jonker13(root);
    }

    // Use the same batched, flat-shaded surface builder as the original district.
    public static partial class MarketWorld
    {
        internal static void Jonker13(Transform parent)=>new District(parent,13).SouthBank13();
        sealed partial class District
        {
            const string Petrol13="114454", Peacock13="008986", Poppy13="D9352D",
                Lantern13="FF5531", Mango13="FFC655", Custard13="FFF0C9", Slate13="33465A",
                Mint13="86E0B7", Brick13="A5392B", Night13="2B2339", Ash13="702636";
            internal District(Transform p,int unused) {root=Art.Group(p,"Melaka | Jonker Walk");}

            // Tile meshes are in root coordinates. Labels and collider hosts use the
            // same reference frame, so an arcade rotated to face the river is solid.
            void Frame13(string name,float x=0,float z=0,float angle=0)
            {
                pivot=V(x,0,z);
                turn=Quaternion.Euler(0,angle,0);
                layer=Art.Group(root,name,pivot);layer.localRotation=turn;
            }
            void Silk13(float x,float y,float z,float r,string glow="FF6339")
            {
                MelakaLights13.Bulb(root,pivot+turn*V(x,y,z),V(1.93f,2.05f,1.93f)*r,glow);
                foreach(int d in Sides){
                    Tube(Brick13,x,y+d*.6f*r,z,r*1.72f,.085f*r);
                    Tube(Mango13,x,y+d*.816f*r,z,r*1.35f,.146f*r);
                    Tube(Ash13,x,y+d*.958f*r,z,r*1.03f,.186f*r);
                }
                Tube(Ash13,x,y+r*1.34f,z,.039f,r*.69f);
                Tube(Mango13,x,y-r*1.385f,z,r*.205f,r*.72f);
            }
            void Rope13(Vector3 a,Vector3 b,int n,float sag,float radius,int group)
            {
                Vector3 last=a;
                for(int i=1;i<=n;i++){
                    float k=i/(float)n;
                    var point=Vector3.Lerp(a,b,k)-Vector3.up*(sag*4*k*(1-k));
                    Beam(Night13,last,point,.032f,.032f);
                    if(i<n)Silk13(point.x,point.y-1.63f*radius,point.z,radius,
                        (i+group)%4==0?"FFBA47":(i+group)%2==0?"FF432B":"FF713D");
                    last=point;
                }
            }
            internal void SouthBank13()
            {
                Frame13("Jonker | herringbone and ceramic borders");
                TileRect("BC6953",0,.024f,-36,10,53);
                for(int i=0;i<35;i++)
                {
                    float z=-61.5f+1.5f*i;
                    for(int j=-3;j<=3;j++)TileRect((j+i)%2==0?"DC8360":"DE906A",
                        1.31f*j,.027f,z,1.28f,1.47f);
                    foreach(int s in Sides){
                        TileRect(Petrol13,4.21f*s,.031f,z,.43f,1.51f);
                        TileRect(Mango13,4.21f*s,.034f,z,.20f,.20f,45);
                        TileRect(Custard13,4.52f*s,.032f,z,.064f,1.51f);
                        TileRect(Custard13,3.93f*s,.032f,z,.064f,1.51f);
                    }
                }
                foreach(int s in Sides){
                    RiverHouse13(s);
                    Annex13(s);
                    for(int j=0;j<2;j++){
                        float z=j==0?-36.5f:-56;
                        float d=j==0?5.5f:5;
                        for(int k=-1;k<=1;k++)Block13(7*s,z+k*d*.66f,90*s,d*.66f,15,4+j*3+k+s);
                        Block13(14.5f*s,z+d,180,14.95f,.05f,j+3);
                        Block13(14.5f*s,z-d,0,14.95f,.05f,j+6);
                    }
                    for(int j=0;j<4;j++)Block13(31*s,-17.125f-j*6.25f,90*s,6.24f,7.2f,2+j+s);
                    for(int j=0;j<2;j++)Block13(31*s,-51.75f-j*5.5f,90*s,5.49f,7.2f,4+j-s);
                    int m=s==1?4:0;
                    foreach(int z in new[]{-33,-39,-53,-59})Booth13(4.97f*s,z,90*s,m++);
                    Frame13("Quayside palms");
                    Palm(s*34.4f,-10.5f,6.4f,true);
                    Palm(s*29.57f,-41.9f,5.2f,true);
                    Palm(s*28.8f,-62,6.8f,true);
                }
                Frame13("Lantern trail");
                int idx=0;
                foreach(float z in new[]{-17.1f,-21.5f,-32.4f,-37.2f,-41.6f,-51.5f,-56.4f,-60.3f}){
                    float w=z> -25?5:7;
                    float h=z> -25?6.38f:6.8f;
                    Rope13(V(-w,h,z-.38f),V(w,h,z+.38f),w<6?9:11,1.05f,.245f,idx++);
                }
                Gate13();
                var details=Art.Group(root,"Jonker | baked detail");
                foreach(var pair in surfaces)pair.Value.Finish(details,pair.Key);
            }
            // Front portal with flared glazed eaves, a second ridge, brass bosses and
            // cloud brackets on both sides. Leave a clear sightline through the centre.
            void Gate13()
            {
                Frame13("Jonker Walk | entrance gate",0,-12);
                foreach(int d in Sides)
                {
                    float x=d*3.96f;
                    Solid("Granite plinth",x,2.55f,0,.74f,5.1f,.74f);
                    Tube(Plum,x,2.69f,0,.63f,5.38f);
                    Tube(Poppy13,x,2.64f,0,.64f,4.14f);
                    foreach(float y in new[]{.27f,.76f,1f,4.34f,4.76f,5.2f})
                        Tube(y==.27f?Slate13:Mango13,x,y,0,y==.27f?1.02f:.77f,y==.27f?.54f:.125f);
                    for(int h=0;h<4;h++){
                        Box(h%2==0?Petrol13:Mango13,x,4.72f+h*.18f,0,.89f+h*.39f,.165f,.97f+h*.19f);
                    }
                    Silk13(x*.78f,4.015f,0,.51f);
                    Beam(Ash13,V(x,4,0),V(x*.635f,5.28f,0),.23f,.21f);
                    Box(Petrol13,x,.62f,0,.77f,.18f,.77f);
                    Tube(Mango13,d*4.21f,6.97f,0,.135f,.97f);
                    Gem(Lantern13,d*4.21f,7.44f,0,.47f,.53f,.47f);
                }
                Box(Ash13,0,5.55f,0,9.4f,1.15f,.78f);
                Box(Mango13,0,5.56f,0,6.17f,1.09f,.804f);
                Box(Petrol13,0,5.56f,0,6.03f,.98f,.825f);
                foreach(int d in Sides){
                    Label("JONKER WALK",0,5.57f,d*.43f,4.98f,.88f,Custard13,d==1?180:0);
                    foreach(int k in Sides)Box(Mango13,k*2.74f,5.57f,d*.433f,.196f,.196f,.04f,false,0,0,45);
                }
                for(int tier=0;tier<2;tier++){
                    float baseY=6.16f+tier*.77f,span=tier==0?5.38f:3.08f;
                    if(tier==1)Box(Poppy13,0,baseY-.3f,0,5.05f,.75f,.94f);
                    for(int i=0;i<36;i++)
                    {
                        float x=span*((i+.5f)/18f-1);
                        float h=baseY+Pow(Abs(x/span),7)*.66f;
                        Box(Mango13,x,h,0,span/17.4f,.137f,tier==0?2.38f:1.96f);
                        foreach(int d in Sides)
                            Box(i%2==0?Peacock13:Petrol13,x,h+.228f,d*(tier==0?.57f:.46f),span/17.65f,.197f,tier==0?1.3f:1.06f,false,d*17);
                        Box(Mango13,x,h+.5f,0,span/17.3f,.105f,.28f);
                    }
                }
                Gem(Mango13,0,7.63f,0,.52f,.53f,.52f);
            }
            void Flight13(float x,float floor,int dir)
            {
                const float length=6,deck=3.6f,width=2.4f;
                var slope=Quaternion.Euler(-dir*Atan2(deck,length)*Rad2Deg,0,0);
                float span=Sqrt(deck*deck+length*length);
                var centre=V(x,floor+1.8f,0);
                Solid("Stair ramp",centre-slope*Vector3.up*.11f,V(width,.22f,span),slope);
                Solid("Stair riser",x,floor+1.8f,dir*2.96f,width,3.6f,.07f);
                for(int i=0;i<18;i++){
                    float z=dir*((i+.5f)/3f-3f),h=.2f*(i+.5f);
                    Box(Cedar,x,floor+h*.5f,z,width,h,.337f);
                    Box(Honey,x,floor+h,z,width+.01f,.039f,.348f);
                    Box(Petrol13,x,floor+h+.02f,z,1.39f,.034f,.35f);
                    Box(Mango13,x,floor+h+.043f,z-.15f*dir,1.38f,.018f,.025f);
                    foreach(int d in Sides)
                    {
                        float u=x+d*1.17f;
                        Solid("Stair skirt",u,floor+h*.5f,z,.09f,h,.34f);
                        if(i%2==0)Box(Teak,u,floor+h+.42f,z,.078f,.86f,.078f);
                    }
                }
                foreach(int d in Sides)
                {
                    var rail=centre+V(d*1.17f,.84f,0);
                    Solid("Rail",rail-Vector3.up*.37f,V(.085f,.75f,span),slope);
                    Prism(Mango13,rail,V(.128f,.11f,span+.07f),slope);
                }
            }
            void RiverHouse13(int s)
            {
                float centre=s*10.5f;
                string paint=s>0?"D78F71":"8EBEB2";
                string trim=s>0?"9E303C":"086C76";
                Frame13("Quayside | open shophouse",centre,-16);
                TileRect("C8815D",0,.041f,0,11,12);
                for(int n=1;n<=2;n++)
                {
                    float h=3.6f*n,slot=s*(n==1?-1.5f:2.5f);
                    void Deck13(float u,float z,float w,float d){
                        Box(Cedar,u,h-.1475f,z,w,.295f,d,true);
                        TileRect(n==1?Honey:"E2916D",u,h+.006f,z,w,d);
                    }
                    Deck13((slot-6.7f)*.5f,0,4.3f+slot,12);
                    Deck13((slot+6.7f)*.5f,0,4.3f-slot,12);
                    foreach(int d in Sides)Deck13(slot,d*4.5f,2.4f,3);
                    Flight13(slot,h-3.6f,n==1?1:-1);
                    foreach(int d in Sides)
                    {
                        float wall=d*5.91f;
                        Box(paint,0,h-.45f,wall,11,.59f,.18f,true);
                        Box(trim,0,h-.11f,wall,11.13f,.22f,.32f);
                        foreach(int k in Sides)
                        {
                            Box(paint,k*4.63f,h-2.17f,wall,1.74f,2.9f,.18f,true);
                            Box(Custard13,k*3.76f,h-2.15f,wall,.27f,2.86f,.32f);
                            Box(trim,k*3.76f,h-3.24f,wall,.39f,.71f,.37f);
                        }
                        Box(paint,.5f*s,h-2.17f,wall,1.26f,2.9f,.18f,true);
                        Box(trim,.5f*s,h-2.03f,wall,1.34f,2.59f,.33f);
                        if(n==2)Box(trim,0,h-3.19f,wall,10.92f,.84f,.24f,true);
                    }
                }
                foreach(int d in Sides){
                    Box(Mango13,.5f*s,1.53f,d*6.09f,.62f,.62f,.072f,false,0,0,45);
                    Label("2F",s*.48f,1.57f,d*6.14f,.48f,.32f,Petrol13,d>0?180:0);
                    for(int k=-4;k<=4;k+=2)
                    {
                        float u=k;
                        Box(Ivory,u,4.04f,d*6.13f,1.96f,.14f,.21f);
                        Box(trim,u,4.47f,d*6.11f,1.98f,.12f,.31f);
                        for(int i=0;i<5;i++)Box(Custard13,u+i*.35f-.7f,4.25f,d*6.12f,.07f,.38f,.11f);
                    }
                    Box(Custard13,0,7.39f,d*5.9f,10.92f,.38f,.21f,true);
                    Box(trim,0,7.61f,d*5.9f,11,.094f,.29f);
                    Box(Petrol13,0,3.04f,d*6.12f,9.6f,.65f,.29f);
                    Label(s>0?"NYONYA HOUSE":"RIVER BATIK",0,3.056f,d*6.29f,5.63f,.54f,Custard13,d>0?180:0);
                    foreach(int k in Sides)Silk13(k*4.14f,2.49f,d*6.42f,.34f);
                }
                foreach(int d in Sides)
                {
                    float x=d*5.4f;
                    Box(paint,x,6.44f,0,.2f,1.1f,12,true);
                    Box(paint,x,3.61f,0,.2f,1.18f,12,true);
                    foreach(int k in Sides)
                    {
                        Box(paint,x,1.55f,k*3.89f,.2f,3.1f,4.22f,true);
                        Box(paint,x,5.03f,k*5.1f,.2f,1.81f,1.8f,true);
                        Box(paint,x,5.03f,k*1.8f,.2f,1.81f,.71f,true);
                    }
                    if(d==-s)Box(Brick13,x,7.46f,0,.21f,.51f,12,true);
                }
                // Leave the landings open. Inlaid runners guide the two turns.
                for(int level=0;level<=1;level++){
                    float floor=level*3.6f;
                    float x=s*(level==0?-1.5f:2.5f),dir=level==0?1:-1;
                    TileRect(trim,x,floor+.054f,-4.45f*dir,1.49f,2.85f);
                    for(int i=0;i<2;i++)foreach(int d in Sides)
                        TileRect(Mango13,x+d*.215f,floor+.058f,-dir*(4.55f-i*.46f),.537f,.107f,dir*d*33);
                    foreach(int k in Sides)foreach(int d in Sides)
                    {
                        float u=d*4.984f,z=k*3.801f;
                        if(level==0){
                            Box(Cedar,u,1.081f,z,.51f,2.16f,2.88f,true);
                            for(int n=0;n<3;n++){
                                float h=.88f+n*.423f;
                                Box(Honey,u-.14f*d,h,z,.43f,.055f,2.81f);
                                for(int v=-3;v<=3;v++){
                                    float q=z+v*.353f;
                                    Box(colour13[(n+v+4)%8],u-.32f*d,h+.185f,q,.15f,.29f,.271f);
                                    Box(Custard13,u-.397f*d,h+.195f,q,.017f,.096f,.172f);
                                }
                            }
                        }
                        Silk13(d*4.39f,floor+2.82f,k*4.59f,.317f,"FFAD45");
                    }
                }
                Label("ROOF",2.5f*s,5.29f,-2.92f,1.53f,.36f,Custard13,180);
                Label("2F",s*-1.5f,1.67f,2.92f,1.11f,.62f,Custard13);
                foreach(int d in Sides){
                    Frame13("Timber shutter arcade",centre+d*5.5f,-16,-90*d);
                    Box(trim,0,3.21f,-.08f,12.21f,.68f,.31f);
                    Box(Custard13,0,6.89f,-.08f,12.21f,.25f,.35f);
                    Box(trim,0,7.11f,-.11f,12.31f,.18f,.56f);
                    Box(Brick13,0,7.18f,-.23f,12.22f,.13f,.79f,false,-18);
                    Label(d==s?"MELAKA":s>0?"NYONYA HOUSE":"RIVER BATIK",0,3.23f,-.257f,4.99f,.475f,Custard13);
                    if(d==-s)Arcade15(trim,s);
                    foreach(int k in Sides){
                        SideDoor13(k*3.8f,trim);
                        Silk13(k*2.35f,2.38f,-.37f,.34f);
                        Silk13(k*5.48f,2.38f,-.37f,.34f);
                    }
                    foreach(float x in new[]{-4.21f,-1.81f,1.81f,4.21f})
                    {
                        Box(Custard13,x,5.05f,-.057f,.18f,1.86f,.21f);
                        Box(trim,x,5.94f,-.141f,.34f,.19f,.32f);
                    }
                    Box(Custard13,0,4.19f,-.14f,12,.16f,.44f);
                    for(int k=-6;k<=6;k++)Box(Custard13,k*.89f,3.81f,-.035f,.17f,.17f,.051f,false,0,0,45);
                }
            }
            void SideDoor13(float x,string trim)
            {
                Box(Custard13,x,1.32f,-.024f,2.16f,2.64f,.12f);
                Box(Night13,x,1.28f,-.11f,1.91f,2.56f,.08f);
                foreach(int d in Sides){
                    float u=x+.465f*d;
                    Box(trim,u,1.23f,-.162f,.89f,2.46f,.051f);
                    Box(Deep,u,.51f,-.2f,.64f,.71f,.06f);
                    Panel(Cedar,u,.51f,-.236f,.535f,.587f);
                    Panel(trim,u,.51f,-.246f,.446f,.504f);
                    Panel(Honey,u,.51f,-.257f,.176f,.176f,45);
                    for(int i=0;i<7;i++)Box(d==1?Deep:trim,u,1.18f+.179f*i,-.217f,.672f,.145f,.072f,false,27);
                    Box(Night13,x+.11f*d,1.03f,-.193f,.081f,.196f,.045f);
                    Tube(Honey,x+.11f*d,1.03f,-.242f,.078f,.135f,90);
                    foreach(float y in new[]{.387f,2.207f})
                        Box(Cocoa,x+.803f*d,y,-.234f,.226f,.072f,.056f);
                }
            }
            void Shutter13(float x,float y,string dark,string pale)
            {
                Box(pale,x,y,-.057f,1.69f,2.12f,.136f);
                Box(Night13,x,y,-.146f,1.43f,1.85f,.063f);
                foreach(int d in Sides)
                {
                    float u=x+d*.356f;
                    Box(dark,u,y,-.176f,.66f,1.82f,.096f);
                    Panel(Night13,u,y,-.23f,.546f,1.625f);
                    for(int i=0;i<10;i++)
                        Box(dark,u,y+.16f*(i-4.5f),-.263f,.539f,.131f,.061f,false,25);
                }
                Box(pale,x,y-1.015f,-.19f,1.916f,.139f,.425f);
                if(Abs(x)<1.52f && Sin(x*8+pivot.z*.79f+pivot.x)> .63f)
                    FlowerTrough15(x,y-.922f,x<0?1:-1);
                Box(pale,x,y+1.016f,-.076f,1.818f,.162f,.29f);
                // Raised fanlight, scalloped moulding and keystone.
                for(int i=0;i<10;i++)
                {
                    float a=(i+.5f)*PI/10;
                    Box(pale,x+.754f*Cos(a),y+1.035f+.45f*Sin(a),-.09f,.288f,.127f,.182f,
                        false,0,0,Atan2(.45f*Cos(a),-.754f*Sin(a))*Rad2Deg);
                }
                Box(Mango13,x,y+1.47f,-.128f,.133f,.133f,.226f,false,0,0,45);
            }
            static readonly string[] names13={"BATIK","SATAY","TEH TARIK","MANGO","NYONYA","KAYA","KOPI","BUNGA"};
            static readonly string[] colour13={"59BFAF","FF9668","FBD699","F7A0A7","8FB4D6","82D2BB","D1ACD7","FFC365"};
            static readonly string[] shade13={"0C5A66","973540","205A66","81324E","314759","126862","66334D","B13834"};
            void Block13(float x,float z,float rotation,float w,float depth,int variant)
            {
                int j=variant%8;
                string wall=colour13[j],dark=shade13[j];
                float half=w*.5f,h=7.01f+.32f*(j%3);
                Frame13("Peranakan | "+names13[j],x,z,rotation);
                bool facade=depth<.1f;
                float inset=facade?0:1.18f;
                if(!facade){
                    // The covered walkway runs between the pilasters and the folded shutters.
                    Box(wall,0,1.766f,(depth+inset)*.5f,w,3.532f,depth-inset,true);
                    Box(wall,0,(3.532f+h)*.5f,depth*.5f,w,h-3.532f,depth,true);
                    foreach(int d in Sides)
                    {
                        float col=(half-.185f)*d;
                        Box(Custard13,col,1.75f,0,.333f,3.5f,.37f,true);
                        Box(dark,col,.485f,0,.378f,.97f,.414f);
                        Box(Mango13,col,1.011f,0,.399f,.091f,.42f);
                        for(int k=0;k<3;k++)
                            Box(k==1?dark:Custard13,col,2.94f+.15f*k,0,.47f+k*.17f,.169f,.54f);
                        Box(Custard13,col,5.365f,-.072f,.29f,3.53f,.194f);
                    }
                    Box(dark,0,.49f,inset-.022f,w,.97f,.057f);
                    Box(Custard13,0,1,inset-.04f,w,.147f,.12f);
                    for(int s=0;s<10;s++){
                        float u=(s-4.5f)*w*.084f;
                        Box(s%2==0?dark:Cedar,u,1.41f,inset-.073f,w*.081f,2.82f,.108f);
                        Box(Mango13,u,2.27f,inset-.134f,.166f,.166f,.039f,false,0,0,45);
                    }
                    // Terracotta ridges contrast with the rooftop terraces to the north.
                    Box(Brick13,0,h+.072f,depth*.5f,w+.04f,.21f,depth,true);
                    for(int k=0;k<13;k++)
                        Box(k%3==0?Clay:Teak,w*(k-6)/13,h+.193f,depth*.5f,w/22,.095f,depth);
                    Box(Mango13,0,6.1f,-.11f,1.8f,.35f,.1f);
                    Silk13(half-.33f,2.4f,-.38f,.265f);
                }
                else{
                    // Side elevation wraps around the end of the row.
                    Box(wall,0,3.45f,-.045f,w,6.9f,.14f);
                    for(int k=-2;k<=2;k++)SideDoor13(k*2.84f,dark);
                }
                int windows=facade?5:2;
                for(int k=0;k<windows;k++)
                    Shutter13(w*.9f*((k+.5f)/windows-.5f),5.118f,dark,Custard13);
                Box(Custard13,0,3.966f,-.087f,w,.192f,.43f);
                Box(dark,0,3.684f,-.061f,w,.47f,.394f);
                for(int k=-3;k<=3;k++)
                    Box(wall,.119f*w*k,3.65f,-.28f,.173f,.173f,.07f,false,0,0,45);
                Box(Custard13,0,h-.29f,-.073f,w,.28f,.43f);
                Box(dark,0,h-.047f,-.092f,w,.174f,.488f);
                Box(Mango13,0,h+.048f,-.13f,w,.067f,.529f);
                Box(Custard13,0,3.079f,-.152f,w*.82f,.75f,.265f);
                Box(dark,0,3.079f,-.291f,w*.796f,.678f,.044f);
                Label(names13[j],0,3.1f,-.324f,Min(w*.69f,3.71f),.613f,Custard13);
            }
            void Annex13(int side)
            {
                float x=side*21;
                Frame13("Roof terrace",x,-16);
                Box(colour13[side+2],0,3.53f,0,6,7.06f,12,true);
                Box(Cedar,0,7.126f,0,6.04f,.148f,12.04f,true);
                Box(Custard13,0,6.92f,0,6.16f,.26f,12.16f);
                Box(Custard13,2.88f*side,7.48f,0,.212f,.56f,12,true);
                foreach(int d in Sides)
                {
                    Box(Custard13,0,7.34f,d*5.92f,6,.28f,.17f,true);
                    for(int i=-2;i<=2;i++)TileRect(i%2==0?"E7926F":"DC7759",0,7.213f,i*2.3f,5.84f,2.25f);
                    Frame13("Merchants | river view",x,-16+6*d,d==1?180:0);
                    string trim=shade13[side+2];
                    SideDoor13(0,trim);
                    foreach(int k in Sides){
                        Shutter13(k*1.29f,4.95f,trim,Custard13);
                        Box(trim,2.75f*k,3.51f,-.169f,.37f,7.02f,.39f);
                        Silk13(2.183f*k,2.41f,-.36f,.34f);
                    }
                    Box(trim,0,3.126f,-.125f,5.61f,.747f,.41f);
                    Label(side==1?"CHENDOL":"KUIH",0,3.14f,-.344f,3.2f,.65f,Custard13);
                    Frame13("Merchants | walkway",x+3*d,-16,-90*d);
                    for(int k=-2;k<=2;k++)
                    {
                        Shutter13(k*2.36f,5.09f,trim,Custard13);
                        SideDoor13(k*2.36f,trim);
                    }
                    Box(Custard13,0,3.19f,-.11f,12,.46f,.29f);
                    Box(trim,0,3.21f,-.22f,12,.235f,.237f);
                    Frame13("Rooftop border",x,-16);
                }
            }
            void Booth13(float x,float z,float angle,int n)
            {
                Frame13("Hawker | "+names13[n],x,z,angle);
                var clr=n%3==0?Poppy13:n%3==1?Peacock13:"F18333";
                string dark=shade13[n];
                Box(Cedar,0,.411f,0,3.12f,.82f,1.29f,true);
                Box(Honey,0,.848f,0,3.31f,.13f,1.48f);
                Box(dark,0,.425f,-.661f,2.977f,.575f,.049f);
                Label(names13[n],0,.447f,-.708f,2.29f,.51f,Custard13);
                foreach(int d in Sides)
                {
                    Box(Teak,1.48f*d,1.67f,0,.127f,1.67f,.128f,true);
                    Box(Mango13,1.48f*d,1.215f,0,.161f,.12f,.168f);
                    Silk13(1.31f*d,1.925f,-.371f,.22f);
                    for(int i=0;i<4;i++){
                        float u=d*(.197f+.319f*i);
                        string band=i%2==0?clr:Custard13;
                        Box(band,u,2.356f,0,.321f,.126f,2.063f,false,-12);
                        Box(band,u,2.043f,-.99f,.326f,.26f,.098f);
                        Gem(band,u,1.927f,-.994f,.325f,.159f,.104f);
                    }
                }
                Box(dark,0,2.41f,0,3.35f,.159f,1.99f,true,-12);
                for(int bin=-1;bin<=1;bin++)
                {
                    float binX=bin*.967f;
                    Box(Cedar,binX,.931f,0,.945f,.067f,1.1f);
                    foreach(int d in Sides){
                        Box(Teak,binX,1.013f,d*.532f,.954f,.142f,.047f);
                        Box(Teak,binX+d*.455f,1.013f,0,.04f,.142f,1.04f);
                    }
                    int fruit=(bin+n+3)%3;
                    string skin=fruit==0?Leaf:fruit==1?Clay:Honey;
                    for(int k=0;k<13;k++){
                        float u=binX+(k<9?(k%3-1)*.272f:((k-9)%2-.5f)*.263f);
                        float fruitZ=k<9?(k/3-1)*.303f:((k-9)/2-.5f)*.31f;
                        float y=(k<9?1.07f:1.235f)+.016f*Sin(k+n);
                        Gem(k%4==2?(fruit==0?Lime:fruit==1?Coral:Mango13):skin,u,y,fruitZ,.268f,.239f,.277f);
                        if(k>=9)Box(Pine,u+.045f,y+.121f,fruitZ,.114f,.023f,.061f,false,7,k*54,23);
                    }
                }
            }
        }
    }
}
