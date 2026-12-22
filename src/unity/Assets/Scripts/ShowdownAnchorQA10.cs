using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        // Read vertices produced by the actual draw, not just the hit record.
        internal bool sampleAnchor;
        internal Vector3[] sampledAnchor;
        partial void SampleCrest(int first)
        {
            if(sampleAnchor)sampledAnchor=positions.GetRange(first,positions.Count-first).ToArray();
        }
    }

    public sealed partial class Showdown
    {
        Color[] AnchorPatch(Vector3 screen)
        {
            Texture2D t=TakeFrame();
            int x=Mathf.Clamp((int)screen.x-22,0,t.width-44);
            int y=Mathf.Clamp((int)screen.y-22,0,t.height-44);
            var pixels=t.GetPixels(x,y,44,44);
            Destroy(t);
            return pixels;
        }
        static float PatchDiff(Color[] a,Color[] b)
        {
            float sum=0;
            for(int i=0;i<a.Length;i++)
            {
                var d=a[i]-b[i];
                sum+=Mathf.Abs(d.r)+Mathf.Abs(d.g)+Mathf.Abs(d.b);
            }
            return sum/(a.Length*3);
        }
        IEnumerator AnchorChecks10()
        {
            bool original=fps;
            Title();fps=true;
            foreach(int id in new[]{83,87})
            {
                if(id==83){Range();EquipTestGun(id,5);}
                else
                {
                    PracticeCrate(id);WaitSteps(100);
                    Expect(ClaimMythic(trialDrop,hero),"anchor test acquired mythic from crate");
                }
                WaitSteps(92);announceUntil=0;
                var target=team[1];target.heat=38;
                var aim=(Chest(target)-hero.Eye).normalized;
                Trace(new Ray(hero.Eye,aim),hero,50,out var hit,out var victim);
                Fire(hero,aim);
                WaitSteps(23);
                var mark=ArsenalFX.pool[1];
                Expect(victim==target&&mark.id==id&&mark.life>0&&(mark.end-hit.point).sqrMagnitude<.0001f,
                    "HR-"+id+" marked the actual hit");
                fx.trails.sampleAnchor=true;
                yield return Photo("10-anchor-"+id+"-hit");
                var before=fx.trails.sampledAnchor;
                Vector3 firstScreen=world.WorldToScreenPoint(mark.end);
                // Do not advance simulation here. Only the camera, shooter and
                // victim move, so every vertex must be exactly the same.
                MoveTo(target,target.Pos+Vector3.right*1.55f);target.Animate(clock,Frame);
                MoveTo(hero,hero.Pos+Vector3.right*2.1f+Vector3.forward*1.2f);
                yaw=4.6f;CameraPose(Frame);
                yield return Photo("10-anchor-"+id+"-strafe");
                var after=fx.trails.sampledAnchor;
                fx.trails.sampleAnchor=false;fx.trails.sampledAnchor=null;
                var screen=world.WorldToScreenPoint(mark.end);
                float delta=0;
                bool match=before!=null&&after!=null&&before.Length>150&&after.Length==before.Length;
                if(match)for(int i=0;i<after.Length;i++)delta=Mathf.Max(delta,(after[i]-before[i]).sqrMagnitude);
                Expect(match&&delta<1e-10f&&Mathf.Abs(screen.x-firstScreen.x)>Screen.width*.09f,
                    $"HR-{id} fixed world geometry across strafe, turn and target move. Max drift {Mathf.Sqrt(delta):F6} m");
                if(!Application.isBatchMode)
                {
                    var visible=AnchorPatch(screen);
                    ArsenalFX.pool[1]=default;
                    yield return null;yield return new WaitForEndOfFrame();
                    float contrast=PatchDiff(visible,AnchorPatch(screen));
                    var blocker=Art.Box(transform,"QA solid cover",Vector3.Lerp(world.transform.position,mark.end,.52f),
                        new Vector3(2,2,.15f),"273A4B");
                    yield return null;yield return new WaitForEndOfFrame();
                    var hidden=AnchorPatch(screen);
                    ArsenalFX.pool[1]=mark;
                    yield return null;yield return new WaitForEndOfFrame();
                    float leak=PatchDiff(hidden,AnchorPatch(screen));
                    Expect(contrast>.005f&&leak<.003f,
                        $"HR-{id} visible on contact and occluded by intervening cover, contrast {contrast:F4} leak {leak:F4}");
                    blocker.gameObject.SetActive(false);Destroy(blocker.gameObject);
                }
                ChangeCamera();WaitSteps(12);
                yield return Photo("10-anchor-"+id+"-shoulder");
                Expect(ArsenalFX.pool[1].end==mark.end&&ArsenalFX.pool[1].orientation==mark.orientation,
                    "HR-"+id+" preserves anchor after changing perspective");
                ArsenalFX.Impact(mark.end+Vector3.right,71,5,true,Vector3.back);
                bool kept=false;
                for(int j=3;j<ArsenalFX.FirstTrail;j++)
                {
                    var ghost=ArsenalFX.pool[j];
                    kept|=ghost.life>0&&ghost.end==mark.end&&ghost.id==id;
                }
                Expect(kept&&ArsenalFX.pool[1].id==71,"HR-"+id+" keeps its own anchor across a second signature");
                WaitSteps(90);
                Expect(!System.Array.Exists(ArsenalFX.pool,b=>b.cue==ArsenalFX.Cue.Signature&&b.life>0),
                    "HR-"+id+" expires without leftover world marks");
                fps=true;
            }
            fps=original;Title();
            Debug.Log("ANCHOR10 DONE errors="+errors);
        }
    }
}
