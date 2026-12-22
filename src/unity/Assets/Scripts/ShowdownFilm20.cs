using System.Collections;
using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Offline capture at two gameplay ticks per frame. Input goes through
        // the same crate, combat, inspection and camera paths as in practice.
        // 10 s continuous cast, six mythic powers, four legendary
        // loadouts and the complete Solar Heart inspection at gameplay speed.
        static readonly int[] reelLegends20={1,53,67,84};
        void StepFilm20(int f)
        {
            bool fire=false;
            if(f<738)
            {
                if(f==0){
                    Obtain10(91,6,true);WaitSteps(64);
                    for(int j=1;j<=3;j++)team[j].heat=40;
                    hero.heat=rangeHeat=41;
                }
                if(f==40)requestSkill12=true;
                if(f==100)Expect(starAge20>.96f&&hero.heat==41,"onset and grace");
                fire=f>=250&&f<=294;
                if(f>=301){
                    float up=Mathf.SmoothStep(0,1,(f-301)/128f);
                    yaw=4.5f*Mathf.Sin(up*3.14f);
                    pitch=Mathf.Lerp(-2.4f,34,up)-35*Mathf.SmoothStep(0,1,(f-646)/89f);
                }
                if(f==650)Expect(starAge20<0&&Mathf.Abs(hero.heat-69)<.02f,"complete ten seconds");
            }
            else if(f<1566)
            {
                int t=(f-738)%138,id=85+(f-738)/138;
                if(t==0){
                    Obtain10(id,6,true);WaitSteps(51);
                    for(int j=1;j<=3;j++)team[j].heat=40;
                    if(id==90||id==88){
                        for(int j=1;j<=3;j++)MoveTo(team[j],hero.Pos+RV(j==1?0:j==2?-1.8f:1.8f,0,j==1?2.8f:3.6f));
                        hero.heat=rangeHeat=68;pitch=-6;WaitSteps(6);
                    }
                }
                if(t==18)requestSkill12=true;
                if(t==22)Expect(skillCD12>3,"mythic sequence "+id);
            }
            else if(f<2106)
            {
                int t=(f-1566)%135,id=reelLegends20[(f-1566)/135];
                if(t==0){
                    Obtain10(id,5,true);
                    for(int j=1;j<=3;j++)team[j].heat=41;
                    MoveTo(team[1],hero.Pos+Vector3.forward*4.3f);
                    pitch=-7;WaitSteps(24);
                }
                if(t==28)requestSkill12=true;
                if(t==30)Expect(skillCD12>3,"legendary sequence "+id);
            }
            else
            {
                if(f==2106){Obtain10(91,6,true);WaitSteps(47);}
                if(f==2120){ToggleExam();Expect(examining==91,"solar inspection");}
                if(f==2870)Expect(examining==0,"inspection completion");
            }
            Tick(Frame,Vector3.zero,fire,false);
        }

        IEnumerator Film20()
        {
            yield return new WaitForSecondsRealtime(.18f);
            string dest=Path.Combine(folder,"Film20");Directory.CreateDirectory(dest);
            Title();Zh=true;ChooseCast(1,false);Challenge.Select(1);
            int prior=Time.captureFramerate;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"sound.raw")));
            bool audio=false;
            try
            {
                Time.captureFramerate=30;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
                for(int n=0;n<1440;n++)
                {
                    StepFilm20(2*n);StepFilm20(2*n+1);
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
            Debug.Log("FILM20 DONE errors="+errors+" frames=1440 audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
    }
}
