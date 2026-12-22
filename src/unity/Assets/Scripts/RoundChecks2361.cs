using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Use one player process and real IMGUI buttons. A fresh process per map
        // cannot catch references to objects owned by the previous physics scene.
        IEnumerator CheckRounds2361()
        {
            yield return null;
            Title();SkipSurf();
            int round=0;
            foreach(int map in new[]{0,1,1,2,3,0})
            {
                round++;
                mapChoice13=map;
                LaunchRound();Land();
                // Give the asynchronous unload a chance to finish.
                for(int i=0;i<5;i++)yield return null;
                string label=" round="+round+" map="+map;
                Expect(phase==Phase.Fight && !flying && shardCount==0,"clean start"+label);
                var box=covers.Find(c=>c.kind==CoverKind.Crate && c.life>0);
                Expect(box!=null,"crate present"+label);
                if(box==null)break;
                Debug.Log("ROUND2361 hit"+label);
                HitCover(box,box.center,Vector3.forward,100,hero);
                Expect(shardCount==14 && !box.root.gameObject.activeSelf,"crate breaks"+label);
                for(int i=0;i<shardCount;i++){
                    var s=fragments[i];
                    if(!s.body || s.body.gameObject.scene!=fallScene)Expect(false,"foreign debris"+label);
                }
                // Freeze and resume with live fragments; the second round runs
                // well past the reported ten-second stall with the other 15 actors.
                WaitSteps(4);
                StepFrame23(Frame,false,true);
                Expect(phase==Phase.Paused,"Escape"+label);
                yield return RosterButton(new Vector2(W*.5f-88,H*.5f+130));
                Expect(phase==Phase.Fight,"resume click"+label);
                for(int sec=0;sec<(round==2?26:3);sec++){
                    WaitSteps(60);
                    yield return null;
                }
                Expect(phase==Phase.Fight && clock>(round==2?26f:3f),"simulation advanced"+label+" t="+clock);
                // Force another burst immediately before leaving the map.
                var second=covers.Find(c=>c.kind==CoverKind.Crate && c.life>0);
                if(second!=null)HitCover(second,second.center,Vector3.right,100,hero);
                StepFrame23(Frame,false,true);
                yield return RosterButton(new Vector2(W*.5f+145,H*.5f+130));
                Expect(phase==Phase.Title && shardCount==0,"lobby click"+label);
                if(map!=0)Expect(System.Array.TrueForAll(fragments,s=>s==null),"pool released"+label);
                yield return null;
            }
            // Same-map replay should reuse healthy bodies, even at full capacity.
            Begin();
            foreach(var c in covers)HitCover(c,c.center,Vector3.right,100,hero);
            Expect(shardCount==fragments.Length,"pool saturated");
            var first=fragments[0].body;
            Begin();
            Expect(shardCount==0 && first && fragments[0].body==first,"same map retains inactive pool");
            var target=covers.Find(c=>c.kind==CoverKind.Crate);
            HitCover(target,target.center,Vector3.right,100,hero);
            Expect(shardCount==14 && fragments[0].body==first,"same map reuses body");
            Destroy(fragments[0].body.gameObject);
            Destroy(fragments[1].visual.gameObject);
            yield return null;
            AgeShards(2.55f);
            Expect(shardCount==0,"expired and missing fragments drain");
            Begin();
            HitCover(target,target.center,Vector3.right,100,hero);
            for(int j=0;j<shardCount;j++)
                Expect(fragments[j].AvailableIn(fallScene),"valid rebuilt slot "+j);
            Title();
            Debug.Log("ROUND2361 DONE errors="+errors+" rounds="+round);
            Application.Quit(errors);
        }
    }
}
