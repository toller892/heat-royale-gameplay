using System.Collections;
using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Use the same inputs, poses and shutter times in both comparison builds.
        // The canal sunset compresses only the daylight cycle. River traffic,
        // footfalls and the weather simulation continue at normal speed.
        IEnumerator LightChecks15()
        {
            yield return new WaitForSecondsRealtime(.25f);
            bool stills=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-lightStills15")>=0;
            string destination=Path.Combine(folder,stills?"LightStills":"LightFrames");
            Directory.CreateDirectory(destination);
            var endFrame=new WaitForEndOfFrame();
            int saved=Time.captureFramerate;
            Time.captureFramerate=30;
            int[] cuts={0,99,189,282,414,504,600};
            int written=0,clipped=0;
            Title();ChooseCast(1,false);fps=false;mapChoice13=1;
            LaunchRound();Land();weaponPads[0].Stock(5,1);
            StopArrival();streetActive=false;opening=false;lens.entry=0;lens.aerial=0;
            fx.StopFestival();studioPose=true;hands.enabled=false;
            foreach(var a in team)if(a!=hero)
            {
                a.body.enabled=false;
                a.model.Root.gameObject.SetActive(false);
            }
            Physics.SyncTransforms();
            clock=0;
            for(int shot=0;shot<cuts.Length-1;shot++)
            {
                int length=cuts[shot+1]-cuts[shot];
                if(shot==1){
                    hero.model.Root.gameObject.SetActive(false);
                    hero.body.enabled=false;
                }
                for(int j=0;j<length;j++)
                {
                    int n=cuts[shot]+j;
                    float t=j/(float)(length-1);
                    float u=.65f*t+.35f*ReelEase(0,1,t);
                    Vector3 p,aim;
                    float light,field=61;
                    bool storm=shot==5;
                    // Grounded running, including the real pad pickup and weapon draw.
                    for(int step=0;step<2;step++)
                    {
                        clock+=Frame;
                        if(shot==0){
                            hero.Walk(Vector3.forward,false,Frame);
                            CollectGear(hero);
                            hero.Animate(clock,Frame);
                        }
                        fx.Tick(Frame);
                    }
                    switch(shot)
                    {
                        case 0:
                            p=hero.Pos+RV(.67f-.82f*u,1.91f+.38f*u,-4.08f);
                            aim=hero.Pos+RV(0,1.64f,2.8f);
                            light=clock;field=63;
                            break;
                        case 1:
                            p=RV(4.7f-4.5f*u,3.76f-.85f*u,6.03f+1.69f*u);
                            aim=RV(-4.98f+1.14f*u,5.22f,19.4f);
                            light=17+3*t;
                            break;
                        case 2:
                            // Low over the water between bridge and jetty.
                            p=RV(-5.22f-1.57f*u,1.53f-.49f*u,-3.99f+.36f*u);
                            aim=RV(-16.2f,1.19f,2.23f-.87f*u);
                            light=31+3*t;field=56;
                            break;
                        case 3:
                            p=RV(-23.4f+9.6f*u,7.55f-2.28f*u,-5.5f);
                            aim=RV(-1.85f,4.1f,11.4f+3.62f*u);
                            light=44+77*t;
                            break;
                        case 4:
                            p=RV(-1.26f+2.1f*u,2.12f+.63f*u,-30+8.9f*u);
                            aim=RV(0,4.31f,-8);
                            light=150+3*t;
                            break;
                        default:
                            p=RV(2.53f-3.9f*u,3.91f+1.67f*u,-5.98f+5.62f*u);
                            aim=RV(-3.08f+1.4f*u,5.35f,20);
                            light=170+3.2f*t;
                            break;
                    }
                    weather.At(clock,p,false,storm?3:0,clock);
                    LightMelaka13(light);
                    TickRiver13(Frame*2);
                    lens.rain=storm?.5f:0f;
                    world.fieldOfView=field;
                    world.transform.SetPositionAndRotation(p,Quaternion.LookRotation(aim-p));
                    foreach(var item in items)item.Update(clock);
                    if(Physics.CheckSphere(p,.075f,Arena,QueryTriggerInteraction.Ignore)){
                        if(clipped++==0)Debug.LogWarning("LIGHT15 camera near geometry frame "+n+" at "+p);
                    }
                    if(stills&&j!=0&&j!=length/2&&j!=length-1)continue;
                    yield return endFrame;
                    var tex=TakeFrame();
                    File.WriteAllBytes(Path.Combine(destination,n.ToString("D4")+".jpg"),tex.EncodeToJPG(95));
                    Destroy(tex);
                    written++;
                }
            }
            Time.captureFramerate=saved;
            Expect(written==(stills?18:600)&&clipped==0,"Melaka lighting camera path, captured "+written+", clipped "+clipped);
            Debug.Log("LIGHT15 DONE errors="+errors+" frames="+written+" "+destination);
            Application.Quit(errors);
        }
    }
}
