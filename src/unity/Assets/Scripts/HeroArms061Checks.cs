using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        internal Vector3 ViewIndexTip=>gun.InverseTransformPoint(rightHand.Joint(1));
        internal Vector3 ViewFrontSupport=>gun.InverseTransformPoint(leftHand.Joint(7));
        internal Vector3 ViewCellGrip=>cartridge.InverseTransformPoint(leftHand.Wrist);
        internal Vector3 ViewWrist=>gun.InverseTransformPoint(rightHand.Wrist);
        internal Vector3 ViewTip=>handLens.WorldToViewportPoint(flashes[weapon].position);
    }

    public sealed partial class Showdown
    {
        void CheckArms061()
        {
            bool saved=fps;
            int oldCast=castIndex;
            fps=true;
            for(int look=0;look<3;look++)
            {
                Title();ChooseCast(look);
                for(int w=1;w<=3;w++)
                {
                    Range();hero.Select(w);WaitSteps(25);
                    var trigger=arms.ViewIndexTip;
                    var palm=arms.ViewFrontSupport;
                    string id=look+"/"+w;
                    Expect((trigger-new Vector3(.02f,-.185f,.094f)).magnitude<.034f &&
                        palm.y<-.147f&&palm.y>-.26f&&palm.z>.25f&&palm.z<.47f,
                        "trigger and fore-end contact "+id+" "+trigger+" "+palm);
                    var wrist=arms.ViewWrist;
                    zoom=1;WaitSteps(15);
                    var sight=arms.ViewTip;
                    Expect(Mathf.Abs(sight.x-.5f)<.018f&&sight.y<.428f&&sight.y>.25f,
                        "aim down the barrel below crosshair "+id+" "+sight);
                    var muzzle=world.WorldToViewportPoint(arms.Muzzle);
                    WaitSteps(1,true);
                    var flash=arms.ViewTip;
                    Expect(((Vector2)(flash-muzzle)).magnitude<.003f,
                        "visual muzzle follows world tracer "+id);
                    WaitSteps(4);
                    Expect((arms.ViewWrist-wrist).magnitude<.002f &&
                        (trigger-arms.ViewIndexTip).magnitude>.001f,
                        "trigger flexes without slipping on grip "+id);
                    zoom=0;WaitSteps(14);Reload(hero,true);
                    WaitSteps(Mathf.RoundToInt(Actor.LoadTime(w)*.32f/Frame));
                    var grip=arms.ViewCellGrip;
                    WaitSteps(Mathf.RoundToInt(Actor.LoadTime(w)*.33f/Frame));
                    Expect((grip-new Vector3(-.1f,-.029f,-.149f)).magnitude<.003f &&
                        (arms.ViewCellGrip-grip).magnitude<.003f,
                        "support hand tracks both magazine transforms "+id);
                    WaitSteps(Mathf.CeilToInt(Actor.LoadTime(w)*.42f/Frame));
                    Expect((palm-arms.ViewFrontSupport).magnitude<.003f&&!hero.Reloading,
                        "support hand returns to fore-end "+id);
                }
            }
            fps=saved;
            Title();ChooseCast(oldCast);
        }
    }
}
