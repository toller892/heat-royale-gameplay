using UnityEngine;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    internal static class Lyre21
    {
        static float Chord(float d,float h){
            if(d<=0||d>2.6f)return 0;
            float w=6.2831853f*h*d;
            return Min(1,d*146)*(Sin(w)+.39f*Sin(w*2.003f)+.21f*Sin(w*3.02f)*Exp(-2*d))*Exp(-2.7f*d);
        }
        internal static AudioClip Create(int voice)
        {
            const int hz=22050;
            bool spell=voice==0;
            int channels=spell?2:1,n=(int)((spell?26.15f:.58f)*hz);
            var pcm=new float[n*channels];
            var rng=new System.Random(421+voice);
            float[] scale={146.83f,220,293.66f,349.23f,440,587.33f,880};
            for(int ch=0;ch<channels;ch++){
                float mid=0,low=0,pan=ch==0?-1:1;
                for(int i=0;i<n;i++){
                    float t=i/(float)hz;
                    float noise=2*(float)rng.NextDouble()-1;
                    mid+=.26f*(noise-mid);low+=.045f*(mid-low);
                    float v=0;
                    if(spell){
                        int k=Min(4,(int)(t/4));
                        float u=t-4*k,d=u-3.8f;
                        if(u<3.8f&&k>0)d+=4;
                        float release=Exp(-Abs(2.39f-u)*7.4f);
                        float choir=SmoothStep(0,1,t/.6f)*(1-SmoothStep(0,1,(t-18.5f)/2.2f));
                        float pitch=6.2831853f*(73.42f+.17f*pan)*t+.2f*Sin(t*3);
                        v+=choir*(.103f*Sin(pitch)+.061f*Sin(pitch*2)+.063f*Sin(pitch*3)+.04f*Sin(4.005f*pitch)+.031f*Sin(5.993f*pitch));
                        for(int j=0;j<6;j++)v+=.116f*Chord(u-.12f-.16f*j,scale[(k+j)%7]+pan*.73f);
                        v+=.175f*Chord(u-2.04f,587+pan)+.219f*Chord(u-2.4f,880+pan);
                        v+=release*(1.11f*mid+1.56f*low+.42f*Sin(6.28f*(51*u+7*Sin(7*u))));
                        v+=Exp(-Abs(u-3.8f)*1.68f)*(mid*1.08f+.21f*Sin(6.28f*u*(358-39*u)));
                        if(d>=0){
                            float boom=6.28f*(45*d+5.4f*(1-Exp(-28*d)));
                            v+=(.83f*Sin(boom)+.39f*Sin(2.01f*boom)+mid*1.74f)*Exp(-3.67f*d)*Min(1,d*180);
                            v+=1.37f*low*Exp(-1.49f*d);
                        }
                        if(t>3.8f)v+=(.49f*low+.16f*mid+(noise>.98f?.29f:0))*Min(1,t-3.8f)*(1-SmoothStep(0,1,(t-24.8f)/1.35f));
                        if(t>20)v+=.19f*Chord(t-20,220+pan)+.14f*Chord(t-20.22f,440+pan);
                    }else{
                        float f=voice==1?293.66f:440;
                        v=(.88f*Sin(6.28f*(104*t+6*(1-Exp(-t*66))))+mid*.73f)*Exp(-t*18);
                        v+=Chord(t,f)*.55f*Exp(-7*t)+.23f*Chord(t-.03f,2.99f*f)*Exp(-6*t);
                    }
                    pcm[i*channels+ch]=v/(1+.84f*Abs(v))*Min(1,t*440)*Min(1,(n-i)*.002f);
                }
            }
            var clip=AudioClip.Create("Oracle • "+voice,n,channels,hz,false);clip.SetData(pcm,0);return clip;
        }
    }
    public sealed partial class Juice
    {
        AudioClip spearShot21,spearImpact21;
        internal void InitOracle21(){spearShot21=Lyre21.Create(1);spearImpact21=Lyre21.Create(2);}
        internal void DisposeOracle21(){if(spearShot21)Object.Destroy(spearShot21);if(spearImpact21)Object.Destroy(spearImpact21);}
        void EmitOracle21(Vector3 at,bool spatial,bool impact){
            if(AudioListener.volume<.001f)return;
            var bus=weaponBuses[spatial?8+enemyVoice++%12:playerVoice++%8];
            bus.Stop();bus.clip=impact?spearImpact21:spearShot21;bus.transform.position=at;
            bus.spatialBlend=spatial?1:impact?.4f:0;bus.pitch=1;bus.volume=(impact?.39f:.65f)*(spatial?.47f:1);bus.Play();
        }
    }
    public sealed partial class Showdown
    {
        AudioSource oracleBus21,oracleTheme21;
        float oracleLead21;
        void InitApollo21(){
            fx.InitOracle21();
            oracleBus21=Art.Group(transform,"Phoebus").gameObject.AddComponent<AudioSource>();
            oracleBus21.playOnAwake=false;oracleBus21.spatialBlend=0;oracleBus21.volume=.74f;oracleBus21.priority=23;
            oracleBus21.clip=Lyre21.Create(0);
            oracleTheme21=Art.Group(transform,"Apollo entrance").gameObject.AddComponent<AudioSource>();
            oracleTheme21.playOnAwake=false;oracleTheme21.loop=false;
            oracleTheme21.spatialBlend=0;oracleTheme21.dopplerLevel=0;oracleTheme21.priority=27;
            oracleTheme21.clip=Resources.Load<AudioClip>("ApolloEntrance");
            if(oracleTheme21.clip)oracleTheme21.clip.LoadAudioData();
        }
        void PlayOracle21(float age){
            PlayTimedStem(oracleBus21,age);
            PlayTimedStem(oracleTheme21,age);
            UpdateOracleMix21();
            ApplySummonMix();
        }
        void UpdateOracleMix21(){
            // The source's first downbeat lands at 0.90 s as Apollo finishes
            // emerging. Let the original effects fill the lead-in and tail.
            float lead=0;
            if(oracleTheme21 && oracleTheme21.isPlaying){
                float t=Max(oracleAge21,oracleTheme21.time);
                float end=oracleTheme21.clip.length;
                if(oracleAge21>=end)oracleTheme21.Stop();
                else lead=SmoothStep(0,1,(t-.28f)/.59f)*SmoothStep(0,1,(end-t)/.57f);
            }
            if(lead==oracleLead21)return;
            oracleLead21=lead;
            ApplySummonMix();
        }
        void StopOracle21(){
            if(oracleBus21)oracleBus21.Stop();
            if(oracleTheme21)oracleTheme21.Stop();
            UpdateOracleMix21();
        }
        void PauseApollo21(bool paused){
            if(!oracleBus21)return;
            if(paused){oracleBus21.Pause();oracleTheme21.Pause();}
            else if(oracleAge21>=0){oracleBus21.UnPause();oracleTheme21.UnPause();}
        }
    }
}
