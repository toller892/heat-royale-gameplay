using UnityEngine;
using Ring = HeatRoyale.HeroSculpt.Ring;

namespace HeatRoyale
{
    // Millimetres in the imported street runners' neutral pose. Attach the
    // finished parts once, before the first animation sample moves the bones.
    internal static class RivalStreet
    {
        const int Ink=0x111934, Ocean=0x084667, Blue=0x00A4BD, Sky=0x73F5FF,
            Gold=0xFFB521, Amber=0xF2690D, Butter=0xFFE775, Cream=0xFFFAE6,
            Teal=0x006866, Jade=0x00C5A3, Mint=0x94FFE6, Rose=0xF23856;
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z)*.001f;
        static Vector2 P(float x,float y)=>new Vector2(x,y);
        static Ring R(float x,float y,float z,float w,float h)=>new Ring(V(x,y,z),w*.001f,h*.001f);

        public static Transform Fit(Transform root,Transform[] bones,int slot)
        {
            if(slot!=3 && slot!=4)return null;
            bool mango=slot==3;
            var body=root.Find("Runner").GetComponent<SkinnedMeshRenderer>();
            void Part(int bone,string key,System.Action<HeroSculpt> build,bool detail=false)
            {
                var piece=HeroSculpt.Part(root,key,build);
                if(detail)piece.GetComponent<MeshRenderer>().sharedMaterial=body.sharedMaterial;
                piece.SetParent(bones[bone],true);
            }
            if(mango)
            {
                Part(0,"Mango | Circuit",Circuit);
                Part(0,"Mango | Quiff",MangoFeatures,true);
                Part(50,"Mango | Medal",Medal);
            }
            else
            {
                Part(0,"Kaya | Hibiscus",Hibiscus);
                Part(0,"Kaya | Fringe",KayaFeatures,true);
                Part(50,"Kaya | Ribbon",Ribbon);
            }
            Part(23,"Woven band street "+slot+" L",b=>Cuff(b,mango,-1));
            Part(47,"Woven band street "+slot+" R",b=>Cuff(b,mango,1));
            return null;
        }


        // Eyes and lips use the head bone and the same lighting as the face.
        // They are bound to the runner by StreetActing, not to the hair.
        static void MangoFeatures(HeroSculpt b)
        {
            // Lift the flat hairline off the racing band. Stagger the locks
            // toward the back, tapering their tips into the existing cap.
            const int cocoa=0x422435, roast=0x321E2B, chestnut=0x562E3B;
            b.Loft(roast,Vector3.right,14,
                R(-38,1764,110,52,28),R(-28,1790,115,64,20),R(1,1828,97,67,22),
                R(23,1852,56,59,22),R(51,1848,4,30,15),R(74,1835,-30,0,0));
            b.Loft(chestnut,Vector3.right,14,
                R(-22,1768,126,30,14),R(-14,1787,140,36,13),R(8,1817,131,38,18),
                R(39,1841,99,36,21),R(60,1850,58,23,14),R(84,1852,29,0,0));
            b.Loft(cocoa,Vector3.right,12,
                R(32,1773,114,39,16),R(50,1792,121,39,16),R(67,1814,100,35,17),
                R(88,1823,56,25,12),R(107,1830,24,0,0));
            b.Loft(cocoa,Vector3.right,12,
                R(-77,1768,87,26,13),R(-72,1794,106,36,17),R(-59,1827,85,30,21),
                R(-52,1845,48,22,13),R(-27,1855,12,0,0));
            b.Loft(cocoa,Vector3.right,12,
                R(72,1767,71,26,19),R(79,1785,80,30,24),R(90,1804,37,21,18),
                R(89,1812,-8,13,12),R(68,1808,-70,0,0));
        }

