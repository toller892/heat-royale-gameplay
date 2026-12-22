using UnityEngine;
using Ring = HeatRoyale.HeroSculpt.Ring;

namespace HeatRoyale
{
    // Authored in bind-pose millimetres. Each look is one reusable head-bone mesh.
    internal static class CastAccessories
    {
        const int White=0xFFF5DC, Gold=0xFFB521, Sun=0xFFE474, Flame=0xFF4C29,
            Night=0x10162F, Ink=0x211638, Plum=0x38185E, Silver=0xC7E6F9,
            Grape=0x703ED1, Leaf=0xA7FF18, Lime=0xE0FF70;

        static Vector3 M(float x,float y,float z) => new Vector3(x,y,z)*.001f;
        static Vector2 P(float x,float y) => new Vector2(x,y);
        static Ring R(float x,float y,float z,float w,float h) => new Ring(M(x,y,z),w*.001f,h*.001f);

        public static void Fit(Transform headSpace,int look)
        {
            if(look==0) HeroSculpt.Part(headSpace,"Rio | Solar club",Rio);
            else if(look==1) HeroSculpt.Part(headSpace,"Suri | Citrus track",Suri);
            else if(look==2) HeroSculpt.Part(headSpace,"Kai | Bassline",Kai);
        }

        // Two overlapping strokes form a flash. The same insignia appears on the three looks.
        static void Flash(HeroSculpt b,int color,Vector3 at,Quaternion q,float size)
        {
            b.Badge(color,at,q,size,.0018f,P(0,.16f),
                P(-.36f,-.07f),P(.01f,.52f),P(.34f,.52f),P(.01f,-.07f));
            b.Badge(color,at,q,size,.0019f,P(.025f,-.07f),
                P(-.32f,.07f),P(.36f,.07f),P(-.21f,-.54f),P(-.05f,-.07f));
        }

        static void Rio(HeroSculpt b)
        {
            const int Cap=0xF92337, Crimson=0xAF1231;
            b.Loft(Cap,Vector3.right,28,
                R(0,1732,-9,77,100),R(0,1736,-9,87,111),
                R(0,1765,-8,87,110),R(0,1789,-8,81,102),
                R(0,1808,-9,69,84),R(0,1822,-9,53,64),
                R(0,1832,-9,30,37),R(0,1837,-9,0,0));
            b.Loft(Crimson,Vector3.right,28,
                R(0,1730,-9,78,95),R(0,1732,-9,88,112),
                R(0,1738,-9,88,112),R(0,1740,-9,85,107));
            // Curved peak, with a contrasting underside and edge.
            void Peak(int c,float dy,float dz,float thickness)
            {
                var rows=new Ring[15];
                for(int i=0;i<rows.Length;i++)
                {
                    float t=(i-7)/7f;
                    float f=Mathf.Sqrt(1-t*t);
                    rows[i]=R(t*89,1740+dy-11*t*t,103+dz-36*t*t,69*f,thickness*f);
                }
                b.Loft(c,Vector3.forward,18,rows);
            }
            Peak(Crimson,-4,0,3.8f);
            Peak(0xFF4437,0,1,5);
            b.Orb(Crimson,M(0,1837,-9),M(12,6,12));
            b.Orb(Flame,M(0,1840,-9),M(9,4,9));
            var tilt=Quaternion.Euler(-17,0,0);
            b.Rod(Crimson,M(0,1770,88),M(0,1777,106),.037f,.035f,24);
            b.Rod(White,M(0,1777,106),M(0,1778,109),.032f,.031f,24);
            Flash(b,Cap,M(0,1778,109),tilt,.049f);
            // Sunglass rims are slightly swept back so the hinges meet each temple.
            b.Box(Night,M(0,1705,105),M(28,9,8),.003f);
            b.Box(Gold,M(0,1708,109),M(21,3,2),.0009f);
            for(int s=-1;s<=1;s+=2)
            {
                b.Orb(Crimson,M(75*s,1782,34),M(5,5,5));
                b.Orb(White,M(77*s,1782,35),M(3,3,3));
                b.Orb(Gold,M(76*s,1653,-9),M(8,8,8));
                b.Orb(White,M(78*s,1656,-3),M(4,4,3),default,8);
                var q=Quaternion.Euler(0,s*16,0);
                Vector3 origin=M(s*40,1697,95);
                Vector3 Lens(float x,float y,float z) => origin+q*M(x*s,y,z);
                void Glass(int c,float size,float depth)
                {
                    b.Badge(c,Lens(0,0,depth),q,.001f*size,.002f,Vector2.zero,
                        P(-34,17),P(-29,22),P(28,22),P(35,19),P(35,8),P(30,-12),
                        P(21,-20),P(9,-23),P(-16,-22),P(-25,-17),P(-31,-6));
                }
                Glass(Night,1.06f,-1);
                Glass(0x354D88,.915f,1);
                Glass(0x112458,.855f,3);
                // Layered blue horizon reflected in both lenses.
                b.Badge(0x1D65A3,Lens(0,0,5),q,.001f,.0007f,P(1,-12),
                    P(-25,-4),P(-17,-16),P(-8,-18),P(10,-18),P(22,-14),P(26,-7),P(27,1));
                b.Box(0x84DDF0,Lens(13,9,6),M(16,2.8f,1.5f),.0006f,(q*Quaternion.Euler(0,0,43)).eulerAngles);
                b.Box(White,Lens(5,11,6),M(7,2.6f,1.5f),.0006f,(q*Quaternion.Euler(0,0,43)).eulerAngles);
                b.Rod(Night,Lens(32,13,-1),M(80*s,1713,-19),.005f,.004f,8);
                b.Orb(Gold,Lens(32,13,2),M(4,3,3),default,8);
            }
        }

