using UnityEngine;
namespace HeatRoyale
{
    // Only versus-player tuning changes. Avoid shortening the game by
    // having the entire field wipe itself out at an accelerated rate.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    static class Challenge
    {
        public static int Level{get;private set;}=1;
        public static void Select(int mode)=>Level=Mathf.Clamp(mode,0,2);
        public static float Scatter=>Level==0?1.38f:Level==2?.73f:1;
        public static float Delay=>Level==0?1.3f:Level==2?.78f:1;
        public static float Incoming=>Level==0?.72f:Level==2?1.33f:1;
        public static float Priority=>Level==0?1.37f:Level==2?.95f:1.13f;
        public static float Sight=>Level==0?15:Level==2?24:18;
        public static int MaxHunters(float at)=>Level==0?1:(at<64?Level:Level+1);
        public static float Grace=>Level==0?9:Level==2?1.5f:4;
    }
    public sealed partial class Showdown
    {
        const string ChallengeKey="Challenge09";
        void ReadChallenge()=>Challenge.Select(PlayerPrefs.GetInt(ChallengeKey,1));
        void ChooseChallenge(int n)
        {
            Challenge.Select(n);fx.Sound(0,hero.Eye,false);
            if(!checking){PlayerPrefs.SetInt(ChallengeKey,Challenge.Level);PlayerPrefs.Save();}
        }
        string ModeName(int n)=>n==0?T("EASY","简单"):n==1?T("NORMAL","普通"):T("HELL","地狱");
        Color ModeColor(int n)=>n==0?aqua:n==1?gold:Art.Tint("FF6151");
        void DifficultyButtons(float x,float y)
        {
            Tile(x,y,445,35,Op(claret22,.62f),9);
            Mark22(20,x+24,y+17,25,gold);
            Over22(new Rect(x,y,47,34),T("Difficulty   ·   Z","切换难度   ·   Z"));
            for(int i=0;i<3;i++){
                float u=x+48+132*i;
                var r=new Rect(u,y+2,130,31);
                bool chosen=i==Challenge.Level;
                var c=ModeColor(i);
                bool over=Over22(r,ModeName(i)+"   ·   "+ChallengeTip22(i));
                Melt22(u,y+2,130,31,7,10,chosen,chosen,over);
                for(int j=0;j<=i;j++)Mark22(0,u+65+(j-.5f*i)*24,y+17,25,chosen?claret22:i==0?snow:c);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none))ChooseChallenge(i);
            }
        }
        void ChallengeBadge(float x,float y)
        {
            Tile(x,y,65,32,Op(ink,.9f),10);
            Text(x,y,65,32,ModeName(Challenge.Level),14,ModeColor(Challenge.Level),true);
        }
        string ChallengeTip22(int n)
        {
            return n==0?T("Slower opponents   /   Reduced incoming heat","对手瞄准较慢   ·   受击升温降低 28%"):
                n==1?T("Standard duels   /   First drops at 6 s","标准交火节奏   ·   第 6 秒首投神话箱"):
                T("Faster pursuit   /   Incoming heat +33%","对手反应更快，集火更积极   ·   受击升温增加 33%");

        }
    }
}
