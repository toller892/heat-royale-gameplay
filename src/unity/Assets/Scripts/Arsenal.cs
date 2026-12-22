using UnityEngine;
namespace HeatRoyale
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Arsenal
    {
        [System.Serializable] public class Tier
        {
            public int rank,mag;
            public float heat,interval,reach,reload;
            [System.NonSerialized] public float aiReach;
            public string quality,perk,sku;
        }
        [System.Serializable] public class Weapon
        {
            public int no;
            public string id,name,en,category,role,counter,color;
            public Tier[] levels;
        }
        [System.Serializable] class Database
        {
            public Weapon[] weapons;
            public string[] categories,tiers,colors;
        }
        static Database db;
        static Color[] palette;
        public const int Count=84,Total=92;
        public static bool IsMythic(int id)=>id>Count&&id<=Total;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache(){db=null;palette=null;}
        static Database Data
        {
            get
            {
                if(db==null)
                {
                    var asset=Resources.Load<TextAsset>("Arsenal");
                    db=JsonUtility.FromJson<Database>(asset.text);
                    var special=Resources.Load<TextAsset>("Mythics");
                    var extra=JsonUtility.FromJson<Database>(special.text);
                    System.Array.Resize(ref db.weapons,Total);
                    extra.weapons.CopyTo(db.weapons,Count);
                    Ballistics19.Configure(db.weapons);
                    Resources.UnloadAsset(special);
                    System.Array.Resize(ref db.colors,6);db.colors[5]="#FF548D";
                    System.Array.Resize(ref db.tiers,6);db.tiers[5]="神话";
                    palette=System.Array.ConvertAll(db.colors,Art.Tint);
                    Resources.UnloadAsset(asset);
                }
                return db;
            }
        }
        public static Weapon Get(int id)=>Data.weapons[id-1];
        public static Tier Level(int id,int rank)=>Get(id).levels[IsMythic(id)?0:rank-1];
        public static Color Tint(int rank){if(palette==null)_=Data;return palette[Mathf.Clamp(rank-1,0,5)];}
        public static string ColorCode(int rank)=>Data.colors[rank-1];
        public static string Quality(int rank)=>Data.tiers[rank-1];
        public static string Category(int index)=>Data.categories[index];
        public const int Keris=90,Solar=91,Oracle=92;
        public static bool IsMelee(int id)=>id==Keris;
        public static bool IsDevice(int id)=>id>=61&&id<=70;
        public static bool IsThrow(int id)=>id==84||id>=51&&id<=60;
        public static bool IsScope(int id)=>id==86||id==83||id>=31&&id<=40;
        public static int Style(int id)=>id<=0?0:IsThrow(id)?4:IsScope(id)?3:IsMelee(id)||id==89||id==82||id>=11&&id<=20?2:1;
        public static int Salvage(int rank)=>rank>=4?3:rank>=3?2:1;
    }
}
