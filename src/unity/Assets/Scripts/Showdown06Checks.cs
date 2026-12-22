using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator Exercise06()
        {
            CheckSenses();CheckImpact();CheckRotations();
            bool chinese=Zh;
            fps=false;Range();WaitSteps(30);
            Expect(hero.PowerScale==1&&hero.SpeedScale==1&&!hero.Overdrive,"range starts at normal power");
            CycleRangeHeat();WaitSteps(2);
            Expect(hero.heat==84&&hero.PowerScale==1.2f&&hero.SpeedScale==1,"heat up has +20% attack only");
            yield return Photo("charged");
            CycleRangeHeat();WaitSteps(24);
            Expect(hero.heat==94&&hero.PowerScale==1.35f&&hero.SpeedScale==1.10f,"overdrive at 94 degrees");
            yield return Photo("drive3P");
            fps=true;RefreshView();WaitSteps(18);
            yield return Photo("drive1P");
            Zh=false;yield return Photo("driveEN"); Zh=chinese;
            Fire(hero,(team[1].Pos+Vector3.up-hero.Eye).normalized);
            Expect(Mathf.Abs(team[1].heat-82.8f)<.01f,"charged sambal deals 10.8");
            for(int j=0;j<24;j++)Tick(Frame,Vector3.forward,false,false);
            Expect(Mathf.Abs(hero.velocity.z-6.27f)<.1f,"boosted movement measured "+hero.velocity.z);
            Sip(hero);WaitSteps(3);
            Expect(hero.heat==68&&hero.SpeedScale==1&&hero.PowerScale==1,"cooling cancels both bonuses");
            Range();WaitSteps(18);Fire(hero,(team[1].model.ImpactRig.SkullCenter-hero.Eye).normalized);WaitSteps(4);
            yield return Photo("crit");
            Range();MoveTo(team[2],new Vector3(-1.1f,0,-2.8f));team[2].heat=98;
            Heat(team[1],hero,30);WaitSteps(10);
            MoveTo(team[2],new Vector3(-9.5f,0,-5));WaitSteps(22);
            Expect(team[2].alive&&team[2].heat==98,"can escape the moving blast before detonation");
            Range();MoveTo(team[2],new Vector3(5,0,2));
            team[2].heat=98;BurstHeat(new Vector3(5,1,-1),hero);
            Expect(team[2].alive&&team[2].heat==98,"solid storefront stops a shockwave");
            Range();hero.heat=79.99f;
            Expect(hero.PowerScale==1,"79.99 stays normal");hero.heat=80;
            Expect(hero.PowerScale==1.2f&&!hero.Overdrive,"exact 80 starts heat up");hero.heat=90;
            Expect(hero.Overdrive,"exact 90 starts overdrive");
            rotationOverride=1;Begin();WaitSteps(4);
            Expect(!hero.armed&&hero.drinks==0&&hero.heat<37,"training state isolated");
            hero.Get(1);WaitSteps(30);clock=12;weather.At(clock,hero.Pos,true);hero.heat=86;Heat(hero,team[1],12);
            Heat(hero,null,8,0,Vector3.left);Tick(Frame,Vector3.zero,false,false);
            Expect(NearestLime()!=null&&NearestLime().available,"nearby lime guide has live destination");
            yield return Photo("danger");
            for(int k=0;k<4;k++)
            {
                rotationOverride=k;fps=false;Begin();WaitSteps(48);
                yield return Photo("map"+k);
                clock=57;weather.At(clock,hero.Pos,true);hero.heat=92;hero.Get(2);Tick(Frame,Vector3.zero,false,false);
                Zh=(k%2==0)&&chinese;yield return Photo("ring"+k);
                Zh=chinese;
            }
            rotationOverride=-1;Title();
        }

        IEnumerator DistrictChecks()
        {
            yield return null;
            for(int k=0;k<4;k++)
            {
                rotationOverride=k;Begin();
                for(int j=0;j<6500;j++)
                {
                    foreach(var peer in team){peer.heat=36.5f;peer.trigger=2;}
                    Tick(Frame,Vector3.zero,false,false);
                    if(j%160==0)yield return null;
                }
                int safe=0;
                foreach(var peer in team)if(peer!=hero)
                {
                    if(!Climate.Outside(peer.Pos))safe++;
                    else Debug.Log("DISTRICT outside "+k+" "+peer.name+" "+peer.Pos);
                }
                Debug.Log("DISTRICT plan="+k+" safe="+safe+"/15 center="+Climate.Center);
                Expect(safe>=12,"movement into final area "+k);
            }
            rotationOverride=-1;
            Debug.Log("DISTRICT DONE errors="+errors);Application.Quit(errors);
        }
    }
}
