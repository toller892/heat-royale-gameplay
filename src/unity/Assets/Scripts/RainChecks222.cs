using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator RainChecks222()
        {
            yield return null;
            int cases=0;
            for(int map=0;map<4;map++)
            {
                for(int plan=0;plan<4;plan++)
                {
                    Title();mapChoice13=map;rotationOverride=plan;LaunchRound();Land();
                    bool valid=(shoal18?3:island16?2:melaka13?1:0)==map &&
                        weather.ForecastIndex==plan && clock==0 && weather.sky==0 && weather.rain==0;
                    int starts=0,firstTicks=0,lastTicks=0;
                    float first=-1,second=-1,stopped=-1;
                    const float step=.5f;
                    // Sample the real match forecast, without simulating combat.
                    for(float t=0;t<Duration;t+=step)
                    {
                        int previous=weather.sky;
                        int expected=t>=weather.next?weather.nextSky:previous;
                        weather.At(t,hero.Pos,false);
                        valid&=weather.sky==expected && weather.next>t && weather.nextSky!=weather.sky;
                        if(weather.sky==3)
                        {
                            if(previous!=3)
                            {
                                starts++;
                                if(starts==1)first=t;else second=t;
                            }
                            if(t<150)firstTicks++;else lastTicks++;
                        }
                        else if(previous==3 && starts==1)stopped=t;
                    }
                    float gap=second-stopped;
                    Expect(valid && weather.next==Duration && weather.nextSky==-1 &&
                        starts==2 && firstTicks*step==17 && lastTicks*step==18 && gap>=165,
                        $"RAIN222 map={map} plan={plan} showers={starts} onsets={first},{second} dry={gap} rain={firstTicks*step}+{lastTicks*step}");
                    cases++;
                }
                yield return null;
            }
            rotationOverride=-1;Title();Range();
            for(int i=0;i<3;i++)
            {
                CycleRangeWeather();WaitSteps(3);
                bool rain=weather.sky==3;
                CycleRangeWeather();WaitSteps(3);
                bool heat=weather.sky==2;
                CycleRangeWeather();WaitSteps(3);
                Expect(rain && heat && weather.sky==0,"manual practice weather cycle "+(i+1));
            }
            Title();
            Debug.Log("RAIN222 DONE errors="+errors+" cases="+cases);
            Application.Quit(errors);
        }
    }
}
