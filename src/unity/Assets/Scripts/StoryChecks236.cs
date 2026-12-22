using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // A recording from the first studio mark through the lobby. The -film
        // option below still isolates just the story for dialogue review.
        IEnumerator FullOpeningFilm236()
        {
            const int fpsFilm=30;
            const float holdLobby=5.5f;
            int frames=Mathf.RoundToInt((OrbitSeconds+TideSeconds+HealthSeconds+StoryLength236+holdLobby)*fpsFilm);
            string dest=Path.Combine(folder,"FullOpening236");
            Directory.CreateDirectory(dest);
            int initialRate=Time.captureFramerate;
            Zh=true;fps=false;mapChoice13=3;lobbyMusic=narration18=true;
            Title();ChooseCast(1,false);
            var eof=new WaitForEndOfFrame();
            yield return null;
            bool audio=false, surf=false;
            int first=0, states=0;
            var seen=new HashSet<string>();
            int firstStory=-1,firstTitle=-1;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"sound.raw")));
            try {
                Time.captureFramerate=fpsFilm;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo&&AudioRenderer.Start();
                Expect(audio,"opening stereo capture");
                StartIdents();
                for(int n=0;n<frames;n++)
                {
                    if(n>0&&phase==Phase.Startup)
                    {
                        var before=slate;
                        // Absolute frame times prevent error accumulation in long takes.
                        AdvanceIdent((n-first)/(float)fpsFilm-slateTime);
                        if(before!=slate||phase!=Phase.Startup)first=n;
                    }
                    if(phase==Phase.Startup){
                        states|=1<<(int)slate;
                        if(n==first)Debug.Log("OPENING236 frame "+n+" "+slate);
                        if(slate==Ident.Story){
                            if(firstStory<0)firstStory=n;
                            seen.Add(exposure236);
                        }
                    }else if(phase==Phase.Title){
                        if(firstTitle<0){
                            firstTitle=n;
                            Debug.Log("OPENING236 frame "+n+" lobby transition");
                            Expect(InSurf&&lens.startup==null&&!flying&&storyCels236==null,"clean lobby handoff");
                        }else{
                            RadioTick(1f/fpsFilm);HeatLobbyFrame22();LobbyIdle(1f/fpsFilm);
                        }
                        surf|=InSurf;
                    }
                    yield return eof;
                    if(audio){
                        int count=AudioRenderer.GetSampleCountForCaptureFrame()*2;
                        if(count>0){
                            using var samples=new Unity.Collections.NativeArray<float>(count,Unity.Collections.Allocator.Temp);
                            if(AudioRenderer.Render(samples))
                                for(int j=0;j<count;j++)stream.Write(samples[j]);
                        }
                    }
                    var texture=TakeFrame();
                    File.WriteAllBytes(Path.Combine(dest,n.ToString("D4")+".jpg"),texture.EncodeToJPG(95));
                    Destroy(texture);
                }
            }finally{
                if(audio)AudioRenderer.Stop();
                Time.captureFramerate=initialRate;
            }
            stream.Flush();
            Expect(states==15&&seen.Count==30&&firstStory==Mathf.RoundToInt((OrbitSeconds+TideSeconds+HealthSeconds)*fpsFilm),"all four startup stages in order");
            Expect(firstTitle-firstStory==Mathf.RoundToInt(StoryLength236*fpsFilm),"unabridged prologue");
            Expect(surf&&!InSurf&&phase==Phase.Title&&fx.RadioPlaying&&!flying,"lobby visible with music");
            Expect(Mathf.Abs(stream.BaseStream.Length/8f/AudioSettings.outputSampleRate-frames/(float)fpsFilm)<.1f,"opening stereo duration");
            Debug.Log("OPENING236 DONE errors="+errors+" frames="+frames+" audioHz="+AudioSettings.outputSampleRate+" bytes="+stream.BaseStream.Length);
            Application.Quit(errors);
        }
        IEnumerator StoryChecks236(string[] args)
        {
            if(System.Array.IndexOf(args,"-fullOpening")>=0){yield return FullOpeningFilm236();yield break;}
            bool film=System.Array.IndexOf(args,"-film")>=0;
            bool realtime=System.Array.IndexOf(args,"-realtime")>=0;
            string outDir=Path.Combine(folder,"Painted");
            var eof=new WaitForEndOfFrame();
            yield return null;
            if(film){Time.captureFramerate=24;Directory.CreateDirectory(outDir);}
            Zh=System.Array.IndexOf(args,"-english")<0;
            lobbyMusic=narration18=true;
            Title();StartIdents();
            AdvanceIdent(OrbitSeconds);
            Expect(slate==Ident.Tide,"Tide after FeedMob");
            AdvanceIdent(TideSeconds);
            Expect(slate==Ident.Advisory,"Advisory before story");
            AdvanceIdent(HealthSeconds);
            Expect(phase==Phase.Startup&&slate==Ident.Story&&lens.startup&&world.cullingMask==0&&!flying,"Automatic story with arena hidden");
            Expect(storyPaint236&&storyPaint236.shader.isSupported&&storyCels236.Length==30,"All painted frames packaged");
            Expect(sound236.clip&&Mathf.Abs(sound236.clip.length-StoryLength236)<.02f&&guide18.clip&&score18.clip&&Mathf.Abs(guide18.clip.length-StoryLength236)<.02f&&Mathf.Abs(score18.clip.length-StoryLength236)<.02f,"Independent score, voice and effects");
            if(realtime){
                yield return new WaitForSecondsRealtime(.65f);
                Debug.Log("Playback samples "+guide18.timeSamples+" "+score18.timeSamples);
                Expect(guide18.isPlaying&&score18.isPlaying&&sound236.isPlaying&&Mathf.Abs(guide18.timeSamples-sound236.timeSamples)<4096&&guide18.timeSamples>0&&Mathf.Abs(guide18.timeSamples-score18.timeSamples)<4096,"Voice and score advancing together");
                SwitchMusic();IntroKeys18();
                Expect(score18.mute&&!guide18.mute,"N only silences music");
                SwitchMusic();IntroKeys18();
            }
            var seen=new HashSet<string>();
            for(int n=0;n<24*StoryLength236;n++){
                if(n>0)AdvanceIdent(n/24f-slateTime);
                if(phase!=Phase.Startup){Expect(false,"Early exit at "+n);break;}
                string frame=exposure236;
                bool fresh=seen.Add(frame);
                if(!fresh&&!film)continue;
                if(fresh)Expect(storyPaint236.GetTexture("_Panel")&&storyPaint236.GetTexture("_Panel").name==frame,"Exposure "+frame);
                if(film){
                    yield return eof;
                    var image=TakeFrame();
                    File.WriteAllBytes(Path.Combine(outDir,n.ToString("D4")+".jpg"),image.EncodeToJPG(95));
                    Destroy(image);
                }else{
                    yield return Photo("story-"+frame);
                }
            }
            Expect(seen.Count==30,"All 30 paintings were exposed");
            AdvanceIdent(.055f);
            bool clean()=>phase==Phase.Title&&InSurf&&!lens.startup&&!flying&&world.cullingMask!=0&&storyCels236==null&&!sound236.clip&&!sound236.isPlaying&&!guide18.clip&&!score18.clip&&!guide18.isPlaying&&!score18.isPlaying;
            Expect(clean(),"Natural end releases picture and sound");
            SkipSurf();
            foreach(float time in new float[]{0,12.55f,57.78f,101.4f,113.8f}){
                StartIdents();AdvanceIdent(.23f,true);AdvanceIdent(.24f,true);AdvanceIdent(.65f,true);
                AdvanceIdent(time);
                Expect(slate==Ident.Story&&phase==Phase.Startup,"Skip test in story at "+time);
                AdvanceIdent(.01f,true);
                Expect(clean(),"Skip once at "+time+" returns to lobby, no input leak");
                SkipSurf();
            }
            mapChoice13=3;LaunchRound();
            Expect(flying&&phase==Phase.Fight&&guide18.clip&&guide18.clip.name=="Guide18_3"&&score18.clip.name=="Score18_3","First deployment keeps map flyover and its audio");
            StopIntro18();Land();StopArrival();Title();
            Expect(phase==Phase.Title&&!lens.startup&&storyCels236==null,"No prologue on return");
            Debug.Log("STORY236 DONE errors="+errors+" cels="+seen.Count+" film="+film);Application.Quit(errors);
        }
    }
}
