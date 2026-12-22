using System.Collections;
using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Offline capture at two gameplay ticks per frame. Input goes through
        // the same crate, combat, inspection and camera paths as in practice.
        void StepShow19(int f)
        {
            bool fire=false;
            if(f<900)
            {
                if(f==0){fps=true;PracticeCrate(90);}
                if(f==102)Expect(ClaimMythic(trialDrop,hero),"film crate");
                float pan=Mathf.SmoothStep(0,1,Mathf.InverseLerp(105,170,f));
                yaw=-39*(1-pan);
                pitch=Mathf.Lerp(9,-32,Mathf.SmoothStep(0,1,Mathf.InverseLerp(5,87,f)))+28*pan;
                if(f==181){announceUntil=0;ToggleExam();Expect(examining==90,"film inspection");}
            }
            else if(f<1054)
            {
                int t=f-900;
                if(t==0)
                {
                    Obtain10(90,6,true);yaw=0;pitch=-6;
                    MoveTo(team[1],RV(0,0,-8.81f));
                    team[1].heat=39;WaitSteps(42);
                }
                fire=t>=16&&t<86;
                if(t==110)Expect(hero.eliminations==1,"film combo");
            }
            else if(f<1242)
            {
                int t=f-1054;
                if(t==0)
                {
                    Obtain10(90,6,false);yaw=0;pitch=-6;
                    MoveTo(team[1],RV(0,0,-5.8f));MoveTo(team[2],RV(-2,0,-6));MoveTo(team[3],RV(2,0,-6));
                    for(int i=1;i<=3;i++)team[i].heat=39;
                    rangeHeat=hero.heat=68;WaitSteps(42);
                }
                if(t==21)RequestLunge19();
                if(t==57)Expect(team[1].heat==69,"film lunge");
                if(t==78)requestSkill12=true;
                if(t==106)Expect(hero.eliminations>0&&team[2].heat>40,"film spin");
            }
            else if(f<1470)
            {
                int t=f-1242;
                if(t==0){Obtain10(21,3,true);team[1].heat=37;pitch=-3;}
                if(t==98)ClickSight();
                fire=(t>=19&&t<73)||(t>=129&&t<191);
            }
            else
            {
                int t=f-1470;
                if(t==0){Obtain10(84,4,true);pitch=-7;}
                fire=t==44;
            }
            Tick(Frame,Vector3.zero,fire,false);
        }

        IEnumerator SwordFilm19()
        {
            yield return new WaitForSecondsRealtime(.18f);
            string dest=Path.Combine(folder,"Show19");Directory.CreateDirectory(dest);
            Title();Zh=true;ChooseCast(1,false);Challenge.Select(1);
            int prior=Time.captureFramerate;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"sound.raw")));
            bool audio=false;
            try
            {
                Time.captureFramerate=30;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
                for(int n=0;n<810;n++)
                {
                    StepShow19(2*n);StepShow19(2*n+1);
                    yield return new WaitForEndOfFrame();
                    if(audio)
                    {
                        int k=AudioRenderer.GetSampleCountForCaptureFrame()*2;
                        if(k>0)
                        {
                            using var samples=new Unity.Collections.NativeArray<float>(k,Unity.Collections.Allocator.Temp);
                            if(AudioRenderer.Render(samples))for(int j=0;j<k;j++)stream.Write(samples[j]);
                        }
                    }
                    var tex=TakeFrame();
                    File.WriteAllBytes(Path.Combine(dest,n.ToString("D4")+".jpg"),tex.EncodeToJPG(95));
                    Destroy(tex);
                }
            }
            finally
            {
                if(audio)AudioRenderer.Stop();
                Time.captureFramerate=prior;
            }
            stream.Flush();
            Debug.Log("SHOW19 DONE errors="+errors+" frames=810 audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
    }
}
