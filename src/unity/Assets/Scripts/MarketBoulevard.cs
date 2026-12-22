using UnityEngine;

namespace HeatRoyale
{
    public static partial class MarketWorld
    {
        sealed partial class District
        {
            // Each concourse has independent ground routes through the centre,
            // past both flanks, and out to the delivery yards behind it.
            void Boulevard()
            {
                layer=Art.Group(root,"The outer loop");
                // Continue the streets beneath the distant tower blocks,
                // including the two diagonal approaches in the aerial view.
                Box(Asphalt,0,-.22f,0,222,.39f,222);
                foreach(int sign in Sides)
                {
                    for(int i=-6;i<=6;i++)
                    {
                        TileRect("9BB8B3",i*13.8f,-.011f,sign*96,11.8f,25.1f);
                        TileRect("9BB8B3",sign*96,-.012f,i*13.8f,25.1f,11.8f);
                    }
                }
                Sidewalk(0,51.5f,140,37);
                Sidewalk(0,-50,140,40);
                Sidewalk(-53,1.5f,34,63);
                Sidewalk(53,1.5f,34,63);
                foreach(int s in Sides)
                {
                    TileRect(Asphalt,s*39,-.004f,0,6,140);
                    TileRect(Asphalt,0,-.003f,s*37,140,6);
                    TileRect(Asphalt,s*17.55f,-.004f,51.5f,5.45f,37);
                    TileRect(Asphalt,s*17.55f,-.004f,-50,5.45f,40);
                    foreach(int d in Sides)
                    {
                        // Separate edge stripes leave clear gaps at intersections.
                        foreach(float x in new[]{0f,28f,-28f,56f,-56f})
                            TileRect(Gold,x,.004f,s*37+d*2.87f,x==0?29:Mathf.Abs(x)>38?27.7f:15.7f,.17f);
                        foreach(float z in new[]{0f,-55f,55f})
                        {
                            TileRect(Gold,s*39+d*2.87f,.004f,z,.17f,z==0?67.8f:29.8f);
                            if(z!=0)TileRect(Gold,s*17.55f+d*2.58f,.004f,z,.17f,29.8f);
                        }
                        for(int lane=-3;lane<=3;lane++)
                        {
                            TileRect(Ivory,d*39+lane*.711f,.008f,s*32.65f,.42f,1.73f);
                            TileRect(Ivory,d*21.7f,.008f,s*37+lane*.711f,1.98f,.42f);
                            TileRect(Ivory,d*34.9f,.008f,s*37+lane*.711f,1.67f,.42f);
                        }
                    }
                    for(int i=-13;i<=13;i++)
                    {
                        if(Mathf.Abs(Mathf.Abs(i)-7.5f)>.9f)
                        {
                            TileRect(Ivory,s*39,.007f,i*5,.12f,2.13f);
                            if(Mathf.Abs(i)>8)TileRect(Ivory,s*17.55f,.007f,i*5,.12f,2.13f);
                            if(Mathf.Abs(Mathf.Abs(i)-3.5f)>.8f)
                                TileRect(Ivory,i*5,.007f,s*37,2.13f,.12f);
                        }
                    }
                }
                TwinGate();
                SouthLine();
                OrchidPark();
                SparkCircuit();
                DepotYards();
                Wayfinding();
            }

            void Sidewalk(float x,float z,float w,float d)
            {
                int columns=Mathf.CeilToInt(w/2.65f),rows=Mathf.CeilToInt(d/2.65f);
                var stones=new[]{"EDB787","F6C692","ECC091","F0BC85","F8C898"};
                TileRect("D9996D",x,-.018f,z,w,d);
                for(int i=0;i<columns;i++)
                for(int j=0;j<rows;j++)
                {
                    float u=x-w*.5f+w*(i+.5f)/columns,v=z-d*.5f+d*(j+.5f)/rows;
                    TileRect(stones[random.Next(stones.Length)],u,-.012f,v,w/columns-.025f,d/rows-.025f);
                    if((i+j)%4==0)TileRect(Clay,u-.37f*w/columns,-.009f,v-.37f*d/rows,.125f,.125f,45);
                }
            }

