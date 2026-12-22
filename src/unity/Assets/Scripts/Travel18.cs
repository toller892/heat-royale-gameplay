using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Two independent buses keep narration available with music off. Each
        // scene uses an authored stereo bed with space for the recorded lines.
        AudioSource guide18,score18;
        bool narration18=true;
        int Destination18=>shoal18?3:island16?2:melaka13?1:0;
        AudioSource Bus18(string name){
            var a=Art.Group(transform,name).gameObject.AddComponent<AudioSource>();
            a.playOnAwake=false;a.priority=5;a.loop=false;a.spatialBlend=0;a.dopplerLevel=0;
            return a;
        }
        void InitTravelBuses18(){
            if(!guide18){guide18=Bus18("Island radio • guide");score18=Bus18("Island radio • original score");
                if(!checking)narration18=PlayerPrefs.GetInt("HRGuide18",1)!=0;}
        }
        void PlayIntro18(){
            InitTravelBuses18();
            int map=Destination18;
            guide18.clip=Resources.Load<AudioClip>("Guide18_"+map);
            score18.clip=Resources.Load<AudioClip>("Score18_"+map);
            guide18.volume=.90f;score18.volume=1f;guide18.mute=!narration18;score18.mute=!lobbyMusic;
            if(!guide18.clip||!score18.clip){Debug.LogError("Missing opening track for map "+map);return;}
            double cue=AudioSettings.dspTime+.055;
            guide18.PlayScheduled(cue);score18.PlayScheduled(cue);
        }
        void PauseIntro18(bool pause){
            if(!flying||!guide18)return;
            if(pause){guide18.Pause();score18.Pause();}
            else{guide18.UnPause();score18.UnPause();}
        }
        void StopIntro18(){if(!guide18)return;guide18.Stop();score18.Stop();}
        void IntroKeys18(){
            if((!flying&&!(phase==Phase.Startup&&slate==Ident.Story))||!guide18)return;
            if(Input.GetKeyDown(KeyCode.O)){
                narration18=!narration18;
                if(!checking){PlayerPrefs.SetInt("HRGuide18",narration18?1:0);PlayerPrefs.Save();}
            }
            guide18.mute=!narration18;score18.mute=!lobbyMusic;
        }
        void GuideCaption18(){
            float now=flightAge;
            if(now<5.45f){
                float alpha=Sweep(.035f,.39f,now)*(1-Sweep(4.9f,5.45f,now));
                string settings="O   "+(narration18?T("VOICE ON","旁白开"):T("VOICE OFF","旁白关"))+"     N   "+(lobbyMusic?T("MUSIC ON","音乐开"):T("MUSIC OFF","音乐关"));
                var keep=GUI.color; GUI.color=Op(Color.white,alpha);
                Tile(W-402,H-81,222,34,Op(ink,.77f),8);Text(W-402,H-82,222,34,settings,15,snow,!Zh);GUI.color=keep;
            }
            if(!narration18)return;
            void Say(float a,float b,string en,string zh){
                if(now<a||now>b)return;
                var keep=GUI.color;
                GUI.color=Op(Color.white,Sweep(a,a+.18f,now)*(1-Sweep(b-.22f,b,now)));
                float width=Zh?500:624;
                var words=T(en,zh);
                Tile((W-width)/2,42,width,41,Op(ink,.74f),12);
                Text((W-width)/2,42,width,40,words,20,snow,false);GUI.color=keep;
            }
            switch(Destination18){
                case 0:Say(1,4.72f,"Kuala Lumpur. Those towers catch the first light.","吉隆坡。第一缕晨光落在双子塔上。");
                    Say(6.21f,9.68f,"Down in the market, the race is already on.","而在塔下的集市里，角逐早已开始。");break;
                case 1:Say(.98f,4.81f,"Malacca. Follow the river past the old red square.","马六甲。沿河而行，经过老城的红屋广场。");
                    Say(6.7f,10.34f,"See that boat? Your next weapon could be on board.","看见那艘船了吗？你的下一把武器也许就在船上。");break;
                case 2:Say(1,4.94f,"Langkawi. A ribbon of steel above the rainforest.","兰卡威。钢桥如带，悬在雨林之上。");
                    Say(7.33f,11.8f,"Take the bridge for a better view. Or slip through the mist below.","上桥看得更远，也可以借桥下的雾悄悄穿过。");break;
                case 3:Say(.95f,4.45f,"Semporna. Out here, the sea makes the rules.","仙本那。在这里，大海说了算。");
                    Say(6,9.66f,"See that strip of sand? That's your shortcut.","看见那条沙洲了吗？那是你的近路。");
                    Say(10.71f,13.16f,"Until the tide comes in.","直到涨潮为止。");break;
            }
        }
        void Seal18(float x,float y,float alpha){
            void Mark(float a,float b,float c,float d,Color col,float r=0)=>Tile(x+a,y+b,c,d,Op(col,alpha),r);
            Mark(-2,2,82,82,ink,41);Mark(0,0,78,78,gold,39);Mark(4,4,70,70,ink,35);
            Mark(22,12,34,34,gold,17);
            for(int j=0;j<3;j++)for(int i=0;i<47-j*6;i++){
                Mark(16+i+3*j,41+7*j+2.9f*Mathf.Sin(i*.28f+j),2.7f,3.2f,j==0?snow:aqua,1);
            }
        }
        void FlyShoal18(float t){
            // Begin offshore, bank across the exposed spit, then spiral
            // inland over the rooftops and settle into the player's aim.
            Sun18(0,flightAge-FlightSeconds);
            float follow=fps?Sweep(.87f,1,t):0;
            Vector3 p;
            if(t<.31f)p=Cruise(t,0,.31f,RV(6,72,-113),RV(112,-110,122),RV(31,33,-78),RV(-47,-86,99));
            else if(t<.54f)p=Cruise(t,.31f,.54f,RV(31,33,-78),RV(-47,-86,99),RV(-9,22,-43),RV(-212,-22,152));
            else if(t<.84f)p=Cruise(t,.54f,.84f,RV(-9,22,-43),RV(-212,-22,152),RV(-62,12,0),RV(-16,-30,15));
            else p=Cruise(t,.84f,1,RV(-62,12,0),RV(-16,-30,15),shoulderHome,Vector3.zero);
            p+=(hero.Eye-shoulderHome)*follow;
            var angles=FlightCurve(t,RV(31,-5,65),RV(-14,-34,0),RV(32,-23,65),RV(8,27,-8),
                RV(24,38,59),RV(-45,171,5),RV(12,90,63),RV(-46,2,23),RV(-pitch,yaw,67));
            world.transform.SetPositionAndRotation(p,Quaternion.Euler(angles.x,angles.y,-2.85f*Mathf.Sin(2*Mathf.PI*t)));
            world.fieldOfView=angles.z+5*follow;lens.aerial=1-Sweep(.79f,.997f,t);ShowHorizon(0);
        }
    }
}
