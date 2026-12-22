using UnityEngine;
using System.Collections;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckTemperature()
        {
            fps=false;Begin();WaitSteps(5);
            Vector3 street=hero.Pos,shop=new Vector3(0,0,2);
            bool Near(float a,float b)=>Mathf.Abs(a-b)<.002f;
            Expect(Near(weather.Rate(street),.4f)&&Near(weather.Rate(shop),-.5f),"clear and indoor heat rates");
            float initial=hero.heat;
            Tick(Frame,Vector3.forward,false,true);
            Expect(Near(hero.heat-initial,1+.4f*Frame),"dash adds one degree");
            weather.At(25,street,true);
            Expect(Near(weather.Rate(street),1.1f)&&weather.Rate(shop)<0,"heatwave and indoor cooling");
            weather.At(40,street,true);
            Expect(Near(weather.Rate(street),-2.75f),"monsoon keeps outdoor cooling");
            weather.At(100,street,true);
            Expect(Near(weather.Rate(street),5.6f)&&weather.Rate(new Vector3(27.5f,0,0))>0,
                "closing circle still pushes sheltered players inward");
            Begin();
            var enemy=team[1];
            clock=9.9f;
            Strike(enemy,hero,16,2);
            Expect(hero.heat==36.5f,"warmup immunity");
            clock=10.01f;
            Strike(enemy,hero,16,2);
            Expect(Near(hero.heat,44.5f),"one incoming hit applies half heat");
            clock+=.25f;
            Strike(enemy,hero,8,1);
            Expect(Near(hero.heat,46.9f),"rapid followup applies thirty percent heat");
            Heat(hero,null,10,.12f,Vector3.forward);
            Expect(Near(hero.heat,49.9f),"overlapping explosions share burst protection");
            clock+=.76f;
            Strike(enemy,hero,8,1);
            Expect(Near(hero.heat,53.9f),"burst protection expires");
            hero.heat=86;hero.drinks=1;
            Sip(hero);
            Expect(hero.heat==60&&hero.drinks==0,"lime still removes 26 degrees");
            Begin();clock=10.01f;Heat(hero,null,10,.1f,Vector3.right);
            Expect(hero.heat==41.5f,"restart clears previous hits");
            Begin();hero.heat=90;hero.Get(1);MoveTo(hero,shop);WaitSteps(60);
            Expect(Near(hero.heat,89.5f),"indoor recovery in actual match ticks");
            yield return Photo("shopCooling");
            bool saved=Zh;Zh=false;yield return Photo("shopEnglish");Zh=saved;
            hero.heat=36.5f;WaitSteps(4);
            Expect(Near(hero.heat,36.5f),"cooling stops at baseline");
            Begin();clock=11;hero.heat=99;Heat(hero,team[1],8);
            Tick(Frame,Vector3.zero,false,true);
            Expect(!hero.alive&&hero.heat==100,"elimination holds final temperature");
            Begin();clock=12;hero.heat=99;Strike(team[1],hero,8,1);
            Expect(!hero.alive && lastCause.Contains(team[1].name) && lastCause.Contains(GunName(1)),"match result identifies shooter and weapon");
            Range();Heat(hero,null,24);
            Expect(hero.heat==36.5f,"range remains safe");
            Title();
        }

        // Identical scripted paths for each tuning pass. Random supply layouts
        // are seeded for this standalone test only. All 15 rivals remain active.
        IEnumerator HeatTrials()
        {
            yield return null;
            fps=false;ChooseCast(1);
            for(int run=0;run<12;run++)
            {
                int route=run%3;
                rotationOverride=run/3;
                Begin();pitch=0;
                int count=0;
                float at10=-1,at20=-1,hit=-1,warn=-1;
                for(int j=1;phase==Phase.Fight && j<=6610;j++)
                {
                    var move=Vector3.zero;
                    if(route==1&&j<75)move=Vector3.forward;
                    if(route==2&&j<236)move=Vector3.forward;
                    float before=hero.heat;
                    Tick(Frame,move,false,false);
                    if(hero.heat-before>1){count++;if(hit<0)hit=clock;}
                    if(j==600)at10=hero.heat;
                    if(j==1200)at20=hero.heat;
                    if(hero.heat>=80&&warn<0)warn=clock;
                    if(j%150==0)yield return null;
                }
                Debug.Log($"THERMAL run={run} route={route} area={weather.district} first={hit:F1} warn={warn:F1} end={clock:F2} hits={count} at10={at10:F1} at20={at20:F1} temperature={hero.heat:F4} alive={hero.alive} left={left} pos={hero.Pos}");
                Expect(phase==Phase.Over&&hero.heat>=36.5f&&hero.heat<=100,"heat run ends "+run);
                yield return null;
            }
            rotationOverride=-1;Begin();
            foreach(int t in new int[]{0,16,25,40,105})
            {
                weather.At(t,hero.Pos,true);
                Debug.Log($"THERMAL clock={t} plaza={weather.Rate(new Vector3(0,0,-4)):F2} shop={weather.Rate(new Vector3(0,0,7)):F2} edge={weather.Rate(new Vector3(24,0,-9)):F2}");
            }
            Debug.Log("THERMAL DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
