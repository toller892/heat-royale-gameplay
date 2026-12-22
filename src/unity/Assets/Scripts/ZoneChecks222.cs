using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator ZoneChecks222()
        {
            yield return null;
            for(int map=0;map<4;map++)
            {
                FilmScene22(map,true,0,36.5f);
                dispatched=Waves;nextDrop=float.PositiveInfinity;
                clock=12;WaitSteps(20);
                yield return Photo("222-safe-"+map);
                Expect(!Climate.Outside(hero.Pos)&&zoneHeat222==0&&!feverCamera221,
                    "clear at start "+map);
                // Let a shrinking ring overtake a stationary actor. Use the
                // rainy closing phase to exercise the low-temperature path.
                clock=285;WaitSteps(5);
                Expect(Climate.Outside(hero.Pos)&&zoneHeat222>.25f&&zoneHeat222<.6f,
                    "entering outside heat "+map);
                WaitSteps(42);
                yield return Photo("222-zone-"+map);
                Expect(weather.sky==3&&hero.heat<44&&zoneHeat222>.98f&&pyramid221&&
                    feverCamera221==hands&&feverPaint221.GetFloat(zoneState222)>.98f,
                    "outside at low temperature in rain "+map);
                ChangeCamera();WaitSteps(5);
                yield return Photo("222-third-"+map);
                Expect(feverCamera221==world&&zoneHeat222>.98f,"third person outside "+map);
                MoveTo(hero,RivalRoute.LaneNear(Climate.Center,3));
                WaitSteps(7);
                Expect(!Climate.Outside(hero.Pos)&&zoneHeat222<.75f&&zoneHeat222>.35f,
                    "recovering inside "+map);
                WaitSteps(72);
                yield return Photo("222-return-"+map);
                Expect(!Climate.Outside(hero.Pos)&&zoneHeat222==0&&!feverCamera221&&
                    !lens.lateOptic221&&hero.heat<44,"clear after re-entry "+map);
            }

            FilmScene22(0,true,0,36.5f);
            dispatched=Waves;nextDrop=float.PositiveInfinity;
            clock=285;hero.Get(3);hero.Select(3);WaitSteps(35);
            ClickSight();WaitSteps(34);
            yield return Photo("222-scope");
            Expect(InScope&&zoom>.95f&&lens.scope>.95f&&!hands.enabled&&
                lens.lateOptic221&&feverCamera221==world&&zoneHeat222>.99f,"optics over zone blur");
            ClickSight();WaitSteps(18);
            hero.heat=59;hero.drinks=1;Sip(hero);WaitSteps(10);
            yield return Photo("222-ice");
            Expect(hero.drinks==0&&hero.heat<44&&drink22>.6f&&zoneHeat222>.99f&&
                feverCamera221==hands,"drink cools body without removing ring effect");
            Pause();yield return null;yield return new WaitForEndOfFrame();
            Expect(!feverCamera221&&zoneHeat222==0&&!lens.lateOptic221,"pause removes pass");
            Pause();WaitSteps(2);
            yield return null;yield return new WaitForEndOfFrame();
            Expect(zoneHeat222>.99f&&feverCamera221==hands,"resume outside recomputes exposure");
            hero.heat=93;WaitSteps(40);
            MoveTo(hero,RV(0,0,-3));WaitSteps(78);
            yield return Photo("222-hot-return");
            Expect(zoneHeat222==0&&hero.heat>89&&feverCamera221==hands&&pyramid221,
                "underlying body heat persists after return");
            MoveTo(hero,RV(0,0,-11));WaitSteps(13);
            hero.heat=99.99f;WaitSteps(1);
            yield return null;yield return new WaitForEndOfFrame();
            Expect(phase==Phase.Over&&zoneHeat222==0&&!feverCamera221,"no blur on results");
            Title();Range();WaitSteps(18);
            yield return null;yield return new WaitForEndOfFrame();
            Expect(!feverCamera221&&zoneHeat222==0,"reset and practice stay clear");
            Title();
            Debug.Log("ZONE222 DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
