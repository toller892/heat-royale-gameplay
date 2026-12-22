using System.IO;
using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        const float Frame=1/60f;
        void WaitSteps(int count,bool fire=false)
        {
            for(int i=0;i<count;i++)Tick(Frame,Vector3.zero,fire,false);
        }
        IEnumerator CheckFX()
        {
            for(int w=1;w<=4;w++)
            {
                fps=true;Range();
                hero.Select(w);WaitSteps(29);
                if(w==1)yield return Photo("range");
                WaitSteps(1,true);WaitSteps(w==4?10:w==2?7:4);
                yield return Photo("shot"+w);
                if(w==4)
                {
                    Expect(fruitPool.Exists(b=>b.owner==hero),"durian is in flight");
                    WaitSteps(21);yield return Photo("green");
                }
                else if(w==1)
                {
                    WaitSteps(6);yield return Photo("trail");
                    WaitSteps(2);
                }
                Expect(tagCount>0&&team[1].heat>72,"weapon "+w+" heat feedback");
                if(w==4)
                {
                    hero.Select(1);WaitSteps(25);WaitSteps(1,true);WaitSteps(16);
                    yield return Photo("fuse");WaitSteps(15);
                    Expect(hero.eliminations==3,"grenade + followup triggers triple");
                    yield return Photo("chain");
                    WaitSteps(132);Expect(left==4&&team[1].heat==72,"range resets targets");
                }
            }
            fps=false;Range();WaitSteps(24);WaitSteps(1,true);WaitSteps(5);
            yield return Photo("shoulder");
            Expect(tagCount>0,"third person shot connects");
            fps=true;Range();zoom=1;WaitSteps(29);WaitSteps(1,true);WaitSteps(5);
            yield return Photo("scoped");
            Range();pitch=10;yaw=0;WaitSteps(24);WaitSteps(1,true);WaitSteps(5);
            Expect(Trace(new Ray(hero.Eye,(camTarget-hero.Eye).normalized),hero,42,out var wall,out var other)
                && other==null && wall.collider.name=="Kopi 88 sign","sign stops the shot on its visible face");
            yield return Photo("wall");
            Expect(tagCount==0,"scenery hit has no heat score");
            Range();WaitSteps(25);WaitSteps(43,true);
            Expect(!team[1].alive,"held fire overheats center target");
            WaitSteps(7);yield return Photo("orange");
            Title();Begin();Expect(!practice&&!hero.armed&&left==16&&tagCount==0,"no range inventory or effects in regular match");
        }
        static float ReelEase(float from,float to,float value) =>
            Mathf.SmoothStep(0,1,Mathf.InverseLerp(from,to,value));

        // Native 06.1 demo using the same practice hotkeys and weapons.
        void DemoStep(int frame)
        {
            if(frame<164)
            {
                float t=frame/164f;
                spin=-52*ReelEase(.02f,.41f,t)+76*ReelEase(.41f,.8f,t)-24*ReelEase(.82f,1,t);
                inspect=.54f*ReelEase(0,.33f,t)*(1-ReelEase(.68f,1,t));
                MenuPose(Frame);return;
            }
            if(frame<504)
            {
                int t=frame-164;
                if(t==0){Begin();pitch=0;}
                if(t==48)hero.QueueJump();
                var move=t<96?Vector3.forward:t<129?Vector3.right:t<162?Vector3.left:
                    t>=169&&hero.Pos.z<10.7f?Vector3.forward:Vector3.zero;
                pitch=14*ReelEase(0,3.5f,hero.Pos.z)*(1-ReelEase(6,10,hero.Pos.z));
                Tick(Frame,move,false,false);
                if(t==339)Expect(hero.Owns(1)&&hero.Pos.y>3.35f,"reel jump pickup and climb");
                return;
            }
            if(frame<788)
            {
                int t=frame-504;
                if(t==0){fps=false;Range();CoverPractice();}
                if(t==20||t==88)ClickSight();
                Tick(Frame,t>128&&hero.Pos.z< -3.4f?Vector3.forward:Vector3.zero,t>=43&&t<78,false);
                if(t==108)Reload(hero,true);
                if(t==283)Expect(examples[0].life==0&&hero.Pos.z> -3.9f,"reel opens a path through a shipping crate");
                return;
            }
            if(frame<1094)
            {
                int t=frame-788;
                if(t==0){fps=true;CoverPractice();hero.Select(2);}
                if(t==22||t==113)ClickSight();
                Tick(Frame,Vector3.zero,t==55||t==97,false);
                if(t==164)Reload(hero,true);
                if(t==303)Expect(examples[1].life==0&&!hero.Reloading&&hero.Loaded==6,"reel physical fruit and fan magazine");
                return;
            }
            if(frame<1274)
            {
                int t=frame-1094;
                if(t==0){CoverPractice();hero.Select(3);}
                if(t==24||t==115)ClickSight();
                if(t==57)Expect(InScope&&coverAim==examples[2],"reel 4x solar optic on glass");
                Tick(Frame,t>95?Vector3.forward:Vector3.zero,t==67,false);
                if(t==166)Expect(examples[2].life==0,"reel solar shot through glass");
                return;
            }
            if(frame<1454)
            {
                int t=frame-1274;
                if(t==0){fps=false;Range();PickWeapon(3);}
                if(t==32||t==140)ClickSight();
                Tick(Frame,Vector3.zero,t==93,false);
                if(t==104)Expect(InScope&&team[1].heat>=93,"reel scoped centre shot from shoulder");
                if(t==178)Expect(!InScope&&hero.model.Root.gameObject.activeSelf,"reel second click restores shoulder view");
                return;
            }
            int end=frame-1454;
            if(end==0){fps=true;Range();}
            if(end==34)quickLob=true;
            Tick(ImpactTime(Frame),Vector3.zero,end==94,false);
            if(end==172)Expect(hero.eliminations==3,"reel timed chain reaction");
        }

        IEnumerator Reel()
        {
            yield return new WaitForSecondsRealtime(.33f);
            var dest=Path.Combine(folder,"Reel");
            Directory.CreateDirectory(dest);
            bool festival=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-festivalReel")>=0;
            bool aerial=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-flightReel")>=0;
            bool share=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-shareReel")>=0;
            bool harbor=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-riverReel13")>=0;
            const int rate=30;int frames=harbor?720:share?600:aerial?510:festival?650:840;
            int priorRate=Time.captureFramerate,priorCast=castIndex;
            bool priorView=fps,priorPose=studioPose;
            studioPose=false;
            fps=false;
            Title();ChooseCast(1);previewGun=3;
            int number=0;
            using var stream=new BinaryWriter(File.Create(Path.Combine(dest,"game.f32")));
            bool audio=false;
            try
            {
                Time.captureFramerate=rate;
                audio=AudioSettings.speakerMode==AudioSpeakerMode.Stereo && AudioRenderer.Start();
                while(number<frames)
                {
                    for(int s=0;s<2;s++){if(harbor)RiverReel13(number*2+s);else if(share)ReleaseStep(number*2+s);else if(aerial)FilmPass(number*2+s);else if(festival)ShowcaseStep(number*2+s);else DemoStep(number*2+s);}
                    yield return new WaitForEndOfFrame();
                    if(audio)
                    {
                        int n=AudioRenderer.GetSampleCountForCaptureFrame()*2;
                        if(n>0)
                        {
                            using var samples=new Unity.Collections.NativeArray<float>(n,Unity.Collections.Allocator.Temp);
                            if(AudioRenderer.Render(samples))for(int j=0;j<n;j++)stream.Write(samples[j]);
                        }
                    }
                    var tex=TakeFrame();
                    File.WriteAllBytes(Path.Combine(dest,(number++).ToString("D4")+".jpg"),tex.EncodeToJPG(95));
                    Destroy(tex);
                }
            }
            finally
            {
                if(audio)AudioRenderer.Stop();
                Time.captureFramerate=priorRate;
            }
            stream.Flush();
            Debug.Log("KOPI AUDIO "+AudioSettings.outputSampleRate+" "+stream.BaseStream.Length);
            Debug.Log("KOPI REEL "+number+" "+dest);
            fps=priorView;Title();ChooseCast(priorCast);studioPose=priorPose;
            Application.Quit(errors==0?0:1);
        }
    }
}
