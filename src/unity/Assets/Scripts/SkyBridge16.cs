using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // Bridge, ferry halls, lookout and rest stops. Coordinates outside the
    // generator use metres and the real floor of the upper terraces (y = 14).
    internal static class SkyBridge16
    {
        // One per-draw marker leaves the shared MarketLit material and all
        // non-island geometry alone. Moving cabin finishes use local coordinates.
        internal static void Finish17(Transform parent,float zone)
        {
            var block=new MaterialPropertyBlock();
            foreach(var r in parent.GetComponentsInChildren<MeshRenderer>()){
                if(!r.enabled || r.sharedMaterial!=Art.VertexPaint)continue;
                r.GetPropertyBlock(block);
                block.SetFloat("_Span17",zone);
                r.SetPropertyBlock(block);
            }
        }
        internal static void Build(Transform parent)=>MarketWorld.MountainPass16(parent);
    }

    public static partial class MarketWorld
    {
        internal static void MountainPass16(Transform parent)
        {
            var all=Art.Group(parent,"Machinchang • upper terraces");
            var builder=new District(all,13);
            builder.Pass16();
        }

        sealed partial class District
        {
            const string Iron16="244458",Steel16="7CA0AB",Cable16="394F59",Silver16="DCE9DF",
                Saffron16="FBA635",Sea16="006466",Dark16="142E40",Roof16="B54126";
            static float Bow16(float x)=>8-18*(x/44)*(x/44);
            static Vector3 Walk16(float x,float y=0,float side=0)=>V(x,y,Bow16(x)+side);

            void Set16(string name,float x=0,float z=0,float angle=0)
            {
                pivot=V(x,14,z);turn=Quaternion.Euler(0,angle,0);
                layer=Art.Group(root,name,pivot);layer.localRotation=turn;
            }
            internal void Pass16()
            {
                root.name="Langkawi | mountainside";
                Set16("SkyBridge | cantilever deck");
                Span16();
                Mast16();
                foreach(var s in Sides){
                    Arrival16(s);
                    Hall16(s);
                    Terrace16(s);
                    Set16("South terrace",s*55,-54);
                    Kiosk16(-4,0,s<0?Sea16:Roof16);
                    Kiosk16(5,4,s<0?Roof16:Sea16);
                }
                Lookout16();
                Set16("Ranger hut",-57,10,90);
                Pavilion16(12,9,Iron16,"RANGER POST");
                Box(Teak,0,.6f,1,5,1.2f,.8f,true);
                Box(Cedar,0,1.24f,1,5.12f,.12f,.97f);
                var details=Art.Group(root,"Langkawi | timber, enamel and steel");
                foreach(var pair in surfaces)pair.Value.Finish(details,pair.Key);
                Art.Batch(details,true);
                SkyBridge16.Finish17(details,1);
            }

            // The curved mesh defines the physical walking surface too, including
            // the transparent viewing hatches. No steps or yawed box seams.
            void Span16()
            {
                var shell=new Surface();
                var panes=new Surface();
                var uv=new System.Collections.Generic.List<Vector2>();
                void Glass16(Vector3 a,Vector3 b,Vector3 c,Vector3 d)
                {
                    panes.Face(a,b,c,d,Vector3.up);
                    uv.Add(new Vector2(0,0));uv.Add(new Vector2(0,1));uv.Add(new Vector2(1,1));uv.Add(new Vector2(1,0));
                }
                for(int x=-44;x<44;x+=2){
                    Vector3 A(float y,float side)=>Walk16(x,y,side);
                    Vector3 B(float y,float side)=>Walk16(x+2,y,side);
                    void Strip(string col,float y,float a,float b)
                        =>Face(col,A(y,a),A(y,b),B(y,b),B(y,a),Vector3.up);
                    bool window=Abs(x+1)==13||Abs(x+1)==15||Abs(x+1)==27||Abs(x+1)==29;
                    shell.Face(A(0,-4),A(0,4),B(0,4),B(0,-4),Vector3.up);
                    shell.Face(A(-.26f,-4),A(-.26f,4),B(-.26f,4),B(-.26f,-4),Vector3.down);
                    if(window){
                        Glass16(A(0,-1.05f),A(0,1.05f),B(0,1.05f),B(0,-1.05f));
                        Box(Steel16,x,.004f,Bow16(x),.14f,.065f,2.3f);
                        Box(Steel16,x+2,.003f,Bow16(x+2),.135f,.06f,2.3f);
                    }else{
                        Strip((x/2)%2==0?"B5BEBC":"BEC7C4",0,-1.05f,1.05f);
                        Face(Iron16,A(-.26f,-1.06f),A(-.26f,1.06f),B(-.26f,1.06f),B(-.26f,-1.06f),Vector3.down);
                        TileRect("86949D",x,.006f,Bow16(x),.023f,2.1f);
                    }
                    for(int s=-1;s<=1;s+=2){
                        Strip("C89873",0,s*1.05f,s*4);
                        Strip("D88B52",.003f,s*1.15f,s*3.72f);
                        Strip(Iron16,.009f,s*1.04f,s*1.17f);
                        Strip(Gold,.011f,s*1.11f,s*1.155f);
                        Strip(Iron16,.006f,s*3.5f,s*3.81f);
                        Strip(Butter,.009f,s*3.57f,s*3.69f);
                        for(int plank=0;plank<4;plank++){
                            float xx=x+.5f*plank;
                            TileRect("875641",xx,.008f,Bow16(xx)+s*2.31f,.014f,2.29f);
                        }
                        Face(Iron16,A(-.26f,s*1.05f),A(-.26f,s*4),B(-.26f,s*4),B(-.26f,s*1.05f),Vector3.down);
                        float edge=3.94f*s;
                        Vector3 lo=A(0,edge),hi=B(0,edge);
                        void Rail16(string col,float y,float r,float d)
                            =>Beam(col,lo+Vector3.up*y,hi+Vector3.up*y,r,d);
                        Rail16(Iron16,-.27f,.53f,.51f);
                        Rail16(Silver16,-.19f,.55f,.18f);
                        Rail16(Saffron16,-.035f,.58f,.12f);
                        Rail16(Iron16,.072f,.26f,.16f);
                        Rail16(Iron16,1.245f,.125f,.13f);
                        Rail16(Silver16,1.314f,.14f,.072f);
                        for(int j=1;j<=4;j++)Rail16(j==4?Cable16:Steel16,j*.21f+.137f,.033f,.033f);
                        Box(Steel16,lo.x,.63f,lo.z,.097f,1.35f,.134f);
                        Box(Iron16,lo.x,.245f,lo.z,.167f,.49f,.195f);
                        Box(Steel16,lo.x,.17f,lo.z,.26f,.055f,.275f);
                        Box(Silver16,lo.x,.498f,lo.z,.176f,.051f,.198f);
                        Box(Silver16,lo.x,.302f,lo.z-s*.102f,.063f,.063f,.02f);
                        if(x%4==0){
                            Box(Saffron16,lo.x,1.206f,lo.z,.22f,.225f,.215f);
                            Box(Cloud,lo.x,1.26f,lo.z,.238f,.08f,.232f);
                        }
                        Solid("SkyBridge safety glass",(lo+hi)*.5f+Vector3.up*.66f,
                              V(.12f,1.32f,(hi-lo).magnitude+.026f),Quaternion.LookRotation(hi-lo));
                        if(Abs(x+1)<39){
                            Beam(Steel16,A(-.25f,s*3.98f),A(-1.21f,s*1.21f),.134f,.134f);
                            Beam(Iron16,A(-1.21f,s*1.21f),B(-1.21f,s*1.21f),.22f,.22f);
                            Beam(Steel16,A(-1.21f,s*1.21f),B(-.25f,s*3.98f),.133f,.133f);
                        }
                    }
                }
                Mesh Mesh16(Surface src,string label)
                {
                    var m=new Mesh{name=label};
                    m.SetVertices(src.vertices);m.SetTriangles(src.indices,0);
                    m.RecalculateNormals();m.RecalculateBounds();return m;
                }
                layer.gameObject.AddComponent<MeshCollider>().sharedMesh=Mesh16(shell,"Walkable span");
                var pane=Mesh16(panes,"Viewing panels");pane.SetUVs(0,uv);
                var gl=Art.Group(layer,"Rainforest skylights");
                gl.gameObject.AddComponent<MeshFilter>().sharedMesh=pane;
                var glass=gl.gameObject.AddComponent<MeshRenderer>();
                glass.sharedMaterial=new Material(Resources.Load<Shader>("Bridge17Glass"));
                glass.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                // Steel shutters at alternating cable shoes keep the approach open.
                foreach(int x in new[]{-34,-22,-10,10,22,34}){
                    int s=(x<0?-1:1)*(Abs(x)==22?-1:1);
                    float z=Bow16(x)+s*2.79f;
                    Box(Dark16,x,.755f,z,.71f,1.51f,1.93f,true);
                    Box(Saffron16,x,1.51f,z,.74f,.11f,1.99f);
                    foreach(int k in Sides){
                        Box(Sea16,x+k*.362f,.818f,z,.047f,1.17f,1.78f);
                        for(int j=-1;j<=1;j++)
                            Box(j==0?Gold:Silver16,x+k*.398f,.8f,z+j*.373f,.035f,.254f,.254f,false,45);
                    }
                }
                // Brass locator inlay under the contested delivery.
                for(int i=0;i<28;i++){
                    float a=i*PI/14,b=(i+1)*PI/14;
                    Vector3 P(float angle,float r)=>V(Sin(angle)*r,.016f,8+Cos(angle)*r);
                    Face(i%2==0?Saffron16:Ivory,P(a,1.77f),P(b,1.77f),P(b,1.98f),P(a,1.98f),Vector3.up);
                }
            }

            void Mast16()
            {
                Vector3 foot=V(10,-14,-8),top=V(-1,40,0);
                var axis=(top-foot).normalized;
                var right=Vector3.Cross(axis,Vector3.forward).normalized;
                var north=Vector3.Cross(right,axis);
                Vector3 Ring(float t,int i){
                    float a=i*PI/6;
                    return Vector3.Lerp(foot,top,t)+(Cos(a)*right+Sin(a)*north)*Lerp(1.48f,.61f,t);
                }
                for(int j=0;j<12;j++){
                    var n=Ring(0,j)-foot;
                    Face(j%6==0?Steel16:Silver16,Ring(0,j),Ring(1,j),Ring(1,j+1),Ring(0,j+1),n);
                }
                // Raised splice bands follow the taper of the mast.
                for(int b=1;b<=7;b++){
                    float t=b*.123f;
                    for(int j=0;j<12;j++){
                        Vector3 C(int i,float h)=>Ring(t+h,i)+(Ring(0,i)-foot)*.035f;
                        var n=Ring(0,j)-foot;
                        Face(Iron16,C(j,-.0021f),C(j,.0021f),C(j+1,.0021f),C(j+1,-.0021f),n);
                        Face(Silver16,C(j,.0021f),Ring(t+.0028f,j),Ring(t+.0028f,j+1),C(j+1,.0021f),n);
                        Face(Steel16,Ring(t-.0028f,j),C(j,-.0021f),C(j+1,-.0021f),Ring(t-.0028f,j+1),n);
                    }
                }
                for(int j=0;j<5;j++){
                    float t=(j+.5f)/5;
                    var p=Vector3.Lerp(foot,top,t);
                    float d=Lerp(2.93f,1.22f,t);
                    Solid("Inclined steel mast",p,V(d,(top-foot).magnitude/5,d),Quaternion.FromToRotation(Vector3.up,axis));
                }
                Tube(Iron16,10,-13.43f,-8,4.7f,1.14f);Tube(Saffron16,10,-12.81f,-8,4.28f,.15f);
                Solid("Pylon base",10,-13.39f,-8,3.91f,1.22f,3.91f);
                Beam(Iron16,top,top-axis*5,1.51f,1.51f);
                Beam(Saffron16,top+axis*.12f,top-axis*.54f,1.59f,1.59f);
                Beam(Coral,top,top+axis*1.24f,.23f,.23f);
                Round("FF7441",top.x-.255f,top.y+1.25f,top.z+.18f,.39f,.39f,.39f);
                for(int k=1;k<=5;k++)foreach(int s in Sides){
                    float x=(k*8-2)*s;
                    Vector3 p=top-axis*(.87f+.72f*(5-k)),q=Walk16(x,-.24f,-4.48f);
                    Beam(Cable16,p,q,.122f,.122f);
                    var unit=(p-q).normalized;
                    Beam(Steel16,q,q+unit*2.15f,.284f,.284f);
                    Beam(Saffron16,q+unit*1.58f,q+unit*1.86f,.31f,.31f);
                    Beam(Silver16,q+unit*1.89f,q+unit*2.06f,.319f,.319f);
                    Beam(Iron16,q+unit*2.12f,q+unit*2.34f,.206f,.206f);
                    Beam(Iron16,q,Walk16(x,-1.21f,-1.21f),.31f,.36f);
                }
            }

            // Open portal aligned to the tangent at each end. Room on both
            // shoulders for the player to turn directly towards the SkyCab.
            void Arrival16(int s)
            {
                Set16("Bridge approach",s*47.4f,-12.73f,-s*50.7f);
                TileRect("E3B38F",0,.019f,-.15f,6.74f,5.56f);
                for(int i=-1;i<=2;i++)foreach(var k in Sides)
                    TileRect(i==2?Sea16:Gold,k*.415f,.028f,i-.24f,1.08f,.214f,42*k);
                foreach(var k in Sides){
                    float x=3.72f*k;
                    Column16(x,0,4.25f);
                    Beam(Iron16,V(x,2.65f,0),V(k*2.39f,4.22f,0),.27f,.31f);
                    for(int n=0;n<3;n++)
                        Box(Silver16,x,1.88f+n*.3f,-.243f,.205f,.154f,.066f,false,0,0,45);
                    Flag(k*3.95f,4.22f,-.45f,k);
                    Pendant(k*2.14f,3.74f,0);
                }
                Box(Sea16,0,4.34f,0,8.75f,1.27f,.63f,true);
                Box(Iron16,0,4.98f,0,9.36f,.19f,.97f);
                Box(Gold,0,5.089f,0,9.45f,.045f,1.07f);
                Box(Gold,0,3.71f,0,8.78f,.095f,.73f);
                Label("SKY BRIDGE",0,4.34f,-.34f,5.26f,.88f,Ivory);
                Label(s<0?"WEST   -   SKYCAB":"EAST   -   LOOKOUT",0,4.34f,.34f,6.16f,.71f,Ivory,180);
                foreach(int k in Sides){
                    Box(Butter,k*3.57f,4.34f,0,.72f,.72f,.68f,false,0,0,45);
                    Box(Coral,k*3.57f,4.34f,0,.45f,.45f,.69f,false,0,0,45);
                }
                // Low wayfinding boards face players at the plaza.
                Set16("Trail markers",s*49,-4,-s*64);
                Box(Cedar,0,1.12f,0,.233f,2.24f,.25f,true);
                Box(Sea16,0,2.1f,0,3.28f,.72f,.31f);
                Box(Iron16,0,1.35f,0,3.28f,.64f,.31f);
                Label("SKYCAB",0,2.1f,-.17f,1.83f,.44f,Ivory);
                Label("WATERFALL",0,1.35f,-.17f,1.95f,.366f,Mint);
                foreach(int k in Sides)foreach(int d in Sides){
                    float h=k<0?2.1f:1.35f;
                    int dir=s*k;
                    Beam(Gold,V(1.17f*dir,h+d*.2f,-.187f),V(1.399f*dir,h,-.187f),.119f,.088f);
                }
            }

            void Column16(float x,float z,float h)
            {
                Box(Sea16,x,h*.5f,z,.46f,h,.46f,true);
                Box(Iron16,x,.46f,z,.61f,.92f,.61f);
                Box(Gold,x,.99f,z,.55f,.105f,.55f);
                Box(Sand,x,h-.25f,z,.602f,.44f,.602f);
                Box(Teak,x,h-.13f,z,.747f,.233f,.747f);
            }

            // Paired hipped roofs with deep shade, clay ridge caps, a vented
            // clerestory and pierced diamond motifs. All dimensions local.
            void Hip16(float w,float d,float y,float h,string roof)
            {
                Vector3 P(int i,float t)
                {
                    float x=(i==1||i==2)?1:-1,z=i<2?-1:1;
                    return V(x*Lerp(w,w*.47f,t),y+t*h,z*Lerp(d,.16f,t));
                }
                for(int i=0;i<4;i++){
                    int k=(i+1)%4;
                    var a=P(i,0);var b=P(k,0);var c=P(k,1);var e=P(i,1);
                    Face(roof,a,b,c,e,Vector3.up);
                    Face("69312A",a,b,c,e,Vector3.down);
                    Beam(Cedar,a,b,.24f,.31f);
                    Beam(Butter,a-Vector3.up*.121f,b-Vector3.up*.121f,.251f,.034f);
                    Beam(roof==Roof16?"EB7641":"507C80",a,e,.234f,.244f);
                    int n=RoundToInt(Vector3.Distance(a,b)/.59f);
                    for(int j=1;j<n;j++){
                        float u=j/(float)n;
                        Beam(roof==Roof16?"CE552B":"39737C",Vector3.Lerp(a,b,u),Vector3.Lerp(e,c,u),.073f,.079f);
                    }
                    for(int j=1;j<6;j++)
                        Beam(roof==Roof16?"9C3E24":"28505F",P(i,j/6f),P(k,j/6f),.05f,.055f);
                }
                Box(Cedar,0,y+h,0,w*.94f+.68f,.2f,.38f);
                foreach(int k in Sides){
                    var a=V(k*w*.47f,y+h,0);var b=a+V(k*.84f,.46f,0);
                    Beam(roof,a,b,.23f,.292f);
                    Gem(Butter,b.x,b.y,b.z,.27f,.43f,.27f);
                }
            }

            void Pavilion16(float w,float d,string roof,string title)
            {
                var hx=w*.5f;var hz=d*.5f;
                TileRect("E3B38F",0,.024f,0,w+.3f,d+.3f);
                Box("522C30",0,4.53f,0,w+.39f,.25f,d+.39f,true);
                for(int n=-6;n<=6;n++)
                    Box(Teak,n*w/14,4.385f,0,.106f,.161f,d+.2f);
                foreach(var k in Sides){
                    TileRect(Sea16,k*(hx-.63f),.029f,0,.177f,d);
                    TileRect(Sea16,0,.028f,k*(hz-.63f),w,.177f);
                    Box(Cedar,k*hx,4.11f,0,.31f,.49f,d+.25f);
                    Box(Teak,0,4.11f,k*hz,w+.33f,.51f,.36f);
                    for(int j=-1;j<=1;j++)
                        Pendant(j*w*.31f,4.35f,k*hz*.69f);
                    for(int j=-5;j<=5;j++)
                        Box(j%2==0?Gold:Sand,j*w*.087f,4.13f,k*(hz+.18f),.193f,.193f,.043f,false,0,0,45);
                    foreach(int t in Sides){
                        Column16(k*hx,t*hz,4.24f);
                        Beam(Cedar,V(k*hx,2.94f,t*hz),V(k*(hx-1.12f),4.16f,t*hz),.19f,.19f);
                        Beam(Cedar,V(k*hx,2.94f,t*hz),V(k*hx,4.16f,t*(hz-1.12f)),.19f,.19f);
                    }
                }
                DistrictSign(title,0,3.54f,-hz-.12f,7.69f,1.19f,Sea16,Gold);
                Box(Iron16,0,4.898f,0,w-.25f,.72f,d-.25f);
                for(int i=0;i<3;i++){
                    Box(i==2?Butter:Honey,0,4.67f+i*.204f,0,w-.15f,.068f,d-.15f);
                }
                Hip16(hx+1.05f,hz+1.05f,5.16f,2.92f,roof);
            }
            void Hall16(int s)
            {
                Set16(s<0?"West base station":"Eastern terminus",59*s,-29,90*s);
                Pavilion16(14,12,s<0?Roof16:Iron16,s<0?"WEST    SKYCAB":"EAST    SKYCAB");
                foreach(int k in Sides){
                    float x=k*4.71f;
                    Box(Sand,x,1.79f,5.95f,4.5f,3.58f,.39f,true);
                    Box(Sea16,x,1.942f,5.71f,4.28f,2.57f,.233f);
                    for(int j=0;j<=3;j++)
                        Box(j==1?Ice:Glass,x+(j-1.5f),1.938f,5.55f,.9f,2.17f,.099f);
                    Box(Cedar,x,.638f,5.58f,4.43f,.138f,.71f);
                    Box(Sea16,6.93f*k,1.65f,3.5f,.38f,3.3f,4.9f,true);
                    for(int j=0;j<8;j++)
                        Box(Honey,6.93f*k,2.159f,1.69f+j*.492f,.54f,2.26f,.117f);
                    Box(Sand,x,.55f,3.31f,3.91f,1.1f,1.15f,true);
                    Box(Teak,x,1.129f,3.31f,4.04f,.139f,1.41f);
                    Box(Sea16,x,.614f,2.709f,3.614f,.736f,.08f);
                    Label(k<0?"TICKETS":"ARRIVALS",x,.614f,2.637f,2.31f,.417f,Chalk);
                    Box(Dark16,x,1.25f,3.31f,.66f,.072f,.42f);
                    Box(Iron16,x,1.534f,3.32f,.593f,.409f,.118f,false,13);
                    Box(Ice,x,1.546f,3.251f,.534f,.36f,.029f,false,13);
                    // Leave both cabin axes (x = +/-2.9 in this local frame) clear.
                    for(int j=0;j<4;j++){
                        float z=-4.3f+j*.995f;
                        Box(Iron16,5.99f*k,.284f,z,1.02f,.568f,.874f,true);
                        Box(j%2==0?Clay:Honey,6.39f*k,.851f,z,.20f,.897f,.875f,false,0,0,-6*k);
                        Box(j%2==0?Clay:Honey,5.97f*k,.551f,z,1.04f,.175f,.87f);
                    }
                }
                DistrictSign("LANGKAWI",0,3.561f,5.95f,6.32f,1.11f,Iron16,Gold);
            }
            void Terrace16(int s)
            {
                Set16(s<0?"Rainforest café":"Mountain café",57*s,46);
                Pavilion16(15.5f,11.5f,s<0?Iron16:Roof16,s<0?"KOPI  LANGIT":"PEAK  CAFE");
                foreach(int k in Sides){
                    Planter(k*5.5f,-5.63f);
                    Box(Teak,5*k,.565f,1.915f,4.71f,1.13f,1.48f,true);
                    Box(Sand,5*k,1.15f,1.915f,4.855f,.16f,1.571f);
                    Box(Sea16,5*k,.531f,1.15f,4.44f,.783f,.095f);
                    Label("KOPI",5*k,.53f,1.092f,2.11f,.42f,Ivory);
                    Box(Cedar,5*k,1.69f,5.49f,5.63f,3.38f,.65f,true);
                    Box("522C30",5*k,1.79f,5.15f,5.32f,2.66f,.11f);
                    for(int i=0;i<3;i++){
                        Box(Teak,5*k,.99f+i*.81f,4.94f,5.68f,.144f,.61f);
                        for(int j=-3;j<=3;j++){
                            float x=5*k+.664f*j,y=1.334f+i*.81f;
                            Box((i+j)%2==0?"D7854C":Jade,x,y,4.954f,.466f,.533f,.308f);
                            Box(Gold,x,y,4.788f,.26f,.181f,.033f);
                        }
                    }
                    Kiosk16(k*5,-9.4f,k<0?Sea16:Roof16);
                }
            }
            void Kiosk16(float x,float z,string color)
            {
                Tube(Iron16,x,1.75f,z,.125f,3.45f);
                Tube(Cedar,x,.48f,z,.518f,.96f);
                Tube(Teak,x,.966f,z,2.419f,.164f);
                Solid("Round table",x,.558f,z,2.07f,1.116f,2.07f);
                Vector3 Rib(int i,float r)=>V(x+r*Sin(i*PI/6),3.839f-r*.34f,z+r*Cos(i*PI/6));
                for(int j=0;j<12;j++){
                    string hue=j%2==0?Ivory:color;
                    Vector3 p=Rib(j,2.57f),q=Rib(j+1,2.57f);
                    foreach(int s in Sides)
                        Face(hue,Rib(j,.021f),Rib(j+1,.021f),q,p,s*Vector3.up);
                    Beam(Cedar,Rib(j,.05f)-.089f*Vector3.up,p,.049f,.049f);
                    Beam(hue,p,q,.113f,.171f);
                }
                Tube(Butter,x,3.83f,z,.251f,.215f);
                foreach(var s in Sides){
                    Tube(color,x+1.59f*s,.285f,z,.73f,.57f);
                    Tube(Honey,x+1.59f*s,.579f,z,.781f,.09f);
                    Solid("Stool",x+1.59f*s,.31f,z,.65f,.62f,.65f);
                }
            }
            void Lookout16()
            {
                Set16("Eagle lookout",55,10,90);
                Tube("D88B52",0,.001f,0,17,.048f);
                Tube(Sea16,0,.019f,0,12.218f,.024f);
                Tube(Honey,0,.027f,0,11.786f,.018f);
                // Eight brass compass points and low benches. The open quarters
                // let a runner enter and leave on either axis.
                for(int i=0;i<8;i++){
                    float a=i*PI/4;
                    Vector3 P(float r,float offset=0)
                        =>V(Sin(a+offset)*r,.044f,Cos(a+offset)*r);
                    Face(Gold,P(1),P(2.1f,.219f),P(i%2==0?5.15f:3.81f),P(2.1f,-.219f),Vector3.up);
                    if(i%2==0)continue;
                    Vector3 A=P(7.51f,-.298f),B=P(7.51f,.298f);
                    Beam(Iron16,A+Vector3.up*.46f,B+Vector3.up*.46f,.937f,.937f);
                    Solid("Viewing bench",(A+B)*.5f+.503f*Vector3.up,
                        V(.937f,1.006f,(A-B).magnitude),Quaternion.LookRotation(B-A));
                    Beam(Honey,A+Vector3.up*.96f,B+Vector3.up*.96f,.94f,.174f);
                }
                // Timber eagle at the eastern edge of the rosette. The wings
                // frame the view back to the pylon, high above head height.
                Tube(Iron16,0,1.045f,2.6f,2.95f,2.09f);
                Tube(Gold,0,2.091f,2.6f,3.11f,.155f);
                Solid("Eagle plinth",0,1.082f,2.6f,2.675f,2.164f,2.675f);
                Label("LANGKAWI",0,1.061f,1.101f,1.758f,.382f,Gold);
                Round(Cedar,0,2.47f,2.69f,1.7f,.97f,1.72f);
                Round("D7854C",0,3.48f,2.53f,1.9f,2.35f,2.5f);
                Round(Ivory,0,4.62f,1.88f,1.48f,1.76f,1.55f);
                Round(Chalk,0,5.2f,1.51f,1.34f,1.18f,1.46f);
                Round(Saffron16,0,5.02f,.71f,.78f,.52f,.97f);
                Beam(Butter,V(0,5.05f,.452f),V(0,4.69f,.337f),.268f,.31f);
                foreach(int s in Sides){
                    Round(Dark16,s*.51f,5.27f,1.141f,.218f,.208f,.211f);
                    Beam(Ivory,V(.18f*s,5.55f,.926f),V(.75f*s,5.43f,1.37f),.112f,.123f);
                    Beam(Teak,V(.66f*s,4.04f,2.42f),V(3.45f*s,5.3f,2.64f),.79f,.681f);
                    Beam("D7854C",V(3.45f*s,5.3f,2.64f),V(6.56f*s,5.56f,2.71f),.59f,.59f);
                    for(int f=0;f<11;f++){
                        float u=f/10f;
                        var p=V((.69f+4.919f*u)*s,4.12f+1.37f*Sin(1.63f*u),2.61f);
                        var q=p+V(s*(.93f+1.669f*u),u*2.52f-1.393f,1.211f);
                        Beam(f<5?"D88B52":"71392E",p,q,.61f,.497f);
                        Beam(f<5?Cedar:Dark16,Vector3.Lerp(p,q,.71f),q,.57f,.519f);
                    }
                }
            }
        }
    }
}
