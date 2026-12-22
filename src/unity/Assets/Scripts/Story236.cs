using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Eleven Seconds of Rain. Each exposure is an individual painted cel.
        // The timebase is shared by three audio stems, subtitles and lighting.
        const float StoryLength236=114f;
        static readonly (float at,string cel)[] Boards236={
            (0f,"Midnight"),
            (5.26f,"Clock"),
            (9.72f,"Eclipse"),
            (12.46f,"Sun"),
            (15.78f,"Drop"),
            (20.3f,"Release"),
            (20.74f,"Ripple"),
            (22.82f,"Sleeping"),
            (27.56f,"Dry"),
            (31.34f,"Vessel"),
            (34.1f,"Question"),
            (41.24f,"Tap"),
            (46.04f,"Promise"),
            (50.74f,"Construction"),
            (54.73f,"Dormant"),
            (57.78f,"Engine"),
            (63f,"Vessel"),
            (66.85f,"Broadcast"),
            (71.98f,"Prize"),
            (75.16f,"StartingLine"),
            (78.08f,"Stride"),
            (79.02f,"Drive"),
            (80.08f,"Fight"),
            (83.88f,"Alarm"),
            (87.02f,"Locked"),
            (89.52f,"Drive"),
            (92.52f,"Home"),
            (95.72f,"Question"),
            (98.15f,"Breathe"),
            (101.08f,"Resolve"),
            (104.44f,"Awake"),
            (107.65f,"Oath"),
            (108.9f,"Title"),
            (StoryLength236,null)
        };
        static readonly (float at,float end,string en,string zh)[] Lines236={
            (1.64f,5.12f,"Three years ago, the heat woke me up one night.","三年前的一个晚上，我被热醒了。"),
            (5.17f,8.66f,"I checked the clock. It was only midnight.","看了眼钟，才半夜十二点。"),
            (10.40f,14.77f,"Outside my window, a second sun was rising.","可窗户外头，又升起了一个太阳。"),
            (16.05f,19.86f,"I remember the last time it rained in our town.","我记得，那是镇上最后一场雨。"),
            (20.10f,22.52f,"It lasted just eleven seconds.","只下了十一秒。"),
            (23.06f,27.20f,"It stopped before I could wake my little sister.","我都没来得及叫醒妹妹，雨就停了。"),
            (28.69f,33.31f,"After that, the rain dried up before it hit the ground.","从那以后，雨还没落地就被蒸干了。"),
            (34.12f,36.42f,"Last night, my sister asked me,","昨晚妹妹问我，"),
            (37.04f,40.67f,"“Sis, what does rain sound like?”","“姐姐，下雨是什么声音啊？”"),
            (41.24f,43.06f,"I said,","我就跟她说，"),
            (43.29f,44.23f,"“Listen.”","“听。”"),
            (45.96f,48.77f,"Truth is, I’ve almost forgotten, too.","其实，我也快忘了。"),
            (51.55f,56.47f,"It took all four districts three years to build a cloud machine.","我们四个区花了三年，才造出一台造云机。"),
            (57.50f,61.83f,"A month’s worth of power brings rain to just one district.","攒一个月的电，只够给一个区下雨。"),
            (63.74f,66.52f,"So who gets the rain?","可这场雨，给谁呢？"),
            (67.76f,71.48f,"The council made the rain a prize in a contest.","议会把这场雨当成了比赛的奖品。"),
            (72.10f,73.89f,"I signed up.","我报了名。"),
            (75.37f,78.86f,"Sixteen of us. Four from each district.","我们十六个人，每个区四个。"),
            (79.29f,82.81f,"Every hit drives your temperature up.","每挨一枪，体温就往上升。"),
            (83.59f,87.03f,"At 100°C, your suit locks up.","到了一百度，战衣就锁死了，"),
            (87.15f,88.98f,"And you’re out.","也就出局了。"),
            (89.48f,94.18f,"Whoever fights to the end brings rain home.","谁能战到最后，雨就下在谁的家乡。"),
            (95.44f,98.39f,"For three years, every time she asked,","这三年，她每回问我，"),
            (98.46f,100.72f,"I’d say, “Just a little longer.”","我都说“再等等”。"),
            (101.49f,104.34f,"This morning, on my way out, I told her,","今早出门，我跟她说，"),
            (104.44f,107.38f,"“Next time it rains, I’ll wake you up.”","“这回下雨，姐叫你。”"),
        };
        AudioSource sound236;
        Texture2D[] storyCels236;
        Material storyPaint236;
        double storyCue236;
        int board236;
        string exposure236;
        void PrepareStory236()
        {
            InitTravelBuses18();
            if(!sound236)sound236=Bus18("Rain • story effects");
            sound236.clip=Resources.Load<AudioClip>("StorySound236");
            storyPaint236=new Material(Resources.Load<Shader>("Midnight236"));
            storyCels236=Resources.LoadAll<Texture2D>("Rain236");
            guide18.clip=Resources.Load<AudioClip>("StoryVoice236");
            score18.clip=Resources.Load<AudioClip>("StoryScore236");
            foreach(var item in Boards236)
                if(item.cel!=null&&!StoryCel236(item.cel))Debug.LogError("Missing story image "+item.cel);
        }
        Texture2D StoryCel236(string name){
            foreach(var cel in storyCels236)if(cel.name==name)return cel;
            return null;
        }
        void StartStory236()
        {
            lens.startup=storyPaint236;
            guide18.volume=score18.volume=1;
            guide18.mute=!narration18;score18.mute=!lobbyMusic;
            board236=-1;exposure236=null;
            storyCue236=AudioSettings.dspTime+.06;
            if(guide18.clip)guide18.PlayScheduled(storyCue236);
            if(score18.clip)score18.PlayScheduled(storyCue236);
            if(sound236.clip)sound236.PlayScheduled(storyCue236);
            TickStory236(0);
        }
        void TickStory236(float dt)
        {
            // Use unscaled time even when no audio device is available. Recover
            // the soundtrack position after a dropped frame without replaying cels.
            slateTime+=dt;
            if(!checking&&(guide18.isPlaying||score18.isPlaying)){
                double audioAge=AudioSettings.dspTime-storyCue236;
                if(audioAge>0&&audioAge>slateTime-.12)slateTime=(float)audioAge;
            }
            while(board236<Boards236.Length-2&&slateTime>=Boards236[board236+1].at){
                board236++;
                exposure236=Boards236[board236].cel;
                storyPaint236.SetTexture("_Panel",StoryCel236(exposure236));
            }
            float hold=Mathf.InverseLerp(Boards236[board236].at,Boards236[board236+1].at,slateTime);
            storyPaint236.SetVector("_Exposure",new Vector4(slateTime,board236,hold,0));
        }
        void StopStory236()
        {
            if(storyCels236==null)return;
            if(sound236){
                sound236.Stop();
                var sound=sound236.clip;sound236.clip=null;
                if(sound)Resources.UnloadAsset(sound);
            }
            if(guide18&&score18){
                StopIntro18();
                var voice=guide18.clip;var music=score18.clip;
                guide18.clip=score18.clip=null;
                if(voice)Resources.UnloadAsset(voice);
                if(music)Resources.UnloadAsset(music);
            }
            if(storyPaint236)Destroy(storyPaint236);
            foreach(var cel in storyCels236)if(cel)Resources.UnloadAsset(cel);
            storyCels236=null;storyPaint236=null;
        }
        void DrawStory236()
        {
            float t=slateTime;
            float span=Mathf.Min(W,H*2.05f),cx=W*.5f,cy=H*.5f;
            float left=cx-span*.5f,right=cx+span*.5f,bottom=cy+span/4.12f;
            var saved=GUI.color;
            if(t<5.15f){
                GUI.color=Op(Color.white,Sweep(.2f,.55f,t)*(1-Sweep(4.55f,5.15f,t)));
                Text(left+54,bottom-119,440,45,"KUALA LUMPUR    /    2094",24,snow,true,TextAnchor.MiddleLeft);
                Text(left+54,bottom-79,440,28,"00 : 00    MYT",17,aqua,false,TextAnchor.MiddleLeft);
            }
            if(t>=34.1f&&t<37f){
                GUI.color=Op(Color.white,Sweep(34.1f,34.47f,t)*(1-Sweep(36.51f,36.99f,t)));
                Text(left+54,bottom-118,420,44,"SEMPORNA    /    2097",23,snow,true,TextAnchor.MiddleLeft);
            }
            if(t>=108.90f){
                float alpha=Sweep(108.90f,109.22f,t)*(1-Sweep(113.12f,113.87f,t));
                GUI.color=Op(Color.white,alpha);
                GUI.color=Op(Color.white,alpha*Sweep(109.3f,109.8f,t));
                Text(cx-450,cy+153,900,44,T("E L E V E N   S E C O N D S   O F   R A I N","十 一 秒 的 雨"),Zh?25:18,snow);
                Text(left+32,bottom-45,760,30,"The Fury   /   Scott Buckley    ·    CC BY 4.0    ·    www.scottbuckley.com.au",14,Op(snow,.85f),false,TextAnchor.MiddleLeft);
            }
            foreach(var line in Lines236){
                if(t<line.at||t>line.end)continue;
                float a=Sweep(line.at,line.at+.091f,t)*(1-Sweep(line.end-.11f,line.end,t));
                string words=T(line.en,line.zh);
                int size=Zh?28:24;
                float y=bottom-95;
                GUI.color=Op(Color.white,a);
                Text(cx-510,y+2,1020,54,words,size,Color.black);
                Text(cx-510,y,1020,54,words,size,Color.white);
                break;
            }
            GUI.color=Op(Color.white,.82f*(1-Sweep(113.2f,113.94f,t)));
            Text(right-220,bottom-47,189,34,T("SPACE    SKIP","空格  跳过"),17,snow,false,TextAnchor.MiddleRight);
            GUI.color=saved;
        }
    }
}
