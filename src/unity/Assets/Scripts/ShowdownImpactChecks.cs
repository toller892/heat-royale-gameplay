using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void CheckImpact()
        {
            bool priorView=fps;
            for(int view=0;view<2;view++)
            {
                fps=view==1;
                Range();WaitSteps(18);
                var a=team[1];
                hero.Select(1);
                Fire(hero,(a.Pos+Vector3.up*1.06f-hero.Eye).normalized);
                Expect(impactCue==Cue.Body&&mark>0&&Mathf.Abs(a.heat-80)<.01f,
                    "body hit, normal feedback "+view);
                WaitSteps(15);
                float before=a.heat;
                Fire(hero,(a.model.ImpactRig.SkullCenter-hero.Eye).normalized);
                Expect(impactCue==Cue.Precision&&Mathf.Abs(a.heat-before-9.2f)<.01f,
                    "tracked skull, precise feedback "+view);
                WaitSteps(15);
                a.heat=97;
                Fire(hero,(a.Pos+Vector3.up-hero.Eye).normalized);
                Expect(impactCue==Cue.KO&&!a.alive&&ImpactTime(Frame)<Frame&&shake>0,
                    "KO marker, local slow motion and punch "+view);
                Pause();
                float prior=slowLeft;
                ImpactTime(Frame);
                Expect(prior==slowLeft,"pause freezes KO envelope");
                Pause();
                for(int j=0;j<30;j++)ImpactTime(Frame);
                Expect(ImpactTime(Frame)==Frame,"local slow motion recovers");
            }
            Begin();clock=12;
            var source=team[1];
            Strike(source,hero,8,1);
            var d=source.Pos-hero.Pos;
            Expect(Mathf.Abs(Mathf.DeltaAngle(hitYaw,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg))<.1f,
                "gun bearing comes from muzzle side");
            Heat(hero,null,12,.1f,Vector3.left);
            Expect(Mathf.Abs(Mathf.DeltaAngle(hitYaw,90))<.1f&&incoming[1].until>clock,
                "simultaneous blast arc points to detonation");
            Range();
            hero.heat=91;
            Launch(hero,(team[1].Eye-hero.Eye).normalized);
            var live=fruitPool.Find(b=>b.owner==hero);
            hero.heat=36.5f;
            Expect(live!=null&&Mathf.Abs(live.power-1.35f)<.001f,"lob keeps launch-time power");
            fps=priorView;Begin();
            Expect(impactCue==Cue.Body&&mark==0&&shake==0&&slowLeft==0&&incoming[0].until==0,
                "reset clears all impact state");
        }
    }
}
