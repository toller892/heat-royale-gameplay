using UnityEngine;
using Ring = HeatRoyale.HeroSculpt.Ring;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        const int Ink = 0x161932, Navy = 0x29385c, Black = 0x090f22, Steel = 0x536887;
        const int Chili = 0xff3416, Ruby = 0xc81731, Wine = 0x831939, Tangerine = 0xff7114;
        const int Gold = 0xffb51b, Lemon = 0xffdf42, Cream = 0xfff3d9, Ice = 0xb3edff;
        const int Hair = 0x271931, Leaf = 0x36af45;
        const float Tau = 2f * Mathf.PI;
        const float SambalTip = 0.861f;

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Vector2 P(float x, float y) => new Vector2(x, y);

        // Shared silhouette on the hat, the necklace, the tank and both gun panels.
        static void Flame(HeroSculpt b, Vector3 p, Quaternion q, float h, int color)
        {
            b.Badge(color, p, q, h, 0.046f * h, P(0f,-0.16f),
                P(-0.33f,-0.39f), P(-0.45f,-0.18f), P(-0.406f,0.09f), P(-0.27f,0.291f),
                P(-0.24f,0.042f), P(-0.088f,0.242f), P(0.019f,0.577f),
                P(0.208f,0.337f), P(0.262f,0.093f), P(0.365f,0.224f),
                P(0.448f,-0.072f), P(0.393f,-0.271f), P(0.235f,-0.441f),
                P(0.027f,-0.514f), P(-0.185f,-0.48f));
        }

        // Rounded lip at each end of a pressure vessel. End faces use
        // separate normals so the flat printed panels stay perfectly planar.
        static void Barrel(HeroSculpt b, int c, float a, float z, float r, float fillet = 0.009f, float y = 0f)
        {
            float f = Mathf.Min(fillet, Mathf.Min(r * 0.49f, (z - a) * 0.37f));
            Ring RingAt(float depth, float radius) => new Ring(V(0f,y,depth), radius, radius);
            b.Loft(c, Vector3.right, 32,
                RingAt(a, r - f), RingAt(a + f * 0.2929f, r - f * 0.2929f), RingAt(a + f, r),
                RingAt(z - f, r), RingAt(z - f * 0.2929f, r - f * 0.2929f), RingAt(z, r - f));
            b.Rod(c, V(0f,y,a), V(0f,y,z), r - f, -1f, 32);
        }

        static void Grip(HeroSculpt b, int trim, int finger)
        {
            // Finger guard, grip and pad.
            b.Box(Ink, V(0,-0.21f,-0.036f), V(0.127f,0.309f,0.149f), 0.033f, V(11,0,0), 2);
            b.Box(trim, V(0,-0.327f,-0.064f), V(0.151f,0.051f,0.161f), 0.016f, V(11,0,0));
            b.Box(Navy, V(0,-0.325f,-0.063f), V(0.157f,0.022f,0.164f), 0.008f, V(11,0,0));
            b.Box(Ink, V(0,-0.248f,0.091f), V(0.04f,0.024f,0.158f), 0.012f);
            b.Box(Ink, V(0,-0.198f,0.17f), V(0.042f,0.119f,0.025f), 0.012f);
            b.Box(finger, V(0,-0.189f,0.069f), V(0.028f,0.085f,0.027f), 0.01f, V(22,0,0));

        }

        static void Kettle(HeroSculpt b)
        {
            Grip(b,Ruby,Gold);
            // Enamel squeeze bottle and stepped, tapered nozzle.
            Barrel(b, Ruby, -0.239f,0.504f,0.18f,0.026f);
            Barrel(b, Chili, -0.188f,0.438f,0.194f,0.019f);
            Barrel(b, Ink, 0.414f,0.549f,0.213f);
            Barrel(b, Gold, 0.433f,0.481f,0.222f);
            Barrel(b, Lemon, 0.442f,0.451f,0.223f);
            b.Rod(Chili, V(0,0,0.545f), V(0,0,0.746f),0.181f,0.132f,32);
            Barrel(b, Ruby, 0.689f,0.763f,0.155f);
            Barrel(b, Gold, 0.749f,0.825f,0.168f);
            Barrel(b, Lemon, 0.759f,0.774f,0.17f);
            Barrel(b, Ink, 0.812f,0.846f,0.131f);
            Barrel(b, Chili, 0.842f,0.859f,0.089f);
            b.Rod(Wine, V(0,0,0.855f), V(0,0,SambalTip),0.055f,-1,24);

            // Secondary yellow canister with a fired-enamel flame medallion.
            b.Box(Ink,V(0,0.164f,0.146f), V(0.132f,0.084f,0.325f),0.024f);
            Barrel(b, Gold, -0.084f,0.397f,0.092f,0.012f,0.25f);
            foreach (float z in new[] {-0.084f,0.394f})
            {
                Barrel(b, Ruby,z-0.025f,z+0.025f,0.103f,0.009f,0.25f);
                Barrel(b, Chili,z-0.019f,z-0.007f,0.104f,0.004f,0.25f);
            }
            b.Orb(Lemon,V(0,0.25f,0.41f),V(0.086f,0.086f,0.066f),default,20);
            Barrel(b, Ink,-0.129f,-0.102f,0.081f,0.005f,0.25f);
            Barrel(b, Cream,-0.137f,-0.126f,0.064f,0.003f,0.25f);
            Flame(b,V(0,0.25f,-0.137f),Quaternion.Euler(0,180,0),0.094f,Chili);
            b.Box(0xffed7b,V(-0.047f,0.329f,0.145f),V(0.026f,0.009f,0.337f),0.004f,V(0,0,30));

            for (int s = -1; s <= 1; s += 2)
            {
                b.Rod(Gold,V(s*0.146f,0,0.224f), V(s*0.204f,0,0.224f),0.109f,-1f,28);
                b.Rod(Cream,V(s*0.204f,0,0.224f),V(s*0.215f,0,0.224f),0.091f,-1f,28);
                Flame(b,V(s*0.215f,0,0.224f), Quaternion.Euler(0,90*s,0),0.14f,Ruby);
                b.Loft(Gold, Vector3.up, 12,
                    new Ring(V(s*0.143f,-0.056f,-0.162f),0.017f,0.017f),
                    new Ring(V(s*0.20f,-0.059f,-0.131f),0.02f,0.02f),
                    new Ring(V(s*0.22f,-0.069f,-0.079f),0.02f,0.02f),
                    new Ring(V(s*0.215f,-0.089f,0.004f),0.02f,0.02f),
                    new Ring(V(s*0.177f,-0.118f,0.061f),0.019f,0.019f),
                    new Ring(V(s*0.145f,-0.136f,0.071f),0.018f,0.018f));
                for(int j=0;j<3;j++)
                    b.Box(Ruby,V(s*0.179f,0.073f,0.093f-j*0.039f),V(0.016f,0.061f,0.015f),
                        0.006f,V(-18,0,-s*21));
            }

            PressureFace(b);
        }

        // The GLB's rear cap also accepts this animated gauge in first person.
        static void PressureFace(HeroSculpt b)
        {
            Barrel(b, Wine,-0.252f,-0.201f,0.173f);
            Barrel(b, Ink,-0.277f,-0.244f,0.156f);
            Barrel(b, Gold,-0.289f,-0.267f,0.151f);
            Barrel(b, Navy,-0.292f,-0.284f,0.126f);
            for(int i=0;i<=12;i++)
            {
                float a = (i-6)*0.289f;
                b.Box(i<7 ? Lemon : i<10 ? Gold : Chili,V(Mathf.Sin(a)*0.096f,Mathf.Cos(a)*0.096f,-0.295f),
                    V(0.012f,i%3==0 ? 0.039f : 0.022f,0.006f),0.002f,V(0,0,-a*Mathf.Rad2Deg));
            }
            b.Box(Chili,V(0,-0.074f,-0.299f),V(0.085f,0.02f,0.007f),0.003f);
        }

        static Transform Gun(Transform parent, bool overlay, out Transform needle)
        {
            Transform t = Art.Group(parent,"Sambal • Pressure Blaster");
            HeroSculpt.Part(t,"Sambal shell",Kettle,overlay);
            needle=Needle(t,overlay);
            return t;
        }

        static Transform Needle(Transform t,bool overlay)
        {
            var needle=HeroSculpt.Part(t,"Pressure dial",b =>
            {
                b.Box(Cream,V(0,0.034f,-0.302f),V(0.011f,0.093f,0.006f),0.002f);
                b.Rod(Gold,V(0,0,-0.305f),V(0,0,-0.314f),0.028f,0.025f);
                b.Rod(Chili,V(0,0,-0.314f),V(0,0,-0.319f),0.014f);
            },overlay);
            needle.localRotation = Quaternion.Euler(0,0,-18f);
            return needle;
        }

        /// <summary>Pickup with its grip just below the origin and its muzzle along +Z.</summary>
        public static Transform Blaster(Transform parent, int weapon = 1) => BuildWeapon(parent,weapon,false,out _);

        static Transform MuzzleFlash(Transform gun, bool overlay)
        {
            var flash = HeroSculpt.Part(gun,"Sambal • muzzle flare", b =>
            {
                Hoop(b,0xfffcba,.014f,.177f,.029f);
                Hoop(b,Tangerine,-.028f,.204f,.013f);
                // An open fiery rosette: the tracer departs through the
                // clear center, while short jets remain visible from behind.
                for(int j=0;j<14;j++)
                {
                    float a=j*Tau/14f;
                    var u=V(Mathf.Cos(a),Mathf.Sin(a),0);
                    float r=j%2==0?.342f:.243f;
                    b.Rod(j%3==0?Tangerine:Lemon,u*.133f-Vector3.forward*.034f,
                        u*r+Vector3.forward*.089f,.053f,.002f,6);
                    if(j%2==0)
                    {
                        b.Rod(Cream,u*.148f-Vector3.forward*.047f,u*.275f+Vector3.forward*.017f,.035f,.001f,6);
                        b.Orb(j%4==0?Chili:Gold,u*(r+.024f)+Vector3.forward*.094f,Vector3.one*.017f,default,8);
                    }
                }
            },overlay);
            flash.GetComponent<MeshRenderer>().sharedMaterial = Art.Flat;
            flash.localPosition = V(0,0,SambalTip);
            return flash;
        }

        static Transform Soda(Transform parent, bool overlay)
        {
            return HeroSculpt.Part(parent,"Iced lime", b =>
            {
                b.Rod(Cream,V(0,-0.278f,0),V(0,-0.241f,0),0.159f,0.167f,28);
                b.Rod(0x04c3bd,V(0,-0.245f,0),V(0,0.17f,0),0.165f,0.202f,28);
                b.Rod(0x067894,V(0,-0.239f,0),V(0,0.027f,0),0.171f,0.194f,28);
                b.Rod(0x84e9d9,V(0,0.141f,0),V(0,0.183f,0),0.203f,0.207f,28);
                b.Rod(Cream,V(0,0.178f,0),V(0,0.22f,0),0.23f,-1,32);
                b.Rod(0xff452b,V(-0.019f,0.151f,0),V(0.077f,0.445f,-0.021f),0.027f);
                b.Rod(Cream,V(0.037f,0.321f,-0.012f),V(0.045f,0.345f,-0.014f),0.028f);
                for(int j=0;j<5;j++)
                {
                    float a=j*Tau/5;
                    b.Box(0xd3fbff,V(0.125f*Mathf.Sin(a),0.229f,0.125f*Mathf.Cos(a)),V(0.081f,0.079f,0.082f),
                        0.014f,V(14,j*19,18));
                }
                for(int j=0;j<3;j++)
                    b.Box(Cream,V(0,-0.059f,-0.19f),V(0.153f,0.021f,0.011f),0.004f,V(0,0,j*60));
                Vector3 lime=V(-0.137f,0.228f,-0.117f);
                b.Rod(Leaf,lime,lime-Vector3.forward*0.033f,0.111f,-1f,28);
                b.Rod(0xdef772,lime-Vector3.forward*0.033f,lime-Vector3.forward*0.041f,0.093f,-1f,28);
                for(int j=0;j<4;j++)
                    b.Box(Cream,lime-Vector3.forward*0.044f,V(0.184f,0.007f,0.004f),0f,V(0,0,j*45));
            },overlay);
        }
    }
}