            void Concourse(float x,float z,int w,int d,string edge,string tint)
            {
                TileRect(edge,x,.001f,z,w,d);
                for(int i=0;i<w;i++)
                for(int j=0;j<d;j++)
                {
                    float u=x+i-(w-1)*.5f,v=z+j-(d-1)*.5f;
                    bool trim=i==1||j==1||i==w-2||j==d-2;
                    TileRect(trim ? tint:(i+j)%2==0?Ivory:Chalk,u,.005f,v,.982f,.982f);
                    if(trim)TileRect(edge,u,.009f,v,.292f,.292f,45);
                }
            }

            // Face both the inner road and the outer footpath.
            void DistrictSign(string name,float x,float y,float z,float w,float h,string dark,string bright)
            {
                Box(dark,x,y,z,w,h,.42f,true);
                foreach(int s in Sides)
                {
                    Box(bright,x,y+s*h*.44f,z,w,.105f,.475f);
                    Box(bright,x+s*w*.455f,y,z,h*.29f,h*.29f,.463f,false,0,0,45);
                    Label(name,x,y,z+s*.228f,w*.77f,h*.60f,Chalk,s<0?0:180);
                }
            }
            void TwinGate()
            {
                layer=Art.Group(root,"Twin Gate | Glass arcade");
                Concourse(0,58,23,13,Ocean,Ice);
                Box(Ocean,0,4.6f,58,20,.36f,10,true);
                Box(Cloud,0,4.86f,58,20.38f,.16f,10.38f);
                Box(Glass,0,5.05f,58,19.27f,.25f,9.27f);
                for(int j=-4;j<=4;j++)
                {
                    Box(Ice,j*2,5.28f,58,1.81f,.28f,8.7f);
                    Box(Cloud,j*2,4.389f,58,.13f,.097f,8.54f);
                }
                foreach(int s in Sides)
                {
                    // The former skyline towers now meet the ground with
                    // real, solid plinths and a pedestrian passage between.
                    float x=5.416f*s;
                    Box(Ocean,x,3.12f,45,9.42f,6.24f,9.42f,true);
                    Solid("Tower",x,20.4f,45,7.9f,28.5f,7.9f);
                    Box(Cloud,x,6.2f,45,9.57f,.31f,9.57f);
                    Box(Cloud,x,.275f,45,9.49f,.55f,9.49f);
                    for(int i=-3;i<=3;i++)
                    foreach(int side in Sides)
                    {
                        var tint=i==0?Ice:Glass;
                        Box(tint,x+i*1.276f,2.158f,45+side*4.72f,1.135f,2.98f,.083f);
                        Box(tint,x+side*4.72f,2.158f,45+i*1.276f,.083f,2.98f,1.135f);
                        Box(Ice,x+i*1.276f,3.38f,45+side*4.77f,1.134f,.38f,.047f);
                        Box(Ice,x+side*4.77f,3.38f,45+i*1.276f,.047f,.38f,1.134f);
                    }
                    Box(Cloud,x,3.879f,45,9.66f,.224f,9.66f);
                    Box(Gold,x,4.024f,45,9.672f,.085f,9.672f);
                    Palm(13.2f*s,47.5f,7.4f,true);
                    Planter(12.92f*s,60);
                    foreach(int d in Sides)
                    {
                        float ax=s*9.18f,az=58+4.22f*d;
                        Box(Cloud,ax,2.3f,az,.684f,4.6f,.684f,true);
                        Box(Ocean,ax,.491f,az,.829f,.982f,.829f);
                        Box(Sea,ax,1.04f,az,.85f,.14f,.85f);
                        Beam(Cloud,V(ax,3.12f,az),V(ax-s*1.73f,4.48f,az),.251f,.237f);
                        Box(Ocean,s*5.21f,.657f,58+3.11f*d,4.26f,1.314f,1.29f,true);
                        Box(Sea,s*5.21f,.751f,58+3.11f*d,4.345f,.88f,1.334f);
                        Box(Ivory,s*5.21f,1.303f,58+3.11f*d,4.45f,.138f,1.41f);
                    }
                }
                DistrictSign("TWIN GATE",0,4.965f,40.041f,10.2f,1.69f,Deep,Gold);
                DistrictSign("ARCADE  88",0,3.75f,53.59f,8.5f,1.365f,Ocean,Ice);
                Rosette(0,.012f,58,2.25f,Ocean);
                // Solid observation tower at the bend of the boulevard.
                Tube(Ocean,-40.5f,.61f,30.9f,3.58f,1.22f);
                Tube(Gold,-40.5f,1.24f,30.9f,3.73f,.117f);
                Solid("Observation tower",-40.5f,10,30.9f,2.64f,20,2.64f);
                Solid("Observation plinth",-40.5f,.63f,30.9f,3.41f,1.26f,3.41f);
            }

