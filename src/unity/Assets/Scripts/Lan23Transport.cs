using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace HeatRoyale
{
    internal sealed partial class Lan23
    {
        // Non-blocking, length-prefixed TCP. No socket worker touches Unity
        // objects. Bound the memory and work that any one connection can use.
        static bool Retry(SocketError error)=>error==SocketError.WouldBlock||
            error==SocketError.InProgress||error==SocketError.IOPending||error==SocketError.Interrupted||
            error==SocketError.NoBufferSpaceAvailable;
        sealed class Link
        {
            readonly Socket socket;
            readonly ArraySegment<byte>[] slice=new ArraySegment<byte>[1];
            readonly byte[] header=new byte[4];
            byte[] body=new byte[512];
            int headerUsed,bodyUsed,bodySize;
            readonly Queue<byte[]> queue=new Queue<byte[]>();
            int sent,backlog;
            readonly double opened=Now;
            double lastRead=Now,lastSent=Now;
            double budgetAt=Now;
            int messages;
            bool closed;
            public int Seat=-1,ExpectedRoom;
            public string Failure="",Remote="";
            public IAsyncResult Pending;
            public Link(Socket socket)
            {
                this.socket=socket;
                socket.Blocking=false;
                socket.NoDelay=true;
            }
            public void Close()
            {
                if(closed)return;
                closed=true;
                socket.Dispose();
                queue.Clear();
            }
            public bool Enqueue(Op op,Action<BinaryWriter> payload)
            {
                using(var stream=new MemoryStream())
                {
                    using(var writer=new BinaryWriter(stream))payload(writer);
                    return Enqueue(op,stream.ToArray());
                }
            }
            public bool Enqueue(Op op,byte[] payload)
            {
                if(closed||Failure!="")return false;
                int n=payload.Length+1;
                if(backlog+n+4>1024*1024||queue.Count>=256)
                {
                    Failure="SLOW";return false;
                }
                byte[] packet=new byte[n+4];
                for(int i=0;i<4;i++)packet[i]=(byte)(n>>(8*i));
                packet[4]=(byte)op;
                Buffer.BlockCopy(payload,0,packet,5,n-1);
                backlog+=packet.Length;queue.Enqueue(packet);
                if(queue.Count==1)Flush();
                return Failure=="";
            }
            public void Refuse(Refusal reason)
            {
                Enqueue(Op.Busy,new[]{(byte)reason});
                Failure="DISCONNECTED";
            }
            void Flush()
            {
                try
                {
                    int budget=256*1024;
                    while(!closed&&queue.Count>0&&budget>0)
                    {
                        byte[] packet=queue.Peek();
                        // Mono's byte[] Send can spin retrying a partial write,
                        // even with Blocking=false. A vector send performs one
                        // write and leaves the remainder for the next frame.
                        if(!socket.Poll(0,SelectMode.SelectWrite))return;
                        slice[0]=new ArraySegment<byte>(packet,sent,Math.Min(budget,packet.Length-sent));
                        int bytes=socket.Send(slice,SocketFlags.None,out SocketError error);
                        slice[0]=default;
                        if(Retry(error))return;
                        if(error!=SocketError.Success||bytes<=0){Failure="DISCONNECTED";return;}
                        lastSent=Now;sent+=bytes;budget-=bytes;backlog-=bytes;
                        if(sent==packet.Length){sent=0;queue.Dequeue();}
                    }
                }
                catch(SocketException e){if(!Retry(e.SocketErrorCode))Failure="DISCONNECTED";}
            }
            // A short read is normal, including half of the 4-byte header.
            int Read(byte[] dst,int offset,int count)
            {
                int n=socket.Receive(dst,offset,count,SocketFlags.None,out SocketError error);
                if(Retry(error))return 0;
                if(error!=SocketError.Success||n==0){Failure="DISCONNECTED";return 0;}
                return n;
            }
            public bool Pump(Lan23 owner)
            {
                try
                {
                    if(Failure!=""||closed)return false;
                    double now=Now;
                    if((Seat<0&&now-opened>7)||now-lastRead>18){Failure="TIMEOUT";return false;}
                    if(Pending!=null)
                    {
                        if(!Pending.IsCompleted)return true;
                        socket.EndConnect(Pending);Pending=null;
                        socket.Blocking=false;Remote=socket.RemoteEndPoint.ToString();
                        Enqueue(Op.Hello,w=>{
                            w.Write(Magic);w.Write(Version);w.Write(ExpectedRoom);w.Write(owner.id);
                            w.Write((byte)owner.Cast);WriteName(w,owner.Name);
                        });
                    }
                    if(now-lastSent>1.1&&queue.Count==0)Enqueue(Op.Ping,Array.Empty<byte>());
                    if(queue.Count!=0)Flush();
                    if(now-budgetAt>=1){budgetAt=now;messages=0;}
                    for(int packets=0,budget=384*1024;packets<96&&budget>0&&!closed&&Failure=="";)
                    {
                        if(!socket.Poll(0,SelectMode.SelectRead))break;
                        if(headerUsed<4)
                        {
                            int n=Read(header,headerUsed,4-headerUsed);
                            if(n==0)break;
                            headerUsed+=n;
                            if(headerUsed<4)continue;
                            bodySize=header[0]|header[1]<<8|header[2]<<16|header[3]<<24;
                            if(bodySize<1||bodySize>MaxData+1||(Seat<0&&bodySize>512))
                                throw new InvalidDataException();
                            if(bodySize>body.Length)body=new byte[MaxData+1];
                        }
                        int read=Read(body,bodyUsed,Math.Min(bodySize-bodyUsed,budget));
                        if(read==0)break;
                        bodyUsed+=read;budget-=read;
                        if(bodyUsed<bodySize)continue;
                        lastRead=Now;
                        var op=(Op)body[0];
                        if(++messages>512||(op!=Op.Data&&bodySize>512))throw new InvalidDataException();
                        headerUsed=bodyUsed=0;packets++;
                        owner.Process(this,op,body,bodySize-1);
                    }
                }
                catch(SocketException e)
                {
                    if(!Retry(e.SocketErrorCode))Failure=Seat<0?"NO_HOST":"DISCONNECTED";
                }
                catch(InvalidDataException){Failure="VERSION";}
                catch(IOException){Failure="VERSION";}
                catch(ObjectDisposedException){Failure="DISCONNECTED";}
                return !closed&&Failure=="";
            }
        }

        void AcceptPending()
        {
            try
            {
                for(int n=0;n<4&&listener.Poll(0,SelectMode.SelectRead);n++)
                {
                    Socket socket=listener.Accept();
                    try
                    {
                        var endpoint=(IPEndPoint)socket.RemoteEndPoint;
                        if(channels.Count>=8||!Local(endpoint.Address))continue;
                        var link=new Link(socket){Remote=endpoint.ToString()};
                        channels.Add(link);socket=null;
                    }
                    finally{socket?.Dispose();}
                }
            }
            catch(SocketException e){if(!Retry(e.SocketErrorCode))Error="NO_LAN";}
        }

        public void Poll()
        {
            if(disposed)return;
            if(Discovery)Scan();
            Link client=server;
            if(client!=null)
            {
                if(!client.Pump(this)&&server==client)
                {
                    bool joined=InRoom;
                    Leave();
                    Error=client.Failure==""?"DISCONNECTED":client.Failure;
                    if(joined)OnDrop?.Invoke(0);
                }
                return;
            }
            if(listener==null)return;
            AcceptPending();
            // Iterate in accept order to give simultaneous joins stable slots.
            for(int i=0;i<channels.Count;)
            {
                Link link=channels[i];
                if(link.Pump(this)){i++;continue;}
                if(i>=channels.Count||channels[i]!=link)return; // callback left the room
                channels.RemoveAt(i);link.Close();
                int seat=link.Seat;
                if(seat<1)continue;
                Members.RemoveAll(p=>p.Slot==seat);
                Publish();
                OnDrop?.Invoke(seat);
            }
        }
    }
}
