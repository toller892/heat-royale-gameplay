using UnityEngine;
using Ring=HeatRoyale.HeroSculpt.Ring;

namespace HeatRoyale
{
    // These measurements are taken in the individual imported bind meshes,
    // before the first animation sample. The head, chest, belt and shoes
    // follow separate bones. HeroSculpt caches each finished accessory mesh.
    internal static class RivalTailoring
    {
        const int Ink=0x141D35, Slate=0x344361, Warm=0xF4AE39, Gold=0xFFDD80;
        const int Jade=0x088575, Mint=0x83F4CB, Violet=0x6143B0, Lime=0xD1F13A;
        const int Wine=0x752351, Pink=0xF84278, Ice=0xD8FCFF, Copper=0xBD5531;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z)*.001f;
        static Ring R(float x,float y,float z,float w,float h)=>new Ring(P(x,y,z),.001f*w,.001f*h);
        static readonly Vector3 X=Vector3.right, Y=Vector3.up, Z=Vector3.forward;

        internal static void Fit(Transform root,Transform[] bones,int slot)
        {
            void Mount(int bone,string name,System.Action<HeroSculpt> draw)
            {
                var piece=HeroSculpt.Part(root,"Woven band "+name,draw);
                piece.SetParent(bones[bone],true);
            }
            switch(slot)
            {
                case 7: Mount(0,"Basil | Sprout",Sprout); Mount(50,"Basil | Cowl",Cowl);break;
                case 9: Mount(0,"Lychee | Blossom",Blossom); Mount(63,"Lychee | Petal",Petal);break;
                case 10: Mount(0,"Mochi | Knot",Knot); Mount(63,"Mochi | Obi",Obi);break;
                case 12: Mount(0,"Pandan | Fan",Fan); Mount(50,"Pandan | Lamellar",Lamellar);break;
                case 13: Mount(0,"Wasabi | Cans",Cans); Mount(50,"Wasabi | Tank",Tank);break;
                case 15: Mount(50,"Coco | Chain",Chain); Mount(63,"Coco | Almanac",Almanac);break;
                case 16: Mount(0,"Ginger | Forge",Forge); Mount(50,"Ginger | Mantle",Mantle);return;
                default:return;
            }
            for(int s=-1;s<=1;s+=2)
            {
                var shoe=HeroSculpt.Part(root,"Market kicks tailored "+slot,
                    b=>Footwear(b,slot));
                float lateral=slot==7?115:slot==9?123:slot==10?134:slot==13?135:134;
                shoe.localPosition=P(lateral*s,0,slot==15?-14:0);
                shoe.SetParent(bones[s<0?55:60],true);
            }
        }

        // The original RPG toes are triangular strips. Use a rolled outsole
        // and fitted vamp, with the instep behind the natural foot pivot.
        static void Footwear(HeroSculpt b,int slot)
        {
            bool light=slot==7||slot==9;
            float w=slot==7?56:slot==10?75:slot==13?72:65;
            float toe=slot==12?151:slot==15?130:139;
            int upper=slot==7?0x07534C:slot==9?Wine:slot==10?0x442749:slot==12?0x163852:slot==13?0x302550:0x313360;
            int trim=slot==7?Mint:slot==9?Ice:slot==10?Warm:slot==12?Gold:slot==13?Lime:0x92CEFF;
            void Layer(int color,float y,float r,float inset)
            {
                float u=w-inset;
                b.Loft(color,X,12,R(0,y+2,-126,0,0),R(0,y,-114,u*.76f,r),R(0,y,-85,u*.95f,r),
                    R(0,y,-19,u*.94f,r),R(0,y,55,u*1.07f,r),R(0,y+3,toe-23,u,r),
                    R(0,y+8,toe-4,u*.67f,.85f*r),R(0,y+11,toe,0,0));
            }
            Layer(Ink,14,13,0);
            Layer(trim,27,9,1);
            b.Loft(upper,X,14,R(0,53,-120,0,0),R(0,56,-103,w*.9f,36),R(0,63,-68,w,48),
                R(0,65,-23,w,48),R(0,58,36,w*1.04f,39),R(0,50,toe-30,w,31),
                R(0,49,toe-9,w*.72f,24),R(0,44,toe-1,0,0));
            float h=light?132:157;
            b.Loft(upper,X,16,R(0,30,-57,45,39),R(0,81,-61,w*.96f,55),R(0,h,-66,w*.85f,47),R(0,h+3,-66,0,0));
            b.Loft(trim,X,16,R(0,h-18,-65,w*.91f,50),R(0,h-4,-66,w*.92f,51),R(0,h,-66,w*.86f,48));
            b.Box(Ink,P(0,92,25),P(w*1.7f,16,43),.007f,new Vector3(13,0,0));
            b.Box(trim,P(0,101,25),P(w*.95f,9,18),.004f,new Vector3(13,0,0));
        }

