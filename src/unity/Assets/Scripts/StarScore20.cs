using UnityEngine;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    internal static class StarScore20
    {
        // A falling sub-bass hit, a rising bowed fifth and a double chime
        // at the end of grace. No audio network or runtime TTS.
        internal static AudioClip Sound(int voice){
            bool star=voice==0;
            float length=star?10:voice==3?.36f:.46f;
            const int sr=24000;
            int count=(int)(length*sr),channels=star?2:1;
            var data=new float[count*channels];
            var rng=new System.Random(928+voice);
            for(int c=0;c<channels;c++)
            {
                float lp=0,slow=0,pan=c==0?-1:1,osc=0;
                for(int j=0;j<count;j++){
                    float t=j/(float)sr;
                    float n=(float)rng.NextDouble()*2-1;
                    lp+=.24f*(n-lp);slow+=.031f*(lp-slow);
                    float Bell(float a,float hz,float k){
                        float q=t-a;
                        if(q<=0)return 0;
                        float b=6.283185f*q*(hz+pan*.61f);
                        return (Sin(b)+.29f*Sin(b*2.008f)+.12f*Sin(b*4.03f))*Exp(-q*k)*Min(1,q*105);
                    }
                    float v;
                    if(star){
                        float d=Max(0,t-.51f);
                        float grow=Exp(-Abs(t-.51f)*6);
                        v=grow*(.25f*Sin(6.283185f*(56*t+90*t*t))+1.75f*lp);
                        if(d>0){
                            osc+=6.283185f*(48.99f+113*Exp(-d*12)+.21f*Sin(t*2))/sr;
                            v+=(.7f*Sin(osc)+.32f*Sin(2*osc)+.84f*lp+2.1f*slow)*Exp(-3*d)*Min(1,d*140);
                            v+=Min(1,3*d)*(.11f*Sin(osc)+.065f*Sin(3*osc+.3f*pan)+.072f*Sin(osc*1.5f)+slow*(.75f+.36f*Sin(t*3+pan)));
                        }
                        v+=.24f*Bell(.65f,293.66f,1.23f)+.21f*Bell(.82f,440,1.24f)+.14f*Bell(1,739.99f,1.32f)
                           +.2f*Bell(2.68f,880,8)+.25f*Bell(2.93f,660,5)+.27f*Bell(9.26f,293.66f,4);
                        v+=.41f*(lp+Sin(t*(890-38*t))*.43f)*Exp(-Abs(t-9.58f)*6);
                    }
                    else{
                        float k=voice==3?1.52f:voice==1?1f:1.079f;
                        v=(Sin(6.283185f*k*(76*t+13*(1-Exp(-t*39))))*.84f+lp*.91f)*Exp(-t*14);
                        v+=Bell(.008f,voice==3?1038f:523*k,11)*.42f+Bell(.028f,784*k,12)*.17f;
                    }
                    data[j*channels+c]=v/(1+.81f*Abs(v))*Min(1,t*340)*Min(1,(length-t)*(star?3:40));
                }
            }
            var clip=AudioClip.Create("Solar Heart "+voice,count,channels,sr,false);clip.SetData(data,0);return clip;
        }
    }
    public sealed partial class Juice
    {
        readonly AudioClip[] helio20=new AudioClip[3];
        int fireIndex20;
        internal void InitHelio20(){for(int i=0;i<3;i++)helio20[i]=StarScore20.Sound(i+1);}
        internal void DisposeHelio20(){foreach(var clip in helio20)if(clip)Object.Destroy(clip);}
        void EmitSolar20(Vector3 at,bool spatial,bool impact){
            if(AudioListener.volume<.001f)return;
            var bus=weaponBuses[spatial?8+enemyVoice++%12:playerVoice++%8];
            bus.Stop();bus.clip=helio20[impact?2:fireIndex20++%2];
            bus.transform.position=at;bus.spatialBlend=spatial?1:impact?.35f:0;
            bus.pitch=1;bus.volume=(impact?.34f:.57f)*(spatial?.48f:1);bus.Play();
        }
    }
    public sealed partial class Showdown
    {
        AudioSource starBus20,anthem231;
        const float AnthemGain231=.50f;
        void InitSolar20(){
            fx.InitHelio20();
            starBus20=Art.Group(transform,"Starfall").gameObject.AddComponent<AudioSource>();
            starBus20.playOnAwake=false;starBus20.spatialBlend=0;starBus20.volume=.66f;starBus20.priority=24;
            starBus20.clip=StarScore20.Sound(0);
            anthem231=Art.Group(transform,"Starfall score").gameObject.AddComponent<AudioSource>();
            anthem231.playOnAwake=false;anthem231.loop=false;anthem231.spatialBlend=0;
            anthem231.priority=28;anthem231.dopplerLevel=0;
            anthem231.clip=Resources.Load<AudioClip>("StarfallMusic231");
            if(anthem231.clip)anthem231.clip.LoadAudioData();
        }
        void PlaySun20(float age)
        {
            ApplySummonMix();
            PlayTimedStem(starBus20,age);
            PlayTimedStem(anthem231,age);
        }
        void PauseSun20(bool paused){
            if(!starBus20)return;
            if(paused){starBus20.Pause();anthem231.Pause();}
            else if(starAge20>=0){starBus20.UnPause();anthem231.UnPause();}
        }
    }
}
