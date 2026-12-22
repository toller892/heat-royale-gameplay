using UnityEngine;

namespace HeatRoyale
{
    // The books describe the AI's original close-quarters engagement distances.
    // Configure the player-facing stat once so the catalogue, reticle, ability
    // previews and simulation cannot disagree about a weapon's maximum reach.
    internal static class Ballistics19
    {
        internal static void Configure(Arsenal.Weapon[] weapons)
        {
            foreach(var w in weapons)
            {
                int metres=w.no switch
                {
                    1=>88, 2=>72, 3=>80, 4=>90, 5=>94, 6=>98, 7=>82, 8=>78, 9=>84, 10=>76,
                    21=>52, 22=>58, 23=>50, 24=>60, 25=>55, 26=>48, 27=>62, 28=>50, 29=>59, 30=>65,
                    31=>185, 32=>140, 33=>158, 34=>172, 35=>130, 36=>148, 37=>180, 38=>160, 39=>135, 40=>190,
                    41=>72, 42=>66, 43=>44, 44=>64, 45=>52, 46=>38, 47=>52, 48=>62, 49=>58, 50=>46,
                    71=>76, 72=>94, 73=>60, 74=>96, 75=>74, 76=>58, 77=>70, 78=>78, 79=>85, 80=>74,
                    81=>96, 83=>182,
                    85=>95, 86=>198, 87=>82, 88=>46, 89=>38,
                    // Short sweeps, thrown supplies, deployables and the blade
                    // are governed by their own physical reach.
                    _=>0
                };
                foreach(var tier in w.levels)
                {
                    tier.aiReach=tier.reach;
                    if(metres>0)
                        tier.reach=metres*(tier.rank>=3&&tier.rank<=5?106:100)/100f;
                }
            }
        }
    }

    public sealed partial class Showdown
    {
        Vector3 LaunchTip19(Actor owner)
        {
            if(owner!=hero)return owner.model.Muzzle;
            // A full-screen optic hides both models. Use the lower optical
            // axis, not the cached pose of an invisible off-centre arm.
            if(InScope)return world.ViewportToWorldPoint(new Vector3(.5f,.32f,.65f));
            return (fps?arms:owner.model).Muzzle;
        }

        // Sample the eye ray exactly once, at trigger time. The barrel points
        // to that world-space aim point. Every subsequent sweep uses the real
        // launch point, so a low wall can stop a round even if the eye is clear.
        // This function never tracks the target after release.
        float BarrelPath19(Round08 r,ref Vector3 start,ref Vector3 direction,float limit)
        {
            return BarrelPath19(r.owner,r.muzzle,ref start,ref direction,limit);
        }

        float BarrelPath19(Actor owner,Vector3 muzzle,ref Vector3 start,ref Vector3 direction,float limit)
        {
            bool touched=Trace(new Ray(start,direction),owner,limit,out var contact,out _);
            float focus=touched?contact.distance:limit;
            if(owner!=hero&&!Human23(owner))return focus;
            var target=touched?contact.point:start+direction*limit;
            var eye=owner.Eye;
            var barrel=muzzle-eye;
            // A view-model can overlap a post. Do not start the shot on the
            // far side, even if the crosshair has a clear line over the post.
            if(Trace(new Ray(eye,barrel.normalized),owner,barrel.magnitude+.004f,out var obstruction,out _))
            {
                start=eye;direction=barrel.normalized;
                return obstruction.distance;
            }
            var launch=target-muzzle;
            if(Vector3.Dot(launch,direction)>.025f)
            {
                direction=launch.normalized;
                start=muzzle;
                focus=launch.magnitude;
            }
            return focus;
        }
    }
}
