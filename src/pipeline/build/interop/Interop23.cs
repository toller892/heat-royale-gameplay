// One role per Mono process. Load only the managed player assembly under test.
// No Unity scene, mock LAN implementation, or compile-time reference to the game.
using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

static class Interop23
{
    // Use explicit wire IDs to catch accidental reordering on either platform.
    const int Summer=20, Bran=19, Rio=0;
    static Type type;
    static object lan;
    static object Call(string name, params object[] args) =>
        type.InvokeMember(name, BindingFlags.Public | BindingFlags.Instance |
            BindingFlags.InvokeMethod, null, lan, args);
    static T Read<T>(string field) => (T)type.GetProperty(field).GetValue(lan);
    static T Peer<T>(int slot, string field)
    {
        object peer=Call("Get",slot);
        return (T)peer.GetType().GetField(field).GetValue(peer);
    }
    static void Check(bool ok, string what)
    {
        if(!ok)throw new Exception(what+" ("+Read<string>("Error")+")");
    }
    static void Until(Func<bool> done, string state)
    {
        var timer=Stopwatch.StartNew();
        while(!done())
        {
            Call("Poll");
            Check(timer.Elapsed.TotalSeconds<8,"Timeout waiting for "+state);
            Thread.Sleep(2);
        }
    }
    static void CheckRoster(bool host,int guest=Rio)
    {
        Check(Read<int>("Slot")== (host?0:1) && Read<int>("Count")==2, "Seat/count");
        Check(Read<int>("Map")==3 && Read<int>("Difficulty")==1, "Map/difficulty");
        Check(Peer<string>(0,"Name")=="Host_甲" && Peer<string>(1,"Name")=="Guest_乙", "Nickname");
        Check(Peer<int>(0,"Cast")==Summer && Peer<int>(1,"Cast")==guest, "SUMMER and expected guest fighter");
        Check(Read<int>("Cast")== (host?Summer:guest), "Local and published selections agree");
    }
    static byte[] Payload(bool host)
    {
        byte[] bytes=new byte[host?131072:65537];
        for(int i=0;i<bytes.Length;i++)bytes[i]=(byte)(i*17+i/113+(host?59:151));
        return bytes;
    }
    public static void Main(string[] args)
    {
        bool host=args[1]=="host";
        int port=int.Parse(args[2]);
        type=Assembly.LoadFrom(args[0]).GetType("HeatRoyale.Lan23",true);
        lan=Activator.CreateInstance(type,host?"Host_甲":"Guest_乙",Summer,port,false);
        using ((IDisposable)lan)
        {
            Check(Convert.ToInt32(type.GetField("Version",BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).GetRawConstantValue())==5,"V23.4 LAN protocol");
            Check(Read<int>("Cast")==Summer,"SUMMER selectable before connecting");
            Check(!Read<bool>("Discovery"), "Discovery must be disabled");
            int starts=0;
            bool received=false;
            type.GetField("OnStart").SetValue(lan,(Action)(()=>{
                Check(++starts==1 && Read<bool>("InMatch"), "Start callback");
                if(host)Check((bool)Call("Send",-1,Payload(true)), "Start payload");
            }));
            type.GetField("OnData").SetValue(lan,(Action<int,byte[]>)((slot,data)=>{
                Check(starts==1 && !received && slot==(host?1:0), "Message order or sender");
                var expected=Payload(!host);
                Check(data.Length==expected.Length, "Message length");
                for(int i=0;i<data.Length;i++)Check(data[i]==expected[i],"Payload bytes");
                if(!host)Check((bool)Call("Send",0,Payload(false)), "Guest response");
                received=true;
            }));
            if(host)
            {
                Check((bool)Call("Host",3,1), "Open room");
                Console.WriteLine("Listening");
                Until(()=>Read<bool>("CanStart"),"guest ready");
                CheckRoster(true);
                Check((bool)Call("StartMatch"), "Start");
                Until(()=>received,"guest payload");
                Call("ReturnRoom");
                Check(!Read<bool>("CanStart") && !Read<bool>("InMatch"), "Ready reset");
                Until(()=>Read<bool>("CanStart"),"guest ready again");
                CheckRoster(true,Bran);
                Call("Leave");
            }
            else
            {
                Check((bool)Call("Join","127.0.0.1:"+port),"Connect");
                Until(()=>Read<bool>("InRoom"),"join");
                CheckRoster(false);
                Call("SetReady",true);
                Until(()=>received && !Read<bool>("InMatch"),"return to room");
                CheckRoster(false);
                Check(!Peer<bool>(1,"Ready"),"Guest ready reset");
                Call("SetCast",Bran);
                Until(()=>Peer<int>(1,"Cast")==Bran,"select BRAN after replay");
                CheckRoster(false,Bran);
                Call("SetReady",true);
                Until(()=>!Read<bool>("InRoom"),"host exit");
            }
            Console.WriteLine("PASS "+args[1]);
        }
    }
}
