using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Apart from seeding a temperature or choosing a weather phase, use
        // the real game tick, camera masks, terrain contacts and shader state.
        IEnumerator FeelChecks22()
        {
            yield return null;
            bool oldView=fps;
            QuietRoute22(0,true);
            clock=11;WaitSteps(50);
            Expect(fps&&hands.enabled&&playing22&&lens.inClimate22&&sun22>.03f&&hero.heat<40,
                "clear street at normal heat "+sun22);
            yield return Photo("22-fresh");
            float early=skin22;
            hero.heat=55;WaitSteps(38);
            Expect(skin22>early+.09f&&hero.heat<56,"warm skin without overdrive");
            yield return Photo("22-55");
            clock=41;hero.heat=71;hero.Get(1);hero.Select(1);
            WaitSteps(50);
            Expect(weather.sky==2&&hotAir22>.7f&&skin22>.47f,"heatwave with ordinary blaster");
            yield return Photo("22-sun");
            WaitSteps(161);
            Expect(arms.BrowWipe22>.5f,"first person idle gesture "+arms.BrowWipe22);
            yield return Photo("22-wipe");
            int loaded=hero.Loaded;
            WaitSteps(1,true);
            Expect(hero.Loaded<loaded&&arms.BrowWipe22==0,"shoot cancels idle immediately");
            hero.Get(3);hero.Select(3);WaitSteps(43);
            ClickSight();WaitSteps(222);
            Expect(InScope&&zoom>.96f&&arms.BrowWipe22==0&&!hands.enabled,
                "held optic remains free of hand gesture");
            yield return Photo("22-optic");
            ClickSight();WaitSteps(23);
            hero.heat=94;WaitSteps(38);
            Expect(hero.Overdrive&&Shader.GetGlobalVector(Body22ID).z>.7f,"drive reported by body shader");
            yield return Photo("22-drive");
            hero.drinks=1;
            float before=hero.heat;
            Sip(hero);WaitSteps(19);
            Expect(hero.drinks==0&&hero.heat<before-25&&drink22>.5f&&cool22>.5f&&!hero.Overdrive,
                "lime relief with unchanged drink dose "+(before-hero.heat));
            yield return Photo("22-ice");
            WaitSteps(75);
            MoveTo(hero,RV(0,0,2));pitch=0;WaitSteps(25);
            Expect(shade22>.7f&&cool22>.04f&&weather.Rate(hero.Pos)<0,"shop relief");
            yield return Photo("22-shade");
            Pause();yield return null;yield return new WaitForEndOfFrame();
            Expect(phase==Phase.Paused&&!playing22&&!lens.inClimate22&&Shader.GetGlobalVector(Body22ID).w==0,
                "pause deactivates climate layers");
            Pause();WaitSteps(8);
            Expect(playing22&&lens.inClimate22&&cool22<.02f&&fps,"resume without extra cool pulse");
            MoveTo(hero,RV(0,0,-11));clock=59;WaitSteps(53);
            hero.heat=81;clock=62;WaitSteps(26);
            Expect(storm22>.5f&&weather.sky==3&&hero.heat<81,"monsoon on open street");
            yield return Photo("22-rain");

            QuietRoute22(0,false);
            clock=41;hero.heat=70;WaitSteps(210);
            Expect(!fps&&hero.model.BrowWipe22>.5f,"third person idle gesture "+hero.model.BrowWipe22);
            yield return Photo("22-wipe-third");
            hero.heat=94;
            for(int j=0;j<27;j++)Tick(Frame,Vector3.forward,false,false);
            Expect(hero.model.BrowWipe22==0&&hero.Overdrive&&hero.velocity.sqrMagnitude>1,
                "motion interrupts wipe in overdrive");
            yield return Photo("22-drive-third");

            QuietRoute22(3,true);
            clock=15;hero.heat=82;WaitSteps(35);yaw=-115;pitch=-13;
            MoveTo(hero,RV(20,-2.57f,18));WaitSteps(23);
            Expect(shoal18&&lagoon22>.7f&&wetGlass22>.5f&&weather.Rate(hero.Pos)<0,
                "lagoon contact through first person lens");
            yield return Photo("22-lagoon");
            QuietRoute22(2,true);
            clock=15;hero.heat=82;WaitSteps(35);yaw=177;pitch=4;
            MoveTo(hero,RV(0,0,29));WaitSteps(29);
            Expect(island16&&falls22>.7f&&weather.Rate(hero.Pos)<0,"waterfall cooling");
            yield return Photo("22-mist");
            fps=oldView;rotationOverride=-1;Title();
            Expect(!playing22&&!lens.inClimate22&&Shader.GetGlobalVector(Air22ID)==Vector4.zero&&
                Shader.GetGlobalVector(Body22ID)==Vector4.zero&&Shader.GetGlobalFloat(Day22ID)==0,
                "title clears heat and cooling transients");
            Debug.Log("HEAT22 DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
