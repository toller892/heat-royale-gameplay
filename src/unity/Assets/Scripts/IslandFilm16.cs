using UnityEngine;
using System.Collections;
using System.IO;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Record the native 30 fps surface. The first take uses the same flight,
        // player motor, gun pickup, opponent simulation and drop clock as play.
        IEnumerator IslandFilm16(){
            yield return null;
            var path=Path.Combine(folder,"IslandFilm");Directory.CreateDirectory(path);
            var end=new WaitForEndOfFrame();
            Title();Zh=true;fps=false;mapChoice13=2;ChooseCast(1,false);rotationOverride=0;
            Challenge.Select(1);
            Time.captureFramerate=30;
            LaunchRound();
            int frames=0;bool got=false;int loaded=0;
            for(int n=0;n<918;n++){
                if(n<594){
                    for(int step=0;step<2;step++){
                        if(flying){AdvanceFlight(Frame*(FlightSeconds/6.9f));continue;}
                        float x=hero.Pos.x;
                        var aim=x< -44?RV(-44,14,-10):IslandRoute16.Arc(Mathf.Min(x+4,0));
                        var dir=RivalRoute.Flat(aim-hero.Pos);
                        float target=x< -44?50.71f:Mathf.Atan2(1,-36*x/1936)*Mathf.Rad2Deg;
                        yaw=Mathf.MoveTowardsAngle(yaw,target,Frame*58);
                        pitch=Mathf.Lerp(3.3f,-4.1f,Sweep(0,1.4f,clock))+4.1f*Sweep(7,10.5f,clock);
                        var run=hero.Pos.x< -1.52f?dir.normalized:Vector3.zero;
                        Tick(Frame,Quaternion.Euler(0,-yaw,0)*run,false,false);
                        if(!got&&clock>9.8f&&hero.Pos.x> -2.1f)got=ClaimMythic(crates[Waves],hero);
                    }
                }else if(n>=702&&n<810){
                    if(n==702){
                        studioPose=false;Title();fps=true;mapChoice13=2;LaunchRound();Land();
                        clock=10.1f;MoveCable16(clock,false);MoveTo(hero,Car16(0));
                        ArmSlot(hero,1,5,3,true);hero.Select(1);loaded=hero.Loaded;
                        opening=false;yaw=25;pitch=1;StopArrival();streetActive=false;lens.entry=0;
                        arms.Equip(1);arms.Drive(hero);
                        for(int i=0;i<30;i++)arms.Pose(clock,Frame,0,true,0,0,0,pitch,hero.heat);
                    }
                    if(n==730||n==790)ClickSight();
                    yaw=Mathf.Lerp(26,-32,Sweep(695,825,n));
                    for(int j=0;j<2;j++)Tick(Frame,Vector3.zero,n>=738&&n<770,false);
                    if(n==809){
                        Debug.Log("ISLAND filmed onboard shots="+(loaded-hero.Loaded)+" location="+hero.Pos);
                        Expect(hero.Loaded<loaded&&hero.Pos.x>12&&Mathf.Abs(hero.Pos.z+26.1f)<2,"cabin tracer take");
                    }
                }else{
                    if(n==594||n==810){
                        if(n==594)Debug.Log("ISLAND film span "+hero.Pos+" first gun "+hero.armed+" mythic "+got);
                        studioPose=true;StopArrival();hands.enabled=false;hero.model.Root.gameObject.SetActive(false);
                        foreach(var a in team)if(a!=hero)a.model.Root.gameObject.SetActive(false);
                        foreach(var c in crates)c.root.gameObject.SetActive(false);
                        foreach(var l in items)l.root.gameObject.SetActive(false);
                        drops.Hide();fx.Clear();lens.heat=36;island16=true;
                    }
                    Vector3 eye,focus;
                    if(n<702){
                        float t=(n-594)/108f;clock=10.1f+t*3.6f;
                        eye=RV(-18+32*t,20.4f-2*t,-43);focus=RV(-2+4*t,14.5f,-26);
                    }else{
                        float t=(n-810)/108f;clock=15+t*3.6f;
                        eye=RV(10-12*t,3.3f+2*t,14+5*t);focus=RV(0,5,35);
                    }
                    weather.At(clock,eye,false,0,clock);Sky16(clock);MoveCable16(clock,false);
                    world.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(focus-eye));world.fieldOfView=58;
                }
                yield return end;
                var tex=TakeFrame();
                File.WriteAllBytes(Path.Combine(path,n.ToString("D4")+".jpg"),tex.EncodeToJPG(89));
                Destroy(tex);frames++;
            }
            Time.captureFramerate=0;
            Debug.Log("FILM16 DONE frames="+frames+" mythic="+got);
            Application.Quit(got&&errors==0?0:1);
        }
    }
}