        static void KayaFeatures(HeroSculpt b)
        {
            // Backing beneath the original cut ends, closing the thin open
            // channels visible from behind when the head turns.
            b.Loft(0x281C2D,Vector3.right,18,
                R(0,1548,-88,65,37),R(0,1582,-97,88,46),
                R(0,1683,-85,103,61),R(0,1778,-71,87,56),R(0,1824,-55,53,35));
            // Keep the original chin-length bob. Overlapping front sections
            // round its squared-off fringe and part to clear the flower comb.
            const int plum=0x34223A, espresso=0x291D31, mauve=0x462D45;
            b.Loft(plum,Vector3.right,12,
                R(-63,1810,79,23,18),R(-40,1825,110,33,24),R(-23,1800,143,36,21),
                R(-10,1763,162,35,18),R(10,1738,172,27,13),R(31,1726,176,15,7),R(48,1718,161,0,0));
            b.Loft(mauve,Vector3.right,12,
                R(-30,1824,71,21,20),R(0,1828,107,37,25),R(30,1804,137,41,19),
                R(48,1765,156,35,15),R(65,1735,162,24,10),R(84,1718,153,0,0));
            b.Loft(espresso,Vector3.right,12,
                R(-34,1820,97,17,14),R(-56,1794,129,25,20),R(-64,1755,151,28,13),
                R(-72,1732,157,20,11),R(-87,1716,144,0,0));
            for(int side=-1;side<=1;side+=2)
            {
                float lift=side<0?11:0;
                b.Loft(plum,Vector3.right,12,
                    R(80*side,1772,99,18,21),R(96*side,1714,98,18,26),
                    R(107*side,1647,93,15,21),R(100*side,1597+lift,91,12,18),
                    R(92*side,1559+lift,102,10,13),R(72*side,1527+lift,106,0,0));
                b.Loft(mauve,Vector3.right,10,
                    R(108*side,1718,71,12,11),R(118*side,1661,71,12,19),
                    R(116*side,1607,73,11,16),R(116*side,1576,79,6,9),
                    R(120*side,1543,96,0,0));
            }
        }
        static void Halo(HeroSculpt b,int c,Vector3 center,Quaternion turn,float rx,float ry,float width,int steps=24)
        {
            var ring=new Ring[steps+1];
            for(int j=0;j<=steps;j++)
            {
                float a=j*2*Mathf.PI/steps;
                ring[j]=new Ring(center+turn*V(rx*Mathf.Sin(a),ry*Mathf.Cos(a),0),width*.001f,width*.001f);
            }
            b.Loft(c,turn*Vector3.forward,8,ring);
        }

        static void Circuit(HeroSculpt b)
        {
            // A folded racing scarf around the flat crown. The slightly squared
            // section follows both temples instead of cutting across the hair.
            float Arc(float a)=>Mathf.Sign(a)*Mathf.Pow(Mathf.Abs(a),.665f);
            void Band(int color,float offset,float h,float r,float pad)
            {
                var rings=new Ring[41];
                for(int i=0;i<rings.Length;i++)
                {
                    float a=i*Mathf.PI/20,x=Arc(Mathf.Sin(a)),z=Arc(Mathf.Cos(a));
                    rings[i]=R(x*(119+pad),1743+offset+6*z+4*x,9+z*(145+pad),h,r);
                }
                b.Loft(color,Vector3.up,12,rings);
            }
            Band(Ink,0,28,8,0);
            Band(Ocean,1,23,7,4);
            Band(Blue,14,9,4,9);
            Band(Butter,-15,3.8f,4,9);
            // Two tails and a gathered knot behind the right ear.
            b.Loft(Ocean,Vector3.forward,10,R(106,1739,-46,9,11),R(135,1746,-63,15,21),
                R(164,1765,-79,13,20),R(192,1767,-97,0,0));
            b.Loft(Blue,Vector3.forward,10,R(109,1733,-57,12,11),R(134,1716,-73,16,18),
                R(159,1681,-94,10,18),R(184,1661,-113,0,0));
            b.Orb(Ocean,V(125,1736,-56),V(22,23,23));
            b.Orb(Blue,V(131,1737,-52),V(18,23,19),new Vector3(0,0,27));
            var slant=Quaternion.Euler(0,0,2);
            b.Box(Ink,V(0,1749,166),V(79,40,10),.005f,slant.eulerAngles);
            for(int j=-1;j<=1;j++)
                b.Badge(j==0?Cream:Gold,V(j*19,1749+j,171),slant,.001f,.002f,P(6,0),
                    P(-13,13),P(0,13),P(14,0),P(0,-13),P(-13,-13),P(0,0));
            // Single shield with swept, chamfered wings and a recessed bridge.
            b.Box(Ink,V(0,1675,169),V(53,39,12),.005f);
            b.Box(Gold,V(0,1692,176),V(46,6,5),.002f);
            for(int s=-1;s<=1;s+=2)
            {
                Quaternion q=Quaternion.Euler(0,15*s,0);
                Vector3 At(float x,float y,float z)=>V(s*56,1661,161)+q*V(s*x,y,z);
                void Shield(int color,float scale,float z,float depth)
                {
                    Vector2 A(float x,float y)=>P(x*s,y);
                    b.Badge(color,At(0,0,z),q,scale*.001f,depth*.001f,P(0,0),
                        A(-52,29),A(-27,36),A(37,36),A(58,29),A(55,9),A(34,-24),
                        A(22,-32),A(-19,-36),A(-32,-31),A(-47,-8),A(-52,0));
                }
                Shield(Ink,1.09f,-7,8);
                Shield(0x354D88,.96f,1,2);
                Shield(0x112458,.89f,3,1.5f);
                b.Badge(0x1D65A3,At(0,0,4.5f),q,.001f,.001f,P(0,-11),
                    P(-35*s,0),P(-22*s,-22),P(-14*s,-28),P(18*s,-25),P(28*s,-19),P(41*s,2));
                b.Badge(0x84DDF0,At(0,0,5.5f),q,.001f,.001f,P(0,-21),
                    P(-18*s,-23),P(13*s,-24),P(25*s,-19),P(33*s,-10),P(16*s,-17));
                var glare=(q*Quaternion.Euler(0,0,51)).eulerAngles;
                b.Box(Sky,At(18,13,6),V(33,7,2),.0009f,glare);
                b.Box(Cream,At(6,17,6),V(14,3,2),.0007f,glare);
                b.Box(Gold,At(13,34,3),V(63,6,4),.0015f,q.eulerAngles);
                b.Loft(Ink,Vector3.up,10,R(106*s,1681,147,15,9),R(122*s,1679,116,15,9),
                    R(128*s,1675,42,12,8),R(116*s,1663,-22,9,5));
                b.Box(Gold,V(128*s,1682,96),V(9,17,42),.003f,new Vector3(6,0,0));
                b.Orb(Butter,At(49,23,4),V(5,5,4),default,8);
                b.Orb(Gold,V(s*119,1624,31),V(11,11,10),default,10);
                b.Orb(Cream,V(s*119,1626,39),V(5,5,3),default,8);
            }
            Halo(b,Gold,V(-121,1608,31),Quaternion.Euler(0,-21,0),13,18,3.8f,16);
        }

