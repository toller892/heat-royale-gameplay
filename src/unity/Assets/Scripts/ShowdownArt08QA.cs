using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        internal bool HasForm08(int slot,int id,int rank)
        {
            var expected=ArsenalArt.Shape(id,rank);
            int layer=firstPerson?9:10;
            var renderer=shell[slot];
            // The original dual prop's authored tip lies between its barrels.
            // Check both ports against mesh measurements, independent of pose.
            if(id==21&&(Vector3.Distance(Port19(slot,true),new Vector3(0,.01210f,.72201f))>.001f||
                Vector3.Distance(Port19(slot,false),new Vector3(-.32593f,.13583f,.91153f))>.001f))return false;
            return renderer.gameObject.layer==layer &&
                renderer.GetComponent<MeshFilter>().sharedMesh==expected.mesh &&
                renderer.sharedMaterial.GetFloat("_Grade")==rank &&
                (slot==4||(flashes[slot].localPosition==(id==21?Port19(slot,true):expected.tip)&&flashes[slot].gameObject.layer==layer));
        }
    }
    public sealed partial class Showdown
    {
        // Enter from the native QA route. Preserve the caller's default camera
        // and actor so the match and UI scenarios can run in either order.
        IEnumerator ArtTour08()
        {
            Expect(ArsenalArt.ValidateAll()==504,"420 weapon finishes and 84 animated signatures");
            int prior=castIndex;
            bool view=fps;
            Title();ChooseCast(1,false);
            fps=true;
            Range();
            int both=0;
            for(int id=1;id<=84;id++)
            {
                // Deliberately put the rifles and fans in alternate slots.
                int slot=Arsenal.IsThrow(id)?4:1+id%3;
                for(int rank=1;rank<=5;rank++)
                {
                    ArmSlot(hero,slot,id,rank,true);
                    if(arms.HasForm08(slot,id,rank)&&hero.model.HasForm08(slot,id,rank))both++;
                }
                if(id%21==0)yield return null;
            }
            Expect(both==420,"muzzle anchors, mesh, finish and layers for both rigs "+both+"/420");
            foreach(int id in new[]{81,82,83,84,21,31})
            {
                fps=true;Range();EquipTestGun(id,3);WaitSteps(31);
                announceUntil=0;
                yield return Photo("art08-near-"+id);
                if(!Arsenal.IsThrow(id))
                {
                    var tip=arms.ViewTip;
                    Expect(tip.z>0&&tip.x>.34f&&tip.x<.95f&&tip.y<.49f&&tip.y>.14f,
                        "resting muzzle visible and below reticle "+id+" "+tip);
                }
                ChangeCamera();WaitSteps(12);
                var aim=hero.Pos+new Vector3(.06f,1.29f,.38f);
                var from=hero.Pos+new Vector3(-1.23f,1.48f,1.02f);
                world.transform.SetPositionAndRotation(from,Quaternion.LookRotation(aim-from));
                yield return Photo("art08-side-"+id);
            }
            for(int rank=1;rank<=5;rank++)
            {
                fps=true;Range();EquipTestGun(1,rank);WaitSteps(29);announceUntil=0;
                WaitSteps(1,true);WaitSteps(5);
                yield return Photo("art08-grade-"+rank);
                if(rank==5)
                {
                    Expect(ArsenalFX.pool[1].life>0&&ArsenalFX.pool[1].id==1,
                        "legendary contact starts the matching 3D emblem");
                    WaitSteps(8);yield return Photo("art08-crest-early");
                    WaitSteps(18);yield return Photo("art08-crest-mid");
                    WaitSteps(62);
                    Expect(ArsenalFX.pool[1].life==0,"legendary contact releases its draw slot");
                }
            }
            fps=view;Title();ChooseCast(prior,false);
            Debug.Log("KOPI ART08 COMPLETE errors="+errors);
        }
    }
}
