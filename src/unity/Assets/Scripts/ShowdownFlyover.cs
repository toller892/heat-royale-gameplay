using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        float FlightSeconds=>shoal18?16f:island16?14f:melaka13?13f:12f;
        static readonly int FlySolar22=Shader.PropertyToID("_FlySun22");
        bool flying;
        float flightAge;
        Vector3 shoulderHome;
        // One-shot camera pass in the live district. All time on this path is
        // presentation time. The first combat tick happens after the handoff.
        void LaunchRound()=>Begin(aerial:true);

        void TakeOff()
        {
            flying=true;flightAge=0;
            bool mode=fps;fps=false;CameraPose(0);
            shoulderHome=world.transform.position;fps=mode;
            hands.enabled=false;arms.Root.gameObject.SetActive(false);
            hero.model.Root.gameObject.SetActive(!fps);
            for(int a=1;a<team.Count;a++)team[a].Animate(0,Frame);
            PlayIntro18();
            FlyCamera(0);
        }
        void StopFlight()
        {
            if(!flying)return;
            Shader.SetGlobalVector(FlySolar22,Vector4.zero);
            StopIntro18();flying=false;flightAge=0;lens.aerial=0;lens.focusBlend=1;ShowHorizon(0);
        }
        void Land()
        {
            if(!flying)return;
            StopFlight();if(island16)ResetCable16();
            RefreshView();CameraPose(0);
            ignoreLook=2;
            StartStreet();
        }
        void AdvanceFlight(float dt)
        {
            flightAge=Mathf.Min(FlightSeconds,flightAge+dt);
            if(flightAge>=FlightSeconds-.00001f){Land();return;}
            // Keep idle breathing and the equipment hover, but no hits, heat,
            // loot pickups, AI movement or weather changes during the shot.
            hero.Animate(flightAge,dt);
            foreach(var item in items)item.Update(flightAge-FlightSeconds);
            FlyCamera(flightAge/FlightSeconds);if(island16)AudioIsland16(dt);
        }
        // Hermite tangents are velocities per full shot. Sharing velocities at
        // the four cuts keeps the crane and pan continuous through each bend.
        static Vector3 Cruise(float t,float a,float b,Vector3 p,Vector3 v,Vector3 q,Vector3 w)
        {
            float u=Mathf.InverseLerp(a,b,t);
            return Vector3.LerpUnclamped(p,q,u*u*(3-2*u))+(b-a)*u*(1-u)*((1-u)*v-u*w);
        }
        static Vector3 FlightCurve(float t,Vector3 p0,Vector3 v0,Vector3 p1,Vector3 v1,
            Vector3 p2,Vector3 v2,Vector3 p3,Vector3 v3,Vector3 home)
        {
            if(t<.34f)return Cruise(t,0,.34f,p0,v0,p1,v1);
            if(t<.66f)return Cruise(t,.34f,.66f,p1,v1,p2,v2);
            if(t<.87f)return Cruise(t,.66f,.87f,p2,v2,p3,v3);
            return Cruise(t,.87f,1,p3,v3,home,Vector3.zero);
        }
        void FlyCamera(float t)
        {
            Shader.SetGlobalVector(FlySolar22,new Vector4(t*FlightSeconds,t,
                shoal18?3:island16?2:melaka13?1:0,melaka13?dusk13:0));
            if(shoal18){FlyShoal18(t);return;}
            if(island16){FlyIsland16(t);return;}
            if(melaka13){FlyMelaka13(t);return;}
            float near=fps?Sweep(.765f,1,t):0;
            var dest=shoulderHome;
            var eye=FlightCurve(t,
                new Vector3(-24,29.6f,-31.5f),new Vector3(12,-2,2),
                new Vector3(-18.2f,27.8f,-29.3f),new Vector3(24,-11,10),
                new Vector3(-3.66f,15.9f,-21.9f),new Vector3(31,-53,34),
                new Vector3(.20f,4.35f,-15.72f),new Vector3(9,-35,17),dest);
            eye+=near*(hero.Eye-shoulderHome);
            // Pitch, yaw, then vertical field of view. Preserve the antennae
            // and sky bridge in the opening frame before tilting to the street.
            var framing=FlightCurve(t,
                new Vector3(6.72f,6.9f,42),new Vector3(-1,1,-3),
                new Vector3(6.4f,8.5f,43.5f),new Vector3(12,5,9),
                new Vector3(23,8,57),new Vector3(1,-26,69),
                new Vector3(12,1.2f,67),new Vector3(-128,-23,22),new Vector3(-pitch,yaw,67));
            float roll=-1.2f*Mathf.Sin(t*Mathf.PI)+2.1f*Mathf.Sin(Sweep(.28f,.90f,t)*Mathf.PI);
            world.transform.SetPositionAndRotation(eye,Quaternion.Euler(framing.x,framing.y,roll));
            world.fieldOfView=framing.z+5*near;
            lens.aerial=1-Sweep(.75f,.995f,t);
            ShowHorizon(1-Sweep(.58f,.97f,t));
        }
        void FlightInput(bool enter)
        {
            if(Input.GetKeyDown(KeyCode.V))
            {
                fps=!fps;hero.model.Root.gameObject.SetActive(!fps);
                if(flightAge>FlightSeconds*.76f){Land();return;}
            }
            if(enter||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0)||
               Key(KeyCode.W)+Key(KeyCode.A)+Key(KeyCode.S)+Key(KeyCode.D)>0)
            {Land();return;}
            // Use real time for the travel sequence. Correct drift against the
            // score after a stalled frame, without snapping to each audio buffer.
            float step=Time.unscaledDeltaTime;
            if(score18 && score18.isPlaying && score18.timeSamples>0){
                float remaining=(float)score18.timeSamples/score18.clip.frequency-flightAge;
                if(Mathf.Abs(remaining-step)>.056f)step=Mathf.Max(0,remaining);
            }
            AdvanceFlight(step);
        }
    }
}