        static void Medal(HeroSculpt b)
        {
            for(int s=-1;s<=1;s+=2)
            {
                // Twisted, two-tone curb chain with a separate clasp.
                var chain=new[]{V(86*s,1504,-30),V(78*s,1501,6),V(67*s,1487,29),
                    V(53*s,1466,45),V(36*s,1445,51),V(19*s,1426,54),V(0,1412,61)};
                for(int i=1;i<chain.Length;i++)
                {
                    b.Rod(0xBC5906,chain[i-1],chain[i],.0068f,.0068f,8);
                    b.Rod(Gold,chain[i-1]+V(0,2,3),chain[i]+V(0,2,3),.006f,.006f,8);
                    b.Orb(Butter,(chain[i-1]+chain[i])*.5f+V(0,2,6),V(5,5,4),default,8);
                }
            }
            b.Box(Gold,V(0,1409,64),V(17,30,13),.005f);
            var tilt=Quaternion.Euler(9,0,-12);
            b.Box(Amber,V(0,1372,69),V(50,71,13),.006f,tilt.eulerAngles);
            b.Box(Gold,V(0,1372,73),V(50,69,10),.005f,tilt.eulerAngles);
            b.Box(Ocean,V(0,1371,77),V(40,57,7),.003f,tilt.eulerAngles);
            b.Badge(Butter,V(0,1370,81),tilt,.001f,.002f,P(0,0),
                P(-15,0),P(-3,20),P(12,20),P(3,4),P(15,4),P(-7,-21),P(-2,-5));
        }

