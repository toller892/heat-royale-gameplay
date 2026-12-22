using UnityEngine;
using static UnityEngine.Mathf;
using static HeatRoyale.Digits11;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        // This is a one-handed keris. Roll the blade about the middle of the
        // closed fist instead of turning the actor's arm about the mesh centre.
        void PresentKeris19(Vector3 spine,float mix)
        {
            gesture=default;
            float lift=Peak(.046f,.129f,.207f);
            float roll=Peak(.087f,.162f,.251f);
            float trace=Gate(.187f,.256f,.346f,.452f);
            float open=Gate(.35f,.497f,.648f,.75f);
            float turn=Peak(.582f,.674f,.743f);
            float catchWave=Peak(.679f,.737f,.802f);
            float flick=Peak(.773f,.86f,.945f);
            float settle=Peak(.844f,.911f,.997f);
            float size=variant==1?.94f:1;
            float pitch=-18-9*lift+6*trace+12*open-16*turn+5*catchWave-24*flick+6*settle;
            float yaw=-68+9*lift-13*trace-9*open+11*turn+14*flick;
            float bank=9+19*lift-94*roll+23*trace-21*open+37*turn-15*catchWave-52*flick+21*settle;
            float x=.302f+.076f*open+.041f*trace-.082f*flick;
            float y=-.18f+.052f*lift+.018f*trace-.038f*open-.026f*catchWave+.027f*turn-.052f*flick;
            float z=1.015f-.098f*trace+.028f*open+.06f*turn-.041f*catchWave+.009f*Sin(21*studyTime);
            if(firstPerson)z+=.14f*(1-Smooth(1.12f,1.55f,handLens.aspect));
            float scale=firstPerson?.71f:.457f*size;
            Vector3 target=firstPerson?V(x,y,z):
                spine+V(.128f+(x-.302f)*.83f,.021f+(y+.18f)*.71f,.37f+(z-1)*.34f)*size;
            var q=Quaternion.Euler(pitch,firstPerson?yaw:yaw+8,bank);
            var hand=V(0,0,-.126f);
            var pivot=readyPoint+readyRotation*(hand*readyScale);
            var axis=Quaternion.Slerp(readyRotation,q,mix);
            float radius=Lerp(readyScale,scale,mix);
            ApplyGun(Vector3.Lerp(pivot,target+q*(hand*scale),mix)-axis*(hand*radius),axis,radius);
        }

        void TraceKeris19(Vector3 spine,float size)
        {
            float reach=Gate(.103f,.215f,.736f,.871f)*Holding10;
            float stroke=Ramp(.218f,.396f);
            float release=Ramp(.353f,.443f);
            float buoy=Peak(.403f,.496f,.612f);
            float rise=Peak(.523f,.611f,.682f);
            float follow=Peak(.627f,.686f,.738f);
            float catchWave=Peak(.688f,.736f,.794f);
            float retract=Ramp(.708f,.821f);
            // The finger follows the inlaid channel, above the flat face.
            // Stay clear of both edges as the wrist rolls over.
            var ridge=ArsenalArt.Centre19(.079f+.718f*stroke);
            var aim=gun.localPosition+gun.localRotation*(ridge*gun.localScale.x);
            float unit=firstPerson?1:.58f;
            aim+=V(0,.016f,firstPerson?-.056f:.14f)*unit;
            var cradle=firstPerson?
                V(-.36f+.041f*rise-.032f*follow,-.047f+.093f*buoy+.052f*rise-.111f*catchWave,.847f-.032f*buoy+.054f*follow):
                spine+V(-.343f+.049f*rise-.016f*follow,.09f+.066f*buoy-.069f*catchWave,.38f-.023f*buoy);
            var point=Quaternion.Euler(-15-11*stroke,36-22*stroke,48+17*stroke);
            var palm=Quaternion.Euler(-12+7*buoy-6*follow,38-14*follow,144+9*buoy-24*retract);
            // The wrist switches reference only after the fingertip leaves
            // the blade. Solve on one bone through the transition to avoid a pop.
            var shape=Blend(Point,Cup,release);
            shape=Blend(shape,Spread,Gate(.412f,.486f,.629f,.736f));
            shape=Blend(shape,Hook,Gate(.672f,.741f,.788f,.874f));
            var angle=Quaternion.Slerp(point,palm,release);
            var ledge=Vector3.Lerp(aim,cradle,release);
            var wrist=ledge-angle*(Vector3.Lerp(V(.034f,-.009f,.171f),V(0,-.024f,.086f),release)*size);
            var initial=Bone11(20);
            Vector3 Actual()=>Vector3.Lerp(Touch11(Seat11.Tip,angle,size),Touch11(Seat11.Palm,angle,size),release);
            if(firstPerson)
            {
                leftHand.Act11(wrist,size,angle,shape,reach);
                leftHand.Correct11((ledge-Actual())*(reach*reach));
            }
            else
            {
                runner.ActLeft11(wrist,angle,shape,reach);
                // Resolve the last few centimetres with the actual fingertip,
                // after the actor-specific arm lengths have been applied.
                float seat=reach*(1-release);
                if(seat>.8f)
                    runner.ActLeft11(wrist+Vector3.ClampMagnitude(ledge-Actual(),.079f),angle,shape,seat);
            }
            HandTravel11=(initial-Bone11(20)).magnitude;
            Contact11=chest.TransformPoint(Actual());
        }
    }

    internal sealed partial class HeldMotifs10
    {
        // Two short highlights run over the actual undulating damascene
        // centreline. Small drops gather at the guard and leave the tip.
        void TideInlay19(float a,float cycle,float reveal,bool distant)
        {
            var jade=Art.Tint("21FFE0");
            float flow=cycle+reveal*.23f;
            float strength=.65f+.3f*reveal;
            for(int k=0;k<2;k++)
            {
                float head=Repeat(flow+.5f*k,1.22f);
                var tint=k==0?jade:tip;
                float fade=Ease(0,.095f,head)*Ease(1.22f,.92f,head);
                var last=Vector3.zero;
                for(int j=0;j<=13;j++)
                {
                    float v=j/13f;
                    float u=Clamp01(head-.21f*v);
                    // Slightly forward of the ridge, independent of blade roll.
                    var p=ArsenalArt.Centre19(u)-Z*(.062f-.029f*u);
                    if(j==0&&head<1)Star(p,.023f+.017f*reveal,-a,tint,fade);
                    if(j>0&&u>0)Ray(last,p,.0095f*(1-.82f*v),tint,fade*(1-v)*strength);
                    last=p;
                }
            }
            if(distant)return;
            for(int i=0;i<6;i++)
            {
                float u=Repeat(flow*.78f+i/6f,1);
                float h=a*.61f+Tau*i/3;
                float r=.136f+.043f*Sin(h*2);
                var offset=new Vector3(Cos(h)*r,Sin(h)*r,0);
                var drop=ArsenalArt.Centre19(u)+offset;
                Star(drop,.012f+.009f*Sin(4*h),h,i%3==0?tip:jade,.96f*Sin(PI*u));
            }
            float pulse=.5f+.5f*Cos(2*a);
            var jewel=new Vector3(0,0,.076f)-Z*.09f;
            Halo(jewel,.063f+.016f*pulse,.003f,jade,.71f,4.6f,a);
            Halo(jewel,.077f+.018f*pulse,.0022f,tip,.76f,2.2f,-a);
            Star(jewel,.034f+.023f*pulse,a*.63f,Color.white);
        }
    }
}

