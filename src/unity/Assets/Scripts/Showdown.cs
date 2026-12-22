using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

namespace HeatRoyale
{
    public sealed partial class Showdown : MonoBehaviour
    {
        enum Phase {Title, Fight, Paused, Over, Startup}
        Phase phase;
        const float Duration=300f;
        const int Actors=1<<8, Hands=1<<9, GlassLayer=11, Arena=1|(1<<GlassLayer);
        readonly List<Actor> team=new List<Actor>();
        readonly List<Loot> items=new List<Loot>();
        Actor hero;
        HeroModel arms;
        int castIndex,mood;
        bool actingReel;
        float actingTime,priorInspect;
        // The crest of Ginger's helmet sits much higher than Toast's lens.
        // Tune the inspection camera only. Match eye heights remain unchanged.
        static readonly float[] FaceHeight={.016f,0,.083f,.052f,.04f,.047f,.027f,0,.008f,.045f,.079f,.059f,.097f,.056f,.114f,.076f,.114f,.068f,.040f,.062f,.043f};
        static readonly float[] FaceDistance={.282f,.278f,.284f,.29f,.284f,.291f,.302f,.31f,.295f,.304f,.317f,.32f,.31f,.319f,.3f,.301f,.347f,.309f,.300f,.268f,.316f};
        float spin,inspect,inspectTarget,inspectSpeed;
        bool spinning;
        const int CastCount=Roster.Count;
        readonly string[] castNames=Roster.Names;
        readonly Color[] castTones=Roster.Tones,castDetails=Roster.Details;
        readonly HeroModel[] cast=new HeroModel[CastCount], sleeves=new HeroModel[CastCount];
        readonly HeroModel[] opponentModels=new HeroModel[CastCount];
        HeroModel ArmsFor(int slot)
        {
            if(sleeves[slot]!=null)return sleeves[slot];
            var model=sleeves[slot]=new HeroModel(hands.transform,slot,true);
            Art.Layer(model.Root,9);
            model.Root.gameObject.SetActive(false);
            return model;
        }
        void ChooseCast(int index,bool announce=true)
        {
            hero.model.Root.gameObject.SetActive(false);
            arms.Root.gameObject.SetActive(false);
            turntable22=0;ignite22=lobbyTime;spin=0;castIndex=index;hero.model=cast[index];arms=ArmsFor(index);
            hero.model.Root.gameObject.SetActive(true);
            hero.model.ImpactRig.Greet();
            if(actingReel){actingTime=0;mood=5;}
            MenuPose(.016f);
            if(announce)fx.Sound(0,hero.Eye,false);
        }
        void AssignOpponents(bool range)
        {
            // Cache by appearance, not spawn point. A single reserve RIO can
            // stand in for any selected opponent, or the third practice target.
            for(int i=1;i<team.Count;i++)team[i].model.Root.gameObject.SetActive(false);
            for(int i=1;i<team.Count;i++)
            {
                var bot=team[i];
                int slot=bot.MatchSlot;
                if(inBattle23)slot=skin23[WireId23(i)];
                else if(range && i<=3)slot=i%3; // SURI, KAI, RIO
                else if(!range && slot==castIndex)slot=0;
                if(opponentModels[slot]==null)
                {
                    var model=opponentModels[slot]=new HeroModel(bot.body.transform,slot,false);
                    Art.Layer(model.Root,10);
                }
                bot.model=opponentModels[slot];
                if(bot.model.Root.parent!=bot.body.transform)
                    bot.model.Root.SetParent(bot.body.transform,false);
                bot.body.gameObject.name=bot.name;
            }
        }
        Camera world, hands;
        Lens lens;
        Juice fx;
        Climate weather;
        int combo,biggest;
        float priorKO;
        bool quickLob;
        readonly string[] arsenalEN={"EMPTY HANDS","SAMBAL","HEAT FAN","SOLAR BEAM","DURIAN"};
        readonly string[] arsenalCN={"空手","辣椒枪","热风炮","光束枪","榴莲弹"};
        string NameOf(int id)=>id<1?(Zh?arsenalCN:arsenalEN)[0]:Zh?Arsenal.Get(id).name:Arsenal.Get(id).en;
        string GunName(int gun)=>NameOf(gun==0?0:phase==Phase.Title?PreviewId(gun):hero.WeaponId(gun));
        Transform decor;
        float clock,yaw,pitch,kick,mark,ice,bob,announceUntil,hitYaw,redPulse,zoom;
        int ignoreLook;
        bool opening,driveCue;
        string lastCause;
        string note="";
        bool fps=false,won,autoLock=true,hot;
        int left,previewGun=3;
        Vector3 camTarget;
        float resultAge,lastPlayerHit;
        RaycastHit[] hits = new RaycastHit[20];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void StartGame()
        {
            if(FindAnyObjectByType<Showdown>())return;
            foreach(var camera in FindObjectsByType<Camera>())camera.gameObject.SetActive(false);
            new GameObject("HEAT ROYALE   /   Kopi 88").AddComponent<Showdown>();
        }
        void Awake()
        {
            Semporna18.Active=false;Shader.SetGlobalVector("_Tide18",Vector4.zero);IslandRoute16.Active=false;MelakaRoute13.Active=false;Shader.SetGlobalVector("_Melaka13",Vector4.zero);
            Application.targetFrameRate=90;
            QualitySettings.vSyncCount=1;
            QualitySettings.shadowDistance=67;
            QualitySettings.shadowProjection=ShadowProjection.StableFit;
            QualitySettings.anisotropicFiltering=AnisotropicFiltering.Enable;
            QualitySettings.shadows=ShadowQuality.All;
            QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
            QualitySettings.antiAliasing=4;
            QualitySettings.shadowCascades=4;
            QualitySettings.shadowCascade4Split=new Vector3(.084f,.218f,.49f);
            var sun=Art.Group(transform,"Golden hour").gameObject.AddComponent<Light>();
            sun.type=LightType.Directional; sun.transform.rotation=Quaternion.Euler(53f,33,0);
            sun.color=new Color(1f,.95f,.87f); sun.intensity=1.1f;
            sun.shadows=LightShadows.Soft; sun.shadowStrength=.965f; sun.shadowBias=.032f;sun.shadowNormalBias=.155f;
            sun.shadowNearPlane=.14f;
            Shader.SetGlobalVector("_SkyLight15",-sun.transform.forward);
            BindSurfaces15();
            RenderSettings.sun=sun;
            RenderSettings.skybox=new Material(Resources.Load<Shader>("Summer"));
            world=Art.Group(transform,"World Camera").gameObject.AddComponent<Camera>();
            world.gameObject.tag="MainCamera";
            world.allowHDR=false; world.nearClipPlane=.045f; world.farClipPlane=260;
            world.cullingMask=~Hands; world.fieldOfView=72;
            world.gameObject.AddComponent<AudioListener>();
            lens=world.gameObject.AddComponent<Lens>();
            hands=Art.Group(world.transform,"Arm Camera").gameObject.AddComponent<Camera>();
            hands.depth=world.depth+1; hands.nearClipPlane=.018f; hands.farClipPlane=6f;
            hands.cullingMask=Hands; hands.clearFlags=CameraClearFlags.Depth;
            hands.allowHDR=false; hands.fieldOfView=58;
            decor=Art.Group(transform,"Pasar Kopi");
            var stands=MarketWorld.Build(decor);
            MarketProps.Build(decor,stands);
            BuildCover(stands);BuildDistrictCover();
            Art.Batch(decor,true);BindFootprint15();InitHorizon();
            weather=new Climate(transform);
            fx=new Juice(transform,world);fx.InitFestivalAudio();fx.InitRadio();InitSkillSound12();InitSolar20();InitApollo21();InitThermalAudio22();
            lobbyMusic=PlayerPrefs.GetInt("LobbyMusic",1)==1;
            for(int i=0;i<16;i++)team.Add(new Actor(i,transform));
            hero=team[0];
            for(int i=1;i<team.Count;i++)opponentModels[team[i].MatchSlot]=team[i].model;
            for(int i=0;i<CastCount;i++)
            {
                var model=cast[i]=i==0?hero.model:new HeroModel(hero.body.transform,i,false);
                Art.Layer(model.Root,10);
                model.Root.gameObject.SetActive(i==0);
            }
            arms=ArmsFor(0);
            items.Add(new Loot(transform,new Vector3(0,0,-3.5f),1));
            int[] gunTypes={1,1,1, 2,3,4,1, 2,3,4,1, 2,3,4,1, 2,3,3,2,4};
            for(int i=0;i<RivalBrain.Guns.Length;i++)items.Add(new Loot(transform,RivalBrain.Guns[i],gunTypes[i]));
            items.Add(new Loot(transform,new Vector3(-4.9f,3.6f,10.6f),4));
            items.Add(new Loot(transform,new Vector3(-4.7f,0,2f),2));
            items.Add(new Loot(transform,new Vector3(.72f,3.6f,11f),0));
            items.Add(new Loot(transform,new Vector3(4,0,5),0));
            items.Add(new Loot(transform,new Vector3(-6,0,-6),0));
            foreach(var pos in RivalBrain.Drinks)items.Add(new Loot(transform,pos,0));
            foreach(var pos in DistrictGuns)items.Add(new Loot(transform,pos,1));
            foreach(var pos in DistrictLimes)items.Add(new Loot(transform,pos,0));
            InitWorkshop();
            drops=new AmmoDrops(transform);
            ReadChallenge();InitUI();InitPodium();BakeDistrictPlan();
            ResetMatch(true); Title(); ChooseCast(1,false);
            SetupChecks();
            if(!checking)
            {
                mapChoice13=3;
                var args=System.Environment.GetCommandLineArgs();
                bool bran=System.Array.IndexOf(args,"-branPreview")>=0;
                bool ken=System.Array.IndexOf(args,"-kenPreview")>=0 || (!bran&&Application.productName.Contains("KEN BRAN 2.0"));
                // Preview builds can be double-clicked directly. Never persist a character choice.
                bool summer=System.Array.IndexOf(args,"-summerPreview")>=0 ||
                    (!bran&&!ken&&Application.productName.IndexOf("SUMMER 2.0",System.StringComparison.OrdinalIgnoreCase)>=0);
                if(summer||bran||ken)
                {
                    ChooseCast(summer?Roster.Summer:bran?Roster.Bran:Roster.Ken,false);
                    Welcome();
                }
                else StartIdents();
            }
        }
        void ResetMatch(bool training=false,bool range=false)
        {
            ClearClimate22();EndExam();RangeSlow(false);ResetFestival();ClearSight();practice=false;lastCause="";driveCue=false;kickAge=1;kickYaw=kickRoll=0;clock=yaw=kick=mark=ice=bob=announceUntil=redPulse=0;
            pitch=3.3f; opening=true; left=team.Count; won=hot=false; note="";
            lastPlayerHit=-10;combo=biggest=0;priorKO=-10;quickLob=false; arms.Equip(0);
            ClearFalls();ResetCover();fx.Clear(); ClearBombs(); ClearTags(); resultAge=0; lens.rain=0;
            PrepareRotation(training);
            ResetWorkshop(training,range);
            weather.At(0,hero.Pos,false);
            hero.Spawn(shoal18?Semporna18.Start:island16?IslandRoute16.Start:new Vector3(0,0,melaka13?-27:-11));
            if(shoal18){hero.yaw=yaw=90;hero.body.transform.rotation=Quaternion.Euler(0,yaw,0);Sun18(0,0);}
            if(island16){hero.yaw=yaw=Mathf.Atan2(11,9)*Mathf.Rad2Deg;hero.body.transform.rotation=Quaternion.Euler(0,yaw,0);ResetCable16();Sky16(0);}
            AssignOpponents(range);
            for(int i=1;i<team.Count;i++)team[i].Spawn(RivalBrain.Spawns[i-1]);
            foreach(var l in items)l.Reset();
            eyeSpeed=eyeSpring=bob=supplyFlash=emptyClick=0;stairY=hero.Eye.y;
            drops.Reset(items);
            Physics.SyncTransforms();
        }
        void Title()
        {
            SwitchMap13(0);
            ResetDestination221();ClearClimate22();EndExam();RangeSlow(false);ResetFestival();ClearSight();practice=false;Release(); turntable22=0;actingReel=false;actingTime=0;mood=0;phase=Phase.Title;spin=inspect=inspectTarget=inspectSpeed=0;world.depthTextureMode=DepthTextureMode.Depth;
            hero.body.enabled=false;
            weather.At(0,Vector3.zero,false);
            hero.model.Equip(1);
            ClearFalls();ResetCover();fx.Clear(); ClearBombs(); ClearTags(); resultAge=0;
            hero.body.transform.SetPositionAndRotation(new Vector3(3.22f,0,-8.22f),Quaternion.Euler(0,234,0));
            hero.model.Root.gameObject.SetActive(true);
            for(int i=1;i<team.Count;i++){team[i].model.Root.gameObject.SetActive(false);team[i].body.enabled=false;}
            foreach(var l in items)l.root.gameObject.SetActive(false);
            HideWorkshop();drops.Hide();hands.enabled=false;
            lens.rain=lens.heat=lens.ice=lens.hit=0;
            MenuPose(.02f);
        }
        void LobbyIdle(float dt)
        {
            lobbyTime+=dt;
            if(turntable22>0){
                float arc=Mathf.Min(turntable22,Mathf.Max(5,turntable22*10)*dt);
                spin=Mathf.Repeat(spin+arc,360);turntable22-=arc;
            }
            if(actingReel)
            {
                actingTime=Mathf.Repeat(actingTime+dt,14f);
                mood=ReelMood(actingTime);
            }
            if(!InSurf)ReleaseSurf();
            MenuPose(dt);
        }
        void MenuPose(float dt)
        {
            float a=Time.unscaledTime;
            var pos=new Vector3(1f+.045f*Mathf.Sin(a*.65f),.82f,-10.10f);
            // Dolly toward the face while keeping the same room for the cards.
            float yawRoom=Mathf.Atan(Mathf.Min(.42f,.235f*world.aspect)*2f*Mathf.Tan(25.6f*Mathf.Deg2Rad))*Mathf.Rad2Deg;
            var at=hero.Pos;
            float entry=1-Sweep(.39f,1.06f,lobbyTime);
            pos+=new Vector3(-.57f,.29f,-.56f)*entry;
            pos=Vector3.Lerp(pos,at+(pos-at)*FaceDistance[castIndex],inspect);
            pos.y=Mathf.Lerp(.877f,1.592f+FaceHeight[castIndex],inspect);
            float heading=Mathf.Atan2(at.x-pos.x,at.z-pos.z)*Mathf.Rad2Deg;
            world.transform.SetPositionAndRotation(pos,Quaternion.Euler(Mathf.Lerp(-.72f,1.35f,inspect),heading-yawRoom,0));
            world.fieldOfView=51.2f;
            lens.focus=Vector3.Dot(at-pos,world.transform.forward);
            lens.portraitHead=(hero.model.Look==Roster.Bran||hero.model.Look==Roster.Ken||hero.model.Look==Roster.Summer) ? hero.model.ImpactRig.PortraitHead : null;
            hero.body.transform.rotation=Quaternion.Euler(0,238-43*entry+spin+4*Mathf.Sin(a*.75f),0);
            hero.model.previewMood=mood;
            if(!actingReel&&previewGun>0)hero.model.SetArsenal(previewGun,PreviewId(previewGun),PreviewRank(previewGun));
            hero.model.Present(a,dt,actingReel?0:previewGun);
        }
        static int ReelMood(float t)=>t<2.9f?5:t<4.33f?1:t<6.3f?2:t<7.5f?3:t<9.9f?4:t<11.94f?7:0;
        void ToggleActing()
        {
            if(!actingReel)priorInspect=inspectTarget;
            actingReel=!actingReel;actingTime=0;
            mood=actingReel?5:0;
            if(actingReel)hero.model.ImpactRig.Greet();
            inspectTarget=actingReel?1:priorInspect;
            spin=0;fx.Sound(0,hero.Eye,false);
        }
        void NextMood()
        {
            if(actingReel)
            {
                // Jump to the next cue without pausing the review or drawing a weapon.
                actingTime=mood==5?2.9f:mood==1?4.33f:mood==2?6.3f:mood==3?7.5f:
                    mood==4?9.9f:mood==7?11.94f:0;
                mood=ReelMood(actingTime);
            }
            else
            {
                mood=mood==4?7:mood==7?5:mood==5?0:mood+1;
                inspectTarget=mood>0?1:0;
            }
            spin=0;fx.Sound(0,hero.Eye,false);
        }
        void PreviewGun(int k)
        {
            if(actingReel){actingReel=false;mood=0;inspectTarget=priorInspect;}
            previewGun=k;
            fx.Sound(0,hero.Eye,false);
        }
        void Begin(bool training=false,bool showcase=false,bool aerial=false)
        {
            SwitchMap13(!training&&aerial?ChooseMap13():0);
            ResetMatch(training,training && !showcase);
            phase=Phase.Fight;world.depthTextureMode=DepthTextureMode.Depth;lens.focus=0;lens.portraitHead=null;
            hero.Animate(0,.016f);
            arms.Drive(hero);arms.Pose(0,.016f,0,false,0,0,0,0,36.5f);lens.heat=36.5f;lens.ice=lens.hit=0;
            RefreshView(); if(!showcase)SetMouse(); CameraPose(.016f);
            if(aerial)TakeOff();
            else if(!training||showcase)StartStreet();
            else fx.Sound(0,hero.Eye,false);
        }
        void RefreshView()
        {
            bool first=fps && phase!=Phase.Over;
            hero.model.Root.gameObject.SetActive(hero.alive&&!first);
            hands.enabled=first;
            arms.Root.gameObject.SetActive(first);
        }
        void SetMouse()
        {
            ignoreLook=2;
            if(autoLock && !checking){Cursor.lockState=CursorLockMode.Locked;Cursor.visible=false;}
            else Release();
        }
        void Release() {Cursor.lockState=CursorLockMode.None; Cursor.visible=true;}
        void Pause()
        {
            if(phase==Phase.Fight){EndExam();if(!flying){ClearSight();RefreshView();CameraPose(0);}Release();phase=Phase.Paused;if(island16)StopIsland16();fx.Quiet();fx.PauseFestival(true);PauseBlade19(true);PauseIntro18(true);PauseSkillSound12(true);}
            else if(phase==Phase.Paused){phase=Phase.Fight; SetMouse();fx.PauseFestival(false);PauseBlade19(false);PauseIntro18(false);PauseSkillSound12(false);}
        }
        void OnApplicationFocus(bool focus)
        {
            if(checking)return;
            HandleFocus23(focus);
        }
        void HandleFocus23(bool focus)
        {
            if(lan23!=null){if(inBattle23&&!focus)PauseLAN23(true);return;}
            if(!focus){if(armoryOpen)return;if(previewSequence)Title();else if(phase==Phase.Fight)Pause();}
        }
        void OnDestroy()
        {
            lan23?.Dispose();
            Release();
            DisposeMelt22();DropFootprints15();DisposeMelaka13();DisposeCable16();
            if(districtPlan){districtPlan.Release();Destroy(districtPlan);}
            Shader.SetGlobalVector(TitleID22,Vector4.zero);ClearClimate22();FreeFever221();DisposeWorldThermal22();DisposeThermalAudio22();
            DisposeApollo21();DisposeSun20();DisposePanorama20();skillArt12?.Dispose();DisposeSkillSound12();DisposeBlade19();foley10?.Dispose();ornaments.Dispose();mythShow.Dispose();DisposeArmory();DisposeIdents();fx?.DisposeRadio();DisposeHorizon();DisposePodium();DisposeArrival();fx?.DisposeFestivalAudio();
            ReleaseFalls();ReleasePortraits();
            if(windowMaterial)Destroy(windowMaterial);if(shardPaint)Destroy(shardPaint);
            if(triangle)Destroy(triangle);if(crateMesh)Destroy(crateMesh);
            if(damageArc)Destroy(damageArc);
            if(azimuth)Destroy(azimuth);if(playerArrow)Destroy(playerArrow);if(destinationRing)Destroy(destinationRing);
            if(shade)Destroy(shade);if(fade)Destroy(fade);
        }
        void Update()
        {
            if(checking)return;
            float dt=MatchDelta23();
            if(dt<=0)return;
            if(lan23==null)dt=ImpactTime(dt);
            bool enter=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter);
            StepFrame23(dt,enter,Input.GetKeyDown(KeyCode.Escape));
        }
        void StepFrame23(float dt,bool enter,bool escape)
        {
            if((lan23==null||inBattle23)&&Input.GetKeyDown(KeyCode.M))MuteAudio();
            if((lan23==null||inBattle23)&&Input.GetKeyDown(KeyCode.N))SwitchMusic();
            // Only the LAN menu owns Escape in a room. A resume must never
            // fall through to the offline pause, restart or lobby shortcuts.
            if(lan23!=null){
                bool activeHost=inBattle23&&self23==0&&loaded23&&!finished23;
                try{
                    if(UpdateLan23(dt,enter,escape))return;
                    stage23="input";
                    RadioTick(Time.unscaledDeltaTime);
                    FightInput23(dt,enter);
                }catch(System.Exception e)when(activeHost&&inBattle23&&lan23!=null&&lan23.InMatch){
                    HostFault23(e);
                }
                return;
            }
            IntroKeys18();
            if(phase==Phase.Startup)
            {
                // Consume an advance here. It must never also press Play in the lobby.
                bool advance=enter||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0);
                AdvanceIdent(slate==Ident.Story?Time.unscaledDeltaTime:Mathf.Min(.05f,Time.unscaledDeltaTime),advance);
                return;
            }
            RadioTick(Time.unscaledDeltaTime);
            if(armoryOpen){ArmoryInput(enter);return;}
            if(previewSequence)
            {
                if(escape)Title();
                else if(enter)LaunchRound();
                else if(Input.GetKeyDown(KeyCode.P))NextPreview();
                else PlayPreview(dt);
                return;
            }
            if(phase==Phase.Title)
            {
                if(InSurf)
                {
                    if(enter||Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0))
                        SkipSurf();
                    else LobbyIdle(dt);
                    return;
                }
                if(Input.GetKeyDown(KeyCode.J)){OpenRoom23();return;}
                if(Input.GetKeyDown(KeyCode.S)){ChooseCast(Roster.Summer);return;}
                if(Input.GetKeyDown(KeyCode.K)){ChooseCast(Roster.Ken);return;}
                if(Input.GetKeyDown(KeyCode.B)){ChooseCast(Roster.Bran);return;}
                if(!actingReel&&Input.GetKeyDown(KeyCode.Tab))CycleMap13();
                if(Input.GetKeyDown(KeyCode.Z))ChooseChallenge((Challenge.Level+1)%3);
                if(Input.GetKeyDown(KeyCode.U)){OpenArmory();return;}
                if(Input.GetKeyDown(KeyCode.P)){OpenPreview();return;}
                if(Input.GetKeyDown(KeyCode.C)||(actingReel&&escape)){ToggleActing();return;}
                inspectTarget=Mathf.Clamp01(inspectTarget+Input.mouseScrollDelta.y*.135f);
                inspect=Mathf.SmoothDamp(inspect,inspectTarget,ref inspectSpeed,.16f,Mathf.Infinity,dt);
                if(Input.GetMouseButtonDown(0))spinning=Input.mousePosition.x>Screen.width*.51f&&Input.mousePosition.x<Screen.width-86*scale&&Input.mousePosition.y<Screen.height*.87f;
                if(!Input.GetMouseButton(0))spinning=false;
                if(spinning)spin=Mathf.Repeat(spin-Input.GetAxisRaw("Mouse X")*4.2f,360);
                if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))ChooseCast((castIndex+CastCount-1)%CastCount);
                if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))ChooseCast((castIndex+1)%CastCount);
                for(int k=0;k<=4;k++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0+k))) PreviewGun(k);
                LobbyIdle(dt);
                if(Input.GetKeyDown(KeyCode.E))NextMood();
                if(Input.GetKeyDown(KeyCode.T))Range();
                else if(enter||Input.GetKeyDown(KeyCode.Space))LaunchRound();
                else if(escape)Application.Quit();
                else if(Input.GetKeyDown(KeyCode.V))fps=!fps;
                return;
            }
            if(phase==Phase.Over)
            {
                StepEnd(dt);
                if(enter||Input.GetKeyDown(KeyCode.R))LaunchRound();
                else if(escape)Title();
                return;
            }
            if(practice&&escape){Title();return;}
            if(practice&&Input.GetKeyDown(KeyCode.U)){OpenArmory();return;}
            if(practice&&Input.GetKeyDown(KeyCode.T)){Range();return;}
            if(escape){Pause();return;}
            if(phase==Phase.Paused)
            {
                if(Input.GetKeyDown(KeyCode.B))Title();
                else if(enter)Pause();
                else if(Input.GetKeyDown(KeyCode.R))LaunchRound();
                return;
            }
            FightInput23(dt,enter);
        }
        void FightInput23(float dt,bool enter)
        {
            if(checking&&openingTest23){OpeningInput23(dt);return;}
            if(Input.GetKeyDown(KeyCode.L)){autoLock=!autoLock;SetMouse();}
            if(flying){FlightInput(enter);return;}
            if(ExamKey())ToggleExam();
            if(examining!=0&&(Input.GetMouseButton(0)||Input.GetMouseButtonDown(1)||Input.GetKeyDown(KeyCode.R)||
                Input.GetKeyDown(KeyCode.Q)||Input.GetKeyDown(KeyCode.F)||Input.GetKeyDown(KeyCode.X)||
                Input.GetKeyDown(KeyCode.E)||Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.V)))
                EndExam();
            if(Input.GetKeyDown(KeyCode.V))ChangeCamera();
            if(practice)
            {
                if(Input.GetKeyDown(KeyCode.J))RangeSlow(!studyShots);
                StepRangeWeapon();
            }
            if(practice && Input.GetKeyDown(KeyCode.B)){CoverPractice();return;}
            if(practice && Input.GetKeyDown(KeyCode.H))CycleRangeHeat();
            if(practice && Input.GetKeyDown(KeyCode.G))CycleRangeWeather();
            if(!Guest23&&Input.GetKeyDown(KeyCode.F))Sip(hero);
            if(!Guest23&&Input.GetKeyDown(KeyCode.Space))hero.QueueJump();
            if(!Guest23&&Input.GetKeyDown(KeyCode.R))Reload(hero,true);
            for(int id=1;id<=4;id++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0+id)))
            {
                if(hero.Owns(id))PickWeapon(id);
                else Tell("SLOT "+id+"  /  EMPTY",id+" 号位空着，靠近武器拾取");
            }
            int scroll=(int)Mathf.Sign(Input.mouseScrollDelta.y);
            if(Mathf.Abs(Input.mouseScrollDelta.y)>.01f && hero.armed)
            {
                for(int i=1;i<=4;i++){int w=(hero.weapon-1-scroll*i+8)%4+1;if(hero.Owns(w)){PickWeapon(w);break;}}
            }
            if(!Guest23&&Input.GetKeyDown(KeyCode.Q))
            {
                if(!hero.Owns(4))Tell("FIND A THROWABLE","先捡投掷物");
                else if(hero.bombCD<=0&&hero.sip<=0)quickLob=true;
            }
            Vector3 move=new Vector3(Key(KeyCode.D)-Key(KeyCode.A),0,Key(KeyCode.W)-Key(KeyCode.S));
            if(Input.GetMouseButtonDown(1)){if(hero.IsMelee){if(!Guest23)RequestLunge19();}else ClickSight();}
            float gaitSpeed=Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl)?.355f:Mathf.Lerp(1,.62f,zoom);
            move=Vector3.ClampMagnitude(move,1)*gaitSpeed;
            bool free=ignoreLook>0||Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt);
            if(ignoreLook>0)ignoreLook--;
            float sensitivity=1.84f*AimScale;
            float x=free?0:Input.GetAxisRaw("Mouse X")*sensitivity;
            float y=free?0:Input.GetAxisRaw("Mouse Y")*sensitivity;
            if(Mathf.Abs(y)>.01f||Key(KeyCode.UpArrow)+Key(KeyCode.DownArrow)>0||Input.GetMouseButton(0))opening=false;
            if(shoal18&&opening)pitch=Mathf.Lerp(3.3f,-.47f,Mathf.InverseLerp(-58,-52,hero.Pos.x));
            else if(island16&&opening)pitch=Mathf.Lerp(3.3f,-.47f,Mathf.InverseLerp(-55,-50,hero.Pos.x));
            else if(opening)pitch=Mathf.SmoothStep(3.3f,-.47f,Mathf.InverseLerp(melaka13?-27:-11,melaka13?-20:-5,hero.Pos.z));
            yaw+=x+dt*110*AimScale*(Key(KeyCode.RightArrow)-Key(KeyCode.LeftArrow));
            pitch=Mathf.Clamp(pitch+y+dt*76*AimScale*(Key(KeyCode.UpArrow)-Key(KeyCode.DownArrow)),-78,77);
            if(Guest23){PlayGuest23(dt,move,true);return;}
            bool fire=Input.GetMouseButton(0),dash=Input.GetKeyDown(KeyCode.RightShift)||Input.GetKeyDown(KeyCode.LeftShift);
            if(inBattle23){
                requestSkill12|=Input.GetKeyDown(KeyCode.C);
                tap23|=Input.GetMouseButtonDown(0);
                HostFrame23(dt,move,fire,dash);
            }else{
                requestSkill12=Input.GetKeyDown(KeyCode.C);
                Tick(DrillStep(dt),move,fire,dash);
            }
        }
        void PickWeapon(int id)
        {
            if(id!=hero.weapon && hero.Owns(id)){EndExam();ClearSight();StopUpgrade();}
            if(Guest23)switchSlot23=id;
            hero.Select(id);fx.Sound(0,hero.Eye,false);
            Tell(GunName(id)+"    /    READY",GunName(id)+"已装备");
        }
        static int Key(KeyCode k) => Input.GetKey(k)?1:0;
        void Tick(float dt,Vector3 walk,bool fire,bool dash)
        {
            RestoreApolloLight21();RestoreSky20();
            clock+=dt;
            if(shoal18)Rig18.Tick(clock,hero);
            if(island16)TickCable16(dt);
            if(melaka13)TickRiver13(dt);
            AdvanceSkills12(dt);
            TickSun20(dt,fire);
            AdvanceApollo21(dt,fire);
            StepBlade19();
            if(streetActive)StepStreet(dt);
            if(practice)weather.At(0,hero.Pos,true,RangeSkies[rangeSky],clock);
            else weather.At(clock,hero.Pos,true,step:inBattle23?dt:-1);
            if(shoal18)Sun18(clock,clock);
            if(island16){Sky16(clock);AudioIsland16(dt);}
            if(melaka13)LightMelaka13(clock);
            fx.Showers(weather.rain,Climate.Inside(hero.Pos),dt);
            UpdateBombs(dt);
            mark-=dt; ice=Mathf.Max(0,ice-dt*.86f);
            SettleKick(dt);
            TickFalls(dt);fx.Tick(dt);TickTags(dt);
            supplyFlash=Mathf.Max(0,supplyFlash-dt*1.5f);
            if(!practice){foreach(var l in items)l.Update(clock);drops.Tick(clock);}
            if(practice)
            {
                if(resetTargets>0 && clock>=resetTargets && falls.Count==0)Targets();
            }
            hero.yaw=yaw;hero.pitch=pitch;
            // A durian can eliminate the runner before movement. Do not tick
            // weather, dashes or pickups on the eliminated body.
            bool lunging=lunge19&&CanLunge19();
            lunge19=false;
            if(hero.alive)Walk(hero,Quaternion.Euler(0,yaw,0)*(lunging?Vector3.forward:walk),dash||lunging,dt);
            if(lunging&&hero.alive&&hero.IsMelee&&hero.dash>0)StartBlade19(hero,hero.body.transform.forward,2);
            if(hero.alive)StepWorkshop(dt,fire,dash);
            StepExam(dt,fire,dash);
            AdvanceSight(dt);
            hero.model.aim01=zoom;
            CameraPose(dt);
            if(requestSkill12){requestSkill12=false;CastSkill12();}
            if(quickLob && hero.Owns(4) && hero.alive && hero.bombCD<=0 && hero.sip<=0)
            {
                quickLob=false;
                hero.reload=0;hero.model.QuickLob();arms.QuickLob();
                Launch(hero,(camTarget-hero.Eye).normalized);
                hero.trigger=Mathf.Max(hero.trigger,.27f);
            }
            if(hero.alive && WeaponTrigger(fire,dt))
            {
                if(hero.armed) Fire(hero,(camTarget-hero.Eye).normalized);
                else if(clock>=announceUntil) Tell("FIND A WEAPON  /  FOLLOW THE RING","走近彩色光圈捡武器");
            }
            if(inBattle23)stage23="actors";
            foreach(var a in team)
            {
                if(!a.alive || a.id==0)continue;
                if(practice){a.Walk(Vector3.zero,false,dt);continue;}
                if(Human23(a)){StepGuest23(a,dt);continue;}
                var cmd=a.brain.Think(a,team,items,clock,dt,drops);
                Vector3 aim=cmd.aim.sqrMagnitude>.01f?cmd.aim.normalized:a.body.transform.forward;
                a.yaw=Mathf.Atan2(aim.x,aim.z)*Mathf.Rad2Deg;
                a.pitch=Mathf.Asin(Mathf.Clamp(aim.y,-1,1))*Mathf.Rad2Deg;
                // Occasional evasive hops on clear ground. Stay on foot near
                // the gallery, narrow stair opening and the shop windows.
                if(a.grounded && clock>a.evadeAt && a.hit>.59f && a.id%3!=0 &&
                   !cmd.dash && a.Pos.y<.18f && cmd.move.sqrMagnitude>.55f &&
                   !Climate.Inside(a.Pos) && RivalRoute.Clear(a.Pos,a.Pos+cmd.move.normalized*3.6f))
                {a.QueueJump();a.evadeAt=clock+5.5f+.23f*a.id;}
                Walk(a,cmd.move,cmd.dash,dt);
                if(!a.alive)continue;
                if(cmd.weapon>0)a.Select(cmd.weapon);
                if(cmd.drink)Sip(a);
                if(cmd.shoot)Fire(a,aim);
            }
            if(inBattle23)stage23="animate";
            foreach(var a in team)
            {
                if(!a.alive)continue;
                a.CheckClearance(dt);
                a.Animate(clock,dt);
                int foot=WeaponFootstep(a,a.model.Footstep);
                if(!practice)RivalBrain.EmitNoise(a,team,foot,clock);
                if(foot!=0 && a.grounded && (a==hero || (a.Pos-hero.Pos).sqrMagnitude<18*18))
                    fx.Step(a.model.FootPosition,a!=hero,foot,a.pace);
            }
            FeelWeather22(dt);
            arms.Drive(hero);arms.Equip(hero.weapon); arms.aim01=zoom;
            if(fps)arms.Pose(clock,dt,hero.pace,hero.armed,hero.shot,hero.sip,hero.dash,pitch,hero.heat);
            lens.rain=weather.rain*(Climate.Inside(hero.Pos)?0:1);lens.heat=hero.heat; lens.ice=ice; lens.hit=hero.hit;
            if(!driveCue && hero.Overdrive){driveCue=hot=true;fx.Sound(21,hero.Eye,false);}
            if(driveCue && hero.heat<88)driveCue=false;
            if(!hot && hero.alive && hero.heat>=80){hot=true;fx.Sound(8,hero.Eye,false);}
            if(hot && hero.heat<75)hot=false;
            if(hero.alive && hero.heat>=80 && clock>redPulse){fx.Sound(7,hero.Eye,false);redPulse=clock+(hero.heat>=90?.43f:.74f);}
            if(inBattle23){AfterHost23(dt);return;}
            if(!practice&&(!hero.alive||(left<=1 && falls.Count==0)||clock>=Duration))
            {
                won=hero.alive;
                foreach(var a in team)if(a.alive && a.heat<hero.heat)won=false;
                if(won){hero.cheer=1;hero.Animate(clock,dt);}
                EndExam();ClearSight();phase=Phase.Over;ResetApollo21();ResetSun20();ClearPanorama20();if(island16)StopIsland16(); fx.Quiet(); StopSkillSound12(); Release(); RefreshView();
                lens.hit=lens.ice=0;
                CameraPose(dt);
                StartEnd();
            }
        }
        void LateUpdate(){
            HeatLobbyFrame22();
            if(playing22&&(phase!=Phase.Fight||flying||armoryOpen||previewSequence))ClearClimate22();
            FeverFrame221();RenderSun20();RenderApollo21();fx.trails.Render();DrawCarried10();DrawSkill12();}
        void Walk(Actor a,Vector3 move,bool dash,float dt)
        {
            WeaponMotion(a,ref move,ref dash,dt);
            if(a.IsMelee)a.weaponMove*=1.1f;
            if(a.Walk(move,dash,dt))fx.Sound(4,a.Pos,a!=hero);
            if(a.jumped)fx.Sound(15,a.Pos,a!=hero);
            if(a.landed&&a.impact>.36f)fx.Sound(16,a.Pos,a!=hero);
            Supplies(a,dt);
            if(practice){if(a==hero)a.heat=rangeHeat;return;}
            if(a.heat>=100){if(a==hero)lastCause=T("Overheated during a dash","冲刺时过热");Pop(a,null);return;}
            a.heat=Mathf.Max(36.5f,a.heat+WeaponWeather(a,weather.Rate(a.Pos))*dt);
            if(a.heat>=100)
            {
                if(a==hero)lastCause=Climate.Outside(a.Pos)?T("Overheated outside the safe zone","在安全区外过热"):T("Overheated in the sun","在阳光下过热");
                Pop(a,null);return;
            }
            CollectGear(a);
        }
        void Sip(Actor a)
        {
            if(a.sip>0)return;
            if(practice && a==hero && a.drinks>0)rangeHeat=Mathf.Max(36.5f,a.heat-26);
            if(a.drinks<=0){if(a==hero)Tell("NO DRINKS   /   LOOK FOR CYAN","没有冷饮，寻找青色光圈");return;}
            a.reload=0;a.drinks--; a.sip=1; a.heat=Mathf.Max(36.5f,a.heat-26);
            if(a!=hero)fx.Sound(3,a.Eye,true); if(a==hero){sipCue22=true;ice=1;Tell("COOLED DOWN","降温成功");}
        }
        void CameraPose(float dt)
        {
            PositionSight(dt);
            LiftSun20();FrameApollo21();
            Vector3 at=world.transform.position;
            var ray=new Ray(at,world.transform.forward);
            camTarget=Trace(ray,hero,240,out var info,out _)?info.point:ray.GetPoint(240);
            coverAim=null;
            if(info.collider!=null)coverByCollider.TryGetValue(info.collider,out coverAim);
            if(phase==Phase.Over&&!hero.alive)
            {
                lens.heat=0;
                Vector3 center=hero.Pos+Vector3.up*1.1f;
                // Show the final blast even if the previous view pointed up or down.
                var away=Quaternion.Euler(0,yaw,0)*new Vector3(.55f,1.25f,-4.9f);
                float gap=away.magnitude;
                if(Physics.SphereCast(center,.16f,away.normalized,out var block,gap,Arena))
                    gap=Mathf.Max(.1f,block.distance-.06f);
                world.transform.SetPositionAndRotation(center+away.normalized*gap,Quaternion.LookRotation(-away));
            }
            ApplyImpactShake();
            if(shoal18&&world.transform.position.y<Semporna18.Level+.235f){
                var q=world.transform.position;q.y=Semporna18.Level+.235f;world.transform.position=q;
            }
        }
        bool Trace(Ray ray,Actor omit,float distance,out RaycastHit best,out Actor victim)
        {
            int count=Physics.RaycastNonAlloc(ray,hits,distance,Actors|Arena,QueryTriggerInteraction.Ignore);
            bool any=false; best=default; victim=null;
            for(int i=0;i<count;i++)
            {
                var h=hits[i];
                if(h.collider==omit.body || h.distance>=distance)continue;
                distance=h.distance; best=h; any=true;victim=null;
                foreach(var a in team)if(a.body==h.collider){victim=a;break;}
            }
            return any;
        }
        void Heat(Actor target,Actor source,float heat,float delay=0,Vector3 impulse=default,int sourceGun=0)
        {
            if(!target.alive || (practice&&target==hero) || ((target==hero||Human23(target)) && clock<10 && source!=target))return;
            // Apply once for all inbound sources, including simultaneous chain
            // explosions. Recoil, shoves and outgoing weapon power use full force.
            float gain=Guarded23(target)?heat*.4f:heat;
            if(target==hero)
            {
                EndExam();StopUpgrade();
                IncomingImpact(source,impulse,heat);
                gain*=Challenge.Incoming*(clock-lastPlayerHit<.75f?.17f:.34f);
                gain*=Mathf.Lerp(.7f,1.2f,Mathf.InverseLerp(20,230,clock));
                lastPlayerHit=clock;
            }
            else if(Human23(target))
            {
                StopGuestUpgrade23(target);
                var control=controls23[target.id];
                gain*=Challenge.Incoming*(clock-control.lastHit<.75f?.17f:.34f);
                gain*=Mathf.Lerp(.7f,1.2f,Mathf.InverseLerp(20,230,clock));
                control.lastHit=clock;
            }
            else if(!practice&&source!=hero&&source!=null&&!Human23(source))
                gain*=Mathf.Lerp(.72f,1f,Mathf.InverseLerp(25,160,clock));
            target.heat+=gain;target.hit=1;
            if(target.heat>=100)
            {
                if(target==hero)
                {
                    var label=sourceGun>0?NameOf(sourceGun):T("CHAIN BLAST","连锁爆炸");
                    lastCause=(source==null?"":source.name+"   /   ")+label;
                }
                Pop(target,source,delay,impulse);
            }
            else
            {
                Flinch(target,source,heat,impulse);
                if(impulse.sqrMagnitude>.001f)target.Shove(PushDirection(target,source,impulse),heat);
            }
        }
        void Pop(Actor a,Actor by,float delay=0,Vector3 impulse=default)
        {
            if(!a.alive)return;
            a.alive=false; a.heat=100;left--;
            DropCores(a);
            KnockoutImpact(a,by);
            if(practice)resetTargets=clock+2.2f;
            a.body.enabled=false; a.model.Root.gameObject.SetActive(false);
            if(by!=null)
            {
                by.eliminations++;by.cheer=1;
                if(by==hero)
                {
                    combo=clock-priorKO<1.6f?combo+1:1;
                    biggest=Mathf.Max(biggest,combo);priorKO=clock;
                    var koName=a.name;
                    Tell(combo>1?"CHAIN    x"+combo:koName+"   /   OVERHEATED",combo>1?"连锁淘汰   ×"+combo:koName+"  过热淘汰");
                }
            }
            KnockOut(a,by,delay,impulse);
        }
        // Only the visible burst, at the current physics position, transfers
        // heat. Anyone who has escaped behind a wall during the fuse is safe.
        void BurstHeat(Vector3 center,Actor by)
        {
            foreach(var other in team)
            {
                if(!other.alive)continue;
                Vector3 target=other.Pos+Vector3.up;
                float d=Vector3.Distance(target,center);
                if(d>=6 || Physics.Linecast(center,target,Arena))continue;
                float old=other.heat;
                Heat(other,other==by?null:by,28*(1-d/6),.075f,target-center);
                if(by==hero && other!=hero && other.heat>old)
                    HitTag(other,other.heat-old,1,!other.alive);
            }
            BlastCover(center,6,by);
        }
        void Tell(string en,string cn){note=Zh?cn:en;announceUntil=clock+1.7f;}
    }
}