            void SouthLine()
            {
                layer=Art.Group(root,"South line | Monorail interchange");
                Concourse(0,-52,24,14,Ink,Butter);
                Box(Deep,0,5.01f,-52,22,.465f,12,true);
                Box(Gold,0,5.24f,-52,22.43f,.19f,12.42f);
                Box(Cloud,0,5.442f,-52,22.49f,.184f,12.52f);
                Box(Ink,0,6.26f,-52,157,1.08f,2.82f,true);
                Box("A5D1D6",0,6.616f,-52,157,.633f,3.214f);
                Box(Coral,0,6.451f,-52,157,.222f,3.256f);
                Box(Cloud,0,7.01f,-52,157,.16f,3.483f);
                foreach(int s in Sides)
                {
                    foreach(float x in new[]{9f,24f,36f,46f,65f})
                    {
                        Box(Deep,x*s,2.96f,-52,1.23f,5.92f,1.663f,true);
                        Box(Glass,x*s,2.257f,-52,1.29f,4.514f,1.717f);
                        Box(Gold,x*s,.731f,-52,1.349f,.53f,1.789f);
                        foreach(int d in Sides)
                            Beam(Cloud,V(x*s,3.58f,-52),V(x*s+1.935f*d,5.875f,-52),.623f,1.285f);
                    }
                    foreach(int d in Sides)
                    {
                        float x=s*8.983f,z=-52+4.793f*d;
                        Box(Deep,x,2.423f,z,.68f,4.846f,.68f,true);
                        Box(Gold,x,.781f,z,.748f,1.562f,.73f);
                        float u=5.39f*s,v=-52+3.91f*d;
                        Box(Ink,u,.759f,v,3.18f,1.518f,1.18f,true);
                        Box(Coral,u,.729f,v,3.241f,1.12f,1.214f);
                        Box(Ivory,u,1.485f,v,3.287f,.157f,1.274f);
                        for(int i=-1;i<=1;i++)
                        {
                            Box(Deep,u+i*.889f,1.104f,v,.443f,.312f,1.225f);
                            Box(Citrus,u+i*.889f,1.122f,v,.251f,.095f,1.255f);
                        }
                    }
                    Planter(s*9,-61.3f);
                    Palm(s*12,-60.32f,6.928f,true);
                    DistrictSign("SOUTH LINE",0,4.038f,-52+s*5.66f,9.28f,1.587f,Deep,Gold);
                }
                for(int i=-3;i<=3;i++)
                    Box(Ivory,i*2.61f,4.719f,-52,.187f,.119f,10.22f);
                // Coupled elevated cars with raised roof vents and a continuous
                // dark window ribbon, visible from the market and both yards.
                for(int n=-1;n<=1;n++)
                {
                    float x=n*12.235f;
                    Box(Ink,x,7.265f,-52,12.231f,.495f,2.469f);
                    Box(Chalk,x,8.758f,-52,11.888f,2.924f,3.185f,true);
                    Box(Deep,x,8.975f,-52,11.931f,1.286f,3.224f);
                    Box(Glass,x,9.187f,-52,11.975f,.779f,3.257f);
                    Box(Coral,x,7.813f,-52,11.931f,.47f,3.234f);
                    Box(Orange,x,8.171f,-52,11.877f,.161f,3.245f);
                    Box(Sea,x,10.299f,-52,11.76f,.272f,3.263f);
                    Box(Cloud,x,10.526f,-52,6.49f,.204f,2.514f);
                    for(int j=-4;j<=4;j++)
                        Box(Ink,x+j*1.287f,8.981f,-52,.145f,1.342f,3.272f);
                    foreach(int d in Sides)
                    {
                        float a=x+d*3.321f;
                        Box(Coral,a,8.636f,-52,1.625f,2.593f,3.288f);
                        Box(Deep,a,9.034f,-52,1.308f,1.012f,3.321f);
                        Box(Coral,a,8.989f,-52,.092f,1.181f,3.359f);
                        if(n==d)Box(Gold,x+d*5.961f,8.125f,-52,.091f,.271f,2.27f);
                    }
                }
            }

