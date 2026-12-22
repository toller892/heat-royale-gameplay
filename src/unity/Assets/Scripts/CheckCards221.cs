using UnityEngine;
using System.Collections;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckCards221()
        {
            yield return null;
            Title();Zh=true;mapChoice13=3;ChooseCast(1,false);Challenge.Select(1);
            lobbyTime=6.83f;HeatLobbyFrame22();MenuPose(Frame);
            yield return Photo("221-lobby");
            float x=Mathf.Max(62,(W-1170)*.28f+56), y=H*.5f-334;
            for(int i=0;i<5;i++){
                if(i<4)Expect(destination221[i]&&destination221[i].width>=512,"offline art "+i);
                int prior=mapChoice13;
                TrackDestination221(i);LobbyIdle(.18f);TrackDestination221(i);
                Expect(mapChoice13==prior&&largeMap221==i,"hover leaves choice alone "+i);
                var box=DestinationRect221(x,y,i);
                yield return RosterButton(new Vector2(box.center.x,box.y+(i%2==0?31:69)));
                Expect(mapChoice13==i&&phase==Phase.Title&&!flying,"select photo or label "+i);
                Zh=i!=1;LobbyIdle(.24f);
                yield return Photo("221-card-"+i);
                TrackDestination221(-1);LobbyIdle(1.31f);TrackDestination221(-1);
                Expect(largeMap221==-1&&mapChoice13==i,"preview release "+i);
            }
            CycleMap13();
            Expect(mapChoice13==0&&largeMap221==0,"tab wraps from random");
            for(int i=0;i<4;i++){
                Title();SelectDestination221(i);
                yield return RosterButton(new Vector2(x+144,y+475));
                Expect(flying&&Destination18==i&&hero.heat==36.5f,"actual launch "+i);
                Land();
            }
            Title();fps=true;Range();rangeSky=2;
            WaitSteps(35);
            yield return Photo("221-36");
            Expect(!feverCamera221,"normal vision has no extra pass");
            hero.heat=rangeHeat=62;WaitSteps(45);
            yield return Photo("221-62");
            Expect(feverCamera221==hands&&!pyramid221,"small ripples without blur");
            for(int j=0;j<3;j++){
                CycleRangeHeat();WaitSteps(56);
                float want=j==0?84:j==1?94:99;
                yield return Photo("221-"+(int)want);
                Expect(hero.heat==want&&Mathf.Abs(perceived221-want)<.12f&&feverCamera221==hands,
                    "first person heat pass "+want);
            }
            ChangeCamera();WaitSteps(20);
            yield return Photo("221-third");
            Expect(feverCamera221==world,"switch 99 C to third person");
            hero.Select(3);WaitSteps(44);ClickSight();WaitSteps(52);
            yield return Photo("221-sight");
            Expect(InScope&&lens.lateOptic221&&lens.scope>.95f,"scope painted over heat");
            ClickSight();WaitSteps(24);
            Pause();yield return null;yield return new WaitForEndOfFrame();
            Expect(!feverCamera221&&!lens.lateOptic221,"pause clears distortion");
            Pause();WaitSteps(30);Sip(hero);WaitSteps(26);
            yield return Photo("221-drink");
            Expect(hero.heat==73&&perceived221<77&&cool22>.3f,"iced lime and visual recovery");
            Title();yield return null;
            Expect(!feverCamera221&&largeMap221==-1&&!lens.lateOptic221,"no pass or preview leakage");
            Debug.Log("CARDS221 DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
