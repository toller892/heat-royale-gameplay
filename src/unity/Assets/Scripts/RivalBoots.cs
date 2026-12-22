using UnityEngine;

namespace HeatRoyale
{
    internal static class RivalBoots
    {
        const int Ink = 0x15223A, Slate = 0x334665, Cream = 0xFFF3D8;
        static Vector3 P(float x, float y, float z) => new Vector3(x,y,z)*.001f;
        static int RGB(Color32 c) => (c.r<<16)|(c.g<<8)|c.b;

        public static void Fit(Transform root, Transform[] bones, int slot)
        {
            bool machine = slot==5 || slot==14 || slot==17;
            if (!machine && slot!=3 && slot!=4 && slot!=8 && slot!=11 && slot!=16) return;
            int tone = RGB(Roster.Tones[slot]), trim = RGB(Roster.Details[slot]);
            // Work in the bind frame. The ankle pivots with the foot while the
            // upper cuff stays on the shin when the toe rolls off the ground.
            for (int side=-1; side<=1; side+=2)
            {
                int joint = side<0 ? 55 : 60;
                var ankle = bones[joint];
                var pos = root.InverseTransformPoint(ankle.position);
                if (slot!=8)
                {
                    var shoe = HeroSculpt.Part(root, "Market kicks rival "+slot+" "+side, b => {
                        if (machine) Mech(b,side,slot,tone,trim);
                        else Street(b,side,slot,tone,trim);
                    });
                    // Match CastMotion.Clearance's heel and toe contact height.
                    shoe.localPosition = pos + Vector3.down*(Roster.Motions[slot]==1 ? .071f : .086f);
                    shoe.SetParent(ankle,true);
                }
                if (machine || slot==8)
                {
                    var shin = bones[joint+1];
                    var axis = root.InverseTransformPoint(shin.position)-pos;
                    var guard = HeroSculpt.Part(root,"Market kicks guard "+slot,
                        b => Greave(b,slot,tone,trim));
                    guard.localPosition = pos;
                    guard.localRotation = Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.forward,axis),axis);
                    guard.SetParent(shin,true);
                }
            }
        }

        // Dimensions in millimetres. The chamfered rubber contact patch
        // sits below a wider floating rim, with a small toe spring.
        static void Sole(HeroSculpt b, int rim, int line, float width, float length)
        {
            Vector2[] Shape(float k, float dir)
            {
                Vector2 V(float x,float z) => new Vector2(width*x*k,dir*(75+(z-75)*length*k));
                return new[] {
                    V(-39,-64),V(-60,-39),V(-65,10),V(-60,56),V(-72,116),
                    V(-71,171),V(-59,201),V(-34,222),V(0,228),
                    V(34,222),V(59,201),V(71,171),V(72,116),V(60,56),
                    V(65,10),V(60,-39),V(39,-64)
                };
            }
            void Layer(int c,float y,float depth,float k) =>
                b.Badge(c,P(0,y,0),Quaternion.Euler(-90,0,0),.001f,depth*.001f,new Vector2(0,-75),Shape(k,-1));
            b.Badge(Ink,Vector3.zero,Quaternion.Euler(90,0,0),.001f,0,new Vector2(0,75),Shape(.94f,1));
            Layer(Ink,0,12,.94f);
            Layer(rim,11,20,1);
            Layer(line,30,6,.977f);
        }

        static void Street(HeroSculpt b,int side,int slot,int tone,int trim)
        {
            bool mango=slot==3, kaya=slot==4, lime=slot==11, ginger=slot==16;
            int upper = mango ? Cream : kaya ? tone : lime ? trim : 0x5A3136;
            int piping = mango ? trim : ginger ? tone : Cream;
            int cuff = ginger ? 191 : kaya ? 134 : lime ? 150 : 159;
            // The two runners' existing forefeet splay toward the outer edge.
            Sole(b,ginger ? 0xAC583C : Cream,lime ? tone : trim,mango || kaya ? 1.055f : 1f,1);
            HeroSculpt.Ring R(float z,float w,float h) => new HeroSculpt.Ring(P(0,57,z),w*.001f,h*.001f);
            b.Loft(upper,Vector3.right,16,R(-61,0,0),R(-49,51,34),R(-15,64,46),
                R(37,64,48),R(89,59,38),R(143,69,30),R(181,66,24),R(208,49,22),R(223,0,0));
            // Rolled lining and contrasting heel pull.
            b.Rod(upper,P(0,49,0),P(0,cuff-16,0),.063f,.059f);
            b.Rod(mango ? tone : trim,P(0,cuff-25,0),P(0,cuff-10,0),.062f,.063f);
            b.Rod(piping,P(0,cuff-10,0),P(0,cuff,0),.063f,.059f);
            b.Box(tone,P(0,cuff-30,-61),P(27,86,10),.004f);
            b.Box(trim,P(0,cuff-4,-67),P(17,12,4),.002f);
            var tilt=new Vector3(ginger ? 42 : 32,0,0);
            var q=Quaternion.Euler(tilt);
            Vector3 T(float x,float y,float z) => P(0,ginger ? 121 : 106,90)+q*P(x,y,z);
            b.Box(upper,T(0,-21,0),P(110,52,134),.022f,tilt,2);
            b.Box(mango ? trim : Ink,T(0,0,0),P(81,16,122),.007f,tilt);
            if (mango || ginger)
            {
                for (int i=0;i<4;i++)
                    b.Box(mango ? Cream : tone,T(0,11,-32+i*22),P(94,9,11),.004f,tilt);
                b.Box(tone,T(0,9,-51),P(43,6,13),.002f,tilt);
            }
            else
            {
                for (int i=0;i<2;i++)
                {
                    float z=i*47-27;
                    b.Box(i==0 ? tone : trim,T(0,12,z),P(114,15,32),.007f,tilt);
                    b.Box(Cream,T(side*37,21,z),P(23,5,19),.002f,tilt);
                }
            }
            // Colour-block the lateral panels. Accent geometry faces out.
            b.Box(tone,P(side*60,77,36),P(13,33,123),.006f,new Vector3(24,0,0));
            b.Box(trim,P(side*66,73,41),P(7,13,91),.003f,new Vector3(24,0,0));
            b.Rod(ginger ? tone : trim,P(side*55,104,0),P(side*68,104,0),.024f,.023f,ginger ? 6 : 16);
            b.Rod(Cream,P(side*68,104,0),P(side*70,104,0),.011f,.011f,6);
            if (lime)
            {
                for (int i=-1;i<=1;i++)
                    b.Box(tone,P(i*42,57,181-Mathf.Abs(i)*14),P(41,49,78),.019f,new Vector3(9,i*8,0),2);
            }
            if (ginger)
                b.Box(tone,P(0,161,60),P(47,29,11),.005f);
        }

        static void Mech(HeroSculpt b,int side,int slot,int tone,int trim)
        {
            bool mint=slot==17, pepper=slot==5;
            int plate=mint ? trim : tone, signal=mint ? tone : trim;
            Sole(b,Slate,signal,1,mint ? .88f : .93f);
            b.Box(Ink,P(0,65,63),P(115,74,223),.028f,default,2);
            b.Box(plate,P(0,74,-14),P(124,85,93),.017f);
            b.Box(plate,P(0,60,mint ? 149 : 157),P(135,60,97),mint ? .029f : .016f,new Vector3(7,0,0),2);
            b.Box(Ink,P(0,89,77),P(114,60,125),.018f,new Vector3(25,0,0));
            for (int i=0;i<2;i++)
                b.Box(i==0 ? plate : signal,P(0,125-i*19,68+i*41),P(123,17,30),.007f,new Vector3(25,0,0));
            b.Rod(Slate,P(0,68,0),P(0,131,0),.056f,.054f,12);
            b.Rod(Ink,P(side*41,86,0),P(side*68,86,0),.047f,.046f,12);
            b.Rod(plate,P(side*68,86,0),P(side*75,86,0),.036f,.034f,pepper ? 6 : 16);
            b.Rod(signal,P(side*75,86,0),P(side*77,86,0),.016f,.016f,12);
            b.Box(signal,P(0,79,-61),P(62,12,6),.002f);
            if (pepper)
                b.Box(Ink,P(0,89,159),P(28,7,65),.003f,new Vector3(7,0,0));
        }

        static void Greave(HeroSculpt b,int slot,int tone,int trim)
        {
            bool sago=slot==8, pepper=slot==5, mint=slot==17;
            int shell=mint ? trim : tone, band=mint ? tone : trim;
            int bottom=sago ? 115 : 70, top=sago ? 347 : pepper ? 377 : mint ? 360 : 392;
            int peak=top-70;
            if (!sago)
            {
                b.Rod(Ink,P(0,2,0),P(0,top+15,0),.043f,.044f,12);
                b.Rod(Slate,P(0,40,0),P(0,68,0),.051f,.052f,12);
            }
            HeroSculpt.Ring R(float y,float w,float d) => new HeroSculpt.Ring(P(0,y,0),w*.001f,d*.001f);
            b.Loft(sago ? shell : Slate,Vector3.right,pepper ? 8 : 12,
                R(bottom-3,0,0),R(bottom,54,56),R(bottom+19,57,59),
                R(peak-48,65,68),R(peak,67,70),R(top-18,59,63),R(top,50,54),R(top+4,0,0));
            b.Rod(band,P(0,bottom+2,0),P(0,bottom+15,0),.059f,.060f,12);
            b.Rod(Ink,P(0,top-18,0),P(0,top,0),.063f,.058f,12);
            float height=top-bottom-37;
            float center=bottom+16+height*.5f;
            b.Box(shell,P(0,center,49),P(pepper ? 88 : 102,height,51),mint ? .024f : .014f,new Vector3(3,0,0),2);
            if (pepper)
            {
                for (int s=-1;s<=1;s+=2)
                    b.Box(shell,P(s*53,peak-18,1),P(35,132,92),.013f,new Vector3(-19,0,-s*7));
                b.Box(band,P(0,center,75),P(16,126,9),.004f,new Vector3(3,0,0));
            }
            else
            {
                for (int i=0;i<(mint ? 2 : 1);i++)
                    b.Box(band,P(0,peak-i*32,79),P(71,18,12),.005f);
                if (!sago && !mint)
                    b.Box(Ink,P(0,center-17,74),P(30,90,11),.005f,new Vector3(3,0,0));
            }
        }
    }
}
