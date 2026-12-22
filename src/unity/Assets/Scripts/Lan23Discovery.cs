using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace HeatRoyale
{
    internal sealed partial class Lan23
    {
        // Advertise a game nickname only while explicitly in the LAN browser or
        // hosting a room. Invitations go to the sender's ephemeral port; this
        // keeps them directed even if two local players share a discovery port.
        const double Fresh=4.5,InviteTime=12;
        enum Notice:byte { Idle=1,Room,Withdraw,Invite,Decline }
        Socket receiver,sender;
        readonly byte[] datagram=new byte[192];
        readonly List<IPEndPoint> targets=new List<IPEndPoint>();
        readonly List<Tuple<uint,uint>> subnets=new List<Tuple<uint,uint>>();
        double advertiseAt,expires;

        static uint Number(IPAddress addr)
        {
            byte[] b=addr.GetAddressBytes();
            return (uint)(b[0]<<24|b[1]<<16|b[2]<<8|b[3]);
        }
        static bool Private(uint ip)=>ip>>24==10||ip>>20==0xac1||ip>>16==0xc0a8||
            ip>>16==0xa9fe||ip>>22==0x191; // includes link-local and shared address space
        bool Local(IPAddress addr)
        {
            uint ip=Number(addr);
            if(ip>>24==127||Private(ip))return true;
            if(ip>>24==0||ip>>24>=224)return false;
            foreach(var network in subnets)if((ip&network.Item1)==network.Item2)return true;
            return false;
        }
        void FindNetworks()
        {
            int best=-1;
            try
            {
                foreach(var nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    var type=nic.NetworkInterfaceType;
                    if(type!=NetworkInterfaceType.Ethernet&&type!=NetworkInterfaceType.Wireless80211&&
                        type!=NetworkInterfaceType.GigabitEthernet&&!nic.Name.StartsWith("en",StringComparison.Ordinal))continue;
                    if(nic.OperationalStatus!=OperationalStatus.Up&&nic.OperationalStatus!=OperationalStatus.Unknown)continue;
                    foreach(var u in nic.GetIPProperties().UnicastAddresses)
                    {
                        var addr=u.Address;
                        if(addr.AddressFamily!=AddressFamily.InterNetwork||IPAddress.IsLoopback(addr))continue;
                        uint ip=Number(addr);
                        int score=(Private(ip)?2:0)+(type==NetworkInterfaceType.Wireless80211?2:0)
                            +(nic.Name=="en0"?1:0)-(ip>>16==0xa9fe?5:0);
                        if(score>best){LocalIP=addr.ToString();best=score;}
                        var mask=u.IPv4Mask;
                        if(mask==null||targets.Count>=6)continue;
                        uint bits=Number(mask);
                        if(bits<0xff000000||bits>=0xfffffffe)continue;
                        subnets.Add(Tuple.Create(bits,ip&bits));
                        uint b=ip|~bits;
                        var broadcast=new IPAddress(new[]{(byte)(b>>24),(byte)(b>>16),(byte)(b>>8),(byte)b});
                        var endpoint=new IPEndPoint(broadcast,DefaultPort);
                        if(!targets.Contains(endpoint))targets.Add(endpoint);
                    }
                }
            }
            catch(Exception e) when(e is NotImplementedException||e is NotSupportedException||
                e is NetworkInformationException||e is SocketException||e is ArgumentException){}
            if(targets.Count==0)targets.Add(new IPEndPoint(IPAddress.Broadcast,DefaultPort));
        }
        static Socket Udp()=>new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp){Blocking=false};
        void OpenDiscovery()
        {
            try
            {
                receiver=Udp();
                receiver.ExclusiveAddressUse=false;
                receiver.SetSocketOption(SocketOptionLevel.Socket,SocketOptionName.ReuseAddress,true);
                receiver.Bind(new IPEndPoint(IPAddress.Any,DefaultPort));
                sender=Udp();sender.EnableBroadcast=true;sender.Ttl=1;
                sender.Bind(new IPEndPoint(IPAddress.Any,0));
            }
            catch(Exception e) when(e is SocketException||e is NotSupportedException||e is NotImplementedException)
            {
                CloseDiscovery();Error="DISCOVERY";
            }
        }
        void CloseDiscovery()
        {
            sender?.Dispose();sender=null;
            receiver?.Dispose();receiver=null;
            Nearby.Clear();Invitation=null;
        }

        bool Announce(Notice type,Peer direct=null)
        {
            if(!Discovery)return false;
            byte[] data;
            using(var stream=new MemoryStream())
            {
                using(var w=new BinaryWriter(stream))
                {
                    w.Write(Magic);w.Write(Version);w.Write((byte)type);
                    w.Write(id);w.Write(direct?.Id??0);w.Write(type==Notice.Decline?direct.Room:room);
                    w.Write((ushort)Port);w.Write((byte)Cast);w.Write((byte)Count);
                    w.Write((byte)Map);w.Write((byte)Difficulty);
                    WriteName(w,Name);
                }
                data=stream.ToArray();
            }
            int ok=0;
            for(int i=0;i<(direct==null?targets.Count:1);i++)
            {
                var to=direct==null?targets[i]:direct.DiscoveryEndpoint;
                if(to==null)continue;
                try{if(sender.SendTo(data,to)==data.Length)ok++;}
                catch(SocketException){}
            }
            return ok>0;
        }
        void AnnounceGone(){if(Discovery)Announce(Notice.Withdraw);}
        public bool Invite(Peer player)
        {
            if(!IsHost||InMatch||!Discovery||player==null||player.Hosting||player.Invited||
                !Nearby.Contains(player)||Now-player.Seen>Fresh)return false;
            if(Count>=4)return Fail("ROOM_FULL");
            if(!Announce(Notice.Invite,player))return Fail("DISCOVERY");
            player.InvitedUntil=Now+InviteTime;
            ClearError();return true;
        }
        public bool Respond(bool accept)
        {
            var source=Invitation;Invitation=null;
            if(source==null||InRoom||Connecting||Now>expires)return Fail("EXPIRED");
            if(!accept)return Announce(Notice.Decline,source);
            return Join(source);
        }
        void Scan()
        {
            double now=Now;
            if(Invitation!=null&&now>=expires)Invitation=null;
            for(int i=Nearby.Count-1;i>=0;i--)if(now-Nearby[i].Seen>Fresh)Nearby.RemoveAt(i);
            if(!InMatch&&!Connecting&&(!InRoom||IsHost)&&now>=advertiseAt)
            {
                bool sent=Announce(IsHost?Notice.Room:Notice.Idle);
                if(!sent&&Error=="")Error="DISCOVERY";
                if(sent&&Error=="DISCOVERY")ClearError();
                advertiseAt=now+1;
            }
            ReceiveDiscovery(receiver,false);
            ReceiveDiscovery(sender,true);
        }
        void ReceiveDiscovery(Socket socket,bool direct)
        {
            for(int i=0;i<24;i++)
            {
                try
                {
                    if(!socket.Poll(0,SelectMode.SelectRead))break;
                    EndPoint from=new IPEndPoint(IPAddress.Any,0);
                    int length=socket.ReceiveFrom(datagram,ref from);
                    if(InMatch||Connecting||(InRoom&&!IsHost)||length<26||length>64)continue;
                    var source=(IPEndPoint)from;
                    if(!Local(source.Address))continue;
                    using(var reader=new BinaryReader(new MemoryStream(datagram,0,length,false)))
                        ReadNotice(reader,source,direct);
                }
                catch(SocketException){break;}
                catch(IOException){}
                catch(InvalidDataException){}
            }
        }
        void ReadNotice(BinaryReader r,IPEndPoint source,bool direct)
        {
            if(r.ReadUInt32()!=Magic||r.ReadByte()!=Version)return;
            var type=(Notice)r.ReadByte();
            int instance=r.ReadInt32(),target=r.ReadInt32(),session=r.ReadInt32();
            if(instance==id||instance==0||target!=(direct?id:0))return;
            if(direct!=(type==Notice.Invite||type==Notice.Decline))return;
            int port=r.ReadUInt16(),cast=r.ReadByte(),count=r.ReadByte(),map=r.ReadByte(),difficulty=r.ReadByte();
            if(port==0||cast>=Roster.Count||map>4||difficulty>2||count>4)return;
            string name=ReadName(r);
            if(r.BaseStream.Position!=r.BaseStream.Length)return;
            Peer peer=Nearby.Find(p=>p.Id==instance);
            if(type==Notice.Withdraw)
            {
                if(peer!=null)Nearby.Remove(peer);
                if(Invitation?.Id==instance)Invitation=null;
                return;
            }
            if(type==Notice.Decline)
            {
                if(IsHost&&room==session&&peer!=null&&peer.Invited)
                {
                    peer.InvitedUntil=0;Error="DECLINED";
                }
                return;
            }
            if(type!=Notice.Room&&type!=Notice.Idle&&type!=Notice.Invite)return;
            if(type!=Notice.Idle&&(session==0||count==0))return;
            if(Members.Exists(p=>p.Id==instance))return;
            if(type==Notice.Invite)
            {
                if(InRoom||Invitation!=null||count>=4)return;
                peer=Invitation=new Peer();
                expires=Now+InviteTime;
            }
            else if(peer==null)
            {
                if(Nearby.Count>=64)return;
                peer=new Peer();Nearby.Add(peer);
            }
            peer.Seen=Now;peer.Id=instance;peer.Name=name;peer.Cast=cast;
            peer.DiscoveryEndpoint=source;peer.Address=source.Address+":"+port;
            peer.Room=session;peer.Hosting=type!=Notice.Idle;
            peer.Map=map;peer.Difficulty=difficulty;peer.Count=count;
        }
    }
}
