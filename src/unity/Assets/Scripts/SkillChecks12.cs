using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator SkillChecks12()
        {
            yield return null;
            Zh=true;fps=true;Title();OpenArmory();Browse(85);catalogRank=6;Turntable();
            yield return Photo("skill-armory12");
            CloseArmory();Range();
            Expect(SkillId12()==0&&!CastSkill12()&&skillCD12==0,"ordinary fire has no skill");
            EquipTestGun(24,5);
            Expect(SkillId12()==24&&CastSkill12()&&skillCD12==4,"legendary active");
            for(int id=85;id<=89;id++){
                fps=id!=88;
                PracticeCrate(id);WaitSteps(92);
                Expect(ClaimMythic(trialDrop,hero)&&SkillId12()==id,"mythic crate skill "+id);
                WaitSteps(114);
                for(int n=1;n<=3;n++)team[n].heat=39;
                if(id==88){
                    CycleRangeHeat();
                    MoveTo(team[1],hero.Pos+Vector3.forward*3);
                }
                if(id==87){
                    pitch=67;WaitSteps(5);
                    Expect(!CastSkill12()&&skillCD12==0,"no lock refunds cast");
                    pitch=-2.4f;WaitSteps(8);
                }
                if(id==86)yield return Photo("skill-ready12");
                if(id==85){
                    ToggleExam();WaitSteps(20);
                    Expect(examining==id,"inspect before cast");
                }
                int ammo=hero.Loaded;
                requestSkill12=true;WaitSteps(1);
                Expect(skillCD12>3.95f&&examining==0&&hero.Loaded==ammo,"cast and no ammo cost "+id);
                var leftTime=skillCD12;
                Pause();Expect(!CastSkill12()&&leftTime==skillCD12,"paused "+id);Pause();
                int frames=id==85?24:id==86?56:id==87?12:id==88?22:32;
                WaitSteps(frames);yield return Photo("skill-"+id);
                if(id==89){ChangeCamera();WaitSteps(9);yield return Photo("skill-guard3p12");}
                if(id==86)Expect(Traits(team[1]).frozen>clock&&team[1].heat>39,"ice slows and pulses");
                if(id==88)Expect(Mathf.Abs(hero.heat-66)<.01f&&team[1].heat>39&&(team[1].Pos-hero.Pos).magnitude>3.25f,"whale cools and repels");
                if(id==89)Expect(guard12>2&&guard12<3,"guard time");
                Expect(!CastSkill12(),"blocks double cast "+id);
                WaitSteps(65);
                if(id==85)Expect(Mathf.Abs(team[1].heat-68)<.01f&&team[2].heat==39,"dragon hits once in lane");
                if(id==87)Expect(Mathf.Abs(team[1].heat-72)<.01f,"three lightning strikes");
                var old=hero.weapon;PickWeapon(old==1?2:1);WaitSteps(2);PickWeapon(old);
                Expect(!CastSkill12()&&skillCD12>0,"swap lockout "+id);
                // Measure from the actual cast, regardless of the sample frame for each visual.
                int elapsed=frames+65+2+(id==89?9:0);
                WaitSteps(239-elapsed);
                Expect(skillCD12>0&&skillCD12<.018f&&!CastSkill12(),"locked until final frame "+id);
                WaitSteps(1);
                if(id==86)Expect(Mathf.Abs(team[1].heat-63)<.01f&&Traits(team[1]).frozen<clock,"six pulses then expires");
                Expect(skillCD12==0&&guard12==0,"recharged "+id);
            }
            fps=true;
            PracticeCrate(86);WaitSteps(94);ClaimMythic(trialDrop,hero);WaitSteps(99);
            ClickSight();WaitSteps(30);
            Expect(InScope&&CastSkill12()&&InScope,"scope retained on frost cast");
            WaitSteps(15);yield return Photo("skill-scope12");
            // A solid wall across the range isolates all three practice targets.
            var wall=new GameObject("Skill test wall");
            wall.transform.position=new Vector3(0,1.65f,-8.15f);
            wall.AddComponent<BoxCollider>().size=new Vector3(16,3.4f,.25f);
            Physics.SyncTransforms();
            for(int id=85;id<=88;id++){
                PracticeCrate(id);WaitSteps(94);ClaimMythic(trialDrop,hero);WaitSteps(16);
                if(id==88)MoveTo(team[1],hero.Pos+Vector3.forward*4.2f);
                var target=team[1];var start=target.heat;var at=target.Pos;
                var cast=CastSkill12();
                WaitSteps(83);
                Expect(cast==(id!=87)&&target.heat==start&&Traits(target).frozen<=clock&&
                    Mathf.Abs(target.Pos.z-at.z)<.08f,"solid cover blocks skill "+id);
            }
            wall.SetActive(false);Destroy(wall);
            Range();CoverPractice();
            var obstacle=examples[coverDrill];
            ArmSlot(hero,1,85,6,true);hero.Select(1);WaitSteps(8);
            Expect(CastSkill12(),"dragon at cover");
            WaitSteps(46);
            Expect(obstacle.life==0,"dragon breaks first cover");
            Begin();clock=30;
            ArmSlot(hero,1,89,6,true);hero.Select(1);WaitSteps(8);
            hero.heat=40;lastPlayerHit=-10;Heat(hero,team[1],12);float normal=hero.heat-40;
            hero.heat=40;lastPlayerHit=-10;
            Expect(CastSkill12()&&skillCD12==16,"full match cooldown");
            Heat(hero,team[1],12);
            Expect(normal>.1f&&Mathf.Abs(hero.heat-40-.4f*normal)<.001f,"60 percent mitigation");
            ArmSlot(hero,2,85,6,true);hero.Select(2);WaitSteps(12);
            Expect(!CastSkill12(),"shared between mythics");
            yield return Photo("skill-street12");
            Title();
            Expect(skillCD12==0&&guard12==0&&pulses.Count==0&&skillCast12.Count==0,"return to lobby clears skills");
            Debug.Log("SKILLS12 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
