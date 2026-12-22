using UnityEngine;
using System.Collections;
using System.IO;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        bool checking;
        int errors;
        string folder;
        void SetupChecks()
        {
            // A deterministic native acceptance route. No console, network, or player data involved.
            var args=System.Environment.GetCommandLineArgs();
            bool faceReel=System.Array.IndexOf(args,"-faceReel")>=0;
            bool rosterQA=System.Array.IndexOf(args,"-rosterQA")>=0;
            bool prologue22=System.Array.IndexOf(args,"-prologue22")>=0;
            checking=prologue22||faceReel||rosterQA||System.Array.IndexOf(args,"-kopiQA")>=0;
            if(!checking)return;
            if(System.Array.IndexOf(args,"-qaNoSync")>=0)QualitySettings.vSyncCount=0;
            if(Application.isBatchMode && SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                // Standalone batch mode has no drawable surface. Use a separate
                // camera target for inspection of the 3D scene, without IMGUI.
                int w=1280,h=800;
                int iw=System.Array.IndexOf(args,"-screen-width"),ih=System.Array.IndexOf(args,"-screen-height");
                if(iw>=0&&iw+1<args.Length&&int.TryParse(args[iw+1],out int readW))w=Mathf.Clamp(readW,640,3840);
                if(ih>=0&&ih+1<args.Length&&int.TryParse(args[ih+1],out int readH))h=Mathf.Clamp(readH,360,2160);
                captureStage=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32){antiAliasing=4};
                captureStage.Create();
                world.targetTexture=hands.targetTexture=captureStage;
                world.aspect=hands.aspect=(float)w/h;
                Debug.Log("KOPI offscreen scene "+w+"x"+h);
            }
            folder=Path.Combine(Application.temporaryCachePath,"KopiChecks");Directory.CreateDirectory(folder);
            Debug.Log("KOPI CHECKS "+folder); Application.runInBackground=true;
#if UNITY_EDITOR
            if(System.Array.IndexOf(args,"-branStudio")>=0){StartCoroutine(BranStudio());return;}
            if(System.Array.IndexOf(args,"-kenStudio")>=0){StartCoroutine(KenStudio());return;}
