using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    // A quiet, local foley bus. Notes follow animation progress, not the game
    // clock, and no delayed PlayScheduled calls can leak into the next action.
    internal sealed class InspectionAudio10 : System.IDisposable
    {
        enum Voice { Cloth, Latch, Ratchet, Release, Catch, Bell, Wood, Reed, String, Pulse, Pluck,
            Glass, Brass, Wave, Skin, Ember, Foam, Spark, Wind,
            Finger, Sleeve, Steel, Slide, Lock, Toss, Flick, Swell, Weight,
            Growl, Bow, Twang, Ice, Taiko, Thunder, Surf, Song, Fan, SunSeal21, SunFlight21, SunFall21, Count }
        readonly struct Phrase
        {
            internal readonly Voice voice;
            internal readonly int key;
            internal readonly string music;
            internal Phrase(Voice v,int n,string score){voice=v;key=n;music=score;}
        }
        // Authored phrases on a two-octave pentatonic scale. Dots are rests.
        // Each row follows the same numbered receiver as the inspection score.
        static readonly Phrase[] phrases={
            default,
            new(Voice.Bell,-2,"1.4..1.6"),new(Voice.String,-4,"45321.31"),
            new(Voice.Wood,2,"1.35.61"),new(Voice.Reed,0,"1..24.5"),
            new(Voice.Brass,-3,"1.135.43"),new(Voice.Pluck,-7,"3..2.1"),
            new(Voice.Skin,-2,"11.4.1"),new(Voice.Pulse,2,"113.66"),
            new(Voice.Glass,0,"1.35.36"),new(Voice.Wood,-5,"1232345"),
            // Fans, drums, steam and fireworks
            new(Voice.Reed,0,"55432.1"),new(Voice.Wood,3,"12354.1"),
            new(Voice.Skin,-4,"1.1..5"),new(Voice.Wave,-2,"3.451.3"),
            new(Voice.Bell,-5,"6.1.51"),new(Voice.Wood,5,"23.4.6"),
            new(Voice.Reed,-4,"1..34.6"),new(Voice.Brass,0,"1.3.566"),
            new(Voice.Skin,1,"114..2.1"),new(Voice.String,-4,"135.531"),
            // Rhythmic and rapid
            new(Voice.Wood,3,"14.41.64"),new(Voice.Pulse,-5,"1.12356"),
            new(Voice.Pluck,-3,"131.42.6"),new(Voice.Brass,-6,"1.1.42.3"),
            new(Voice.Reed,2,"6.51.4"),new(Voice.Pluck,-5,"2.13..2"),
            new(Voice.String,-7,"1324356"),new(Voice.Foam,0,"123.5.6"),
            new(Voice.Glass,-2,"1..6.1"),new(Voice.Pulse,-2,"33.1.6"),
            // Optics
            new(Voice.Bell,-6,"1...6.4"),new(Voice.Pluck,0,"2121.65"),
            new(Voice.Glass,-4,"56..3.1"),new(Voice.Glass,3,"1.356.5"),
            new(Voice.Bell,-1,"14..25"),new(Voice.Reed,-1,"2..346"),
            new(Voice.Pulse,4,"2.2..6"),new(Voice.Wave,-3,"31.431.6"),
            new(Voice.String,1,"1.236.5"),new(Voice.Wood,0,"1414.56"),
            // Banks and rebounds
            new(Voice.Wood,-2,"241.42"),new(Voice.Pluck,-2,"123.456"),
            new(Voice.Reed,-3,"15.41.5"),new(Voice.String,-5,"6.453.2"),
            new(Voice.Wave,0,"6.54321"),new(Voice.Wood,4,"6..4.2"),
            new(Voice.Bell,-3,"55..3.1"),new(Voice.String,0,"1..456"),
            new(Voice.Glass,-3,"14.24.6"),new(Voice.Pulse,-1,"234.321"),
            // Throwables
            new(Voice.Brass,-6,"1.4.56"),new(Voice.Foam,2,"5.4.2.1"),
            new(Voice.Pluck,1,"12356.3"),new(Voice.Wood,1,"1.55.21"),
            new(Voice.Skin,-5,"4.3..1"),new(Voice.Reed,-6,"23..5.3"),
            new(Voice.Bell,1,"13.31.6"),new(Voice.String,-2,"243.546"),
            new(Voice.Wood,4,"212.564"),new(Voice.Wave,-2,"1..23.6"),
            // Gadgets
            new(Voice.String,-1,"12.43.5"),new(Voice.Foam,-2,"1.6.3.5"),
            new(Voice.Reed,2,"35..53"),new(Voice.Pluck,-5,"42..131"),
            new(Voice.Bell,-2,"22..46"),new(Voice.Wood,-1,"1.345.6"),
            new(Voice.Pulse,1,"41.41.6"),new(Voice.Glass,-2,"3.5.21"),
            new(Voice.Foam,3,"2.456.5"),new(Voice.Skin,-3,"41.5.21"),
            // Temperature and classics
            new(Voice.Glass,1,"16.16.4"),new(Voice.Pulse,-3,"23.45.6"),
            new(Voice.Foam,1,"13.546"),new(Voice.Bell,-4,"4..23.5"),
            new(Voice.Wood,-4,"11..6.3"),new(Voice.String,2,"123.654"),
            new(Voice.Wave,-1,"2.4.2.65"),new(Voice.Reed,-2,"15.15.3"),
            new(Voice.Pluck,0,"23.56.1"),new(Voice.Bell,0,"2.1...6"),
            new(Voice.Brass,-2,"1.13.54"),new(Voice.Reed,0,"2345.31"),
            new(Voice.Bell,0,"14..36.7"),new(Voice.Wood,-3,"23.4.51"),
            // The mythics each carry an introduction, refrain and release.
            new(Voice.Brass,-6,"1..2.4..3.21.4..5..64.5..3.1"),
            new(Voice.Glass,-4,"5...8.7..54..2...4.57..8.6..4"),
            new(Voice.Skin,-1,"1...4.1.13...41.1.2..1.4...1"),
            new(Voice.Wave,-5,"1...3..5.65..3.4...2..5.31..1"),
            new(Voice.String,-5,"13..5.65.3..2.46..876.5.3..16"),
            new(Voice.Pluck,-4,"1..3.5...6..7.6...5.3..2.1"),
            new(Voice.Bell,-7,"1...3.4..5...7.8.....4...21"),
            new(Voice.Glass,-1,"") // HR-092 follows the five casts directly.
        };
        static readonly int[] scale={0,2,4,7,9,12,14,16};
        readonly struct Note
        {
            internal readonly float at,tone,gain,pan;
            internal readonly Voice voice;
            internal Note(float t,Voice v,float pitch,float vol,float side)
            {at=t;voice=v;tone=pitch;gain=vol;pan=side;}
        }
        readonly List<Note> score=new List<Note>(64);
        readonly AudioSource[] voices=new AudioSource[12];
        readonly AudioClip[] tones=new AudioClip[(int)Voice.Count];
        readonly GameObject bus;
        int position,next;
        internal InspectionAudio10(Transform parent)
        {
            bus=Art.Group(parent,"Weapon inspection").gameObject;
            for(int i=0;i<voices.Length;i++)
            {
                var a=voices[i]=bus.AddComponent<AudioSource>();
                a.loop=a.playOnAwake=false;a.priority=118;a.spatialBlend=a.dopplerLevel=0;
            }
        }
        internal void Stop()
        {
            foreach(var a in voices)if(a&&a.isPlaying)a.Stop();
            score.Clear();position=next=0;
        }
        public void Dispose()
        {
            Stop();
            if(bus)Object.Destroy(bus);
            foreach(var clip in tones)if(clip)Object.Destroy(clip);
        }
        void Cue(float offset,Voice voice,float semitones,float gain,float pan=0)
        {
            float pitch=Mathf.Clamp(Mathf.Pow(2,semitones/12f),.52f,2.8f);
            if(voice==Voice.Cloth||voice==Voice.Wind)gain*=.41f;
            if(voice==Voice.Spark||voice==Voice.Ember)gain*=.63f;
            if(voice==Voice.Sleeve||voice==Voice.Finger)gain*=.8f;
            // Build only this weapon's voices on first use, before playback.
            // In particular, inspecting a pistol need not synthesize a whale.
            if(!tones[(int)voice])tones[(int)voice]=Synthesize(voice);
            score.Add(new Note(offset,voice,pitch,gain,pan));
        }
        internal void Begin(int id,int grade)
        {
            Stop();
            if(id<1||id>Arsenal.Total)return;
            var p=phrases[id];
            var route=InspectCatalog.Get(id);
            float hand=.21f*route.spin;
            float accent=p.key*.37f;
            bool myth=grade==6;
            Cue(0,Voice.Cloth,accent,.245f,.23f);
            Cue(myth?.061f:.104f,id==90?Voice.Flick:Voice.Latch,accent,.135f,.15f);
            if(myth)Mythic(id);
            else Handle(id,grade,route,accent);
            Cue(myth?.918f:.875f,Voice.Sleeve,accent-2,.108f,-.13f);
            Cue(myth?.96f:.919f,Voice.Catch,accent,.146f,.22f);

            // Give the hands the foreground. The old tunes now leave negative
            // space around the strikes, bow release, breach and fan snap.
            float left=myth?.108f:.184f;
            float span=myth?.758f:.594f;
            for(int i=0;i<p.music.Length;i++)
            {
                int d=p.music[i]-'1';
                if(d<0)continue;
                float at=left+span*i/(p.music.Length-1);
                if(id==87&&at>.2f&&at<.72f)continue;
                float gain=(i==0||i==p.music.Length-1?.119f:.088f)*(.75f+.045f*grade);
                if(myth&&at>.406f&&at<.718f)gain*=.34f;
                else if(!myth&&Mathf.Abs(at-.53f)<.045f)gain*=.52f;
                Cue(at,p.voice,p.key+scale[d],gain,i%2==0?hand:-hand);
            }
            if(!myth&&grade>=4)
            {
                Cue(.165f,Voice.String,p.key-5,.059f,-hand);
                Cue(.658f,Voice.Glass,p.key+7,.065f,hand);
            }
            if(!myth&&grade==5)
            {
                Cue(.382f,Voice.Swell,accent+3,.098f,hand);
                Cue(.711f,p.voice,p.key,.073f,-hand);
                Cue(.745f,Voice.Bell,p.key+12,.064f,hand);
            }
            score.Sort((a,b)=>a.at.CompareTo(b.at));
            Tick(0);
        }

        void Handle(int id,int grade,InspectProfile route,float key)
        {
            float side=.21f*route.spin;
            if(Arsenal.IsThrow(id))
            {
                // Two transfers. The object leaves the right palm, crosses
                // left, and is caught back in the original hand on the beat.
                Cue(.229f,Voice.Sleeve,3+key,.1f,.25f);
                Cue(.292f,Voice.Flick,key,.151f,.21f);
                Cue(.304f,Voice.Toss,key-3,.117f,-.14f);
                Cue(.487f,Voice.Finger,key-4,.253f,-.38f);
                Cue(.498f,phrases[id].voice,key+7,.096f,-.38f);
                Cue(.601f,Voice.Sleeve,key+4,.103f,-.31f);
                Cue(.62f,Voice.Toss,key+2,.139f,.06f);
                Cue(.79f,Voice.Catch,key,.211f,.25f);
                Cue(.806f,Voice.Finger,key-1,.142f,.23f);
                return;
            }
            // Each family has a different material and travelling resonance.
            float strength=.89f+.021f*grade;
            Cue(.135f,Voice.Sleeve,key+3,.09f,-.3f);
            Cue(.211f,Voice.Finger,key,.19f,-.19f);
            switch(route.motif)
            {
                case Motif10.Fan:case Motif10.Wing:case Motif10.Petal:
                case Motif10.Kite:case Motif10.Tickets:case Motif10.Veil:
                    Cue(.315f,Voice.Flick,key+4,.163f,-.19f);
                    Cue(.475f,Voice.Toss,key,.095f,-.34f);
                    Cue(.519f,Voice.Fan,key,.216f,-side);
                    Cue(.602f,Voice.Sleeve,key-5,.113f,side);
                    Cue(.747f,Voice.Fan,key-4,.122f,.05f);
                    break;
                case Motif10.Disc:case Motif10.Drill:case Motif10.Reel:
                case Motif10.Radar:case Motif10.Twist:case Motif10.Spiral:
                case Motif10.Loop:case Motif10.Clock:case Motif10.Thread:
                    Cue(.303f,Voice.Slide,key,.14f,-.28f);
                    Cue(.345f,Voice.Steel,key,.12f,-.31f);
                    Cue(.471f,Voice.Ratchet,key-4,.11f,-.34f);
                    Cue(.518f,Voice.Ratchet,key+3,.12f,side);
                    Cue(.556f,Voice.Twang,key+3,.104f,-side);
                    Cue(.74f,Voice.Latch,key-3,.135f,.05f);
                    break;
                case Motif10.Drum:case Motif10.Bounce:case Motif10.Pop:
                case Motif10.Press:case Motif10.Shock:case Motif10.Step:
                case Motif10.Bite:case Motif10.Spring:case Motif10.Thorn:
                    Cue(.318f,Voice.Catch,key-2,.135f,-.22f);
                    Cue(.408f,Voice.Toss,key+2,.091f,-.31f);
                    Cue(.496f,Voice.Wood,key+5,.126f,side);
                    Cue(.544f,route.motif==Motif10.Drum?Voice.Taiko:Voice.Skin,key,.188f);
                    Cue(.591f,Voice.Finger,key+2,.107f,-side);
                    Cue(.759f,Voice.Slide,key,.127f,.08f);
                    break;
                case Motif10.Frost:case Motif10.Bell:case Motif10.Fracture:
                case Motif10.Lantern:case Motif10.Iris:case Motif10.Moon:
                case Motif10.Orb:case Motif10.Solar:case Motif10.Tile:
                    Cue(.317f,Voice.Steel,key-4,.173f,-.21f);
                    Cue(.348f,Voice.Slide,key,.091f,-.26f);
                    Cue(.512f,Voice.Flick,key,.156f,-.28f);
                    Cue(.531f,route.motif==Motif10.Frost||route.motif==Motif10.Fracture?
                        Voice.Ice:Voice.Glass,phrases[id].key,.155f,-side);
                    Cue(.568f,Voice.Bell,phrases[id].key+7,.085f,side);
                    Cue(.757f,Voice.Steel,key+4,.123f,.12f);
                    break;
                case Motif10.Bubble:case Motif10.Fish:case Motif10.Fall:
                case Motif10.Jelly:case Motif10.Steam:case Motif10.Pair:
                    Cue(.317f,Voice.Release,key,.138f,-.31f);
                    Cue(.355f,Voice.Foam,key-4,.128f,-.37f);
                    Cue(.49f,Voice.Surf,key+8,.125f,-side);
                    Cue(.524f,Voice.Foam,key,.156f,-.33f);
                    Cue(.553f,Voice.Foam,key+7,.101f,-.22f);
                    Cue(.605f,Voice.Foam,key-2,.094f,side);
                    Cue(.76f,Voice.Catch,key+4,.11f,.15f);
                    break;
                default:
                    Cue(.306f,Voice.Slide,key,.13f,-.22f);
                    Cue(.344f,Voice.Latch,key,.141f,-.28f);
                    Cue(.492f,Voice.Toss,key+3,.096f,-.25f);
                    Cue(.534f,Voice.Flick,key,.168f,-.14f);
                    Cue(.551f,phrases[id].voice,phrases[id].key-5,.123f*strength,side);
                    Cue(.736f,Voice.Slide,key-2,.134f,.12f);
                    break;
            }
            Cue(.783f,Voice.Finger,key+4,.16f,.08f);
            Cue(.83f,Voice.Lock,key,.156f,.15f);
        }

        void Mythic(int id)
        {
            switch(id)
            {
                case 85:
                    // The bead starts small in the left palm. A throat opens
                    // below it, then the dragon passes left to right and dives.
                    Cue(.172f,Voice.Sleeve,-3,.112f,-.28f);
                    Cue(.223f,Voice.Finger,-1,.186f,-.22f);
                    Cue(.268f,Voice.Slide,-5,.143f,-.26f);
                    Cue(.298f,Voice.Steel,-4,.175f,-.34f);
                    Cue(.324f,Voice.Ember,-4,.218f,-.38f);
                    Cue(.404f,Voice.Flick,1,.133f,-.32f);
                    Cue(.42f,Voice.Bell,-6,.157f,-.29f);
                    Cue(.425f,Voice.Skin,-8,.161f,-.18f);
                    Cue(.49f,Voice.Swell,-3,.177f,-.26f);
                    Cue(.554f,Voice.Growl,0,.264f,-.12f);
                    Cue(.56f,Voice.Weight,-1,.252f);
                    Cue(.58f,Voice.Ember,5,.223f,.21f);
                    Cue(.609f,Voice.Brass,-6,.126f,.3f);
                    Cue(.651f,Voice.Toss,-8,.153f,.36f);
                    Cue(.68f,Voice.Taiko,-4,.223f,.16f);
                    Cue(.686f,Voice.Lock,-6,.18f,.16f);
                    Cue(.71f,Voice.Ember,3,.179f,.12f);
                    Cue(.823f,Voice.Steel,-7,.095f,.15f);
                    break;
                case 86:
                    // Unwind, draw, release, then scatter short shards into
                    // alternating ears. Leave space before the distant answer.
                    Cue(.188f,Voice.Ice,-5,.094f,.22f);
                    Cue(.245f,Voice.Finger,4,.155f,-.19f);
                    Cue(.26f,Voice.Bow,0,.149f,-.27f);
                    Cue(.339f,Voice.Slide,-7,.084f,-.36f);
                    Cue(.394f,Voice.String,-4,.085f,-.29f);
                    Cue(.453f,Voice.Swell,-2,.128f,-.31f);
                    Cue(.515f,Voice.Twang,1,.243f,-.36f);
                    Cue(.516f,Voice.Toss,2,.188f,-.14f);
                    Cue(.54f,Voice.Ice,0,.261f,.1f);
                    Cue(.544f,Voice.Weight,4,.195f);
                    Cue(.561f,Voice.Ice,5,.148f,.39f);
                    Cue(.593f,Voice.Ice,-4,.121f,-.43f);
                    Cue(.649f,Voice.Glass,8,.111f,.44f);
                    Cue(.677f,Voice.Glass,3,.088f,-.42f);
                    Cue(.731f,Voice.Wind,-4,.21f);
                    Cue(.766f,Voice.Sleeve,1,.111f,-.18f);
                    Cue(.818f,Voice.Steel,-4,.135f,.09f);
                    break;
                case 87:
                    // Four physical drum contacts, with contracting intervals.
                    Strike(.255f,-1,.20f,-.27f);
                    Strike(.39f,4,.20f,.16f);
                    Strike(.505f,6,.22f,-.19f);
                    Strike(.565f,-3,.294f,.04f);
                    Cue(.458f,Voice.Spark,-4,.139f,.24f);
                    Cue(.565f,Voice.Thunder,0,.266f);
                    Cue(.587f,Voice.Spark,4,.177f,-.43f);
                    Cue(.635f,Voice.Thunder,5,.149f,.34f);
                    Cue(.71f,Voice.Taiko,-3,.105f,-.29f);
                    Cue(.785f,Voice.Sleeve,-3,.11f,-.26f);
                    Cue(.822f,Voice.Lock,-4,.142f,.15f);
                    break;
                case 88:
                    // Rising bubble, arching song, a broad wash as the head
                    // breaks water and a smaller splash from the tail.
                    Cue(.183f,Voice.Sleeve,1,.099f,-.33f);
                    Cue(.244f,Voice.Foam,3,.092f,.14f);
                    Cue(.282f,Voice.Foam,7,.093f,-.19f);
                    Cue(.31f,Voice.Finger,-1,.121f,-.24f);
                    Cue(.312f,Voice.Foam,-5,.199f,-.31f);
                    Cue(.371f,Voice.Wave,-5,.088f,-.36f);
                    Cue(.437f,Voice.Toss,-5,.129f,-.33f);
                    Cue(.455f,Voice.Foam,5,.141f,-.31f);
                    Cue(.494f,Voice.Swell,-6,.132f,-.14f);
                    Cue(.557f,Voice.Song,0,.196f,-.08f);
                    Cue(.57f,Voice.Surf,-4,.24f,-.17f);
                    Cue(.574f,Voice.Weight,-2,.187f);
                    Cue(.586f,Voice.Surf,1,.14f,.31f);
                    Cue(.66f,Voice.Song,7,.096f,.34f);
                    Cue(.7f,Voice.Surf,-7,.21f,.26f);
                    Cue(.716f,Voice.Surf,5,.114f,-.39f);
                    Cue(.749f,Voice.Foam,-4,.118f,-.19f);
                    Cue(.762f,Voice.Foam,3,.079f,.16f);
                    Cue(.833f,Voice.Finger,0,.143f,.16f);
                    break;
                case 92:
                    PalmOfApollo21();
                    break;
                case 91:
                    Cue(.128f,Voice.Steel,3,.125f,.17f);
                    Cue(.212f,Voice.Finger,2,.142f,-.1f);
                    for(int n=0;n<6;n++){
                        Cue(.219f+.024f*n,Voice.Ratchet,n-3,.113f,-.09f-.04f*n);
                        Cue(.221f+.024f*n,Voice.Glass,scale[n]-5,.081f,-.09f-.04f*n);
                    }
                    Cue(.359f,Voice.Lock,6,.148f,-.28f);
                    Cue(.389f,Voice.Toss,-4,.18f,-.24f);
                    Cue(.428f,Voice.Swell,-2,.125f,-.24f);
                    Cue(.465f,Voice.Brass,-6,.136f,.08f);
                    for(int n=0;n<8;n++)
                        Cue(.471f+n*.026f,Voice.Pluck,scale[n]-4,.108f,.33f*Mathf.Cos(.91f*n));
                    Cue(.652f,Voice.Weight,3,.178f,.01f);
                    Cue(.658f,Voice.Spark,7,.208f,.25f);
                    Cue(.732f,Voice.Wind,-5,.195f,-.12f);
                    Cue(.781f,Voice.Slide,.5f,.104f,.15f);
                    Cue(.792f,Voice.Steel,-2,.216f,.11f);
                    Cue(.837f,Voice.Lock,2,.127f,.13f);
                    break;
                case 90:
                    // Turn the blade to the light, trace the ridge, then open
                    // the palm. The bright return lands on the guard, not a shot.
                    Cue(.121f,Voice.Sleeve,-3,.14f,.23f);
                    Cue(.166f,Voice.Steel,3,.182f,.13f);
                    Cue(.224f,Voice.Finger,2,.162f,.07f);
                    for(int n=0;n<5;n++)
                        Cue(.237f+n*.034f,Voice.Glass,scale[n+1]-4,.094f,.11f-n*.12f);
                    Cue(.366f,Voice.Slide,-4,.1f,-.24f);
                    Cue(.391f,Voice.Foam,1,.16f,-.38f);
                    Cue(.426f,Voice.Swell,1,.167f,-.23f);
                    Cue(.462f,Voice.Surf,4,.146f,-.22f);
                    Cue(.48f,Voice.Weight,3,.131f,-.15f);
                    Cue(.509f,Voice.Reed,3,.135f,-.04f);
                    Cue(.568f,Voice.Flick,-6,.096f,.12f);
                    Cue(.624f,Voice.Reed,8,.126f,.25f);
                    Cue(.678f,Voice.Wind,4,.23f,.08f);
                    Cue(.709f,Voice.Foam,6,.138f,-.22f);
                    Cue(.735f,Voice.Bell,8,.14f,-.31f);
                    Cue(.787f,Voice.String,3,.15f,.05f);
                    Cue(.836f,Voice.Steel,1,.197f,.22f);
                    Cue(.864f,Voice.Flick,4,.134f,.23f);
                    break;
                case 89:
                    Cue(.213f,Voice.Sleeve,-5,.103f,-.2f);
                    Cue(.275f,Voice.Finger,3,.151f,-.26f);
                    Cue(.3f,Voice.Steel,1,.168f,-.31f);
                    Cue(.316f,Voice.Sleeve,-7,.113f,-.39f);
                    Cue(.423f,Voice.Toss,4,.143f,-.35f);
                    Cue(.43f,Voice.Flick,1,.179f,-.27f);
                    Cue(.47f,Voice.Fan,-2,.243f,-.3f);
                    Cue(.482f,Voice.Fan,3,.152f,.29f);
                    for(int i=0;i<8;i++)Cue(.47f+i*.0135f,Voice.Pluck,scale[i]-5,.129f,(i-3.5f)*.14f);
                    Cue(.564f,Voice.Weight,7,.177f);
                    Cue(.568f,Voice.Bell,7,.115f,.35f);
                    Cue(.617f,Voice.Reed,-5,.118f,-.12f);
                    Cue(.665f,Voice.Toss,-3,.124f,.2f);
                    Cue(.68f,Voice.Fan,-7,.187f,.25f);
                    Cue(.696f,Voice.Lock,4,.136f,.07f);
                    Cue(.76f,Voice.Sleeve,-1,.109f,-.21f);
                    Cue(.803f,Voice.Steel,-3,.117f,.13f);
                    break;
            }
        }
        void PalmOfApollo21()
        {
            // Keep cues in the same seconds as the palm tableau. All cues
            // still go through the cancellable inspection bus.
            float span=InspectCatalog.TimeFor(92,6);
            void At(float sec,Voice sound,float key,float gain,float pan=0)
                =>Cue(sec/span,sound,key,gain,pan);
            At(1.12f,Voice.Steel,2,.133f,.19f);
            At(1.25f,Voice.Swell,0,.151f,-.12f);
            At(1.8f,Voice.Finger,1,.157f,-.27f);
            At(1.8f,Voice.SunSeal21,0,.203f,-.22f);
            At(2.04f,Voice.Ember,-4,.136f,-.18f);
            for(int i=0;i<5;i++)
            {
                float glint=PalmTiming21.Glint(i);
                float cast=PalmTiming21.Cast(i);
                float land=cast+PalmTiming21.Flight;
                float side=-.37f+.092f*i;
                At(glint,Voice.Glass,scale[i+1],.114f,side);
                At(glint,Voice.Spark,3+i,.083f,side);
                At(cast-.16f,Voice.Toss,5,.113f,side);
                At(cast,Voice.SunFlight21,i*.35f,.19f+.009f*i,side);
                At(land,Voice.SunFall21,2-i,.215f+.012f*i,-.11f);
                At(land+.045f,Voice.Bell,scale[4-i]-5,.078f,-.16f);
            }
            At(8.88f,Voice.Weight,1,.16f,-.07f);
            At(8.94f,Voice.Ember,0,.152f,-.18f);
            At(9.43f,Voice.Glass,-5,.081f,-.23f);
            At(9.81f,Voice.Spark,-2,.087f,-.17f);
            At(10.54f,Voice.Flick,-4,.093f,.11f);
        }
        void Strike(float at,float key,float gain,float side)
        {
            Cue(at-.026f,Voice.Toss,4+key,.071f,side);
            Cue(at,Voice.Finger,1+key,.122f,side);
            Cue(at,Voice.Taiko,key,gain,side*.58f);
            Cue(at+.008f,Voice.Spark,3+key,.082f,-side);
        }
        internal void Tick(float progress)
        {
            while(position<score.Count&&score[position].at<=progress)
            {
                var n=score[position++];
                if(AudioListener.volume<=.001f||progress-n.at>.065f)continue;
                // Let the long resonances finish under a fast run of plucks.
                int tries=0;
                while(tries++<voices.Length&&voices[next].isPlaying)next=(next+1)%voices.Length;
                var a=voices[next];
                next=(next+1)%voices.Length;
                a.Stop();a.clip=tones[(int)n.voice];
                a.pitch=n.tone;a.volume=n.gain;a.panStereo=n.pan;
                a.Play();
            }
        }

        static AudioClip Synthesize(Voice v)
        {
            const int hz=24000;
            int seed=8184+(int)v*512;
            float duration=v switch{
                Voice.Latch=>.093f,Voice.Cloth=>.302f,Voice.Ratchet=>.192f,
                Voice.Release=>.19f,Voice.Catch=>.173f,Voice.Skin=>.397f,
                Voice.Foam=>.295f,Voice.Wave=>1.31f,Voice.Wind=>1.13f,Voice.Ember=>1.42f,
                Voice.Finger=>.134f,Voice.Sleeve=>.264f,Voice.Steel=>.327f,Voice.Slide=>.24f,
                Voice.Lock=>.166f,Voice.Toss=>.332f,Voice.Flick=>.098f,Voice.Swell=>.607f,
                Voice.Weight=>1.142f,Voice.Growl=>1.51f,Voice.Bow=>2.814f,Voice.Twang=>.71f,
                Voice.Ice=>.873f,Voice.Taiko=>.882f,Voice.Thunder=>1.87f,Voice.Surf=>1.35f,
                Voice.Song=>2.016f,Voice.Fan=>.465f,
                Voice.SunSeal21=>2.06f,Voice.SunFlight21=>.48f,Voice.SunFall21=>.73f,
                Voice.Spark=>.536f,Voice.Wood=>.348f,Voice.Bell=>.938f,_=>.69f
            };
            var samples=new float[(int)(duration*hz)];
            float grain=0,soft=0,dull=0,peak=.001f;
            for(int i=0;i<samples.Length;i++)
            {
                seed=unchecked(seed*1664525+1013904223);
                float noise=seed/2147483648f;
                grain+=(noise-grain)*.33f;
                soft+=(grain-soft)*.075f;
                dull+=(soft-dull)*.106f;
                float air=grain-soft;
                float t=i/(float)hz,f=t/duration,s=t*6.2831853f,a=s*296;
                float wobble=Mathf.Sin(5*s);
                float tone=v switch{
                    Voice.Cloth=>(.35f*dull+.19f*soft+.017f*air)*Mathf.Pow(Mathf.Sin(f*Mathf.PI),3)*(.75f+.17f*Mathf.Sin(s*21)),
                    Voice.Latch=>(air+Mathf.Sin(s*1950)*.25f)*Mathf.Exp(-74*t)+
                        .62f*Mathf.Sin(917*s)*Mathf.Exp(-74*Mathf.Abs(t-.037f)),
                    Voice.Ratchet=>(air+.4f*Mathf.Sin(s*872))*Mathf.Pow(.5f+.5f*Mathf.Cos(32*s),6)*(1-f),
                    Voice.Release=>air*Mathf.Sin(f*Mathf.PI)+.097f*Mathf.Sin(s*(218+515*t))*(1-f),
                    Voice.Catch=>(Mathf.Sin(203*s)+1.26f*soft+.52f*air)*Mathf.Exp(-30*t)
                        +.45f*Mathf.Sin(828*s)*Mathf.Exp(-63*Mathf.Abs(t-.049f)),
                    Voice.Bell=>Mathf.Exp(-4*t)*(Mathf.Sin(a)+.32f*Mathf.Sin(2.71f*a)+.21f*Mathf.Sin(4.14f*a)),
                    Voice.Wood=>Mathf.Exp(-14*t)*(Mathf.Sin(a)+.45f*Mathf.Sin(a*3.76f)+.3f*air),
                    Voice.Reed=>Mathf.Sin(f*Mathf.PI)*Mathf.Exp(-2*t)*(Mathf.Sin(a+.12f*wobble)+.2f*Mathf.Sin(2*a)+.17f*air),
                    Voice.String=>Mathf.Exp(-5*t)*(Mathf.Sin(a)+.4f*Mathf.Sin(2*a)+.25f*Mathf.Sin(3*a)*Mathf.Exp(-8*t)),
                    Voice.Pulse=>Mathf.Exp(-7*t)*Mathf.Sin(a+.6f*Mathf.Sin(2*a)),
                    Voice.Pluck=>Mathf.Exp(-9*t)*(Mathf.Sin(a)+.36f*Mathf.Sin(2*a+.51f*wobble)),
                    Voice.Glass=>Mathf.Exp(-4*t)*(Mathf.Sin(a)+.31f*Mathf.Sin(2.003f*a)+.15f*Mathf.Sin(5.17f*a)),
                    Voice.Brass=>Mathf.Exp(-4*t)*(Mathf.Sin(a+.47f*Mathf.Sin(a+.13f*wobble))+.29f*Mathf.Sin(1.505f*a)+.21f*Mathf.Sin(.5f*a)) ,
                    Voice.Wave=>Mathf.Sin(f*Mathf.PI)*(Mathf.Sin(a+.5f*wobble)+.4f*Mathf.Sin(.50f*a+.32f*wobble)),
                    Voice.Skin=>Mathf.Exp(-11*t)*(Mathf.Sin(.47f*a-2.6f*Mathf.Exp(-42*t))+.33f*Mathf.Sin(.86f*a)+.51f*soft*Mathf.Exp(-50*t)),
                    Voice.Ember=>Mathf.Sin(f*Mathf.PI)*(soft+.2f*Mathf.Sin(.33f*a+.6f*wobble)+.05f*grain),
                    Voice.Foam=>Mathf.Sin(s*(178+624*t))*Mathf.Exp(-9*t),
                    Voice.Spark=>Mathf.Sin(f*Mathf.PI)*(.35f*air+Mathf.Sin(a*.48f+.21f*wobble)*Mathf.Pow(.5f+.5f*Mathf.Cos(s*14),3)),
                    // Dry contact layers. Short, unequal bounces distinguish
                    // a soft finger pad, a loose bezel and a fully seated lock.
                    Voice.Finger=>(.39f*Mathf.Sin(s*229-1.1f*Mathf.Exp(-92*t))+2*soft+.47f*air)*Mathf.Exp(-41*t)
                        +.63f*soft*Mathf.Exp(-89*Mathf.Abs(t-.031f)),
                    Voice.Sleeve=>(.39f*soft+.072f*air+.64f*dull)*Mathf.Sin(f*Mathf.PI)
                        *(.68f+.1f*Mathf.Sin(s*18+.46f*Mathf.Sin(s*12))+.08f*Mathf.Sin(s*39)),
                    Voice.Steel=>(1.24f*air+.61f*Mathf.Sin(1080*s))*Mathf.Exp(-70*t)
                        +(.269f*Mathf.Sin(697*s)+.141f*Mathf.Sin(1674*s)+.07f*Mathf.Sin(2141*s))*Mathf.Exp(-16*t)
                        +(.67f*soft+.24f*Mathf.Sin(1270*s))*Mathf.Exp(-102*Mathf.Abs(t-.059f)),
                    Voice.Slide=>Mathf.Sin(f*Mathf.PI)*(.6f*soft+.24f*air+.076f*Mathf.Sin(s*(382-240*t)))
                        *(.44f+.55f*Mathf.Pow(.5f+.5f*Mathf.Cos(s*(19+66*t)),4))
                        +.65f*grain*Mathf.Exp(-86*Mathf.Abs(t-.19f)),
                    Voice.Lock=>(.78f*Mathf.Sin(s*276)+.34f*Mathf.Sin(s*731)+2.4f*soft+.39f*air)*Mathf.Exp(-46*t)
                        +(.36f*Mathf.Sin(s*1088)+.48f*grain)*Mathf.Exp(-113*Mathf.Abs(t-.029f))
                        +(.93f*Mathf.Sin(s*149)+.8f*soft)*Mathf.Exp(-67*Mathf.Abs(t-.048f)),
                    Voice.Toss=>Mathf.Pow(Mathf.Sin(f*Mathf.PI),3)*(.86f*dull+.24f*soft+.04f*air+
                        .039f*Mathf.Sin(s*(305-418*t)+.32f*Mathf.Sin(s*17))),
                    Voice.Flick=>(.71f*air+.37f*Mathf.Sin(s*(980-1310*t)))*Mathf.Exp(-67*t)
                        +(.76f*soft+.28f*Mathf.Sin(1643*s))*Mathf.Exp(-112*Mathf.Abs(t-.022f)),
                    Voice.Swell=>f*f* Mathf.Clamp01((1-f)*8)*(.8f*dull+.08f*air+
                        .061f*Mathf.Sin(s*(78+134*t))+.029f*Mathf.Sin(s*(156+267*t))),
                    Voice.Weight=>Mathf.Exp(-3.4f*t)*(Mathf.Sin(s*61-4.4f*Mathf.Exp(-29*t))+
                        .41f*Mathf.Sin(s*122-8.8f*Mathf.Exp(-29*t))+.83f*dull+.22f*soft),
                    Voice.Growl=>Mathf.Clamp01(t*12)*Mathf.Exp(-1.69f*t)*(.8f+.13f*Mathf.Sin(s*(23-4*t)))*(
                        .38f*Mathf.Sin(s*(89-12*t)+1.06f*Mathf.Sin(s*(178-24*t))+.37f*wobble)
                        +.17f*Mathf.Sin(s*(114-17*t)+1.4f*Mathf.Sin(s*205)+.9f*soft)+1.92f*dull+.54f*soft+.09f*air),
                    Voice.SunSeal21=>Mathf.Exp(-1.72f*t)*(.7f*Mathf.Sin(a*.5f+.16f*wobble)
                        +.46f*Mathf.Sin(a*.75f)+.22f*Mathf.Sin(a*1.501f)+.17f*Mathf.Sin(a*2.004f))
                        +(.63f*air+.42f*Mathf.Sin(a*4.22f))*Mathf.Exp(-17*t),
                    Voice.SunFlight21=>(.6f*air+.19f*Mathf.Sin(s*(620-520*t)))*Mathf.Exp(-18*t)
                        +Mathf.Sin(f*Mathf.PI)*(1.7f*dull+.54f*soft+.1f*air
                        +.16f*Mathf.Sin(s*(252-189*t)+.74f*soft+.36f*wobble)),
                    Voice.SunFall21=>(1.32f*grain+.32f*Mathf.Sin(s*532))*Mathf.Exp(-32*t)
                        +Mathf.Exp(-7*t)*(.63f*Mathf.Sin(s*79-6.4f*Mathf.Exp(-35*t))
                        +.32f*Mathf.Sin(s*158-12.8f*Mathf.Exp(-35*t))+2.6f*dull)
                        +(.25f*air+.67f*soft)*Mathf.Exp(-4*t)*(.71f+.29f*Mathf.Sin(s*(31+23*t))),
                    Voice.Bow=>Mathf.Clamp01(f*7)*(.72f+.21f*f+.1f*Mathf.Sin(s*1.6f))*
                        (.041f*Mathf.Sin(s*(106+19*t)+.19f*wobble)+.027f*Mathf.Sin(s*(318+57*t)+.38f*wobble)
                        +(.21f*soft+.034f*air)*(.52f+.41f*Mathf.Sin(1.8f*s+.73f*Mathf.Sin(s*3.1f)))),
                    Voice.Twang=>Mathf.Exp(-7*t)*(.66f*Mathf.Sin(193*s+7*Mathf.Exp(-28*t))+
                        .43f*Mathf.Sin(388*s+11*Mathf.Exp(-31*t))+.33f*Mathf.Sin(771*s+15*Mathf.Exp(-34*t))
                        +.28f*air*Mathf.Exp(-16*t)),
                    Voice.Ice=>(1.51f*air+2.1f*soft+.25f*Mathf.Sin(1147*s))*Mathf.Exp(-33*t)
                        +(.082f*Mathf.Sin(1381*s)+.062f*Mathf.Sin(1758*s)+.076f*Mathf.Sin(819*s))*Mathf.Exp(-7*t)
                        +(.51f*air+.073f*Mathf.Sin(2027*s))*Mathf.Pow(.5f+.5f*Mathf.Sin(s*(8+25*t)),5)*Mathf.Exp(-4*t)
                        +(.69f*air+.14f*Mathf.Sin(2641*s))*Mathf.Pow(.5f+.5f*Mathf.Sin(s*22+1.2f*wobble),7)*Mathf.Exp(-5*t),
                    Voice.Taiko=>Mathf.Exp(-4.65f*t)*(Mathf.Sin(s*81-3.4f*Mathf.Exp(-38*t))+
                        .64f*Mathf.Sin(s*139-2.1f*Mathf.Exp(-31*t))+.24f*Mathf.Sin(s*196))
                        +(1.41f*grain+.68f*Mathf.Sin(s*417))*Mathf.Exp(-41*t),
                    Voice.Thunder=>Mathf.Exp(-1.85f*t)*(.47f*Mathf.Sin(s*73-4.9f*Mathf.Exp(-27*t))+
                        .19f*Mathf.Sin(s*108+5*dull)+dull*5.2f+.43f*soft)*(.74f+.19f*Mathf.Sin(s*8)+.1f*Mathf.Sin(s*17))
                        +(.7f*air+2*soft)*Mathf.Exp(-11*t),
                    Voice.Surf=>Mathf.Clamp01(t*23)*Mathf.Exp(-2.68f*t)*((1.45f*dull+.37f*soft+
                        .21f*air)*(.8f+.121f*Mathf.Cos(s*12)+.084f*Mathf.Sin(s*23))+
                        .086f*Mathf.Sin(s*(172+315*t))*Mathf.Exp(-8*t)),
                    Voice.Song=>Mathf.Pow(Mathf.Sin(f*Mathf.PI),2)*
                        (Mathf.Sin(s*(107+177*t-52*t*t)+.36f*wobble+.5f*Mathf.Sin(1.2f*s))
                        +.37f*Mathf.Sin(s*(214+354*t-104*t*t)+.72f*wobble)
                        +.21f*Mathf.Sin(s*(53.5f+88.5f*t-26*t*t))+.5f*dull),
                    Voice.Fan=>(.42f*air+.81f*soft+.036f*Mathf.Sin(s*(518-193*t)))*
                        Mathf.Pow(.5f+.5f*Mathf.Cos(s*(36-32*t)+.6f*Mathf.Sin(11*s)),4)*Mathf.Exp(-9*t)
                        +(.27f*grain+.54f*soft+.66f*dull)*Mathf.Sin(f*Mathf.PI)*Mathf.Exp(-3*t),
                    _=>Mathf.Pow(Mathf.Sin(f*Mathf.PI),2)*(.69f*dull+.16f*soft+.018f*air+.07f*Mathf.Sin(295*s+.38f*wobble))
                };
                float gate=Mathf.Clamp01(t*326)*Mathf.Clamp01((duration-t)*51);
                // Two short, decorrelated early reflections soften the transients.
                if(i>1057)tone+=.115f*samples[i-1057];
                if(i>1833)tone+=.078f*samples[i-1833];
                samples[i]=tone*gate;
                peak=Mathf.Max(peak,Mathf.Abs(samples[i]));
            }
            for(int i=0;i<samples.Length;i++)samples[i]*=.71f/peak;
            var clip=AudioClip.Create("Inspect • "+v,samples.Length,1,hz,false);
            clip.SetData(samples,0);
            return clip;
        }
    }
}
