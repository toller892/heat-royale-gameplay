using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        readonly AudioClip[] islandVoices16=new AudioClip[5];
        readonly AudioSource[] chimes16=new AudioSource[2], haulers16=new AudioSource[2];
        AudioSource wind16,bird16,rapids16;
        int lastBell16,call16;
        float birdTime16;

        // Local synthesis keeps the mountain soundscape available offline.
        static AudioClip ForestClip16(int id,string name,float seconds){
            const int Hz=22050;
            var samples=new float[RoundToInt(Hz*seconds)];
            var random=new System.Random(7816+id);
            float lo=0,mid=0,bass=0,phase=0;
            for(int n=0;n<samples.Length;n++){
                float t=n/(float)Hz,s=2*PI*t,v;
                float air=(float)random.NextDouble()*2-1;
                mid+=.316f*(air-mid);lo+=.069f*(air-lo);bass+=.016f*(lo-bass);
                switch(id){
                    case 0:
                        v=(2.1f*lo-1.08f*bass+.15f*mid)*(.73f+.22f*Sin(s*.24f)+.05f*Sin(s*.89f));break;
                    case 1:
                        // Whistling dip, ascending answer, a shorter trill.
                        float u=t<.31f?t/.24f:t<.68f?(t-.31f)/.28f:(t-.68f)/.19f;
                        float f=t<.31f?1850-550*u:t<.68f?1480+840*u:2200+130*Sin(18*u);
                        phase+=2*PI*f/Hz;
                        v=Sin(PI*Clamp01(u))*(.56f*Sin(phase)+.11f*Sin(2*phase)+.032f*mid);break;
                    case 2:
                        v=(1.46f*lo+.57f*mid+.14f*air)*(.84f+.08f*Sin(s*.41f)+.06f*Sin(1.7f*s));break;
                    case 3:
                        v=.29f*Sin(74*s+.73f*Sin(3*s))+.17f*Sin(148*s)+.08f*Sin(401*s)+lo+mid*.35f*Exp(-18*Repeat(t,.21f));break;
                    default:
                        v=Bell16(t,1046.5f)+Bell16(t-.30f,783.99f);break;
                }
                samples[n]=Clamp(v,-.98f,.98f)*Clamp01(t*90)*Clamp01((seconds-t)*52);
            }
            var clip=AudioClip.Create(name,samples.Length,1,Hz,false);
            clip.SetData(samples,0);return clip;
        }
        static float Bell16(float t,float hz){
            if(t<0)return 0;
            float p=2*PI*hz*t;
            return Clamp01(t*350)*Exp(-4.8f*t)*(.56f*Sin(p)+.19f*Sin(p*2.015f)+.1f*Sin(p*3.57f)*Exp(-11*t));
        }
        void MakeIslandAudio16(Transform root){
            islandVoices16[0]=ForestClip16(0,"Sea breeze",7.61f);
            islandVoices16[1]=ForestClip16(1,"Canopy call",.94f);
            islandVoices16[2]=ForestClip16(2,"Cascades",4.32f);
            islandVoices16[3]=ForestClip16(3,"Traction",2.70f);
            islandVoices16[4]=ForestClip16(4,"Two-note arrival",1.58f);
            AudioSource Make(Transform p,int id,Vector3 where,float volume,float radius,bool loop){
                var clip=islandVoices16[id];
                var a=Art.Group(p,clip.name,where).gameObject.AddComponent<AudioSource>();
                a.playOnAwake=false;a.clip=clip;a.volume=volume;a.loop=loop;a.spatialBlend=id==0?0:.98f;
                a.rolloffMode=AudioRolloffMode.Linear;a.minDistance=4;a.maxDistance=radius;a.dopplerLevel=0;
                a.priority=id==4?70:176;return a;
            }
            wind16=Make(root,0,Vector3.zero,.15f,80,true);
            bird16=Make(root,1,Vector3.zero,.11f,46,false);
            rapids16=Make(root,2,RV(0,2,33),.30f,39,true);
            for(int i=0;i<2;i++){
                chimes16[i]=Make(cabins16[i],4,Vector3.up*2,.55f,32,false);
                haulers16[i]=Make(cabins16[i],3,Vector3.up*3,.16f,24,true);
            }
        }
        void AudioIsland16(float dt){
            if(!wind16||checking||!wind16.gameObject.activeInHierarchy)return;
            if(!wind16.isPlaying){
                wind16.Play();rapids16.Play();birdTime16=1.12f;
                foreach(var a in haulers16)a.Play();
            }
            var eye=world.transform.position;
            wind16.volume=.078f+.068f*InverseLerp(0,17,eye.y);
            float acceleration=Clamp01((Repeat(clock,Leg16)-Wait16)/(Leg16-Wait16));
            float speed=4*acceleration*(1-acceleration);
            foreach(var a in haulers16){a.pitch=.62f+.52f*speed;a.volume=.027f+.134f*speed;}
            birdTime16-=dt;
            if(birdTime16<=0){
                call16++;
                var angle=call16*2.4f;
                bird16.transform.position=eye+RV(Cos(angle)*17,5,Sin(angle)*17);
                bird16.pitch=.93f+Sin(angle*.8f)*.21f;
                bird16.Play();birdTime16=7.65f+3.1f*Cos(angle);
            }
        }
        void StopIsland16(){
            if(!wind16)return;
            wind16.Stop();bird16.Stop();rapids16.Stop();
            foreach(var a in haulers16)if(a)a.Stop();
            foreach(var a in chimes16)if(a)a.Stop();
        }
        void DisposeCable16(){
            StopIsland16();
            foreach(var clip in islandVoices16)if(clip)Destroy(clip);
            if(signInk16)Destroy(signInk16);
        }
    }
}
