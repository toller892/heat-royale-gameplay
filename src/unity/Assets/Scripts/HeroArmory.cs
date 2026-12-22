using UnityEngine;
using Ring = HeatRoyale.HeroSculpt.Ring;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        const int Turbine=0x00d9ca, Lagoon=0x057da0, Glacier=0xe3faff, Scuba=0x073d69;
        const int Amber=0xe6790d, Sun=0xffc31a, Violet=0x45337a, Iris=0x27dffe;
        const int Peel=0x50b624, Verdant=0x286d28, Lime=0xaeea37;

        readonly Transform[] instruments=new Transform[4],rotors=new Transform[4];
        readonly int[] instrumentId=new int[4];
        float rotorAngle;
        void FitInstrument(int slot,int id)
        {
            int next=id>=81&&id<=83?id:0;
            if(instrumentId[slot]==next)return;
            instrumentId[slot]=next;
            if(instruments[slot])
            {
                Show(instruments[slot],false);
                Object.Destroy(instruments[slot].gameObject);
                rotors[slot]=instruments[slot]=null;
            }
            if(next==0)return;
            var root=instruments[slot]=Art.Group(items[slot],"Rear instrument");
            if(id==81)
            {
                root.localPosition=V(0,.0165f,.049f);
                root.localScale=Vector3.one*.91f;
                HeroSculpt.Part(root,"Sambal gauge",PressureFace,true);
                rotors[slot]=Needle(root,true);
            }
            else if(id==82)
            {
                root.localPosition=V(0,.001f,.047f);
                root.localScale=Vector3.one*.735f;
                HeroSculpt.Part(root,"Fan seat",b=>{
                    Barrel(b,Lagoon,-.217f,-.171f,.177f);
                    Barrel(b,Ink,-.244f,-.212f,.161f);
                    Hoop(b,Glacier,-.236f,.161f,.011f);
                },true);
                rotors[slot]=HeroSculpt.Part(root,"Intake rotor",Impeller,true);
            }
            else
            {
                root.localPosition=V(0,-.003f,-.05f);
                root.localScale=Vector3.one*.728f;
                HeroSculpt.Part(root,"Solar rear optic",b=>{
                    Barrel(b,Violet,-.23f,-.205f,.163f);
                    Hoop(b,Lemon,-.228f,.171f,.013f);
                    b.Orb(0x2064ab,V(0,0,-.224f),V(.147f,.147f,.047f),default,24);
                    b.Orb(Iris,V(0,0,-.245f),V(.089f,.089f,.032f),default,24);
                    b.Orb(Glacier,V(-.042f,.052f,-.272f),V(.028f,.013f,.006f),V(0,0,32));
                },true);
                rotors[slot]=HeroSculpt.Part(root,"Lens aperture",Aperture,true);
            }
            Art.Layer(root,gun.gameObject.layer);
        }

        // Both pickup and held models share the same baked meshes. The child
        // pivot is a dial, impeller, iris or burning fuse, respectively.
        static Transform BuildWeapon(Transform parent,int kind,bool overlay,out Transform motor)
        {
            switch (kind)
            {
                case 2:
                {
                    Transform root=Art.Group(parent,"Monsoon • Exhaust Cannon");
                    HeroSculpt.Part(root,"Twin vents",Exhaust,overlay);
                    motor=HeroSculpt.Part(root,"Intake rotor",Impeller,overlay);
                    return root;
                }
                case 3:
                {
                    Transform root=Art.Group(parent,"Daystar • Solar Lens");
                    HeroSculpt.Part(root,"Enamel and coils",Helios,overlay);
                    motor=HeroSculpt.Part(root,"Lens aperture",Aperture,overlay);
                    return root;
                }
                case 4:
                {
                    Transform root=Art.Group(parent,"Durian • King Bomb");
                    HeroSculpt.Part(root,"Durian",Fruit,overlay);
                    motor=HeroSculpt.Part(root,"Burning fuse",Spark,overlay);
                    motor.localPosition=V(-0.103f,0.364f,0.011f);
                    motor.GetComponent<MeshRenderer>().sharedMaterial=Art.Flat;
                    return root;
                }
                default:return Gun(parent,overlay,out motor);
            }
        }

        // A bright tubular edge catches the sun along each moving assembly.
        static void Hoop(HeroSculpt b,int color,float z,float radius,float wire,int count=28)
        {
            var path=new Ring[count+1];
            for(int i=0;i<=count;i++)
            {
                float a=i*Tau/count;
                path[i]=new Ring(V(Mathf.Sin(a)*radius,Mathf.Cos(a)*radius,z),wire,wire);
            }
            b.Loft(color,Vector3.forward,8,path);
        }

        static void Flake(HeroSculpt b,Vector3 center,Quaternion q)
        {
            for(int i=0;i<6;i++)
            {
                var t=q*Quaternion.AngleAxis(60f*i,Vector3.forward);
                b.Badge(Glacier,center,t,0.084f,0.004f,P(0,0.51f),
                    P(-.098f,0),P(-.098f,.36f),P(-.31f,.55f),P(-.21f,.67f),P(-.09f,.56f),
                    P(-.09f,.89f),P(0,1),P(.09f,.89f),P(.09f,.56f),P(.21f,.67f),
                    P(.31f,.55f),P(.098f,.36f),P(.098f,0));
            }
        }

        static void Exhaust(HeroSculpt b)
        {
            Grip(b,Lagoon,Gold);
            // White insulated boot over the heat exchanger. Intake faces the
            // wearer so the rotor is visible while looking down the gun.
            b.Box(Scuba,V(0,0,.14f),V(.373f,.374f,.712f),.079f,default,3);
            b.Box(Turbine,V(0,.012f,.14f),V(.4f,.383f,.585f),.08f,default,3);
            b.Box(Glacier,V(0,.013f,-.149f),V(.419f,.418f,.112f),.055f,default,3);
            Barrel(b,Lagoon,-.231f,-.157f,.203f);
            Barrel(b,Scuba,-.247f,-.199f,.174f);
            Barrel(b,Ink,-.253f,-.225f,.157f);
            Hoop(b,Turbine,-.243f,.179f,.014f);
            Hoop(b,Ice,-.246f,.158f,.005f);

            // Carry handle and tactile orange speed selector.
            for(int j=0;j<2;j++)
                b.Box(Lagoon,V(0,.229f,.01f+.321f*j),V(.081f,.123f,.068f),.02f,V(j==0?14:-14,0,0));
            b.Box(Scuba,V(0,.288f,.17f),V(.109f,.068f,.394f),.027f,default,2);
            b.Box(Turbine,V(0,.303f,.17f),V(.109f,.053f,.274f),.023f,default,2);
            b.Box(Gold,V(0,.255f,-.036f),V(.083f,.039f,.037f),.01f,V(14,0,0));
            for(int s=-1;s<=1;s+=2)
            {
                b.Rod(Glacier,V(s*.181f,.027f,.127f),V(s*.219f,.027f,.127f),.12f,-1f,24);
                b.Rod(Lagoon,V(s*.217f,.027f,.127f),V(s*.226f,.027f,.127f),.102f,-1f,24);
                Flake(b,V(s*.226f,.027f,.127f),Quaternion.Euler(0,90*s,0));
                for(int k=0;k<4;k++)
                    b.Box(Scuba,V(s*.198f,.034f,.278f+k*.036f),V(.019f,.137f,.019f),.008f,V(-16,0,0));
                b.Box(Glacier,V(s*.185f,-.108f,.156f),V(.037f,.035f,.431f),.015f);
                b.Box(Lagoon,V(s*.111f,.178f,.08f),V(.078f,.061f,.276f),.02f);
                for(int k=0;k<3;k++)
                    b.Box(k==0?Lemon:Glacier,V(s*.111f,.21f,.011f+.067f*k),V(.056f,.013f,.032f),.005f);
            }

            // A pair of rectangular, flared ducts instead of a round barrel.
            b.Box(Scuba,V(0,0,.476f),V(.456f,.417f,.143f),.058f,default,2);
            b.Box(Glacier,V(0,0,.489f),V(.477f,.423f,.058f),.025f,default,2);
            b.Box(Lagoon,V(0,0,.591f),V(.509f,.381f,.18f),.053f,default,2);
            b.Box(Turbine,V(0,0,.698f),V(.644f,.39f,.184f),.06f,default,3);
            b.Box(Glacier,V(0,0,.783f),V(.662f,.384f,.084f),.04f,default,3);
            b.Box(Scuba,V(0,0,.814f),V(.597f,.315f,.061f),.028f,default,2);
            for(int s=-1;s<=1;s+=2)
            {
                b.Box(Ink,V(s*.146f,0,.84f),V(.265f,.278f,.024f),.01f);
                for(int j=-2;j<=2;j++)
                    b.Box(j==2?Ice:Turbine,V(s*.146f,j*.052f,.854f),V(.268f,.023f,.042f),.007f,V(-18,0,0));
                b.Box(Scuba,V(s*.319f,0,.707f),V(.016f,.134f,.039f),.008f);
                b.Box(Lemon,V(s*.329f,.033f,.707f),V(.008f,.051f,.023f),.004f);
            }
            b.Box(Glacier,V(0,0,.853f),V(.023f,.296f,.033f),.008f);
        }

        static void Impeller(HeroSculpt b)
        {
            for(int i=0;i<6;i++)
            {
                var t=Quaternion.Euler(0,180,i*60f);
                b.Badge(i%2==0?Ice:Turbine,V(0,0,-.254f),t,.15f,.009f,P(.04f,.59f),
                    P(-.09f,.12f),P(-.208f,.42f),P(-.323f,.715f),P(-.257f,.897f),P(-.087f,.957f),
                    P(.154f,.94f),P(.299f,.819f),P(.256f,.69f),P(.143f,.54f),P(.102f,.217f));
            }
            Barrel(b,Glacier,-.274f,-.251f,.056f);
            Barrel(b,Gold,-.282f,-.271f,.039f);
            Barrel(b,Sun,-.289f,-.272f,.024f);
        }

        static void Helios(HeroSculpt b)
        {
            Grip(b,Amber,Lemon);
            Barrel(b,Violet,-.214f,.566f,.154f,.025f);
            Barrel(b,Sun,-.216f,.248f,.181f,.031f);
            Barrel(b,Amber,-.219f,-.117f,.194f,.019f);
            Barrel(b,Sun,-.212f,-.164f,.202f);
            Barrel(b,Ink,-.229f,-.206f,.161f);
            Hoop(b,Lemon,-.228f,.171f,.013f);
            // Sapphire glass over the power cell, with a pair of painted glints.
            b.Orb(0x2064ab,V(0,0,-.224f),V(.147f,.147f,.047f),default,24);
            b.Orb(Iris,V(0,0,-.245f),V(.089f,.089f,.032f),default,24);
            b.Orb(Glacier,V(-.042f,.052f,-.272f),V(.028f,.013f,.006f),V(0,0,32));
            b.Orb(Glacier,V(.032f,-.036f,-.276f),V(.012f,.009f,.005f));
            for(int s=-1;s<=1;s+=2)
            {
                // Sunburst side medallions, cooler rails and brass screws.
                var mid=V(s*.19f,0,.057f);
                var q=Quaternion.Euler(0,90*s,0);
                Vector3 Out(float r)=>mid+V(s*r,0,0);
                b.Rod(Amber,Out(-.06f),Out(.001f),.129f,-1f,24);
                b.Rod(0x762956,Out(0),Out(.009f),.111f,-1f,24);
                b.Rod(Sun,Out(.009f),Out(.02f),.05f,-1f,20);
                for(int i=0;i<8;i++)
                    b.Badge(Lemon,Out(.01f),q*Quaternion.Euler(0,0,i*45f),.097f,.006f,P(0,.711f),
                        P(-.158f,.566f),P(0,1),P(.158f,.566f));
                b.Rod(Cream,V(s*.087f,.148f,-.151f),V(s*.087f,.148f,.228f),.024f);
                b.Rod(Amber,V(s*.084f,-.154f,-.169f),V(s*.084f,-.154f,.185f),.021f);
            }

            // Actual continuous helix wrapped around the induction barrel.
            Barrel(b,Ink,.19f,.676f,.123f);
            Barrel(b,Amber,.194f,.252f,.187f);
            Barrel(b,Lemon,.221f,.24f,.19f);
            Barrel(b,0xd04518,.248f,.61f,.126f);
            var turns=new Ring[101];
            for(int j=0;j<turns.Length;j++)
            {
                float a=j*Tau/20;
                turns[j]=new Ring(V(.143f*Mathf.Cos(a),.143f*Mathf.Sin(a),.244f+j*.00391f),.024f,.024f);
            }
            b.Loft(Lemon,Vector3.forward,9,turns);

            // A flared magnifier with a chunky, scalloped brass lens cell.
            b.Rod(Amber,V(0,0,.581f),V(0,0,.728f),.142f,.235f,32);
            Barrel(b,Sun,.634f,.734f,.215f);
            Barrel(b,Ink,.686f,.783f,.246f);
            Barrel(b,Sun,.748f,.826f,.269f,.014f);
            Hoop(b,Lemon,.81f,.262f,.011f);
            Barrel(b,Amber,.799f,.846f,.227f);
            Barrel(b,Violet,.825f,.856f,.198f);
            for(int i=0;i<12;i++)
            {
                float a=i*30f;
                var q=Quaternion.Euler(0,0,a);
                b.Box(i%3==0?Lemon:Gold,q*V(0,.237f,.723f),V(.053f,.039f,.111f),.013f,V(0,0,a));
            }
            b.Orb(Iris,V(0,0,.853f),V(.184f,.184f,.063f),default,28);
            b.Orb(0x90fbff,V(0,0,.88f),V(.119f,.119f,.04f),default,22);
            b.Orb(Glacier,V(-.065f,.096f,.904f),V(.052f,.023f,.009f),V(0,0,32));
            b.Orb(Cream,V(0,0,.902f),V(.056f,.056f,.023f));
            DaystarOptic(b);
        }

        // Keep the sight in the receiver mesh so it follows the stock through
        // recoil and reload. The spinning solar aperture stays below the rail.
        static void DaystarOptic(HeroSculpt b)
        {
            const float y=.33f;
            Vector3 Axis(float z)=>V(0,y,z);
            b.Box(Ink,V(0,.19f,.08f),V(.135f,.054f,.38f),.014f);
            b.Box(Amber,V(0,.216f,.08f),V(.15f,.021f,.39f),.007f);
            b.Rod(Navy,Axis(-.119f),Axis(.312f),.065f,-1,24);
            foreach(float z in new[]{-.038f,.207f})
            {
                b.Box(Ink,V(0,.254f,z),V(.111f,.083f,.057f),.012f);
                Barrel(b,Sun,z-.026f,z+.026f,.078f,.007f,y);
                for(int s=-1;s<=1;s+=2)
                    b.Rod(Glacier,V(s*.051f,.243f,z),V(s*.061f,.243f,z),.014f,-1,8);
            }

            // Elevation drum and twin windage controls, with registration marks.
            b.Box(Ink,Axis(.084f),V(.148f,.147f,.12f),.031f,default,2);
            foreach(var axis in new[]{Vector3.up,Vector3.left,Vector3.right})
            {
                Vector3 At(float d)=>Axis(.084f)+axis*d;
                b.Rod(Sun,At(.072f),At(.086f),.048f,-1,20);
                b.Rod(Navy,At(.085f),At(.112f),.054f,-1,16);
                b.Rod(Scuba,At(.111f),At(.115f),.04f,-1,20);
                b.Rod(Iris,At(.114f),At(.117f),.029f,-1,20);
                b.Box(Glacier,At(.101f)-Vector3.forward*.044f,
                    axis.y>0?V(.009f,.034f,.024f):V(.034f,.009f,.024f),.002f);
            }

            // Flared objective and padded ocular. Sweep an annular hood around
            // each recessed lens, leaving the central glass exposed.
            b.Rod(Navy,Axis(.251f),Axis(.357f),.064f,.111f,28);
            b.Rod(Navy,Axis(-.137f),Axis(-.077f),.097f,.064f,28);
            for(int s=-1;s<=1;s+=2)
            {
                bool front=s>0;
                float r=front?.114f:.099f;
                float z=front?.439f:-.204f;
                float back=z-s*.088f;
                Barrel(b,front?Sun:Ink,Mathf.Min(z,back),Mathf.Max(z,back),r,.01f,y);
                float band=z-s*.056f;
                Barrel(b,front?Ink:Sun,band-.011f,band+.011f,r+.003f,.003f,y);
                var rim=new Ring[29];
                for(int i=0;i<rim.Length;i++)
                {
                    float a=Tau*i/28;
                    rim[i]=new Ring(Axis(z+s*.012f)+V(Mathf.Cos(a),Mathf.Sin(a),0)*(.873f*r),
                        front?.047f:.029f,.138f*r);
                }
                b.Loft(Ink,Vector3.forward,12,rim);
                b.Rod(Scuba,Axis(z),Axis(z+s*.006f),r*.79f,-1,28);
                b.Orb(0x0ba6cd,Axis(z),V(r*.702f,r*.702f,.018f),default,22);
                b.Orb(Iris,Axis(z+s*.011f)+V(.006f,-.012f,0),V(.041f,.036f,.011f),default,18);
                b.Orb(Glacier,Axis(z+s*.018f)+V(-.022f,.025f,0),V(.021f,.008f,.004f),V(0,0,34));
                b.Orb(Cream,Axis(z+s*.022f)+V(.024f,-.013f,0),V(.006f,.006f,.003f),default,8);
            }
        }

        static void Aperture(HeroSculpt b)
        {
            // The blades sweep around the rim and leave the glass visible.
            for(int j=0;j<8;j++)
            {
                var t=Quaternion.Euler(0,180,j*45f);
                b.Badge(j%2==0?Lemon:Sun,V(0,0,-.259f),t,.142f,.009f,P(0,.818f),
                    P(-.31f,.941f),P(.226f,.956f),P(.375f,.692f),P(-.088f,.743f));
            }
            Hoop(b,Glacier,-.268f,.099f,.006f);
        }

        static void Fruit(HeroSculpt b)
        {
            b.Orb(Verdant,V(0,-.006f,0),V(.208f,.238f,.208f),default,24);
            // Five lobes with a subtly lighter seam. Stagger the spike rows
            // and thin them toward the stem, keeping the palm side smaller.
            for(int i=0;i<5;i++)
            {
                var q=Quaternion.Euler(0,i*72f,0);
                b.Orb(i%2==0?Peel:0x5ec12c,q*V(0,-.009f,.066f),V(.132f,.232f,.159f),V(0,i*72,0),16);
                for(int row=-3;row<=3;row++)
                {
                    float lat=row*.359f;
                    int count=3-Mathf.Max(0,Mathf.Abs(row)-1);
                    for(int j=0;j<count;j++)
                    {
                        float around=(j-(count-1)*.5f)*1.1f/count+.063f*Mathf.Sin(row*1.7f+i);
                        Vector3 normal=q*V(Mathf.Sin(around)*Mathf.Cos(lat),Mathf.Sin(lat),
                                          Mathf.Cos(around)*Mathf.Cos(lat));
                        Vector3 p=Vector3.Scale(normal,V(.202f,.219f,.202f))-Vector3.up*.005f;
                        bool fresh=(i+row+j)%3==0;
                        float length=.076f+.01f*Mathf.Sin(i*3.7f+j+row*8f);
                        if(row<=-2)length-=.014f;
                        b.Spine(fresh?0x429625:0x348826,fresh?0xe5fa56:Lime,p,normal,.048f,length);
                    }
                }
            }
            // A brass collar clasps the stem. A short burning wick identifies
            // the weapon even when the pickup is spinning on its stand.
            b.Rod(Verdant,V(0,.173f,0),V(0,.23f,0),.099f,.089f,20);
            b.Rod(Ink,V(0,.219f,0),V(0,.258f,0),.082f,.079f,20);
            b.Rod(Sun,V(0,.239f,0),V(0,.254f,0),.083f,.082f,20);
            b.Rod(0x8f5222,V(0,.249f,0),V(.036f,.365f,.008f),.04f,.027f,12);
            b.Rod(0xc38030,V(.034f,.36f,.008f),V(.038f,.372f,.008f),.029f,.03f,12);
            b.Orb(0x129a50,V(.093f,.299f,.01f),V(.086f,.041f,.017f),V(12,-17,10),16);
            b.Rod(Lime,V(.014f,.292f,-.01f),V(.161f,.311f,.015f),.008f,.003f,7);
            b.Loft(Ink,Vector3.forward,10,
                   new Ring(V(-.024f,.24f,0),.018f,.018f),
                   new Ring(V(-.042f,.303f,0),.014f,.014f),
                   new Ring(V(-.076f,.345f,.004f),.013f,.013f),
                   new Ring(V(-.101f,.364f,.011f),.011f,.011f));
            b.Rod(Chili,V(-.052f,.317f,0),V(-.062f,.331f,.002f),.017f,-1f,10);
        }

        static void Spark(HeroSculpt b)
        {
            b.Orb(Tangerine,Vector3.zero,Vector3.one*.031f,default,10);
            for(int i=0;i<8;i++)
            {
                float a=i*2.4f;
                var u=V(Mathf.Cos(a),Mathf.Sin(a),i%2==0?.35f:-.4f);
                b.Rod(i%2==0?Lemon:Gold,u*.014f,u*(.043f+.019f*(i%3)),.013f,0,5);
            }
            b.Orb(Cream,V(0,0,-.023f),Vector3.one*.018f,default,8);
        }

        static Transform FireBurst(Transform root,int kind,bool view)
        {
            if(kind==1)return MuzzleFlash(root,view);
            bool breeze=kind==2;
            var burst=HeroSculpt.Part(root,breeze?"Cold front":"Sunburst",b=>
            {
                if(breeze)
                {
                    // Negative space through each ripple keeps the aim visible.
                    for(int i=0;i<3;i++)
                        Hoop(b,i==0?Glacier:i==1?Turbine:Ice,-.017f+.125f*i,.281f+.028f*i,.021f-.004f*i);
                    for(int i=0;i<11;i++)
                    {
                        float a=i*Tau/11;
                        var u=V(Mathf.Cos(a),Mathf.Sin(a),0);
                        var p=u*.252f-Vector3.forward*.025f;
                        b.Rod(i%2==0?Iris:Glacier,p,p+u*.108f+Vector3.forward*(.139f+.045f*(i%4)),.031f,.002f,6);
                        b.Orb(Glacier,u*.371f+Vector3.forward*.081f,Vector3.one*.016f,default,8);
                    }
                }
                else
                {
                    Hoop(b,Lemon,-.116f,.285f,.024f);
                    Hoop(b,Glacier,-.041f,.308f,.012f);
                    Hoop(b,Sun,.062f,.222f,.019f);
                    for(int i=0;i<12;i++)
                    {
                        float a=i*Tau/12;
                        var u=V(Mathf.Cos(a),Mathf.Sin(a),0);
                        b.Rod(i%3==0?Glacier:Gold,u*.238f-Vector3.forward*.106f,
                            u*(i%3==0?.416f:.352f)+Vector3.forward*.024f,.038f,0,6);
                        if(i%3==0)
                            b.Rod(Cream,u*.268f-Vector3.forward*.118f,u*.398f,.024f,0,6);
                    }
                }
            },view);
            burst.GetComponent<MeshRenderer>().sharedMaterial=Art.Flat;
            burst.localPosition=Vector3.forward*(breeze?.862f:.925f);
            return burst;
        }
    }
}
