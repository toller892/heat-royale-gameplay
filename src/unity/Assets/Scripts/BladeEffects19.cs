using UnityEngine;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        // Sample the slash once in world coordinates. Its wake is independent
        // of sprint, camera motion and swapping weapons after contact.
        sealed class Cut
        {
            internal Vector3 center,forward;
            internal readonly float[] radius=new float[65];
            internal int step;
            internal float birth,span;
            internal Vector3 Ray(float t)
            {
                float yaw=step==3?360*t:step==2?27-54*t:(step==0?1:-1)*(t-.5f)*120;
                var aim=Quaternion.Euler(0,yaw,0)*forward;
                float tilt=step==3?.051f*Sin(4*PI*t):step==2?.44f-.84f*t:(.5f-t)*.23f;
                return (aim+Vector3.up*tilt).normalized;
            }
        }
        readonly Cut[] cuts=new Cut[18];
        int cutHead;
        void ResetCuts19(){foreach(var c in cuts)if(c!=null)c.span=0;}
        internal void Cut19(Vector3 at,Vector3 direction,int step,float radius)
        {
            var c=cuts[cutHead++%cuts.Length]??=new Cut();
            c.center=at;c.forward=direction;c.step=step;
            c.span=step==3?.66f:step==2?.32f:.235f;c.birth=combatClock;
            for(int j=0;j<=64;j++){
                Vector3 ray=c.Ray(j/64f);
                c.radius[j]=Physics.Raycast(at,ray,out var h,radius,1|(1<<11),QueryTriggerInteraction.Ignore)?
                    Max(0,h.distance-.045f):radius;
            }
        }
        void RenderCuts19()
        {
            foreach(var c in cuts){
                if(c==null||c.span<=0)continue;
                float u=Clamp01((combatClock-c.birth)/c.span);
                if(u>=1){c.span=0;continue;}
                bool full=c.step==3;
                float a=1-SmoothStep(0,1,InverseLerp(.1f,1,u));
                float scale=full?1-.77f*Pow(1-u,4):.57f+.37f*SmoothStep(0,1,u);
                Color sea=new Color(.02f,.76f,1),foam=new Color(.67f,1,.96f),amber=new Color(1,.77f,.18f);
                Vector3 last=default,inner=default;
                for(int j=0;j<=64;j++){
                    float t=j/64f,w=full?.69f+.22f*Sin(31.416f*t+9*u):Sin(PI*t);
                    Vector3 axis=c.Ray(t);
                    var p=c.center+axis*(c.radius[j]*scale);
                    var q=c.center+axis*(c.radius[j]*Max(.02f,scale-w*.19f));
                    if(j>0&&positions.Count<62300){
                        float fade=a*w;
                        if(!full)fade*=1-SmoothStep(0,1,InverseLerp(.34f+u*3,.55f+u*3,t));
                        if(fade>.01f&&Z(p)>.19f&&Z(last)>.19f){
                            Quad(last,p,inner,q,C(sea,.65f*fade),C(sea,.008f));
                            Stroke(last,p,4,3.2f,C(foam,.98f*fade));
                            Stroke(inner,q,2,2,C(amber,.89f*fade));
                            if(j%5==2)Stroke(p,p+Vector3.up*(.07f+.48f*u*w),3.5f,.5f,C(foam,fade));
                        }
                    }
                    last=p;inner=q;
                }
                if(full)RingTide19(c,u,a);
            }
        }
        void RingTide19(Cut c,float u,float alpha)
        {
            Vector3 prev=default;
            for(int k=0;k<=64;k++){
                float t=k/64f;
                var p=c.center+Vector3.down*(.89f-.2f*Sin(12*PI*t-u*16))+
                    c.Ray(t)*(c.radius[k]*(.5f+.46f*Sin(PI*u*.71f)));
                if(k!=0)Stroke(prev,p,4,4,new Color(.07f,.99f,.84f,alpha*.78f));
                prev=p;
            }
        }
    }

    public sealed partial class Showdown
    {
        readonly AudioClip[] steel19=new AudioClip[5];
        readonly AudioSource[] bladeVoices19=new AudioSource[8];
        int steelVoice;
        // Build a swish from moving band-pass noise and the inharmonic partials
        // of a metal edge. The spin gets a long, descending wave of its own.
        AudioClip Forge19(int mode)
        {
            const int hz=32000;
            float len=mode==3?1.12f:mode==4?.38f:mode==2?.55f:.38f;
            var data=new float[RoundToInt(hz*len)];
            var rng=new System.Random(785+mode);
            float low=0,upper=0,start=mode==4?.002f:mode==2?.206f:mode==3?.23f:.136f;
            float note=mode==3?587:mode==4?1230:mode==2?392:mode==1?784:659;
            for(int i=0;i<data.Length;i++){
                float t=i/(float)hz,d=t-start;
                float k=Clamp01(t/len);
                float noise=(float)(2*rng.NextDouble()-1);
                low+=(noise-low)*.045f;upper+=(noise-upper)*Lerp(.8f,.06f,k);
                float wind=Exp(-Pow(d/(mode==3?.19f:.071f),2));
                float x=wind*((upper-low)*.61f+low*.99f);
                if(d>=0){
                    float p=2*PI*note*d;
                    float sustain=Exp(-d*(mode==3?4:13));
                    x+=sustain*((.14f*Sin(p)+.074f*Sin(2.71f*p)+.044f*Sin(4.13f*p))*Min(1,780*d));
                    if(mode>=2)x+=Exp(-d*21)*(.36f*Sin(690*d+2.6f*Sin(83*d))+noise*.2f);
                    if(mode==3)x+=.72f*sustain*(low+Sin(.50f*p)*.19f);
                }
                data[i]=Clamp(x*1.45f,-.98f,.98f)*Min(1,t*540)*Min(1,(len-t)*32);
            }
            var clip=AudioClip.Create("Rift Keris "+mode,data.Length,1,hz,false);
            clip.SetData(data,0);return clip;
        }
        void BladeSound19(Actor a,int mode,Vector3 at)
        {
            int slot=steelVoice++%8;
            var src=bladeVoices19[slot];
            if(!src){
                src=bladeVoices19[slot]=Art.Group(transform,"Keris voice").gameObject.AddComponent<AudioSource>();
                src.playOnAwake=false;src.dopplerLevel=0;src.minDistance=4;src.maxDistance=27;
                src.rolloffMode=AudioRolloffMode.Linear;
            }
            if(!steel19[mode])steel19[mode]=Forge19(mode);
            src.transform.position=at;src.spatialBlend=a==hero?0:1;
            src.volume=a==hero?.54f:.33f;src.clip=steel19[mode];src.Play();
        }
        void PauseBlade19(bool pause){foreach(var src in bladeVoices19)if(src){if(pause)src.Pause();else src.UnPause();}}
        void StopBlade19(){foreach(var src in bladeVoices19)if(src)src.Stop();}
        void DisposeBlade19(){StopBlade19();foreach(var clip in steel19)if(clip)Destroy(clip);}
    }
}
