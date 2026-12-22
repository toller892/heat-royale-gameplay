using UnityEngine;

namespace HeatRoyale
{
    // Short, precomputed arcade sounds. Positional sources live on the stage, UI sounds follow the listener.
    public sealed partial class Juice
    {
        readonly AudioSource[] sounds=new AudioSource[32];
        readonly AudioClip[] clips=new AudioClip[22];
        int soundIndex;
        readonly Transform root;
        public readonly ShotFX trails;
        public readonly BurstFX blasts;
        readonly AudioSource shower;
        public void Quiet(){shower.volume=0;QuietWeapons();}
        public void Showers(float rain,bool inside,float dt)
        {
            if(rain>.03f&&!shower.isPlaying)shower.Play();
            shower.volume=Mathf.MoveTowards(shower.volume,rain*(inside?.067f:.245f),dt*.66f);
            if(shower.volume<.001f&&rain<.01f&&shower.isPlaying)shower.Stop();
        }
        public Juice(Transform parent,Camera camera)
        {
            root=Art.Group(parent,"Kopi FX");
            trails=new ShotFX(root,camera);
            blasts=new BurstFX(root,camera);
            for(int i=0;i<sounds.Length;i++)
            {
                AudioSource s=sounds[i]=Art.Group(root,"Stage audio").gameObject.AddComponent<AudioSource>();
                s.playOnAwake=false;s.minDistance=3;s.maxDistance=38;s.rolloffMode=AudioRolloffMode.Linear;s.dopplerLevel=0;
            }
            for(int i=0;i<clips.Length;i++)clips[i]=Synth(i);
            LoadFoley();InitWeaponAudio(camera.transform);
            shower=Art.Group(root,"Monsoon ambience").gameObject.AddComponent<AudioSource>();
            shower.loop=true;shower.playOnAwake=false;shower.volume=0;
            float[] samples=new float[44100*3];var noise=new System.Random(173);
            float low=0,slow=0;
            for(int n=0;n<samples.Length;n++){
                float white=(float)(noise.NextDouble()*2-1);
                low+=.28f*(white-low);slow+=.018f*(white-slow);
                samples[n]=.18f*white+.41f*low+.35f*slow;
            }
            shower.clip=AudioClip.Create("Soft rain",samples.Length,1,44100,false);
            shower.clip.SetData(samples,0);
        }
        static AudioClip Synth(int kind)
        {
            int n=(int)(44100*new[]{.30f,.225f,.087f,.49f,.30f,.105f,.80f,.25f,.35f,.129f,.41f,.53f,.68f,.124f,.195f,.26f,.24f,.133f,.32f,.19f,.44f,.52f}[kind]);
            float[] buffer=new float[n];
            float S(float phase) => Mathf.Sin(phase*6.283185f);
            var rng=new System.Random(kind+122);
            float lp=0;
            for(int i=0;i<n;i++)
            {
                float t=i/44100f,u=i/(float)n,fizz=(float)(rng.NextDouble()*2-1);
                lp+=.145f*(fizz-lp);
                float x=0;
                switch(kind)
                {
                    case 0:x=.6f*S((t<.095f?698:1046)*t)+.15f*S(2093*t);break;
                    case 1:x=(.45f*S(89*t+4.5f*(1-Mathf.Exp(-t*59)))+.62f*lp+.28f*fizz)*Mathf.Exp(-t*15);break;
                    case 2:x=S(1730*t)*.37f+.42f*fizz;break;
                    case 3:x=.45f*S(360*t+10*Mathf.Sin(t*17))+.13f*fizz;break;
                    case 4:x=lp*1.75f*Mathf.Sin(u*Mathf.PI);break;
                    case 5:x=lp*1.6f+S(94*t)*.28f;break;
                    case 6:x=lp*Mathf.Exp(-7*t)+S(1455*t)*.29f+.16f*S(2182*t)+.41f*S(72*t)*Mathf.Exp(-16*t);break;
                    case 7:x=S(66*t)*(.68f*Mathf.Exp(-36*t)+.36f*Mathf.Exp(-42*Mathf.Abs(t-.121f)));break;
                    case 8:x=.55f*S((u<.37f?568:846)*t);break;
                    case 10:x=lp*2.3f+.21f*S(t*129+u*43f);break;
                    case 11:x=.36f*S(t*458+8f*Mathf.Sin(t*25))+.23f*S(1190*t-218*u*u)+.12f*lp;break;
                    case 12:x=.69f*S(t*47f-4*u*u)+lp*1.85f+.36f*fizz*Mathf.Exp(-u*10);break;
                    case 13:x=.81f*fizz*Mathf.Exp(-t*94)+.4f*S(t*918)*Mathf.Exp(-t*57)+.28f*lp;break;
                    case 14:x=(lp*2.08f+.21f*S(321*t))*Mathf.Exp(-t*40)+(.56f*fizz+.4f*S(1104*t))*Mathf.Exp(-Mathf.Abs(t-.064f)*102);break;
                    case 15:x=lp*(1.2f+u)+.26f*S(91*t+u*9);break;
                    case 16:x=.52f*S(88*t-3*u*u)+lp*1.77f+.23f*fizz*Mathf.Exp(-t*51);break;
                    case 17:x=lp*2.4f+.43f*S(214*t)*Mathf.Exp(-t*24)+.38f*fizz*Mathf.Exp(-t*53);break;
                    case 18:x=.36f*S((t<.086f?784:t<.17f?988:1318)*t)+.7f*lp*Mathf.Exp(-t*47);break;
                    case 19:
                        // Quick glassy fifth, then a soft bell tail.
                        x=.44f*S(1320*t)+.28f*S(1980*t)+.34f*lp*Mathf.Exp(-82*t);
                        break;
                    case 20:
                        float fifth=Mathf.Max(0,t-.047f),octave=Mathf.Max(0,t-.092f);
                        x=.35f*S(523*t)*Mathf.Exp(-12*t)+.30f*S(784*fifth)+.45f*S(1046*octave)
                          +.42f*S(83*t+1.8f*(1-Mathf.Exp(-t*75)))*Mathf.Exp(-18*t);
                        break;
                    case 21: // Rising turbine followed by a short bright release.
                        x=.26f*S(t*155+520*t*t)+.25f*S(t*310+1040*t*t)
                         +.23f*S(86*t)*Mathf.Exp(-8*t)+.44f*lp*u;
                        break;
                    case 9:x=S(147*t)*Mathf.Exp(-21*t)*.55f+.85f*lp;break;
                }
                buffer[i]=Mathf.Clamp(x,-1,1)*Mathf.Min(1,i/75f)*(1-u)*(1-u);
            }
            var c=AudioClip.Create("Kopi "+kind,n,1,44100,false); c.SetData(buffer,0); return c;
        }
        // Distinct player-only sounds above the positional material contact.
        // The free Kenney impact set supplies the metallic tick and low punch.
        internal void Confirm(int cue,Vector3 at)
        {
            if(cue==1)Foley(10+(variant++&1),at,.19f,false,1.64f);
            if(cue==2)Foley(14+(variant++&1),at,.375f,false,.74f);
            Sound(cue==2?20:cue==1?19:2,at,false);
        }
        public void Sound(int k,Vector3 pos,bool spatial,float delay=0)
        {
            var a=sounds[soundIndex++%sounds.Length]; a.transform.position=pos;
            a.spatialBlend=spatial?1:0; a.clip=clips[k];
            a.volume=(k==5||k==9?.24f:k==1?.51f:.55f)*(spatial?.76f:1);
            a.pitch=k==0||k==7||k>=19?1:Random.Range(.94f,1.07f);
            if(delay>0)a.PlayDelayed(delay);else a.Play();
        }
        public void Clear()
        {
            Quiet();
            foreach(var s in sounds)s.Stop();
            trails.Clear();blasts.Clear();
        }
        public void Tick(float dt){trails.Tick(dt);blasts.Tick(dt);}
    }
}
