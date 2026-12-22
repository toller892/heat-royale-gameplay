using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal static class Villas18
    {
        internal static void Build(Transform parent)=>MarketWorld.LagoonVillage18(parent);
    }

    public static partial class MarketWorld
    {
        internal static void LagoonVillage18(Transform parent)=>new District(parent,13).TideVillage18();

        sealed partial class District
        {
            const string Seafoam18="5FDEBF",Tide18="086578",Lagoon18="02465A",Nut18="69312A",
                Pine18="DB904B",Sun18="FFD067",Linen18="FFF0C9",Tamarind18="A24931";

            // Z is the local shop depth. The marked stair buildings all face west.
            internal void TideVillage18()
            {
                root.name="Semporna | island lodges";
                string[] signs={"TUNA CLUB","REEF CAFE","SUNSET LODGE","COCO ICE",
                                "BOAT HOUSE","MABUL INN","CORAL POST","DIVE SUPPLY"};
                string[] colors={"BD432D","16867B","DF7137","098E91","2774A0","C85435","008583","CF654B"};
                int i=0;
                foreach(int x in new[]{-58,-38})foreach(int z in new[]{-31,-11,11,31}){
                    Frame13(signs[i],x,z,x==-58?-90:90);
                    bool stair=x==-38&&Abs(z)==11;
                    VillageHut18(i,colors[i],signs[i],stair);
                    i++;
                }
                Frame13("Mabul landing • timber and sails",-36,0,90);
                ArrivalArch18();
                BatchVilla18("Mabul | painted board and clay");
                i=0;
                foreach(int z in new[]{-30,-10,10,30}){
                    Frame13("Kapalai | pool villa "+(i+1),46,z,90);
                    Jetty18(16,17);
                    ResortHut18(i,Abs(z)==30);
                    i++;
                }
                foreach(int s in Sides){
                    Frame13(s<0?"Kapalai | reef bar":"Kapalai | boat club",65.25f,s*21,90);
                    Jetty18(10,7.5f);
                    Cabana18(s);
                }
                BatchVilla18("Kapalai | alang roofs and jetties");
            }

            void BatchVilla18(string name)
            {
                var grouped=Art.Group(root,name);
                foreach(var pair in surfaces)pair.Value.Finish(grouped,pair.Key);
                surfaces.Clear();
                Art.Batch(grouped,true);
                SkyBridge16.Finish17(grouped,1);
            }

            void Jetty18(int width,float depth)
            {
                float w=width*.5f,d=depth*.5f;
                Solid("Water villa deck",0,-.15f,0,width,.30f,depth);
                Box(Nut18,0,-.214f,0,width,.195f,depth);
                string[] boards={"DD9056","D7854C","D88B52","EDA767"};
                int strips=RoundToInt(3*depth);
                float step=depth/strips;
                // Draw the bevels, but keep one continuous collision plane.
                for(int i=0;i<strips;i++) {
                    float z=-d+(i+.5f)*step;
                    float cut=R(-.69f,.69f)*w;
                    Box(boards[random.Next(4)],(cut-w)*.5f,-.062f,z,w+cut-.008f,.124f,step-.005f);
                    Box(boards[random.Next(4)],(cut+w)*.5f,-.062f,z,w-cut-.008f,.124f,step-.005f);
                }
                foreach(int side in Sides){
                    float x=side*(w-.16f);
                    Box(Teak,x,.001f,0,.23f,.021f,depth);
                    Box(Nut18,x,-.36f,0,.39f,.43f,depth);
                    Box(Pine18,0,-.26f,(d-.08f)*side,width,.29f,.16f);
                    int divs=depth>12?5:3;
                    for(int i=0;i<=divs;i++){
                        float z=Lerp(.46f-d,d-.46f,(float)i/divs);
                        float h=i==0||i==divs?.73f:.57f;
                        foreach(float px in new[]{x,x*.33f}){
                            Tube(Nut18,px,-2.24f,z,.38f,4.42f);
                            Tube(Lagoon18,px,-1.67f,z,.41f,.52f);
                            Beam(Nut18,V(px,-1.51f,z),V(px-1.22f*side,-.31f,z),.15f,.15f);
                        }
                        // Through-routes between villas are flush. Keep their
                        // supports below the boards; only the outer decks have bollards.
                        if(width==16)continue;
                        Solid("Jetty bollard",x,h*.5f,z,.28f,h+.08f,.28f);
                        Tube(Teak,x,h*.5f,z,.289f,h);
                        Tube(Nut18,x,h,z,.322f,.127f);
                        Tube(Sun18,x,h-.11f,z,.315f,.046f);
                        if(i==0||i==divs){
                            Tube(Linen18,x,h+.136f,z,.23f,.166f);
                            Tube(Lagoon18,x,h+.229f,z,.35f,.079f);
                        }
                    }
                }
            }

            // Plank walls with an actual gap above each shutter sill.
            void WindowWall18(float x,float z,float lo,float w,string paint,bool side)
            {
                float t=Sign(side?x:z);
                void Piece(string c,float offset,float y,float length,float height,float d,float inset=0,bool solid=false)
                {
                    if(side)Box(c,x+t*inset,lo+y,z+offset,d,height,length,solid);
                    else Box(c,x+offset,lo+y,z+t*inset,length,height,d,solid);
                }
                Piece(paint,0,.47f,w,.94f,.16f,0,true);
                Piece(Nut18,0,.114f,w,.173f,.194f);
                Piece(Nut18,0,.96f,w+.055f,.098f,.36f,0,true);
                Piece(paint,0,2.899f,w,.69f,.17f,0,true);
                for(int i=0;i<5;i++)Piece("773A31",0,.18f+i*.169f,w,.019f,.183f);
                Piece(Linen18,0,2.56f,w,.114f,.21f);
                foreach(int s in Sides){
                    float hw=w*.5f;
                    Piece(paint,(hw-.21f)*s,1.75f,.42f,1.6f,.167f,0,true);
                    Piece(Teak,(hw-.407f)*s,1.76f,.145f,1.61f,.21f);
                    Piece(Tide18,(hw-.187f)*s,1.73f,.47f,1.44f,.093f,.124f);
                    for(int j=0;j<7;j++)Piece(Seafoam18,(hw-.187f)*s,1.16f+.189f*j,.416f,.11f,.08f,.188f);
                }
            }

            void Timber18(float x,float z,float ht,string trim)
            {
                Box(Nut18,x,ht*.5f,z,.28f,ht,.28f,true);
                Box(trim,x,.374f,z,.367f,.748f,.367f);
                Box(Sun18,x,.734f,z,.376f,.065f,.376f);
                Box(Teak,x,ht-.356f,z,.337f,.268f,.337f);
                Box(trim,x,ht-.19f,z,.451f,.114f,.451f);
            }

            void VillageHut18(int i,string paint,string name,bool stair)
            {
                float ht=stair?6.82f:3.46f;
                bool cafe=i==1||i==3||i==7;
                float w=5.53f;
                // Flush with the island surface. Interiors have two exits on the east-west lane.
                TileRect("CC9179",0,.026f,0,2*w,9.4f);
                for(int n=0;n<24;n++)TileRect(Nut18,0,.028f,-4.56f+.392f*n,2*w,.016f);
                foreach(int s in Sides){
                    for(int j=-1;j<=1;j++){
                        Timber18(w*s,4.68f*j,ht,paint);
                        if(j!=0){
                            if(!cafe||s<0||j==1) WindowWall18(w*s,j*2.34f,0,4.55f,paint,true);
                            if(stair&&s<0)WindowWall18(w*s,j*2.34f,3.6f,4.55f,paint,true);
                        }
                    }
                    Timber18(1.77f*s,-4.68f,ht,paint);
                    Timber18(1.77f*s,4.68f,ht,paint);
                    if(!cafe&&(!stair||s<0))WindowWall18(3.65f*s,-4.68f,0,3.74f,paint,false);
                    WindowWall18(3.65f*s,4.68f,0,3.74f,paint,false);
                    Box(Nut18,0,3.23f,4.68f*s,11.42f,.345f,.298f);
                    Box(Nut18,w*s,3.23f,0,.294f,.32f,9.49f);
                    if(stair){
                        Box(Nut18,0,6.68f,s*4.68f,11.42f,.32f,.289f);
                        for(int j=-5;j<=5;j++){
                            if(s<0&&j>2)continue;
                            Box(paint,j*.94f,4.006f,s*4.68f,.924f,.856f,.138f);
                            Box(Linen18,j*.94f,4.448f,s*4.68f,.939f,.083f,.173f);
                        }
                        Box(Nut18,s<0?-1.41f:0,4.02f,s*4.68f,s<0?7.57f:10.36f,.87f,.176f,true);
                    }
                }
                if(stair)Mezzanine18(paint);
                else Solid("Timber ceiling",0,3.415f,0,11.15f,.19f,9.5f);
                // Corrugated zinc sheets, decorated bargeboards, vented timber gables.
                bool blue=i==0||i==2||i==5||i==7;
                string zinc=blue?"177685":Clay;
                float height=i%2==0?2.15f:1.67f;
                foreach(int s in Sides){
                    float x=6.33f*s;
                    Box(zinc,x*.5f,ht+height*.5f,0,Sqrt(6.33f*6.33f+height*height),.189f,11.9f,false,0,0,-s*Atan2(height,6.33f)*Rad2Deg);
                    for(int j=-14;j<=14;j++){
                        float z=j*.407f;
                        Beam(blue?"208E97":"E4713E",V(0,ht+height+.092f,z),V(x,ht+.092f,z),.058f,.049f);
                    }
                    Box(Nut18,x,ht-.03f,0,.176f,.298f,11.93f);
                    Box(Linen18,x,ht+.011f,0,.187f,.084f,11.98f);
                    foreach(int k in Sides){
                        float z=k*6.015f;
                        Beam(Linen18,V(0,ht+height,z),V(x,ht,z),.21f,.194f);
                        Beam(Nut18,V(0,ht+height-.195f,z),V(x,ht-.195f,z),.113f,.185f);
                    }
                    for(int j=0;j<=11;j++){
                        float y=height*(j+.5f)/12f;
                        Box(j%2==0?paint:Teak,0,ht+y-.05f,s*4.71f,11.37f*(1-y/height),height/12f+.009f,.121f);
                    }
                    Box(Nut18,0,ht+.54f,s*4.79f,1.53f,.57f,.127f);
                    for(int j=0;j<4;j++)Box(Sand,0,ht+.321f+j*.146f,s*4.88f,1.48f,.062f,.077f,false,s*22);
                }
                Box(blue?Lagoon18:Tamarind18,0,ht+height+.099f,0,.289f,.235f,12.21f);
                for(int n=-7;n<=7;n++){
                    float x=n*.76f;
                    string c=(n&1)==0?Linen18:paint;
                    Box(c,x,3.023f,-5.603f,.762f,.092f,1.67f,false,-16);
                    Box(c,x,2.687f,-6.38f,.762f,.208f,.077f);
                }
                DistrictSign(name,0,3.49f,-6.184f,6.79f,.968f,Lagoon18,Sun18);
                foreach(int s in Sides){
                    if(!stair||s<0)Pendant(s*3.4f,3.26f,-5.107f);
                    if(stair&&s==1)continue;
                    if(cafe)FruitStall18(s,i);
                    else if(s<0)Supply18(-3.61f,2.53f,paint);
                    else Sofa18(3.61f,-2.98f,0,paint);
                }
                if(!cafe)Ring18(-3.58f,1.69f,-4.95f);
            }

            void Mezzanine18(string color)
            {
                // Keep the entire stair flight clear of the upper shelf.
                Box(Teak,-1.05f,3.44f,0,8.9f,.32f,9.6f,true);
                Box(Teak,4.6f,3.44f,3.2f,2.4f,.32f,3.2f,true);
                for(int j=0;j<27;j++)TileRect(Nut18,-1.05f,3.608f,-4.73f+j*.36f,8.9f,.018f);
                var rot=Quaternion.Euler(-Atan2(3.6f,6.4f)*Rad2Deg,0,0);
                Solid("Stair • lodge",V(4.6f,1.8f,-1.6f)-rot*Vector3.up*.105f,V(2.38f,.21f,Sqrt(6.4f*6.4f+3.6f*3.6f)),rot);
                Solid("Stair • back",4.6f,1.64f,1.625f,2.32f,3.28f,.04f);
                for(int j=0;j<18;j++){
                    float y=.2f*(j+.5f),z=-4.8f+(j+.5f)*6.4f/18;
                    Box(Nut18,4.6f,y*.5f,z,2.31f,y,.36f);
                    Box(Honey,4.6f,y,z,2.34f,.057f,.374f);
                    Box(color,4.6f,y+.031f,z,1.62f,.025f,.367f);
                    Box(Sun18,4.6f,y+.059f,z-.165f,1.66f,.024f,.037f);
                    Solid("Lodge stair stringer",3.425f,y*.5f,z,.113f,y,.352f);
                }
                for(int j=0;j<9;j++){
                    float y=.45f*j,z=-4.8f+.8f*j;
                    Box(Teak,3.443f,y+.456f,z,.109f,.915f,.109f);
                }
                Beam(Nut18,V(3.443f,.899f,-4.8f),V(3.443f,4.499f,1.6f),.133f,.133f);
                Sofa18(-3.78f,-2.31f,3.6f,color);
            }
            // Layered nipah leaves over a hipped timber frame. Alternating overlap,
            // broken eaves and a separate ridge cap keep the silhouette readable
            // from the arrival camera all the way to the waterline.
            void PalmRoof18(float y,float width,float length,float rise,string trim)
            {
                float ridge=Max(.38f,length-width*.62f);
                string[] fibers={"EDBA65","E4A354","D9944D","C57C40","EEB45D","DE9A4A"};
                foreach(int a in Sides){
                    Beam(Nut18,V(-width*a,y,length*a),V(0,y+rise,ridge*a),.213f,.194f);
                    Beam(Nut18,V(width*a,y,length*a),V(0,y+rise,ridge*a),.213f,.194f);
                    Box(Nut18,width*a,y-.087f,0,.173f,.207f,length*2);
                    Box(trim,0,y-.129f,length*a,width*2,.165f,.172f);
                    for(int g=0;g<2;g++){
                        Vector3 Point(float u,float v){
                            float w=width*(1-v),d=length*(1-v)+ridge*v;
                            return g==0?V(w*a,y+rise*v,d*u):V(w*u,y+rise*v,d*a);
                        }
                        Vector3 normal=g==0?V(a,.68f,0):V(0,.68f,a);
                        Face(Nut18,Point(-1,0),Point(1,0),Point(1,.999f),Point(-1,.999f),-normal);
                        Face("B56E35",Point(-1,0),Point(1,0),Point(1,.999f),Point(-1,.999f),normal);
                        for(int j=0;j<8;j++){
                            float v=j/8f;
                            float l=(Point(1,v)-Point(-1,v)).magnitude;
                            int fibersN=Max(3,RoundToInt(l/.25f));
                            for(int n=0;n<fibersN;n++){
                                float u=-1+2f*n/fibersN,u1=-1+2f*(n+1)/fibersN;
                                float low=v+R(-.021f,.002f),high=Min(1,v+.146f);
                                var outwards=normal.normalized*R(.082f,.134f);
                                var edge=Vector3.down*R(.03f,j==0?.26f:.113f);
                                var p=Point(u,low)+outwards+edge;
                                var q=Point(u1,low)+outwards+edge*.94f;
                                Vector3 top=Point(u,high),far=Point(u1,high);
                                Face(fibers[random.Next(fibers.Length)],p,q,far,top,normal);
                                Face("A36437",p,q,q+Vector3.down*.044f,p+Vector3.down*.046f,Vector3.down+normal*.55f);
                                if(j==0)Face("B07338",p,q,far,top,-normal);
                            }
                        }
                    }
                    // Upturned end finials frame the long roof from the jetty.
                    Beam(Nut18,V(0,y+rise,ridge*a),V(0,y+rise+.475f,(ridge+.77f)*a),.245f,.264f);
                    Tube(trim,0,y+rise+.609f,(ridge+.77f)*a,.162f,.417f);
                    Gem(Sun18,0,y+rise+.806f,(ridge+.77f)*a,.289f,.494f,.289f);
                }
                Box(Teak,0,y+rise+.021f,0,.413f,.28f,2*ridge+.19f);
                Box(Sun18,0,y+rise+.143f,0,.229f,.113f,2*ridge+.389f);
            }

            void ResortHut18(int i,bool stair)
            {
                float h=stair?6.83f:3.56f;
                string color=stair?Tide18:"128A73";
                float w=5.71f;
                foreach(int s in Sides){
                    Timber18(1.76f*s,-4.72f,h,color);
                    Timber18(1.76f*s,4.72f,h,color);
                    if(!stair||s<0)WindowWall18(s*3.74f,-4.72f,0,3.84f,Teak,false);
                    WindowWall18(s*3.74f,4.72f,0,3.84f,Teak,false);
                    for(int n=-1;n<=1;n++){
                        Timber18(w*s,n*4.72f,h,color);
                        if(n==0)continue;
                        if(stair||n==1)WindowWall18(w*s,n*2.36f,0,4.62f,Teak,true);
                        if(stair&&s<0)WindowWall18(w*s,n*2.36f,3.6f,4.62f,Teak,true);
                    }
                    Box(Nut18,s*w,h-.14f,0,.275f,.328f,11.31f);
                    Box(Nut18,0,h-.14f,s*4.72f,11.59f,.328f,.371f);
                    float col=6.93f*s;
                    foreach(int k in Sides){
                        Beam(Nut18,V(w*k,h-1.26f,4.72f*s),V(4.44f*k,h,4.72f*s),.178f,.191f);
                        Box(Nut18,w*k,1.619f,col,.249f,3.224f,.249f,true);
                        Box(Teak,w*k,.51f,col,.387f,1.02f,.387f);
                        Box(Sun18,w*k,1.001f,col,.414f,.079f,.414f);
                        if(!stair||k<0){
                            Box(Nut18,k*3.93f,1.05f,s*6.97f,3.64f,.134f,.141f);
                            Box(Teak,k*3.93f,.16f,s*6.97f,3.64f,.183f,.141f);
                            for(int j=0;j<=6;j++){
                                Box(k<0?color:LayWood18(i,j),k*(2.2f+.564f*j),.579f,s*6.97f,.102f,.905f,.115f);
                            }
                            Solid("Jetty rail",k*3.93f,.488f,s*6.97f,3.62f,.98f,.131f);
                            Pot18(k*2.56f,s*7.71f,k<0?Coral:Sun18);
                        }
                    }
                    // Shade the veranda independently of the taller main roof.
                    Box(Nut18,0,3.071f,col,11.84f,.218f,.272f);
                    if(stair){
                        for(int j=-6;j<=6;j++){
                            if(j>3&&s<0)continue;
                            float x=j*.96f;
                            Box(Teak,x,3.394f,s*6,.929f,.14f,2.64f,false,9.5f*s);
                            Box(Nut18,x,3.244f,s*7.229f,.948f,.285f,.124f);
                        }
                        for(int j=0;j<19;j++){
                            if(s<0&&j>14)continue;
                            Box(Teak,j*.59f-5.31f,4.09f,s*4.68f,.083f,1.02f,.093f);
                        }
                        Box(Nut18,s<0?-1.16f:0,4.58f,s*4.68f,s<0?8.818f:11.39f,.146f,.166f);
                        Solid("Resort rail",s<0?-1.16f:0,4.01f,s*4.68f,s<0?8.818f:11.39f,.85f,.128f);
                        Box(Nut18,5.65f,4.1f,0,.24f,1,9.12f,true);
                    }else{
                        Beam(Teak,V(-5.66f,3.1f,col),V(5.66f,3.1f,col),.164f,.169f);
                        Box(Nut18,w*s,.486f,-2.36f,.163f,.96f,4.55f,true);
                    }
                    foreach(int k in Sides){
                        Pendant(k*1.984f,3.15f,6.856f*s);
                    }
                    Box(Tide18,0,3.142f,7.114f*s,2.716f,.713f,.147f);
                    Box(Sun18,0,2.809f,7.114f*s,2.739f,.058f,.164f);
                    Label("REEF  0"+(i+1),0,3.154f,s*7.203f,2.139f,.41f,Linen18,s==-1?0:180);
                }
                if(stair)Mezzanine18(color);
                else Solid("Villa rafters",0,3.476f,0,11.32f,.178f,13.6f);
                PalmRoof18(h,6.61f,stair?5.58f:7.54f,stair?3.38f:4.22f,color);
                Ring18(-4.15f,.83f,-7.132f);
                Sofa18(-3.682f,2.847f,0,i==1?Sea:Orange);
                if(!stair)Supply18(3.54f,2.85f,color);
                Pot18(-4.61f,-3.37f,Coral);
                Pendant(0,3.262f,0);
                TileRect(Lagoon18,0,.012f,0,3.61f,3.61f);
                TileRect(Seafoam18,0,.015f,0,3.47f,3.47f);
                TileRect(color,0,.019f,0,3.34f,3.34f);
                TileRect(Sun18,0,.024f,0,1.72f,1.72f,45);
                TileRect(Lagoon18,0,.029f,0,1.46f,1.46f,45);
                TileRect(Seafoam18,0,.033f,0,1.018f,1.018f,45);
                TileRect(Linen18,0,.036f,0,.68f,.68f,45);
            }
            string LayWood18(int i,int j)=>(i+j)%2==0?Teak:Honey;

            void Cabana18(int sign)
            {
                foreach(int x in Sides){
                    foreach(int z in Sides){
                        Timber18(x*3.96f,z*3.02f,3.15f,sign<0?Jade:Clay);
                        Beam(Nut18,V(3.96f*x,2.161f,z*3.02f),V(2.94f*x,3.099f,z*3.02f),.157f,.17f);
                    }
                    Box(Teak,3.96f*x,.469f,0,.208f,.938f,5.89f,true);
                    Box(Honey,3.96f*x,.97f,0,.312f,.1f,5.92f);
                    Box(Nut18,0,3.074f,3.02f*x,8.1f,.223f,.25f);
                    if(sign==x)FruitStall18(x,4);
                    Pot18(3.28f*x,2.14f,Coral);
                }
                DistrictSign(sign<0?"COCO BAR":"SEA SPORTS",0,2.874f,-3.15f,5.87f,.741f,Lagoon18,Sun18);
                Solid("Timber ceiling",0,3.115f,0,7.89f,.17f,6.24f);
                PalmRoof18(3.21f,4.55f,4.22f,2.4f,Sea);
            }

            void Sofa18(float x,float z,float y,string cushion)
            {
                Box(Nut18,x,y+.225f,z,2.57f,.43f,1.45f,true);
                Box(Linen18,x,y+.45f,z,2.523f,.172f,1.367f);
                Box(cushion,x,y+.73f,z+.592f,2.612f,.58f,.213f,false,8);
                foreach(int k in Sides){
                    Box(Teak,x+1.258f*k,y+.476f,z,.126f,.716f,1.49f);
                    Box(k<0?Sun18:Seafoam18,x+.64f*k,y+.769f,z+.314f,.6f,.45f,.21f,false,12,0,k*12);
                }
            }
            void Supply18(float x,float z,string paint)
            {
                Box(Nut18,x,.44f,z,2.47f,.88f,.98f,true);
                Box(Honey,x,.95f,z,2.55f,.147f,1.087f);
                for(int i=-2;i<=2;i++){
                    float px=x+i*.438f;
                    Tube((i&1)==0?paint:Sun18,px,1.394f,z,.341f,.715f);
                    Tube(Lagoon18,px,1.246f,z,.359f,.079f);
                    Tube(Lagoon18,px,1.609f,z,.359f,.079f);
                    Tube(Ink,px,1.797f,z,.142f,.136f);
                    Box(Coral,px,1.895f,z,.258f,.058f,.118f);
                }
            }
            void FruitStall18(int s,int i)
            {
                float x=s*(i==4?2.69f:3.686f),z=i==4?-.492f:-3.647f,w=i==4?1.88f:3.132f;
                Box(Nut18,x,.44f,z,w,.88f,1.102f,true);
                Box(Teak,x,.897f,z,w+.17f,.13f,1.26f);
                for(int j=-2;j<=2;j++){
                    float u=x+j*w/5;
                    Box(j%2==0?Jade:Ivory,u,.48f,z-.566f,w/5-.024f,.674f,.072f);
                    for(int n=0;n<3;n++)Gem((j+n+i)%3==0?Orange:j%2==0?Lime:Gold,
                        u+R(-.05f,.05f),1.135f+(n==2?.23f:0),z+(n==2?0:n*.391f-.195f),.399f,.416f,.384f);
                }
            }
            void Pot18(float x,float z,string flower)
            {
                Tube(Tamarind18,x,.305f,z,.58f,.61f);
                Tube(Honey,x,.585f,z,.68f,.124f);
                Tube(Nut18,x,.649f,z,.521f,.017f);
                for(int j=0;j<12;j++){
                    float a=j*2.399f;
                    var side=V(Cos(a),0,Sin(a));
                    var p=V(x,.639f,z);
                    var out1=p+side*R(.31f,.53f)+Vector3.up*R(.51f,.89f);
                    var mid=Vector3.Lerp(p,out1,.54f)+Vector3.up*.14f;
                    var tangent=V(-side.z,0,side.x)*.125f;
                    var c=j%2==0?Pine:Leaf;
                    Face(c,p,mid-tangent,out1,mid+tangent,Vector3.up-side);
                    Face(c,p,mid-tangent,out1,mid+tangent,side-Vector3.up);
                    if(j%3==0)Flower(out1.x,out1.y,out1.z,flower,.332f);
                }
            }
            void Ring18(float x,float y,float z)
            {
                Vector3 Pt(int n)=>V(x+Cos(n*PI/12)*.482f,y+Sin(n*PI/12)*.482f,z);
                for(int i=0;i<24;i++)Beam(i%6<2?Linen18:Coral,Pt(i),Pt(i+1),.172f,.175f);
            }

            void ArrivalArch18()
            {
                foreach(int s in Sides){
                    float x=5.15f*s;
                    Box(Nut18,x,3.04f,0,.587f,6.08f,.582f,true);
                    Box(Lagoon18,x,.783f,0,.847f,1.566f,.856f,true);
                    Box(Tide18,x,2.821f,0,.64f,2.51f,.642f);
                    Box(Linen18,x,4.036f,0,.675f,.081f,.713f);
                    Box(Sun18,x,1.565f,0,.862f,.131f,.87f);
                    for(int k=0;k<3;k++)
                        Box(k==1?Coral:Sun18,x,2.472f+.485f*k,-.329f,.27f,.27f,.063f,false,0,0,45);
                    Beam(Teak,V(x,3.823f,0),V(4.12f*s,4.94f,0),.223f,.222f);
                    Beam(Teak,V(x,4.04f,0),V(6.11f*s,5.01f,0),.205f,.206f);
                    GroupCarving18(s);
                    Pendant(s*4.113f,4.685f,0);
                    Pot18(x+.848f*s,-.43f,Coral);
                }
                // The adjoining north stair lands at world z=6.4. End the
                // lintel at the outer edge of the columns, before the landing.
                Box(Nut18,0,4.922f,0,11.01f,.461f,.583f,true);
                Box(Seafoam18,0,4.816f,-.326f,10.941f,.082f,.122f);
                DistrictSign("SEMPORNA",0,5.695f,0,10.24f,1.706f,Lagoon18,Sun18);
                Box(Tide18,0,4.789f,-.359f,4.345f,.622f,.154f);
                Label("MABUL   LANDING",0,4.777f,-.465f,3.68f,.338f,Linen18);
                foreach(int s in Sides){
                    Box(Tamarind18,0,6.715f,.501f*s,11.5f,.173f,1.194f,false,24*s);
                    Box(Sun18,0,6.485f,1.035f*s,11.66f,.085f,.112f);
                    Flag(2.41f*s,7.44f,0,s);
                }
                Box(Nut18,0,6.962f,0,11.72f,.164f,.209f);
            }
            void GroupCarving18(int side)
            {
                for(int j=0;j<4;j++){
                    float y=5.196f+.242f*j,x=(5.62f+.139f*j)*side;
                    Box(j%2==0?Coral:Tide18,x,y,0,.93f+.23f*j,.246f,.73f,false,0,0,7*side);
                    Box(Linen18,x+.337f*side,y+.103f,-.38f,.157f,.157f,.05f,false,0,0,45);
                }
            }
        }
    }
}