namespace HeatRoyale
{
    internal sealed partial class MythicInspectionFX
    {
        // A drop lifts out of the etched groove. It opens into a manta above
        // the cupped palm. The moving tip takes back the last ripple.
        void Manta19(bool first)
        {
            const int jade=0x1EFFD6, lagoon=0x00869D, deep=0x022347;
            var point=barrel.MultiplyPoint3x4(muzzle);
            var root=barrel.MultiplyPoint3x4(P(0,0,.083f));
            var release=S(.362f,.447f,t);
            var lift=S(.404f,.522f,t);
            var home=S(.634f,.736f,t);
            var open=S(.403f,.506f,t)*S(.742f,.66f,t);
            float hit=S(.674f,.738f,t)*S(.839f,.739f,t);
            var arc=S(.208f,.236f,t)*S(.468f,.409f,t);
            float orbit=InverseLerp(.431f,.711f,t);
            var h=Tau*orbit;
            var peak=first?
                crown+P(-.39f+.42f*Sin(h-1.65f),-.04f+.097f*Sin(h),-.16f-.22f*Sin(h*.5f)):
                grip+P(.61f+.22f*Sin(h-1.65f),1.41f+.14f*Sin(h),-.126f);
            var drop=grip+P(0,.345f*release,-.053f);
            var place=Mix(Mix(drop,peak,lift),point,home);
            float stage=alpha;
            // The trace follows the actual finger and centre line. Arrival
            // runs in reverse, from the point to the guard.
            float stroke=S(.218f,.396f,t);
            float take=S(.738f,.835f,t);
            var guide=barrel.MultiplyPoint3x4(ArsenalArt.Centre19(.079f+.718f*stroke));
            if(arc>.001f)
            {
                var spark=Mix(guide,drop,release);
                Glow(spark,.38f,jade,.6f*arc);
                Star(spark,.14f*arc,Sun,18*t);
                Ray(guide,drop,.012f,jade,arc);
            }
            if(open>.001f)
            {
                float r=first?1:1.18f;
                alpha=stage*open;
                var back=place+P(0,0,.53f);
                Glow(back,r*2.16f,deep,.7f);
                Glow(back,r*1.25f,lagoon,.71f);
                // A shallow pool in the hand feeds two ribbons into the
                // wings. Each starts from a measured point on the palm.
                var pool=grip+P(0,.132f,-.042f);
                float bloom=S(.402f,.498f,t)*S(.699f,.631f,t);
                Glow(pool,.314f,jade,bloom*.54f);
                Ring(pool,.288f,.009f,jade,bloom*.87f,0,Tau,.246f);
                for(int k=0;k<3;k++)
                {
                    float u=Repeat(2.11f*orbit+k/3f,1);
                    Ring(pool,.145f+.312f*u,.006f,k==0?Sun:0xC3FFF1,(1-u)*bloom,-h+2*k,3.1f,.267f);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    var tail=pool;
                    var wing=place+P(side*.74f*r*open,-.052f,.18f);
                    for(int m=1;m<=24;m++)
                    {
                        float u=m/24f,bend=Sin(u*PI);
                        float roll=4*PI*u+h*2;
                        var at=Mix(pool,wing,u)+P(side*.21f*Sin(roll),-.28f,.23f*Cos(roll))*bend;
                        float foam=Pow(.5f+.5f*Cos(11*u-h*3),4);
                        Line(tail,at,.002f+.009f*foam,.003f+.014f*foam,side==1?jade:Sun,bloom*(.23f+.68f*foam));
                        if(m%4==1)Star(at,.028f*foam*bloom,Milk,roll);
                        tail=at;
                    }
                }
                // Two rising wave crests break around the wings.
                for(int side=-1;side<=1;side+=2)
                {
                    var last=Vector3.zero;
                    for(int j=0;j<=45;j++)
                    {
                        float u=j/45f;
                        float a=4.51f*u+h*.5f;
                        float rr=r*(.44f+.97f*u+.095f*Sin(h*2+u*15));
                        var v=place+P(side*Cos(a)*rr,.57f*rr*Sin(a),.64f-.79f*u);
                        if(j>0)Ray(last,v,(.002f+.014f*u)*Sin(u*PI),j>32?Sun:jade,.83f);
                        if(j%5==0)Star(v,.047f*Sin(u*PI),Milk,h*1.2f);
                        last=v;
                    }
                }
                RayFish19(place,r*open,-.49f+.98f*orbit,h);
                alpha=stage;
            }
            float seal=S(.698f,.736f,t)*S(.897f,.812f,t);
            if(seal>.001f)
            {
                var flare=barrel.MultiplyPoint3x4(ArsenalArt.Centre19(1-take))-P(0,0,.152f);
                flare=Mix(flare,root,S(.813f,.835f,t));
                Glow(flare,.54f,jade,.74f*seal);
                Star(flare,(.16f+.23f*hit)*seal,Milk,t*27);
                Ring(point,.21f+1.14f*S(.723f,.825f,t),.012f,Sun,hit);
                alpha=stage*hit;
                Scatter(point,InverseLerp(.719f,.854f,t),jade,21,1.85f,h);
                alpha=stage;
            }
        }

