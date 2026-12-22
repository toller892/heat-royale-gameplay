using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        struct HotSpot
        {
            public Vector3 at,drift;
            public float level,age,seed;
            public int id;
        }
        // No game-clock reads in Render. Pauses and multi-tick frame captures
        // retain the same vapour phase and world-space ribbon lengths.
        readonly HotSpot[] warm=new HotSpot[16];
        readonly Vector3[] paths=new Vector3[16*3*7];
        readonly float[] pathAge=new float[16*3];
        int warmCount;
        float warmTime,traceStep;

        void ClearWarmth()
        {
            warmCount=0;
            warmTime=0;
            System.Array.Clear(wakeSize22,0,wakeSize22.Length);
            System.Array.Clear(pathAge,0,pathAge.Length);
        }

        internal void StartWarmth(float dt)
        {
            warmCount=0;
            warmTime+=dt;
            traceStep=1-Mathf.Exp(-dt*38);
            System.Array.Clear(pathAge,0,pathAge.Length);
        }

        internal void Warmth(int id,Vector3 p,Vector3 velocity,float level,float age=0)
        {
            if(warmCount==warm.Length)return;
            if(age<=0&&level>=.7619f)TraceWake22(id,p,velocity);
            warm[warmCount++]=new HotSpot{
                at=p,drift=Vector3.ClampMagnitude(velocity,6)*-.038f,
                level=level,age=age,seed=id*1.8631f,id=id
            };
        }

        internal void TossTrail(int id,int limb,Vector3 p,float age)
        {
            if(age>.63f)return;
            int slot=id*3+limb, start=slot*7;
            pathAge[slot]=age;
            if(age<=.051f)
            {
                for(int i=0;i<7;i++)paths[start+i]=p;
                return;
            }
            for(int i=start+6;i>start;i--)
                paths[i]=Vector3.Lerp(paths[i],paths[i-1],traceStep);
            paths[start]=p;
        }

        void RenderWarmth()
        {
            for(int i=0;i<warmCount;i++)
            {
                var h=warm[i];
                float z=Z(h.at);
                if(z<.85f||z>28)continue;
                float near=Mathf.InverseLerp(.85f,2,z)*Mathf.InverseLerp(28,19,z);
                float alpha=near*Mathf.SmoothStep(0,1,Mathf.Clamp01(h.level*1.8f));
                if(alpha<.03f)continue;
                float width=Mathf.Clamp(.055f/(pixel*z),2.4f,8.2f);
                float t=warmTime+h.seed;
                bool thrown=h.age>0;
                Vector3 p=h.at+(thrown?Vector3.up*.16f:Vector3.zero);
                // A pair of tapering steam curls framing the head, plus a
                // shorter wisp from the far shoulder at critical temperature.
                bool surge=!thrown && h.level>=.7618f;
                if(surge)DrawWake22(h.id);
                if(thrown)
                {
                    float k=Mathf.Clamp01(h.age/.42f);
                    float radius=.92f/(pixel*z)*(1-.63f*k);
                    for(int stripe=0;stripe<3;stripe++)
                    {
                        float start=k*2+stripe*2.0944f;
                        Ring(p,radius,5,C(edge[1],.74f*near),start,1.27f);
                        Ring(p,radius-1,2.4f,C(fire[3],near),start,1.27f);
                    }
                }
                for(int j=0;j<(surge?7:h.level>.53f?3:0);j++)
                {
                    float side=j%2==0?-1:1;
                    float spread=j>=3?.27f+.05f*Mathf.Sin(t*4+j):j==2?.35f:.22f;
                    Vector3 anchor=p+right*(side*spread)-Vector3.up*(j>=3?.55f+(j-3)/2*.49f:j==2?.21f:.08f);
                    Vector3 prev=anchor;
                    float last=0;
                    float phase=t*7.2f+2.4f*j;
                    for(int k=1;k<=10;k++)
                    {
                        float u=k*.1f;
                        float swing=Mathf.Sin(u*7.35f-phase);
                        Vector3 next=anchor+h.drift*u+right*((.033f+.031f*u)*swing+side*.073f*u)
                            +Vector3.up*(u*(.39f+.24f*h.level)*(1+.13f*Mathf.Sin(phase)));
                        float w=width*(.5f+.48f*h.level)*Mathf.Sin(u*Mathf.PI)*(1+swing*.29f);
                        Stroke(prev,next,last*1.67f,w*1.67f,C(fire[1],.22f*alpha));
                        Stroke(prev,next,last,w,C(new Color(1,.96f,.86f),.69f*alpha));
                        prev=next;last=w;
                    }
                }
                // Amber cinders rise at different rates and disappear as they cool.
                for(int j=0;j<(h.level>=.52f?8:0);j++)
                {
                    float u=Mathf.Repeat(t*(1.17f+.22f*(j%3))+j*.392f,1);
                    float side=j%2==0?1:-1;
                    float a=alpha*Mathf.Sin(Mathf.PI*u)*Mathf.Clamp01(h.level*3-j*.17f);
                    var q=p+right*(side*(.13f+.047f*(j%4)+.16f*u))
                          +Vector3.up*(u*.84f-.46f)+h.drift*u;
                    var tilt=right*(side*.019f)+Vector3.up*(.042f+.031f*Mathf.Sin(j));
                    Stroke(q-tilt,q,0,width*1.6f,C(glow[1],a));
                    Stroke(q,q+tilt*.72f,width*1.6f,0,C(glow[1],a));
                    Stroke(q-tilt*.23f,q+tilt*.5f,width*.78f,0,C(fire[3],a));
                }
                if(!thrown)
                {
                    float u=Mathf.Repeat(t*1.36f,1);
                    float side=Mathf.Cos(h.seed)>0?-1:1;
                    Vector3 q=p+right*side*(.17f+.07f*u)+Vector3.up*(.12f-.25f*u*u)-forward*.036f;
                    Vector3 drop=(Vector3.up-right*(side*.32f))*.079f;
                    float a=alpha*Mathf.Sin(u*Mathf.PI);
                    Stroke(q+drop,q,0,width*1.93f,C(edge[2],a));
                    Stroke(q,q-drop*.47f,width*1.93f,0,C(edge[2],a));
                    Stroke(q+drop*.8f,q,width*.04f,width*1.34f,C(glow[2],a));
                    Stroke(q,q-drop*.32f,width*1.34f,0,C(glow[2],a));
                    Stroke(q+drop*.36f,q,width*.16f,width*.55f,C(Color.white,a));
                }
            }
            // The hands and head trace each physical turn of the tumbling body.
            for(int i=0;i<pathAge.Length;i++)
            {
                float age=pathAge[i];
                if(age<=.05f)continue;
                int start=i*7;
                float z=Z(paths[start]);
                if(z<.65f||z>29)continue;
                float alpha=Mathf.InverseLerp(.63f,.34f,age);
                float width=Mathf.Clamp(.084f/(z*pixel),3,10);
                for(int j=0;j<6;j++)
                {
                    var p=paths[start+j];
                    var q=paths[start+j+1];
                    float w=width*(6-j)/6f,v=width*(5-j)/6f;
                    Stroke(p,q,w*1.65f,v*1.65f,C(glow[1],alpha*.42f));
                    Stroke(p,q,w*.86f,v*.86f,C(fire[1],alpha*.84f));
                    Stroke(p,q,w*.34f,v*.34f,C(Color.white,alpha*.82f));
                }
            }
        }
    }
}
