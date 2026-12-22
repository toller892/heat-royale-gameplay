using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        Skybox flyoverSky;
        Material flyoverPaint;

        // A camera-local override. Never touch the shared weather sky, the
        // reflection environment, or any of the portrait / weapon cameras.
        void InitHorizon()
        {
            if(flyoverSky)return;
            flyoverPaint=new Material(Resources.Load<Shader>("KopiHorizon"));
            flyoverSky=world.gameObject.AddComponent<Skybox>();
            flyoverSky.material=flyoverPaint;
            flyoverSky.enabled=false;
        }

        void ShowHorizon(float weight)
        {
            if(!flyoverSky)return;
            bool active=weight>.0001f;
            if(active)flyoverPaint.SetFloat("_Reveal",Mathf.Clamp01(weight));
            if(flyoverSky.enabled!=active)flyoverSky.enabled=active;
        }

        void DisposeHorizon()
        {
            if(flyoverSky){flyoverSky.enabled=false;flyoverSky.material=null;Destroy(flyoverSky);}
            if(flyoverPaint)Destroy(flyoverPaint);
        }
    }
}
