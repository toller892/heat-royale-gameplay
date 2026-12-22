using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void Notice23(float x,float y)
        {
            bool alert=!string.IsNullOrEmpty(lanNotice23)||!string.IsNullOrEmpty(lan23.Error);
            string note=!string.IsNullOrEmpty(lanNotice23)?lanNotice23:
                alert?LanError23(lan23.Error):
                Time.unscaledTime<hintUntil23&&hint23!=""?hint23:
                lan23.InRoom?
                    T("Each player uses a different fighter. Duplicates switch to the next available fighter.",
                        "同一角色只能由一位玩家使用，重复时会自动顺延，可按 A / D 切换。"):
                    T("Use the same Wi-Fi or wired network. Other players can see your nickname on this screen.",
                        "请连接同一 Wi-Fi 或有线局域网。此页面会向附近玩家显示你的昵称。");
            Tile(x,y+11,10,10,alert?ember23:aqua,5);
            Name23(x+22,y,940,33,note,16,alert?ember23:pale);
            if(alert&&Key23(x+949,y,77,31,T("GOT IT","知道了"),false,true,14))
            {lan23.ClearError();lanNotice23=hint23="";}
        }
        void RoomRoster23(float x,float y,bool host)
        {
            Tile(x,y,519,480,deck23,15);
            Left23(x+21,y+9,248,36,T("ROOM","房间成员")+"    "+lan23.Count+" / 4",21,snow,true);
            Text(x+318,y+10,180,36,T("16 IN MATCH","对局共 16 人"),16,pale,true,TextAnchor.MiddleRight);
            for(int slot=0;slot<4;slot++)
            {
                float v=y+53+slot*54;
                var player=lan23.Get(slot);
                bool mine=slot==lan23.Slot;
                Tile(x+20,v,479,48,mine?sea23:Op(ink,.63f),9);
                if(player==null)
                {
                    Text(x+28,v,38,48,"0"+(slot+1),19,Op(pale,.52f),true);
                    Left23(x+77,v,363,48,T("Open slot","空位"),16,Op(pale,.68f));
                    continue;
                }
                Face23(x+26,v+5,38,player.Cast);
                Name23(x+76,v,189,48,player.Name,17,snow);
                if(mine)Text(x+267,v,53,48,T("YOU","我"),15,aqua,true);
                Text(x+322,v,82,48,castNames[player.Cast],16,pale,true);
                var badge=slot==0?gold:player.Ready?aqua:pale;
                Tile(x+411,v+10,80,28,Op(badge,.14f),7);
                Text(x+411,v+10,80,28,slot==0?T("HOST","房主"):
                    player.Ready?T("READY","已准备"):T("WAITING","未准备"),15,badge,true);
            }
            Tile(x+20,y+278,479,1,Op(pale,.21f));
            if(host&&lan23.Count<4)
            {
                NearbyList23(x,y+282,false);
                return;
            }
            Mark22(3,x+259,y+333,49,gold);
            Text(x+12,y+364,495,37,host?T("ROOM FULL","房间已满"):
                Ready23?T("WAITING FOR HOST","等待房主开始对局"):T("READY UP TO PLAY","选择角色后请准备"),21,snow,true);
            string next=host?T("Start once all players are ready.","所有玩家准备后即可开局。"):
                T("The host chooses the map and difficulty.","本局的地图和难度由房主选择。");
            Text(x+12,y+401,495,36,next,16,pale);
        }
        void RoomSearch23(float x,float y)
        {
            Tile(x,y,519,480,deck23,15);
            NearbyList23(x,y,true);
            Tile(x+20,y+357,479,1,Op(pale,.21f));
            Left23(x+21,y+365,477,35,T("JOIN BY IP","通过 IP 地址加入"),17,pale,true);
            Field23(AddressBox23(x,y),IpField23,ref ipDraft23,21,T("Host IP, e.g. 192.168.1.8","房主 IP，例如 192.168.1.8"));
            if(Key23(x+361,y+408,137,47,T("JOIN","直接加入"),false,ipDraft23.Trim().Length!=0,18))JoinAddress23();
        }
        void NearbyList23(float x,float y,bool rooms)
        {
            int count=0,perPage=rooms?4:2;
            foreach(var p in lan23.Nearby)if(p.Hosting==rooms)count++;
            int pages=Max(1,(count+perPage-1)/perPage);
            peerPage23=Clamp(peerPage23,0,pages-1);
            string title=rooms?T("NEARBY ROOMS","附近的房间"):T("INVITE PLAYERS","邀请附近玩家");
            Left23(x+21,y+8,286,38,title+(count>0?"    "+count:""),21,snow,true);
            if(pages>1)
            {
                if(PageArrow(x+364,y+14,-1))peerPage23=(peerPage23+pages-1)%pages;
                Text(x+399,y+12,65,30,(peerPage23+1)+" / "+pages,15,pale,true);
                if(PageArrow(x+465,y+14,1))peerPage23=(peerPage23+1)%pages;
            }
            else if(lan23.Discovery)
            {
                Tile(x+397,y+22,10,10,Op(aqua,.72f+.27f*Sin(Time.unscaledTime*5)),5);
                Left23(x+417,y+10,85,34,T("SCANNING","搜索中"),15,aqua,true);
            }
            if(count==0)
            {
                if(rooms)
                {
                    Radar23(x+259,y+132,lan23.Discovery);
                    Text(x+12,y+204,495,40,lan23.Discovery?T("LOOKING FOR ROOMS","正在搜索局域网房间"):
                        T("USE THE HOST IP","请尝试通过 IP 加入"),22,snow,true);
                    Text(x+8,y+250,503,31,lan23.Discovery?
                        T("Stay here to receive invites, or create your own room.","保持在此页面即可接收邀请，也可在左侧创建房间。"):
                        T("Automatic discovery unavailable.","当前网络无法自动搜索房间。"),16,pale);
                    Text(x+8,y+281,503,31,T("Use the host's IP below if you cannot find their room.","找不到房间？可以在下方输入房主 IP。"),16,pale);
                }
                else
                {
                    Text(x+9,y+77,501,36,lan23.Discovery?T("No players waiting nearby","附近暂无等待邀请的玩家"):
                        T("Automatic discovery unavailable","当前网络无法自动搜索玩家"),18,snow);
                    Text(x+9,y+113,501,34,T("Ask friends to press J in the lobby or use your IP.","让好友在大厅按 J 等待邀请，或输入你的 IP 加入。"),16,pale);
                }
                return;
            }
            int row=-peerPage23*perPage;
            foreach(var p in lan23.Nearby)
            {
                if(p.Hosting!=rooms||row++<0)continue;
                float v=y+53+(row-1)*(rooms?74:66);
                Tile(x+20,v,479,59,Op(ink,.65f),10);
                Face23(x+28,v+7,45,p.Cast);
                Name23(x+84,v+2,216,29,p.Name,17,snow);
                string detail=rooms?DestinationName221(p.Map,true)+"   /   "+ModeName(p.Difficulty)+"   /   "+p.Address:p.Address;
                Name23(x+84,v+29,294,26,detail,14,pale);
                if(rooms)Text(x+309,v+1,64,30,p.Count+" / 4",16,aqua,true);
                string action=rooms?(p.Count<4?T("JOIN","加入"):T("FULL","已满")):
                    (p.Invited?T("SENT","已邀请"):T("INVITE","邀请"));
                if(Key23(x+385,v+9,104,41,action,false,rooms?p.Count<4:!p.Invited,17))
                {
                    CommitName23();lanNotice23=hint23="";lan23.ClearError();
                    if(rooms)lan23.Join(p);
                    else if(lan23.Invite(p))Flash23(T("Invitation sent","已发送邀请"));
                    return;
                }
                if(row>=perPage)break;
            }
        }
        void Radar23(float x,float y,bool scan)
        {
            if(Event.current.type!=EventType.Repaint)return;
            for(int i=3;i>=1;i--)
            {
                float r=18*i;
                Tile(x-r,y-r,r*2,r*2,Op(aqua,.13f+i*.045f),r);
                Tile(x-r+2,y-r+2,r*2-4,r*2-4,deck23,r-2);
            }
            if(scan)
            {
                var before=GUI.matrix;
                Around(x,y,Time.unscaledTime*92);
                Tile(x,y-1,54,2,aqua,1);
                Tile(x+40,y-4,8,8,gold,4);
                GUI.matrix=before;
            }
            Tile(x-5,y-5,10,10,aqua,5);
        }
        void RoomPrompt23(Lan23.Peer invitation)
        {
            float x=(W-468)*.5f,y=(H-294)*.5f;
            Tile(0,0,W,H,Op(ink,.83f));
            Tile(x-2,y-2,472,298,Op(gold,.8f),18);
            Tile(x,y,468,294,deck23,17);
            if(invitation==null)
            {
                Radar23(x+234,y+85,true);
                Text(x,y+151,468,44,T("JOINING ROOM","正在加入房间"),24,snow,true);
                if(Key23(x+124,y+214,220,49,T("CANCEL   ESC","取消   ESC"),false,true,18))BackRoom23();
                return;
            }
            Text(x,y+15,468,46,T("ROOM INVITATION","房间邀请"),25,gold,true);
            Face23(x+52,y+81,85,invitation.Cast);
            Name23(x+158,y+75,278,37,invitation.Name,21,snow);
            Left23(x+158,y+111,279,32,DestinationName221(invitation.Map,true)+"     /     "+ModeName(invitation.Difficulty),17,aqua,true);
            Left23(x+158,y+141,279,30,invitation.Address,16,pale);
            Tile(x+25,y+189,418,1,Op(pale,.22f));
            if(Key23(x+27,y+213,180,51,T("DECLINE    ESC","拒绝    ESC"),false,true,17))BackRoom23();
            else if(Key23(x+223,y+213,218,51,T("ACCEPT","接受邀请"),true,true,20))
            {CommitName23();lanNotice23=hint23="";lan23.ClearError();lan23.Respond(true);}
        }
    }
}
