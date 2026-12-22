using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // All attachment lengths normalized to a palm-sized piece. The hand owns
    // Root. Shafts, lids, flywheels and the fan pivot below it, never in world space.
    internal sealed class InspectionProps11
    {
        internal Transform Root {get;}
        readonly int id,body,trim;
        readonly InspectProfile score;
        readonly Material finish;
        readonly Transform[] ribs;
        readonly Transform moving;
        enum Motion { Dial, Cage, Shards, Membrane, Whale, Tassel, Lid, Bobbin, Stamp, Blink, Ball, Pinwheel, Pincers }
        readonly Motion movement;
        const float Tau=PI*2;
        const int Ink=0x151832,Gold=0xFFAC30,Sun=0xFFE483,Milk=0xFFFDEA,Teal=0x03CFC5,
            Blue=0x106BBC,Night=0x152F61,Ice=0x8AFFFF,Red=0xDC2626;
        static Vector3 P(float x,float y,float z=0)=>new Vector3(x,y,z);
        static Vector3 D(float a,float r,float z=0)=>P(Cos(a)*r,Sin(a)*r,z);
        static Vector3 Z(float z)=>P(0,0,z);
        static Vector3 Y(float y)=>P(0,y);
        static Quaternion Front=>new Quaternion(0,1,0,0);
        static int Rgb(Color32 c)=>c.r<<16|c.g<<8|c.b;
        static void Plate(HeroSculpt b,int c,Vector3 p,float w,float h,float d,float a=0)
            =>b.Box(c,p,P(w,h,d),Min(.035f,d*.43f),Z(a),2);
        static void Dot(HeroSculpt b,int c,Vector3 p,float r,float d=.016f,int n=20)
            =>b.Rod(c,p,p-Z(d),r,r,n);
        static void Drop(HeroSculpt b,int c,Vector3 p,float w,float h,float d,float a=0,int n=14)
            =>b.Orb(c,p,P(w,h,d),Z(a),n);
        static void Star(HeroSculpt b,int c,Vector3 p,float r)
        {
            b.Badge(c,p,Front,r,.011f,Vector2.zero,new(0,1),new(.19f,.2f),new(.78f,0),new(.19f,-.2f),
                new(0,-1),new(-.19f,-.2f),new(-.78f,0),new(-.19f,.2f));
        }
        static void Bolt(HeroSculpt b,int c,float z,float r)
        {
            b.Badge(c,Z(z),Front,r,.013f,Vector2.zero,new(-.4f,1),new(.17f,.87f),new(.66f,-.12f),
                new(.03f,-.12f),new(.42f,-1),new(-.63f,.19f),new(-.06f,.19f));
        }
        static void Circle(HeroSculpt b,int c,Vector3 p,float r,float w,int n=32)
        {
            for(int i=0;i<n;i++)b.Rod(c,p+D(Tau*i/n,r),p+D(Tau*(i+1)/n,r),w,w,6);
        }
        Transform Piece(string tag,System.Action<HeroSculpt> draw)
        {
            // HeroSculpt caches a single combined mesh per moving part. Encode
            // luminous insets separately from painted metal in our private keys.
            var part=HeroSculpt.Part(Root,"Palm11 "+id+" "+tag,draw,true);
            var mesh=part.GetComponent<MeshFilter>().sharedMesh;
            if(mesh.isReadable)
            {
                var colors=mesh.colors32;
                for(int i=0;i<colors.Length;i++)
                {
                    var c=colors[i];
                    c.a=(byte)(c.g>=221&&Max(c.r,c.b)>=215||Rgb(c)==trim?202:115);
                    colors[i]=c;
                }
                mesh.colors32=colors;
                mesh.UploadMeshData(true);
            }
            part.GetComponent<MeshRenderer>().sharedMaterial=finish;
            return part;
        }
        internal InspectionProps11(Transform parent,int id,int rank)
        {
            this.id=id;
            Root=Art.Group(parent,"Inspect • palm mechanism");
            Root.gameObject.layer=parent.gameObject.layer;
            if(Arsenal.IsThrow(id))return;
            score=InspectCatalog.Get(id);
            body=Rgb(Art.Tint(Arsenal.Get(id).color));
            trim=Rgb(score.trim);
            finish=new Material(Resources.Load<Shader>("ArsenalEnamel")){name="Inspect • vitreous enamel"};
            finish.SetFloat("_Grade",rank);
            finish.SetColor("_Thread",score.trim);
            finish.SetColor("_Trim",Arsenal.Tint(rank));
            finish.SetVector("_Pattern",new Vector4(score.move,score.accent,score.beat*score.spin,id));
            switch(id)
            {
                case 21:
                    movement=Motion.Pincers;
                    Piece("Bamboo left",b=>Stick(b,-1));moving=Piece("Bamboo right",b=>Stick(b,1));break;
                case 85: movement=Motion.Cage;Piece("Molten heart",Dragon);moving=Piece("Talon cage",Claws);break;
                case 86: movement=Motion.Shards;Piece("Moon ice",Arrow);moving=Piece("Ice pins",Pins);break;
                case 87: movement=Motion.Membrane;Piece("Thunder cuirass",Drum);moving=Piece("Membrane",Storm);break;
                case 88: movement=Motion.Whale;Piece("North star",Whale);moving=Piece("Flukes",Tail);break;
                case 89:
                    Piece("Sapphire hinge",Hinge);
                    ribs=new Transform[9];
                    for(int i=0;i<ribs.Length;i++)
                    {
                        var f=ribs[i]=Piece(i==4?"Royal plume":i%2==0?"Jade vane":"Blue vane",b=>Feather(b,i));
                        f.localPosition=P(0,-.39f,.013f*Abs(i-4));
                    }
                    break;
                case 3:case 31:case 36:case 68:
                    movement=Motion.Tassel;Piece("Silk",Lamp);moving=Piece("Tassel",Fringe);break;
                case 14:case 17:case 28:case 35:case 45:case 69:case 70:case 73:case 78:case 81:
                    movement=Motion.Lid;Piece("Reservoir",Jar);moving=Piece("Lid",Cap);break;
                case 2:case 10:case 22:case 27:case 50:case 61:case 62:case 64:
                    movement=Motion.Bobbin;Piece("Bobbin",Spindle);moving=Piece("Winding",Thread);break;
                case 1:case 8:case 9:case 15:case 23:case 30:case 41:case 42:case 47:case 65:case 72:case 75:case 79:
                    movement=Motion.Stamp;Piece("Ticket",Pass);moving=Piece("Stamp",Seal);break;
                case 16:case 18:case 19:case 29:case 46:case 71:
                    movement=Motion.Ball;Piece("Orb",Orb);moving=Piece("Meridian",Belt);break;
                case 4:case 11:case 25:case 32:case 39:case 48:case 66:case 76:case 82:
                    movement=Motion.Pinwheel;Piece("Spoke",Handle);moving=Piece("Impeller",Rotor);break;
                case 6:case 26:case 49:
                    movement=Motion.Blink;Piece("Familiar",Pet);moving=Piece("Eyes",Eyes);break;
                default:
                    Piece("Recess",Wheel);moving=Piece("Dial",Dial);break;
            }
            Art.Layer(Root,parent.gameObject.layer);
            Animate(0,0,0);
        }
        internal void Animate(float t,float action,float seconds)
        {
            if(!finish)return;
            float a=Clamp01(action);
            finish.SetFloat("_Charge",a*.37f);
            if(ribs!=null)
            {
                for(int i=0;i<ribs.Length;i++)
                {
                    float u=(i-4)/4f;
                    float spread=a+.057f*Sin(a*PI*2)*Abs(u);
                    ribs[i].localRotation=Quaternion.Euler(0,3*u,-u*(2.7f+54*spread));
                }
                return;
            }
            if(!moving)return;
            float phase=seconds*score.beat;
            float spin=score.spin*(phase*8+145*a);
            switch(movement)
            {
                case Motion.Pincers:
                    moving.localRotation=Quaternion.Euler(0,0,22*a);
                    moving.localPosition=P(.05f*a,.012f*a,.012f*a);break;
                case Motion.Cage:
                    moving.localRotation=Quaternion.Euler(8*Sin(phase),spin,10*Cos(phase*.5f));
                    moving.localScale=Vector3.one*(1+.052f*a);
                    break;
                case Motion.Shards:
                    moving.localScale=P(1+.31f*a,1,1);
                    moving.localPosition=Y(.09f*a);break;
                case Motion.Membrane:
                    moving.localPosition=Z(.035f*a);break;
                case Motion.Whale:
                    moving.localPosition=P(.281f,.058f);
                    moving.localRotation=Quaternion.Euler(0,17*Cos(seconds*4),22*Sin(seconds*6)+12*a);
                    break;
                case Motion.Tassel:
                    moving.localPosition=Y(-.315f);
                    moving.localRotation=Quaternion.Euler(0,0,14*Sin(phase)+23*a);break;
                case Motion.Lid:
                    moving.localPosition=Y(.145f*a);
                    moving.localRotation=Quaternion.Euler(0,132*a,0);break;
                case Motion.Bobbin:
                    moving.localRotation=Quaternion.Euler(0,2*spin,0);break;
                case Motion.Stamp:
                    moving.localPosition=Y(.063f);
                    moving.localRotation=Quaternion.Euler(0,0,score.spin*90*a);break;
                case Motion.Blink:
                    moving.localPosition=Y(.035f);
                    moving.localScale=P(1,1-.88f*Pow(Max(0,Cos(seconds*3.3f+1)),38),1);break;
                case Motion.Ball:
                    moving.localRotation=Quaternion.Euler(32*Sin(phase+id),25*Cos(phase),spin);
                    break;
                case Motion.Pinwheel:
                    moving.localRotation=Quaternion.Euler(0,0,spin*(id==76||id==82?3:1));break;
                default:
                    // Retain readable notches on parts the player deliberately
                    // taps, while letting flywheels coast after the flick.
                    float twist=id switch
                    {
                        7 or 13=>8*Sin(phase*2)*a, 12 or 21=>score.spin*17*a,
                        5 or 63=>score.spin*19*Sin(phase)*a, 38 or 77=>0,
                        33 or 74=>72*a, 24=>spin*3, 20=>spin*1.35f, _=>spin
                    };
                    moving.localRotation=Quaternion.Euler(0,0,twist);
                    if(id==38||id==77)moving.localScale=P(1,1+.34f*Sin(phase*4)*a,1);
                    if(id==7||id==13)moving.localPosition=Z(.009f*a);
                    break;
            }
        }
        internal void Dispose()
        {
            if(Root){Root.gameObject.SetActive(false);Object.Destroy(Root.gameObject);}
            if(finish)Object.Destroy(finish);
        }

        static void Dragon(HeroSculpt b)
        {
            Drop(b,0xD8281D,Vector3.zero,.427f,.431f,.427f,0,32);
            Drop(b,0xFF6109,P(0,.04f,-.184f),.35f,.35f,.27f,0,32);
            // Three tongues of fire over the red lacquer sphere.
            Drop(b,Gold,P(0,-.054f,-.39f),.194f,.21f,.092f,0,22);
            Drop(b,Sun,P(.055f,.073f,-.432f),.083f,.216f,.042f,-22);
            Drop(b,Sun,P(-.101f,.019f,-.423f),.061f,.147f,.039f,23);
            Drop(b,Milk,P(0,-.115f,-.467f),.090f,.118f,.041f,-12);
            Star(b,Milk,P(-.217f,.188f,-.35f),.08f);
            Star(b,Milk,P(.233f,-.075f,-.38f),.046f);
            // The flame seal is chased all around a rotating pearl. The
            // outer two seals pass through the lens just before it launches.
            for(int s=-1;s<=1;s+=2)
            {
                var q=Quaternion.Euler(0,123*s,0);
                b.Rod(0x8C201B,q*Z(-.344f),q*Z(-.393f),.231f,.201f,24);
                b.Rod(Gold,q*Z(-.391f),q*Z(-.414f),.202f,.203f,28);
                b.Rod(0xC21F24,q*Z(-.409f),q*Z(-.43f),.176f,.181f,28);
                b.Badge(Sun,q*Z(-.43f),q*Front,.15f,.014f,new(0,-.42f),
                    new(-.72f,.23f),new(-.29f,-.023f),new(.082f,1.06f),new(.32f,.252f),
                    new(.68f,.55f),new(.81f,-.241f),new(.51f,-.722f),
                    new(.005f,-.903f),new(-.6f,-.714f),new(-.78f,-.19f));
                b.Spine(Milk,Sun,q*P(0,-.094f,-.438f),Vector3.up,.045f,.124f);
                for(int k=0;k<3;k++)
                {
                    var v=q*D(.58f+.62f*k,.26f,-.34f);
                    b.Orb(k==1?Milk:Gold,v,Vector3.one*(k==1?.033f:.022f),default,10);
                }
            }
        }
        static void Claws(HeroSculpt b)
        {
            for(int i=0;i<5;i++)
            {
                float d=i*Tau/5;
                Vector3 At(float a,float h,float radius)=>P(radius*Cos(d+a),h,radius*Sin(d+a));
                b.Loft(Gold,Vector3.right,10,
                    new(At(-.59f,-.47f,.04f),0,0),new(At(-.38f,-.34f,.273f),.097f,.067f),
                    new(At(-.11f,-.2f,.405f),.073f,.051f),new(At(.052f,-.07f,.47f),.041f,.031f),
                    new(At(.27f,.149f,.454f),0,0));
                b.Orb(0x942C1C,At(-.25f,-.299f,.355f),Vector3.one*.067f);
                b.Orb(Sun,At(-.25f,-.315f,.38f),Vector3.one*.048f);
            }
            b.Rod(Ink,Y(-.487f),Y(-.402f),.093f,.19f,12);
            b.Rod(Sun,Y(-.496f),Y(-.479f),.115f,.116f);
        }
        static void Arrow(HeroSculpt b)
        {
            b.Rod(Blue,Y(-.45f),Y(.11f),.075f,.048f,8);
            b.Rod(Gold,Y(-.44f),Y(-.35f),.103f,.103f,8);
            b.Rod(Ice,Y(-.49f),Y(-.44f),.06f,.098f,8);
            for(int s=-1;s<=1;s+=2)
            {
                // Overlap alternating facets to catch edge light as the arrow turns.
                b.Loft(s>0?Blue:0x228DDC,Vector3.right,4,new(P(.27f*s,-.235f),0,0),
                    new(P(.106f*s,.008f),.142f,.057f),new(P(0,.5f),0,0));
                b.Rod(Ice,P(.28f*s,-.209f),P(.002f*s,.497f),.019f,.006f,5);
                b.Rod(Milk,P(.21f*s,-.107f),P(.003f*s,-.025f,-.054f),.019f,.016f,6);
                b.Rod(0x57E4FF,P(.166f*s,-.086f,.015f),P(.067f*s,.185f,.008f),.025f,.008f,5);
            }
            b.Spine(0x42F0FF,Milk,Y(.04f),Vector3.up,.109f,.46f);
            b.Spine(0x00A6EE,Blue,Y(.04f),Vector3.down,.109f,.355f);
            Star(b,Milk,P(0,.092f,-.11f),.09f);
        }
        static void Pins(HeroSculpt b)
        {
            for(int s=-1;s<=1;s+=2)
            {
                b.Spine(Ice,Milk,P(.158f*s,-.153f,.013f),P(s*.55f,.835f),.052f,.286f);
                b.Spine(Blue,Ice,P(.158f*s,-.153f,.013f),P(-.3f*s,-.954f),.052f,.148f);
            }
        }
        static void Drum(HeroSculpt b)
        {
            b.Rod(Ink,Z(-.154f),Z(.167f),.44f,.451f,36);
            b.Rod(Night,Z(.164f),Z(.201f),.425f,.424f,36);
            for(int j=0;j<6;j++)
            {
                var p=D(Tau*j/6,.271f,.204f);
                b.Rod(Gold,p,p+Z(.011f),.033f,.032f,8);
            }
            b.Rod(0x935BFC,Z(.2f),Z(.214f),.219f,.207f,18);
            for(int s=-1;s<=1;s+=2)
            {
                b.Rod(0x6737DF,Z(.137f*s),Z(.172f*s),.5f,.483f,36);
                Circle(b,Gold,Z(.185f*s),.452f,.04f,36);
            }
            for(int i=0;i<16;i++)
            {
                float a=i*Tau/16;
                b.Rod(0xBA88FF,D(a,.454f,-.14f),D(a+.194f,.459f,.139f),.021f,.014f,6);
                b.Rod(0x7749DE,D(a,.454f,-.14f),D(a-.194f,.459f,.139f),.021f,.014f,6);
                Dot(b,Ink,D(a,.452f,-.218f),.027f,.015f,8);
                Dot(b,Sun,D(a,.452f,-.231f),.019f,.008f,8);
            }
        }
        static void Storm(HeroSculpt b)
        {
            Dot(b,Ink,Z(-.141f),.415f,.08f,40);
            Dot(b,0x5927AF,Z(-.221f),.37f,.006f,40);
            for(int i=0;i<12;i++)
            {
                var v=D(i*Tau/12,.305f,-.23f);
                if(i%3==0)Star(b,Milk,v,.045f);
                else Dot(b,0xDEBDFF,v,.013f,.009f,8);
            }
            Bolt(b,Gold,-.231f,.288f);Bolt(b,0xFFF650,-.245f,.248f);
        }
        static void Whale(HeroSculpt b)
        {
            // Matched rings keep the cheek and belly seams clean in close-up.
            const int n=40;
            b.Loft(Milk,Vector3.right,n,new(P(-.1f,-.287f),0,0),
                new(P(-.1f,-.258f),.175f,.114f),new(P(-.1f,-.198f),.296f,.181f),
                new(P(-.1f,-.11f),.361f,.238f));
            b.Loft(Blue,Vector3.right,n,new(P(-.1f,-.11f),.361f,.238f),
                new(P(-.1f,-.029f),.388f,.25f),new(P(-.1f,.056f),.385f,.244f));
            b.Loft(0x0FD7EB,Vector3.right,n,new(P(-.1f,.056f),.385f,.244f),
                new(P(-.1f,.119f),.345f,.216f),new(P(-.1f,.197f),.255f,.164f),
                new(P(-.1f,.235f),.161f,.106f),new(P(-.1f,.256f),0,0));
            for(int s=-1;s<=1;s+=2)
            {
                Drop(b,Ink,P(-.253f,-.037f,.217f*s),.039f,.046f,.035f);
                Drop(b,0xFF9E83,P(-.201f,-.079f,.235f*s),.034f,.013f,.013f);
                Drop(b,Milk,P(-.265f,-.021f,.245f*s),.011f,.015f,.011f);
                Drop(b,Blue,P(.031f,-.124f,.223f*s),.133f,.054f,.063f,-31);
                if(s<0)Star(b,Sun,P(-.091f,.077f,.25f*s),.065f);
                if(s<0)Star(b,Milk,P(.03f,.13f,.212f*s),.035f);
            }
            b.Rod(Gold,P(-.306f,.153f),P(-.356f,.307f),.077f,.091f,7);
            b.Rod(Sun,P(-.33f,.216f),P(-.336f,.234f),.087f,.088f,9);
            for(int i=0;i<5;i++)b.Spine(Sun,Milk,P(-.355f,0)+P(.074f*Sin(Tau*i/5),.299f,.074f*Cos(Tau*i/5)),Vector3.up,.032f,.05f);
        }
        static void Tail(HeroSculpt b)
        {
            Drop(b,Blue,P(.024f,.024f),.157f,.077f,.092f,36);
            Drop(b,Teal,P(.105f,.152f),.112f,.055f,.073f,-42);
            Drop(b,0x0ABBDC,P(.168f,.089f),.117f,.053f,.095f,14);
        }
        static void Hinge(HeroSculpt b)
        {
            b.Rod(Ink,Y(-.498f),Y(-.246f),.045f,.038f);
            var p=Y(-.39f);
            Dot(b,Gold,p+Z(.105f),.099f,.19f);
            Dot(b,Night,p-Z(.084f),.077f);
            Dot(b,Teal,p-Z(.098f),.061f);
            Star(b,Milk,p-Z(.113f),.054f);
        }
        static void Feather(HeroSculpt b,int i)
        {
            bool center=i==4;
            float length=center?.919f:i%2==0?.855f:.805f;
            int c=i%2==0?0x028782:Night;
            b.Rod(Gold,Y(0),Y(.61f),.019f,.008f,8);
            b.Loft(c,Vector3.right,12,new(Y(.13f),.016f,.009f),new(Y(.4f),.063f,.015f),
                new(Y(length-.2f),.115f,.022f),new(Y(length-.097f),.109f,.021f),new(Y(length),0,0));
            b.Rod(Sun,Y(.09f)-Z(.018f),Y(length-.24f)-Z(.025f),.012f,.006f,6);
            for(int s=-1;s<=1;s+=2)
                for(int k=0;k<5;k++)
                {
                    float y=.198f+.068f*k;
                    b.Rod(k%2==0?Teal:Gold,P(0,y,-.015f),P((.05f+.012f*k)*s,y+.104f,-.013f),.011f,.004f,6);
                }
            var eye=Y(length-.16f);
            Drop(b,Gold,eye-Z(.015f),.091f,.136f,.02f);
            Drop(b,Teal,eye-Z(.026f),.077f,.112f,.02f);
            Drop(b,Night,eye-Z(.038f),.056f,.078f,.018f);
            Drop(b,center?0xFF684F:Blue,eye-Z(.044f),.039f,.053f,.018f);
            Star(b,Milk,eye-Z(.061f),.034f);
        }
        void Lamp(HeroSculpt b)
        {
            if(id==31)
            {
                b.Loft(body,Vector3.right,24,new(Y(-.241f),.368f,.368f),new(Y(-.157f),.267f,.267f),
                    new(Y(.177f),.221f,.221f),new(Y(.281f),.163f,.163f),new(Y(.336f),.008f,.008f));
                b.Rod(Gold,Y(-.278f),Y(-.23f),.366f,.381f,24);
                b.Rod(Night,Y(-.282f),Y(-.28f),.332f,.332f,24);
                b.Rod(Night,Y(-.262f),Y(-.211f),.382f,.368f,24);
                b.Rod(0xA04519,Y(-.196f),Y(-.145f),.334f,.293f,24);
                b.Rod(Night,Y(.14f),Y(.18f),.245f,.232f,24);
                b.Rod(0xA04519,Y(.236f),Y(.26f),.202f,.201f,24);
                Plate(b,Night,P(0,-.004f,-.244f),.196f,.196f,.063f,45);
                Star(b,Sun,P(0,-.004f,-.277f),.117f);
            }
            else
            {
                int sides=id==68?6:20;
                b.Loft(body,Vector3.right,sides,new(Y(-.272f),.168f,.168f),new(Y(-.181f),.288f,.288f),
                    new(Y(0),.326f,.326f),new(Y(.205f),.299f,.299f),new(Y(.333f),.148f,.148f));
                for(int i=0;i<8;i++)
                {
                    var x=P(Cos(i*Tau/8),0,Sin(i*Tau/8));
                    b.Loft(id==36?Night:Gold,x,6,new(x*.164f-Y(.267f),.012f,.016f),
                        new(x*.29f-Y(.181f),.012f,.013f),new(x*.325f,.012f,.014f),
                        new(x*.3f+Y(.205f),.012f,.013f),new(x*.148f+Y(.327f),.012f,.016f));
                }
                b.Rod(Night,Y(-.32f),Y(-.265f),.131f,.215f,12);
                b.Rod(Gold,Y(-.284f),Y(-.248f),.209f,.208f,12);
                var rear=P(0,.04f,.316f);
                Drop(b,Gold,rear,.147f,.173f,.035f);
                Drop(b,Red,rear+Z(.013f),.131f,.156f,.033f);
                b.Badge(Milk,rear+Z(.046f),Quaternion.identity,.124f,.012f,Vector2.zero,
                    new(0,1),new(.24f,.23f),new(.81f,0),new(.24f,-.23f),new(0,-1),new(-.24f,-.23f),
                    new(-.81f,0),new(-.24f,.23f));
                for(int s=-1;s<=1;s+=2)
                {
                    b.Rod(Sun,Y(.186f*s),Y(.204f*s),s>0?.304f:.29f,s>0?.31f:.27f,20);
                    Drop(b,Sun,P(s*.324f,.046f),.016f,.045f,.039f);
                }
                var p=P(0,.04f,-.316f);
                Drop(b,Gold,p,.158f,.176f,.041f);
                Drop(b,Red,p-Z(.016f),.141f,.156f,.033f);
                if(id==3)Star(b,Sun,p-Z(.05f),.131f);
                else if(id==36)Bolt(b,Milk,-.368f,.118f);
                else Drop(b,Sun,p-Z(.036f),.091f,.104f,.024f);
            }
            b.Rod(Gold,Y(.302f),Y(.36f),.205f,.136f,12);
            Circle(b,Ink,Y(.408f),.078f,.021f,14);
        }
        void Fringe(HeroSculpt b)
        {
            if(id==31)
            {
                b.Rod(Gold,Y(.091f),Y(-.056f),.031f,.034f);
                Drop(b,Red,Y(-.056f),.089f,.092f,.089f);
                b.Rod(Gold,Y(-.079f),Y(-.056f),.092f,.093f);
                return;
            }
            b.Rod(Sun,Vector3.zero,Y(-.042f),.04f,.031f);
            for(int i=-2;i<=2;i++)
                b.Rod(i%2==0?Red:Gold,Y(-.042f),P(i*.041f,-.188f+.011f*Abs(i)),.019f,.023f,7);
        }
        void Jar(HeroSculpt b)
        {
            bool can=id==17||id==70;
            bool siren=id==78;
            b.Rod(Ink,Y(-.496f),Y(-.408f),.247f,.314f);
            b.Rod(Gold,Y(-.45f),Y(-.42f),.301f,.311f);
            b.Loft(body,Vector3.right,20,new(Y(-.435f),.288f,.288f),
                new(Y(-.318f),.33f,.33f),new(Y(.124f),.331f,.331f),
                new(Y(.251f),can?.322f:.205f,can?.322f:.205f),new(Y(.32f),.137f,.137f));
            b.Rod(Ink,Y(.295f),Y(.36f),.174f,.174f);
            for(int s=-1;s<=1;s+=2)
            {
                float y=s*.216f-.085f;
                b.Rod(can?Gold:trim,Y(y),Y(y+.035f),.343f,.343f,24);
            }
            var p=P(0,-.076f,-.321f);
            if(can)
            {
                for(int j=0;j<22;j++)
                {
                    var a=P(.33f*Sin(Tau*j/22),0,.33f*Cos(Tau*j/22));
                    b.Rod(0xAA6128,a-Y(.28f),a+Y(.117f),.009f,.009f,4);
                }
                Plate(b,Night,p,.229f,.219f,.078f,45);
                Star(b,Gold,p-Z(.043f),.108f);
            }
            else if(id==28||id==73||id==69)
            {
                Dot(b,Milk,p,.172f,.037f);Dot(b,Night,p-Z(.037f),.147f);
                for(int i=0;i<3;i++)
                {
                    var q=p+D(i*Tau/3,.067f,-.054f);
                    Drop(b,i==1?trim:body,q,.036f+.009f*i,.036f+.009f*i,.026f);
                }
            }
            else if(id==81)
            {
                Drop(b,Milk,p,.176f,.17f,.042f);
                Drop(b,Red,p-Z(.036f),.053f,.111f,.024f,-28);
                b.Rod(0x45D987,p+P(.05f,.084f,-.059f),p+P(.015f,.138f,-.057f),.023f,.009f,8);
            }
            else
            {
                Dot(b,Night,p,.172f,.03f);
                if(siren)Bolt(b,Sun,-.355f,.135f);
                else
                {
                    Drop(b,trim,p-Z(.031f),.106f,.065f,.022f,-26);
                    b.Rod(Ink,p+P(-.084f,-.038f,-.058f),p+P(.084f,.038f,-.058f),.012f,.012f,6);
                }
            }
        }
        void Cap(HeroSculpt b)
        {
            float radius=id==17||id==70?.36f:.212f;
            b.Rod(id==17?0xB87A38:Gold,Y(.281f),Y(.389f),radius,radius*.89f);
            b.Rod(Night,Y(.367f),Y(.414f),radius*.944f,radius*.77f);
            b.Rod(trim,Y(.403f),Y(.467f),radius*.7f,radius*.57f,12);
            b.Rod(Gold,Y(.447f),Y(.488f),.09f,.089f,8);
        }
        void Spindle(HeroSculpt b)
        {
            b.Rod(Ink,Y(-.493f),Y(.493f),.122f,.123f,12);
            b.Rod(body,Y(-.367f),Y(.367f),.216f,.228f,20);
            for(int s=-1;s<=1;s+=2)
            {
                b.Rod(Gold,Y(.303f*s),Y(.384f*s),.347f,.352f,16);
                b.Rod(Night,Y(.366f*s),Y(.43f*s),.359f,.275f,16);
                b.Rod(trim,Y(.414f*s),Y(.464f*s),.275f,.196f,16);
            }
        }
        void Thread(HeroSculpt b)
        {
            int wraps=id==10?3:id==62?4:6;
            for(int i=0;i<wraps*14;i++)
            {
                Vector3 At(int j)=>P(.244f*Cos(Tau*j/14),-.293f+.586f*j/(wraps*14),.244f*Sin(Tau*j/14));
                b.Rod(i%14==3?Sun:id==10?Ink:trim,At(i),At(i+1),.235f/wraps,.235f/wraps,6);
            }
            if(id==10||id==50)
            {
                for(int j=0;j<8;j++)
                {
                    float a=Tau*j/8;
                    var x=P(Cos(a),0,Sin(a));
                    b.Spine(Gold,Milk,x*.25f,x,.046f,.095f);
                }
            }
        }
        void Pass(HeroSculpt b)
        {
            Plate(b,Ink,Vector3.zero,.676f,1,.112f);
            Plate(b,body,Z(-.028f),.653f,.964f,.095f);
            Plate(b,Milk,P(0,.068f,-.074f),.568f,.683f,.034f);
            if(id==1||id==47||id==65||id==72)
            {
                Plate(b,Night,P(0,.295f,-.105f),.425f,.092f,.024f);
                for(int h=-1;h<=1;h+=2)
                {
                    Plate(b,Ice,P(.116f*h,.295f,-.118f),.158f,.067f,.017f);
                    Dot(b,Sun,P(.182f*h,-.165f,-.106f),.044f);
                }
            }
            else
            {
                for(int i=0;i<3;i++)
                {
                    Plate(b,i==1?trim:body,P(0,.352f-.058f*i,-.094f),.467f,.035f,.019f);
                    Plate(b,i==1?trim:body,P(0,-.11f-.05f*i,-.094f),.467f,.032f,.019f);
                }
            }
            // The punched control strip encodes the catalogue number.
            for(int i=0;i<7;i++)
                Plate(b,(id&(1<<i))>0?Ink:Milk,P((i-3)*.076f,-.364f,-.077f),.043f,.096f,.023f);
            Plate(b,Gold,P(0,.407f,.057f),.512f,.04f,.014f);
            Plate(b,body,P(0,.122f,.058f),.486f,.386f,.021f);
            Plate(b,Milk,P(0,.125f,.076f),.204f,.204f,.022f,45);
            Plate(b,body,P(0,.125f,.091f),.134f,.134f,.014f,45);
            for(int i=0;i<8;i++)
                Plate(b,i%3==0?Gold:Milk,P(.215f-i*.061f,-.244f,.061f),.019f+.007f*(i%3),.171f-.031f*(i%2),.019f);
        }
        void Seal(HeroSculpt b)
        {
            Plate(b,body,Z(-.108f),.246f,.246f,.027f,45);
            Dot(b,Ink,Z(-.123f),.123f);
            if(id==1)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    Plate(b,Ice,P(.047f*s,0,-.146f),.054f,.134f,.015f);
                    b.Spine(Ice,Milk,P(.047f*s,.062f,-.151f),Vector3.up,.029f,.046f);
                }
            }
            else if(id==23||id==72)Bolt(b,trim,-.142f,.112f);
            else if(id==30||id==8||id==79)
            {
                b.Rod(Sun,P(-.076f,0,-.151f),P(-.022f,-.053f,-.151f),.016f,.016f,8);
                b.Rod(Sun,P(-.022f,-.053f,-.151f),P(.072f,.051f,-.151f),.016f,.016f,8);
            }
            else Star(b,Sun,Z(-.142f),.098f);
        }
        void Orb(HeroSculpt b)
        {
            Drop(b,body,Vector3.zero,.428f,.428f,.428f,0,26);
            if(id==71)
            {
                Drop(b,Red,P(.141f,0),.296f,.381f,.399f,0,24);
                Star(b,Milk,P(-.132f,.066f,-.408f),.109f);
            }
            if(id==16||id==18)
                for(int i=0;i<11;i++)
                {
                    var p=D(Tau*i/11,.239f,-.319f);
                    Drop(b,i%2==0?Sun:Milk,p,.081f,.089f,.079f);
                }
            if(id==19)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    Drop(b,Milk,P(.164f*s,.072f,-.359f),.111f,.116f,.072f);
                    Drop(b,Ink,P(.164f*s,.072f,-.419f),.065f,.081f,.035f);
                    Drop(b,Gold,P(.165f*s,.174f,-.347f),.124f,.049f,.047f,22*s);
                }
                Drop(b,Gold,P(0,-.095f,-.404f),.126f,.079f,.043f);
            }
        }
        void Belt(HeroSculpt b)
        {
            for(int s=-1;s<=1;s+=2)
            {
                float z=s*.202f;
                Circle(b,trim,Z(z),.381f,.021f,28);
                for(int i=0;i<6;i++)Drop(b,Gold,D(i*Tau/6,.378f,z),.032f,.032f,.032f,0,8);
            }
        }
        void Handle(HeroSculpt b)
        {
            Dot(b,Ink,Z(.106f),.139f,.19f);
            Dot(b,Gold,Z(-.083f),.123f);
            Dot(b,trim,Z(-.098f),.079f);
            if(id==11||id==66||id==76)b.Rod(Ink,P(0,-.476f,.088f),Z(.068f),.026f,.034f,8);
        }
        void Rotor(HeroSculpt b)
        {
            int n=id==76?4:id==25||id==32||id==4?2:id==48?3:id==82?6:7;
            for(int i=0;i<n;i++)
            {
                float a=i*Tau/n;
                Vector3 Q(float x,float y,float z=0)=>D(a,x,z)+D(a+PI*.5f,y);
                b.Loft(i%2==0?body:trim,Vector3.forward,8,new(Q(.051f,0),.013f,.019f),
                    new(Q(.234f,.057f),.028f,.094f),new(Q(.368f,.102f),.016f,.087f),new(Q(.478f,.117f),0,0));
                b.Rod(Gold,Q(.068f,0,-.032f),Q(.436f,.117f,-.019f),.014f,.004f,6);
                if(n==2)
                {
                    b.Loft(trim,Vector3.forward,8,new(Q(.068f,0),.01f,.031f),new(Q(.253f,-.111f),.017f,.067f),
                        new(Q(.374f,-.159f),0,0));
                }
            }
        }
        void Pet(HeroSculpt b)
        {
            if(id==49)
            {
                Drop(b,body,P(-.079f,.008f),.361f,.221f,.164f,0,26);
                Drop(b,Milk,P(-.127f,-.08f),.307f,.171f,.154f,4,26);
                b.Loft(Gold,Vector3.forward,8,new(P(-.122f,.165f),.039f,.091f),
                    new(P(-.008f,.257f),.031f,.084f),new(P(.145f,.3f),0,0));
                b.Loft(Red,Vector3.forward,8,new(P(.19f,.005f),.034f,.042f),
                    new(P(.37f,.078f),.066f,.082f),new(P(.504f,.211f),0,0));
                b.Loft(Gold,Vector3.forward,8,new(P(.192f,0),.032f,.046f),
                    new(P(.378f,-.071f),.069f,.072f),new(P(.474f,-.193f),0,0));
                Drop(b,0xF65A3B,P(-.428f,-.051f),.048f,.027f,.064f);
                Drop(b,0xFB8356,P(-.417f,-.093f),.044f,.024f,.057f);
                for(int k=0;k<3;k++)
                    Drop(b,k==1?Gold:Milk,P(.018f+.063f*k,.048f,-.151f+.012f*k),.022f,.113f,.024f,-14);
                Drop(b,Gold,P(-.04f,-.084f,-.156f),.127f,.053f,.026f,-29);
                return;
            }
            Drop(b,id==6?Ink:body,P(0,-.047f),.422f,.296f,.174f);
            for(int s=-1;s<=1;s+=2)
            {
                b.Spine(Ink,body,P(s*.252f,.14f),P(.491f*s,.871f),.177f,.311f);
                b.Spine(body,Milk,P(s*.268f,.146f,-.089f),P(.491f*s,.871f),.096f,.186f);
                for(int j=0;j<2;j++)
                    b.Rod(Sun,P(.26f*s,-.115f,-.132f),P(.486f*s,-.157f+.089f*j,-.131f),.013f,.007f,6);
            }
            Drop(b,Gold,P(0,-.095f,-.177f),.061f,.037f,.023f);
        }
        void Eyes(HeroSculpt b)
        {
            for(int s=-1;s<=1;s+=2)
            {
                if(id==49)
                {
                    if(s>0)continue;
                    Drop(b,Milk,P(-.271f,0,-.14f),.084f,.084f,.033f);
                    Drop(b,Ink,P(-.285f,.003f,-.17f),.062f,.062f,.029f);
                    Drop(b,Ice,P(-.311f,.028f,-.197f),.017f,.017f,.011f);
                    continue;
                }
                var q=P((id==49?.28f:.158f)*s,0,-.155f);
                Drop(b,trim,q,.103f,.067f,.044f,17*s);
                Drop(b,Ink,q-Z(.029f),.031f,.068f,.031f);
                Drop(b,Milk,q+P(.011f,.016f,-.063f),.014f,.019f,.009f);
            }
        }
        static void Stick(HeroSculpt b,int side)
        {
            Vector3 End(float y)=>P(side*(.083f+.21f*(y+.28f)),y,.043f*side);
            b.Rod(side>0?Gold:0xFF5541,End(-.464f),End(.41f),.047f,.028f,9);
            b.Rod(Ink,End(-.44f),End(-.14f),.055f,.046f,9);
            b.Rod(Teal,End(.402f),End(.455f),.035f,.028f,9);
            for(int k=0;k<4;k++)
            {
                float y=-.43f+k*.079f;
                b.Rod(k%2==0?Milk:Red,End(y),End(y+.028f),.058f,.057f,9);
            }
            b.Orb(Gold,End(-.438f),Vector3.one*.068f);
        }
        void Wheel(HeroSculpt b)
        {
            if(id==12)
            {
                Plate(b,0x9B321F,Vector3.zero,.768f,.609f,.144f);
                Plate(b,Ink,Z(-.049f),.819f,.641f,.087f);
                for(int i=-2;i<=2;i++)
                {
                    Plate(b,i%2==0?Gold:Red,P(0,.112f*i,-.091f),.742f,.048f,.035f);
                    Plate(b,Ink,P(.117f*i,0,.08f),.064f,.397f,.018f);
                }
                return;
            }
            if(id==43||id==44)
            {
                Circle(b,body,Vector3.zero,.416f,.068f,36);
                Circle(b,Gold,Z(.012f),.478f,.018f);
                if(id==44)
                {
                    for(int i=-4;i<=4;i++)
                    {
                        float x=i*.063f;
                        b.Rod(Sun,P(x,-Sqrt(.4f*.4f-x*x)),P(x,-.041f),.022f,.008f,6);
                    }
                }
                return;
            }
            bool vinyl=id==24;
            b.Rod(vinyl?Ink:body,Z(-.068f),Z(.096f),.495f,.494f,40);
            Dot(b,vinyl?Night:Gold,Z(-.064f),.477f,.026f,40);
            Dot(b,id==20?0xA65D2C:Ink,Z(-.089f),.442f,.015f,40);
            if(vinyl)
            {
                for(int i=0;i<6;i++)Circle(b,0x273760,Z(-.104f),.24f+.036f*i,.006f,44);
                return;
            }
            int n=id==40||id==80?12:score.accent+6;
            for(int i=0;i<n;i++)
            {
                float a=Tau*i/n;
                if(id==40||id==80||id==37||id==67)
                    b.Rod(i%3==0?Gold:Milk,D(a,.429f,-.11f),D(a,i%3==0?.335f:.381f,-.11f),.014f,.012f,6);
                else Dot(b,i%2==0?Gold:trim,D(a,.408f,-.104f),.017f,.015f,8);
            }
        }
        void Dial(HeroSculpt b)
        {
            switch(id)
            {
                case 43:case 44:
                    int count=id==43?22:7;
                    for(int i=0;i<count;i++)
                    {
                        float a=(i-count*.5f)*Tau/(id==43?22:24);
                        var q=D(a+PI*.5f,.417f,-.067f);
                        Drop(b,i%2==0?Gold:trim,q,.035f,.067f,.035f,a*Rad2Deg+20,8);
                    }
                    return;
                case 5:case 63:
                    for(int s=-1;s<=1;s+=2)
                    {
                        var p=P(.145f*s,-.093f+.074f*s,-.116f);
                        Drop(b,trim,p,.095f,.073f,.028f,23);
                        b.Rod(body,p+P(.066f,0),p+P(.066f,.297f),.018f,.018f,8);
                    }
                    b.Rod(trim,P(-.079f,.127f,-.126f),P(.207f,.279f,-.126f),.036f,.036f,8);
                    return;
                case 7:case 13:
                    Dot(b,Milk,Z(-.104f),.334f,.021f,30);
                    for(int i=0;i<3;i++)
                    {
                        var p=D(Tau*i/3,.134f,-.126f);
                        Drop(b,body,p,.086f,.14f,.023f,120*i);
                    }
                    Dot(b,Gold,Z(-.152f),.063f);
                    return;
                case 12:
                    for(int i=-1;i<=1;i++)
                    {
                        float x=i*.231f;
                        b.Rod(Sun,P(x,-.453f,-.126f),P(x,.4f,-.126f),.017f,.036f,8);
                        for(int j=-1;j<=1;j++)
                        {
                            var p=P(x,.021f+.185f*j,-.142f);
                            Plate(b,(i+j)%2==0?0xF95627:body,p,.168f,.171f,.136f,j*8);
                            Plate(b,0xA63811,p-Z(.068f),.025f,.144f,.013f,-31+j*8);
                        }
                    }
                    return;
                case 20:
                    Dot(b,Gold,Z(-.104f),.353f,.021f,30);
                    for(int i=0;i<17;i++)
                    {
                        var p=D(i*Tau/17,.18f+.111f*Sin(14*i),-.126f);
                        Drop(b,i%2==0?Sun:0xB66D2F,p,.019f,.036f,.011f,i*49,8);
                    }
                    return;
                case 24:
                    Dot(b,body,Z(-.104f),.18f,.011f,24);
                    Dot(b,trim,Z(-.115f),.112f,.008f);
                    Dot(b,Ink,Z(-.123f),.056f);
                    for(int s=-1;s<=1;s+=2)
                        for(int i=0;i<3;i++)
                            b.Rod(i==0?trim:body,P(.23f*s,.032f*i*s,-.111f),P(.39f*s,.057f*i*s,-.111f),.01f,.019f,6);
                    return;
                case 33:case 74:
                    for(int j=0;j<8;j++)
                    {
                        float a=j*Tau/8;
                        b.Rod(j%2==0?body:trim,D(a,.29f,-.111f),D(a+.79f,.193f,-.123f),.06f,.016f,7);
                    }
                    Drop(b,id==33?Blue:Gold,Z(-.12f),.183f,.183f,.051f);
                    Star(b,Milk,P(-.053f,.054f,-.169f),.064f);
                    return;
                case 34:case 83:
                    for(int i=0;i<8;i++)
                    {
                        float a=i*Tau/8;
                        b.Spine(i%2==0?body:trim,Milk,D(a,.11f,-.118f),D(a,1),.047f,.228f);
                    }
                    Drop(b,trim,Z(-.141f),.116f,.116f,.036f);
                    Star(b,Milk,Z(-.177f),.103f);
                    return;
                case 37:case 67:
                    Circle(b,body,Z(-.111f),.18f,.008f,24);
                    b.Rod(trim,Z(-.126f),P(.245f,.16f,-.126f),.023f,.006f,6);
                    Dot(b,trim,P(-.113f,.135f,-.132f),.037f);
                    Dot(b,body,P(.06f,-.199f,-.132f),.029f);
                    break;
                case 38:case 77:
                    for(int j=-3;j<=3;j++)
                        Plate(b,j%2==0?body:trim,P(j*.077f,0,-.123f),.047f,.237f+.206f*Cos(j*1.83f+id),.032f);
                    return;
                case 40:case 80:
                    b.Rod(Milk,Z(-.116f),P(.236f,.156f,-.116f),.024f,.01f,8);
                    b.Rod(body,Z(-.123f),P(-.14f,.124f,-.123f),.031f,.012f,8);
                    break;
            }
            Dot(b,Gold,Z(-.126f),.055f,.029f,12);
        }
    }
}