        void RayFish19(Vector3 centre,float size,float turn,float phase)
        {
            const int ink=0x011737, jade=0x29FDE0, blue=0x198EBC, indigo=0x123D88, mint=0xD6FFF1;
            var yaw=Quaternion.Euler(-17+11*Sin(phase),17*Sin(phase+.37f),turn*54);
            Vector3 At(float x,float y,float z=0)=>centre+yaw*P(x*size,y*size,z*size);
            var last=At(0,-.28f);
            for(int j=1;j<=28;j++)
            {
                float u=j/28f;
                var b=At(.29f*u*Sin(phase*1.85f-6*u),-.28f-.92f*u,.41f*u*u);
                Ray(last,b,size*(.016f-.013f*u),jade);
                last=b;
            }
            for(int side=-1;side<=1;side+=2)
            {
                // Span, chord and depth form the folding wing. Adjacent ribs
                // share a centreline, so the banding stays glued to the folds.
                Vector3 Wing(float u,float v)
                {
                    float q=1-u;
                    float beat=phase*2.35f-1.91f*u;
                    float y=.34f*q+.14f*Sin(PI*u)-Pow(q,1.61f)*(.77f*v);
                    return At(side*(.066f+.997f*u),y+.18f*Sin(beat)*u*u,
                        -.61f*Cos(beat)*u*u+.135f*Sin(PI*v)+.15f*v*q);
                }
                for(int j=0;j<22;j++)
                {
                    float u=j/22f,w=(j+1)/22f;
                    for(int k=0;k<5;k++)
                    {
                        float f=k switch{0=>0,1=>.046f,2=>.154f,3=>.39f,_=>.83f};
                        float g=k switch{0=>.046f,1=>.154f,2=>.39f,3=>.83f,_=>1};
                        int a=k switch{0=>Sun,1=>mint,2=>blue,3=>indigo,_=>jade};
                        int b=k switch{0=>Gold,1=>jade,2=>indigo,3=>ink,_=>blue};
                        var p=Wing(u,f);var q=Wing(w,f);var r=Wing(u,g);var s=Wing(w,g);
                        Tri(p,q,s,a,b);Tri(r,s,p,b,a);
                    }
                    if(j%4==1)Star(Wing(w,.55f),.022f*size,Sun,phase*.47f);
                }
                var head=At(side*.086f,.31f,-.064f);
                var fin=At(side*.149f,.548f,-.09f);
                Line(head,fin,.079f*size,.007f*size,Sun);
                Line(head,fin,.041f*size,.006f*size,jade);
            }
            Oval(At(0,0,-.076f),At(.16f,0)-centre,At(0,.406f)-centre,indigo,ink);
            for(int side=-1;side<=1;side+=2)
            {
                var eye=At(side*.099f,.245f,-.123f);
                Disc(eye,.042f*size,ink);
                Disc(eye,.023f*size,mint);
                Ray(At(side*.112f,.139f,-.086f),At(0,-.222f,-.101f),.012f*size,Sun);
            }
            Jewel(At(0,.074f,-.174f),At(0,.139f)-centre,.067f*size,jade,Sun);
        }
    }
}
