using UnityEngine;
using Ring=HeatRoyale.HeroSculpt.Ring;
namespace HeatRoyale
{
    internal static class RivalLime
    {
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z)*.001f;
        static Ring R(float x,float y,float z,float w,float h)=>new Ring(P(x,y,z),w*.001f,h*.001f);
        internal static void Fit(Transform root,Transform[] bones)
        {
            var crest=HeroSculpt.Part(root,"Lime | Leaf gecko",b=>{
                const int ivy=0x277943, stem=0x46B659, pulp=0xE9FA66;
                // A hinged-looking crest that sweeps from the brow to the nape.
                b.Loft(ivy,Vector3.right,14,R(0,1767,134,8,7),R(0,1813,65,39,25),
                    R(0,1840,-12,46,35),R(0,1857,-98,24,23),R(0,1886,-153,0,0));
                b.Loft(stem,Vector3.right,14,R(0,1773,139,6,4),R(0,1818,77,34,22),
                    R(0,1849,-9,40,31),R(0,1867,-95,21,19),R(0,1886,-153,0,0));
                b.Loft(pulp,Vector3.right,10,R(0,1781,138,3,2),R(0,1829,82,10,14),
                    R(0,1872,-9,8,9),R(0,1883,-111,0,0));
                for(int s=-1;s<=1;s+=2){
                    b.Loft(ivy,Vector3.up,12,R(137*s,1667,-25,52,39),R(179*s,1681,-39,47,27),
                        R(219*s,1712,-85,23,18),R(251*s,1754,-113,0,0));
                    b.Loft(stem,Vector3.up,12,R(144*s,1675,-15,41,39),R(182*s,1683,-26,37,24),
                        R(219*s,1712,-75,19,14),R(251*s,1754,-113,0,0));
                    b.Loft(pulp,Vector3.up,10,R(154*s,1674,2,6,14),R(185*s,1685,-4,9,7),
                        R(218*s,1714,-61,4,6),R(251*s,1754,-113,0,0));
                    b.Orb(ivy,P(17*s,1606,165),P(4,5,3),new Vector3(0,s*6,s*15));
                    b.Orb(pulp,P(s*99,1589,142),P(9,6,6),new Vector3(0,s*24,0));
                    b.Orb(pulp,P(s*115,1583,130),P(5,4,5));
                }
            });
            crest.SetParent(bones[0],true);
            var collar=HeroSculpt.Part(root,"Woven band | Lime flight jacket",b=>{
                // The narrow elastic collar follows the thorax, leaving clearance
                // below the jaw when the head tracks an opponent.
                b.Loft(0x172847,Vector3.right,24,R(0,1448,-70,155,145),R(0,1461,-70,187,169),
                    R(0,1496,-68,162,146),R(0,1508,-66,143,138));
                b.Loft(0x4350A7,Vector3.right,24,R(0,1457,-70,175,161),R(0,1465,-70,189,172),
                    R(0,1479,-69,181,162),R(0,1489,-67,161,149));
                b.Loft(0xC9F132,Vector3.right,24,R(0,1462,-70,186,171),R(0,1466,-70,190,173),
                    R(0,1469,-70,187,170));
                b.Rod(0x101946,P(0,1438,47),P(0,1438,99),.041f,-1,12);
                b.Rod(0xFDF4AD,P(0,1438,98),P(0,1438,104),.033f,-1,20);
                b.Rod(0x8AE431,P(0,1438,104),P(0,1438,109),.028f,-1,20);
                for(int j=0;j<6;j++){
                    float q=j*Mathf.PI/3f;
                    b.Rod(0xFFF7C2,P(0,1438,109),P(27*Mathf.Cos(q),1438+27*Mathf.Sin(q),109),.0021f,-1,6);
                }
            });
            collar.SetParent(bones[50],true);
        }
    }
}
