using UnityEngine;

namespace HeatRoyale
{
    internal static class MelakaEdges13
    {
        const string Cream="FFE6B7",Ink="19394A",Jade="04746D",Gold="FFB94F",Clay="B34538",Rust="742D32";
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static void B(Transform t,string c,float x,float y,float z,float w,float h,float d,bool solid=false,float pitch=0)
            =>Art.Box(t,"Peranakan arcade",V(x,y,z),V(w,h,d),c,solid,V(pitch,0,0));
        internal static void Build(Transform root)
        {
            for(int s=-1;s<=1;s+=2)
            for(int k=-1;k<=1;k+=2)
            {
                var arcade=Art.Group(root,"Monsoon pavilion",V(52*s,0,27*k));
                Pavilion(arcade,s==k?Jade:"345594");
                Garden(root,53*s,8*k,0,true);
                Garden(root,47*s,36*k,0,false);
                Garden(root,56*s,50*k,90,true);
                Garden(root,46*s,61*k,0,true);
                Garden(root,65*s,17*k,90,false);
                Garden(root,65*s,37*k,90,true);
                Garden(root,65*s,58*k,0,false);
            }
            // Each sector looks inward. The two ends of the river are kept open visually.
            for(int i=0;i<4;i++)
            {
                var side=Art.Group(root,"Straits promenade");
                side.localEulerAngles=V(0,90*i,0);
                var wall=Art.Group(side,"Playable boundary",V(0,6,70.32f));
                wall.gameObject.AddComponent<BoxCollider>().size=V(142,16,.64f);
                bool canal=i%2!=0;
                var skyline=new MelakaSkyline15();
                skyline.Build(side,i,canal);
                for(int k=-1;k<=1;k+=2)
                {
                    float gap=canal?5.1f:0;
                    float x=(70+gap)*.5f*k;
                    B(side,"D88B6F",x,.53f,70.18f,70-gap,1.1f,.48f);
                    B(side,Cream,x,1.14f,70.18f,70-gap,.17f,.58f);
                    B(side,Jade,x,.74f,69.93f,70-gap,.13f,.05f);
                    for(int j=1;j<=8;j++)
                    {
                        float u=9*j-4.5f;
                        if(canal)u=5.5f+8*(j-1);
                        B(side,Clay,k*u,.71f,70,.68f,1.42f,.71f);
                        B(side,Cream,k*u,1.48f,70,.81f,.17f,.83f);
                        House(side,k*(4.9f+9*(j-1)+(canal?6:0)),75+((j+i)%3)*.73f,i*31+j*7+k);
                    }
                }
            }
        }
        static void Pavilion(Transform t,string trim)
        {
            B(t,"FFE0A0",0,.008f,0,18,.017f,8);
            B(t,trim,0,.023f,0,17.6f,.016f,7.7f);
            B(t,"DB8F74",0,.035f,0,17.35f,.012f,7.45f);
            B(t,Cream,0,4.33f,0,18,.26f,8,true);
            B(t,Rust,0,5.36f,0,18.5f,.24f,.4f);
            for(int k=-1;k<=1;k+=2)
            {
                B(t,trim,k*8.55f,4.08f,0,.39f,.29f,8);
                B(t,trim,0,4.08f,k*3.63f,18,.31f,.38f);
                B(t,Gold,0,4.23f,k*3.89f,18.12f,.1f,.19f);
                B(t,Clay,0,4.83f,k*2.08f,18.42f,.24f,4.35f,false,14*k);
                for(int i=-17;i<=17;i++)
                {
                    B(t,"E06847",i*.52f,4.96f,k*2.08f,.103f,.077f,4.35f,false,14*k);
                    if(i%2==0)B(t,i%4==0?Cream:Gold,i*.49f,3.81f,k*3.6f,.34f,.29f,.22f);
                }
                for(int d=-1;d<=1;d+=2)
                {
                    var col=Art.Group(t,"Enamel column",V(k*8.52f,0,d*3.55f));
                    B(col,trim,0,2.1f,0,.53f,4.2f,.53f,true);
                    B(col,Ink,0,.41f,0,.68f,.82f,.68f);
                    B(col,Gold,0,.85f,0,.74f,.115f,.74f);
                    B(col,Cream,0,3.77f,0,.74f,.3f,.74f);
                    B(col,Gold,0,3.56f,0,.69f,.12f,.69f);
                    Art.Box(col,"Bracket",V(-.81f*k,3.43f,0),V(1.72f,.18f,.28f),trim,false,V(0,0,-33*k));
                    MelakaLights13.Bulb(col,V(-k*2.3f,3.2f,0),V(.68f,.86f,.68f),"FF5734");
                    B(col,Gold,-k*2.3f,3.31f,0,.19f,1.25f,.19f);
                }
            }
        }
        static void Garden(Transform root,float x,float z,float yaw,bool tree)
        {
            var t=Art.Group(root,"Tiled garden seat",V(x,0,z));
            t.localEulerAngles=V(0,yaw,0);
            B(t,Ink,0,.56f,0,4.4f,1.12f,1.61f,true);
            B(t,Jade,0,.64f,0,4.43f,.76f,1.66f);
            B(t,Cream,0,1.08f,0,4.55f,.18f,1.76f);
            for(int j=-2;j<=2;j++)
            {
                for(int m=-1;m<=1;m+=2)
                    Art.Box(t,"Porcelain",V(.85f*j,.65f,.836f*m),V(.33f,.33f,.047f),j%2==0?Gold:Cream,false,V(0,0,45));
                Art.Ball(t,"Hedge",V(.79f*j,1.21f,.13f),V(1.24f,.74f+.12f*(j%2),1.13f),j%2==0?"539B43":"9BBD3C");
            }
            if(!tree)return;
            B(t,"7F493A",.48f,2.82f,0,.5f,3.46f,.49f,true);
            for(int n=-1;n<=1;n++)
                Art.Ball(t,"Rain tree",V(.41f+n*1.5f,n==0?5.43f:4.47f,.44f*n),V(3.21f,2.59f,3.38f),
                    n==0?"82BC4C":n<0?"2C8861":"4BA456");
        }
        static readonly string[] Stucco={"C5995D","AC503D","678E86","9FAFA0","CA7D5E","E0BA8D"};
        static void House(Transform root,float x,float z,int seed)
        {
            float h=7.52f+(seed%4)*.965f;
            var t=Art.Group(root,"Merchant house",V(x,0,z));
            B(t,Stucco[seed%6],0,h*.5f,4.8f,8.94f,h,9.6f);
            B(t,Cream,0,h,0,9,.44f,.6f);
            B(t,Cream,0,4.12f,0,9,.31f,.42f);
            B(t,seed%2==0?Clay:"BA5736",0,h+.68f,2.14f,9.15f,.26f,5.95f,false,-16);
            B(t,Rust,0,h+.68f,7.54f,9.15f,.26f,5.95f,false,16);
            B(t,Rust,0,3.94f,-.98f,9,.19f,2.3f,false,-16);
            B(t,Cream,0,3.62f,-2.08f,9,.16f,.11f);
            B(t,Clay,0,h+1.52f,4.84f,9.21f,.29f,.39f);
            for(int j=-1;j<=1;j+=2)
            {
                B(t,Cream,4.23f*j,h*.5f,-.09f,.32f,h,.27f);
                B(t,Ink,4.16f*j,1.78f,-1.89f,.24f,3.56f,.24f);
                B(t,Gold,4.16f*j,.82f,-1.89f,.31f,.25f,.31f);
            }
            if(seed%3!=0)
            {
                float lampX=seed%2==0?3.2f:-3.2f;
                MelakaLights13.Bulb(t,V(lampX,2.98f,-1.94f),V(.76f,1.12f,.76f),seed%2==0?"FF6239":"FFCB65");
                B(t,Gold,lampX,2.99f,-1.94f,.18f,1.51f,.18f);
            }
            for(int i=-1;i<=1;i++)
            {
                B(t,Ink,i*2.75f,1.78f,-.05f,2.34f,3.56f,.18f);
                B(t,Cream,i*2.75f,h-1.95f,-.08f,2.12f,2.84f,.21f);
                B(t,(seed+i)%7==0?"B8A37B":Ink,i*2.75f,h-1.95f,-.215f,1.69f,2.42f,.09f);
                B(t,Jade,i*2.75f,h-1.95f,-.288f,.12f,2.43f,.07f);
            }

        }
    }
}
