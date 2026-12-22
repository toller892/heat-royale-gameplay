using System.Collections;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // The four choices use the same hold/release path as a keyboard pick.
        // At 8 s switch to a fixed first-person practice camera. Only the
        // training temperature is automated, leaving combat rates untouched.
        IEnumerator Showreel221()
        {
            const int hz=30, total=26*hz, lobby=8*hz, peak=20*hz, sip=23*hz;
            const float cold=36.5f, high=99.4f;
            Title();Zh=true;ChooseCast(1,false);lobbyTime=1.11f;
            fps=false;mapChoice13=3;lobbyMusic=true;Challenge.Select(1);
            yield return new WaitForSecondsRealtime(.18f);

            void Step(int tick)
            {
                RadioTick(Frame);
                if(tick<2*lobby){
                    // .8, 2.4, 4.0 and 5.6 seconds. No cursor is injected.
                    int offset=tick-48;
                    if(offset>=0 && offset%96==0 && offset/96<4){
                        int id=offset/96;
                        SelectDestination221(id);
                        Expect(largeMap221==id&&destination221[id],"postcard "+id);
                    }
                    TrackDestination221(-1);
                    HeatLobbyFrame22();
                    LobbyIdle(Frame);
                    return;
                }
                if(tick==2*lobby){
                    Expect(largeMap221<0&&mapChoice13==3,"return to the full lobby");
                    fps=true;Range();rangeSky=2;hero.Select(1);
                    opening=false;yaw=0;pitch=-2.4f;hero.drinks=1;
                    announceUntil=0;
                    // No shooting or AI. The storefront and the three passive
                    // targets stay in the same positions for a direct comparison.
                    weather.At(0,hero.Pos,false,RangeSkies[rangeSky],clock);
                    CameraPose(Frame);
                }
                if(tick<2*sip){
                    // End each video frame at its exact sampled temperature.
                    float u=(tick-2*lobby-1)/(2f*(peak-lobby));
                    rangeHeat=Mathf.Lerp(cold,high,u);
                    if(tick>=2*peak)rangeHeat=high;
                }else if(tick==2*sip){
                    Expect(hero.alive&&hero.Overdrive&&Mathf.Abs(hero.heat-high)<.01f,"hold 99.4 C without overheating");
                    Sip(hero);
                }
                Tick(Frame,Vector3.zero,false,false);
                if(tick==2*lobby+1)Expect(hero.alive&&practice&&fps&&hero.heat==cold,"clear 36.5 C first-person range");
                if(tick==2*sip+1)Expect(hero.drinks==0&&Mathf.Abs(hero.heat-(high-26))<.01f,"iced lime removes 26 C");
            }

            string dest=Path.Combine(folder,"Reel221");
            Directory.CreateDirectory(dest);
            int prior=Time.captureFramerate;
            bool audio=false;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"sound.raw")));
            try{
                Time.captureFramerate=hz;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
                Expect(audio,"stereo capture");
                for(int n=0;n<total;n++){
                    Step(2*n);Step(2*n+1);
                    yield return new WaitForEndOfFrame();
                    if(audio){
                        int count=AudioRenderer.GetSampleCountForCaptureFrame()*2;
                        if(count>0){
                            using var samples=new Unity.Collections.NativeArray<float>(count,Unity.Collections.Allocator.Temp);
                            if(AudioRenderer.Render(samples))
                                for(int j=0;j<count;j++)stream.Write(samples[j]);
                        }
                    }
                    var texture=TakeFrame();
                    File.WriteAllBytes(Path.Combine(dest,n.ToString("D4")+".jpg"),texture.EncodeToJPG(93));
                    Destroy(texture);
                }
            }
            finally{
                if(audio)AudioRenderer.Stop();
                Time.captureFramerate=prior;
            }
            stream.Flush();
            Expect(hero.alive&&phase==Phase.Fight&&Mathf.Abs(hero.heat-73.4f)<.01f,"finish at 73.4 C");
            Expect(stream.BaseStream.Length>25L*AudioSettings.outputSampleRate*8,"complete audible timeline");
            Debug.Log("REEL221 DONE errors="+errors+" frames="+total+" audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
    }
}
