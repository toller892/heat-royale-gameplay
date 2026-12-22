using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        bool bakingMaps221;

        // Capture from the live flyover scenes. The destination card provides
        // its own typography and burn border, so keep the full plate clean.
        IEnumerator MapCapture221()
        {
            yield return null;
            bakingMaps221=true;studioPose=true;fps=false;rotationOverride=0;
            IEnumerator Plate(int map,string suffix,float u,Vector3 eye,Vector3 aim,float fov)
            {
                flightAge=u*FlightSeconds;
                FlyCamera(u);
                world.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));
                world.fieldOfView=fov;
                lens.aerial=lens.entry=lens.focus=0;
                if(map==0)ShowHorizon(1);
                if(map==1){LightMelaka13(17);TickRiver13(0);}
                if(map==3)Sun18(0,flightAge-FlightSeconds);
                // Allow one frame for reflection and atmospheric buffers after
                // each camera cut. Photo waits through the final composite.
                yield return null;
                yield return Photo("dest221-"+map+"-"+suffix);
            }
            for(int i=0;i<4;i++){
                Title();mapChoice13=i;LaunchRound();StopIntro18();
                Expect(flying&&melaka13==(i==1)&&island16==(i==2)&&shoal18==(i==3),"map plate "+i);
                hands.enabled=false;hero.model.Root.gameObject.SetActive(false);
                foreach(var a in team)a.model.Root.gameObject.SetActive(false);
                foreach(var l in items)l.root.gameObject.SetActive(false);
                switch(i){
                    case 0:
                        // The twin spires sit at x=±5.416, z=45, y=44.44.
                        yield return Plate(i,"a",.04f,RV(-24,29.6f,-31.5f),RV(0,19.8f,45),40);
                        yield return Plate(i,"b",.31f,RV(-10,20,-22),RV(0,21.3f,45),44);
                        yield return Plate(i,"c",.49f,RV(1,14,-12),RV(0,21.2f,45),49);
                        yield return Plate(i,"d",.24f,RV(16,25,-18),RV(0,22.5f,45),43);
                        break;
                    case 1:
                        // Dutch Square, facing the church and the clock tower.
                        yield return Plate(i,"a",.13f,RV(22,15,-7),RV(2,5,22),46);
                        yield return Plate(i,"b",.35f,RV(6,9,-4),RV(3,6.1f,22),45);
                        yield return Plate(i,"c",.51f,RV(-17,8,-4),RV(1,5.7f,23),42);
                        yield return Plate(i,"d",.41f,RV(-1.2f,5.3f,4),RV(7,6.2f,25),54);
                        break;
                    case 2:
                        // Keep the distinctive bowed deck and mast against the
                        // mountains. Alternate a full span and a cable-car frame.
                        yield return Plate(i,"a",.15f,RV(14,41,-77),RV(1,24,2),48);
                        yield return Plate(i,"b",.27f,RV(-18,32,-67),RV(0,24,3),50);
                        yield return Plate(i,"c",.45f,RV(-35,27,-47),RV(1,20,3),53);
                        yield return Plate(i,"d",.54f,RV(-36,18,-32),RV(1,19,0),58);
                        break;
                    default:
                        // Offshore Mabul, the tidal sandbar and the overwater villas.
                        yield return Plate(i,"a",.02f,RV(8,70,-116),RV(1,0,-6),53);
                        yield return Plate(i,"b",.26f,RV(32,37,-84),RV(4,1,-7),56);
                        yield return Plate(i,"c",.45f,RV(-14,24,-54),RV(2,1,-3),59);
                        yield return Plate(i,"d",.65f,RV(-57,30,-46),RV(0,1,-7),56);
                        break;
                }
                StopFlight();
            }
            bakingMaps221=false;studioPose=false;
            Debug.Log("MAPS221 DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
