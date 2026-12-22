using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // The two boats have independent circuits. A crate's x position is locked
        // to the same analytical trajectory both under the parachute and on deck.
        readonly Transform[] ferry13=new Transform[2];
        readonly Delivery[] ferryBox13=new Delivery[2];
        Material water13;
        const float RiverFloor13=-.76f;
        static Vector3 RV(float x,float y,float z)=>new Vector3(x,y,z);
        static float FerryX13(int index,float t)
            =>(index==0?1:-1)*(13.85f-4.6f*Cos((t+(index==0?6:0))*PI/8f));
        Vector3 FerryPoint13(int index)=>ferry13[index].position;
        bool OnDeliveryDeck13(Delivery d,Actor a)
        {
            if(!melaka13||(d!=ferryBox13[0]&&d!=ferryBox13[1]))return true;
            var rel=a.Pos-d.pos;
            return Abs(rel.z)<1.83f&&rel.y>-.12f&&rel.y<1.32f;
        }
        void ResetRiver13()
        {
            pads09.Clear();
            for(int i=0;i<2;i++)
            {
                ferryBox13[i]=null;
                if(ferry13[i])ferry13[i].localPosition=RV(FerryX13(i,0),0,0);
            }
            if(water13)water13.SetVector("_Tide",RV(0,0,0));
        }
        void TickRiver13(float dt)
        {
            if(!melaka13||!water13)return;
            water13.SetVector("_Tide",new Vector4(clock,dusk13,weather.rain,0));
            for(int i=0;i<2;i++)
            {
                var boat=ferry13[i];var old=boat.position;
                float x=FerryX13(i,clock);
                var travel=Vector3.right*(x-old.x);
                // Carry people by displacement rather than parenting their cameras,
                // maintaining capsule authority when they walk or jump off.
                foreach(var a in team)
                {
                    if(!a.alive||!a.body.enabled)continue;
                    var local=a.Pos-old;
                    if(Abs(local.z)>1.85f)continue;
                    // Lift a wader in the path of the moving prow before the deck
                    // intersects their capsule. From either side, jump or use a jetty.
                    if(local.y<-.12f&&Abs(local.x-travel.x)<4.1f&&local.x*travel.x<0)
                        a.body.Move(Vector3.up*(.05f-local.y));
                    else if(Abs(local.x)<3.78f && a.grounded &&
                        (Abs(local.y)<.13f || (Abs(local.x)>2.62f&&Abs(local.y-.43f)<.10f))){
                        // Keep the occupant and the benches in the same frame.
                        // Only sweep against the quay when stepping off at an edge.
                        if(Abs(local.z)<1.85f-a.body.radius-.04f)
                            a.body.transform.position=old+travel+local;
                        else a.body.Move(travel);
                    }
                }
                boat.position=old+travel;
                var d=ferryBox13[i];
                if(d!=null&&d.Live)d.root.position=d.pos=boat.position;
            }
            // Auto-sync is off. Make both hulls and all passengers visible to
            // the next sweep even across multiple simulation ticks per render.
            Physics.SyncTransforms();
            Shader.SetGlobalVector("_Vessels235",new Vector4(ferry13[0].position.x,ferry13[1].position.x,0,0));
            water13.SetVector("_Vessels",new Vector4(ferry13[0].position.x,ferry13[1].position.x,
                Sin((clock+6)*PI/8f),-Sin(clock*PI/8f)));
        }
        void BuildRiver13(Transform parent)
        {
            Transform embankment=Art.Group(parent,"Melaka River • Straits walk");
            Art.Box(embankment,"Shallows",RV(0,RiverFloor13-.3f,0),RV(147,.60f,10.1f),"2D746F",true);
            var plane=Art.Box(parent,"Melaka River • Monsoon glass",RV(0,-.367f,0),RV(239,.014f,10.02f),"36B8AD");
            var surface=plane.GetComponent<MeshRenderer>();
            surface.shadowCastingMode=ShadowCastingMode.Off;
            surface.receiveShadows=true;
            surface.sharedMaterial=water13=new Material(Resources.Load<Shader>("MelakaRiver13"));
            plane.gameObject.layer=4;
            for(int side=-1;side<=1;side+=2)
            {
                Art.Box(embankment,"Granite cap",RV(0,-.135f,side*5.13f),RV(142,.28f,.30f),"FFE1AF",true);
                for(int step=0;step<3;step++)
                    Art.Box(embankment,"Ghat",RV(0,-.19f*(step+1)-.145f,side*(4.82f-step*.39f)),RV(142,.29f,.41f),step==0?"BD7B63":"416779",true);
                for(int k=-35;k<=35;k++)
                {
                    float x=2*k;
                    Art.Box(embankment,"Quay flags",RV(x,.015f,5.64f*side),RV(1.982f,.024f,.65f),k%2==0?"D7926E":"CB8069");
                    Art.Box(embankment,"Honey inlay",RV(x,.021f,6.04f*side),RV(1.90f,.024f,.084f),"FFCA66");
                    if(Abs(x)<33||k%2!=0)continue;
                    Art.Cylinder(embankment,"Bollard",RV(x,.39f,side*5.16f),RV(.235f,.77f,.235f),"144955",true);
                    Art.Cylinder(embankment,"Ring",RV(x,.70f,side*5.16f),RV(.27f,.12f,.27f),"FFC750");
                }
                foreach(float x in new[]{-18f,-10f,10f,18f})RiverDock13(embankment,x,side);
            }
            Bridge13(embankment,0,7);Bridge13(embankment,-27,5);Bridge13(embankment,27,5);
            Art.Batch(embankment,true,true);
            for(int i=0;i<2;i++)ferry13[i]=Cruiser13(parent,i);
        }
        static void RiverDock13(Transform scenery,float x,float side)
        {
            var dock=Art.Group(scenery,"Floating jetty",RV(x,0,side*3.51f));
            Art.Box(dock,"Walkable jetty",RV(0,-.14f,0),RV(4.4f,.28f,3.11f),"7B3940",true);
            for(int j=0;j<11;j++)
                Art.Box(dock,"Chengal boards",RV(0,.009f,(j-5)*.278f),RV(4.42f,.021f,.265f),j%3==1?"E69351":"C7734B");
            for(int k=-1;k<=1;k+=2)
            {
                Art.Box(dock,"Kerb",RV(2.14f*k,.055f,0),RV(.12f,.11f,3.1f),"FFE4A5");
                Art.Cylinder(dock,"Mooring pile",RV(k*2.08f,-.20f,-1.29f*side),RV(.26f,1.25f,.26f),"40353A",true);
                Art.Cylinder(dock,"Rope",RV(k*2.08f,.31f,-1.29f*side),RV(.29f,.13f,.29f),"FFBD45");
                for(int j=0;j<2;j++)
                    Art.Box(dock,"Boarding chevron",RV(k*.275f,.033f,side*(.25f-.55f*j)),RV(.69f,.024f,.139f),"FFEFAC",false,RV(0,-side*k*33,0));
            }
        }
        static void Bridge13(Transform root,float x,float width)
        {
            const string rail="8B1739",red="DF3436",gold="FFB63F",stone="FFF1CA",shadow="8F6B69",jade="0F545E";
            var bridge=Art.Group(root,x==0?"Tan Kim Seng bridge":"Lantern bridge",RV(x,0,0));
            Art.Box(bridge,"Deck",RV(0,-.114f,0),RV(width,.228f,10.03f),stone,true);
            for(int t=0;t<25;t++)
                Art.Box(bridge,"Inlaid tile",RV(0,.005f,(t-12)*.4f),RV(width-.15f,.014f,.39f),t%3==0?"C77762":"D98966");
            for(int k=-1;k<=1;k+=2)
            {
                var pier=Art.Group(bridge,"Balustrade",RV(k*(width*.5f-.08f),0,0));
                Art.Box(pier,"Lane stripe",RV(-k*.38f,.016f,0),RV(.105f,.015f,10),gold);
                Art.Box(pier,"Plinth",RV(0,.079f,0),RV(.26f,.16f,10),shadow);
                Art.Box(pier,"Stone nosing",RV(0,.18f,0),RV(.28f,.08f,10),stone);
                var railBody=Art.Group(pier,"Handrail collider",RV(0,.49f,0)).gameObject.AddComponent<BoxCollider>();
                railBody.size=RV(.2f,.98f,10);
                Art.Box(pier,"Top rail",RV(0,.949f,0),RV(.19f,.12f,10),rail);
                Art.Box(pier,"Gilt ridge",RV(0,1.014f,0),RV(.111f,.039f,10),gold);
                Art.Box(pier,"Jade backing",RV(0,.28f,0),RV(.108f,.1f,10),jade);
                for(int j=-10;j<=10;j++)
                {
                    float z=j*.48f;
                    bool post=j%5==0;
                    Art.Box(pier,"Rail",RV(0,.58f,z),RV(post?.235f:.08f,post?1.12f:.73f,post?.215f:.08f),post?rail:red);
                    if(j<10)Art.Box(pier,"Lattice",RV(0,.57f,z+.24f),RV(.08f,.576f,.074f),red,false,RV(j%2==0?39:-39,0,0));
                    if(!post)continue;
                    Art.Box(pier,"Finial",RV(0,1.132f,z),RV(.288f,.112f,.29f),gold);
                    Art.Box(pier,"Cap",RV(0,1.26f,z),RV(.18f,.18f,.18f),red,false,RV(45,0,0));
                    if(j!=0&&Abs(j)!=10)continue;
                    var mast=Art.Group(pier,"Lantern",RV(0,0,z));
                    Art.Cylinder(mast,"Pole",RV(0,1.7f,0),RV(.145f,3.25f,.145f),jade);
                    Art.Cylinder(mast,"Crown",RV(0,3.27f,0),RV(.235f,.17f,.235f),gold);
                    Art.Box(mast,"Bracket",RV(0,3.03f,0),RV(.15f,.121f,1.68f),rail);
                    for(int d=-1;d<=1;d+=2)
                    {
                        float p=d*.592f;
                        Art.Cylinder(mast,"Caps",RV(0,2.748f,p),RV(.21f,.42f,.21f),gold);
                        Art.Ball(mast,"Silk",RV(0,2.757f,p),RV(.412f,.395f,.412f),"EF3A32");
                        MelakaLights13.Bulb(mast,RV(0,2.766f,p),RV(.422f,.24f,.422f),"FF7A32");
                        Art.Cylinder(mast,"Tassel",RV(0,2.44f,p),RV(.071f,.18f,.071f),gold);
                    }
                }
                // Recessed cream arch stones and alternating edge course.
                for(int a=-12;a<=12;a++){
                    float z=a*.405f,y=-.081f-.33f*z*z/25;
                    Art.Box(pier,"Voussoir",RV(.035f*k,y,z),RV(.34f,.255f,.389f),a%2==0?stone:"ECD3AC",false,RV(1.51f*z,0,0));
                }
                Art.Box(pier,"Keystone",RV(.09f*k,-.064f,0),RV(.39f,.383f,.41f),gold);
            }
        }
        static Transform Cruiser13(Transform parent,int i)
        {
            var boat=Art.Group(parent,"Melaka River Cruise");
            var paint=Art.Group(boat,"Tour launch");
            string ink="132E48",brass="FFC343",shell="FFEFCE",red=i==0?"D72B49":"135F99",teal=i==0?"058A88":"C03661";
            Art.Box(paint,"Hull",RV(0,-.326f,0),RV(7.33f,.462f,3.54f),red);
            Art.Box(paint,"Gold sheer",RV(0,-.182f,0),RV(7.39f,.11f,3.59f),brass);
            Art.Box(paint,"Weather deck",RV(0,-.072f,0),RV(7.56f,.144f,3.7f),shell,true);
            for(int j=-11;j<=11;j++)
                Art.Box(paint,"Deck plank",RV(j*.32f,.006f,0),RV(.303f,.013f,3.5f),j%3==0?"CB6F3F":"EC9653");
            for(int k=-1;k<=1;k+=2)
            {
                // Sheltered cabins at the ends leave a broad, open cargo well.
                var cap=Art.Group(paint,"Striped bimini",RV(k*2.947f,0,0));
                Art.Box(cap,"Bench",RV(.17f*k,.22f,0),RV(.84f,.43f,3.28f),teal,true);
                Art.Box(cap,"Cushion",RV(.17f*k,.42f,0),RV(.82f,.12f,3.31f),shell);
                Art.Box(cap,"Backrest",RV(.66f*k,.53f,0),RV(.14f,1.05f,3.31f),teal,true);
                Art.Box(cap,"Cowl",RV(.66f*k,1.07f,0),RV(.18f,.067f,3.4f),brass);
                for(int j=-1;j<=1;j+=2)
                {
                    float z=j*1.61f;
                    Art.Cylinder(cap,"Mast",RV(k*.43f,1.23f,z),RV(.089f,2.46f,.089f),ink);
                    Art.Cylinder(cap,"Mast",RV(-k*.75f,1.23f,z),RV(.089f,2.46f,.089f),ink);
                    Art.Cylinder(cap,"Ring",RV(k*.43f,1.23f,z),RV(.114f,.23f,.114f),brass);
                    Art.Ball(cap,"Fender",RV(.43f*k,-.097f,j*1.847f),RV(.246f,.45f,.143f),ink);
                    var ring=Art.Group(cap,"Lifesaver",RV(.097f*k,.64f,j*1.71f));
                    for(int a=0;a<12;a++)
                    {
                        float rad=a*PI/6;
                        Art.Box(ring,"Band",RV(.29f*Cos(rad),.29f*Sin(rad),0),RV(.128f,.17f,.14f),a%3==0?shell:"FF5730",false,RV(0,0,30*a));
                    }
                }
                for(int m=-4;m<=4;m++){
                    var z=m*.419f;
                    Art.Box(cap,"Stripe",RV(0,2.61f-.065f*Abs(m),z),RV(1.794f,.16f,.43f),m%2==0?shell:red,
                        false,RV(9*Sign(m),0,0));
                    if(Abs(m)==4)Art.Box(cap,"Valance",RV(0,2.265f,z),RV(1.81f,.184f,.047f),m>0?teal:red);
                }
                MelakaLights13.Bulb(cap,RV(0,2.295f,0),RV(.85f,.125f,.38f),"FFDF76");
            }
            Art.Batch(paint,false,true);
            return boat;
        }
    }
}