        static void Suri(HeroSculpt b)
        {
            // Wrap the swept bangs and slip behind the side buns. Broad knitted band,
            // two piped borders and a citrus-coloured enamel clasp above the brow.
            void Band(int c,float height,float w,float h,float offset)
            {
                var rows=new Ring[37];
                for(int i=0;i<rows.Length;i++)
                {
                    float t=i*Mathf.PI/18, x=Mathf.Sin(t), z=Mathf.Cos(t);
                    rows[i]=R(x*(94+offset),height+5*z,(114+offset)*z-9+5*x*x,w,h);
                }
                b.Loft(c,Vector3.up,12,rows);
            }
            Band(0xF47A11,1703,21,7,0);
            Band(Gold,1703,18,7,2);
            Band(White,1716,4.5f,4,5);
            Band(White,1690,3.8f,4,5);
            b.Rod(0xE8540F,M(0,1708,110),M(0,1708,117),.0195f,.019f,18);
            Flash(b,White,M(0,1708,117),Quaternion.identity,.028f);
            for(int s=-1;s<=1;s+=2)
            {
                b.Orb(Gold,M(74*s,1617,-18),M(7,7,7));
                b.Orb(White,M(76*s,1618,-13),M(4,4,4));
                var hoop=new Ring[17];
                for(int i=0;i<hoop.Length;i++)
                {
                    float t=i*Mathf.PI/8;
                    hoop[i]=R((79+13*Mathf.Sin(t))*s,1599+17*Mathf.Cos(t),-16-5*Mathf.Sin(t),3.7f,3.7f);
                }
                b.Loft(Gold,Vector3.forward,8,hoop);
                b.Orb(Sun,M(s*80,1582,-15),M(5,4,5));
                // Small gold clips sit on the two round buns.
                b.Box(Gold,M(s*118,1736,-48),M(30,7,10),.003f,new Vector3(-20,-s*26,35*s));
                b.Box(White,M(s*124,1728,-47),M(26,5,9),.002f,new Vector3(-20,-s*26,35*s));
            }
        }

        static void Kai(HeroSculpt b)
        {
            // Padded over-ear arch with a separate illuminated headband trace.
            void Arch(int c,float extra,float depth,float radius)
            {
                var rows=new Ring[21];
                for(int i=0;i<rows.Length;i++)
                {
                    float a=i*Mathf.PI/20;
                    rows[i]=R((107+extra)*Mathf.Cos(a),1714+(139+extra)*Mathf.Sin(a),-17,depth,radius);
                }
                b.Loft(c,Vector3.forward,12,rows);
            }
            Arch(Night,0,20,10.5f);
            Arch(Grape,6,17,6);
            Arch(Leaf,10,5,3.2f);
            for(int s=-1;s<=1;s+=2)
            {
                // Layered earcups, metal yokes and lime rings.
                void Disc(int c,float x,float end,float r,float tip)
                    => b.Rod(c,M(x*s,1683,-14),M(end*s,1683,-14),r*.001f,tip*.001f,24);
                Disc(0x171126,73,95,43,54);
                Disc(Plum,95,110,54,54);
                Disc(Leaf,110,116,54,53);
                Disc(Grape,116,126,53,46);
                Disc(Night,126,129,43,40);
                Disc(Leaf,129,131,35,34);
                Disc(Plum,131,133,30,29);
                Flash(b,Lime,M(133*s,1683,-14),Quaternion.Euler(0,90*s,0),.044f);
                b.Box(Plum,M(s*108,1742,-16),M(25,39,42),.007f,new Vector3(0,0,10*s));
                b.Box(Silver,M(s*109,1747,-16),M(27,10,43),.003f,new Vector3(0,0,10*s));
                b.Box(Leaf,M(s*109,1737,5),M(15,6,5),.002f);
                b.Rod(Silver,M(107*s,1642,-1),M(108*s,1619,1),.003f,.0025f,8);
                b.Box(s>0?Leaf:Silver,M(s*108,1616,1),M(13,13,8),.002f,new Vector3(0,0,45));
            }
            // Offset the boom so the mouth remains visible in a straight-on portrait.
            b.Orb(Silver,M(110,1666,33),M(9,9,9));
            b.Loft(Night,Vector3.up,10,R(110,1666,33,4,4),R(105,1656,69,4,4),
                R(82,1648,100,4,4),R(55,1646,115,4,4));
            b.Box(Plum,M(52,1646,116),M(31,17,17),.007f,new Vector3(0,20,0),2);
            b.Box(Leaf,M(49,1646,125),M(15,5,3),.001f,new Vector3(0,20,0));
        }
    }
}
