using UnityEngine;
using System.Collections;
using System.IO;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator BladeCheck19()
        {
            yield return null;
            Zh=true;fps=false;Title();ChooseCast(1,false);Challenge.Select(1);
            Browse(90);OpenArmory();Turntable();yield return Photo("19-armory");
            Zh=false;yield return Photo("19-english");Zh=true;
            TryGun();WaitSteps(98);
            Expect(nearMyth==trialDrop&&ClaimMythic(trialDrop,hero),"get melee through armory crate");
            WaitSteps(48);
            Expect(hero.IsMelee&&!hero.IsGun&&hero.HasRounds(hero.weapon)&&!hero.UseRound()&&!hero.StartLoad()&&
                hero.Size(hero.weapon)==0&&hero.Spare==0&&hero.Owns(4),"no magazines and throwable slot stays free");
            hero.Resupply();ClickSight();
            Expect(!aiming&&hero.Loaded==0&&hero.Spare==0,"no zoom or ammo pickup");
            void Stage(bool first)
            {
                Obtain10(90,6,first);yaw=0;pitch=-6;
                MoveTo(team[1],RV(0,0,-8.81f));MoveTo(team[2],RV(0,0,-7.1f));MoveTo(team[3],RV(1.1f,0,-12.6f));
                for(int i=1;i<=3;i++)team[i].heat=39;
                WaitSteps(3);
            }
            foreach(bool first in new[]{false,true}){
                Stage(first);
                string view=first?"fps":"tps";
                yield return Photo("19-swing-"+view+"-idle");
                WaitSteps(1,true);WaitSteps(5);
                Expect(team[1].heat==39,"no instant hit "+view);
                WaitSteps(4);yield return Photo("19-swing-"+view+"-cut");
                Expect(team[1].heat==57&&team[2].heat==39&&team[3].heat==39,"front within reach only "+view+" "+team[1].heat);
                WaitSteps(21);WaitSteps(1,true);WaitSteps(10);
                Expect(team[1].heat==77,"second cut "+view);
                WaitSteps(20);WaitSteps(1,true);WaitSteps(15);
                yield return Photo("19-swing-"+view+"-heavy");
                Expect(!team[1].alive&&hero.eliminations>0,"combo finish "+view);
                Stage(first);
                rangeHeat=hero.heat=68;
                Expect(CastSkill12(),"activate C");
                WaitSteps(17);yield return Photo("19-swing-"+view+"-surge");
                Expect(team[1].heat==71&&team[2].heat==71&&team[3].heat==71&&hero.heat==56&&!CastSkill12(),"spin and capped cooling "+view+" "+team[1].heat+" "+team[2].heat+" "+team[3].heat+" "+hero.heat);
            }
            Stage(true);
            int keep=hero.weapon;WaitSteps(1,true);PickWeapon(keep==1?2:1);WaitSteps(14);
            Expect(team[1].heat==39,"swap cancels before contact");
            Stage(false);
            var wall=new GameObject("QA barrier").AddComponent<BoxCollider>();
            wall.transform.position=RV(0,1.1f,-9.88f);wall.size=RV(3,2.2f,.19f);Physics.SyncTransforms();
            WaitSteps(1,true);WaitSteps(38);CastSkill12();WaitSteps(51);
            Expect(team[1].heat==39&&team[2].heat==39,"solid wall blocks cut and spin");
            RequestLunge19();WaitSteps(19);Expect(team[1].heat==39&&hero.Pos.z< -9.9f,"no dash through cover "+hero.Pos);
            wall.enabled=false;Destroy(wall.gameObject);
            Stage(false);MoveTo(team[1],RV(0,0,-5.8f));MoveTo(team[2],RV(-3,0,-5));
            RequestLunge19();WaitSteps(18);
            Expect(hero.cooldown>2&&hero.Pos.z> -9&&team[1].heat==69&&!CanLunge19(),"right click spends dash for strike "+hero.Pos+" "+team[1].heat);
            for(int map=0;map<4;map++){
                Title();mapChoice13=map;LaunchRound();Land();
                clock=FirstDrop;UpdateDeliveries();
                clock=FirstDrop+Cadence;weather.At(clock,hero.Pos,false);UpdateDeliveries();
                var c=crates[Waves+mythDeck.Length];
                Expect(c.Live&&c.mythic==90&&!c.grounded&&!Climate.Outside(c.pos)&&!hero.armed,"second wave "+map+" "+c.pos);
                clock+=FallTime+.01f;MoveTo(hero,c.pos);UpdateDeliveries();
                Expect(ClaimMythic(c,hero)&&hero.IsMelee&&hero.HasOption,"open match crate "+map);
            }
            Title();Debug.Log("BLADE19 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