            void OrchidPark()
            {
                layer=Art.Group(root,"Orchid Park | Pagoda gardens");
                TileRect(Pine,-52,-.001f,0,19,25);
                Concourse(-52,0,17,15,Pine,Orchid);
                Rosette(-52,.011f,0,2.6f,Raspberry);
                foreach(int s in Sides)
                {
                    foreach(int d in Sides)
                    {
                        float x=-52+7.28f*s,z=6.27f*d;
                        Tube(Burgundy,x,2.08f,z,.52f,4.16f);
                        Solid("Pagoda pillar",x,2.15f,z,.58f,4.3f,.58f);
                        Tube(Hibiscus,x,2.025f,z,.54f,2.77f);
                        foreach(float y in new[]{.63f,3.21f,3.99f})Tube(Gold,x,y,z,.643f,.14f);
                        Box(Crimson,x,3.81f,z,1.15f,.22f,1.15f);
                        Beam(Crimson,V(x,2.88f,z),V(x-1.349f*s,4.05f,z),.245f,.244f);
                        Beam(Crimson,V(x,2.88f,z),V(x,4.05f,z-1.349f*d),.245f,.244f);
                        Lantern(x-1.319f*s,3.12f,z,.395f);
                        Palm(-52+11.87f*s,9.64f*d,7.38f,true);
                        // Flower urns leave the central room open to all four paths.
                        float ax=-52+3.2f*s,az=2.1f*d;
                        Tube(Teak,ax,.649f,az,1.564f,1.298f);
                        Tube(Gold,ax,1.24f,az,1.76f,.244f);
                        Tube(Cocoa,ax,1.36f,az,1.56f,.061f);
                        Solid("Orchid urn",ax,.677f,az,1.42f,1.354f,1.42f);
                        for(int leaf=0;leaf<7;leaf++)
                        {
                            float a=leaf*Mathf.PI*2/7;
                            Gem(leaf%2==0?Leaf:Pine,ax+.415f*Mathf.Sin(a),1.499f,az+.415f*Mathf.Cos(a),
                                .681f,.57f,.65f);
                            Flower(ax+.496f*Mathf.Sin(a),1.78f+.092f*(leaf%3),az+.496f*Mathf.Cos(a),
                                leaf%2==0?Raspberry:Orchid,.44f);
                        }
                        Flower(ax,2.02f,az,Petal,.731f);
                    }
                    Box(Red,-52,4,s*6.27f,15.63f,.335f,.417f);
                    Box(Deep,-52+s*7.28f,4,0,.421f,.335f,13.32f);
                    DistrictSign("ORCHID PARK",-52,3.53f,s*6.26f,6.943f,1.19f,Burgundy,Gold);
                    Planter(-52+s*4.14f,9.57f);
                    Planter(-52+s*4.14f,-9.57f);
                    TileRect(Sand,-52,.004f,s*10,3.476f,5.2f);
                    TileRect(Butter,-52+s*1.65f,.006f,s*10,.14f,5.2f);
                }
                // Two nested roof tiers with upswept ridge tips.
                foreach(int tier in new[]{0,1})
                {
                    float y=4.21f+tier*1.97f,w=16.37f-tier*5.02f,d=14.33f-tier*5.02f;
                    Box(Burgundy,-52,y,0,w,.262f,d,true);
                    for(int i=0;i<7;i++)
                    {
                        Box(i%2==0?Jade:Deep,-52,y+.19f+i*.21f,0,w-i*.809f,.253f,d-i*.798f);
                        Box(Sea,-52,y+.21f+i*.21f,0,w+.084f-i*.809f,.077f,d+.092f-i*.798f);
                    }
                    foreach(int side in Sides)
                    foreach(int end in Sides)
                    {
                        var a=V(-52+side*(w*.5f-2.682f),y+1.53f,end*(d*.5f-2.69f));
                        var b=V(-52+side*(w*.5f-.38f),y+.44f,end*(d*.5f-.42f));
                        Beam(Gold,a,b,.183f,.18f);
                        Beam(Gold,b,b+V(side*.84f,.531f,end*.84f),.21f,.21f);
                    }
                }
                Tube(Gold,-52,8.166f,0,.259f,1.28f);
                Gem(Gold,-52,8.882f,0,1.12f,1.69f,1.12f);
                Tube(Gold,-52,9.822f,0,.156f,.62f);
            }

