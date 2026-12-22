using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void DrawMatch23()
        {
            float x=W*.5f,y=H*.5f;
            string count=T(lan23.Count+" PLAYERS",lan23.Count+" 真人")+"   +   "+(16-lan23.Count)+" AI";
            if(waitingForHost23){
                float top=paused23?y-190:y-25;
                Tile(x-212,top,424,50,Op(deck23,.97f),13);
                Text(x-208,top,416,50,T("Resyncing with host    /    ESC menu","正在重新同步    /    Esc 打开菜单"),18,gold,true);
                if(!paused23)return;
            }
            if(finished23||paused23){
                Tile(0,0,W,H,Op(ink,.55f));
                float h=finished23?236+lan23.Count*42:252;
                y-=h*.5f;
                Tile(x-256,y,512,h,Op(deck23,.98f),21);
                Tile(x-232,y+12,464,4,gold,2);
                Text(x-225,y+23,450,30,"HEAT ROYALE    /    LAN    •    "+count,16,aqua,true);
                if(finished23){
                    Text(x-236,y+52,472,58,winner23==self23?T("VICTORY","胜利"):T("MATCH OVER","对局结束"),36,gold,true);
                    Text(x-232,y+110,464,30,winner23<0?T("DRAW","平局"):T("WINNER     ","优胜者     ")+ByWire23(winner23).name,20,snow,true);
                    float v=y+149;
                    foreach(var p in lan23.Members){
                        var a=ByWire23(p.Slot);
                        Tile(x-230,v,460,38,p.Slot==self23?sea23:ink,9);
                        Face23(x-224,v+3,32,p.Cast);
                        Name23(x-182,v,194,38,p.Name,17,snow);
                        Text(x+20,v,110,38,a.eliminations+" KO",17,gold,true);
                        Text(x+127,v,94,38,a.alive?a.heat.ToString("0.0")+"°":T("OUT","已淘汰"),16,a.alive?aqua:pale);
                        v+=42;
                    }
                    if(lan23.IsHost){
                        if(Key23(x-206,v+13,412,48,T("RETURN TO ROOM    /    ENTER","全员回到房间    /    ENTER"),true))LeaveMatch23();
                    }else{
                        Text(x-234,v+13,282,48,T("Waiting for host to return","等待房主带回房间"),16,aqua);
                        if(Key23(x+54,v+13,169,48,T("LEAVE    ESC","离开    ESC")))LeaveMatch23();
                    }
                }else{
                    Text(x-236,y+55,472,58,T("MATCH IN PROGRESS","对局仍在进行"),31,gold,true);
                    Text(x-232,y+112,464,31,lan23.IsHost?T("Returning ends this round for everyone.","回房将结束所有人的本局比赛"):T("An AI takes your seat if you leave.","退出后 AI 会接管你的角色"),16,snow);
                    Text(x-236,y+216,472,25,"The Summoning   ·   Scott Buckley   /   CC BY 4.0",14,pale);
                    if(Key23(x-231,y+164,214,55,lan23.IsHost?T("END ROUND    B","全员回房   B"):T("LEAVE    B","离开房间   B")))LeaveMatch23();
                    else if(Key23(x-4,y+164,235,55,T("RESUME    ESC","继续游戏    ESC"),true))PauseLAN23(false);
                }
                return;
            }
            if(!loaded23||countdown23!=0){
                Tile(x-200,y-79,400,158,Op(deck23,.95f),20);
                Text(x-193,y-70,386,39,"LAN    /    "+count,19,aqua,true);
                Text(x-199,y-32,398,74,countdown23<0?T("SYNCING PLAYERS","等待玩家同步"):Mathf.CeilToInt(countdown23).ToString(),countdown23<0?24:58,gold,true);
                Text(x-180,y+40,360,30,DestinationName221(mapChoice13,true),16,snow,true);
            }else if(!hero.alive&&follow23>=0){
                Tile(x-196,H-118,392,92,Op(deck23,.96f),15);
                Text(x-188,H-114,376,44,T("WATCHING    ","正在观战    ")+ByWire23(follow23).name,23,gold,true);
                Text(x-188,H-69,376,30,T("SPACE    SWITCH     /     ESC    MENU","空格  切换观战     /     ESC  菜单"),15,aqua);
            }
            if(Input.GetKey(KeyCode.Tab)||paused23||finished23)return;
            Tile(x+98,32,185,31,Op(ink,.9f),10);
            Text(x+98,32,185,31,"LAN   /   "+count,14,aqua,true);
        }
    }
}
