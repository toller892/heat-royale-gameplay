using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Reproducible desktop cut captured at 30 fps, two simulation steps per frame.
        // The last three shots use a free camera and compress the weather timeline.
        void RiverReel13(int n)
        {
            if(n<90){
                if(n==0){Zh=true;mapChoice13=1;Challenge.Select(1);}
                LobbyIdle(Frame);return;
            }
            if(n==90)LaunchRound();
            if(flying){AdvanceFlight(Frame*(FlightSeconds/5.6f));return;}
            if(n<648){
                pitch=Mathf.Lerp(3.3f,-1,ReelEase(0,1.2f,clock));
                Tick(Frame,Vector3.forward,false,false);return;
            }
            if(n<882){
                if(n==648){
                    while(clock<8.67f)Tick(Frame,Vector3.zero,false,false);
                    MoveTo(hero,RV(10,0,-5.97f));yaw=0;pitch=-5;RefreshView();CameraPose(0);
                }
                int t=n-648;
                yaw=-5*ReelEase(0,65,t)+12*ReelEase(82,195,t);
                pitch=15-27*ReelEase(0,88,t)+15*ReelEase(150,218,t);
                Tick(Frame,t>=56&&hero.Pos.z< -1.38f?Vector3.forward:Vector3.zero,false,false);
                if(t==149)Expect(nearMyth!=null&&ClaimMythic(nearMyth,hero),"recorded ferry pickup");
                return;
            }
            studioPose=true;hero.model.Root.gameObject.SetActive(false);
            Vector3 p,aim;
            float light,wet;
            if(n<1104){
                float f=(n-882)/222f;
                p=RV(-23+10*f,8.4f-3.8f*f,-5.5f);aim=RV(-2,4,11+4*f);
                light=39+110*ReelEase(0,1,f);wet=0;
            }else if(n<1260){
                float f=(n-1104)/156f;
                p=RV(-1.4f+2.8f*f,2.14f+.65f*f,-30+10*f);aim=RV(0,4.4f,-8);
                light=150;wet=0;
            }else{
                float f=(n-1260)/180f;
                p=RV(3-4*f,3.9f+2*f,-6+4*f);aim=RV(-2,5.4f,22);
                light=190;wet=1;
            }
            clock+=Frame;
            weather.At(clock,p,false,wet>0?3:0,clock);
            LightMelaka13(light);TickRiver13(Frame);fx.Tick(Frame);
            lens.rain=.5f*wet;
            world.fieldOfView=61;
            world.transform.SetPositionAndRotation(p,Quaternion.LookRotation(aim-p));
            foreach(var item in items)item.Update(clock);
            for(int i=1;i<team.Count;i++)team[i].model.Root.gameObject.SetActive(false);
        }
    }
}
