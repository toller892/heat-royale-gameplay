using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static HeatRoyale.Digits11;

namespace HeatRoyale
{
    // Compress the five throws for the inspection only. These same seconds
    // drive the hand contacts, the projected miniature and the audio track.
    internal static class PalmTiming21
    {
        internal const float Start=4.2f,Interval=1.05f,Flight=.48f;
        internal static float Cast(int i)=>Start+i*Interval;
        internal static float Glint(int i)=>2.2f+i*.4f;
        internal static float Clock(float s)
        {
            if(s<Start)return 2.4f*InverseLerp(2,Start,s);
            if(s>=Cast(4))return 18.4f+2.2f*InverseLerp(Cast(4),10.32f,s);
            float f=(s-Start)/Interval;
            // Allow more time for the visible downward stroke. Compress the
            // interval between windups instead of snapping the staff forward.
            float u=Repeat(f,1);
            float cycle=u<.51f?Lerp(2.4f,5.06f,u/.51f):
                        u<.79f?Lerp(5.06f,6.04f,(u-.51f)/.28f):Lerp(6.04f,6.4f,(u-.79f)/.21f);
            return Floor(f)*4+cycle;
        }
    }
    internal sealed partial class CastRig
    {
        // Follow the jewel, the raised sceptre and the fire in the hand.
        // Use the visual head bone only. Preserve the underlying expression,
        // idle motion and character-specific eye movements.
        internal void WatchOracle21(float seconds,float weight,float lift,float follow)
        {
            float jewel=SmoothStep(0,1,InverseLerp(2.05f,3.27f,seconds));
            float chin=Lerp(27,4,jewel)+16*follow+7*lift;
            float bearing=Lerp(-19,-51,jewel)+12*follow+7*lift;
            var focus=root.rotation*Quaternion.Euler(chin,bearing,-4+4*follow)*rest[0];
            bones[0].rotation=Quaternion.Slerp(bones[0].rotation,focus,.86f*weight);
        }
    }
    public sealed partial class HeroModel
    {
        Presentation10 OraclePose21()
        {
            float palm=Gate(.151f,.28f,.847f,.937f);
            float wake=Peak(.064f,.148f,.245f);
            float seal=Peak(.78f,.877f,.942f);
            float arc=Sin(studyTime*20);
            return new Presentation10{
                pitch=6-23*wake-8*palm-28*seal+1.6f*arc,
                yaw=(firstPerson?-69:-91)+10*wake-6*palm+14*seal,
                roll=-5+29*wake+16*palm-52*seal+4*arc,
                rise=.006f-.024f*wake-.117f*palm+.066f*seal,
                slide=.045f+.216f*palm+.01f*arc-.093f*seal,
                depth=.044f+.076f*palm-.06f*seal,open=palm*.24f
            };
        }
        void SummonPalm21(Vector3 spine,float size,float width)
        {
            float reach=Gate(.06f,.144f,.854f,.944f)*Holding10;
            float turn=Ramp(.162f,.27f);
            float catchFire=Gate(.767f,.86f,.906f,.964f);
            float flinch=0,follow=0;
            float seconds=studyTime*InspectCatalog.TimeFor(92,6);
            for(int i=0;i<5;i++){
                float elapsed=seconds-PalmTiming21.Cast(i)-PalmTiming21.Flight;
                follow+=Smooth(-.46f,.085f,elapsed)*(1-Smooth(.085f,.476f,elapsed));
                flinch+=Smooth(0,.096f,elapsed)*(1-Smooth(.096f,.406f,elapsed))*(i==4?1.55f:1);
            }
            var gem=gun.localPosition+gun.localRotation*(V(-.147f,.023f,.786f)*gun.localScale.x);
            var ledge=firstPerson?
                V(width*(-.334f+.081f*catchFire),-.102f-.027f*flinch+.084f*catchFire,.877f+.023f*Sin(3*seconds)):
                spine+V(-.367f+.065f*catchFire,.084f-.024f*flinch+.054f*catchFire,.38f);
            var point=Quaternion.Euler(-19,36,64);
            var palm=Quaternion.Euler(-10+6*flinch,33+7*Sin(seconds*1.53f),151-18*catchFire-6*flinch);
            var angle=Quaternion.Slerp(point,palm,turn);
            var shape=Blend(Point,Blend(Spread,Cup,.33f+.26f*flinch),turn);
            shape=Blend(shape,Hook,catchFire);
            var target=Vector3.Lerp(gem,ledge,turn);
            var wrist=target-angle*(Vector3.Lerp(V(.034f,-.009f,.171f),V(0,-.024f,.086f),turn)*size);
            var initial=Bone11(20);
            Vector3 Anchor()=>Vector3.Lerp(Touch11(Seat11.Tip,angle,size),Touch11(Seat11.Palm,angle,size),turn);
            if(firstPerson){
                leftHand.Act11(wrist,size,angle,shape,reach);
                leftHand.Correct11((target-Anchor())*(reach*reach));
            }else{
                float gaze=Gate(.043f,.129f,.848f,.953f)*Holding10;
                runner.WatchOracle21(seconds,gaze,catchFire,Max(follow,catchFire));
                runner.ActLeft11(wrist,angle,shape,reach);
                if(reach>.8f&&turn<1)
                    runner.ActLeft11(wrist+Vector3.ClampMagnitude(target-Anchor(),.079f)*(1-turn),angle,shape,reach);
            }
            HandTravel11=(initial-Bone11(20)).magnitude;
            Contact11=chest.TransformPoint(Anchor());
        }
    }
    internal sealed partial class HeldMotifs10
    {
        void HaloFeathers21(float phase,float cycle,float reveal,bool distant)
        {
            var gold=Art.Tint("FFE476");
            var blue=Art.Tint("74F7FF");
            // A small comet advances along each side of the shaft. Trails
            // stay below the iron sight, with a dimmed footprint during ADS.
            for(int side=-1;side<=1;side+=2)
            {
                float u=Repeat(cycle*.58f+(side<0?.5f:0),1);
                Vector3 Comet(float f)=>new Vector3(side*(.087f+.10f*Sin(PI*f)),.022f+.083f*Cos(phase*.26f+f*5),.11f+f*1.157f);
                for(int j=0;j<8;j++){
                    var f=u-j*.027f;
                    if(f<=.027f)break;
                    Ray(Comet(f),Comet(f-.027f),.007f*(1-j*.108f),side<0?blue:gold,(1-j*.11f)*Sin(u*PI));
                }
                Star(Comet(u),.048f*Sin(u*PI),phase,gold);
                if(distant)continue;
                var gem=new Vector3(side*.154f,.024f,.786f);
                for(int k=0;k<4;k++)
                {
                    var f=Repeat(cycle*.33f+.223f*k,1);
                    Vector3 wing=gem+new Vector3(side*(.095f+.185f*f),.125f*Sin(PI*f)+.136f*f,-.377f*f);
                    var axis=new Vector3(side*.034f,.035f,-.078f)*(.38f+.62f*Sin(PI*f));
                    var normal=Vector3.Cross(axis,Z).normalized*.024f;
                    Strip(wing-axis*.36f,wing-axis*.36f,wing-normal,wing+normal,gold,.86f*Sin(PI*f));
                    Strip(wing-normal,wing+normal,wing+axis,wing+axis,blue,.96f*Sin(PI*f));
                }
            }
            var comet=new Vector3(0,.024f,1.351f);
            Star(comet,(.034f+.013f*Cos(phase))*(1-.81f*reveal),phase*.37f,blue);
            if(!distant){
                var pommel=new Vector3(0,-.043f,-.461f);
                Star(pommel,.034f+.007f*Sin(phase),phase*.28f,gold);
            }
        }
    }
    internal sealed partial class MythicInspectionFX
    {
        ApolloFigure21 miniature21;
        internal bool PalmVisible21{get;private set;}
        internal int Landed21{get;private set;}

