using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator BallisticChecks09()
        {
            int families=0;
            for(int id=1;id<=84;id++)if(IsBallistic(id))families++;
            Expect(families==25,"25 guns use swept live projectile collisions");
            bool wasFps=fps;
            fps=true;Range();EquipTestGun(3,3);WaitSteps(25);
            var target=team[1];
            float initial=target.heat;
            Fire(hero,(Chest(target)-hero.Eye).normalized);
            Expect(bolts.Count==1&&target.heat==initial,"lantern has no instant damage");
            WaitSteps(4);
            Expect(bolts.Count==1&&bolts[0].travel>1.5f&&target.heat==initial,"lantern in flight");
            yield return Photo("09-lantern");
            RangeSlow(true);
            Expect(Mathf.Abs(DrillStep(.05f)-.01f)<.0001f,"fivefold range slow motion");
            yield return Photo("09-lantern-study");
            RangeSlow(false);
            WaitSteps(16);
            Expect(target.heat>initial&&bolts.Count==0,"lantern hits stationary target on arrival");
            Range();EquipTestGun(3,3);WaitSteps(25);
            target=team[1];initial=target.heat;
            Fire(hero,(Chest(target)-hero.Eye).normalized);
            MoveTo(target,target.Pos+Vector3.right*1.35f);
            WaitSteps(18);
            Expect(target.heat==initial,"a sidestep dodges a round already fired");
            foreach(int id in new[]{15,16,28,41,46,73,76,81})
            {
                Range();EquipTestGun(id,3);WaitSteps(28); RangeSlow(true);WaitSteps(1,true);WaitSteps(3);
                yield return Photo("09-flight-"+id);
            }
            fps=wasFps;Range();Expect(!studyShots,"reset exits slow motion");
        }
    }
}
