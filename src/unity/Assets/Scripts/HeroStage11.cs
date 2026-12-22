using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        enum Trick
        {
            Shuttle,Wind,Light,Pinwheel,Pluck,Stalk,Strike,Deal,Turn,Spin,
            Fan,Roast,Chime,Shake,Stamp,Pop,Steam,Spark,Bite,Scratch,
            Skate,Plunge,Pitch,Serve,Snap,Frost,Sweep,Cast,Koi,Solar,
            Relay,Dragon,Bow,Thunder,Tide,Plume
        }
        // Choose by receiver. A bell is struck, a record can be scratched
        // and a battery can be removed and inverted before re-insertion.
        Trick Act=>studyId switch
        {
            1 or 47 or 65=>Trick.Shuttle, 2 or 27 or 61 or 64=>Trick.Wind,
            3 or 36 or 68=>Trick.Light, 4 or 32 or 76 or 82=>Trick.Pinwheel,
            5 or 38 or 63 or 77=>Trick.Pluck, 6 or 26=>Trick.Stalk,
            7 or 13 or 78=>Trick.Strike, 8 or 30 or 72=>Trick.Deal,
            9 or 35 or 41 or 42 or 71=>Trick.Turn, 10 or 22 or 50 or 67=>Trick.Spin,
            11 or 39 or 66=>Trick.Fan, 12 or 81=>Trick.Roast,
            31 or 40 or 80=>Trick.Chime, 14 or 45 or 69=>Trick.Shake,
            15 or 75 or 79=>Trick.Stamp, 16 or 28 or 73=>Trick.Pop,
            17 or 70=>Trick.Steam,18 or 62=>Trick.Spark,19 or 21=>Trick.Bite,
            20 or 24=>Trick.Scratch,23 or 46=>Trick.Skate,25=>Trick.Plunge,
            29=>Trick.Pitch,37 or 43=>Trick.Serve,33 or 74=>Trick.Snap,
            34=>Trick.Frost,44=>Trick.Sweep,48=>Trick.Cast,49=>Trick.Koi,
            83=>Trick.Solar,85=>Trick.Dragon,86=>Trick.Bow,87=>Trick.Thunder,
            88=>Trick.Tide,89=>Trick.Plume,_=>Trick.Relay
        };
        int studyGrade;
        InspectionProps11 attachment;
        internal Vector3? Contact11 { get; private set; }
        internal float HandTravel11 { get; private set; }
        void Release11()
        {
            if(studyId!=0&&fresh)
            {
                fresh.localPosition=studyId==92?V(-.004f,-.189f,.286f):
                    studyId==91?V(-.008f,-.218f,.469f):V(-.052f,-.123f,.222f);
                fresh.localRotation=Quaternion.Euler(-4,0,-7);
            }
            Contact11=null;HandTravel11=0;
            if(attachment==null)return;
            Show(attachment.Root,false);
            attachment.Dispose();attachment=null;
        }
        float Ramp(float from,float until)=>Smooth(from,until,studyTime);
        float Gate(float a,float b,float c,float d)=>Ramp(a,b)*(1-Ramp(c,d));
        float Peak(float a,float b,float c)=>Arc10(studyTime,a,b,c);
        float Beat11(float t)=>Peak(t-.054f,t,t+.066f);
        float Hits11=>Beat11(.255f)+Beat11(.39f)+Peak(.451f,.505f,.532f)+Peak(.535f,.565f,.642f);
        float Handover11=>Gate(.293f,.487f,.62f,.79f);
        float Flight11(float a,float b)
        {
            float u=InverseLerp(a,b,studyTime);
            return 4*u*(1-u);
        }
        // Kept separate from the attachment path. The right hand carries the
        // weapon's mass even while the support hand is in free flight.
        void Direct11(ref Presentation10 p)
        {
            float t=studyTime,w=Gate(.2f,.385f,.685f,.828f),snap=Peak(.46f,.535f,.635f);
            float catchBeat=Peak(.713f,.792f,.85f);
            float draw=Gate(.238f,.507f,.515f,.565f);
            float kick=Peak(.509f,.544f,.631f);
            var cue=InspectCatalog.Get(studyId);
            float sign=cue.spin;
            float coil=Sin(Tau*t*cue.beat)*w;
            float early=Peak(.065f,.172f,.294f),late=Peak(.726f,.849f,.965f);
            if(Act==Trick.Relay)
            {
                p.loft=(Flight11(.293f,.487f)*(.81f+.045f*(cue.accent%5))+Flight11(.62f,.79f)*(.7f+.12f*cue.beat));
                p.open=Gate(.24f,.305f,.765f,.84f);
                p.turn=sign*(360*Ramp(.29f,.489f)+(studyId==59||studyId==54?720:360)*Ramp(.616f,.797f));
                p.rise=.036f-.084f*(Beat11(.486f)+Beat11(.79f))-.038f*Beat11(.273f);
                p.slide=.109f-.41f*Handover11;
                return;
            }
            float x=.192f*w,y=-.018f*w,z=0,yaw=0,pitch=0,roll=0;
            switch(Act)
            {
                case Trick.Dragon:
                    x=.243f*Gate(.19f,.365f,.675f,.84f);y=-.065f*w+.077f*Peak(.57f,.675f,.78f);
                    pitch=-25*w+36*Peak(.492f,.572f,.7f);yaw=17*w;roll=-11*w;
                    z=-.137f*Peak(.141f,.237f,.354f);break;
                case Trick.Bow:
                    x=.235f*draw+.104f*w-.09f*kick;y=.029f*draw-.082f*kick;
                    pitch=-22*draw+13*kick;yaw=8*draw-12*kick;roll=-26*draw+18*kick;
                    z=.152f*draw-.127f*kick;break;
                case Trick.Thunder:
                    x=.069f*w+.032f*Hits11;y=-.033f*Hits11;
                    pitch=-5*w+9*Hits11;yaw=-9*w;roll=-16*w+15*Hits11;
                    z=.08f*Hits11-.087f*w;break;
                case Trick.Tide:
                    x=.225f*w;y=-.06f*w+.058f*Peak(.477f,.54f,.617f);
                    yaw=22*w;pitch=13*w-25*Peak(.39f,.467f,.56f);roll=18*w;z=.104f*w;break;
                case Trick.Plume:
                    x=.303f*w;y=-.054f*w;pitch=-29*w+10*snap;yaw=16*w;roll=24*w;
                    z=.035f*w;break;
                case Trick.Turn: case Trick.Shuttle: case Trick.Stamp: case Trick.Deal:
                    pitch=-28*w+12*catchBeat;yaw=12*w;roll=14*sign*w;x+=.058f*w;break;
                case Trick.Pluck:case Trick.Chime:case Trick.Scratch:case Trick.Snap:case Trick.Strike:
                    x=.022f*w;z=-.116f*w;roll=-22*w+11*snap;yaw=-9*w;pitch=-5*w+8*snap;break;
                case Trick.Shake:case Trick.Steam:case Trick.Roast:case Trick.Pop:
                    pitch=14*w-28*snap;roll=sign*(24*w-16*snap);x+=.056f*w;y=.04f*coil;break;
                case Trick.Light:case Trick.Koi:case Trick.Cast:case Trick.Solar:
                    pitch=16*w-19*Peak(.51f,.636f,.761f);roll=sign*15*w;x+=.051f*w;y=-.058f*w;break;
                case Trick.Wind:case Trick.Spin:case Trick.Pinwheel:case Trick.Fan:
                    pitch=-17*w+6*coil;roll=31*w-14*snap;yaw=17*w;break;
                default:pitch=-18*w+13*coil;roll=12*sign*w;yaw=14*snap;break;
            }
            // Read the silhouette: tip up to pull a card, lean in to strike a dial,
            // rotate the feed down for a cell, or roll the rail away for the bow.
            float entrance=Gate(.029f,.123f,.176f,.307f);
            if(Act is Trick.Scratch or Trick.Strike or Trick.Thunder or Trick.Chime or Trick.Snap)
            {yaw-=15*entrance;roll-=35*entrance;z-=.091f*entrance;}
            else if(Act is Trick.Bow or Trick.Light or Trick.Koi or Trick.Steam)
            {pitch+=27*entrance;roll-=14*entrance;y+=.055f*entrance;}
            else if(Act is Trick.Shuttle or Trick.Spin or Trick.Deal or Trick.Plume or Trick.Dragon)
            {pitch-=24*entrance;roll+=31*entrance;yaw+=13*entrance;}
            p.slide+=x+.034f*sign*early-.04f*late;
            p.rise+=y-.045f*catchBeat;
            p.depth+=z+.071f*early;
            p.pitch=Clamp(p.pitch+pitch+7*sign*early-9*late,-43f,29f);
            p.roll=Clamp(p.roll+roll+sign*(19*early-27*late),-51,57);
            p.yaw=Clamp(p.yaw+yaw+9*early-7*late,-94,-46);
            p.open=0;p.reach=.025f;
        }
        void Transfer11(ref Vector3 point,Vector3 spine)
        {
            if(weapon!=4)return;
            float f=Handover11;
            if(firstPerson)point.x=.241f-.49f*f;
            else point.x=spine.x+(.185f-.37f*f)*(variant==1?.94f:1);
        }
    }
}
