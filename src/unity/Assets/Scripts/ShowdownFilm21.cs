using System.Collections;
using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Offline capture at two gameplay ticks per frame. Input goes through
        // the same crate, combat, inspection and camera paths as in practice.
        // Full uninterrupted volley. Only the aim inputs are scripted.
        // Camera can look back at the giant after the initial in-game reveal.
        void StepFilm21(int f)
        {
            if(f==0){
                Title();mapChoice13=0;
                Obtain10(92,6,true);WaitSteps(47);
                MoveTo(team[2],RV(-4.5f,0,-3));MoveTo(team[3],RV(5.82f,0,-3));
                for(int n=1;n<=3;n++)team[n].heat=38;
                pitch=-4;WaitSteps(4);
            }
            if(f==35)requestSkill12=true;
            if(f==39)Expect(oracleAge21>0,"opening lock");
            if(f>35&&f<1668){
                float t=(f-35)*Frame;
                float Ease(float a,float b)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));
                float left=Ease(3.83f,4.58f)-Ease(7.85f,8.78f);
                float right=Ease(10.72f,11.62f)-Ease(15.76f,16.7f);
                float look=Ease(4.55f,5.4f)-Ease(6.8f,7.73f)+
                    Ease(12.25f,13.49f)-Ease(14.88f,15.75f)+
                    Ease(16.76f,17.46f)-Ease(18.79f,19.73f);
                yaw=Mathf.Lerp(-26*left+35*right,7,look);
                pitch=Mathf.Lerp(-4-5*Ease(4,5)+2*Ease(9,10),36,look);
                if(f==550){ChangeCamera();yaw=-4;pitch=-8;}
                if(f==975){ChangeCamera();yaw=7;pitch=-6;}
                if(f==1640)Expect(oracleAge21<0&&impacts21==5&&balls21==5,"five impacts and final fade");
            }
            if(f==1668){Obtain10(92,6,true);WaitSteps(51);}
            if(f==1684){ToggleExam();Expect(examining==92,"oracle inspection");}
            if(f==2415)Expect(examining==0&&hero.Loaded==9,"inspection complete");
            Tick(Frame,Vector3.zero,false,false);
        }
        IEnumerator Film21()
        {
            yield return new WaitForSecondsRealtime(.18f);
            string dest=Path.Combine(folder,"Film21");Directory.CreateDirectory(dest);
            Title();Zh=true;ChooseCast(1,false);Challenge.Select(1);
            int prior=Time.captureFramerate;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"sound.raw")));
            bool audio=false;
            try
            {
                Time.captureFramerate=30;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
                for(int n=0;n<1230;n++)
                {
                    StepFilm21(2*n);StepFilm21(2*n+1);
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
            Debug.Log("FILM21 DONE errors="+errors+" frames=1230 audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
    }
}
