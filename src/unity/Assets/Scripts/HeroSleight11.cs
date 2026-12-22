using UnityEngine;
using static UnityEngine.Mathf;
using static HeatRoyale.Digits11;
namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        // The reference for each approach is the actual receiver. In close-up
        // stage coordinates follow the player's eyes. In the orbit shot they
        // live inside the character's reach cone about the upper spine.
        enum Seat11 { Pin, Palm, Tip, Knuckle }
        Vector3 Bone11(int k)=>firstPerson?chest.InverseTransformPoint(leftHand.Joint(k)):runner.LeftJoint11(k);
        Vector3 Touch11(Seat11 grip,Quaternion palm,float size)
        {
            switch(grip)
            {
                case Seat11.Pin:return Vector3.Lerp(Bone11(16),Bone11(0),.52f);
                case Seat11.Palm:return Vector3.Lerp(Bone11(7),Bone11(15),.5f)-palm*Vector3.up*(.022f*size);
                case Seat11.Knuckle:return Vector3.Lerp(Bone11(2),Bone11(6),.44f);
                default:return Bone11(0);
            }
        }
        void Restage11(Vector3 target,Quaternion hand,Digits11 digits,Seat11 anchor,float mix,float size)
        {
            var estimate=anchor switch{
                Seat11.Pin=>V(.032f,-.064f,.09f),Seat11.Palm=>V(0,-.024f,.086f),
                Seat11.Knuckle=>V(.021f,-.027f,.114f),_=>V(.034f,-.009f,.171f)};
            var wrist=target-hand*(estimate*size);
            var initial=Bone11(20);
            if(firstPerson)
            {
                leftHand.Act11(wrist,size,hand,digits,mix);
                if(mix>.001f)leftHand.Correct11((target-Touch11(anchor,hand,size))*mix*mix);
            }
            else runner.ActLeft11(wrist,hand,digits,mix);
            HandTravel11=(initial-Bone11(20)).magnitude;
        }
        void Perform11(Vector3 spine)
        {
            float h=Holding10,t=studyTime;
            float size=firstPerson?(variant==1?1.78f:1.54f):1;
            float unit=firstPerson?1:variant==1?.547f:.593f;
            float width=firstPerson?Clamp(handLens.aspect/1.54f,.73f,1.04f):1;
            Vector3 Place(float x,float y,float z)=>firstPerson?V(x*width,y,z):
                spine+V(-.106f+x*.58f,.063f+y*.65f,.335f+(z-.842f)*.26f);
            var carry=gun.localPosition;
            var rot=gun.localRotation;
            var sc=gun.localScale.x;
            if(weapon==4)
            {
                float relay=Gate(.225f,.442f,.654f,.869f);
                float close=Gate(.455f,.51f,.567f,.648f);
                float dip=Peak(.444f,.496f,.56f);
                var cup=Quaternion.Euler(-12+16*close,37+9*dip,173-12*close);
                var socket=Place(-.246f,-.24f-.068f*dip,.971f);
                var receiving=carry+V(-.065f,-.201f,-.063f)*unit;
                var wanted=Vector3.Lerp(socket,receiving,Gate(.416f,.49f,.62f,.688f));
                Restage11(wanted,cup,Blend(Spread,Cup,close),Seat11.Palm,relay*h,size);
                Contact11=gun.position;
                return;
            }
            if(studyId==90){TraceKeris19(spine,size);return;}
            if(studyId==92){SummonPalm21(spine,size,width);return;}
            if(studyId==91){TurnDial20(spine,size,width);return;}
            if(firstPerson)rightHand.Uncurl11(Gate(.08f,.185f,.82f,.939f)*.66f);
            if(studyId is 1 or 22 or 38 or 47 or 65 or 72 or 75)
            {
                Cell11(spine,size,unit,width);
                return;
            }
            var cue=InspectCatalog.Get(studyId);
            var trick=Act;
            bool myth=studyGrade==6;
            var box=forms[weapon].mesh.bounds;
            // The receiver socket is near the visible side panel rather than
            // its origin. The piece travels with the receiver until unlatched.
            var peg=V(-Clamp(box.extents.x,.151f,.246f),.042f,box.center.z+.074f);
            if(studyId==85)peg=V(-.214f,.068f,.079f);
            if(studyId==89)peg=V(-.227f,.054f,.659f);
            if(studyId==24)peg=V(-.186f,-.114f,.481f);
            if(studyId==31)peg=V(-.209f,.185f,.49f);
            Vector3 dock=carry+rot*(peg*sc);
            Quaternion flush=rot*Quaternion.Euler(0,90,0);
            float reach=Gate(.066f,.202f,.797f,.935f)*h;
            float pull=Gate(.222f,.392f,.67f,.787f);
            float rise=Peak(.29f,.438f,.578f);
            float trickBeat=Peak(.441f,.536f,.646f);
            float fall=Peak(.57f,.693f,.801f);
            float s=cue.spin;
            float rhythm=Tau*cue.beat*(t-.28f);
            float pulse=Sin(rhythm)*pull;
            float lift=0,scale=.177f,action=trickBeat;
            float show=Gate(.085f,.185f,.803f,.885f);
            float spring=Peak(.195f,.248f,.341f)+Peak(.687f,.759f,.813f);
            float hit=0,free=0;
            float a=-.252f+.021f*s,b=.064f+.032f*rise,c=.814f;
            float pitch=-23,yaw=36,roll=121;
            float tip=7,spin=11*s,bank=16*s;
            var digits=Pinch;
            Seat11 seat=Seat11.Pin;
            Vector3 offset=V(0,-.252f,-.018f);
            // Contact object and hand separate only at release. A free object
            // has its own flight arc, the palm recoils and waits for the catch.
            switch(trick)
            {
                case Trick.Dragon:
                    pull=Gate(.199f,.346f,.735f,.817f);
                    scale=.225f;seat=Seat11.Palm;offset=V(0,-.45f,0);roll=167;
                    float uncoil=Ramp(.347f,.425f);
                    digits=Blend(new Digits11(.36f,.37f,.39f,.43f,.12f),Spread,uncoil);
                    pitch=-9+12*uncoil-25*Peak(.37f,.43f,.529f);yaw=46+15*uncoil;
                    a=-.274f+.077f*Peak(.368f,.444f,.525f);b=.02f+.104f*Peak(.34f,.423f,.488f);
                    c=.797f-.095f*rise;action=Ramp(.234f,.408f);spin=260*action;
                    show*=1-Ramp(.409f,.447f);lift=.115f*Ramp(.39f,.448f);
                    free=Gate(.425f,.55f,.671f,.807f);break;
                case Trick.Bow:
                    float draw=Gate(.243f,.507f,.578f,.716f);
                    float loose=Ramp(.509f,.549f);
                    pull=draw;scale=.176f;
                    a=firstPerson?-.362f:-.501f;b=firstPerson?.127f:.218f;c=firstPerson?.753f:.909f;
                    digits=Blend(Hook,Spread,loose);pitch=-18-12*draw;yaw=31;roll=106+33*loose;
                    bank=-75;tip=-12;spin=-13;action=draw;offset=V(.015f,-.244f,0);
                    show*=1-Ramp(.51f,.535f);free=Gate(.514f,.58f,.668f,.808f);
                    break;
                case Trick.Thunder:
                    hit=Hits11;pull=0;action=hit;
                    scale=firstPerson?.277f:.267f;seat=Seat11.Tip;offset=V(.02f,.02f,-.223f);
                    pitch=-22;yaw=36;roll=42-19*hit;
                    digits=Blend(new Digits11(.07f,.18f,.38f,.49f,.21f,.52f),Point,hit);
                    dock=carry+rot*(V(-.243f,.055f,.581f)*sc);break;
                case Trick.Tide:
                    pull=Gate(.172f,.306f,.72f,.833f);seat=Seat11.Palm;roll=175;
                    offset=V(0,-.243f,0);scale=.242f;
                    a=-.306f+.119f*Peak(.35f,.49f,.647f);b=.014f+.112f*Peak(.376f,.456f,.523f);
                    c=.764f+.052f*Cos(t*27);tip=6*Sin(t*31);bank=19*Sin(t*23);
                    pitch=-8+14*Peak(.339f,.39f,.439f)-19*Peak(.39f,.45f,.511f);yaw=48;
                    digits=Blend(Cup,Spread,Ramp(.386f,.46f));action=Ramp(.32f,.445f);
                    lift=.138f*Ramp(.432f,.492f);show*=1-Ramp(.447f,.484f);
                    free=Gate(.459f,.586f,.65f,.77f);break;
                case Trick.Plume:
                    pull=Gate(.183f,.307f,.716f,.81f);offset=V(0,-.39f,0);
                    scale=.276f;action=Gate(.407f,.465f,.479f,.533f);
                    float flick=Peak(.368f,.447f,.491f);
                    a=-.267f-.075f*flick+.068f*Peak(.462f,.57f,.653f);
                    b=.049f+.051f*flick+.034f*Cos(t*27);c=.79f-.108f*flick;
                    pitch=-31+21*flick;yaw=25+15*action;roll=106-19*flick;
                    float sweep=Gate(.493f,.577f,.65f,.746f);
                    a-=.062f*sweep;b-=.132f*sweep;
                    tip=-8;spin=14*Cos(23*t);bank=-58+78*Ramp(.377f,.458f)-53*sweep-40*Ramp(.62f,.746f);
                    digits=Blend(Pinch,Hook,.62f*action);break;
                case Trick.Chime:case Trick.Strike:case Trick.Pluck:case Trick.Scratch:case Trick.Snap:
                    seat=Seat11.Tip;digits=Point;pitch=-21;yaw=42;roll=52+17*pulse;
                    hit=trick switch{
                        Trick.Chime=>Beat11(.338f)+Beat11(.552f),
                        Trick.Strike=>Beat11(.305f)+Beat11(.43f)+Beat11(.558f),
                        Trick.Snap=>Gate(.38f,.522f,.539f,.614f),_=>Gate(.223f,.336f,.656f,.74f)};
                    scale=studyId==24?.315f:trick==Trick.Scratch?.256f:.204f;
                    if(trick==Trick.Chime){offset=V(-.279f,-.043f,-.214f);bank=19*hit;pull=.73f*pull;b=.143f;scale=.207f;}
                    else {offset=V(-.212f,-.025f,-.14f);pull=0;}
                    if(trick==Trick.Pluck)offset.y=.29f*pulse;
                    if(trick==Trick.Scratch)
                    {
                        float groove=.57f*Sin(rhythm)+.54f*Sin(2*rhythm)+1.1f;
                        offset.x=-.298f*Sin(groove);offset.y=.298f*Cos(groove);bank=groove*Rad2Deg;
                    }
                    if(trick==Trick.Snap)offset=V(.039f,.22f,-.128f);
                    action=hit;
                    break;
                case Trick.Shuttle:case Trick.Stamp:case Trick.Deal:case Trick.Turn:
                    scale=.204f;offset=V(-.201f,-.273f,0);
                    a+=.121f*pulse*(trick==Trick.Shuttle?1:.18f);b+=.085f*rise;
                    roll=88+35*fall;tip=trick==Trick.Stamp?-38*trickBeat:11;
                    spin=trick==Trick.Turn?360*s*Ramp(.345f,.643f):28*s*pulse;
                    if(trick==Trick.Deal){bank=12-64*rise+78*fall;lift=.154f*Flight11(.417f,.647f);spin+=360*Ramp(.413f,.653f);}
                    if(trick==Trick.Stamp){b-=.203f*trickBeat;roll-=36*trickBeat;}
                    break;
                case Trick.Spin:case Trick.Wind:case Trick.Serve:
                    seat=trick==Trick.Wind?Seat11.Pin:Seat11.Tip;
                    digits=seat==Seat11.Pin?Hook:Point;
                    offset=V(0,-.43f,0);roll=65;pitch=-53+11*fall;
                    a+=.102f*Sin(t*19);b=.178f+.035f*Cos(t*19);
                    tip=26+16*pulse;spin=720*s*Ramp(.285f,.684f);
                    if(trick==Trick.Wind){bank=49*pulse;offset=V(-.203f,-.19f,0);roll=98+42*pulse;}
                    if(trick==Trick.Serve)lift=.17f*Flight11(.38f,.609f);
                    action=Gate(.32f,.49f,.637f,.735f);break;
                case Trick.Fan:case Trick.Pinwheel:case Trick.Cast:case Trick.Plunge:
                    offset=V(0,-.366f,0);scale=.216f;roll=108+31*pulse;
                    pitch=-27;bank=-34+65*Ramp(.312f,.549f);spin=25*pulse;
                    action=Gate(.309f,.453f,.622f,.71f);
                    if(trick==Trick.Cast){a-=.144f*rise;lift=.196f*Flight11(.389f,.72f);}
                    if(trick==Trick.Plunge){b=.23f-.234f*trickBeat;tip=-51*trickBeat;}
                    break;
                case Trick.Shake:case Trick.Steam:case Trick.Pop:case Trick.Roast:
                    scale=.195f;seat=Seat11.Pin;digits=Hook;offset=V(-.057f,-.158f,0);
                    pitch=-34;roll=104+14*trickBeat;
                    if(trick==Trick.Shake){bank=35*pulse;b+=.092f*pulse;pitch+=18*pulse;}
                    if(trick==Trick.Steam){tip=-37*trickBeat;roll+=33*rise;b+=.078f*rise;}
                    if(trick==Trick.Pop){lift=.207f*Flight11(.376f,.674f);bank=360*Ramp(.369f,.686f);}
                    if(trick==Trick.Roast){bank=-79*rise;spin+=144*fall;b+=.109f*trickBeat;}
                    break;
                default:
                    seat=Seat11.Palm;digits=Cup;roll=168;pitch=-14;size*=1.02f;
                    offset=V(0,-.37f,0);scale=.205f;action=Gate(.302f,.491f,.581f,.721f);
                    switch(trick)
                    {
                        case Trick.Light:
                            lift=.186f*Flight11(.356f,.726f);spin=146*s*action;roll+=17*action;break;
                        case Trick.Koi:case Trick.Stalk:
                            a+=.117f*Sin(17*t);b=.06f+.062f*Sin(34*t);bank=23*Cos(17*t);yaw+=24*Cos(17*t);
                            offset.y=-.259f;scale=.243f;lift=trick==Trick.Koi?.158f*Flight11(.404f,.65f):0;break;
                        case Trick.Pitch:case Trick.Spark:case Trick.Skate:
                            lift=.179f*(Flight11(.301f,.483f)+Flight11(.483f,.702f));
                            if(trick==Trick.Skate){a+=.144f*Sin(22*t);lift*=.483f;}
                            spin=540*Ramp(.319f,.682f);pitch+=17*pulse;break;
                        case Trick.Bite:digits=Blend(Cup,Hook,trickBeat);b+=.108f*trickBeat;roll+=42*rise;break;
                        case Trick.Frost:bank=-98*rise;lift=.119f*action;tip=49*fall;break;
                        case Trick.Sweep:bank=360*Ramp(.32f,.676f);a-=.121f*rise;b+=.129f*trickBeat;break;
                        case Trick.Solar:lift=.216f*Flight11(.345f,.681f);tip=-34*rise;break;
                    }
                    break;
            }
            var palm=Quaternion.Euler(pitch,yaw,roll);
            var direction=Quaternion.Euler(tip,spin,bank);
            float span=scale*unit;
            var swing=Place(a,b,c);
            var position=Vector3.Lerp(dock,swing,pull)+V(-.034f,-.027f,-.091f)*(spring*unit);
            var baseRotation=Quaternion.Slerp(flush,direction,pull);
            if(trick==Trick.Chime)baseRotation*=Quaternion.Euler(0,0,bank);
            if(!firstPerson&&pull>0&&seat!=Seat11.Tip)
                baseRotation=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(0,168,0),pull)*baseRotation;
            if(trick==Trick.Turn||trick==Trick.Deal||trick==Trick.Pop||trick==Trick.Spin||trick==Trick.Serve)
            {
                // Preserve winding number on a full turn (slerp takes the short way).
                baseRotation=Quaternion.Slerp(flush,Quaternion.identity,pull)*Quaternion.Euler(tip*pull,spin,bank*pull);
            }
            Vector3 contact=position+baseRotation*(span*offset);
            if(seat==Seat11.Palm)
                contact=position+Vector3.down*(span*Abs(offset.y));
            if(seat==Seat11.Tip&&trick!=Trick.Spin&&trick!=Trick.Serve)
                contact+=V(-.136f,.046f,-.168f)*(unit*(1-hit));
            if(lift>0&&!myth)digits=Blend(digits,Spread,Clamp01(lift*12));
            if(free>0)
            {
                float summon=Peak(.532f,.623f,.756f);
                if(trick==Trick.Dragon)
                {
                    // Snatch the heat out of the air. Curl the little and ring fingers first.
                    contact=Vector3.Lerp(contact,Place(-.354f+.132f*summon,-.084f+.114f*summon,.787f),free);
                    digits=Blend(Spread,new Digits11(.72f,.79f,.86f,.91f,.67f),Ramp(.53f,.631f));
                    palm=Quaternion.Slerp(palm,Quaternion.Euler(-37,49,127-51*summon),free);
                }
                else if(trick==Trick.Bow)
                {
                    contact=Vector3.Lerp(contact,Place(-.387f+.079f*summon,-.065f-.066f*summon,.751f),free);
                    digits=Blend(Spread,new Digits11(.05f,.11f,.72f,.76f,.68f,.82f),free);
                    palm=Quaternion.Slerp(palm,Quaternion.Euler(-29,32+21*summon,19),free);
                }
                else
                {
                    contact=Vector3.Lerp(contact,Place(-.367f+.08f*Sin(26*t),-.132f+.062f*Cos(24*t),.854f),free);
                    digits=Blend(Spread,Cup,free*.6f);
                    palm=Quaternion.Slerp(palm,Quaternion.Euler(-14,59,159+34*Sin(t*19)),free);
                }
            }
            var prepared=Blend(Spread,digits,Gate(.115f,.207f,.806f,.88f));
            Restage11(contact,palm,prepared,seat,reach,size);
            var actual=Touch11(seat,palm,size);
            // Scratch along one physical groove. Rotate the disc, never the socket.
            if(trick==Trick.Scratch)baseRotation*=Quaternion.Euler(0,0,bank);
            float follow=seat==Seat11.Tip&&trick!=Trick.Spin&&trick!=Trick.Serve?0:pull;
            position+=(actual-contact)*follow*(1-free);
            position.y+=lift*unit;
            Contact11=chest.TransformPoint(position);
            if(attachment==null)
            {
                if(!Root.gameObject.activeInHierarchy)return;
                attachment=new InspectionProps11(chest,studyId,studyGrade);
            }
            var piece=attachment.Root;
            Show(piece,show>.002f);
            if(show>.002f)
            {
                piece.SetLocalPositionAndRotation(position,baseRotation);
                piece.localScale=Vector3.one*(span*show);
                attachment.Animate(t,action,t*InspectCatalog.TimeFor(studyId,studyGrade));
            }
        }
    }
}
