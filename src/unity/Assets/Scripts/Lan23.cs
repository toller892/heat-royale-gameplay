// V23, LAN rooms. All state, including callbacks, belongs to the game thread.
// Poll only while the LAN screen or a network match is active. No cloud service,
// account identifiers or machine names are involved.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace HeatRoyale
{
    internal sealed partial class Lan23 : IDisposable
    {
        public const int DefaultPort=47623, MaxData=128*1024;
        const uint Magic=0x33325248; // HR23 in little endian
        const byte Version=5; // V23.4 adds SUMMER (slot 20) to discovery, profiles and match deals.
        static double Now=>Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
        static int NewID()=>Guid.NewGuid().GetHashCode()|1;

        internal sealed class Peer
        {
            public string Name="",Address="";
            public int Slot=-1,Cast,Count,Map,Difficulty;
            public bool Ready,Hosting;
            public bool Invited=>Now<InvitedUntil;
            internal int Id,Room;
            internal double Seen,InvitedUntil;
            internal IPEndPoint DiscoveryEndpoint;
        }

        public readonly List<Peer> Members=new List<Peer>(4),Nearby=new List<Peer>();
        public Peer Invitation{get;private set;}
        public int Port{get;}
        public string LocalIP{get;private set;}="127.0.0.1";
        public string Name{get;private set;}
        public int Cast{get;private set;}
        public int Map{get;private set;}
        public int Difficulty{get;private set;}
        public int Slot{get;private set;}=-1;
        public int Count=>Members.Count;
        public bool InRoom=>Slot>=0;
        public bool IsHost=>Slot==0;
        public bool InMatch{get;private set;}
        public bool Connecting=>!InRoom&&server!=null;
        public bool Discovery=>receiver!=null&&sender!=null;
        public string Error{get;private set;}="";
        public void ClearError()=>Error="";
        public Peer Get(int slot)
        {
            foreach(var p in Members)if(p.Slot==slot)return p;
            return null;
        }
        public bool CanStart
        {
            get
            {
                if(!IsHost||Count<2||InMatch)return false;
                foreach(var peer in Members)if(!peer.Ready)return false;
                return true;
            }
        }

        public Action<int,byte[]> OnData;
        public Action<int> OnDrop;
        public Action OnStart;

        readonly int id=NewID();
        int room;
        bool disposed;
        Socket listener;
        Link server;
        readonly List<Link> channels=new List<Link>(8);
        enum Op:byte { Hello=1,Roster,Profile,Ready,Busy,Ping,Data }
        enum Refusal:byte { Full,Playing,WrongVersion,Expired }

        public Lan23(string name,int cast,int port=DefaultPort,bool discovery=true)
        {
            Port=port>0&&port<=65535?port:DefaultPort;
            Name=Clean(name);Cast=Index(cast,Roster.Count-1);
            FindNetworks();
            if(discovery)OpenDiscovery();
        }

        static int Index(int n,int max)=>n>=0&&n<=max?n:0;
        static string Clean(string s)
        {
            var name=new StringBuilder(12);
            if(s!=null)foreach(char c in s)
            {
                if(char.IsLetterOrDigit(c)||" _-.@".IndexOf(c)>=0)name.Append(c);
                if(name.Length==12)break;
            }
            string result=name.ToString().Trim();
            return result.Length>0?result:"Player";
        }
        static void WriteName(BinaryWriter w,string name)
        {
            byte[] bytes=Encoding.UTF8.GetBytes(name);
            w.Write((byte)bytes.Length);w.Write(bytes);
        }
        static string ReadName(BinaryReader r)
        {
            int length=r.ReadByte();
            if(length<1||length>36||r.BaseStream.Length-r.BaseStream.Position<length)
                throw new InvalidDataException();
            return Clean(Encoding.UTF8.GetString(r.ReadBytes(length)));
        }
        bool Fail(string error){Error=error;return false;}
        static Socket Tcp()=>new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp){Blocking=false};

        public bool Host(int map,int difficulty)
        {
            if(disposed||InRoom||Connecting)return false;
            try
            {
                listener=Tcp();
                listener.Bind(new IPEndPoint(IPAddress.Any,Port));
                listener.Listen(8);
            }
            catch(SocketException)
            {
                listener?.Dispose();listener=null;
                return Fail("PORT_BUSY");
            }
            room=NewID();Slot=0;Map=Index(map,4);Difficulty=Index(difficulty,2);
            Members.Add(new Peer{Id=id,Name=Name,Cast=Cast,Slot=0,Ready=true,Address=LocalIP+":"+Port});
            Invitation=null;ClearError();Publish();
            return true;
        }
        public bool Join(Peer peer)
        {
            if(peer==null||!peer.Hosting||Now-peer.Seen>13)return Fail("EXPIRED");
            return Connect(peer.Address,peer.Room);
        }
        public bool Join(string address)=>Connect(address,0);
        bool Connect(string address,int expected)
        {
            if(disposed||InRoom||Connecting)return false;
            string[] parts=(address??"").Trim().Split(':');
            int port=DefaultPort;
            if(parts.Length>2||!IPAddress.TryParse(parts[0],out var ip)||
                ip.AddressFamily!=AddressFamily.InterNetwork||parts[0]!=ip.ToString()||!Local(ip)||
                (parts.Length==2&&(!int.TryParse(parts[1],out port)||port<1||port>65535)))
                return Fail("BAD_IP");
            Socket socket=null;
            try
            {
                socket=Tcp();
                server=new Link(socket);
                server.Pending=socket.BeginConnect(new IPEndPoint(ip,port),null,null);
                server.ExpectedRoom=expected;
                Invitation=null;ClearError();
                return true;
            }
            catch(SocketException)
            {
                socket?.Dispose();server=null;return Fail("NO_HOST");
            }
        }
        public void SetName(string name)
        {
            if(InMatch||Connecting||disposed)return;
            string clean=Clean(name);
            if(clean==Name)return;
            Name=clean;UpdateProfile();
        }
        public void SetCast(int cast)
        {
            if(InMatch||Connecting||disposed||cast<0||cast>=Roster.Count||cast==Cast)return;
            Cast=cast;UpdateProfile();
        }
        void UpdateProfile()
        {
            if(!InRoom){advertiseAt=0;return;}
            if(IsHost)
            {
                var me=Get(0);
                me.Name=Name;Cast=me.Cast=FreeCast(Cast,0);
                Publish();
            }
            else server.Enqueue(Op.Profile,w=>{w.Write((byte)Cast);WriteName(w,Name);});
        }
        int FreeCast(int pick,int except)
        {
            for(int i=0;i<Roster.Count;i++)
            {
                bool used=false;
                foreach(var peer in Members)if(peer.Slot!=except&&peer.Cast==pick){used=true;break;}
                if(!used)break;
                pick=(pick+1)%Roster.Count;
            }
            return pick;
        }
        public void SetReady(bool ready)
        {
            if(!InRoom||IsHost||InMatch)return;
            server.Enqueue(Op.Ready,w=>w.Write(ready));
        }
        public void Configure(int map,int difficulty)
        {
            if(!IsHost||InMatch)return;
            map=Index(map,4);difficulty=Index(difficulty,2);
            if(Map==map&&Difficulty==difficulty)return;
            Map=map;Difficulty=difficulty;
            foreach(var p in Members)p.Ready=p.Slot==0;
            Publish();
        }
        public bool StartMatch()
        {
            if(!CanStart)return Fail("NOT_READY");
            ClearError();InMatch=true;
            AnnounceGone();Publish();
            OnStart?.Invoke();
            return true;
        }
        public void ReturnRoom()
        {
            if(!IsHost||!InMatch)return;
            InMatch=false;
            foreach(var p in Members)p.Ready=p.Slot==0;
            Publish();
        }
        public void Leave()
        {
            if(disposed)return;
            if(IsHost)AnnounceGone();
            listener?.Dispose();listener=null;
            server?.Close();server=null;
            foreach(var link in channels)link.Close();
            channels.Clear();Members.Clear();
            Invitation=null;
            Slot=-1;room=0;InMatch=false;
            advertiseAt=0;
            ClearError();
        }
        public void Dispose()
        {
            if(disposed)return;
            if(!InRoom)AnnounceGone();
            Leave();CloseDiscovery();
            disposed=true;
        }

        // A connection only accepts game payloads once a match roster was
        // received. TCP keeps the roster, bootstrap and subsequent frames ordered.
        public bool Send(int slot,byte[] data)
        {
            if(!InMatch||data==null||data.Length==0||data.Length>MaxData)return false;
            if(!IsHost)return (slot==-1||slot==0)&&server.Enqueue(Op.Data,data);
            bool sent=false;
            foreach(var link in channels)
                if(link.Seat>0&&(slot==-1||link.Seat==slot))sent|=link.Enqueue(Op.Data,data);
            return sent;
        }
        void Publish()
        {
            advertiseAt=0;
            var host=Get(0);
            host.Hosting=true;host.Count=Count;host.Room=room;host.Difficulty=Difficulty;host.Map=Map;
            foreach(var link in channels)if(link.Seat>0)
            {
                link.Enqueue(Op.Roster,w=>{
                    w.Write(Magic);w.Write(Version);w.Write(room);
                    w.Write((byte)link.Seat);w.Write((byte)Map);w.Write((byte)Difficulty);
                    w.Write(InMatch);w.Write((byte)Count);
                    foreach(var p in Members)
                    {
                        w.Write((byte)p.Slot);w.Write((byte)p.Cast);w.Write(p.Ready);WriteName(w,p.Name);
                    }
                });
            }
        }
        void ReceiveRoster(Link source,BinaryReader r)
        {
            if(r.ReadUInt32()!=Magic||r.ReadByte()!=Version){source.Failure="VERSION";return;}
            int session=r.ReadInt32(),seat=r.ReadByte(),map=r.ReadByte(),difficulty=r.ReadByte();
            bool playing=r.ReadBoolean();
            int count=r.ReadByte();
            if(seat<1||seat>3||map>4||difficulty>2||count<2||count>4||
                (source.ExpectedRoom!=0&&session!=source.ExpectedRoom)||
                (InRoom&&(session!=room||seat!=Slot)))throw new InvalidDataException();
            var next=new List<Peer>(count);
            int mask=0,casts=0;
            for(int i=0;i<count;i++)
            {
                int index=r.ReadByte(),cast=r.ReadByte();
                if(index>3||cast>=Roster.Count||(mask&(1<<index))!=0||(casts&(1<<cast))!=0)
                    throw new InvalidDataException();
                mask|=1<<index;casts|=1<<cast;
                next.Add(new Peer{Slot=index,Cast=cast,Ready=r.ReadBoolean(),Name=ReadName(r),
                    Hosting=index==0,Count=count,Map=map,Difficulty=difficulty,Room=session,
                    Address=index==0?source.Remote:""});
            }
            if((mask&1)==0||(mask&(1<<seat))==0)throw new InvalidDataException();
            bool starting=playing&&!InMatch;
            int missing=0;
            foreach(var p in Members)if((mask&(1<<p.Slot))==0)missing|=1<<p.Slot;
            Members.Clear();Members.AddRange(next);
            room=session;Slot=seat;source.Seat=0;Map=map;Difficulty=difficulty;
            Name=Get(seat).Name;Cast=Get(seat).Cast;
            InMatch=playing;Invitation=null;ClearError();
            for(int i=1;i<=3;i++)if((missing&(1<<i))!=0)OnDrop?.Invoke(i);
            if(starting)OnStart?.Invoke();
        }
        void Register(Link link,BinaryReader r)
        {
            if(r.ReadUInt32()!=Magic||r.ReadByte()!=Version){link.Refuse(Refusal.WrongVersion);return;}
            int expected=r.ReadInt32(),instance=r.ReadInt32(),cast=r.ReadByte();
            string name=ReadName(r);
            if(cast>=Roster.Count||instance==id||(expected!=0&&expected!=room)||
                Members.Exists(p=>p.Id==instance)){link.Refuse(Refusal.Expired);return;}
            if(InMatch){link.Refuse(Refusal.Playing);return;}
            if(Count>=4){link.Refuse(Refusal.Full);return;}
            int slot=1;while(Get(slot)!=null)slot++;
            link.Seat=slot;
            var peer=new Peer{Id=instance,Slot=slot,Cast=FreeCast(cast,slot),Name=name,Address=link.Remote};
            Members.Add(peer);Members.Sort((a,b)=>a.Slot.CompareTo(b.Slot));
            Nearby.RemoveAll(p=>p.Id==instance);
            Publish();
        }

        void Process(Link link,Op op,byte[] bytes,int length)
        {
            if(op==Op.Ping&&length==0)return;
            if(op==Op.Data)
            {
                if(link.Seat<0||length<1)throw new InvalidDataException();
                if(!InMatch)return; // last inputs may cross the return-to-room signal
                if(OnData!=null)
                {
                    byte[] payload=new byte[length];
                    Buffer.BlockCopy(bytes,1,payload,0,length);
                    OnData(link.Seat,payload);
                }
                return;
            }
            using(var r=new BinaryReader(new MemoryStream(bytes,1,length,false)))
            {
                if(IsHost)
                {
                    if(link.Seat<0&&op==Op.Hello){Register(link,r);return;}
                    if(link.Seat<=0)throw new InvalidDataException();
                    var peer=Get(link.Seat);
                    // Readiness can cross the host's start signal in flight.
                    if(op==Op.Ready)
                    {
                        bool ready=r.ReadBoolean();
                        if(!InMatch&&peer.Ready!=ready){peer.Ready=ready;Publish();}
                        return;
                    }
                    if(op==Op.Profile)
                    {
                        int cast=r.ReadByte();string name=ReadName(r);
                        if(cast>=Roster.Count)throw new InvalidDataException();
                        if(!InMatch)
                        {
                            cast=FreeCast(cast,peer.Slot);
                            if(peer.Cast!=cast)peer.Ready=false;
                            peer.Cast=cast;peer.Name=name;Publish();
                        }
                        return;
                    }
                }
                else
                {
                    if(op==Op.Roster){ReceiveRoster(link,r);return;}
                    if(op==Op.Busy)
                    {
                        var why=(Refusal)r.ReadByte();
                        link.Failure=why==Refusal.Full?"ROOM_FULL":why==Refusal.Playing?"PLAYING":
                            why==Refusal.WrongVersion?"VERSION":"EXPIRED";
                        return;
                    }
                }
                throw new InvalidDataException();
            }
        }
    }
}