        void Offering21(Vector3 p,float r,float phase)
        {
            if(r<.001f)return;
            Glow(p,r*2.4f,0xFF6714,.58f);
            for(int k=0;k<10;k++){
                float a=phase+k*Tau/10;
                Tri(p+r*R(a-.23f),p+r*R(a+.23f),p+r*R(a+.15f)*(1.26f+.23f*Sin(8*a+phase)),Sun,0xFF5E0B);
            }
            Oval(p,P(r,0),P(0,r),Milk,0xF64614,1,1,26);
            Ring(p,r,r*.062f,Sun);
            Oval(p+P(-.15f,.17f)*r,P(.84f*r,0),P(0,r*.79f),Milk,Sun);
            Star(p+P(-.29f,.4f)*r,.56f*r,Milk,phase*.3f);
        }

        // Thin twisting strips taper into floating embers. The centre stays
        // hottest while a cooler, translucent skirt ripples along the rim.
        void Hearth21(Vector3 centre,float r,float energy,float s)
        {
            if(energy<=.001f)return;
            var hot=centre+P(0,r*.27f);
            Glow(hot,r*1.73f,0xFF5117,.58f*energy);
            for(int k=0;k<15;k++){
                float seed=k*2.39996f,phase=seed+s*(4.08f+.72f*Cos(seed));
                float x=Sin(seed+s*.66f)*.78f;
                float height=(1-.65f*Abs(x))*(1.33f+.36f*Sin(phase)+.21f*Cos(phase*1.5f))*energy;
                var stem=centre+P(x*r,Cos(seed+s*.66f)*.17f*r);
                for(int layer=0;layer<2;layer++){
                    int n=vertices.Count;
                    for(int j=0;j<=12;j++){
                        float f=j/12f;
                        float a=f*(layer==0?1:.63f);
                        float dx=a*(.19f*Sin(phase-6.8f*a)+.11f*Sin(phase*1.46f-3.2f*a)-x*.43f);
                        float w=(.22f+.087f*Sin(phase-5*a))*(1-f)*(.82f+.64f*Sin(PI*f))*(layer==0?1:.7f);
                        float v=energy*(1-f*f);
                        var color=layer==0?Shade(f<.32f?0xFF9728:0xFF4111,.64f*v):Shade(f<.6f?Milk:Sun,.92f*v);
                        var p=stem+P(dx,a*height)*r;
                        Vertex(p-P(w*r,0),color);Vertex(p+P(w*r,0),color);
                        if(j>0){Face(n,n+1,n+2);Face(n+1,n+3,n+2);n+=2;}
                    }
                }
                float q=Repeat(s*(.83f+.31f*Sin(seed))+seed,1);
                var ember=stem+r*P(.29f*Sin(phase+q*2.1f),(.48f+1.53f*q)*energy);
                var dir=P(.029f*Cos(phase),.085f)*r*energy;
                Line(ember,ember+dir,r*.023f,0,Sun,Sin(PI*q)*energy);
            }
            Glow(hot,r*.89f,Sun,.65f*energy);
        }

