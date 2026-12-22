using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        // The rig keeps both hands on the actual equipped receiver. Inspect
        // after solving ADS, wall clearance and recoil, but before both wrists.
        int studyId;
        float studyTime,studyAmount;
        Vector3 readyPoint;
        Quaternion readyRotation;
        float readyScale;
        bool posed;
        internal Transform InspectionItem10=>items[weapon];
        internal void InspectPose10(int id,int grade,float normalized)
        {
            // A new trigger pull queries Muzzle before Pose runs. Return to
            // this frame's unmodified carry first, even on a one-frame cancel.
            if(posed)
            {
                ApplyGun(readyPoint,readyRotation,readyScale);
                if(weapon==4)items[4].localRotation=Quaternion.identity;
                posed=false;
            }
            if(studyId!=id||grade!=studyGrade)Release11();
            studyGrade=grade;
            studyId=id;
            studyTime=Mathf.Clamp01(normalized);
            float inTime=grade==6?.088f:grade==5?.144f:.19f;
            studyAmount=id<=0?0:Smooth(0,inTime,studyTime)*(1-Smooth(1-inTime*.9f,1,studyTime));
        }
        float Holding10=>studyAmount>0&&weapon>0&&studyId==propId[weapon]?studyAmount:0;

        struct Presentation10
        {
            public float pitch,yaw,roll,slide,rise,depth,reach,open,loft,turn,bank;
        }
        Presentation10 gesture;
        // A soft launch, rapid seat and slower release. Times represent beats
        // in the item-specific action, not frame numbers or gameplay cooldowns.
        static float Arc10(float at,float from,float peak,float to)
            => Smooth(from,peak,at)*(1-Smooth(peak,to,at));

        Presentation10 Choreography10()
        {
            var cue=InspectCatalog.Get(studyId);
            float t=studyTime,sign=cue.spin;
            float beat=cue.beat;
            float wave=Mathf.Sin(t*Tau);
            float tilt=Mathf.Sin((t+.18f)*Tau);
            float pulse=Mathf.Sin((t-.23f)*beat*Tau);
            float a=Arc10(t,.15f,.305f,.49f);
            float b=Arc10(t,.34f,.53f,.71f);
            float c=Arc10(t,.54f,.717f,.88f);
            float tap=Arc10(t,.48f,.558f,.64f);
            float impact=Arc10(t,.548f,.57f,.635f)-.36f*Arc10(t,.57f,.638f,.695f);
            var p=new Presentation10{
                pitch=-10f-3.2f*tilt,
                yaw=-73f+6f*wave,
                roll=4f+7f*sign*tilt,
                reach=.052f+.027f*sign,
                slide=-.037f*wave,
                rise=.018f*tilt+.005f*pulse,
                depth=.027f*wave
            };
            switch(studyId)
            {
                case 85: // Draw a breath, coil low, lift through the fire plume.
                    float roar=Arc10(t,.55f,.666f,.87f);
                    p.pitch+=9*b-13*roar+5*a;
                    p.roll+=18*a-24*b+12*roar;
                    p.yaw+=9*b-7*roar;
                    p.rise+=.044f*a-.050f*b+.058f*roar;
                    p.depth+=.06f*b-.073f*roar;
                    p.slide+=.056f*b-.053f*c;
                    p.reach+=.122f*b+.045f*c;
                    p.open=Arc10(t,.268f,.372f,.483f);
                    break;
                case 86: // Check the glass, draw back and loose the bowstring.
                    float draw=Smooth(.315f,.592f,t)-Smooth(.613f,.675f,t);
                    float snap=Arc10(t,.606f,.637f,.733f);
                    p.pitch+=7*a-8*draw-9*snap;
                    p.yaw+=16*a-10*draw;
                    p.roll+=-11*a+14*draw-11*snap;
                    p.slide+=.086f*draw-.079f*snap;
                    p.rise+=.038f*a+.035f*draw;
                    p.depth-=.085f*a-.073f*snap;
                    p.reach+=.183f*draw;
                    p.open=Arc10(t,.64f,.7f,.815f);
                    break;
                case 87: // The off hand strikes alternating beats on the drum.
                    float drum=Arc10(t,.208f,.292f,.395f)+Arc10(t,.397f,.471f,.532f)
                        +Arc10(t,.54f,.603f,.69f)+Arc10(t,.695f,.766f,.83f);
                    float echo=Arc10(t,.295f,.33f,.413f)+Arc10(t,.474f,.502f,.563f)
                        +Arc10(t,.606f,.632f,.738f)+Arc10(t,.766f,.805f,.87f);
                    p.roll+=-16*a+16*b-7*c+6*echo;
                    p.pitch+=4*drum-6*echo;
                    p.rise+=.048f*echo-.018f*drum;
                    p.slide+=.031f*echo;
                    p.reach+=.069f*(a+c);
                    p.open=drum;
                    break;
                case 88: // Rock the hull like a wave, then crest and descend.
                    float sea=Mathf.Sin((t-.28f)*Tau*1.65f);
                    p.pitch+=10*sea;
                    p.roll+=13*wave+6*sea;
                    p.yaw-=7*tilt;
                    p.slide+=.065f*tilt;
                    p.rise+=.048f*sea;
                    p.depth+=.08f*wave;
                    p.reach+=.084f*(1-sea);
                    p.open=Arc10(t,.325f,.51f,.672f);
                    break;
                case 89: // Roll the fan shut, snap open and trace the quills.
                    float fan=Arc10(t,.35f,.57f,.84f);
                    p.yaw+=14*a-11*fan;
                    p.pitch+=7*a-7*fan+4*c;
                    p.roll+=-23*a+28*fan-14*c;
                    p.slide-=.061f*fan;
                    p.rise+=.027f*a-.039f*fan;
                    p.depth+=.055f*fan;
                    p.reach+=.127f*fan;
                    p.open=Arc10(t,.468f,.597f,.797f);
                    break;
                default:
                    switch(cue.move)
                    {
                        case 0:
                            p.yaw+=9*a-9*b;
                            p.pitch-=6*c;
                            p.roll+=sign*(18*a-9*b);
                            p.reach+=.101f*b;
                            p.open=.7f*Arc10(t,.32f,.41f,.546f);
                            break;
                        case 1:
                            p.pitch+=7*a-10*impact;
                            p.roll+=sign*(18*b-8*c);
                            p.depth+=.066f*a-.102f*impact;
                            p.rise-=.044f*a-.038f*impact;
                            p.reach+=.103f*b-.101f*tap;
                            p.open=Arc10(t,.314f,.416f,.529f);
                            break;
                        case 2:
                            p.roll+=sign*(26*a-22*b+9*c);
                            p.pitch+=6*wave-4*c;
                            p.yaw+=6*b-11*c;
                            p.slide-=.062f*tilt;
                            p.reach+=.082f*c;
                            p.open=b;
                            break;
                        case 3:
                            p.pitch+=9*b-4*a;
                            p.roll+=-13*a+14*c;
                            p.yaw+=19*b-13*c;
                            p.depth-=.127f*b;
                            p.rise+=.047f*b;
                            p.reach+=.109f*(a+c);
                            p.open=.54f*c;
                            break;
                        case 4:
                            p.roll+=16*sign*wave;
                            p.rise+=.052f*Mathf.Sin(2*t*Tau);
                            p.pitch+=6*tilt;
                            p.slide+=.062f*tilt;
                            p.reach+=.093f*c;
                            p.open=.69f*Arc10(t,.485f,.616f,.723f);
                            break;
                        case 5:
                            p.pitch+=7*a-9*b;
                            p.roll+=13*sign*tilt;
                            p.rise+=.041f*b-.052f*c;
                            p.reach+=.076f*c;
                            p.open=tap;
                            break;
                        case 6:
                            p.pitch+=8*a-4*impact;
                            p.roll-=sign*(19*a-9*b);
                            p.yaw-=12*b;
                            p.reach+=.135f*b;
                            p.open=Arc10(t,.32f,.42f,.55f)+.69f*Arc10(t,.58f,.651f,.724f);
                            p.rise+=.037f*impact;
                            break;
                        case 7:
                            p.pitch+=6*wave;
                            p.roll+=sign*(22*a-18*b);
                            p.depth+=.051f*Mathf.Sin(2*t*Tau);
                            p.reach+=.133f*c;
                            p.open=b;
                            break;
                        default:
                            p.pitch+=8*b-6*c;
                            p.roll+=sign*(17*a-14*c);
                            p.yaw-=12*tilt;
                            p.rise+=.07f*c-.036f*b;
                            p.reach+=.121f*b;
                            p.open=.64f*a;
                            break;
                    }
                    p.pitch+=1.6f*pulse;
                    p.roll+=sign*(.5f*cue.accent+3)*tap;
                    break;
            }
            // Several mechanisms share the same basic grip but ask for very
            // different gestures as they wake up.
            switch(studyId)
            {
                case 8: p.yaw+=8*tap;p.reach+=.071f*impact;break; // receipt
                case 24:p.roll+=9*pulse*b;p.open+=.16f*c;break;   // turntable
                case 79:p.slide+=.031f*(a-c);p.pitch-=5*tap;break;
                case 11:p.roll+=8*a;p.yaw+=9*c;break;
                case 69:p.rise+=.045f*c;p.open*=.55f;break;
                case 25:p.pitch+=9*Arc10(t,.239f,.38f,.469f);break;
                case 49:p.roll+=9*b;p.rise-=.023f*tilt;break;
                case 74:p.yaw+=8*tilt;p.depth-=.057f*a;break;
                case 80:p.roll+=8*(a-c);p.reach+=.072f*b;break;
            }
            if(weapon==4)
            {
                // A ballistic hop, with a catch just before the fingers close.
                // The heavier pieces stay closer to the open palm.
                var (height,axis,revs)=studyId switch {
                    51=>(.87f,78f,1), 52=>(.67f,8f,1), 53=>(.91f,-24f,1),
                    54=>(.78f,82f,2), 55=>(.63f,69f,1), 56=>(.84f,-18f,1),
                    57=>(.71f,52f,1), 58=>(.93f,14f,1), 59=>(1.02f,-47f,2),
                    60=>(.97f,2f,1), _=>(.82f,26f,1)
                };
                float start=.355f,end=.618f;
                float f=Mathf.InverseLerp(start,end,t);
                p.loft=4*f*(1-f)*height;
                p.bank=axis;
                p.turn=360*revs*Mathf.Sign(sign)*Smooth(.327f,.654f,t);
                p.open=Arc10(t,.284f,.468f,.695f);
                p.rise-=.049f*Arc10(t,.251f,start,.435f)+.046f*Arc10(t,.575f,end,.713f);
            }
            return p;
        }

        void PoseInspect10(Vector3 spine)
        {
            float mix=Holding10;
            if(mix<=0)return;
            posed=true;
            readyPoint=gun.localPosition;
            readyRotation=gun.localRotation;
            readyScale=gun.localScale.x;
            if(studyId==90){PresentKeris19(spine,mix);return;}
            var p=studyId==92?OraclePose21():studyId==91?HelioPose20():Choreography10();
            if(studyId!=91&&studyId!=92)Direct11(ref p);
            gesture=p;
            float depth,scale=readyScale;
            Vector3 point;
            Quaternion angle;
            if(firstPerson)
            {
                // Fit the receiver in camera space rather than using the muzzle
                // as its visual centre. The narrowest display sets a floor on z.
                var bounds=forms[weapon].mesh.bounds;
                float tan=Mathf.Tan(handLens.fieldOfView*Mathf.Deg2Rad*.5f);
                float aspect=Mathf.Clamp(handLens.aspect,1.12f,1.93f);
                depth=Mathf.Max(weapon==4?1.05f:1.105f,
                    Mathf.Max(scale*bounds.size.z/(1.11f*tan*aspect),scale*bounds.size.y/(.87f*tan)));
                // These close-up mounts carry a low grip or an offset fin
                // that swings toward the lens when the action is rolled.
                if(studyId==14||studyId==28||studyId==41||studyId==46||studyId==64||studyId==76)
                    depth+=.17f;
                depth+=p.depth;
                angle=Quaternion.Euler(p.pitch,p.yaw,p.roll);
                point=V(p.slide-.054f,depth*(-.113f+p.rise),depth);
                if(weapon==4)
                {
                    point+=V(.108f,.276f*p.loft,.013f);
                    angle=Quaternion.Euler(-9+TiltProp10(),-31+15*p.roll/30,4+p.roll*.38f);
                }
                else point-=angle*(bounds.center*scale);
            }
            else
            {
                float size=variant==1?.94f:1;
                float fold=owner?.wallFold??0;
                if(weapon==4)
                {
                    point=spine+size*V(.114f+p.slide*.42f,.045f+.143f*p.loft+p.rise*.36f,.319f-.075f*fold);
                    angle=Quaternion.Euler(-6+TiltProp10(),-23,6+p.roll*.27f);
                }
                else
                {
                    if(braces[weapon])SetBrace(Mathf.Lerp(.96f,.43f,mix));
                    point=spine+size*V(.05f+p.slide*.46f,.008f+p.rise*.53f,.332f-.062f*fold+p.depth*.25f);
                    bool strike=Act==Trick.Thunder||Act==Trick.Scratch||Act==Trick.Strike||Act==Trick.Pluck||Act==Trick.Snap;
                    angle=Quaternion.Euler(4+.61f*p.pitch,(strike?-26:-67)+.64f*(p.yaw+73),6+.53f*p.roll);
                }
            }
            Transfer11(ref point,spine);
            ApplyGun(Vector3.Lerp(readyPoint,point,mix),Quaternion.Slerp(readyRotation,angle,mix),scale);
        }
        float TiltProp10()=>6*Mathf.Sin(studyTime*Tau);
        // Keep the tossed prop's rotations independent of the forearm and
        // palm, so the wrist opens as the prop spins and closes around it.
        void PropSpin10()
        {
            if(weapon!=4)return;
            var item=items[4];
            if(Holding10<=0){item.localRotation=Quaternion.identity;return;}
            item.localRotation=Quaternion.AngleAxis(gesture.turn,Quaternion.AngleAxis(gesture.bank,Vector3.forward)*Vector3.up);
        }
        Vector3 PropMount10(Vector3 mount)
        {
            float h=Holding10;
            if(h<=0)return mount;
            float height=firstPerson?.276f:.143f*(variant==1?.94f:1);
            return mount+Quaternion.Inverse(gun.localRotation)*((Vector3.down*height*gesture.loft+Vector3.right*(firstPerson?.49f:.37f*(variant==1?.94f:1))*Handover11)*(h/gun.localScale.x));
        }
        Quaternion ArmSeat10(Vector3 mount,Quaternion angle)
        {
            if(Holding10<=0)return angle;
            var wrist=gun.localPosition+gun.localRotation*(mount*gun.localScale.x);
            var elbow=V(1.18f,-1.03f,.668f);
            var axis=Quaternion.Inverse(gun.localRotation)*(wrist-elbow);
            return Quaternion.Slerp(angle,Quaternion.FromToRotation(angle*Vector3.forward,axis)*angle,Holding10);
        }
        void SlidePalm10(ref Vector3 mount,ref Quaternion palm)
        {
            float h=Holding10;
            if(h<=0||studyId==21||studyId==90)return;
            var p=gesture;
            // Glide from the magazine toward the fore-end. Keep the heel
            // clear of the rim, then settle and curl back around the rail.
            float reach=Mathf.Min(p.reach,Mathf.Max(0,forms[weapon].tip.z-.26f-mount.z));
            float drop=p.open;
            float k=firstPerson?1:.63f;
            if(firstPerson)
            {
                // Seat the palm under the thinner front rail. The support hand
                // opens briefly to tap or scan, then resumes carrying the weight.
                bool slim=variant==1;
                float seat=studyId switch {
                    85=>.096f,86=>.087f,87=>.067f,88=>.071f,89=>.091f,
                    17=>.033f,31=>.082f,49=>.047f,81=>.012f,82=>.008f,83=>.011f,
                    _=>Style==2?.033f:Style==3?.081f:.055f
                };
                float inset=studyId==87?.014f:studyId==88?.018f:Style==2?.02f:Style==3?.034f:.047f;
                mount+=V(inset,seat+(slim?0:.025f),.037f)*h;
            }
            mount+=V(-.021f*drop,-.044f*drop,reach+.024f*drop)*(k*h);
            palm*=Quaternion.Euler(V(-11*drop,7+8*drop,-9*drop)*(k*h));
        }
    }
}
