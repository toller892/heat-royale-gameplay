using UnityEngine;
namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Stride length relative to the authored cycle, shoulder response,
        // inclination and heel recovery. These affect the rig only. All runners
        // still use the same controller, acceleration and gameplay speeds.
        readonly struct RunStyle
        {
            public readonly float stride,swing,drive,recovery;
            public RunStyle(float length,float shoulder,float lean,float heel)
            {stride=length;swing=shoulder;drive=lean;recovery=heel;}
        }
        static readonly RunStyle[] styles14={
            new(1.02f,1.13f,1.01f,1.03f),  // Rio — relaxed arm swing
            new(.973f,1.00f,1.09f,.96f),   // Suri — close, quick turnover
            new(1.04f,.79f,1.16f,.92f),    // Kai — longer, more planted
            new(1.01f,1.10f,.94f,.98f),    // Mango
            new(.981f,.88f,1.05f,1.07f),   // Kaya
            new(.967f,1.17f,1.14f,1.03f),  // Pepper
            new(1.034f,.89f,.93f,.96f),    // Toast
            new(.995f,.94f,1.10f,.92f),    // Basil
            new(1.017f,.86f,1.12f,1.02f),  // Sago
            new(.963f,1.05f,.97f,1.09f),   // Lychee
            new(1.022f,1.08f,.91f,.96f),   // Mochi
            new(.977f,1.12f,1.09f,1.08f),  // Lime
            new(1.008f,.93f,.94f,1.07f),   // Pandan
            new(.984f,.91f,1.21f,1.04f),   // Wasabi
            new(1.03f,1.03f,.90f,1.02f),   // Papaya
            new(.989f,1.08f,1.02f,.97f),   // Coco
            new(.96f,1.19f,1.12f,.98f),    // Ginger
            new(1.026f,.84f,.97f,.94f),    // Mint
            new(1.013f,.93f,.975f,1.05f),  // Ken — relaxed shoulders, firm stride
            new(1.037f,.985f,1.055f,.985f),// Bran — long, light steps
            new(.982f,.94f,1.026f,1.067f)  // Summer — compact swing, quick heel recovery
        };
        RunStyle Style14=>styles14[identity];
    }
}
