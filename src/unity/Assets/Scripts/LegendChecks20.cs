using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator LegendChecks20()
        {
            yield return null;
            Title();Zh=true;fps=true;
            Range();EquipTestGun(1,4);WaitSteps(6);
            Expect(!CastSkill12()&&skillCD12==0,"epic excluded");
            var names=new HashSet<string>();var cn=new HashSet<string>();
            int launched=0;
            for(int id=1;id<=Arsenal.Count;id++)
            {
                Range();EquipTestGun(id,5);
                for(int i=1;i<=3;i++)team[i].heat=38;
                MoveTo(team[1],hero.Pos+Vector3.forward*4.3f);
                yaw=0;pitch=-7;
                hero.heat=rangeHeat=68;WaitSteps(8);
                var label=LegendText20(id);
                Expect(names.Add(label.name)&&cn.Add(label.cn)&&label.zh.Length>0&&label.detail.Length>0&&
                    SkillName12(id)==label.cn&&SkillDescription12(id)==label.zh,"localized skill "+id);
                if(id==2)
                {
                    pitch=66;WaitSteps(3);Expect(!CastSkill12()&&skillCD12==0,"missing lock refunds cast");
                    pitch=-7;WaitSteps(3);
                }
                int ammo=hero.Loaded;float bomb=hero.bombCD;
                var origin=hero.Pos;var spot=team[1].Pos;
                bool cast=CastSkill12();
                if(cast)launched++;
                Expect(SkillId12()==id&&cast&&skillCD12==4&&hero.Loaded==ammo&&hero.bombCD==bomb,
                    "legendary skill, shared cooldown and ammo "+id);
                if(id==54)
                {
                    EquipTestGun(4,5);
                    Expect(!CastSkill12(),"swap cannot evade cooldown");
                }
                if(id==1||id==17||id==21||id==53||id==67||id==84)
                {
                    WaitSteps(id==53||id==84?15:5);
                    yield return Photo("20-legend-"+id);
                }
                Expect(!CastSkill12(),"second cast denied "+id);
                WaitSteps(id==56?127:id==40||id==70?68:id==54?61:32);
                bool effect=team[1].heat>38||team[2].heat>38||team[3].heat>38||hero.heat<68||
                    legendBuff20==id||(id==30&&hero.Spare>hero.Size(hero.weapon));
                Expect(effect,"legend changed a target or owner "+id+" heat "+team[1].heat);
                switch(id)
                {
                    case 1: Expect(team[1].heat==56,"both lanes hit at their crossing");break;
                    case 2: Expect(team[1].Pos.z<spot.z-1,"fishhook pulls");break;
                    case 4: Expect(hero.Pos.z>origin.z+1&&hero.weaponMove>1,"tailwind movement boost");break;
                    case 9: Expect(Traits(team[1]).root>clock,"tile seal trips");break;
                    case 11: Expect(team[1].Pos.z>spot.z+1,"monsoon push");break;
                    case 19: WaitSteps(11);Expect(team[1].heat==59,"delayed lion bite");break;
                    case 25: Expect(!hero.grounded&&Traits(hero).updraft>clock,"wingover air time");break;
                    case 26: Expect(veils.Count>0&&Traits(hero).quiet>clock&&hero.weaponMove>1,"smoke and silent acceleration");break;
                    case 30: Expect(hero.Spare==2*hero.Size(1)&&hero.weaponMove>1,"resupply reserve and speed");break;
                    case 32: Expect(Traits(team[1]).frozen>clock,"wing clip slows");break;
                    case 40: Expect(team[1].heat==60,"time bomb follows up");break;
                    case 53: Expect(team[1].heat==56,"petal overlap capped");break;
                    case 54: Expect(team[1].heat==55,"fuse retains payload after swap");break;
                    case 72: Expect(Traits(hero).weatherSafe>clock&&hero.weaponMove>1,"shade timer and acceleration");break;
                    case 79: Expect(hero.heat==60,"lime credit nearby refund");break;
                    case 84: Expect(team[1].heat==59,"durian explosion and secondary ring");break;
                }
                if(id==61){float hit=team[1].heat;WaitSteps(27);Expect(hit==team[1].heat,"silk touches each rival once");}
                if(id==66)Expect(guard12>1,"umbrella guard");
                if(id==84)Expect(hero.weapon==4&&hero.bombCD==0,"dedicated throwable slot stays ready");
            }
            Range();EquipTestGun(59,5);WaitSteps(5);
            var wall=new GameObject("Legend test wall").AddComponent<BoxCollider>();
            wall.transform.position=hero.Pos+new Vector3(0,2,2);
            wall.size=new Vector3(16,5,.32f);Physics.SyncTransforms();
            float before=team[1].heat;
            Expect(CastSkill12(),"cast into wall");WaitSteps(55);
            Expect(team[1].heat==before,"lob stops at barrier");
            wall.enabled=false;Destroy(wall.gameObject);
            Begin();ArmSlot(hero,1,4,5,true);hero.Select(1);WaitSteps(4);
            Expect(CastSkill12()&&skillCD12==12,"match cooldown 12s");
            Title();
            Expect(launched==84&&legendBuff20==0&&skillCD12==0&&pulses.Count==0,"84 distinct legendary casts and lobby reset");
            Debug.Log("LEGEND20 DONE errors="+errors+" casts="+launched);
            Application.Quit(errors);
        }
    }
}
