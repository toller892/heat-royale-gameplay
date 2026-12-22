using UnityEngine;
using Ring = HeatRoyale.HeroSculpt.Ring;

namespace HeatRoyale
{
    // Dimensions follow the shirt sections in the neutral pose, in millimetres.
    internal static class CastDetails
    {
        const int Ivory=0xFFF7E2, Gold=0xFFC028, Orange=0xFF5128, Navy=0x0A2547,
            Lime=0xB6FA25, Carbon=0x19152F, Lilac=0xC3AEFF;
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z)*.001f;
        static Vector2 P(float x,float y) => new Vector2(x,y);

        public static void Fit(Transform chestSpace,Transform hipSpace,int look)
        {
            if(look==0) HeroSculpt.Part(chestSpace,"Rio | Solar pendant",Pendant);
            if(look==1) HeroSculpt.Part(hipSpace,"Suri | Track pouch",Pouch);
            if(look==2) HeroSculpt.Part(chestSpace,"Kai | Console sling",Sling);
        }

        static void Pendant(HeroSculpt b)
        {
            // The chain emerges below the collar and lies close to the cotton insert.
            for(int s=-1;s<=1;s+=2)
            {
                var chain=new[]{V(79*s,1551,48),V(72*s,1534,78),V(62*s,1510,96),
                    V(53*s,1482,116),V(40*s,1451,132),V(26*s,1428,144),
                    V(13*s,1412,150),V(0,1403,154)};
                for(int i=1;i<chain.Length;i++)
                {
                    b.Rod(0xD57A09,chain[i-1],chain[i],.005f,.005f,8);
                    b.Rod(Gold,chain[i-1]+V(0,1,2),chain[i]+V(0,1,2),.0044f,.0044f,8);
                    b.Orb(0xFFE687,(chain[i-1]+chain[i])*.5f,V(5,5,5),default,8);
                }
            }
            b.Box(Gold,V(0,1402,157),V(15,22,13),.005f);
            b.Rod(0xB85B0A,V(0,1367,149),V(0,1367,162),.034f,.035f,24);
            b.Rod(Gold,V(0,1367,162),V(0,1367,166),.035f,.032f,24);
            b.Rod(0xAC1928,V(0,1367,166),V(0,1367,168),.026f,.026f,24);
            b.Badge(0xFF8321,V(0,1367,168),Quaternion.identity,.001f,.002f,P(0,-7),
                P(-18,-8),P(-15,9),P(-8,2),P(-2,11),P(-5,23),P(7,15),P(11,4),
                P(16,10),P(19,-4),P(14,-15),P(2,-21),P(-11,-18));
            b.Badge(Ivory,V(0,1367,170),Quaternion.identity,.001f,.001f,P(0,-11),
                P(-9,-13),P(2,5),P(10,-11),P(6,-18),P(-4,-18));
        }

        static void Pouch(HeroSculpt b)
        {
            // Keep the checked strip above the belt visible. The buckle follows the left hip.
            var band=new Ring[37];
            for(int i=0;i<band.Length;i++)
            {
                float a=i*Mathf.PI/18;
                band[i]=new Ring(V(205*Mathf.Sin(a),979,-12+164*Mathf.Cos(a)),.019f,.009f);
            }
            b.Loft(Navy,Vector3.up,10,band);
            var q=Quaternion.Euler(0,-23,6);
            Vector3 origin=V(-82,980,147);
            Vector3 At(float x,float y,float z)=>origin+q*V(x,y,z);
            void Panel(int c,float x,float y,float z,float w,float h,float d,float r)
                => b.Box(c,At(x,y,z),V(w,h,d),r*.001f,q.eulerAngles,2);
            Panel(Navy,0,0,0,171,93,61,21);
            Panel(Ivory,0,0,15,166,85,49,18);
            Panel(Orange,0,-6,37,145,53,17,8);
            Panel(Navy,0,19,40,134,6,5,2);
            Panel(Gold,49,10,48,11,24,7,3);
            Panel(Navy,-18,-4,48,53,50,10,5);
            b.Badge(Ivory,At(-18,-4,53),q,.001f,.002f,P(3,3),
                P(2,20),P(-14,0),P(-2,0),P(-7,-20),P(15,3),P(4,3),P(13,20));
            Panel(Ivory,27,-8,45,18,5,4,1);
            b.Box(Gold,V(71,979,140),V(21,46,20),.004f,new Vector3(0,17,0));
        }

        static void Sling(HeroSculpt b)
        {
            // Run over the shoulder and around the rib cage, clear of the back print.
            Ring Web(float x,float y,float z)=>new Ring(V(x,y,z),.026f,.008f);
            b.Loft(0x362452,new Vector3(.68f,.73f,0),12,
                Web(-147,1506,-94),Web(-144,1542,-87),Web(-141,1556,-42),
                Web(-133,1557,-3),Web(-122,1540,43),Web(-98,1508,90),
                Web(-72,1473,117),Web(-35,1430,144),Web(9,1384,158),
                Web(54,1340,160),Web(101,1305,145),Web(151,1275,110),
                Web(193,1258,66),Web(210,1249,3),Web(192,1240,-49));
            var q=Quaternion.Euler(-14,-6,-28);
            Vector3 origin=V(-17,1411,148);
            Vector3 At(float x,float y,float z)=>origin+q*V(x,y,z);
            void Panel(int c,float x,float y,float z,float w,float h,float d,float r)
                => b.Box(c,At(x,y,z),V(w,h,d),r*.001f,q.eulerAngles,2);
            Panel(Carbon,0,0,0,198,107,61,18);
            Panel(0x6632CB,0,0,18,188,101,43,16);
            Panel(0xA47BFF,0,31,38,154,6,5,2);
            Panel(Lime,-56,23,43,12,22,7,3);
            Panel(0x281C4B,-17,-9,38,133,55,19,8);
            Panel(Carbon,55,0,38,38,96,12,5);
            Panel(Lime,55,0,48,49,47,17,6);
            Panel(Carbon,55,0,57,27,21,4,2);
            Panel(Lime,55,-1,60,10,21,5,2);
            for(int i=0;i<3;i++)
                b.Box(i==2?Lime:Lilac,At(-51+i*19,-8,49),V(10,28,4),.001f,
                    (q*Quaternion.Euler(0,0,-23)).eulerAngles);
        }
    }
}
