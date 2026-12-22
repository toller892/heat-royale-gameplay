using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        const int stageLayer=13;
        readonly HeroModel[] podiumFighters=new HeroModel[CastCount];
        Camera portraitStage;
        Transform podiumRoot;
        HeroModel performer;
        RenderTexture stageImage;
        float streetTime,lobbyTime=9,showTime,leadIn;
        bool streetActive,onStage,previewSequence;
        int previewPart,finishRank;
        static float Sweep(float a,float b,float t)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
        static float OutCubic(float t){float u=1-Mathf.Clamp01(t);return 1-u*u*u;}

        void InitPodium()
        {
            // A second, entirely visual rig. Never move a fighter, weapon,
            // collider or ragdoll for the benefit of the end camera.
            world.cullingMask &= ~(1<<stageLayer);
            podiumRoot=Art.Group(transform,"Curtain call",new Vector3(0,68,0));
            portraitStage=Art.Group(transform,"Spotlight").gameObject.AddComponent<Camera>();
            portraitStage.enabled=false;
            portraitStage.allowHDR=false;portraitStage.cullingMask=1<<stageLayer;
            portraitStage.clearFlags=CameraClearFlags.SolidColor;
            portraitStage.backgroundColor=Color.clear;portraitStage.depth=world.depth-5;
            portraitStage.orthographic=true;portraitStage.orthographicSize=1.25f;
            portraitStage.nearClipPlane=.1f;portraitStage.farClipPlane=8;
            portraitStage.transform.rotation=Quaternion.Euler(1,0,0);
        }
        void DisposePodium()
        {
            if(portraitStage){portraitStage.enabled=false;portraitStage.targetTexture=null;}
            if(stageImage){stageImage.Release();Destroy(stageImage);}
        }
        void ResetFestival()
        {
            StopFlight();lobbyTime=9;ReleaseSurf();
            StopArrival();streetActive=false;streetTime=0;
            fx.StopFestival();
            if(performer!=null)performer.Root.gameObject.SetActive(false);
            performer=null;
            portraitStage.enabled=false;
            lens.showcase=onStage=previewSequence=false;
            lens.entry=showTime=leadIn=0;
            previewPart=finishRank=0;
        }
        void Welcome()
        {
            if(!surfPaint)surfPaint=new Material(Resources.Load<Shader>("LobbySurf"));
            lobbyTime=0;MenuPose(Frame);
            fx.PlayFestival(7);
        }
        void StartStreet()
        {
            streetTime=0;streetActive=true;
            BeginArrival();StepArrival(0);
            fx.PlayFestival(0);
            lens.entry=1;
        }
        void StepStreet(float dt)
        {
            streetTime+=dt;
            StepArrival(streetTime);
            lens.entry=(1-Sweep(.05f,.76f,streetTime))*(1-zoom);
            if(streetTime>=1.8f){streetActive=false;StopArrival();}
        }
        void StartEnd()
        {
            StopArrival();streetActive=false;lens.entry=0;
            resultAge=showTime=0;
            onStage=lens.showcase=false;
            if(performer!=null)performer.Root.gameObject.SetActive(false);
            portraitStage.enabled=false;
            // Give the final burst space. The result is fixed at the instant
            // the runner goes out, not altered by later chain reactions.
            leadIn=previewSequence?.08f:!hero.alive?1.05f:won?.44f:.52f;
            finishRank=won?1:!hero.alive?Mathf.Clamp(left+1,2,16):1;
            if(hero.alive&&!won)
                foreach(var runner in team)if(runner.alive && runner.heat<hero.heat)finishRank++;
            if(previewSequence)finishRank=won?1:6;
        }
        void Reveal()
        {
            if(!stageImage)
            {
                int size=Mathf.Clamp(Mathf.CeilToInt(Screen.height/128f)*128,896,1536);
                stageImage=new RenderTexture(size,size,24,RenderTextureFormat.ARGB32)
                    {name="Live performer",antiAliasing=4,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp};
                stageImage.Create();
                portraitStage.targetTexture=stageImage;
                portraitStage.aspect=1;
                lens.performer=stageImage;
            }
            performer=podiumFighters[castIndex];
            if(performer==null)
            {
                performer=podiumFighters[castIndex]=new HeroModel(podiumRoot,castIndex,false);
                Art.Layer(performer.Root,stageLayer);
            }
            performer.Root.gameObject.SetActive(true);
            portraitStage.enabled=onStage=lens.showcase=true;
            lens.victory=won;
            fx.PlayFestival(won?1:2);
        }
        void StepEnd(float dt)
        {
            resultAge+=dt;
            TickFalls(dt);fx.Tick(dt);TickTags(dt);
            if(resultAge<leadIn)return;
            if(!onStage)Reveal();
            showTime=lens.stageTime=resultAge-leadIn;
            float entrance=1-OutCubic(showTime/.59f);
            float punch=Mathf.Sin(Mathf.PI*Sweep(.21f,.54f,showTime));
            podiumRoot.rotation=Quaternion.Euler(0,180+(won?11:19)+entrance*(won?-67:44)
                +(won?4:2)*Mathf.Sin(showTime*1.7f),0);
            portraitStage.orthographicSize=(won?1.315f:1.18f)+entrance*.42f-punch*.061f;
            portraitStage.transform.position=podiumRoot.position+new Vector3(0,
                portraitStage.orthographicSize*.778f+.073f,-4);
            performer.Podium(won,showTime,dt);
        }

        // Demonstrate all three presentations using the same render and audio
        // paths. Training layout keeps the real match rotation and loot intact.
        void OpenPreview()
        {
            Begin(training:true,showcase:true);
            previewSequence=true;
            Release();opening=false;
        }
        void PlayPreview(float dt)
        {
            if(previewPart==0)
            {
                Tick(dt,clock>.32f && clock<1.72f?Vector3.forward:Vector3.zero,false,false);
                if(clock>=2.38f)NextPreview();
            }
            else
            {
                StepEnd(dt);
                if(showTime>=3.72f)NextPreview();
            }
        }
        void NextPreview()
        {
            StopFlight();
            if(++previewPart>2){Title();return;}
            phase=Phase.Over;won=previewPart==1;
            fx.Quiet();ClearSight();RefreshView();
            lens.focus=0;
            StartEnd();
        }
    }
}