            void Flower(float x,float y,float z,string color,float size)
            {
                for(int i=0;i<5;i++)
                {
                    var r=Quaternion.Euler(0,i*72,0);
                    Prism(color,V(x,y,z)+r*V(0,.072f,.148f)*size,V(.318f,.167f,.506f)*size,
                        r*Quaternion.Euler(-24,0,0));
                }
                Tube(Citrus,x,y+size*.144f,z,.21f*size,.20f*size);
            }

            void SparkCircuit()
            {
                layer=Art.Group(root,"Spark Circuit | Rally pits");
                TileRect(Asphalt,51,-.001f,0,10,58);
                foreach(int s in Sides)
                {
                    for(int j=-18;j<=18;j++)
                        TileRect(j%2==0?Coral:Chalk,51+s*4.783f,.003f,j*1.558f,.475f,1.555f);
                    TileRect(Chalk,51+s*4.411f,.004f,0,.117f,58);
                    for(int i=0;i<6;i++)
                    {
                        float x=51+s*2.43f,z=i*9.23f-23.073f;
                        TileRect(Sand,x,.004f,z,2.981f,.105f);
                        TileRect(Sand,x+s*1.437f,.005f,z-.438f,.109f,.826f);
                    }
                    Box(Ink,51+4.79f*s,1.985f,0,.688f,3.97f,.935f,true);
                    Box(Coral,51+4.79f*s,1.36f,0,.722f,2.72f,.992f);
                    for(int j=0;j<3;j++)
                        Box(Ivory,51+4.79f*s,2.864f+j*.338f,0,.719f,.159f,.974f);
                    // Two compact racers leave a clear line along the centre.
                    Racer(51+s*2.57f,13.71f*s,s<0?Orange:Sea);
                }
                DistrictSign("SPARK CIRCUIT",51,4.704f,0,11.16f,1.673f,Ink,Coral);
                for(int i=0;i<14;i++)
                for(int j=0;j<3;j++)
                    TileRect((i+j)%2==0?Deep:Chalk,51+(i-6.5f)*.61f,.009f,(j-1)*.61f,.611f,.613f);
                Concourse(61,0,10,18,Ink,Coral);
                Box(Ink,61,4.257f,0,10,.44f,18,true);
                Box(Coral,61,4.581f,0,10.3f,.254f,18.3f);
                Box(Chalk,61,4.733f,0,10.44f,.102f,18.44f);
                for(int i=-4;i<=4;i++)
                {
                    Box(Glass,61,4.868f,i*1.813f,9.2f,.225f,1.661f);
                    Box(Cloud,61,4.021f,i*1.814f,8.75f,.123f,.177f);
                }
                foreach(int s in Sides)
                {
                    foreach(int d in Sides)
                    {
                        float x=61+4.334f*s,z=8.284f*d;
                        Box(Ink,x,2.114f,z,.671f,4.228f,.671f,true);
                        Box(Coral,x,1.156f,z,.724f,2.311f,.724f);
                        Box(Chalk,x,1.732f,z,.733f,.25f,.733f);
                        Beam(Ink,V(x,2.91f,z),V(x-s*1.316f,4.113f,z),.247f,.25f);
                    }
                    Racer(61,3.14f*s,s<0?Coral:Gold);
                    DistrictSign("PIT  08",61,3.53f,s*8.46f,5.69f,1.016f,Ink,Gold);
                    foreach(float anchor in new[]{57.7f,64.3f})
                    {
                        for(int i=0;i<5;i++)
                        {
                            Tube(Ink,anchor,i*.31f+.166f,3.21f*s,1.014f,.302f);
                            Tube(i%2==0?Deep:Coral,anchor,i*.31f+.16f,3.21f*s,1.035f,.109f);
                        }
                        Solid("Tire stack",anchor,.78f,3.21f*s,.993f,1.56f,.993f);
                    }
                }
            }

