using System.Collections;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Record the actual cold-start state machine, with no jump cuts or
        // accelerated clocks. Keep the UI on the normal screen render path.
        IEnumerator Prologue22()
        {
            const int frames=1140, lobbyTicks=594;
            int lobby=0, flight=0, street=0, studio=0;
            int states=0;
            bool transferred=false,arrival=false;
            void Step()
            {
                if(phase==Phase.Startup)
                {
                    states|=1<<(int)slate;
                    studio++;
                    AdvanceIdent(Frame);
                    if(phase==Phase.Title){
                        transferred=InSurf&&lens.startup==null&&!flying;
                        Debug.Log("PROLOGUE22 welcome tick="+studio);
                    }
                    return;
                }
                RadioTick(Frame);
                if(phase==Phase.Title)
                {
                    // Suri wipes her brow. Change to Kai just before the fan
                    // gesture, then highlight the map as in the lobby picker.
                    if(lobby==207)ChooseCast(2);
                    if(lobby==441){mapChoice13=0;fx.Sound(0,hero.Eye,false);}
                    float t=lobby*Frame;
                    spin=8*Sweep(1,2.1f,t)-8*Sweep(2.55f,3.36f,t)
                        -11*Sweep(3.6f,5.2f,t)+15*Sweep(5.5f,7.9f,t);
                    HeatLobbyFrame22();
                    LobbyIdle(Frame);
                    if(++lobby==lobbyTicks){
                        Expect(!InSurf&&fx.RadioPlaying&&castIndex==2&&mapChoice13==0,"lobby radio, cast and towers");
                        LaunchRound();
                        Expect(flying&&Destination18==0&&guide18&&guide18.clip&&score18&&score18.clip
                            &&!guide18.mute&&!score18.mute,"Kuala Lumpur flyover and both audio tracks");
                        Debug.Log("PROLOGUE22 launch tick="+(studio+lobby));
                    }
                    return;
                }
                if(flying)
                {
                    flight++;
                    AdvanceFlight(Frame);
                    if(!flying){
                        arrival=streetActive&&clock==0&&hero.alive&&!hero.armed;
                        Debug.Log("PROLOGUE22 GO tick="+(studio+lobby+flight));
                    }
                    return;
                }
                // Stay on the start mark until GO is readable, then walk to
                // the regular first pickup. No grant, teleport or frozen bots.
                float elapsed=street++*Frame;
                pitch=3.3f-7.3f*Sweep(.8f,2.3f,elapsed)+6*Sweep(3.1f,5.3f,elapsed);
                yaw=12*Sweep(3.1f,5.4f,elapsed);
                Tick(Frame,elapsed>=1.15f&&elapsed<2.85f?Vector3.forward:Vector3.zero,false,false);
            }

            Zh=true;fps=false;mapChoice13=3;lobbyMusic=narration18=true;
            Challenge.Select(1);
            Title();ChooseCast(1,false);
            StartIdents(includeStory:false);
            yield return new WaitForSecondsRealtime(.25f);
            string dest=Path.Combine(folder,"Prologue22");
            Directory.CreateDirectory(dest);
            int prior=Time.captureFramerate;
            bool audio=false;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"sound.raw")));
            try{
                Time.captureFramerate=30;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
                Expect(audio,"stereo mix capture");
                for(int n=0;n<frames;n++){
                    Step();Step();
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
                    File.WriteAllBytes(Path.Combine(dest,n.ToString("D4")+".jpg"),texture.EncodeToJPG(90));
                    Destroy(texture);
                }
            }
            finally{
                if(audio)AudioRenderer.Stop();
                Time.captureFramerate=prior;
            }
            stream.Flush();
            Expect(states==7&&transferred&&Mathf.Abs(studio*Frame-10.5f)<.06f,"complete idents and notice");
            Expect(arrival&&Mathf.Abs(flight*Frame-12f)<.05f&&clock>5&&phase==Phase.Fight,"full flyover to live play");
            Expect(stream.BaseStream.Length>37L*AudioSettings.outputSampleRate*8,"complete stereo track");
            Debug.Log("PROLOGUE22 DONE errors="+errors+" frames="+frames+" audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
    }
}
