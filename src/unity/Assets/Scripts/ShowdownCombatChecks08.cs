using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Separate gameplay assertions from mesh and catalogue sweeps.
        IEnumerator CombatChecks08()
        {
            fps=true;Range();WaitSteps(16);
            float[] values={6,3,4,5,2.5f,3.5f,5,4,2,7,4};
            int scopes=0;
            for(int i=0;i<values.Length;i++)
            {
                int slot=i%3+1;
                ArmSlot(hero,slot,i==10?83:31+i,5,true);hero.Select(slot);
                WaitSteps(3);ClickSight();WaitSteps(18);
                float factor=Mathf.Tan(36*Mathf.Deg2Rad)/Mathf.Tan(.5f*world.fieldOfView*Mathf.Deg2Rad);
                if(InScope&&Mathf.Abs(values[i]-factor)<.005f&&Mathf.Abs(AimScale*factor-1)<.002f)scopes++;
                ClickSight();WaitSteps(11);
                Expect(!InScope&&sightGun==0,"optic toggle "+i);
            }
            Expect(scopes==11,"11 optics and sensitivity independent of loadout slot "+scopes);
            yield return null;
            Range();EquipTestGun(1,5);WaitSteps(20);
            Actor t=team[1];
            float before=t.heat;
            Fire(hero,(Chest(t)-hero.Eye).normalized);
            Expect(t.heat==before,"hipfire gap between twin emitters");
            ClickSight();WaitSteps(24);
            Fire(hero,(Chest(t)-hero.Eye).normalized);
            Expect(Mathf.Abs(t.heat-before-10)<.01f,"aimed twin emitters converge");
            Range();EquipTestGun(31,5);WaitSteps(16);
            int start=hero.Loaded;
            WaitSteps(52,true);
            Expect(hero.Loaded==start&&charge>=.799f,"chimes hold for charge");
            WaitSteps(1);
            Expect(hero.Loaded==start-1&&charge==0,"chimes fires on release");
            Range();EquipTestGun(40,3);WaitSteps(18);
            before=t.heat;Fire(hero,(Chest(t)-hero.Eye).normalized);
            Expect(Mathf.Abs(t.heat-before-15.6f)<.02f,"civet initial 60 percent");
            WaitSteps(67);
            Expect(Mathf.Abs(t.heat-before-15.6f)<.02f,"civet fuse remains armed");
            WaitSteps(7);
            Expect(Mathf.Abs(t.heat-before-26)<.02f,"civet second stage at 1.2 seconds");
            Range();EquipTestGun(71,5);WaitSteps(15);
            for(int j=0;j<3;j++)
            {
                Fire(hero,(Chest(t)-hero.Eye).normalized);WaitSteps(15);
            }
            hero.heat=rangeHeat=58;Reload(hero,true);
            Expect(Traits(hero).chill==0&&Mathf.Abs(hero.heat-55)<.01f,"three hits vent on manual reload");
            Range();EquipTestGun(59,5);WaitSteps(16);
            WaitSteps(1,true);WaitSteps(2);WaitSteps(1,true);
            Expect(hero.bombCD>3&&!fruitPool.Exists(b=>b.owner==hero),"sugar pop second click detonates in flight");
            Range();EquipTestGun(63,5);WaitSteps(16);
            for(int k=0;k<3;k++)
            {
                hero.trigger=0;Fire(hero,new Vector3(.22f*(k-1),-.31f,1).normalized);
                WaitSteps(3);
            }
            Expect(machines.Count==2,"two live gadgets per owner");
            WaitSteps(12);
            foreach(var m in machines)m.until=clock+.01f;
            WaitSteps(3);
            Expect(machines.Count==0,"gadgets release after expiry");
            Debug.Log("COMBAT 08 DONE errors="+errors);
            yield return null;
        }
    }
}