            void Racer(float x,float z,string paint)
            {
                Solid("Circuit racer",x,.64f,z,1.969f,1.28f,4.012f);
                Box(Ink,x,.302f,z,1.79f,.243f,4.182f);
                Box(paint,x,.627f,z,1.924f,.524f,4.02f);
                Box(Deep,x,1.099f,z+.244f,1.624f,.711f,1.421f);
                Box(Glass,x,1.112f,z-.513f,1.58f,.122f,1.154f,false,-31);
                Box(Glass,x,1.132f,z+1.19f,1.598f,.111f,.957f,false,39);
                Box(paint,x,1.476f,z+.31f,1.724f,.117f,1.019f);
                Box(Ink,x,.592f,z-2.023f,.744f,.215f,.055f);
                Box(Ink,x,1.345f,z+1.894f,2.28f,.102f,.478f);
                foreach(int d in Sides)
                {
                    Box(Cloud,x+.659f*d,.683f,z-2.017f,.477f,.137f,.081f);
                    Box(Hibiscus,x+.631f*d,.71f,z+2.017f,.486f,.165f,.091f);
                    Box(Chalk,x+.149f*d,.906f,z-1.525f,.204f,.043f,.865f);
                    Box(Ink,x+.789f*d,1.085f,z+1.886f,.065f,.488f,.311f);
                    Box(Glass,x+.815f*d,1.157f,z+.167f,.061f,.439f,1.311f);
                    Box(paint,x+.848f*d,1.166f,z+.329f,.079f,.537f,.098f);
                    foreach(int s in Sides)
                    {
                        Tube(Ink,x+.947f*d,.461f,z+1.334f*s,.884f,.365f,0,90);
                        Tube(Cloud,x+1.137f*d,.464f,z+1.334f*s,.601f,.032f,0,90);
                        Tube(Ocean,x+1.165f*d,.466f,z+1.334f*s,.396f,.036f,0,90);
                        Tube(Gold,x+1.195f*d,.468f,z+1.334f*s,.185f,.026f,0,90);
                    }
                }
            }

