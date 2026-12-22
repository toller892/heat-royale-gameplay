using System.Collections;
using System.Globalization;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Run the same fixture in an isolated V21 copy and in V22. Exercise
        // the actual combat tick, including hit protection and weather.
        void QuietRoute22(int map,bool first)
        {
            Title();Zh=true;fps=first;mapChoice13=map;
            ChooseCast(1,false);rotationOverride=0;Challenge.Select(1);
            LaunchRound();Land();StopArrival();
            opening=false;pitch=-4;
            foreach(var a in team)if(a!=hero){
                a.alive=false;a.body.enabled=false;a.model.Root.gameObject.SetActive(false);
            }
            foreach(var item in items){item.available=false;item.root.gameObject.SetActive(false);}
            lastPlayerHit=-10;
        }
        IEnumerator PaceTrace22()
        {
            yield return null;
            int checks=0;
            for(int map=0;map<4;map++)
            {
                QuietRoute22(map,false);
                hero.heat=58;
                for(int segment=0;segment<6;segment++)
                {
                    clock=segment==0?12:segment==1?25:segment==2?41:segment==3?62:segment==4?16:285;
                    if(segment==4){
                        if(map==0)MoveTo(hero,RV(0,0,2));
                        if(map==1)MoveTo(hero,RV(10,0,-14));
                        if(map==2)MoveTo(hero,RV(0,0,29));
                        if(map==3)MoveTo(hero,RV(20,-2.57f,18));
                    }
                    if(segment==5)MoveTo(hero,RV(43,0,0));
                    for(int f=0;f<90;f++)
                    {
                        if(segment==2&&(f==12||f==31))Heat(hero,team[1],12);
                        if(segment==4&&f==70){hero.drinks=1;Sip(hero);}
                        Tick(Frame,segment==0&&f<22?Vector3.forward:Vector3.zero,false,segment==0&&f==12);
                        if(f%10==9){
                            Debug.Log(string.Format(CultureInfo.InvariantCulture,"PACE22 {0} {1} {2} {3} {4:F4} {5:F5} {6:F2} {7:F2} {8:F2}",map,segment,f,weather.sky,weather.Rate(hero.Pos),hero.heat,hero.Pos.x,hero.Pos.y,hero.Pos.z));
                            checks++;
                        }
                    }
                    Expect(hero.alive&&phase==Phase.Fight,"trace "+map+"/"+segment);
                }
                yield return null;
            }
            Title();Debug.Log("PACE22 DONE errors="+errors+" samples="+checks);
            Application.Quit(errors);
        }
    }
}

