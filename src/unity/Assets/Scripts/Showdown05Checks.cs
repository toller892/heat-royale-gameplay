using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator Exercise05(bool photos)
        {
            Expect(fx.HasFoley,"Kenney foot, case and surface samples");
            ChooseCast(1);fps=true;Range();
            var nearWall=new Vector3(-7.12f,.024f,-.65f);
            MoveTo(hero,nearWall);yaw=0;pitch=0;WaitSteps(25);
            Expect(hero.wallFold>.73f,"weapon retracted at cover "+hero.wallFold);
            if(photos)yield return Photo("tuck");
            yaw=180;WaitSteps(24);
            Expect(hero.wallFold<.06f,"weapon raised after leaving cover");
            foreach(Finish finish in new[]{Finish.Stone,Finish.Timber,Finish.Steel})
            {
                Range();
                yaw=finish==Finish.Stone?-32:finish==Finish.Timber?-26.8f:0;
                pitch=finish==Finish.Steel?10:finish==Finish.Timber?-5.6f:-.5f;
                WaitSteps(20);
                bool hit=Trace(new Ray(hero.Eye,(camTarget-hero.Eye).normalized),hero,42,out var h,out var other);
                Expect(hit&&other==null&&Surfaces.Kind(h.collider)==finish,"surface "+finish+" on "+h.collider?.name);
                WaitSteps(1,true);WaitSteps(7);
                if(photos)yield return Photo("hit"+finish);
            }
            // Force an immediate reversal in each of the authored directions.
            fps=false;
            for(int d=0;d<8;d++)
            {
                Range();yaw=pitch=0;
                var move=Quaternion.Euler(0,d*45,0)*Vector3.forward;
                int strikes=0;bool bad=false;
                for(int k=0;k<39;k++)
                {
                    Tick(Frame,move,false,false);
                    if(hero.model.Footstep!=0)strikes++;
                    if(float.IsNaN(hero.model.StridePhase))bad=true;
                    if(photos&&k==28)yield return Photo("move"+d);
                }
                Expect(strikes>=1&&!bad&&Vector3.Dot(hero.velocity,move)>4.8f,"stride and foot contact "+d);
            }
            fps=true;Range();WaitSteps(24);
            quickLob=true;WaitSteps(40);
            Expect(team[1].heat>80&&team[1].alive,"durian leaves a hot, live target");
            if(photos)yield return Photo("hotTarget");
            WaitSteps(13);WaitSteps(1,true);WaitSteps(1);
            Expect(falls.Count==1&&hero.eliminations==1,"one rig starts the fuse, bystanders still alive");
            if(falls.Count==1)
            {
                var start=falls[0].BurstPosition;
                bool contact=Trace(new Ray(hero.Eye,(start-hero.Eye).normalized),hero,12,out _,out var other);
                Expect(!contact||other==null,"ragdolls do not absorb shots");
                Pause();
                Expect(phase==Phase.Paused&&falls.Count==1&&falls[0].BurstPosition==start,"pause preserves the toss");
                Pause();
                WaitSteps(11);
                if(photos)yield return Photo("thrown");
                Expect(falls.Count==1 && (falls[0].BurstPosition-start).sqrMagnitude>.02f,"rig displaced by physics");
                WaitSteps(7);
                Expect(hero.eliminations==1&&team[2].alive&&team[3].alive,"live fuse gives neighbours time to dodge");
                if(photos)yield return Photo("tumble");
                WaitSteps(12);
                Expect(hero.eliminations==3&&falls.Count==2,"detonation starts both secondary rigs "+hero.eliminations+" "+team[2].heat+" "+team[3].heat);
                if(photos)yield return Photo("blast");
                WaitSteps(30);
                Expect(falls.Count==0,"ragdolls removed after burst");
            }
            WaitSteps(110);Expect(left==4&&team[1].alive,"range resets after physics");
            fps=false;Range(); WaitSteps(25);quickLob=true; WaitSteps(54); WaitSteps(1,true); WaitSteps(32);
            Expect(hero.eliminations==3,"T then Q and one shot from default third person");
            Range(); Heat(team[1],hero,40);
            Range();Expect(falls.Count==0&&left==4,"active ragdoll cleanup on restart");
        }
    }
}