            void DepotYards()
            {
                layer=Art.Group(root,"Outer loop | Loading yards");
                foreach(int s in Sides)
                {
                    Stall(26*s,46,s<0?"BAKE LAB":"FIZZ",s<0?Gold:Petal,s<0?Teak:Burgundy);
                    Stall(26*s,-46,s<0?"ICE BAR":"MILK TEA",s<0?Sea:Honey,s<0?Jade:Teak);
                    Stall(64*s,22,s<0?"ORCHIDS":"BOOST",s<0?Orchid:Coral,s<0?Violet:Ink);
                    Stall(64*s,-22,s<0?"BLOOM":"FAST FUEL",s<0?Petal:Gold,s<0?Crimson:Deep);
                    foreach(int d in Sides)
                    {
                        var tint=s==d?Orange:Sea;
                        // Alternating single and stacked shipping containers
                        // make offset shooting lanes, with a pass at each end.
                        Cargo(49*s,54.55f*d,false,tint,0);
                        Cargo(49*s,54.55f*d,false,s==d?Sea:Coral,2.55f);
                        Cargo(54*s,59.25f*d,true,Ocean,0);
                        Cargo(60*s,45*d,true,s==d?Jade:Hibiscus,0);
                        Cargo(29.6f*s,51.7f*d,true,s==d?Raspberry:Violet,0);
                        Cargo(45*s,25*d,true,s==d?Jade:Orange,0);
                        Cargo(31*s,64*d,false,Glass,0);
                        Planter(s*13,32.71f*d);
                        Planter(s*25,38.21f*d);
                        Palm(s*22,57*d,7.16f,true);
                        Palm(s*12,66*d,6.38f,true);
                        Palm(s*66,64*d,6.21f,true);
                        Palm(s*65,29*d,6.523f,true);
                        Palm(s*46,64*d,7.389f,true);
                        Palm(s*32,42*d,7.21f,true);
                        Palm(s*34,31*d,7.12f,true);
                        Palm(s*47,16*d,6.88f,true);
                        Bunting(V(s*46,6.47f,64*d),V(s*66,5.57f,64*d),1.453f,22);
                        Bunting(V(s*22,6.34f,57*d),V(s*12,5.911f,66*d),1.063f,15);
                        for(int j=0;j<7;j++)
                        {
                            TileRect(Ivory,s*(46+j),.005f,d*57.523f,.29f,1.311f,25*s*d);
                            TileRect(Ivory,s*(46+j),.005f,d*51.412f,.29f,1.311f,-25*s*d);
                        }
                    }
                }
            }

            void Cargo(float x,float z,bool alongZ,string color,float baseY)
            {
                var prior=layer;
                layer=Art.Group(prior,"Container",V(x,baseY,z));
                layer.localRotation=Quaternion.Euler(0,alongZ?90:0,0);
                pivot=layer.localPosition;turn=layer.localRotation;
                Box(color,0,1.276f,0,7.26f,2.54f,2.45f,true);
                foreach(var s in Sides)
                {
                    Box(Ink,0,1.249f,s*1.237f,6.992f,2.277f,.057f);
                    for(int j=-8;j<=8;j++)
                        Box(color,j*.412f,1.249f,s*1.28f,.362f,2.332f,.077f);
                    Box(Chalk,0,1.279f,s*1.334f,.684f,.684f,.053f,false,0,0,45);
                    Box(Ink,0,1.282f,s*1.379f,.32f,.32f,.045f,false,0,0,45);
                    foreach(var d in Sides)
                    {
                        Box(Ink,3.65f*s,1.26f,d*.608f,.054f,2.387f,1.115f);
                        Box(color,3.687f*s,1.276f,d*.611f,.059f,2.268f,.999f);
                        Box(Ivory,3.73f*s,1.227f,d*.498f,.066f,2.181f,.083f);
                        Box(Butter,3.29f*s,2.388f,d*1.347f,.45f,.13f,.06f);
                    }
                }
                layer=prior;pivot=Vector3.zero;turn=Quaternion.identity;
            }

            void Wayfinding()
            {
                layer=Art.Group(root,"Boulevard | Wayfinding");
                foreach(int s in Sides)
                {
                    foreach(int d in Sides)
                    {
                        float x=34.38f*s,z=22.18f*d;
                        Box(Deep,x,1.881f,z,.193f,3.762f,.193f,true);
                        Box(Gold,x,.638f,z,.245f,.288f,.245f);
                        string north=d<0?"SOUTH LINE":"TWIN GATE";
                        string side=s<0?"ORCHID PARK":"SPARK CIRCUIT";
                        DistrictSign(north,x,3.46f,z,4.68f,.675f,Deep,Gold);
                        DistrictSign(side,x,2.69f,z,4.68f,.675f,Ink,s<0?Orchid:Coral);
                        Gem(Gold,x,3.957f,z,.273f,.259f,.27f);
                    }
                }
            }
        }
    }
}
