using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Controlled shots for the desktop preview. Apart from the marked
        // scene cuts, weather, movement, cooling and effects use real ticks.
        void FilmScene22(int map,bool first,float at,float seed)
        {
            QuietRoute22(map,first);
            fx.StopFestival();streetActive=false;streetTime=2;lens.entry=0;
            clock=at;hero.heat=seed;announceUntil=0;
            weather.At(clock,hero.Pos,false);
        }
        void Roll22(int i)
        {
            float t=i*Frame;
            float Ease(float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,t));
            Vector3 move=Vector3.zero;
            if(i==0){Title();Zh=true;lobbyTime=1.11f;mapChoice13=3;fps=false;ChooseCast(1,false);Challenge.Select(1);}
            RadioTick(Frame);
            if(i<240){
                if(i==158)ChooseCast(2);
                spin=-10+Ease(0,2)*27-Ease(2,4)*23;
                HeatLobbyFrame22();LobbyIdle(Frame);return;
            }
            if(i==240){
                FilmScene22(0,true,41,68);
                hero.Get(1);hero.Select(1);hero.drinks=1;
            }
            if(i<780){
                pitch=-5+Ease(4,7)*4-Ease(8,10)*6;
                yaw=-2+Ease(4,7)*6-Ease(8,11)*4;
                if(i==465)Expect(arms.BrowWipe22>.4f,"wipe before drink");
                if(i==539)Sip(hero);
                if(i==590)Expect(hero.heat<49&&hero.drinks==0,"drink cooldown");
                if(i>616)move=Vector3.forward;
                if(i==773)Expect(shade22>.5f,"shop entry "+hero.Pos);
            }
            else if(i<1020){
                if(i==780){FilmScene22(3,false,41,94);MoveTo(hero,RV(-26,0,40));pitch=-6;}
                yaw=91+41*Ease(13.8f,15.5f);
                if(i<972)move=i<850?Vector3.right:RV(.72f,0,-.69f);
                if(i==849)Expect(hero.Overdrive&&hero.velocity.sqrMagnitude>1,"sprinting while hot");
            }
            else if(i<1320){
                if(i==1020){
                    FilmScene22(3,true,17,84);
                    MoveTo(hero,RV(20,0,0));
                }
                yaw=-9-Ease(18,22)*46;
                pitch=-7-16*Ease(17,18.3f)+24*Ease(18.9f,21.6f);
                if(i<1210)move=Vector3.forward;
                if(i==1260)Expect(lagoon22>.5f,"boardwalk to shallow water "+hero.Pos);
            }
            else if(i<1560){
                if(i==1320){
                    FilmScene22(2,true,13,79);
                    MoveTo(hero,RV(0,0,19));
                }
                yaw=-21+Ease(22,24)*31;
                pitch=11-22*Ease(22,25);
                if(i<1402)move=Vector3.forward;
                if(i==1490)Expect(falls22>.4f,"step into waterfall mist");
            }
            else{
                if(i==1560){
                    FilmScene22(0,false,59.4f,82);
                    MoveTo(hero,RV(0,0,-11));
                    hero.Get(1);hero.Select(1);pitch=-6;
                }
                yaw=-33-20*Ease(26,31);
                if(i>1630&&i<1764)move=Quaternion.Euler(0,-61,0)*Vector3.forward;
                if(i==1840)Expect(storm22>.9f,"first rain");
            }
            Tick(Frame,move,false,i==859);
        }
        IEnumerator Film22()
        {
            yield return new WaitForSecondsRealtime(.18f);
            string dest=Path.Combine(folder,"Film22");Directory.CreateDirectory(dest);
            Title();Zh=true;ChooseCast(1,false);Challenge.Select(1);
            int prior=Time.captureFramerate;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"sound.raw")));
            bool audio=false;
            try
            {
                Time.captureFramerate=30;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
                for(int n=0;n<930;n++)
                {
                    Roll22(2*n);Roll22(2*n+1);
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
            Debug.Log("FILM22 DONE errors="+errors+" frames=930 audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
    }
}
