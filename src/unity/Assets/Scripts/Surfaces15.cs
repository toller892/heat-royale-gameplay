using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Resources are loaded once. The same world-space finish is shared by
        // both cities and stays fixed while the camera or the player moves.
        void BindSurfaces15()
        {
            void Set(string channel,string id)
            {
                var map=Resources.Load<Texture2D>("Surface15/"+id+"_1k");
                if(!map)throw new System.InvalidOperationException("Missing street texture "+id);
                map.anisoLevel=8;
                map.filterMode=FilterMode.Trilinear;
                Shader.SetGlobalTexture(channel,map);
            }
            void Surface(string group,string id)
            {
                Set(group+"Base",id+"_diff");
                Set(group+"Normal",id+"_nor_gl");
                Set(group+"Rough",id+"_rough");
            }
            Set("_Patina235","salt_wear");
            Surface("_Stone15","cobblestone_floor_05");
            Surface("_Brick15","red_brick_pavers");
            Surface("_Wall15","painted_plaster_wall");
            Surface("_Board15","weathered_brown_planks");
        }
    }
}
