using System.Collections;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator ZoneReel222()
        {
            const int hz=30, total=8*hz;
            yield return null;
            FilmScene22(0,true,285,36.5f);
            // Start after the final delivery. Jumping directly to the final
            // circle would otherwise launch all ten drops down the same lane.
            dispatched=Waves;nextDrop=float.PositiveInfinity;
            MoveTo(hero,RV(0,0,-3.6f));
            yaw=0;pitch=3;
            hero.Get(1);hero.Select(1);
            weather.At(clock,hero.Pos,false);
            WaitSteps(20);
            Expect(fps&&hands.enabled&&hero.armed&&weather.district==0&&Climate.Radius==11f&&
                !Climate.Outside(hero.Pos)&&zoneHeat222<.05f,"clear street at spawn "+hero.Pos);

            // Cross the final boundary twice on foot. Only the initial setup
            // moves the controller directly. The match owns heat and recovery.
            void Step(int tick)
            {
                RadioTick(Frame);
                Vector3 move=Vector3.zero;
                if(tick>=93&&tick<177)move=Vector3.back;
                if(tick>=285&&tick<369)move=Vector3.forward;
                Tick(Frame,move,false,false);
                if(tick==240)Expect(Climate.Outside(hero.Pos)&&zoneHeat222>.9f&&hero.heat<55,
                    "full zone distortion at low body temperature "+hero.Pos+" intensity="+zoneHeat222);
            }

            string dest=Path.Combine(folder,"Zone222");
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
            Expect(hero.alive&&phase==Phase.Fight&&!Climate.Outside(hero.Pos)&&zoneHeat222<.05f,
                "clear view after return "+hero.Pos+" intensity="+zoneHeat222);
            Expect(stream.BaseStream.Length>7L*AudioSettings.outputSampleRate*8,"complete stereo timeline");
            Debug.Log("ZONEREEL222 DONE errors="+errors+" frames="+total+" audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
    }
}
