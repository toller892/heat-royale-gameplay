using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Read-only view of the match. Light exposure controls radiance and
        // mirage strength, never Climate.Rate(), actor stats or aim.
        static readonly int Air22ID=Shader.PropertyToID("_HeatAir22");
        static readonly int Body22ID=Shader.PropertyToID("_HeatBody22");
        static readonly int Day22ID=Shader.PropertyToID("_HeatDay22");
        bool playing22,wasShade22,wasWet22,wasMist22,wasRaining22,sipCue22;
        float sun22,shade22,lagoon22,falls22,storm22,cool22,drink22,skin22;
        float hotAir22,wetGlass22,coolLockTime22,sunProbe22,occlusion22;
        static float EaseAir22(float a,float b,float v)=>SmoothStep(0,1,InverseLerp(a,b,v));
        void ClearClimate22()
        {
            StopFever221();perceived221=zoneHeat222=0;
            playing22=false;wasShade22=wasWet22=wasMist22=wasRaining22=sipCue22=false;
            sun22=shade22=lagoon22=falls22=storm22=cool22=drink22=skin22=0;
            hotAir22=wetGlass22=coolLockTime22=sunProbe22=occlusion22=0;
            Shader.SetGlobalVector(Air22ID,Vector4.zero);
            Shader.SetGlobalVector(Body22ID,Vector4.zero);
            Shader.SetGlobalFloat(Day22ID,0);
            if(lens)lens.ClearClimate22();
            StopThermalAudio22();HideWorldThermal22();
        }
        void FeelWeather22(float dt)
        {
            if(phase!=Phase.Fight||!hero.alive||flying||previewSequence||armoryOpen){
                if(playing22)ClearClimate22();
                return;
            }
            bool initial=!playing22;
            playing22=true;
            var p=hero.Pos;
            bool covered=Climate.Inside(p);
            bool lagoon=shoal18&&Semporna18.Submerged(p);
            bool spray=island16&&IslandRoute16.MistPool(p);
            bool downpour=!covered&&weather.sky==3;
            bool safe=!Climate.Outside(p);
            float Approach(float old,float value,float k)=>initial?value:Lerp(old,value,1-Exp(-dt*k));
            // Use the actor's feet, not the follow camera, for both ring checks.
            // A moving ring can overtake a stationary player. Drinks only relieve body heat.
            bool exposed=!practice&&!safe;
            zoneHeat222=Approach(zoneHeat222,exposed?1:0,exposed?5.8f:5.1f);
            if(!exposed&&zoneHeat222<.004f)zoneHeat222=0;
            shade22=Approach(shade22,covered?1:0,5.8f);
            lagoon22=Approach(lagoon22,lagoon?1:0,8);
            falls22=Approach(falls22,spray?1:0,4.6f);
            storm22=Approach(storm22,downpour?1:0,2.7f);
            sunProbe22-=dt;
            if(sunProbe22<=0){
                sunProbe22=.09f;
                var light=RenderSettings.sun;
                occlusion22=light&&Physics.Raycast(hero.Eye,-light.transform.forward,65,Arena,
                    QueryTriggerInteraction.Ignore)?1:0;
            }
            float daylight=melaka13?1-EaseAir22(.15f,.75f,dusk13):1;
            float solar=weather.sky==3?0:weather.sky==1?.23f:weather.sky==2?1:.67f;
            hotAir22=Approach(hotAir22,solar*daylight,3.2f);
            var openLight=(1-shade22)*(.98f-.70f*occlusion22);
            sun22=Approach(sun22,hotAir22*openLight*(1-.91f*Max(lagoon22,falls22)),6.2f);
            float heat=hero.heat;
            perceived221=Approach(perceived221,heat,heat>perceived221?8.5f:5.6f);
            float relief=Max(lagoon22,Max(falls22,storm22));
            float skin=EaseAir22(35,93,heat);
            skin22=Approach(skin22,skin,skin22<skin?3.5f:1.6f);
            coolLockTime22=Max(0,coolLockTime22-dt);
            cool22=Max(0,cool22-dt*.75f);drink22=Max(0,drink22-dt*.87f);
            wetGlass22=Max(0,wetGlass22-dt*.43f);
            bool splash=lagoon&&!wasWet22;
            if(!initial&&splash)wetGlass22=1;
            if(!initial&&safe&&coolLockTime22<=0){
                float transition=splash?1:spray&&!wasMist22?.86f:covered&&!wasShade22?.64f:
                    downpour&&!wasRaining22?.49f:0;
                if(transition>0){
                    cool22=transition*(.79f+.21f*skin22);
                    coolLockTime22=.92f;
                }
            }
            if(sipCue22){drink22=cool22=1;coolLockTime22=1.2f;sipCue22=false;}
            wasShade22=covered;wasWet22=lagoon;wasMist22=spray;wasRaining22=downpour;
            float drive=EaseAir22(89,94,heat);
            Shader.SetGlobalFloat(Day22ID,hotAir22);
            Shader.SetGlobalVector(Air22ID,new Vector4(sun22,shade22,Max(lagoon22,falls22),cool22));
            Shader.SetGlobalVector(Body22ID,new Vector4(heat,skin22,drive,1));
            float sight=1-EaseAir22(.04f,.94f,zoom);
            if(examining!=0||oracleWatch21||sunLift20)sight=0;
            lens.SetWeather22(clock,sight,hotAir22,storm22,wetGlass22,drink22,falls22,skin22,drive,safe);
            WorldThermal22(dt,sun22,shade22,lagoon22,falls22,storm22,cool22,heat);
            UpdateThermalAudio22(dt,sun22,shade22,lagoon22,falls22,storm22,cool22,drink22,heat);
        }
    }

    public sealed partial class Lens
    {
        internal bool inClimate22;
        Vector4 light22,relief22,body22;
        internal void ClearClimate22(){inClimate22=false;light22=relief22=body22=Vector4.zero;}
        internal void SetWeather22(float clock,float sight,float day,float rain,float drops,float drink,
            float mist,float skin,float drive,bool safe)
        {
            inClimate22=true;
            light22=new Vector4(clock,sight,day,rain);
            relief22=new Vector4(drops,drink,mist,safe?1:0);
            body22=new Vector4(skin,drive,0,1);
        }
        void LensClimate22(bool depth)
        {
            float f=Tan(source.fieldOfView*Deg2Rad*.5f);
            Vector4 lens22=new Vector4(f*source.aspect,f,depth?1:0,0);
            mat.SetVector("_Window22",lens22);
            mat.SetMatrix("_Basis22",source.transform.localToWorldMatrix);
            mat.SetVector("_Light22",light22);
            mat.SetVector("_Relief22",relief22);
            mat.SetVector("_Body22",body22);
        }
    }
}
