using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Run this separately from the movie. No frame dumps or artificial
        // capture rate in the timed window. One fixed simulation step/frame.
        IEnumerator RidgeChecks17()
        {
            yield return null;
            Application.targetFrameRate=-1;
            Title();Zh=true;fps=false;mapChoice13=2;ChooseCast(1,false);rotationOverride=0;
            Challenge.Select(1);LaunchRound();Land();
            yield return null;
            var old=RenderTexture.active;
            foreach(var rt in sunMaps17){
                Expect(rt&&rt.IsCreated(),"island sun cache");
                if(!rt)continue;
                RenderTexture.active=rt;
                var probe=new Texture2D(rt.width,rt.height,TextureFormat.RFloat,false,true);
                probe.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0,false);
                var values=probe.GetPixelData<float>(0);
                int count=0;float low=500,high=0;
                foreach(float v in values)if(v>0){count++;low=Mathf.Min(low,v);high=Mathf.Max(high,v);}
                Debug.Log($"RIDGE sun samples={count} min={low:F1} max={high:F1}");
                Expect(count>40000&&high-low>45,"ridge and canopy depth coverage");
                Destroy(probe);
            }
            RenderTexture.active=old;
            const int frames=360;
            var durations=new double[frames];
            var end=new WaitForEndOfFrame();
            for(int k=0;k<30;k++)yield return end;
            double start=Time.realtimeSinceStartupAsDouble,last=start;
            for(int k=0;k<frames;k++){
                float x=hero.Pos.x;
                var aim=x< -44?RV(-44,14,-10):IslandRoute16.Arc(Mathf.Min(x+4,0));
                var dir=RivalRoute.Flat(aim-hero.Pos);
                float target=x< -44?50.71f:Mathf.Atan2(1,-36*x/1936)*Mathf.Rad2Deg;
                yaw=Mathf.MoveTowardsAngle(yaw,target,Frame*58);
                pitch=Mathf.Lerp(3.3f,-4.1f,Sweep(0,1.4f,clock));
                Tick(Frame,Quaternion.Euler(0,-yaw,0)*dir.normalized,false,false);
                yield return end;
                double now=Time.realtimeSinceStartupAsDouble;
                durations[k]=(now-last)*1000;last=now;
            }
            System.Array.Sort(durations);
            Debug.Log($"RIDGE {SystemInfo.graphicsDeviceName} {Screen.width}x{Screen.height} frames={frames} FPS={frames/(last-start):F1} median={durations[180]:F2}ms p95={durations[342]:F2}ms p99={durations[356]:F2}ms worst={durations[359]:F2}ms hero={hero.Pos}");
            Expect(hero.armed&&hero.Pos.x> -39,"bridge route at native render rate");
            Expect(sunFrames17[0]==2&&sunFrames17[1]==1,"sun advanced and reused adjacent map");
            Debug.Log("RIDGE17 DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
