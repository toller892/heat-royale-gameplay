using UnityEngine;
using System.Collections;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckSights()
        {
            yield return new WaitForSecondsRealtime(.3f);
            yield return Photo("sightMenu");
            for(int mode=0;mode<2;mode++)
            {
                fps=mode==1; string view=fps?"first":"third";
                Range();
                for(int w=1;w<=3;w++)
                {
                    PickWeapon(w);WaitSteps(26);
                    float oldFov=world.fieldOfView;
                    if(w==3)yield return Photo("solar"+view);
                    var before=camTarget;
                    ClickSight();WaitSteps(46);
                    Expect(aiming&&sightGun==w&&zoom>.99f&&world.fieldOfView<oldFov-19&&InScope==(w==3),
                        view+" right click latches without holding "+w);
                    if(w==3)
                    {
                        float factor=Mathf.Tan(oldFov*Mathf.Deg2Rad*.5f)/Mathf.Tan(world.fieldOfView*Mathf.Deg2Rad*.5f);
                        Expect(Mathf.Abs(4-factor)<.005f&&Mathf.Abs(AimScale-.25f)<.001f&&lens.scope==1
                            && !hands.enabled&&!hero.model.Root.gameObject.activeSelf,view+" optics and sensitivity "+factor);
                        float offset=Vector3.Distance(before,camTarget);
                        Expect(offset<.04f && Vector3.Distance(world.transform.position,hero.Eye)<.001f,
                            view+" optical parallax shift "+offset+" m");
                        yield return Photo("optic"+view);
                        float heat=team[1].heat;
                        WaitSteps(1,true);WaitSteps(6);
                        Expect(team[1].heat>=heat+20 && hero.Loaded==3&&InScope,view+" single scoped round hits centre dummy "+team[1].heat);
                        yield return Photo("optichit"+view);
                        WaitSteps(40);
                    }
                    ClickSight();WaitSteps(24);
                    Expect(!aiming&&sightGun==0&&zoom==0 && Mathf.Abs(world.fieldOfView-oldFov)<.02f
                        &&hands.enabled==fps&&hero.model.Root.gameObject.activeSelf!=fps,
                        view+" second click restores camera "+w);
                    if(w==3)Expect(Vector3.Distance(camTarget,before)<.06f,view+" restores original aim "+Vector3.Distance(before,camTarget));
                }
                ClickSight();WaitSteps(16); Reload(hero,true);WaitSteps(19);
                Expect(!aiming&&!InScope&&hero.Reloading,view+" manual reload lowers sight");
                WaitSteps(110);Expect(!aiming&&hero.Loaded==4&&lens.scope==0,view+" no automatic re-entry");
                ClickSight();WaitSteps(16); PickWeapon(1);WaitSteps(1);
                Expect(!InScope&&zoom==0&&hero.weapon==1,view+" weapon switch clears scope");
                PickWeapon(3);ClickSight();WaitSteps(16);Tick(Frame,Vector3.zero,false,true);WaitSteps(16);
                Expect(!aiming&&!InScope&&hero.cooldown>0,view+" dash breaks aim");
                Range();PickWeapon(3);WaitSteps(20);ClickSight();WaitSteps(16);Pause();
                Expect(!aiming&&lens.scope==0&&phase==Phase.Paused&&hands.enabled==fps,view+" pause restores view");
                Pause();ClickSight();WaitSteps(18);ChangeCamera();WaitSteps(1);
                Expect(!aiming&&lens.scope==0&&hands.enabled==fps,view+" camera change resets sight");ChangeCamera();
                Range();PickWeapon(3);WaitSteps(23);ClickSight();WaitSteps(3);ClickSight();WaitSteps(2);ClickSight();WaitSteps(17);
                Expect(aiming&&InScope,view+" quick three clicks");
                CycleRangeHeat();Sip(hero);WaitSteps(16);Expect(!aiming&&hero.sip>0&&!InScope,view+" drinking lowers sight");
                Range();PickWeapon(3);WaitSteps(20);ClickSight();WaitSteps(17);quickLob=true;WaitSteps(18);
                Expect(!aiming&&!InScope&&hero.bombCD>0,view+" quick lob lowers sight");
                Range();PickWeapon(4);ClickSight();WaitSteps(17);Expect(!aiming,view+" throwable has no optical zoom");
                CoverPractice();CoverPractice();CoverPractice();PickWeapon(3);WaitSteps(28);
                var pane=examples[2];
                var enemy=team[1];
                float oldHeat=enemy.heat;
                ClickSight();WaitSteps(25);
                Expect(coverAim==pane && InScope,view+" aims at intact glass");
                yield return Photo("opticGlass"+view);
                // Reproduce the same crossing at the same height for both shots.
                var beyond=hero.Eye+world.transform.forward*7.2f-Vector3.up*1.2f;
                MoveTo(enemy,beyond);
                Expect(enemy.body.Raycast(new Ray(hero.Eye,world.transform.forward),out var blocked,10)
                    &&blocked.distance>Vector3.Distance(hero.Eye,camTarget),view+" dummy in line behind glass");
                WaitSteps(1,true);
                Expect(pane.life==0&&enemy.heat==oldHeat,view+" first round stopped by pane");
                WaitSteps(17);yield return Photo("opticBreak"+view);
                WaitSteps(49);MoveTo(enemy,beyond);WaitSteps(1,true);
                Expect(enemy.heat>=oldHeat+20 && hero.Loaded==2,view+" same line hits after glass breaks");
                Range();PickWeapon(3);WaitSteps(20);ClickSight();WaitSteps(20);
                var sightline=world.transform.forward;MoveTo(team[1],new Vector3(6,0,-2.8f));WaitSteps(35);
                Expect(Vector3.Angle(sightline,world.transform.forward)<.01f,view+" sight does not track moving opponents");
                Range();PickWeapon(3);WaitSteps(17);ClickSight();WaitSteps(18);
                for(int j=0;j<4;j++){WaitSteps(1,true);WaitSteps(61);}
                Expect(!InScope&&hero.Reloading&&hero.Loaded==0,view+" last shot exits for automatic reload");
                Begin();ClickSight();WaitSteps(2);Expect(!hero.armed&&!aiming&&lens.scope==0,view+" empty spawn clears scope");
            }
            Debug.Log("SIGHT DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
