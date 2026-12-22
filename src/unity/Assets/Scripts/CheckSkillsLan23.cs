using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        int qaSkills23;
        // Four native players. All three peers send the actual input bit through
        // LAN. Stage the weapons and reset the cooldown between exercises only.
        IEnumerator CheckSkillsLan23(bool photo)
        {
            const float dt=1f/30;
            bool host=lan23.IsHost;
            bool apolloIntro=false,apolloTail=false,soloScore=false;
            if(!lobbyMusic)SwitchMusic();
            int[,] kit={{89,87,85,86},{90,88,86,85},{89,92,91,88}};
            Vector3[] pads={new Vector3(0,0,-6),new Vector3(0,0,-10),new Vector3(3,0,-8),new Vector3(-3,0,-8)};
            float[] headings={180,0,-56,56};
            float timeout=Time.realtimeSinceStartup+135;
            int stage=-1,triggered=-1,accepted=0,shots=0,fields=0;
            float stageAt=0,when=-1;
            bool anthem=false,warning=false,sun=false,apollo=false,simultaneous=false,guard=false,remoteGuard=false,melee=false,pose=false,pic=false,firePic=false;
            fps=true;Zh=true;RefreshView();
            while(Time.realtimeSinceStartup<timeout){
                yield return null;
                UpdateLan23(dt,false);
                if(invalid23||!inBattle23||finished23)break;
                if(host){
                    if(stage<0||(when>=0&&clock-when>(stage==2?26.5f:4f))){
                        if(++stage==3){
                            Finish23();Broadcast23(0,true);
                            for(int j=0;j<25;j++){yield return null;lan23.Poll();}
                            break;
                        }
                        if(stage==0){
                            clock=11;
                            ArmSlot(hero,1,24,5,true);hero.Select(1);
                            Expect(!CastSkill12()&&skillCD12==0,"LAN blocks legendary, no cooldown");
                            for(int j=4;j<16;j++)MoveTo(team[j],new Vector3((j-10)*1.2f,0,5));
                        }
                        AdvanceSkills12(40);
                        for(int j=0;j<4;j++){
                            var a=team[j];MoveTo(a,pads[j]);a.heat=54;a.trigger=a.sip=a.dash=0;
                            ArmSlot(a,1,kit[stage,j],6,true);a.Select(1);
                        }
                        stageAt=clock;when=-1;
                        Debug.Log("LAN23 SKILLS start "+stage+" at "+clock);
                    }
                    clock+=dt;RestoreApolloLight21();RestoreSky20();
                    foreach(var a in team)a.heat=Mathf.Min(a.heat,62);
                    AdvanceSkills12(dt);TickSun20(dt,false);AdvanceApollo21(dt,false);StepBlade19();PulseTick(dt);
                    weather.At(clock,hero.Pos,true);
                    yaw=hero.yaw=180;pitch=hero.pitch=-6;
                    CameraPose(dt);
                    if(triggered!=stage&&clock-stageAt>.3f){
                        triggered=stage;
                        Expect(CastSkill12()&&skillCD12>0&&!CastSkill12(),"host C and double-cast block "+stage);
                    }
                    for(int j=1;j<4;j++)StepGuest23(team[j],dt);
                    if(when<0&&skills23[0].remaining>0&&skills23[1].remaining>0&&skills23[2].remaining>0&&skills23[3].remaining>0){
                        when=clock;
                        Expect(skills23[1].span==(stage==2?38:16)&&skills23[2].span==(stage==2?32:16),"four independent clocks "+stage);
                        if(stage==2)Expect(oracleOwner21==team[1]&&sunOwner20==team[2]&&!sunLift20&&!oracleWatch21,"guest summons preserve host camera");
                    }
                    if(when<0&&clock-stageAt>6){Expect(false,"guest request timed out "+stage+" "+skills23[1].remaining+"/"+skills23[2].remaining+"/"+skills23[3].remaining);break;}
                    foreach(var a in team)if(a.alive)a.Animate(clock,dt);
                    arms.Drive(hero);arms.Equip(hero.weapon);
                    if(fps)arms.Pose(clock,dt,hero.pace,hero.armed,hero.shot,hero.sip,hero.dash,pitch,hero.heat);
                    fx.Tick(dt);TickTags(dt);Broadcast23(dt,false);
                    // This scenario advances the skill simulation without the main combat loop.
                    HostCompleted23();
                }else{
                    yaw=headings[self23];pitch=-6;
                    int id=SkillId12();
                    for(int j=0;j<3;j++)if(kit[j,self23]==id)stage=j;
                    bool press=stage>=0&&triggered!=stage&&skillCD12==0;
                    if(press)triggered=stage;
                    PlayGuest23(dt,Vector3.zero,false,press?Cast23:0);
                }
                if(stage>=0&&skillCD12>0)accepted|=1<<stage;
                guard|=guard12>0;
                foreach(var cast in skillCast12){
                    if(cast.id==89&&cast.owner==ByWire23(0))remoteGuard=true;
                    if(cast.id==87&&cast.owner==ByWire23(1))pose=true;
                }
                melee|=stage==1&&ByWire23(0).trigger>.5f;
                if(starAge20>=0){
                    anthem|=anthem231.clip&&anthem231.isPlaying;
                    sun|=sunOwner20==ByWire23(2)&&LocalSunShield23==(self23==2&&starAge20<3);
                    simultaneous|=oracleAge21>=0;
                }
                if(oracleAge21>=0){
                    apolloIntro|=oracleTheme21.isPlaying&&oracleTheme21.volume>0;
                    soloScore|=starAge20>=0&&oracleLead21>.99f&&anthem231.volume<.01f&&starBus20.volume>0;
                    apolloTail|=oracleAge21>13.1f&&!oracleTheme21.isPlaying&&oracleBus21.isPlaying;
                    if(oracleAge21>=4.1f&&oracleAge21<8.8f)warning|=PreviousFire23(ByWire23(0))>0;
                    apollo|=oracleOwner21==ByWire23(1)&&(!oracleWatch21||self23==1);
                    shots=Mathf.Max(shots,balls21);fields=Mathf.Max(fields,impacts21);
                }
                if(photo&&!pic&&oracleAge21>1.15f&&self23<=2){pic=true;yield return Photo("23-skills-sky-"+self23);}
                if(photo&&!firePic&&oracleAge21>4.1f&&self23==0){firePic=true;yield return Photo("23-skills-burn");}
            }
            Expect(qaSkills23==255&&accepted==7,"all eight cast cues="+qaSkills23+" personal cooldowns="+accepted);
            Expect(guard==host&&remoteGuard&&melee&&pose,"guard ownership, world ward, spin and thunder");
            Expect(anthem&&!anthem231.isPlaying,"LAN star music starts and stops");
            Expect(apolloIntro&&soloScore&&apolloTail&&!oracleTheme21.isPlaying,"LAN Apollo intro, overlapping star and effects-only tail");
            Expect(warning,"first burn warning survives second lock");
            Expect(sun&&apollo&&simultaneous&&shots==5&&fields==5,"shared sky, five releases="+shots+" and landings="+fields);
            Expect(finished23&&!invalid23&&Time.realtimeSinceStartup<timeout&&starAge20<0&&oracleAge21<0,"skills match clean finish");
        }
    }
}