        void PalmWrath21(bool first,Matrix4x4 basis,float unit)
        {
            const int Red=0xF33412;
            float s=t*InspectCatalog.TimeFor(92,6);
            var gem=barrel.MultiplyPoint3x4(P(-.147f,.023f,.786f));
            float touch=S(1.45f,1.8f,s)*S(2.6f,1.91f,s);
            if(touch>0){
                Glow(gem,.67f*touch,Sun,.78f);
                Ring(gem,.08f+.51f*S(1.78f,2.58f,s),.017f,Milk,touch);
                Star(gem,.32f*touch,Sky,s);
            }
            float open=S(1.83f,3.1f,s)*S(10.51f,9.35f,s);
            if(open<.001f)return;
            // Map the actual contact onto the miniature's camera-facing
            // plane. This keeps the halo just above the palm at varying FOV.
            Vector3 Plane(Vector3 pos,float z)=>eyeLocal+(pos-eyeLocal)*((z-eyeLocal.z)/Max(.01f,pos.z-eyeLocal.z));
            if(grip.z-eyeLocal.z<.1f)return;
            var centre=P(eyeLocal.x,eyeLocal.y);
            float mag=first?1:1.14f;
            var altar=Plane(grip,0)+(first?P(-.164f,.339f):P(.055f,.294f));
            var basePt=first?centre+P(.19f,-.14f):altar+P(1.32f,.87f);
            var origin=basis.MultiplyPoint3x4(basePt);
            var look=origin+basis.MultiplyVector(P(-.145f,-.055f,-1)).normalized;
            var frame=basis.inverse;
            // The miniature uses the same articulated sculpture as the sky
            // cast, without a target, damage volume, or gameplay projectile.
            float showTime=PalmTiming21.Clock(s);
            bool present=showTime>0&&showTime<20.6f;
            if(present){
                if(miniature21==null)miniature21=new ApolloFigure21(null);
                miniature21.SetLayer21(first?9:10);
                PalmVisible21=true;
            }
            float scale=unit*.031f*mag;
            Vector3 Staff(float at){
                miniature21.Pose(origin,look,scale,at);
                return frame.MultiplyPoint3x4(miniature21.Tip);
            }
            float lift=S(1.84f,2.81f,s);
            float seal=S(9.24f,10.36f,s);
            if(lift<1||seal>0){
                var from=seal>0?altar:gem;
                var to=seal>0?gem:basePt;
                float u=seal>0?seal:lift;
                Vector3 Spark(float x)=>Mix(from,to,x)+P(.16f*Sin(2*PI*x),.61f*Sin(PI*x),-.32f*Sin(PI*x));
                for(int j=0;j<22;j++){
                    float a=Max(0,u-j*.018f),b=Max(0,a-.018f);
                    Ray(Spark(a),Spark(b),(.022f-.00078f*j),j%2==0?Sun:Sky,S(.99f,.81f,u));
                }
                Star(Spark(u),.21f*Sin(PI*u),Sun,s*4);
            }
            int start=vertices.Count;
            float hit=0;
            for(int i=0;i<5;i++){
                float delay=s-PalmTiming21.Cast(i)-PalmTiming21.Flight;
                if(delay<0)break;
                Landed21++;
                hit=1-S(0,.33f,delay);
                if(delay<.56f){
                    float q=delay/.56f;
                    Ring(altar,mag*(.11f+.71f*q),.022f*(1-q),Sun,1-q,0,Tau,.315f);
                    for(int k=0;k<13;k++){
                        float h=k*Tau/13;
                        var d=P(Cos(h)*.67f,.72f+.31f*Sin(h*3),.41f*Sin(h));
                        var p=altar+mag*(q*d-P(0,.88f*q*q));
                        Line(p,p+d*.089f,.014f*(1-q),0,k%2==0?Milk:Gold,1-q);
                    }
                }
            }
            float flame=S(4.65f,4.78f,s)*S(10.21f,9.34f,s);
            float radius=(.42f+.065f*hit)*open*mag;
            Glow(altar,.64f*mag,Gold,open*(.33f+.4f*hit));
            Oval(altar,P(radius,0),P(0,radius*.28f),0xFF7517,0x9D230E,open*.66f);
            Ring(altar,radius,.013f,Sun,open,0,Tau,.28f);
            Ring(altar,radius*.82f,.009f,Milk,open,0,Tau,.28f);
            for(int k=0;k<24;k++){
                float h=k*Tau/24+s;
                var d=P(Cos(h),Sin(h)*.28f);
                var p=altar+d*radius;
                Ray(p,p+d*radius*(k%3==0?.23f:.09f),.009f,Sun,open);
            }
            Hearth21(altar,radius,flame*(.51f+.092f*Landed21+.31f*hit),s);
            if(hit>0)Star(altar,.38f*hit*mag,Sun,PI*.5f);
            // Position the luminous surface above the palm instead of
            // clipping it on the fingers or drawing through the weapon.
            float plane=Min(0,Max(eyeLocal.z*.75f,grip.z-.34f));
            for(int i=start;i<vertices.Count;i++)vertices[i]=Plane(vertices[i],plane);
            if(!present)return;
            var tipNow=Staff(showTime);
            for(int i=0;i<5;i++){
                float age=s-PalmTiming21.Cast(i);
                float glint=S(-.16f,.08f,s-PalmTiming21.Glint(i));
                if(glint==0||age>=PalmTiming21.Flight)continue;
                if(age<0){
                    float a=(.801f-.15f*i)*PI;
                    var bead=basePt+mag*P(Cos(a)*1.33f,.73f+Sin(a)*1.11f,.02f);
                    float take=S(-.53f,-.204f,age);
                    var p=Mix(bead,tipNow,take)+P(-.21f,.12f)*Sin(take*PI);
                    if(take<1)Ring(bead,.146f*glint*mag,.008f,Milk,1-take);
                    Offering21(p,(.097f+.064f*take)*mag*glint,s*2+i);
                }else{
                    // Re-evaluate the exact throw pose even on a dropped
                    // frame, so the projectile detaches from the moving tip.
                    var launch=Staff(2.4f+4*i);
                    Staff(showTime);
                    float u=age/PalmTiming21.Flight;
                    Vector3 Arc(float f)=>Mix(launch,altar,f)+P(-.081f,.26f,-.37f)*Sin(PI*f);
                    for(int j=0;j<18;j++){
                        float a=Max(0,u-j*.021f);
                        float r=.084f*mag*(1-j/18f);
                        var p=Arc(a);var b=Arc(Max(0,a-.021f));
                        Glow(p,r*1.84f,Gold,.12f);
                        Line(p,b,r,r*.92f,Red,.78f);
                        Ray(p,b,r*.51f,Sun);
                    }
                    Offering21(Arc(u),(.156f+.034f*Sin(PI*u))*mag,4*s);
                }
            }
        }
    }
    public sealed partial class Showdown
    {
        IEnumerator OracleChecks21()
        {
            yield return null;
            Zh=true;Title();ChooseCast(1,false);Challenge.Select(1);
            Browse(92);OpenArmory();Turntable();yield return Photo("21-oracle-armory");
            TryGun();WaitSteps(98);
            Expect(nearMyth==trialDrop&&ClaimMythic(trialDrop,hero)&&hero.WeaponId(hero.weapon)==92,"claim Oracle Spear from armory");
            foreach(bool first in new[]{true,false})
            {
                Obtain10(92,6,first);WaitSteps(39);
                var actor=first?arms:hero.model;
                string view=first?"fps":"tps";
                yield return Photo("21-oracle-"+view+"-ready");
                Expect(ornaments.sigil10==92&&ornaments.rendered10>0,"winged shaft "+view);
                int rounds=hero.Loaded;
                float travel=0;
                ToggleExam();
                Expect(examining==92&&examDuration>11,"palm of Apollo inspection "+view);
                foreach(int step in new[]{14,23,32,35,36,38,40,42,49,51,54,58,62,66,71,73,76,81,89,95})
                {
                    Until10(step*.01f);
                    yield return Photo("21-oracle-"+view+"-"+step);
                    travel=Max(travel,actor.HandTravel11);
                    if(step>=32&&step<=81){
                        int hits=0;
                        for(int i=0;i<5;i++)if(examSeconds>=PalmTiming21.Cast(i)+PalmTiming21.Flight)hits++;
                        Expect(mythShow.PalmVisible21&&mythShow.Landed21==hits&&mythShow.VertexCount>300,
                            "palm volley "+view+" "+step+" hits="+mythShow.Landed21+" vertices="+mythShow.VertexCount);
                    }
                }
                Until10(1);WaitSteps(3);
                Expect(travel>.045f&&!actor.Contact11.HasValue&&examining==0&&!mythShow.PalmVisible21&&mythShow.VertexCount==0&&hero.Loaded==rounds,
                    "oracle hand returns and magazine unchanged "+view);
                ToggleExam();Until10(.52f);WaitSteps(1,true);
                Expect(examining==0&&hero.Loaded<rounds&&!actor.Contact11.HasValue&&!mythShow.PalmVisible21&&mythShow.VertexCount==0,"fire cancels palm of Apollo "+view);
            }
            Title();Debug.Log("ORACLE21 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
