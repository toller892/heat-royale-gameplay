using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        static Vector3 StreetPoint(float x,float z) => new Vector3(x,0,z);
        // 23 original + 61 perimeter locations. Keep the first twelve pads
        // paired with the outdoor spawns for the opening run to a weapon.
        internal static readonly Vector3[] DistrictGuns={
            StreetPoint(-52,-20),StreetPoint(-56,18),StreetPoint(52,-20),StreetPoint(56,18),
            StreetPoint(-20,-55),StreetPoint(20,-55),StreetPoint(-57,-62),StreetPoint(57,-62),
            StreetPoint(-57,62),StreetPoint(57,62),StreetPoint(-19,58),StreetPoint(19,58),
            StreetPoint(0,46),StreetPoint(-12,44),StreetPoint(12,44),StreetPoint(-5,58),
            StreetPoint(5,58),StreetPoint(-8,67),StreetPoint(8,67),StreetPoint(0,32),
            StreetPoint(0,-48),StreetPoint(-13,-45),StreetPoint(13,-45),StreetPoint(-4,-52),
            StreetPoint(4,-52),StreetPoint(-7,-66),StreetPoint(7,-66),StreetPoint(0,-32),
            StreetPoint(52,0),StreetPoint(44,-4),StreetPoint(44,4),StreetPoint(61,-6),
            StreetPoint(61,6),StreetPoint(65,0),StreetPoint(60,-16),StreetPoint(60,16),
            StreetPoint(-52,0),StreetPoint(-47,-4),StreetPoint(-47,4),StreetPoint(-57,4),
            StreetPoint(-57,-4),StreetPoint(-65,0),StreetPoint(-60,-16),StreetPoint(-60,16),
            StreetPoint(-49,49),StreetPoint(-29,57),StreetPoint(-64,36),StreetPoint(-39,27),
            StreetPoint(49,49),StreetPoint(29,57),StreetPoint(64,36),StreetPoint(39,27),
            StreetPoint(-49,-49),StreetPoint(-29,-57),StreetPoint(-64,-36),StreetPoint(-39,-27),
            StreetPoint(49,-49),StreetPoint(29,-57),StreetPoint(64,-36),StreetPoint(39,-27),
            StreetPoint(0,-14.6f)
        };
        static readonly Vector3[] DistrictLimes={
            StreetPoint(-14,53),StreetPoint(14,53),StreetPoint(-9,37),StreetPoint(9,37),
            StreetPoint(-14,-49),StreetPoint(14,-49),StreetPoint(-9,-37),StreetPoint(9,-37),
            StreetPoint(39,-9),StreetPoint(39,9),StreetPoint(57,-10),StreetPoint(57,10),
            StreetPoint(-39,-9),StreetPoint(-39,9),StreetPoint(-60,-10),StreetPoint(-60,10),
            StreetPoint(-39,48),StreetPoint(39,48),StreetPoint(-39,-48),StreetPoint(39,-48),
            StreetPoint(-61,54),StreetPoint(61,54),StreetPoint(-61,-54),StreetPoint(61,-54),
            StreetPoint(31,37),StreetPoint(-31,37),StreetPoint(31,-37),StreetPoint(-31,-37),
            StreetPoint(48,30),StreetPoint(-48,30),StreetPoint(48,-30),StreetPoint(-48,-30)
        };
        static Vector3[] DistrictBenches=>Semporna18.Active?docks18:IslandRoute16.Active?islandBenches16:MelakaRoute13.Active?harborBenches13:towerBenches;
        static readonly Vector3[] towerBenches={
            StreetPoint(3.4f,-8),StreetPoint(-21,14),StreetPoint(21,14),StreetPoint(0,25),
            StreetPoint(-10,-30),StreetPoint(-52,10),StreetPoint(52,10),
            StreetPoint(0,-57),StreetPoint(0,60),
            StreetPoint(-51,-43),StreetPoint(51,-43),StreetPoint(-51,43),StreetPoint(51,43)
        };
        // All these sites are open to the sky, with several safe choices
        // after the second contraction has been announced.
        static readonly Vector3[] DistrictDrops={
            StreetPoint(0,37),StreetPoint(0,-36),StreetPoint(37,-15),StreetPoint(-37,-15),
            StreetPoint(30,31),StreetPoint(-30,31),StreetPoint(38,20),StreetPoint(-38,20),
            StreetPoint(18,19),StreetPoint(-18,19),StreetPoint(15,-20),StreetPoint(-15,-20)
        };
        void BuildDistrictCover()
        {
            for(int x=-1;x<=1;x+=2)
            {
                Crate(44*x,.5f,x*8);
                Crate(60*x,-12,-x*10);
                for(int z=-1;z<=1;z+=2)
                {
                    Crate(22*x,43*z,x*z*15);
                    Crate(27*x,61*z,x*8);
                    Crate(42*x,20*z,z*11);
                    Crate(52*x,28*z,x*14);
                    Crate(44*x,45*z,-x*7);
                    Crate(57*x,50*z,z*12);
                    Crate(63*x,59*z,x*4);
                }
            }
        }
    }
}
