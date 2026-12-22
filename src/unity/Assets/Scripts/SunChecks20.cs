using System.Collections;
using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator SunChecks20()
        {
            yield return null;Zh=true;fps=true;Title();ChooseCast(1,false);Challenge.Select(1);
            Obtain10(91,6,true);WaitSteps(50);int bullets=hero.Loaded;
            MoveTo(team[2],RV(1.3f,0,-2.8f));
            for(int j=1;j<=3;j++)team[j].heat=39;
            WaitSteps(1,true);WaitSteps(19);
            Expect(hero.Loaded==bullets-1&&team[1].heat>=51&&team[2].heat==44,"direct and splash "+team[1].heat+"/"+team[2].heat);
            foreach(int id in new[]{91,85,86,87,88,89,90}){
                Obtain10(id,6,true);WaitSteps(51);
                for(int j=1;j<=3;j++)team[j].heat=39;
                if(id==91)rangeHeat=hero.heat=41;
                Expect(CastSkill12(),"cast "+id);
                if(id==91){
                    Expect(anthem231.clip&&anthem231.clip.channels==2&&Mathf.Abs(anthem231.clip.length-10)<.03f&&!anthem231.loop,"stereo 10 s solar music loaded");
                    bool pref=lobbyMusic;
                    if(!lobbyMusic)SwitchMusic();
                    Expect(anthem231.volume>0&&anthem231.isPlaying,"star score starts with solar cast");
                    SwitchMusic();
                    Expect(anthem231.volume==0&&starBus20.volume>0,"music off keeps immunity cue");
                    SwitchMusic();
                    Expect(anthem231.volume>0&&anthem231.isPlaying,"music restored without restart");
                    if(!pref)SwitchMusic();
                    int last=0;
                    foreach(int n in new[]{22,51,76,120,180,210,350,555,600}){
                        WaitSteps(n-last);last=n;
                        Expect(Mathf.Abs(hero.heat-(41+4*Mathf.Max(0,n/60f-3)))<.016f&&
                            Mathf.Abs(team[1].heat-(39+4*n/60f))<.016f,"star t="+n+" hero="+hero.heat+" rival="+team[1].heat);
                        if(n==120){Pause();Expect(!CastSkill12()&&starAge20>1.99f,"pause and cooldown");Pause();}
                        yield return Photo("20-sun-"+n);
                    }
                    Expect(!anthem231.isPlaying&&starAge20<0&&skillCD12<=0,"ten second end "+starAge20+" / "+skillCD12);
                    WaitSteps(30);Expect(Mathf.Abs(hero.heat-69)<.02f,"no residual damage");
                }
                else{
                    WaitSteps(new[]{22,36,28,30,39,22}[id-85]);
                    yield return Photo("20-panorama-"+id);
                }
            }
            Obtain10(91,6,false);WaitSteps(50);CastSkill12();
            WaitSteps(86);yield return Photo("20-sun-tps");
            Title();Expect(starAge20<0&&skillCD12==0,"title clears solar state");
            // Use actual match actors and map volumes, advancing the ability
            // clock alone so ordinary weather, movement and combat cannot mask the dose.
            for(int map=0;map<4;map++){
                Title();mapChoice13=map;LaunchRound();Land();
                for(int wave=0;wave<=3;wave++){
                    clock=FirstDrop+wave*Cadence;weather.At(clock,hero.Pos,false);UpdateDeliveries();
                }
                var box=crates[Waves+mythDeck.Length+1];
                Expect(dispatched==4&&box.Live&&box.mythic==91&&!box.grounded&&clock==84&&!Climate.Outside(box.pos),"solar wave 84s on "+map+" "+box.pos);
                clock+=FallTime+.01f;MoveTo(hero,box.pos);UpdateDeliveries();
                Expect(ClaimMythic(box,hero)&&SkillId12()==91,"open solar box "+map);
                Vector3 roof=map switch{0=>RV(0,0,5),1=>RV(9,0,-16),2=>RV(-57,15,10),_=>RV(0,1,0)};
                var outdoors=map switch{0=>RV(0,0,-10),1=>RV(0,0,-12),2=>RV(-5,15,8),_=>RV(-18,0,0)};
                Expect(Climate.Inside(roof)&&!Climate.Inside(outdoors),"shelter pair "+map);
                foreach(var a in team){
                    MoveTo(a,a.id==2?roof:outdoors+Vector3.forward*(a.id%4)*.63f);
                    a.heat=40;
                }
                Expect(CastSkill12()&&skillCD12==32&&!CastSkill12(),"solar cast and shared match cooldown "+map);
                int before=hero.eliminations;
                team[3].heat=99;
                TickSun20(2.95f,false);
                Expect(team[2].heat==40&&hero.heat==40&&!team[3].alive&&hero.eliminations==before+1,"shelter, immunity, KO credit "+map);
                MoveTo(team[1],roof);MoveTo(team[2],outdoors);
                TickSun20(.15f,false);
                Expect(Mathf.Abs(hero.heat-40.4f)<.002f&&Mathf.Abs(team[2].heat-40.6f)<.002f,"crossing immunity and leaving shelter "+map);
                MoveTo(hero,roof);TickSun20(4,false);
                Expect(Mathf.Abs(team[1].heat-51.8f)<.002f&&Mathf.Abs(hero.heat-40.4f)<.002f,"caster and rival step inside "+map);
                MoveTo(hero,outdoors);
                TickSun20(3.06f,false);
                bool all=true;
                foreach(var a in team)if(a.id>3&&Mathf.Abs(a.heat-80)>.002f)all=false;
                Expect(all&&Mathf.Abs(hero.heat-52)<.002f&&starAge20<0,"all exposed opponents and exact 10s cutoff "+map);
            }
            CheckGuestSun23();
            Title();OpenArmory();Browse(1);catalogRank=5;Turntable();yield return Photo("20-legend-menu");
            Zh=false;yield return Photo("20-legend-menu-en");Zh=true;CloseArmory();
            Obtain10(91,6,true);WaitSteps(46);CastSkill12();
            WaitSteps(45);Vector3 axis=sunDir20;yaw+=84;WaitSteps(3);
            Expect(!sunLift20&&sunDir20==axis,"look input breaks sky lift, star stays fixed");
            WaitSteps(40);PickWeapon(2);WaitSteps(140);
            Expect(hero.heat>37&&hero.WeaponId(hero.weapon)!=91&&!CastSkill12(),"swapping guns cannot evade burn or reset cooldown");
            Title();
            Debug.Log("SUN20 DONE errors="+errors);Application.Quit(errors);
        }
        void CheckGuestSun23()
        {
            Title();mapChoice13=0;LaunchRound();Land();
            foreach(var a in team){
                MoveTo(a,a.id==2?RV(0,0,5):RV(0,0,-10)+Vector3.forward*(a.id%4)*.63f);
                a.heat=40;
            }
            var caster=team[1];
            caster.yaw=53;team[3].heat=99;
            int before=caster.eliminations;
            SummonSun20(caster);TickSun20(2.95f,false);
            Vector3 axis=sunDir20;
            Expect(!sunLift20&&!LocalSunShield23&&Mathf.Abs(hero.heat-51.8f)<.002f&&caster.heat==40&&
                team[2].heat==40&&!team[3].alive&&caster.eliminations==before+1,"guest solar ownership, heat, shelter and KO");
            // The same wire id is the local avatar only on the casting peer.
            int priorSelf=self23;
            try{
                using var bytes=new MemoryStream();
                using var writer=new BinaryWriter(bytes);
                using var reader=new BinaryReader(bytes);
                WriteSun23(writer);writer.Flush();
                foreach(int slot in new[]{1,2,0}){
                    self23=slot;ResetSun20();bytes.Position=0;
                    ReadSun23(reader);TickGuestSun23(.05f,false);
                    Expect(Mathf.Abs(anthem231.time-2.95f)<.12f,"late snapshot cues music from star age "+slot);
                    Expect(LocalSunShield23==(slot==1)&&sunOwner20==ByWire23(1)&&sunDir20==axis&&
                        Mathf.Abs(starAge20-2.95f)<.001f&&Mathf.Abs(hero.heat-51.8f)<.002f&&bytes.Position==bytes.Length,
                        "solar snapshot mapping and no guest damage "+slot);
                }
            }finally{self23=priorSelf;}
            TickSun20(.15f,false);
            Expect(Mathf.Abs(caster.heat-40.4f)<.002f&&Mathf.Abs(hero.heat-52.4f)<.002f,"guest grace splits at 3 s");
            TickSun20(7,false);
            Expect(starAge20<0&&sunOwner20==null&&Mathf.Abs(caster.heat-68)<.002f&&
                Mathf.Abs(hero.heat-80)<.002f&&team[2].heat==40,"guest solar ten second cutoff and reset");
        }
    }
}
