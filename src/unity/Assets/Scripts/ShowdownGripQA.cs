using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator GripQA()
        {
            yield return new WaitForSecondsRealtime(.32f);
            fps=false; Title(); previewGun=3;ChooseCast(1);
            yield return Photo("first");
            inspect=.58f;
            foreach(int c in new[]{1,0,2})
            {
                ChooseCast(c);
                foreach(int w in new[]{3,2,1,4})
                {
                    previewGun=w;
                    foreach(int angle in new[]{0,52,-74,110})
                    {
                        spin=angle; MenuPose(Frame);
                        yield return Photo("grip"+c+"_"+w+"_"+angle);
                    }
                }
            }
            ChooseCast(1);
            for(int gun=1;gun<=3;gun++)
            foreach(bool near in new[]{true,false})
            {
                fps=near; Range();hero.Select(gun);WaitSteps(26);
                if(!near){yaw=0;pitch=0;}
                void Observe()
                {
                    if(!near)world.transform.SetPositionAndRotation(hero.Pos+new Vector3(-1.42f,1.4f,1.29f),
                        Quaternion.LookRotation(new Vector3(1.42f,-.055f,-1.1f)));
                }
                string prefix=(near?"aim":"side")+gun;
                Observe(); yield return Photo(prefix);
                WaitSteps(1,true);WaitSteps(18); Reload(hero,true);
                int last=0;
                foreach(int f in new[]{15,26,35,49,61,71,80,97})
                {
                    int tick=Mathf.RoundToInt(f*Actor.LoadTime(gun)/Actor.LoadTime(3));
                    WaitSteps(tick-last);last=tick;Observe();yield return Photo(prefix+"_"+f);
                }
            }
            yield return Exercise05(true);
            Debug.Log("KOPI GRIP DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
