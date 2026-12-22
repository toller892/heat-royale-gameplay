using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Networking is opt-in. The ordinary title and single-player paths
        // don't create sockets or advertise the computer's login name.
        const string NicknameKey23="LanNickname23";
        const string NickField23="HR23-nickname",IpField23="HR23-host";
        string draftName23,ipDraft23="",field23="",hint23="";
        int peerPage23;
        float hintUntil23;
        bool priorRoom23,resetFocus23;
        GUIStyle edit23;

        bool LanEntry23(float x,float y)
        {
            var button=new Rect(x,y,216,39);
            bool hover=Over22(button,T("LAN multiplayer   ·   J","局域网联机   ·   J"));
            Melt22(x,y,216,39,10,8,false,true,hover);
            Mark22(3,x+26,y+20,29,gold);
            EmberText22(x+44,y,126,39,T("LAN PARTY","局域网联机"),Zh?18:21,snow);
            Tile(x+175,y+7,30,25,Op(gold,.18f),7);
            Text(x+175,y+6,30,25,"J",17,gold,true);
            var stats=new Rect(x+225,y+1,220,37);
            Tile(stats.x,stats.y,stats.width,stats.height,Op(claret22,.74f),10);
            Over22(stats,T("Players   /   Weapons   /   Match length","对战人数   /   武器数量   /   对局时长"));
            for(int j=0;j<3;j++)
            {
                float u=stats.x+j*68;
                if(j!=0)Tile(u,y+11,1,17,Op(pale,.35f));
                Mark22(3+j,u+19,y+19,21,toffee22);
                Text(u+34,y,48,38,j==0?"16":j==1?"92":"5:00",17,snow,true,TextAnchor.MiddleLeft);
            }
            return GUI.Button(button,GUIContent.none,GUIStyle.none);
        }
        void OpenRoom23()
        {
            if(lan23!=null)return;
            if(actingReel)ToggleActing();
            ResetDestination221();spinning=false;inspect=inspectTarget=inspectSpeed=0;
            field23=hint23="";peerPage23=0;priorRoom23=false;resetFocus23=true;lanNotice23="";
            draftName23=PlayerPrefs.GetString(NicknameKey23,"");
            if(string.IsNullOrWhiteSpace(draftName23))
                draftName23=castNames[castIndex]+"-"+System.Guid.NewGuid().ToString("N").Substring(0,4).ToUpperInvariant();
            ConnectMenu23(draftName23,castIndex);
            if(lan23!=null)draftName23=lan23.Name;
        }
        void CommitName23()
        {
            if(lan23==null)return;
            if(!string.IsNullOrWhiteSpace(draftName23)&&draftName23!=lan23.Name)
            {
                lan23.SetName(draftName23.Trim());
                if(!checking){PlayerPrefs.SetString(NicknameKey23,lan23.Name);PlayerPrefs.Save();}
            }
            draftName23=lan23.Name;
        }
        void BlurRoomField23()
        {
            if(field23==NickField23)CommitName23();
            field23="";
            resetFocus23=true;
        }
        void BackRoom23()
        {
            BlurRoomField23();
            if(lan23.Invitation!=null){lan23.Respond(false);return;}
            if(lan23.InRoom||lan23.Connecting){lan23.Leave();peerPage23=0;hint23="";return;}
            CloseRoom23();
        }
        bool Ready23=>lan23.Get(lan23.Slot)?.Ready??false;
        void MainRoomAction23()
        {
            if(lan23.Connecting||lan23.Invitation!=null)return;
            CommitName23();lan23.ClearError();lanNotice23=hint23="";
            if(!lan23.InRoom)lan23.Host(mapChoice13,Challenge.Level);
            else if(lan23.IsHost){if(lan23.CanStart)lan23.StartMatch();}
            else lan23.SetReady(!Ready23);
        }
        void JoinAddress23()
        {
            CommitName23();lanNotice23=hint23="";lan23.ClearError();
            lan23.Join(ipDraft23.Trim());
        }
        bool TryCast23(int slot,bool direct=false)
        {
            if(slot==lan23.Cast)return true;
            if(lan23.InRoom)foreach(var p in lan23.Members)
            {
                if(p.Slot==lan23.Slot||p.Cast!=slot)continue;
                if(direct)Flash23(castNames[slot]+T(" is already taken. Use A / D to choose another fighter."," 已被选用，可按 A / D 切换角色。"));
                return false;
            }
            hint23="";
            lan23.SetCast(slot);
            fx.Sound(0,hero.Eye,false);
            return true;
        }
        void ChangeLanCast23(int step)
        {
            int next=lan23.Cast;
            for(int k=0;k<CastCount;k++)
            {
                next=(next+CastCount+step)%CastCount;
                if(TryCast23(next))return;
            }
        }
        void ChangeMap23(int map,int level)
        {
            if(lan23.InRoom)
            {
                if(!lan23.IsHost)return;
                lan23.Configure(map,level);
            }
            mapChoice13=map;
            Challenge.Select(level);
            fx.Sound(0,hero.Eye,false);
        }
        void UpdateRoom23()
        {
            if(lan23==null||inBattle23)return;
            RadioTick(Time.unscaledDeltaTime);
            LobbyIdle(Mathf.Min(.05f,Time.unscaledDeltaTime));
            if(priorRoom23!=lan23.InRoom)
            {
                peerPage23=0;priorRoom23=lan23.InRoom;field23=hint23="";
                resetFocus23=true;draftName23=lan23.Name;
            }
            if(castIndex!=lan23.Cast&&lan23.Cast>=0&&lan23.Cast<CastCount)ChooseCast(lan23.Cast,false);
            if(checking)return; // The standalone LAN harness drives its own room inputs.
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                if(field23!=""){BlurRoomField23();return;}
                BackRoom23();return;
            }
            bool enter=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.KeypadEnter);
            if(lan23.Invitation!=null||lan23.Connecting)return;
            if(field23!="")
            {
                if(enter&&string.IsNullOrEmpty(Input.compositionString))
                {
                    bool join=field23==IpField23;
                    BlurRoomField23();
                    if(join&&!lan23.InRoom)JoinAddress23();
                }
                return;
            }
            // Respect name and address entry above, including IME composition.
            if(!string.IsNullOrEmpty(Input.compositionString))return;
            if(Input.GetKeyDown(KeyCode.S)){TryCast23(Roster.Summer,true);return;}
            if(Input.GetKeyDown(KeyCode.B)){TryCast23(Roster.Bran,true);return;}
            if(Input.GetKeyDown(KeyCode.K)){TryCast23(Roster.Ken,true);return;}
            if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))ChangeLanCast23(-1);
            if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))ChangeLanCast23(1);
            if(!lan23.InRoom||lan23.IsHost)
            {
                if(Input.GetKeyDown(KeyCode.Tab))ChangeMap23((mapChoice13+1)%5,Challenge.Level);
                if(Input.GetKeyDown(KeyCode.Z))ChangeMap23(mapChoice13,(Challenge.Level+1)%3);
            }
            if(enter)MainRoomAction23();
        }
        string LanError23(string code)
        {
            switch(code)
            {
                case "BAD_IP":return T("Enter the host's IPv4 address, e.g. 192.168.1.8.","请填写房主的 IPv4 地址，例如 192.168.1.8。");
                case "NO_HOST":return T("No room found. Check the address and ask the host to create a room.","未找到房间，请核对地址并确认房主已建房。");
                case "PORT_BUSY":return T("Room port in use. Close any other host on this computer.","房间端口已占用，请关闭这台电脑上的其他房间。");
                case "ROOM_FULL":return T("Room full. Up to four players can join.","房间已满，最多支持 4 名真人。");
                case "PLAYING":return T("That match is already in progress.","对局已开始，请等下一局。");
                case "DISCONNECTED":return T("Connection lost. Check your network or ask the host to reopen the room.","连接已断开。请检查网络或让房主重新开房。");
                case "TIMEOUT":return T("No reply. Check the host address and that your network allows local connections.","连接超时。请检查房主地址，并确认网络允许设备互相访问。");
                case "VERSION":return T("Different game versions. Use V23.6.1.","版本不匹配，请使用 V23.6.1。");
                case "EXPIRED":return T("Invitation or room expired. Ask for a new invite.","邀请或房间已失效，请让房主重新邀请。");
                case "NOT_READY":return T("At least two players must be present and everyone must be ready.","至少需要两名玩家，且所有人都要准备好。");
                case "DISCOVERY":return T("Discovery unavailable. Connect with the host's local IP instead.","自动搜索不可用，可以尝试输入房主的局域网 IP 加入。");
                case "NO_LAN":return T("No LAN connection. Check Wi-Fi or Ethernet and local network permission.","未找到局域网。请检查 Wi-Fi 或网线及本地网络权限。");
                case "DECLINED":return T("Invitation declined.","对方已拒绝邀请。");
                case "SLOW":return T("Connection too slow. Check the network and rejoin.","连接过慢，请检查网络后重新加入。");
                default:return code;
            }
        }
    }
}
