using UnityEngine;
namespace HeatRoyale
{
    internal static class Roster
    {
        internal const int Ken=18, Bran=19, Summer=20, Count=21;
        internal static readonly string[] Names={"RIO","SURI","KAI","MANGO", "KAYA", "PEPPER", "TOAST", "BASIL", "SAGO", "LYCHEE", "MOCHI", "LIME", "PANDAN", "WASABI", "PAPAYA", "COCO", "GINGER", "MINT", "KEN", "BRAN", "SUMMER"};
        internal static readonly Color[] Tones=Palette("43E6D2","FFB734","B197FF","FF9A16","00CAB3","F43541","FFB153","38B184","F1E5D4","F95488","FFC065","A2E436","088C81","B6DE27","F66635","73BCFF","EFA237","42DCCA","C5B2F4","58E4D0","69E9B9");
        internal static readonly Color[] Details=Palette("FE4B3B","FA622E","7237DB","11587A","FFDB63","63EBFF","C54425","FFDF61","FF5339","AEFCEC","B24C9A","384C9F","E2CA6C","3C317F","40F0E2","51469C","913138","FFF1CF","FFBD50","FF8C46","F52D49");
        // Shared movement only. Each new slot imports a separate authored outfit and body.
        internal static readonly int[] Motions={0,1,2,0,1,2,0,1,2,1,0,2,0,2,0,1,0,2,0,0,1};
        static Color[] Palette(params string[] codes)=>System.Array.ConvertAll(codes,Art.Tint);
    }
}