#endif
            if(System.Array.IndexOf(args,"-ken2")>=0){StartCoroutine(StudioChecks(Roster.Ken));return;}
            if(System.Array.IndexOf(args,"-bran2")>=0){StartCoroutine(StudioChecks(Roster.Bran));return;}
            if(System.Array.IndexOf(args,"-summer234")>=0){StartCoroutine(StudioChecks());return;}
            if(System.Array.IndexOf(args,"-bran233")>=0){StartCoroutine(CheckBran233());return;}
            if(System.Array.IndexOf(args,"-ken232")>=0){StartCoroutine(CheckKen232());return;}
            if(prologue22){StartCoroutine(Prologue22());return;}
            if(System.Array.IndexOf(args,"-zone222")>=0){StartCoroutine(ZoneChecks222());return;}
            if(System.Array.IndexOf(args,"-zonereel222")>=0){StartCoroutine(ZoneReel222());return;}
            if(System.Array.IndexOf(args,"-lanQA23")>=0){StartCoroutine(CheckLAN23(args));return;}
            if(System.Array.IndexOf(args,"-rain222")>=0){StartCoroutine(RainChecks222());return;}
            if(System.Array.IndexOf(args,"-reel221")>=0){StartCoroutine(Showreel221());return;}
            if(System.Array.IndexOf(args,"-cards221")>=0){StartCoroutine(CheckCards221());return;}
            if(System.Array.IndexOf(args,"-rounds2361")>=0){StartCoroutine(CheckRounds2361());return;}
            if(System.Array.IndexOf(args,"-storyQA236")>=0){StartCoroutine(StoryChecks236(args));return;}
            if(System.Array.IndexOf(args,"-scene235")>=0){StartCoroutine(SceneChecks235());return;}
            if(System.Array.IndexOf(args,"-maps221")>=0){StartCoroutine(MapCapture221());return;}
            if(System.Array.IndexOf(args,"-film22")>=0){StartCoroutine(Film22());return;}
            if(System.Array.IndexOf(args,"-heat22")>=0){StartCoroutine(FeelChecks22());return;}
            if(System.Array.IndexOf(args,"-lobby22")>=0){StartCoroutine(CheckLobby22());return;}
            if(System.Array.IndexOf(args,"-pace22")>=0){StartCoroutine(PaceTrace22());return;}
            if(System.Array.IndexOf(args,"-apollo21")>=0){StartCoroutine(ApolloChecks21());return;}
            if(System.Array.IndexOf(args,"-oracle21")>=0){StartCoroutine(OracleChecks21());return;}
            if(System.Array.IndexOf(args,"-film21")>=0){StartCoroutine(Film21());return;}
            if(System.Array.IndexOf(args,"-legend20")>=0){StartCoroutine(LegendChecks20());return;}
            if(System.Array.IndexOf(args,"-helio20")>=0){StartCoroutine(HelioChecks20());return;}
            if(System.Array.IndexOf(args,"-sun20")>=0){StartCoroutine(SunChecks20());return;}
            if(System.Array.IndexOf(args,"-film20")>=0){StartCoroutine(Film20());return;}
            if(System.Array.IndexOf(args,"-ballistics19")>=0){StartCoroutine(Ballistics19Checks());return;}
            if(System.Array.IndexOf(args,"-keris19")>=0){StartCoroutine(KerisCheck19());return;}
            if(System.Array.IndexOf(args,"-blade19")>=0){StartCoroutine(BladeCheck19());return;}
            if(System.Array.IndexOf(args,"-show19")>=0){StartCoroutine(SwordFilm19());return;}
            if(System.Array.IndexOf(args,"-shoal18")>=0){StartCoroutine(ShoalChecks18());return;}
            if(System.Array.IndexOf(args,"-travel18")>=0){StartCoroutine(TravelFilm18());return;}
            if(System.Array.IndexOf(args,"-ridge17")>=0){StartCoroutine(RidgeChecks17());return;}
            if(System.Array.IndexOf(args,"-islandFilm16")>=0){StartCoroutine(IslandFilm16());return;}
            if(System.Array.IndexOf(args,"-island16")>=0){StartCoroutine(IslandChecks16());return;}
            if(System.Array.IndexOf(args,"-light15")>=0){StartCoroutine(LightChecks15());return;}
            if(System.Array.IndexOf(args,"-run14")>=0){StartCoroutine(RunChecks14());return;}
            if(System.Array.IndexOf(args,"-runFilm14")>=0){StartCoroutine(RunFilm14());return;}
            if(System.Array.IndexOf(args,"-melaka13")>=0){StartCoroutine(MelakaChecks13());return;}
            if(System.Array.IndexOf(args,"-skills12")>=0){StartCoroutine(SkillChecks12());return;}
            if(System.Array.IndexOf(args,"-hands11")>=0){StartCoroutine(HandsQA11());return;}
            if(System.Array.IndexOf(args,"-film10")>=0){StartCoroutine(InspectFilm10());return;}
            if(System.Array.IndexOf(args,"-inspect10")>=0){StartCoroutine(InspectQA10());return;}
            if(System.Array.IndexOf(args,"-arsenal09")>=0||System.Array.IndexOf(args,"-arsenal08")>=0){StartCoroutine(ArsenalChecks(System.Array.IndexOf(args,"-quick")>=0));return;}
            if(System.Array.IndexOf(args,"-pace08")>=0){StartCoroutine(Pace08());return;}
            if(System.Array.IndexOf(args,"-actingQA")>=0){StartCoroutine(ExpressionQA(System.Array.IndexOf(args,"-movie")>=0));return;}
            if(rosterQA){StartCoroutine(RosterQA());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gripQA")>=0){StartCoroutine(GripQA());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-heatQA")>=0){StartCoroutine(HeatTrials());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-sensesQA")>=0){CheckSenses();Debug.Log("SENSES DONE errors="+errors);Application.Quit(errors);return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-detailQA")>=0){
                CheckStride061();CheckCarry061();CheckArms061();
                Debug.Log("DETAIL DONE errors="+errors);Application.Quit(errors);return;
            }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-scopeQA")>=0){StartCoroutine(CheckSights());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-festivalQA")>=0){StartCoroutine(FestivalChecks());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-flightQA")>=0){StartCoroutine(FlyChecks());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-releaseQA")>=0){StartCoroutine(ReleaseChecks());return;}
            if(System.Array.IndexOf(args,"-materials")>=0){StartCoroutine(MaterialReview());return;}
            if(faceReel){StartCoroutine(FaceReel());return;}
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-districtQA")>=0){StartCoroutine(DistrictChecks());return;}
            bool reel=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-kopiReel")>=0;
            bool fast=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-castQA")>=0;
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-motionQA")>=0){StartCoroutine(CheckMotion(true));return;}
            StartCoroutine(fast?CastReview(true):reel?Reel():Exercise());
        }
        void Expect(bool pass,string detail)
        {
            if(!pass){errors++;Debug.LogError("KOPI FAIL: "+detail);}
            else Debug.Log("KOPI OK: "+detail);
        }
        RenderTexture captureStage;
        Texture2D TakeFrame()
        {
            if(!captureStage)return ScreenCapture.CaptureScreenshotAsTexture();
            var previous=RenderTexture.active;
            var texture=new Texture2D(captureStage.width,captureStage.height,TextureFormat.RGB24,false);
            try
            {
                world.Render();
                if(hands.enabled)hands.Render();
                RenderTexture.active=captureStage;
                texture.ReadPixels(new Rect(0,0,texture.width,texture.height),0,0);
                texture.Apply();
            }
            finally {RenderTexture.active=previous;}
            return texture;
        }
        IEnumerator Photo(string name)
        {
            yield return null; yield return new WaitForEndOfFrame();
            Texture2D tex=TakeFrame();
            File.WriteAllBytes(Path.Combine(folder,name+".jpg"),tex.EncodeToJPG(94));Destroy(tex);
            Debug.Log("KOPI photo="+name+" at="+hero.Pos+" heat="+hero.heat+" gun="+hero.armed+" drinks="+hero.drinks+" alive="+left+" phase="+phase);
        }
        void MoveTo(Actor a,Vector3 p)
        {
            a.body.enabled=false;
            a.body.transform.position=p+Vector3.up*.04f;
            a.body.enabled=true;
            Physics.SyncTransforms();
        }
        IEnumerator District()
        {
            const float dt=1/60f;
            for(int i=0;i<3;i++)
            {
                Begin(); yaw=i==0?-90:i==1?90:180;pitch=8;
                Vector3 forward=Quaternion.Euler(0,yaw,0)*Vector3.forward;
                Vector3 dest=i==0?new Vector3(-27.5f,0,.5f):i==1?new Vector3(27.5f,0,.5f):new Vector3(0,0,-22.5f);
                MoveTo(hero,dest-forward*14.75f);
                for(int k=1;k<=4;k++)hero.Get(k);
                hero.Select(2+i);
                for(int j=0;j<29;j++)Tick(dt,Vector3.zero,false,false);
                yield return Photo("store"+i);
                pitch=0;
                for(int j=0;j<145;j++)Tick(dt,Vector3.forward,false,false);
                Expect((hero.Pos-dest).magnitude<2.4f,"entered store "+i+" pos "+hero.Pos);
                yaw+=42;
                CameraPose(dt);yield return Photo("inside"+i);
            }
            Begin();for(int i=1;i<=4;i++)hero.Get(i);
            for(int i=2;i<=4;i++)
            {
                hero.Select(i);hero.trigger=0;
                var target=team[1];
                MoveTo(target,new Vector3(0,0,-5.9f));
                target.heat=36.5f; target.alive=true;
                Fire(hero,(target.Eye-hero.Eye).normalized);
                for(int j=0;j<60;j++)UpdateBombs(dt);
                Expect(target.heat>(i==2?51:54),"weapon "+i+" damage, target "+target.heat);
            }
            Begin();hero.Get(3);yaw=29;pitch=7;
            for(int i=0;i<40;i++)Tick(dt,Vector3.zero,false,false);
            zoom=1;for(int i=0;i<17;i++)Tick(dt,Vector3.zero,false,false);
            yield return Photo("aim");
            foreach(int time in new[]{13,25,37,55,100})
            {
                clock=time; zoom=0;
                for(int i=0;i<44;i++){weather.At(time,hero.Pos,true);yield return null;}
                CameraPose(dt);yield return Photo("sky"+time);
                if(time==25)Expect(weather.Rate(hero.Pos)>weather.Rate(new Vector3(0,0,2)),"shelter");
                if(time==37)Expect(weather.Rate(hero.Pos)<0,"rain cools");
                if(time==100)Expect(Climate.Outside(hero.Pos)&&!Climate.Outside(Climate.Center),"final ring");
            }
            Begin();pitch=0;
            for(int j=0;j<220;j++)Tick(dt,Vector3.forward,false,false);
            for(int j=0;j<56;j++)Tick(dt,Vector3.right,false,false);
            Expect(hero.Owns(3),"walk to solar beam "+hero.Pos);
            for(int j=0;j<107;j++)Tick(dt,Vector3.left,false,false);
            Expect(hero.Owns(4),"walk to durian "+hero.Pos);
            hero.Select(1);quickLob=true;Tick(dt,Vector3.zero,false,false);
            Expect(hero.bombCD>3.9f && hero.weapon==1,"quick throw retains blaster");
        }
        IEnumerator Benchmark()
        {
            Begin();pitch=0;
            float sum=0;
            const int frames=600;
            float[] times=new float[frames];
            int aliveMin=team.Count,allCount=0;float allTime=0;
            for(int j=-32;j<frames;j++)
            {
                yield return null;
                float dt=Time.unscaledDeltaTime;
                if(j>=0)
                {
                    sum+=dt;times[j]=dt*1000f;
                    if(left==team.Count){allCount++;allTime+=dt;}
                }
                float t=(j+32)/332f;
                yaw=25*Mathf.Sin(t*6.28f);
                Tick(1/60f,Vector3.zero,false,false);
                aliveMin=Mathf.Min(left,aliveMin);
            }
            System.Array.Sort(times);
            Expect(allCount>0 && allTime>0,"captured frames before first elimination");
            Debug.Log("KOPI FULL LOBBY "+allCount+" frames, "+(allCount/allTime).ToString("F1")+" fps for "+allTime.ToString("F2")+" s before the first KO");
            Debug.Log("KOPI PERFORMANCE "+Screen.width+"x"+Screen.height+" "+frames+" frames "+(frames/sum).ToString("F1")+" fps, p95="+times[(int)(frames*.95f)-1].ToString("F2")+"ms; minAlive="+aliveMin+"; "+SystemInfo.graphicsDeviceName);
        }
        IEnumerator Exercise()
        {
            const float dt=1/60f;
            yield return new WaitForSecondsRealtime(.33f);
            yield return CheckCover();
            yield return CheckTemperature();
            yield return Exercise06();
            yield return Exercise05(false);
            yield return CheckMotion(false);
            yield return CastReview(false);
            yield return Photo("lobby");
            for(int j=1;j<=4;j++){PreviewGun(j);MenuPose(dt);yield return Photo("lobby"+j);}
            previewGun=1;MenuPose(dt);
            Begin(); yield return Photo("street");
            Expect(!hero.armed&&hero.drinks==0&&left==16,"fresh inventory");
            pitch=0;
            for(int i=0;i<300 && hero.Pos.z<10.6f;i++)
            {
                Tick(dt,Vector3.forward,false,false);
                if(i==84)yield return Photo("pickup");
                if(i==170)yield return Photo("steps");
                if(i%10==0)yield return null;
            }
            yield return Photo("landing");
            Expect(hero.armed&&hero.Pos.y>3.3f&&hero.drinks>0,"walked to second floor");
            foreach(var a in team)Debug.Log("KOPI actor "+a.name+" "+a.Pos+" armed="+a.armed+" heat="+a.heat);
            fps=false;RefreshView();CameraPose(dt);yield return Photo("chase");
            fps=true;RefreshView();
            hero.heat=91.5f;Tick(dt,Vector3.zero,false,false);
            yield return Photo("hot");
            Sip(hero);for(int i=0;i<21;i++)Tick(dt,Vector3.zero,false,false);
            Expect(hero.heat<68,"drink cooling"); yield return Photo("cold");
            for(int i=0;i<170 && hero.Pos.z>1.35f;i++)Tick(dt,Vector3.back,false,false);
            Expect(hero.Pos.y<.18f,"return to ground");yield return Photo("return");
            Begin();yaw=0;pitch=0;
            for(int i=0;i<82;i++)Tick(dt,Vector3.forward,false,false);
            Actor target=team[1];
            target.body.enabled=false;target.body.transform.position=new Vector3(0,.04f,-.75f);target.body.enabled=true;
            Physics.SyncTransforms();
            float before=target.heat;
            Tick(dt,Vector3.zero,true,false);
            Expect(target.heat>before+7,"center shot connects");yield return Photo("hit");
            Begin();
            for(int i=0;i<365;i++) Tick(dt,Vector3.zero,false,false);
            Expect(team[1].armed && team[2].armed && team[3].armed,"bots scavenged blasters");
            Debug.Log("KOPI bot upstairs "+team[3].Pos);
            Expect(team[3].Pos.y>3.1f,"rival climbed the stairs");
            yield return Photo("market");
            Begin();
            hero.Get(1);arms.Equip(1);
            hero.body.enabled=false;
            hero.body.transform.position=new Vector3(0,3.63f,12f);
            hero.body.enabled=true;
            target.body.enabled=false;target.body.transform.position=new Vector3(0,.03f,19.2f);target.body.enabled=true;
            Physics.SyncTransforms();
            yaw=0;pitch=-27; hero.pitch=pitch;
            CameraPose(dt);
            for(int i=0;i<25;i++) arms.Pose(.016f*i,dt,0,true,0,0,0,pitch,hero.heat);
            var line=new Ray(hero.Eye,(target.Eye-hero.Eye).normalized);
            bool clear=Trace(line,hero,42,out var info,out Actor pick);
            Expect(clear&&pick==target,"second-storey shot through window");
            Expect(Physics.Linecast(hero.Eye,new Vector3(0,0,13.5f),Arena),"sill provides cover");
            yield return Photo("angle");
            target.heat=95;Fire(hero,line.direction);
            Expect(!target.alive&&hero.eliminations==1,"overheat elimination");
            Begin();
            for(int i=0;i<137;i++)Tick(dt,Vector3.forward,false,false);
            for(int i=0;i<50;i++)Tick(dt,Vector3.left,false,false);
            Expect(hero.Owns(2),"walk to heat fan "+hero.Pos);
            hero.Select(2);Tick(dt,Vector3.zero,false,false);
            fps=false;RefreshView();
            Expect(hero.Owns(1)&&hero.weapon==2&&!hands.enabled,"switch view with inventory");
            fps=true;RefreshView();
            Pause();Expect(phase==Phase.Paused,"pause");Pause();
            Expect(phase==Phase.Fight&&hands.enabled,"resume");
            Begin();MoveTo(team[1],new Vector3(0,0,-4.5f));MoveTo(team[2],new Vector3(1,0,-4.5f));
            team[1].heat=team[2].heat=96;
            Heat(team[1],hero,8);
            Expect(hero.eliminations==1,"no premature damage");
            for(int j=0;j<30;j++)TickFalls(Frame);
            Expect(hero.eliminations>=2&&biggest>=2,"propagated chain");
            yield return District();
            yield return CheckFX();
            yield return Benchmark();
            Begin();int frames=0;
            while(phase==Phase.Fight && frames<6800)
            {
                Tick(dt,Vector3.zero,false,false);frames++;
                if(frames%90==0)yield return null;
            }
            Debug.Log("KOPI idle end "+clock+"s");
            Expect(phase==Phase.Over,"full round ends");
            for(int i=0;i<34;i++)StepEnd(dt);
            yield return Photo("finalblast");
            for(int i=0;i<116;i++)StepEnd(dt);
            Expect(onStage,"end showcase started"); yield return Photo("end");
            Begin();Expect(!hero.armed&&hero.drinks==0&&left==16&&clock==0,"replay"); yield return Photo("replay");
            // Test actual relocation paths independent of combat attrition.
            Begin();
            for(int j=0;j<6500;j++)
            {
                foreach(var peer in team){peer.heat=36.5f;peer.trigger=2;}
                Tick(dt,Vector3.zero,false,false);
                if(j%120==0)yield return null;
            }
            int safe=0;
            foreach(var peer in team)
            {
                if(peer!=hero && !Climate.Outside(peer.Pos))safe++;
                if(peer!=hero&&Climate.Outside(peer.Pos)) Debug.Log("KOPI outside "+peer.name+" "+peer.Pos);
            }
            Debug.Log("KOPI safe after rotation "+safe+"/15");
            Expect(safe>=12,"late ring navigation");
            Debug.Log("KOPI DONE errors="+errors);
            Application.Quit(errors==0?0:1);
        }
    }
}
