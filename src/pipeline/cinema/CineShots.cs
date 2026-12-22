using UnityEngine;
using System.Collections;
using System.IO;
namespace HeatRoyale {
 public sealed partial class Showdown {
 static float CinE(float a,float b,float t)=>Mathf.SmoothStep(0,1,(t-a)/(b-a));
 void CinePose(Vector3 eye,Vector3 goal,float fov,float bank=0) {
    world.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(goal-eye)*Quaternion.Euler(0,0,bank));world.fieldOfView=fov;
 }
 IEnumerator Cinematic(){
    yield return new WaitForSecondsRealtime(.15f);
    string dest=System.Environment.GetEnvironmentVariable("SHOTDIR");
    string clips=System.Environment.GetEnvironmentVariable("CLIPS")??"charge,arc";
    bool preview=System.Environment.GetEnvironmentVariable("PREVIEW")=="1";
    Directory.CreateDirectory(dest);Time.captureFramerate=30;
    var stage=new WaitForEndOfFrame();
    if(!captureStage){captureStage=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32){antiAliasing=4};captureStage.Create();world.targetTexture=hands.targetTexture=captureStage;world.aspect=hands.aspect=16/9f;}
    Light LightRig(Vector3 dir,Color color,float bright){
       Light l=new GameObject("ShotLight").AddComponent<Light>();l.type=LightType.Directional;l.transform.rotation=Quaternion.LookRotation(dir);l.color=color;l.intensity=bright;l.renderMode=LightRenderMode.ForcePixel;return l;
    }
    var edge=LightRig(new Vector3(-1,-.1f,.65f),new Color(1,.46f,.17f),1.5f);
    var fill=LightRig(new Vector3(.75f,-.4f,-.6f),new Color(.77f,.91f,1f),.5f);
    foreach(string clip in clips.Split(',')){
       bool shoulder=clip=="rush"||clip=="assault"||clip=="tracer";
       int gun=shoulder?1:clip=="dragon"||clip=="breach"?85:clip=="frost"?86:clip=="thunder"?87:0;
       bool combat=gun>0;
       bool tower=clip=="towers"||clip=="deity";
       bool flight=clip=="fireball"||clip=="comet";
       bool solar=clip=="sunway"||clip=="eclipse";
       bool trio=clip=="charge"||clip=="bank",solo=clip=="track"||clip=="arc"||clip=="swivel",road=trio||solo;
       bool portrait=clip=="ken"||clip=="bran"||clip=="summer";
       bool people=road||portrait;
       bool rainScene=clip=="rain"||clip=="lantern"||clip=="quay"||clip=="puddle";
       int count=combat?(shoulder?61:80):flight?126:tower?108:solar?115:trio?111:solo?90:portrait?60:rainScene?96:124;
       edge.enabled=fill.enabled=people;Title();ChooseCast(clip=="ken"?Roster.Ken:clip=="bran"?Roster.Bran:Roster.Summer,false);fps=false;mapChoice13=(people||clip=="rain"||clip=="lantern"||clip=="quay")?1:0;
       bool bridge=clip=="charge"||clip=="arc"||clip=="track";
       Vector3 dir=bridge?Vector3.forward:Vector3.left;
       Vector3 across=bridge?Vector3.right:Vector3.forward;
       if(people){
         edge.transform.rotation=Quaternion.LookRotation(dir-across*.42f-Vector3.up*.06f);
         fill.transform.rotation=Quaternion.LookRotation(-dir+across*.68f-Vector3.up*.38f);
         LaunchRound();Land();StopArrival();streetActive=opening=false;lens.entry=0;fx.StopFestival();HideWorkshop();drops.Hide();LightMelaka13(76);
         foreach(var item in items)item.root.gameObject.SetActive(false);
         foreach(var a in team)if(a!=hero){a.body.enabled=false;a.model.Root.gameObject.SetActive(false);}
         Vector3 start=bridge?new Vector3(0,0,solo?-12.35f:-17.2f):new Vector3(road?22:2.8f,0,-7.6f);
         for(int i=0;i<(trio?3:1);i++){
           var a=team[i];a.Spawn(start-dir*(i==0?0:i==1?.58f:.94f)+across*(i==0?0:i==1?-1.32f:1.32f));a.pitch=0;a.yaw=bridge?0:-90;
           ArmSlot(a,1,i==1?1:clip=="ken"?8:clip=="bran"?5:1,road?3:5,true);a.Select(1);
           a.Animate(0,Frame);
         }
         Physics.SyncTransforms();
       }
       if(rainScene){
         LaunchRound();StopIntro18();Land();StopArrival();streetActive=opening=false;
         lens.aerial=lens.entry=lens.focus=lens.rain=0;fx.StopFestival();fx.Clear();HideWorkshop();drops.Hide();
         foreach(var item in items)item.root.gameObject.SetActive(false);
         foreach(var c in crates)c.root.gameObject.SetActive(false);
         foreach(var a in team){a.body.enabled=false;a.model.Root.gameObject.SetActive(false);}
         clock=30f;
         Physics.SyncTransforms();
       }
       studioPose=true;hands.enabled=false;
       if(combat){
           Obtain10(gun,gun>84?6:5,false);
           WaitSteps(66);
           hero.model.Root.gameObject.SetActive(true);RefreshView();
           for(int j=1;j<=3;j++){
             var a=team[j];
             a.heat=j==1?(gun==85?88:gun==1?83:72):j==2?66:57;
             MoveTo(a,hero.Pos+new Vector3(j==1?0:(j==2?-1:1)*(gun==85?1.29f:1.86f),0,j==1?7.85f:8.65f));
             ArmSlot(a,1,j==1?5:j==2?1:8,j==1?5:3,true);a.Select(1);
             var vec=(hero.Eye-a.Eye).normalized;
             a.yaw=Mathf.Atan2(vec.x,vec.z)*Mathf.Rad2Deg;
             a.pitch=-3;
             a.Animate(clock,Frame);
           }
           yaw=-5.51f;pitch=-4.4f; WaitSteps(22);
       }
       if(flight)for(int f=0;f<158;f++)StepFilm21(f);
       for(int n=people?-12:(rainScene?-3:0);n<count;n++){
         float t=Mathf.Clamp01(n/(float)(count-1));
         float E(float a,float b)=>CinE(a,b,t);
         for(int k=0;k<(flight||gun==85?1:2);k++){
           int f=2*n+k;
           if(tower)StepFilm21(f);
           if(combat){
              if((gun==85?n==16:f==34)&&gun>84)requestSkill12=true;
              for(int j=1;j<=3;j++){
                 var a=team[j];if(!a.alive||f<j*7||f>127)continue;
                 var aim=hero.Eye-a.Eye+new Vector3(j==2?-.47f:.71f*Mathf.Sin(.08f*f),-.14f+.21f*Mathf.Cos(f*.19f+j),0);
                 Fire(a,aim.normalized);
              }
              yaw=shoulder?-5.3f-1.4f*t:-5.53f;
              pitch=shoulder?-5.86f-1.45f*t:-4.14f;
              Tick(Frame,shoulder&&t<.68f?Vector3.forward*.51f:Vector3.zero,shoulder&&f>9&&f<104,false);
           }
           if(flight)StepFilm21(158+n);
           if(solar)StepFilm20(f);
           if(people){
             clock+=Frame;TickFalls(Frame);fx.Tick(Frame);TickTags(Frame);
             for(int i=0;i<(trio?3:1);i++){
                var a=team[i];
                a.yaw=(bridge?0:-90)+(road?0:17*(1-E(.1f,.5f)));
                a.pitch=road?0:-5+7*E(.05f,.51f);
                a.Walk(road?dir*(i==1?.985f:1f):Vector3.zero,false,Frame);
                a.Animate(clock,Frame);
                if((t>.6f&&t<.71f||t>.8f&&t<.91f)) Fire(a,dir);
             }
           }
         }
         if(rainScene){
         LaunchRound();StopIntro18();Land();StopArrival();streetActive=opening=false;
         lens.aerial=lens.entry=lens.focus=lens.rain=0;fx.StopFestival();fx.Clear();HideWorkshop();drops.Hide();
         foreach(var item in items)item.root.gameObject.SetActive(false);
         foreach(var c in crates)c.root.gameObject.SetActive(false);
         foreach(var a in team){a.body.enabled=false;a.model.Root.gameObject.SetActive(false);}
         clock=30f;
         Physics.SyncTransforms();
       }
       studioPose=true;hands.enabled=false;
         if(trio){
           float dive=E(-.12f,.52f),rise=E(.59f,1.18f);
           Vector3 eye=hero.Pos+dir*(5.86f-1.82f*t)+across*(bridge?2.32f-2.86f*E(.04f,.77f):-.94f+1.36f*t)+Vector3.up*(.175f+3.74f*(1-dive)+.61f*rise);
           CinePose(eye,hero.Pos-dir*.24f+Vector3.up*(.94f+.14f*dive),30+5.4f*t,5-7.7f*E(0,.88f));
         }
         if(solo){
           float a=Mathf.Deg2Rad*(139-111*E(.12f,1.11f)),d=4.32f-2.32f*E(.39f,1.08f);
           Vector3 eye=hero.Pos+d*(across*Mathf.Sin(a)+dir*Mathf.Cos(a))+Vector3.up*(1.5f-.78f*Mathf.Sin(3.14f*t));
           if(clip=="track") eye+=Vector3.up*(1.02f*E(.14f,.43f)*(1-E(.65f,.97f)));
           CinePose(eye,hero.Pos+dir*.18f+Vector3.up*(1.14f+.34f*E(.4f,.99f)),31-5*E(.6f,1),-5+8*E(.2f,.95f));
         }
         if(portrait){
           float a=Mathf.Deg2Rad*(clip=="ken"?-62+42*t:clip=="bran"?14+46*t:44-54*t);
           float d=clip=="ken"?2.5f-.47f*t:clip=="bran"?1.82f+.75f*t:2.3f-.63f*t;
           Vector3 eye=hero.Pos+d*(across*Mathf.Sin(a)+dir*Mathf.Cos(a))+Vector3.up*(clip=="ken"?1.75f-.36f*t:clip=="bran"?1.02f+.16f*t:1.43f-.12f*t);
           CinePose(eye,hero.Pos+dir*(clip=="bran"?.26f:.13f)+Vector3.up*(1.48f+.11f*t),18+3.5f*(clip=="bran"?1:0),clip=="ken"?4-5*t:clip=="bran"?-5.8f+4*t:-3+7*t);
         }
         if(combat){
            Vector3 h=hero.Pos,a=new Vector3(0,0,-11);
            float p=E(.11f,.98f),u=E(.04f,.66f);
            Vector3 eye=h+new Vector3(.63f+.37f*p,1.51f-.41f*p,-1.5f+5.6f*p),goal=a+new Vector3(-.24f,1.22f,7.92f);
            float fov=39+3*t;
            if(clip=="assault"){eye=h+new Vector3(-.68f-.59f*p,1.4f-.54f*p,-1.81f+3.43f*p);goal=a+new Vector3(.51f,1.04f,7.8f);fov=37-5*t;}
            if(clip=="tracer"){eye=h+new Vector3(.54f+1.77f*p,1.35f-.84f*p,-1.75f+6.4f*p);goal=a+new Vector3(-1.35f,.92f,8.3f);fov=34+14*t;}
            if(clip=="dragon"){eye=a+new Vector3(3.31f-2.35f*p,.89f+3.36f*E(.26f,.88f),-1.4f+7.18f*u);goal=a+new Vector3(-.36f,1.69f,1+7.12f*u);fov=52-10*p;}
            if(clip=="breach"){eye=a+new Vector3(-1.84f+3.35f*p,.68f+.74f*t,11.09f+.68f*t);goal=a+new Vector3(.2f,1.36f,6.4f);fov=57+5*t;}
            if(gun==86||gun==87){
               float r=t*(gun==86?1.86f:1.6f)-.68f;
               eye=a+new Vector3(Mathf.Sin(r)*5.5f,(gun==86?4.95f:1.1f)+(gun==86?-4.44f:4.62f)*p,7.58f-Mathf.Cos(r)*5.5f);
               goal=a+new Vector3(0,gun==86?.68f:1.93f,7.8f);fov=gun==86?56:51;
            }
            CinePose(eye,goal,fov,-7.4f+14.8f*p);
            if(gun==85)ClearPanorama20();
         }
         if(tower){
            bool alt=clip=="deity";
            float k=E(-.35f,1.18f);
            Vector3 eye=alt?new Vector3(-18+44*k,9+35*k,-10+55*k):new Vector3(-16+46*k,17+29*k,6+42*k);
            Vector3 center=new Vector3(18.93f,109.36f,108.66f);
            if(oracleAge21>=0)center=Ascendant21;
            Vector3 goal=center+new Vector3(-15+15*E(.05f,.59f),-36+29*E(-.05f,.62f),0);
            CinePose(eye,goal,alt?53-13*k:48-10*k,-8+12*E(.05f,.98f));
         }
         if(flight){
            bool alt=clip=="comet";
            float u=Mathf.Clamp01((oracleAge21-ThrowAt21)/(LandAt21-ThrowAt21));
            float h=E(.05f,.69f),q=E(.57f,.9f);
            Vector3 site=strikes21[0].site;
            if(oracleAge21<ThrowAt21){PoseDeity21(oracleAge21);oracleOrb21=apparition21.Tip;}
            Vector3 orb=oracleAge21>=LandAt21?site:oracleOrb21;
            Vector3 v=alt?new Vector3(-15+12*h,11+8*h,30-13*h):new Vector3(36-22*h,4+13*h,-19+24*h);
            Vector3 eye=orb+Vector3.Lerp(v,alt?new Vector3(-6.2f,3.92f,-8.1f):new Vector3(3.8f,3.28f,-9.31f),q);
            eye+=new Vector3(2.7f*E(.81f,1.12f),1.27f*E(.78f,1.19f),-1.54f*E(.81f,1.14f));
            Vector3 goal=orb+new Vector3(-1.05f*(1-h),-3.4f*(1-q)+1.22f*E(.68f,.91f),0);
            CinePose(eye,goal,alt?48+11*t:42+17*t,(alt?1:-1)*(10-19*h+8*q));
         }
         if(solar){
            float u=E(.02f,.75f),v=E(.12f,.83f);bool alt=clip=="eclipse";
            Vector3 eye=alt?new Vector3(4.12f-8.6f*t,1.7f+10.3f*u,-16.9f+23.1f*t):new Vector3(-3.54f+6.1f*t,.62f+11.9f*u,-14.6f+20.6f*t);
            Quaternion angle=Quaternion.Euler(-5-36*E(.025f,.52f),17-22*v,alt?6-10*t:-8+11*t);
            world.transform.SetPositionAndRotation(eye,angle);world.fieldOfView=61-20*E(.19f,1.19f);
         }
         if(rainScene){
            float u=E(0f,1f),lift=E(.28f,.98f);
            Vector3 eye,goal;float fov=50f,bank=0f;
            if(clip=="rain"||clip=="lantern"){
               // Low glide across wet Jonker Walk puddles reflecting glowing red lanterns, then crane up to the rain-swept archway.
               eye=new Vector3(.65f-.95f*u,.28f+1.58f*lift,-27.2f+6.8f*u);
               goal=new Vector3(.05f-.15f*u,.06f+3.45f*lift,-15.5f+4.5f*u);
               fov=46f+6f*lift;bank=-1.6f+2.4f*u;
            }else if(clip=="quay"){
               // Low tracking along wet Melaka quayside stones & puddles, sweeping across the glistening river & red lantern bridge.
               eye=new Vector3(-10.2f-5.6f*u,.36f+1.38f*lift,-7.85f+1.45f*u);
               goal=new Vector3(-15.8f+6.4f*lift,.08f+2.55f*lift,-2.6f+6.2f*lift);
               fov=52f+4f*lift;bank=1.4f-2.0f*u;
            }else{
               // KL main street in monsoon: start cleanly past street cover, skim mirror-like wet tile puddles reflecting KOPI 88 & lanterns, then crane up to reveal Twin Towers.
               float rise=E(.24f,.98f);
               eye=new Vector3(-1.35f+1.55f*u,.24f+1.95f*rise,-13.4f+3.9f*u);
               goal=new Vector3(.25f-.25f*u,-.22f+6.8f*rise,-2.8f+18.5f*rise);
               fov=49f+6f*rise;bank=-1.1f+1.6f*u;
            }
            clock+=1f/30f;
            weather.At(clock,eye,false,3,clock);
            lens.rain=weather.rain;
            if(clip=="puddle")ShowHorizon(1);
            else{LightMelaka13(clip=="lantern"?148f:clip=="rain"?102f:58f);TickRiver13(1f/30f);}
            fx.Tick(1f/30f);
            CinePose(eye,goal,fov,bank);
         }
         if(rainScene&&n<0){yield return stage;continue;}
         if(n<0||preview&&n%4!=0&&n!=count-1)continue;
         yield return stage;
         var tex=TakeFrame();File.WriteAllBytes(Path.Combine(dest,"cine"+clip+"-"+n.ToString("D4")+".jpg"),tex.EncodeToJPG(96));Destroy(tex);
       }
       Debug.Log("CINE cine"+clip+" done");studioPose=false;
    }
    Application.Quit(0);
 }
 }}
