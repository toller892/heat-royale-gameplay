using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // QA only. Acquire each weapon through the same crate the practice
        // range displays, including its fall, reach test and handoff to both rigs.
        IEnumerator MythicArtTour09()
        {
            Expect(ArsenalArt.ValidateMythics()==16,"eight unique mythics and eight animated signatures");
            int prior=castIndex;
            bool view=fps;
            Title();ChooseCast(1,false);
            for(int id=85;id<=Arsenal.Total;id++)
            {
                fps=true;PracticeCrate(id);
                WaitSteps(100);
                bool acquired=trialDrop.grounded&&ClaimMythic(trialDrop,hero);
                Expect(acquired,"practice crate unlocks "+id);
                if(!acquired)continue;
                WaitSteps(90);
                int slot=hero.weapon;
                Expect(hero.WeaponId(slot)==id && hero.Grade(slot)==6 &&
                       arms.HasForm08(slot,id,6) && hero.model.HasForm08(slot,id,6),
                       "first and third person mesh, nozzle, grade and layers "+id);
                announceUntil=0;
                yield return Photo("myth09-view-"+id);
                ChangeCamera();WaitSteps(16);
                var aim=hero.Pos+new Vector3(.06f,1.29f,.38f);
                var from=hero.Pos+new Vector3(-1.23f,1.48f,1.02f);
                world.transform.SetPositionAndRotation(from,Quaternion.LookRotation(aim-from));
                yield return Photo("myth09-side-"+id);
            }
            fps=view;Title();ChooseCast(prior,false);
            Debug.Log("MYTHIC ART09 COMPLETE errors="+errors);
        }
    }
}