        static void Hibiscus(HeroSculpt b)
        {
            // Slim lower wire and a thick upper brow. Leave the openings clear
            // so the original eyes read through the rims in the roster tiles.
            b.Loft(Gold,Vector3.up,8,R(-16,1667,172,4,4),R(-6,1673,176,4,4),
                R(6,1673,176,4,4),R(16,1667,172,4,4));
            for(int s=-1;s<=1;s+=2)
            {
                var q=Quaternion.Euler(0,13*s,0);
                Vector3 At(float x,float y,float z)=>V(s*52,1665,161)+q*V(x*s,y,z);
                Halo(b,Gold,At(0,0,0),q,42,39,4.7f);
                var upper=new Ring[17];
                for(int i=0;i<upper.Length;i++)
                {
                    float a=-1.59f+i*.206f;
                    upper[i]=new Ring(At(42*Mathf.Sin(a),39*Mathf.Cos(a),1),.006f,.0065f);
                }
                b.Loft(Teal,q*Vector3.forward,10,upper);
                b.Orb(Jade,At(42,14,0),V(11,10,7),default,10);
                b.Orb(Butter,At(43,15,7),V(5,5,4),default,8);
                b.Loft(Teal,Vector3.up,10,R(96*s,1679,151,7,6),R(115*s,1675,114,7,5),
                    R(131*s,1664,63,5,5),R(131*s,1640,18,5,5));
                var glint=(q*Quaternion.Euler(0,0,48)).eulerAngles;
                b.Box(Mint,At(22,18,1),V(17,3,2),.0008f,glint);
                b.Box(Cream,At(29,15,1),V(9,3,2),.0008f,glint);
                b.Orb(Gold,V(116*s,1600,61),V(9,9,9),default,10);
                b.Rod(Gold,V(116*s,1600,61),V(126*s,1570,59),.0027f,.0027f,8);
                b.Orb(Jade,V(126*s,1567,59),V(10,14,9),default,10);
                b.Orb(Butter,V(126*s,1554,59),V(6,6,6),default,8);
            }
            // Asymmetric tropical hair comb. Layered leaves peek out above the
            // bangs, with five folded petals and an enamel button in the middle.
            var comb=Quaternion.Euler(-10,-34,14);
            Vector3 Petal(float x,float y,float z)=>V(-98,1766,106)+comb*V(x,y,z);
            b.Orb(Teal,Petal(-13,22,0),V(22,50,13),(comb*Quaternion.Euler(0,0,32)).eulerAngles,12);
            b.Orb(Jade,Petal(17,25,5),V(17,41,13),(comb*Quaternion.Euler(0,0,-26)).eulerAngles,12);
            b.Orb(Teal,Petal(-31,-10,0),V(33,14,10),(comb*Quaternion.Euler(0,0,17)).eulerAngles,12);
            for(int i=0;i<5;i++)
            {
                float a=i*72f;
                var q=comb*Quaternion.Euler(0,0,a);
                var center=Petal(0,0,13)+q*V(0,24,0);
                b.Orb(Amber,center,V(19,25,11),q.eulerAngles,10);
                b.Orb(Butter,center+q*V(0,3,5),V(18,23,11),q.eulerAngles,12);
                b.Orb(Cream,center+q*V(4,9,14),V(7,10,3),q.eulerAngles,8);
            }
            b.Orb(Amber,Petal(0,0,22),V(20,20,13),comb.eulerAngles,12);
            b.Orb(Rose,Petal(0,0,31),V(15,15,10),comb.eulerAngles,12);
            b.Orb(Cream,Petal(3,4,40),V(5,5,3),comb.eulerAngles,8);
            for(int i=0;i<2;i++)
                b.Box(i==0?Gold:Mint,V(93+4*i,1749+17*i,130-10*i),V(48,9,12),.004f,new Vector3(0,34,22));
        }

        static void Ribbon(HeroSculpt b)
        {
            // The short silk kerchief follows the collar and ends above the support hand.
            for(int s=-1;s<=1;s+=2)
            {
                b.Loft(Teal,Vector3.right,12,R(67*s,1493,-61,20,15),R(65*s,1482,-5,22,16),
                    R(51*s,1461,16,23,14),R(24*s,1441,29,20,13),R(0,1434,33,16,10));
                b.Loft(Cream,Vector3.right,10,R(66*s,1498,-52,15,12),R(63*s,1488,-3,17,14),
                    R(50*s,1468,21,18,13),R(22*s,1446,36,16,10),R(0,1437,44,12,8));
                b.Loft(Butter,Vector3.right,10,R(0,1426,43,12,8),R(27*s,1401,49,19,8),
                    R(43*s,1372,63,17,9),R(52*s,1346,74,0,0));
            }
            b.Orb(Teal,V(0,1427,44),V(24,22,15));
            b.Rod(Gold,V(0,1427,53),V(0,1427,62),.019f,.018f,16);
            b.Rod(Jade,V(0,1427,62),V(0,1427,66),.014f,.013f,16);
            b.Badge(Cream,V(0,1427,66),Quaternion.identity,.001f,.001f,P(0,0),
                P(-10,0),P(-3,3),P(0,11),P(3,3),P(10,0),P(3,-3),P(0,-11),P(-3,-3));
        }

        static void Cuff(HeroSculpt b,bool mango,int side)
        {
            float y=mango?1446:1416,z=mango?-55:-45,x=mango?630:570;
            float ry=mango?34:27,rz=mango?48:40;
            Ring Row(float offset,float pad)=>R((x+offset)*side,y,z,ry+pad,rz+pad);
            b.Loft(Ink,Vector3.up,14,Row(-32,-5),Row(-29,0),Row(-23,3),Row(24,3),Row(29,0),Row(32,-5));
            b.Loft(mango?Ocean:Teal,Vector3.up,14,Row(-21,2),Row(-18,5),Row(18,5),Row(21,2));
            b.Loft(mango?Gold:Butter,Vector3.up,14,Row(-17,5),Row(-15,6),Row(-9,6),Row(-7,5));
            b.Loft(mango?Sky:Mint,Vector3.up,14,Row(7,5),Row(9,6),Row(13,6),Row(15,5));
            if(side>0)return;
            b.Box(Ink,V(side*x,y+ry+5,z),V(48,17,45),.007f);
            b.Box(mango?Gold:Cream,V(side*x,y+ry+12,z),V(42,10,39),.004f);
            b.Box(Ink,V(side*x,y+ry+17,z),V(34,5,32),.002f);
            b.Box(mango?Sky:Mint,V(side*x,y+ry+20,z),V(20,2,6),.0009f);
        }
    }
}
