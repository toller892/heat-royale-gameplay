using UnityEngine;

namespace HeatRoyale
{
    internal static class CastKicks
    {
        // Dimensions below are in millimetres above the contact patch.
        static Vector3 P(float x, float y, float z) => new Vector3(x, y, z) * .001f;

        public static void Fit(Transform footSpace, int look, int side)
        {
            var shoe = HeroSculpt.Part(footSpace, "Market kicks " + look + " " + side,
                b => Sculpt(b, look, side));
            shoe.localPosition = Vector3.down * (look == 1 ? .071f : .086f);
        }

        static void Sculpt(HeroSculpt b, int look, int side)
        {
            bool suri = look == 1, kai = look == 2;
            const int Cream = 0xFFF8E6, Ink = 0x151630;
            int upper = kai ? 0x241D3C : suri ? Cream : 0xF63930;
            int trim = kai ? 0x8641EE : suri ? 0xFF711F : 0xBA1928;
            int pop = kai ? 0xC6FF39 : suri ? 0x009FC2 : Cream;
            int foam = kai ? 0x4B397E : 0xFFF7DF;
            int sole = kai ? 0x110E21 : suri ? 0x075276 : 0x8D2033;
            int collar = suri ? 158 : 164;

            // A broad forefoot with a slightly inward toe, narrow instep and
            // round heel. Separate rubber, foam and welt profiles wrap the foot.
            Vector2[] Last(float scale, float zSign)
            {
                Vector2 Edge(float x, float z)
                {
                    x -= side * Mathf.Clamp01(z/155f) * 2f;
                    return new Vector2(x*scale, zSign*(80+(z-80)*scale));
                }
                return new[] {
                    Edge(0,-72), Edge(29,-67), Edge(50,-54), Edge(63,-30),
                    Edge(68,1), Edge(66,54), Edge(67,89), Edge(72,137),
                    Edge(71,174), Edge(64,201), Edge(49,220), Edge(28,232),
                    Edge(0,236), Edge(-28,232), Edge(-49,220), Edge(-64,201),
                    Edge(-71,174), Edge(-72,137), Edge(-67,89), Edge(-66,54),
                    Edge(-68,1), Edge(-63,-30), Edge(-50,-54), Edge(-29,-67)
                };
            }
            void Layer(int color, float bottom, float depth, float scale)
            {
                b.Badge(color, P(0,bottom,0), Quaternion.Euler(-90,0,0),
                    .001f, depth*.001f, new Vector2(0,-80), Last(scale,-1));
            }
            b.Badge(sole, P(0,3,0), Quaternion.Euler(90,0,0), .001f, 0,
                new Vector2(0,80), Last(.97f,1));
            Layer(sole,3,10,.97f);
            Layer(foam,12,20,1);
            Layer(kai ? pop : trim,31,5,.984f);
            Layer(upper,35,10,.956f);
            for (int i=0; i<9; i++)
            {
                int z = -42 + 31*i;
                float width = i == 0 ? 83 : i == 8 ? 96 : i < 5 ? 116 : 128;
                b.Box(i == 7 ? trim : sole, P(0,3,z), P(width,6,18), .002f);
            }

            // Form the vamp and reinforced toe from cross-sections, with a
            // separate overlay following the toe's taper.
            HeroSculpt.Ring Ring(float z, float w, float h) =>
                new HeroSculpt.Ring(P(-side*2*Mathf.Clamp01(z/155f),54,z), w*.001f,h*.001f);
            b.Loft(upper,Vector3.right,20,
                Ring(-69,0,0), Ring(-59,39,31), Ring(-31,60,44), Ring(0,65,49),
                Ring(47,63,45), Ring(90,61,39), Ring(133,67,29),
                Ring(164,68,25), Ring(196,58,21), Ring(221,32,15), Ring(230,0,0));
            b.Loft(kai ? 0x352951 : Cream,Vector3.right,20,
                Ring(143,62,26), Ring(151,69,29), Ring(170,68,27),
                Ring(196,60,23), Ring(217,43,19), Ring(229,24,12), Ring(234,0,0));
            for (int k=-2;k<=2;k++)
                b.Orb(kai ? Ink : 0xC4BDB4, P(k*14-side*2,79.7f-k*k*.68f,178),
                    P(2.3f,1.5f,2.3f),default,8);

            // Padded ankle, a contrasting rolled rim around the sock and
            // a stitched pull tab at the back.
            b.Rod(upper,P(0,38,1),P(0,collar-19,1),.065f,.061f,20);
            b.Rod(trim,P(0,collar-28,1),P(0,collar-8,1),.065f,.068f,20);
            b.Rod(kai ? Ink : pop,P(0,collar-9,1),P(0,collar,1),.068f,.062f,20);
            b.Box(trim,P(0,96,-59),P(40,120,21),.009f);
            b.Box(pop,P(0,115,-68),P(14,69,7),.003f);

            // The tongue and lacing share a pitched local frame.
            Vector3 tilt = new Vector3(35,0,0);
            Quaternion q = Quaternion.Euler(tilt);
            Vector3 T(float x,float y,float z) => P(0,107,96) + q*P(x,y,z);
            b.Box(upper,T(0,-21,0),P(113,48,132),.019f,tilt,2);
            b.Box(trim,T(0,0,0),P(78,16,126),.007f,tilt);
            b.Box(pop,T(0,9,-46),P(37,5,19),.002f,tilt);
            b.Box(kai ? Ink : trim,T(0,12,-46),P(18,2,5),0,tilt);
            for (int s=-1;s<=1;s+=2)
            {
                b.Box(upper,T(41*s,0,9),P(23,17,104),.008f,tilt);
                b.Box(trim,P(58*s,70,57),P(14,29,105),.006f,new Vector3(22,0,0));
                b.Box(pop,P(64*s,70,54),P(6,12,85),.002f,new Vector3(22,0,0));
                b.Box(sole,P(64*s,23,5),P(9,10,42),.004f);
                if (s == side)
                    for (int i=0;i<3;i++)
                        b.Box(kai ? pop : trim,P(69*s,22,122+i*15),P(7,13,6),.002f,new Vector3(26,0,0));
            }

            // Small enamel lightning patch on the outside ankle only.
            b.Rod(trim,P(59*side,101,1),P(67*side,101,1),.021f,-1,16);
            Vector3 patch = P(67*side,101,1);
            Quaternion face = Quaternion.Euler(0,90*side,0);
            Vector2 V(float x,float y) => new Vector2(x,y);
            b.Badge(pop,patch,face,.001f,.0016f,V(0,6),
                V(-11,-2),V(0,15),V(10,15),V(0,-2));
            b.Badge(pop,patch,face,.001f,.0018f,V(0,-4),
                V(-10,2),V(11,2),V(-6,-16),V(-2,-2));

            if (suri)
            {
                for (int i=0;i<2;i++)
                {
                    float z = -19+i*42;
                    b.Box(i == 0 ? trim : pop,T(0,12,z),P(108,13,27),.006f,tilt);
                    b.Box(Cream,T(32*side,19,z),P(22,4,17),.002f,tilt);
                }
            }
            else
            {
                for (int i=0;i<4;i++)
                {
                    float z = -29+23*i;
                    for (int s=-1;s<=1;s+=2)
                    {
                        b.Orb(Ink,T(36*s,9,z),P(7,3,7),tilt,8);
                        if (i < 3)
                            b.Rod(pop,T(36*s,12,z),T(-36*s,12,z+23),.0045f,-1f,8);
                    }
                }
                b.Rod(pop,T(-36,12,40),T(36,12,40),.0045f,-1f,8);
                if (kai)
                    b.Box(Ink,T(0,15,4),P(18,8,55),.003f,tilt);
            }
        }
    }
}
