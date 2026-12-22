using System.Collections;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator RunFilm14()
        {
            yield return new WaitForSecondsRealtime(.25f);
            string dest=Path.Combine(folder,"StrideFrames");
            Directory.CreateDirectory(dest);
            const int frames=660;
            int saved=Time.captureFramerate;
            var stage=new WaitForEndOfFrame();
            Time.captureFramerate=60;
            Title();ChooseCast(1,false);fps=false;mapChoice13=1;
            LaunchRound();Land();weaponPads[0].Stock(5,1);
            StopArrival();streetActive=false;lens.entry=0;fx.StopFestival();
            studioPose=true;hands.enabled=false;
            for(int i=0;i<frames;i++)
            {
                Vector3 offset;
                if(i<300)
                {
                    // Keep these inputs identical to RunChecks14's Melaka pickup.
                    float t=clock;
                    float Ease(float a,float b)=>ReelEase(a,b,t);
                    var dir=hero.Pos.z< -7.72f?Vector3.forward:hero.Pos.x<9.64f?Vector3.right:Vector3.zero;
                    yaw=78*Ease(2.9f,4.38f)-55*Ease(4.66f,6.12f);
                    pitch=3.3f-4*Ease(0,1.15f)+4.4f*Ease(1.5f,3)-6*Ease(3,4.64f);
                    opening=false;
                    Tick(Frame,Quaternion.Euler(0,-yaw,0)*dir,false,false);
                    offset=Quaternion.Euler(0,yaw,0)*new Vector3(0,.48f,-2.55f);
                }
                else
                {
                    int j=i-300;
                    if(j==0)
                    {
                        foreach(var item in items)item.root.gameObject.SetActive(false);
                        foreach(var a in team)if(a!=hero)
                        {
                            a.body.enabled=false;
                            a.model.Root.gameObject.SetActive(false);
                        }
                        hero.Spawn(new Vector3(19,0,-7.6f));
                        hero.yaw=-90;hero.pitch=0;
                        hero.Animate(0,Frame);
                        Physics.SyncTransforms();
                    }
                    if(j==100){ArmSlot(hero,1,5,1,true);hero.Select(1);}
                    hero.yaw=-90+90*ReelEase(251,288,j);
                    float pace=j<228?ReelEase(0,22,j):j>=284&&j<342?1f:0f;
                    hero.Walk(Vector3.left*pace,j==179,Frame);
                    hero.Animate((j+1)*Frame,Frame);
                    offset=new Vector3(0,.19f,2.5f);
                }
                Vector3 target=hero.Pos+Vector3.up*.92f;
                world.transform.SetPositionAndRotation(target+offset,Quaternion.LookRotation(-offset));
                world.fieldOfView=55;
                yield return stage;
                var tex=TakeFrame();
                File.WriteAllBytes(Path.Combine(dest,i.ToString("D4")+".jpg"),tex.EncodeToJPG(95));
                Destroy(tex);
            }
            Time.captureFramerate=saved;
            Debug.Log("RUNFILM14 DONE frames="+frames+" "+dest);
            Application.Quit(0);
        }
    }
}
