using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // A dedicated voice keeps the ability audible through a burst of gunfire.
        // Bake the five cues once, without touching gameplay's random sequence.
        AudioSource skillBus12;
        readonly AudioClip[] skillClips12=new AudioClip[5];

        void InitSkillSound12()
        {
            if(skillBus12)return;
            skillBus12=Art.Group(transform,"Mythic abilities").gameObject.AddComponent<AudioSource>();
            skillBus12.playOnAwake=false;
            skillBus12.dopplerLevel=0;
            skillBus12.rolloffMode=AudioRolloffMode.Linear;
            skillBus12.minDistance=5;
            skillBus12.maxDistance=48;
            skillBus12.priority=29;
            for(int i=0;i<skillClips12.Length;i++)
                skillClips12[i]=new AbilityScore12().Render(85+i);
        }

        readonly AudioSource[] remoteSkills23=new AudioSource[4];
        void SkillSound12(int id,Vector3 at,Actor owner)
        {
            if(!skillBus12||id<85||id>89||AudioListener.volume<.001f)return;
            if(owner!=hero){
                var voice=remoteSkills23[owner.id];
                if(!voice){
                    voice=remoteSkills23[owner.id]=Art.Group(transform,"LAN ability "+owner.id).gameObject.AddComponent<AudioSource>();
                    voice.playOnAwake=false;voice.spatialBlend=1;voice.dopplerLevel=0;
                    voice.rolloffMode=AudioRolloffMode.Linear;
                    voice.minDistance=4;voice.maxDistance=48;voice.priority=36;
                }
                voice.transform.position=at;
                voice.PlayOneShot(skillClips12[id-85],.42f);return;
            }
            skillBus12.Stop();
            skillBus12.transform.position=at;
            skillBus12.spatialBlend=id==88||id==89?0:.31f;
            skillBus12.volume=id==86||id==89?.46f:.56f;
            skillBus12.clip=skillClips12[id-85];
            skillBus12.Play();
        }

        void PauseSkillSound12(bool paused)
        {
            if(!skillBus12)return;
            PauseSun20(paused);PauseApollo21(paused);
            if(paused)skillBus12.Pause();else skillBus12.UnPause();
        }
        void StopSkillSound12()
        {
            if(!skillBus12)return;
            skillBus12.Stop();
            skillBus12.clip=null;
            foreach(var voice in remoteSkills23)if(voice)voice.Stop();
        }
        void DisposeSkillSound12()
        {
            StopSkillSound12();
            if(skillBus12)Destroy(skillBus12.gameObject);
            foreach(var voice in remoteSkills23)if(voice)Destroy(voice.gameObject);
            for(int i=0;i<skillClips12.Length;i++)
            {
                if(skillClips12[i])Destroy(skillClips12[i]);
                skillClips12[i]=null;
            }
        }

        sealed class AbilityScore12
        {
            const int Rate=24000;
            const float Tau=2*PI;
            float[] track;
            System.Random rng;
            enum Layer { Drum, Spark, Flame, Crystal, Sea, Call, Quill, Veil }

            void Add(Layer voice,float at,float length,float hz,float level)
            {
                int start=RoundToInt(at*Rate),n=Min(track.Length-start,RoundToInt(length*Rate));
                float low=0,mid=0;
                for(int i=0;i<n;i++)
                {
                    float t=i/(float)Rate,x=i/(float)n,s=Tau*t,p=s*hz;
                    float hiss=(float)rng.NextDouble()*2-1;
                    mid+=.26f*(hiss-mid); low+=.057f*(mid-low);
                    float edge=hiss-mid;
                    float y=voice switch {
                        Layer.Drum=>Exp(-5.8f*x)*(Sin(p-3.4f*Exp(-45*t))+.45f*Sin(1.62f*p)
                            +.23f*Sin(2.57f*p)+1.7f*low)+1.2f*mid*Exp(-85*t),
                        Layer.Spark=>(.71f*edge+1.8f*mid+.24f*Sin(p+3*Sin(.26f*p)))*Exp(-7*x),
                        Layer.Flame=>Sin(PI*x)*(.8f+.18f*Sin(23*s)+.13f*Sin(37*s))*
                            (3.1f*low+.67f*mid+.09f*edge+.51f*Sin(p*(1.6f-.49f*x)+2.4f*low)
                            +.32f*Sin(p*(2.35f-.72f*x)+.77f*Sin(18*s))),
                        Layer.Crystal=>Exp(-4.2f*x)*(Sin(p)+.32f*Sin(2.013f*p)+.17f*Sin(3.72f*p)
                            +1.1f*edge*Exp(-99*t)),
                        Layer.Sea=>Clamp01(t*19)*Exp(-3.7f*x)*(.81f+.17f*Cos(s*9)+.13f*Cos(s*14))
                            *(2.3f*low+.97f*mid+(.08f+.17f*x)*edge),
                        Layer.Call=>Sin(PI*x)*(Sin(p*(.71f+.94f*x-.48f*x*x)+.52f*Sin(s*5))
                            +.38f*Sin(p*(1.42f+1.88f*x-.96f*x*x))+.18f*low),
                        Layer.Quill=>Exp(-4.3f*x)*(.34f*edge+.74f*mid+Sin(p)+
                            .39f*Sin(p*2.001f)*Exp(-5*x)+.21f*Sin(p*3.004f)),
                        _=>Sin(PI*x)*(.47f+.23f*Sin(2*s))*(Sin(p)+.52f*Sin(p*1.501f)+
                            .34f*Sin(p*2.009f)+.11f*mid)
                    };
                    track[start+i]+=level*y*Clamp01(t*650)*Clamp01((n-i-1)/420f);
                }
            }

            internal AudioClip Render(int id)
            {
                rng=new System.Random(417+id);
                float duration=id switch {85=>1.06f,86=>3.6f,87=>1.61f,88=>1.22f,_=>3f};
                track=new float[RoundToInt(duration*Rate)];
                switch(id)
                {
                    case 85: // Ember ignition, descending growl, impact at the end of the rush.
                        Add(Layer.Spark,0,.16f,720,.57f);
                        Add(Layer.Drum,0,.41f,118,.66f);
                        Add(Layer.Flame,.018f,.66f,112,1);
                        Add(Layer.Drum,.61f,.45f,72,1.17f);
                        Add(Layer.Spark,.63f,.28f,430,.72f);
                        break;
                    case 86: // Ice fractures spread outward. Sparse flecks keep the sustain quiet.
                        Add(Layer.Spark,0,.22f,1110,.85f);
                        Add(Layer.Sea,0,.66f,0,.65f);
                        Add(Layer.Veil,.1f,3.33f,440,.123f);
                        float[] frost={587,880,1175,1319,1760};
                        for(int i=0;i<5;i++)Add(Layer.Crystal,.046f*i,.95f,frost[i],.52f-.048f*i);
                        for(int i=0;i<10;i++)Add(Layer.Crystal,.46f+i*.29f,.48f,frost[rng.Next(5)],.12f);
                        Add(Layer.Spark,3.39f,.19f,910,.28f);
                        break;
                    case 87: // Keep all three strikes sample-locked, including the low last roll.
                        for(int i=0;i<3;i++)
                        {
                            float hit=.38f*i;
                            Add(Layer.Drum,hit,i==2?.84f:.49f,i==0?97:i==1?112:73,.94f+.14f*i);
                            Add(Layer.Spark,hit,.19f,694+i*246,.86f);
                            Add(Layer.Spark,hit+.047f,.13f,1336,.31f);
                            Add(Layer.Sea,hit+.043f,.63f,0,.57f);
                        }
                        break;
                    case 88:
                        Add(Layer.Drum,0,.47f,89,.72f);
                        Add(Layer.Sea,0,1.15f,0,1.23f);
                        Add(Layer.Call,.024f,.89f,226,.71f);
                        Add(Layer.Call,.088f,.95f,113,.39f);
                        for(int i=0;i<9;i++)Add(Layer.Call,.25f+.076f*i,.066f,520+rng.Next(670),.18f);
                        break;
                    case 89: // Sequential feather snaps and a closing pair as protection ends.
                        float[] notes={294,370,440,554,659,740,881};
                        for(int i=0;i<notes.Length;i++)
                            Add(Layer.Quill,.038f*i,.57f,notes[i],.72f-.046f*i);
                        Add(Layer.Veil,.06f,2.86f,220,.27f);
                        Add(Layer.Crystal,.256f,1.5f,880,.27f);
                        Add(Layer.Quill,2.73f,.24f,554,.41f);
                        Add(Layer.Quill,2.81f,.19f,370,.47f);
                        break;
                }
                float peak=.001f;
                for(int i=0;i<track.Length;i++)
                {
                    float y=track[i];
                    if(i>1060)y+=.14f*track[i-1060];
                    if(i>2062)y+=.079f*track[i-2062];
                    y*=Clamp01((track.Length-i-1)/720f);
                    track[i]=y/(1+.41f*Abs(y));
                    peak=Max(peak,Abs(track[i]));
                }
                for(int i=0;i<track.Length;i++)track[i]*=.87f/peak;
                var clip=AudioClip.Create("Mythic cast "+id,track.Length,1,Rate,false);
                clip.SetData(track,0);
                return clip;
            }
        }
    }
}