        static void Jewel(HeroSculpt b,Vector3 center,int tint,float width,float height)
        {
            // Recess the fixing behind the faceted face so the brooch
            // remains visibly seated on a curved surface from the side.
            b.Rod(Warm,center-P(0,0,32),center+P(0,0,2),.00046f*width,.00053f*width,8);
            void Facet(int c,float scale,float z) => b.Badge(c,center+P(0,0,z),Quaternion.identity,.001f*scale,.006f,
                Vector2.zero,new Vector2(0,height),new Vector2(width,0),new Vector2(0,-height),new Vector2(-width,0));
            Facet(Gold,1,0);Facet(tint,.72f,6);Facet(Ice,.25f,12);
        }
        static void Sprout(HeroSculpt b)
        {
            // A pair of leaves grows out of one knotted pin on the hood.
            b.Loft(Jade,Z,10,R(95,1731,64,8,11),R(128,1767,49,16,33),
                R(165,1816,10,12,29),R(176,1889,-32,0,0));
            b.Loft(0x55DEA5,Z,10,R(106,1731,80,8,10),R(153,1754,62,14,23),
                R(187,1766,42,9,18),R(219,1798,15,0,0));
            b.Rod(Mint,P(117,1742,84),P(159,1812,26),.006f,.002f,8);
            b.Orb(Warm,P(112,1736,92),P(21,21,14));
            Jewel(b,P(112,1736,103),Jade,15,19);
        }
        static void Cowl(HeroSculpt b)
        {
            // Folded silk, biased to the right, plus a split tail over the back.
            b.Loft(0x075451,X,24,R(20,1362,-57,85,67),R(9,1405,-62,160,111),
                R(-5,1446,-68,194,128),R(-10,1484,-66,160,113),R(0,1509,-68,103,96));
            b.Loft(Jade,Y,12,R(-166,1482,-90,23,17),R(-126,1469,4,29,17),R(-68,1447,48,33,18),
                R(15,1422,62,31,16),R(119,1432,34,30,17),R(172,1452,-31,25,9));
            b.Loft(Mint,Y,8,R(-129,1453,16,6,6),R(-68,1427,64,6,6),R(12,1402,77,6,6),R(113,1410,47,6,6));
            b.Loft(0x087969,X,10,R(-64,1455,-151,75,30),R(-88,1361,-206,74,23),
                R(-95,1194,-235,59,19),R(-171,1033,-283,0,0));
            b.Loft(0x47C88F,X,10,R(-60,1440,-178,44,20),R(-122,1346,-219,42,16),R(-222,1197,-222,0,0));
            Jewel(b,P(-101,1434,56),0x007059,31,42);
        }
        static void Cans(HeroSculpt b)
        {
            for(int s=-1;s<=1;s+=2)
            {
                void Disc(int c,float x,float length,float r)=>b.Rod(c,P(s*x,1660,-42),P(s*(x+length),1660,-42),r*.001f,-1,16);
                Disc(Ink,132,51,82);Disc(Violet,182,13,69);Disc(Lime,194,9,53);Disc(Ink,203,7,42);
                b.Box(Lime,P(s*211,1660,-42),P(8,48,12),.004f,new Vector3(-21,0,0));
                b.Loft(Ink,X,10,R(s*173,1704,-50,18,31),R(s*157,1770,-64,19,31),
                    R(s*107,1823,-69,18,31),R(s*40,1846,-69,15,31),R(0,1851,-69,13,31));
            }
        }
        static void Tank(HeroSculpt b)
        {
            b.Box(Ink,P(0,1288,-203),P(283,324,122),.032f,default,2);
            for(int s=-1;s<=1;s+=2)
            {
                float x=95*s;
                b.Rod(Violet,P(x,1125,-248),P(x,1450,-248),.071f);
                b.Rod(Lime,P(x,1193,-248),P(x,1370,-248),.073f);
                b.Rod(Slate,P(x,1444,-248),P(x,1481,-248),.065f,.049f);
                b.Loft(Ink,X,10,R(x,1460,-248,37,31),R(s*146,1514,-168,33,30),
                    R(s*168,1507,-38,34,29),R(s*147,1443,51,33,26),R(s*119,1336,63,28,21),
                    R(s*97,1210,55,23,18),R(s*99,1091,52,22,15));
                b.Box(0x633EC0,P(s*122,1359,80),P(59,82,23),.01f,new Vector3(1,s*13,-s*15));
                b.Box(Lime,P(s*122,1363,91),P(41,19,10),.003f,new Vector3(1,s*13,-s*15));
            }
        }
        static void Blossom(HeroSculpt b)
        {
            for(int s=-1;s<=1;s+=2)
            {
                b.Orb(Warm,P(s*116,1642,7),P(13,15,13));
                b.Rod(Gold,P(s*116,1637,7),P(s*127,1599,21),.003f);
                b.Orb(Ice,P(s*127,1590,21),P(10,18,10));
                b.Loft(Pink,Z,10,R(s*92,1753,-87,26,33),R(s*128,1812,-116,32,54),
                    R(s*125,1865,-142,18,32),R(s*106,1893,-161,0,0));
                b.Orb(0xFFC2CE,P(s*128,1818,-87),P(22,31,11),new Vector3(0,0,-s*14));
            }
        }
        static void Petal(HeroSculpt b)
        {
            for(int s=-1;s<=1;s+=2)
            {
                b.Loft(Wine,X,10,R(s*121,1030,-55,51,38),R(s*168,961,-57,68,85),
                    R(s*200,867,-79,59,74),R(s*232,732,-159,0,0));
                b.Loft(Pink,X,10,R(s*104,1033,-26,29,24),R(s*143,968,12,56,42),
                    R(s*194,886,10,47,30),R(s*221,807,-27,0,0));
            }
            Jewel(b,P(0,980,41),Pink,52,57);
        }
        static void Knot(HeroSculpt b)
        {
            b.Loft(0x9E326A,X,24,R(0,1712,-40,157,177),R(0,1723,-40,174,192),R(0,1763,-43,170,189),R(0,1775,-43,145,160));
            b.Loft(Warm,X,24,R(0,1728,-40,176,195),R(0,1738,-41,176,195));
            b.Rod(Gold,P(0,1790,-85),P(0,1858,-85),.053f,.059f);
            b.Orb(0x402344,P(0,1874,-93),P(74,49,69),new Vector3(0,0,-9));
            b.Rod(Warm,P(-96,1857,-116),P(91,1887,-85),.007f);
            b.Orb(Gold,P(94,1888,-85),P(13,13,13));
        }
        static void Obi(HeroSculpt b)
        {
            b.Loft(0x6C265D,X,24,R(0,938,-72,193,158),R(0,968,-72,210,166),R(0,1037,-72,200,162),R(0,1054,-72,182,144));
            b.Loft(0xD75188,Y,10,R(-203,1033,-57,27,21),R(-162,1022,38,25,18),
                R(-83,1005,87,26,18),R(26,976,104,29,15),R(140,960,57,24,18),R(191,951,-1,22,14));
            b.Loft(Wine,X,8,R(106,993,81,48,17),R(134,913,95,46,19),R(159,782,82,40,14),R(163,755,83,0,0));
            b.Box(Warm,P(155,803,98),P(77,19,8),.003f,new Vector3(0,0,9));
            b.Orb(Gold,P(99,970,98),P(41,42,20));
            b.Orb(0x66205A,P(99,970,103),P(31,32,19));
        }
        static void Fan(HeroSculpt b)
        {
            // A jade hair fan fixed below the ponytail and swept behind the ears.
            for(int s=-1;s<=1;s+=2)
            {
                b.Loft(0x065756,Z,10,R(s*113,1660,-95,12,21),R(s*148,1711,-134,22,41),
                    R(s*166,1794,-171,14,27),R(s*159,1868,-192,0,0));
                b.Loft(Jade,Z,10,R(s*115,1671,-76,18,22),R(s*159,1709,-101,20,36),
                    R(s*189,1768,-131,14,27),R(s*199,1814,-158,0,0));
                b.Loft(Warm,Z,8,R(s*121,1672,-56,12,14),R(s*144,1719,-88,12,13),
                    R(s*150,1769,-118,6,6),R(s*159,1820,-141,0,0));
                b.Rod(Warm,P(s*92,1662,-46),P(s*146,1662,-46),.033f);
                b.Orb(Mint,P(s*144,1662,-46),P(12,21,21));
            }
        }
        static void Lamellar(HeroSculpt b)
        {
            // Fitted breastplate, staggered flanges behind the centre stone.
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<2;i++)
                {
                    float d=62*i;
                    int lacquer=i==0?0x0E5462:0x167E78;
                    b.Loft(lacquer,Y,8,R(0,1251+d,110,38,18),R(side*56,1276+d,87,39,19),
                        R(side*124,1347+d,52,40,17),R(side*161,1366+d,13,22,11));
                    b.Loft(Gold,Y,6,R(0,1235+d,128,6,7),R(side*57,1260+d,106,6,8),
                        R(side*122,1331+d,71,6,7),R(side*161,1356+d,19,4,5));
                }
                b.Loft(Jade,X,10,R(side*80,1458,-186,57,34),R(side*93,1351,-233,59,20),
                    R(side*71,1162,-237,54,18),R(side*50,1066,-242,0,0));
                b.Rod(Gold,P(side*93,1351,-254),P(side*63,1124,-254),.009f,.004f,8);
            }
            Jewel(b,P(0,1382,117),Jade,38,60);
        }
        static void Chain(HeroSculpt b)
        {
            // A pocket watch hanging from two draped lengths of cable.
            for(int s=-1;s<=1;s+=2)
            {
                b.Loft(Warm,Y,8,R(s*137,1438,-30,4,4),R(s*124,1408,21,6,6),
                    R(s*89,1356,41,5,5),R(s*37,1322,53,5,5),R(0,1315,56,5,5));
                b.Orb(Gold,P(s*118,1400,24),P(16,16,12));
            }
            b.Rod(Warm,P(0,1267,33),P(0,1267,74),.056f,-1,24);
            b.Rod(Ink,P(0,1267,74),P(0,1267,78),.047f,-1,24);
            b.Rod(0x7AACEC,P(0,1267,78),P(0,1267,81),.039f,-1,20);
            b.Rod(Ice,P(0,1267,84),P(-15,1297,84),.004f);
            b.Rod(Ice,P(0,1267,84),P(22,1275,84),.004f);
            b.Orb(Gold,P(0,1267,87),P(8,8,6));
            // Opaque folds keep the cape solid from the rear.
            b.Loft(0x282C67,X,20,R(0,1475,-123,169,72),R(0,1426,-174,209,65),
                R(0,1247,-188,171,57),R(0,1121,-217,124,45),R(0,1092,-214,0,0));
            b.Rod(Warm,P(0,1300,-221),P(0,1300,-257),.042f,-1,12);
            b.Rod(Violet,P(0,1300,-257),P(0,1300,-262),.031f,-1,12);
            b.Box(Ice,P(0,1300,-266),P(19,19,8),.002f,new Vector3(0,0,45));
        }
        static void Almanac(HeroSculpt b)
        {
            Quaternion q=Quaternion.Euler(-7,35,9);
            Vector3 Loc(float x,float y,float z)=>P(147,943,13)+q*P(x,y,z);
            void Cover(int c,float x,float y,float z,float w,float h,float d,float r)
                =>b.Box(c,Loc(x,y,z),P(w,h,d),r*.001f,q.eulerAngles);
            Cover(Ink,0,0,0,142,185,63,10);
            Cover(Gold,0,0,15,129,170,52,5);
            Cover(0x44347A,0,0,45,141,185,17,7);
            Cover(0x221843,-62,0,9,25,188,86,7);
            Cover(0x6886F1,11,6,54,107,32,9,4);
            Cover(Warm,36,6,61,31,47,10,4);
            Cover(Violet,36,6,68,16,31,7,3);
        }
        static void Forge(HeroSculpt b)
        {
            // The red visor is separated from the original skull. Wrap a dark
            // backing around the openings, leaving the moving eyes in front.
            b.Loft(Ink,X,24,R(0,1518,37,102,99),R(0,1548,48,154,115),
                R(0,1644,34,180,133),R(0,1718,26,183,145),R(0,1776,12,130,124));
            b.Loft(Copper,X,10,R(0,1815,-233,0,0),R(0,1859,-135,39,54),
                R(0,1876,-27,43,63),R(0,1857,100,42,40),R(0,1808,172,34,16));
            b.Loft(0xF44F20,X,10,R(0,1805,132,42,27),R(0,1891,62,44,43),
                R(0,1921,-52,52,46),R(0,1898,-173,42,38),R(0,1842,-266,23,31),R(0,1769,-319,0,0));
            b.Loft(Warm,X,10,R(0,1769,180,20,16),R(0,1864,145,21,21),
                R(0,1909,35,20,21),R(0,1915,-94,19,19),R(0,1886,-219,0,0));
            for(int s=-1;s<=1;s+=2)
            {
                b.Loft(Warm,Y,8,R(0,1695,214,12,9),R(92*s,1700,206,11,10),
                    R(177*s,1719,168,11,11),R(239*s,1742,111,9,9),R(255*s,1748,45,7,8));
                b.Rod(0x8B2535,P(s*186,1711,-24),P(s*255,1711,-24),.076f);
                b.Rod(Warm,P(s*252,1711,-24),P(s*269,1711,-24),.059f);
                b.Rod(Copper,P(s*269,1711,-24),P(s*273,1711,-24),.042f,.034f,8);
            }
            b.Loft(Copper,X,8,R(0,1483,192,0,0),R(0,1533,206,20,8),R(0,1653,211,24,10),R(0,1701,207,31,12));
            Jewel(b,P(0,1736,211),0xB23224,46,60);
        }
        static void Mantle(HeroSculpt b)
        {
            b.Loft(0x6B2132,X,20,R(0,1404,-64,170,152),R(0,1448,-67,246,181),
                R(0,1495,-70,228,173),R(0,1532,-63,145,122));
            b.Loft(0xAD3045,X,18,R(0,1430,-192,196,43),R(0,1377,-214,220,56),
                R(0,1108,-251,178,44),R(0,937,-296,170,38),R(0,914,-294,0,0));
            b.Loft(Warm,X,18,R(0,949,-294,175,41),R(0,968,-291,175,41));
            b.Rod(Copper,P(0,1408,74),P(0,1408,127),.044f,-1,10);
            b.Rod(Gold,P(0,1408,127),P(0,1408,137),.034f,-1,10);
            b.Orb(0x34DBEE,P(0,1408,139),P(18,18,10));
        }
    }
}
