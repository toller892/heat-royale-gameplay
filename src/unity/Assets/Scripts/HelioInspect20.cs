using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using static HeatRoyale.Digits11;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        // Tip the astrolabe up, wind it with the support hand, then lower
        // the muzzle to give the projection clearance over the receiver.
        Presentation10 HelioPose20()
        {
            float reach=Gate(.119f,.212f,.334f,.401f);
            float exhibit=Gate(.34f,.467f,.67f,.79f);
            float unlock=Peak(.299f,.36f,.429f);
            float arrest=Peak(.749f,.792f,.854f);
            float lockIn=Peak(.783f,.836f,.892f);
            return new Presentation10{
                pitch=-10+7*reach+13*exhibit-9*arrest+6*lockIn,
                yaw=(firstPerson?-67:-95)-14*reach+8*exhibit-11*lockIn,
                roll=8-23*reach+17*unlock-15*exhibit+26*arrest-18*lockIn,
                depth=.048f-.052f*reach+.076f*exhibit,
                rise=-.018f+.028f*reach-.039f*exhibit-.039f*arrest,
                slide=.054f+.12f*exhibit+.017f*Sin(studyTime*21),
                open=.26f*exhibit
            };
        }
        void TurnDial20(Vector3 spine,float size,float width)
        {
            float seat=Gate(.106f,.206f,.837f,.925f)*Holding10;
            float wind=Ramp(.214f,.356f);
            float throwUp=Gate(.338f,.473f,.713f,.794f);
            float spread=Gate(.416f,.482f,.647f,.713f);
            float align=Peak(.55f,.653f,.735f);
            float angle=-.2f+2.64f*wind-.53f*Ramp(.772f,.842f);
            var button=ArsenalArt.Core20+V(-.093f,.19f*Sin(angle),.19f*Cos(angle));
            var socket=gun.localPosition+gun.localRotation*(button*gun.localScale.x);
            var point=firstPerson?
                V(width*(-.416f+.19f*align),-.029f+.115f*Sin(PI*spread)-.045f*align,.86f+.022f*Cos(studyTime*25)):
                spine+V(-.315f+.091f*align,.084f+.113f*Sin(PI*spread),.38f-.04f*align);
            var motion=Vector3.Lerp(socket,point,throwUp);
            var bearing=Quaternion.Slerp(Quaternion.Euler(-8-14*wind,36,51+32*wind),
                Quaternion.Euler(-21+26*align,49-26*align,119+19*spread-46*align),throwUp);
            var curl=Blend(Blend(Point,Pinch,Peak(.316f,.383f,.463f)),Spread,spread);
            curl=Blend(curl,Pinch,Peak(.67f,.734f,.824f));
            Restage11(motion,bearing,curl,Seat11.Tip,seat,size);
            Contact11=chest.TransformPoint(Touch11(Seat11.Tip,bearing,size));
        }
    }
    internal sealed partial class HeldMotifs10
    {
        // The dots traverse actual elliptical, tilted orbits in weapon space.
        void SolarDial20(float phase,float cycle,float reveal,bool distant)
        {
            var core=ArsenalArt.Core20;
            float pulse=.5f+.5f*Cos(phase*2);
            var hot=Art.Tint("FFF8A5");
            var red=Art.Tint("FF5117");
            var cyan=Art.Tint("62EEFF");
            for(int j=0;j<(distant?1:2);j++){
                float angle=(j==0?.72f:-.45f)*phase+PI*j;
                Vector3 At(float u)=>core+new Vector3((j==0?.19f:.166f)*Cos(u),(.129f+.037f*j)*Sin(u),(.14f-.29f*j)*Sin(u));
                int n=distant?12:34;
                for(int k=0;k<n;k++){
                    float f=k/(float)n;
                    Ray(At(angle-f*5.2f),At(angle-(f+1f/n)*5.2f),.0048f*(1-.73f*f),j==0?hot:cyan,.84f-.58f*f);
                }
                Star(At(angle),.037f+.015f*pulse,phase,j==0?hot:cyan);
            }
            var face=core-Z*.124f;
            Halo(face,.126f+.006f*pulse,.008f,red,.67f,Tau,0,31);
            Halo(face,.112f,.003f,hot,.83f,4.1f,phase,18);
            if(distant)return;
            for(int i=0;i<8;i++){
                float u=Repeat(cycle*.62f+i*.125f,1);
                var p=core+new Vector3(.161f*Sin(phase+i),.15f*Cos(phase+i)+u*.131f,u*.779f);
                Star(p,.029f*Sin(PI*u),phase,i%3==0?red:hot,.73f);
            }
            // A second, smaller solar dial on the back cap, visible in hip fire.
            var back=new Vector3(0,.046f,-.343f);
            for(int i=0;i<6;i++){
                float a=i*Tau/6+phase*.47f;
                var d=new Vector3(Cos(a),Sin(a),0);
                Ray(back+d*.049f,back+d*(.073f+.013f*pulse),.0048f,hot);
            }
            Star(back,.045f+.018f*pulse,-phase*.39f,hot);
        }
    }
    internal sealed partial class MythicInspectionFX
    {
        // A portable orrery, not the combat star. A winding key on the
        // receiver brings three planets up. Aligning them releases a flare.
        void Orrery20(bool first)
        {
            const int Flame=0xFF5623,Teal=0x00CBBA,Lunar=0x684DD8;
            var axle=barrel.MultiplyPoint3x4(ArsenalArt.Core20);
            float lift=S(.352f,.466f,t),home=S(.705f,.793f,t);
            float bloom=S(.389f,.485f,t)*S(.769f,.681f,t);
            float align=S(.567f,.651f,t);
            float set=S(.741f,.796f,t)*S(.891f,.796f,t);
            var start=Mix(axle,grip,S(.128f,.202f,t));
            var target=first?crown+P(.15f,-.06f,-.056f):grip+P(1.19f,1.43f,-.49f);
            var hub20=Mix(Mix(start,target,lift),axle,home);
            float clockTurn=Tau*(.54f*S(.217f,.354f,t)-.096f*S(.786f,.834f,t));
            float dial=S(.14f,.229f,t)*S(.419f,.352f,t)+set;
            if(dial>.001f)
            {
                float r=.38f+.15f*dial;
                Ring(axle,r,.009f,Sun,dial,clockTurn,5.34f);
                for(int i=0;i<12;i++){
                    var d=R(i*Tau/12+clockTurn);
                    Line(axle+d*r,axle+d*(r+.08f*dial),.017f,.005f,Milk,dial);
                }
                Ray(axle,grip,.013f,Sun,dial);
            }
            float s=.099f+.215f*bloom+.094f*set;
            if(lift>.001f&&home<.99f)Ray(grip,hub20,.008f,Sun,.51f);
            Glow(hub20,s*2.63f,Flame,.83f);
            for(int j=0;j<16;j++){
                var d=R(j*Tau/16+t*4);
                var v=Normal(d);
                float w=.085f+.12f*Sin(j*13.73f+32*t);
                Tri(hub20+(d+v*.18f)*s*.92f,hub20+(d-v*.18f)*s*.92f,hub20+d*s*(1.34f+w),Sun,Flame);
            }
            Oval(hub20,P(s,0),P(0,s),Milk,Flame,1,1,48);
            Disc(hub20,s*.67f,Sun,.99f,28);
            Star(hub20,.93f*s,Milk,t*8);
            if(bloom>.001f){
                // View-relative tilted ellipses. Satellites cross the dark
                // side of the sun before locking into a single transit.
                for(int j=0;j<3;j++){
                    int tint=j==0?Teal:j==1?Lunar:Sun;
                    float rise=S(.408f+.025f*j,.492f+.024f*j,t)*S(.765f,.688f,t);
                    if(rise<.006f)continue;
                    float a=Lerp(.57f-.493f*j,-.092f,align);
                    float r=(.69f+.39f*j)*rise;
                    var u=R(a)*r;var v=Normal(u)*r*.43f;
                    Vector3 Orbit(float q)=>hub20+u*Cos(q)+v*Sin(q)+P(0,0,.32f*r*Sin(q));
                    float phase=Lerp((t-.651f)*Tau*(5.64f-1.13f*j),0,align);
                    for(int i=0;i<76;i++){
                        float h=phase-i*Tau/76;
                        Line(Orbit(h),Orbit(h-Tau/76),.007f,.008f,Sun,.57f*rise);
                        if(i<10)Ray(Orbit(h),Orbit(h-Tau/76),.012f-i*.001f,tint,rise);
                    }
                    var c=Orbit(phase);
                    float radius=(.101f+.025f*j)*rise;
                    Glow(c,radius*2.34f,tint,.53f);
                    Oval(c,P(radius,0),P(0,radius),tint,Ink,1,1,31);
                    Disc(c+P(-.24f,.2f)*radius,.67f*radius,tint,1,22);
                    if(j==0)Disc(c+R(phase*2)*radius*1.49f,.036f*rise,Milk);
                    if(j==2)Ring(c,radius*1.64f,.021f*rise,Sun,1,0,Tau,.34f);
                    Star(c+P(-.29f,.41f)*radius,radius*.46f,Milk);
                }
                float hit=S(.636f,.655f,t)*S(.718f,.656f,t);
                if(hit>.001f)
                {
                    var ray=R(-.092f);
                    Ray(hub20-ray*(first?2.56f:1.09f),hub20+ray*2.56f,.041f*hit,Sun,hit);
                    Star(hub20,.96f*hit,Sun,-.092f);
                    Ring(hub20,1.62f*S(.65f,.719f,t),.032f*hit,Milk,hit);
                }
            }
            Scatter(axle,InverseLerp(.79f,.92f,t),Sun,18,.8f,clockTurn);
        }
    }
    public sealed partial class Showdown
    {
        IEnumerator HelioChecks20()
        {
            yield return null;
            Zh=true;Title();ChooseCast(1,false);Challenge.Select(1);
            Browse(91);OpenArmory();Turntable();yield return Photo("20-helio-armory");
            TryGun();WaitSteps(98);
            Expect(nearMyth==trialDrop&&ClaimMythic(trialDrop,hero)&&hero.WeaponId(hero.weapon)==91,"claim Solar Heart from armory");
            foreach(bool first in new[]{true,false})
            {
                Obtain10(91,6,first);WaitSteps(39);
                var actor=first?arms:hero.model;
                string view=first?"fps":"tps";
                yield return Photo("20-helio-"+view+"-ready");
                Expect(ornaments.sigil10==91&&ornaments.rendered10>0,"solar orbit "+view);
                int rounds=hero.Loaded;
                float travel=0;
                ToggleExam();
                Expect(examining==91&&examDuration>11,"long orrery inspection "+view);
                foreach(int step in new[]{14,23,35,42,51,58,66,73,81,89})
                {
                    Until10(step*.01f);
                    yield return Photo("20-helio-"+view+"-"+step);
                    travel=Max(travel,actor.HandTravel11);
                    if(step==51||step==58)Expect(mythShow.VertexCount>800,"three planets "+view);
                }
                Until10(1);WaitSteps(3);
                Expect(travel>.045f&&!actor.Contact11.HasValue&&examining==0&&mythShow.VertexCount==0&&hero.Loaded==rounds,
                    "solar hand returns and magazine unchanged "+view);
                ToggleExam();Until10(.52f);WaitSteps(1,true);
                Expect(examining==0&&hero.Loaded<rounds&&!actor.Contact11.HasValue&&mythShow.VertexCount==0,"fire cancels orrery "+view);
            }
            Title();Debug.Log("HELIO20 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
