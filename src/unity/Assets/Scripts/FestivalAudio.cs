using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Juice
    {
        // A separate stereo bus leaves all positional voices available to the
        // fight. There is no music clock or synthesis work in Update.
        AudioSource festival;
        readonly AudioClip[] stingers=new AudioClip[8];

        internal void InitFestivalAudio()
        {
            if(festival)return;
            festival=Art.Group(root,"Festival stingers").gameObject.AddComponent<AudioSource>();
            festival.playOnAwake=false;
            festival.spatialBlend=0;
            festival.dopplerLevel=0;
            festival.priority=32;
            for(int i=0;i<5;i++)stingers[i]=new FestivalScore(i).Render(i);
            stingers[5]=BootChimes.Create(0);
            stingers[6]=BootChimes.Create(1);
            stingers[7]=BootChimes.Create(2);
        }
        internal void PlayFestival(int cue)
        {
            if(!festival||cue<0||cue>=stingers.Length)return;
            festival.Stop();
            festival.clip=stingers[cue];
            festival.Play();
        }
        internal void StopFestival()
        {
            if(festival)festival.Stop();
        }
        internal void PauseFestival(bool pause)
        {
            if(!festival)return;
            if(pause)festival.Pause();else festival.UnPause();
        }
        internal void DisposeFestivalAudio()
        {
            StopFestival();
            if(festival)
            {
                festival.clip=null;
                Object.Destroy(festival.gameObject);
                festival=null;
            }
            for(int i=0;i<stingers.Length;i++)
            {
                if(stingers[i])Object.Destroy(stingers[i]);
                stingers[i]=null;
            }
        }

        // Original D-major street call and its D-minor answer. All instruments
        // are baked once from deterministic oscillators and filtered noise.
        sealed class FestivalScore
        {
            const int Rate=44100;
            const float Tau=6.2831853f;
            readonly float[] pcm;
            readonly System.Random random;
            int Frames=>pcm.Length/2;
            internal FestivalScore(int cue)
            {
                random=new System.Random(8817+cue);
                pcm=new float[2*Mathf.RoundToInt(Rate*new[]{1.25f,2.60f,1.90f,.8f,3.80f}[cue])];
            }
            float Noise()=>2*(float)random.NextDouble()-1;
            void Add(int i,float volume,float pan)
            {
                pcm[i*2]+=volume*(1-.59f*pan);
                pcm[i*2+1]+=volume*(1+.59f*pan);
            }

            enum Voice { Horn, Bell, Bass }
            void Note(float at,int key,float duration,float gain,float pan,Voice voice=Voice.Horn)
            {
                float hz=440*Mathf.Pow(2,(key-69)/12f);
                int start=(int)(at*Rate),n=Mathf.Min(Frames-start,(int)(duration*Rate));
                for(int j=0;j<n;j++)
                {
                    float t=j/(float)Rate,u=t/duration;
                    float cycles=hz*t,sample;
                    if(voice==Voice.Bell)
                    {
                        // Tuned wooden bar with an inharmonic attack.
                        sample=(Mathf.Sin(Tau*cycles)+.31f*Mathf.Sin(Tau*cycles*2.76f)*Mathf.Exp(-21*t)
                            +.15f*Mathf.Sin(Tau*cycles*4.13f)*Mathf.Exp(-36*t))*Mathf.Exp(-4.7f*u);
                    }
                    else if(voice==Voice.Bass)
                    {
                        float p=Tau*(cycles+1.21f*(1-Mathf.Exp(-46*t)));
                        sample=(Mathf.Sin(p)+.38f*Mathf.Sin(2*p)+.19f*Mathf.Sin(3*p))*Mathf.Exp(-3.7f*u);
                    }
                    else
                    {
                        float lift=1-Mathf.Exp(-55*t);
                        // Slight scoop into the note, brighter during the attack.
                        float p=Tau*(cycles-.00053f*hz*lift+.027f*Mathf.Sin(t*34)*u);
                        float s=Mathf.Sin(p),c=Mathf.Cos(p);
                        float bright=.33f+.67f*Mathf.Exp(-6*t);
                        sample=(s+bright*(1.12f*s*c+.41f*s*(3-4*s*s)+.65f*s*c*(1-2*s*s)))
                            *lift*(1-.39f*u)*Mathf.SmoothStep(0,1,(1-u)/.32f);
                    }
                    float edge=Mathf.Clamp01(t*420)*Mathf.Clamp01((n-j)/(Rate*.012f));
                    Add(start+j,sample*edge*gain,pan);
                }
            }

            // Layer a moving air rush, hand claps and a wide crowd swell.
            // Two filters form a pass band. The applause is entirely nonverbal.
            void Air(float at,float duration,float gain,float from,float to,float rise,float low,float high)
            {
                int start=(int)(at*Rate),n=Mathf.Min(Frames-start,(int)(duration*Rate));
                float a=0,b=0;
                for(int j=0;j<n;j++)
                {
                    float u=j/(float)n;
                    float env=u<rise?u/rise:(1-u)/(1-rise);
                    a+=high*(Noise()-a);b+=low*(a-b);
                    Add(start+j,(a-b)*gain*env*env,from+(to-from)*u);
                }
            }
            void Beat(float at,int key,float volume)
            {
                Note(at,key,.44f,volume,0,Voice.Bass);
                Air(at,.13f,volume*.43f,-.06f,.06f,.04f,.14f,.69f);
            }
            void Chime(float t,int key,float pan,float gain=.19f)
                =>Note(t,key,.48f,gain,pan,Voice.Bell);

            // Soft pan mallet with two upper modes. Rotate the three oscillators
            // recursively so this longer cue needs no trig in the sample loop.
            void Mallet(float at,int key,float gain,float pan,float duration=.56f)
            {
                int start=(int)(Rate*at),n=Mathf.Min(Frames-start,(int)(duration*Rate));
                float hz=440*Mathf.Pow(2,(key-69)/12f);
                void Mode(float ratio,float level,float fall)
                {
                    float a=Tau*hz*ratio/Rate,k=2*Mathf.Cos(a);
                    float y=0,prev=-Mathf.Sin(a),decay=Mathf.Exp(-fall/n);
                    float amp=level*gain;
                    for(int j=0;j<n;j++)
                    {
                        float next=y*k-prev;prev=y;y=next;
                        Add(start+j,y*amp*Mathf.Min(1,j*.006f)*Mathf.Min(1,(n-j)*.0015f),pan);
                        amp*=decay;
                    }
                }
                Mode(1,1,4.5f);Mode(2.006f,.37f,9);Mode(3.087f,.15f,23);
            }

            void Flyover()
            {
                // Eight beats. Let the incoming street call resolve A7 to D.
                const float beat=.475f;
                int[] roots={38,43,35,33};
                int[] thirds={66,71,62,61},fifths={69,74,66,64};
                for(int bar=0;bar<4;bar++)
                {
                    float t=bar*beat*2;
                    Note(t,roots[bar],.65f,.224f,0,Voice.Bass);
                    Note(t+beat*1.52f,roots[bar]+7,.216f,.127f,0,Voice.Bass);
                    Mallet(t+.018f,thirds[bar],.080f,-.63f,.83f);
                    Mallet(t+.038f,fifths[bar],.068f,.58f,.76f);
                    // Brushed offbeat and a quiet wooden answer.
                    Air(t+.24f,.089f,.111f,-.67f,-.51f,.07f,.41f,.9f);
                    Air(t+.483f,.094f,.094f,.22f,.56f,.04f,.11f,.57f);
                    Air(t+.705f,.106f,.143f,.72f,.51f,.11f,.42f,.92f);
                }
                Mallet(.066f,78,.19f,-.18f);Mallet(.353f,81,.161f,.36f);
                Mallet(.717f,76,.136f,-.34f);Mallet(.978f,74,.169f,.08f);
                Mallet(1.438f,71,.16f,-.38f);Mallet(1.666f,74,.163f,.32f);
                Mallet(1.914f,78,.174f,-.23f);Mallet(2.272f,81,.165f,.26f);
                Mallet(2.632f,83,.142f,.54f);Mallet(2.852f,79,.15f,-.34f);
                Mallet(3.10f,76,.128f,.28f);Mallet(3.34f,73,.164f,-.08f,.39f);
                // Distant breeze, then a wide stereo rush peaking on descent.
                Air(.02f,1.94f,.20f,-.78f,.17f,.56f,.01f,.082f);
                Air(1.29f,2.43f,.66f,.94f,-.84f,.74f,.012f,.103f);
                Air(1.75f,2.02f,.54f,-.94f,.87f,.73f,.018f,.137f);
                Air(2.78f,.98f,.215f,.65f,-.69f,.62f,.16f,.51f);
            }

            void Victory()
            {
                for(int i=0;i<6;i++)
                {
                    float pan=i%2==0?-.86f:.86f;
                    Air(.11f+i*.21f,1.38f,.123f,pan,pan*.85f,.25f,.057f,.19f);
                }
                for(int i=0;i<72;i++)
                {
                    float t=.25f+1.98f*(Noise()+1)*.5f,pan=Noise();
                    Air(t,.047f,.078f,pan,pan,.042f,.19f,.78f);
                }
                Beat(0,38,.55f); Beat(.42f,45,.37f); Beat(.84f,38,.64f);
                Air(.54f,.43f,.43f,-.88f,.74f,.74f,.05f,.53f);
                Air(.84f,1.15f,.23f,.5f,-.54f,.022f,.35f,.82f);
                Note(0,69,.22f,.24f,-.34f); Note(.21f,74,.19f,.25f,.22f);
                Note(.42f,78,.24f,.28f,-.23f); Note(.69f,76,.14f,.17f,.23f);
                Note(.84f,62,1.18f,.175f,-.48f); Note(.856f,69,1.12f,.14f,.59f);
                Note(.868f,78,1.09f,.145f,-.36f); Note(.84f,81,.93f,.199f,.22f);
                Chime(.84f,86,.22f);
                Chime(1.34f,78,-.76f);Chime(1.444f,81,-.21f);Chime(1.548f,86,.47f);
                Chime(1.758f,90,.81f,.113f);
            }
            internal AudioClip Render(int cue)
            {
                switch(cue)
                {
                    case 0:
                        Air(0,.35f,.64f,-.8f,.83f,.69f,.06f,.36f);
                        Beat(0,38,.43f); Chime(.025f,74,-.46f);Chime(.138f,78,.32f);
                        Beat(.25f,45,.47f); Note(.25f,69,.39f,.233f,-.25f);
                        Note(.257f,74,.4f,.19f,.36f);Chime(.25f,81,.2f);
                        Chime(.52f,86,.52f,.115f);
                        break;
                    case 1: Victory();break;
                    case 2:
                        Air(0,.68f,.47f,.55f,-.48f,.035f,.034f,.21f);
                        Beat(0,41,.61f); Note(.014f,69,.39f,.18f,.36f);
                        Chime(.018f,81,.62f,.14f); Note(.30f,65,.42f,.2f,-.27f);
                        Chime(.316f,77,-.65f,.11f);
                        Beat(.635f,38,.52f); Note(.635f,62,.79f,.164f,.44f);
                        Note(.648f,57,.82f,.14f,-.5f); Chime(.658f,74,-.24f,.15f);
                        break;
                    case 4: Flyover();break;
                    default:
                        Air(0,.33f,.49f,-.8f,.68f,.54f,.03f,.35f);
                        Chime(.02f,74,-.54f); Chime(.106f,81,.27f);
                        Note(.204f,50,.43f,.235f,0,Voice.Bass);Chime(.204f,86,.53f);
                        break;
                }
                // Short stereo reflections, then a soft limiter with space for
                // overlapping game sounds. The last 90 ms always reach zero.
                float headroom=cue==1?.67f:cue==2?.59f:cue==0?.48f:cue==4?.46f:.33f;
                for(int i=0;i<pcm.Length;i++)
                {
                    int echo=i-2*(i%2==0?2713:3527);
                    if(echo>=0)pcm[i]+=.21f*pcm[echo^1];
                    if(i>=11330)pcm[i]+=.13f*pcm[i-11330];
                }
                for(int i=0;i<pcm.Length;i++)
                {
                    float x=pcm[i]*1.55f;
                    pcm[i]=headroom*x/Mathf.Sqrt(1+x*x)*Mathf.Clamp01((pcm.Length-i-1)/(Rate*.18f));
                }
                var clip=AudioClip.Create("Kopi 88 / "+new[]{"Street call","Gold","Cool down","Lobby","Twin Towers"}[cue],Frames,2,Rate,false);
                clip.SetData(pcm,0);
                return clip;
            }
        }
    }
}
