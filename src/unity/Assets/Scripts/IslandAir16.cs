using UnityEngine;

namespace HeatRoyale
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class IslandAir16
    {
        // Mist bank crosses the ridge and the hiking trail. Both the opponent
        // sight test and the optical depth pass sample the same moving volume.
        internal static Vector4 bank;
        internal static float rain;
        internal static float Visibility(Vector3 a,Vector3 b){
            float fog=0;
            for(int i=0;i<5;i++){
                Vector3 v=Vector3.Lerp(a,b,i*.25f);
                float dz=(v.z+.22f*v.x-bank.y)/13;
                float dy=(v.y-bank.z)/9;
                fog+=Mathf.Clamp01(1-dz*dz-dy*dy);
            }
            return Mathf.Max(.36f,1-rain*.22f-bank.w*fog*.125f);
        }
    }
    public sealed partial class Showdown
    {
        void Sky16(float seconds){
            float f=.106f*seconds-1.1f;
            var wet=weather.rain;
            var sun=RenderSettings.sun;
            float temp=Mathf.Clamp01(seconds/300);
            sun.transform.rotation=SunArc17(temp);
            sun.color=Color.Lerp(Color.Lerp(new Color(1,.866f,.67f),new Color(1,.95f,.85f),temp),new Color(.84f,.93f,1),wet);
            sun.intensity=1.27f-.12f*temp-(.57f-.12f*temp)*wet;
            sun.shadowStrength=.975f-.50f*wet;
            Shader.SetGlobalVector("_SkyLight15",-sun.transform.forward);
            IslandAir16.rain=wet;
            IslandAir16.bank=new Vector4(1,Mathf.Sin(f)*42,11+Mathf.Cos(.071f*seconds)*6,.74f+wet*.24f);
            Shader.SetGlobalVector("_Island16",IslandAir16.bank);
            LightAir17(temp);
        }
    }
}
