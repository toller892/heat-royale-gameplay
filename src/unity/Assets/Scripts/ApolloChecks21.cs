using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator ApolloChecks21()
        {
            yield return null;
            Zh=true;fps=true;Title();ChooseCast(1,false);Challenge.Select(1);
            Obtain10(92,6,true);WaitSteps(54);
            bool musicBefore=lobbyMusic;
            if(!musicBefore)SwitchMusic();
            Expect(oracleTheme21.clip&&oracleTheme21.clip.channels==2&&!oracleTheme21.loop&&
                Mathf.Abs(oracleTheme21.clip.length-13)<.02f,"Apollo stereo intro lasts 13 seconds");
            int ammo=hero.Loaded;
            pitch=71;WaitSteps(8);
            Expect(!CastSkill12()&&skillCD12==0,"refund if no exposed rival");
            Expect(!oracleTheme21.isPlaying,"failed lock stays silent");
            pitch=-2.4f;WaitSteps(10);announceUntil=0;
            for(int i=1;i<=3;i++)team[i].heat=39;
            Expect(CastSkill12()&&oracleMark21==team[1]&&hero.Loaded==ammo,"lock center");
            Expect(oracleTheme21.isPlaying&&oracleTheme21.volume>0&&oracleBus21.isPlaying,"Apollo music and effects start together");
            Expect(Horizontal(oracleOrigin21).magnitude>119&&oracleOrigin21.y>36,"outside map "+oracleOrigin21);
            int old=0;
            foreach(int f in new[]{48,93,118,135,144,157,174,191,203,215,228,235,253,318,372,384,460,486,527,545,563,624,708,864,948,1104,1188,1250,1468,1490,1535,1572}){
                for(int j=old+1;j<=f;j++){
                    WaitSteps(1);
                    if(j>=195&&j<228){
                        Vector3 pt=world.WorldToViewportPoint(oracleOrb21);
                        Expect(pt.z>0&&pt.x>.06f&&pt.x<.94f&&pt.y>.10f&&pt.y<.90f,"descent framed "+j+" "+pt);
                    }
                }
                old=f;
                Expect(balls21==Mathf.Clamp(1+Mathf.FloorToInt((f-144)/240f),0,5)&&
                    impacts21==Mathf.Clamp(1+Mathf.FloorToInt((f-228)/240f),0,5),"frame "+f+" released="+balls21+" landed="+impacts21);
                if(f==144){
                    Expect((oracleOrb21-apparition21.Tip).sqrMagnitude<.0002f,"throw from staff");
                    float held=oracleAge21;Pause();
                    Expect(!CastSkill12()&&oracleAge21==held&&!oracleTheme21.isPlaying&&!oracleBus21.isPlaying,"pause");
                    Pause();
                    Expect(oracleTheme21.isPlaying&&oracleBus21.isPlaying,"resume Apollo audio");
                    SwitchMusic();
                    Expect(oracleTheme21.volume==0&&oracleBus21.volume>0&&oracleTheme21.isPlaying,"music switch leaves effects running");
                    SwitchMusic();
                    Expect(oracleTheme21.volume>0&&oracleBus21.isPlaying,"restore Apollo music");
                }
                if(f==708)Expect(oracleTheme21.isPlaying&&oracleLead21>.95f,"opening continues past third throw");
                if(f==864)Expect(!oracleTheme21.isPlaying&&oracleLead21==0&&oracleBus21.isPlaying,"only effects after intro");
                if(f==215||f==460)Expect(Horizontal(oracleOrb21-oracleSite21).sqrMagnitude<.005f,"clear last descent "+f);
                if(f==228)Expect(Mathf.Abs(team[1].heat-53)<.02f,"impact heat "+team[1].heat);
                if(f==318)Expect(Mathf.Abs(team[1].heat-62)<.02f,"tick heat "+team[1].heat);
                if(f==486)Expect(Mathf.Abs(team[1].heat-94.6f)<.05f,"overlap "+team[1].heat);
                yield return Photo("21-apollo-"+f);
            }
            Expect(oracleAge21<0&&balls21==5&&impacts21==5,"five throws finish");
            Expect(!oracleTheme21.isPlaying&&!oracleBus21.isPlaying,"volley releases both sources");
            BeginOracle21(hero,6.25f);
            Expect(Mathf.Abs(oracleTheme21.time-6.25f)<.15f&&Mathf.Abs(oracleBus21.time-6.25f)<.15f,"seek both layers on late snapshot");
            ResetApollo21();
            BeginOracle21(hero,15);
            Expect(!oracleTheme21.isPlaying&&Mathf.Abs(oracleBus21.time-15)<.15f,"late snapshot after intro plays effects only");
            ResetApollo21();
            if(!musicBefore)SwitchMusic();
            Title();
            // Isolate range, terrain and timing from AI movement and weather.
            Obtain10(92,6,true);WaitSteps(49);
            int shots=hero.Loaded;for(int k=1;k<=3;k++)team[k].heat=38;
            WaitSteps(1,true);WaitSteps(37);
            Expect(shots-1==hero.Loaded&&Mathf.Abs(team[1].heat-57)<.02f,"near spear "+team[1].heat);
            MoveTo(hero,RV(0,76,-33));MoveTo(team[1],RV(0,76,0));team[1].heat=38;
            WaitSteps(2);Fire(hero,(Chest(team[1])-hero.Eye).normalized);WaitSteps(22);
            Expect(team[1].heat>=63&&team[1].heat<=67,"distant spear "+team[1].heat);
            Obtain10(92,6,true);WaitSteps(44);
            for(int i=1;i<=3;i++)team[i].heat=38;
            var barrier=new GameObject("Apollo cover check").AddComponent<BoxCollider>();
            barrier.transform.position=RV(-1.3f,1.1f,-2.6f);barrier.size=RV(.16f,2.2f,3);
            Physics.SyncTransforms();
            CastSkill12();
            WaitSteps(75);
            MoveTo(team[1],RV(0,0,-3.6f));WaitSteps(69);
            Vector3 firstStrike=strikes21[0].site;
            Expect(Mathf.Abs(firstStrike.z+3.6f)<.1f,"windup tracks running target");
            MoveTo(team[1],RV(7,0,-6));
            WaitSteps(110);
            Expect(strikes21[0].site==firstStrike&&team[1].heat==38&&team[2].heat==38&&team[3].heat>52,"fixed mark, dodge, wall and splash "+team[1].heat+" / "+team[2].heat+" / "+team[3].heat);
            MoveTo(team[2],firstStrike+RV(0,3.5f,0));Expect(!InPyre21(team[2],strikes21[0]),"floor above is safe");
            MoveTo(team[2],firstStrike+RV(0,0,-5.6f));Expect(!InPyre21(team[2],strikes21[0]),"beyond 5.5 m is safe");
            barrier.enabled=false;Destroy(barrier.gameObject);
            PickWeapon(2);WaitSteps(10);Expect(oracleAge21>4&&!CastSkill12(),"persistent through swap");
            Title();Expect(oracleAge21<0&&skillCD12==0&&!oracleTheme21.isPlaying&&!oracleBus21.isPlaying,"return to title resets the volley");
            for(int map=0;map<4;map++){
                Title();mapChoice13=map;LaunchRound();Land();
                for(int wave=0;wave<=5;wave++){
                    clock=FirstDrop+wave*Cadence;weather.At(clock,hero.Pos,false);UpdateDeliveries();
                }
                var box=crates[Waves+mythDeck.Length+2];
                Expect(dispatched==6&&box.Live&&box.mythic==92&&!box.grounded&&clock==136&&!Climate.Outside(box.pos),"oracle wave on "+map+" "+box.pos);
                clock+=FallTime+.01f;MoveTo(hero,box.pos);UpdateDeliveries();
                Expect(ClaimMythic(box,hero)&&SkillId12()==92,"open oracle crate "+map);
            }
            // Every wave survives changes of frame step, and does not depend on
            // whether a new target is available or the first shot was lethal.
            foreach(var frame in new[]{1/24f,1/120f}){
                Title();mapChoice13=0;Obtain10(92,6,true);WaitSteps(54);
                Expect(CastSkill12(),"repeat cast "+frame);
                for(int j=1;j<=3;j++)team[j].alive=false;
                float elapsed=0;int launched=0;
                while(elapsed<26.36f){
                    AdvanceApollo21(frame,false);elapsed+=frame;
                    if(balls21!=launched){
                        float due=ThrowAt21+launched*Gap21;
                        Expect(Mathf.Abs(elapsed-due)<frame+.002f,"release "+(launched+1)+" at "+elapsed+" step "+frame);launched++;
                    }
                }
                Expect(launched==5&&impacts21==5&&oracleAge21<0,"no spare projectile "+frame);
            }
            Title();
            Debug.Log("APOLLO21 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
