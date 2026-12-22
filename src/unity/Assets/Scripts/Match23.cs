using System;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Only the host simulates. Slot zero on the wire is the host, while
        // team[0] is always the local avatar for animation, sound and camera.
        Lan23 lan23;
        bool inBattle23,paused23,loaded23,finished23,invalid23,received23;
        bool Guest23=>inBattle23&&lan23!=null&&!lan23.IsHost;
        string lanNotice23="";
        int self23,round23,ack23,winner23,follow23,homeMap23,homeDiff23;
        float countdown23,nextFrame23,loadedAt23,nextReport23;
        bool waitingForHost23;
        const float SyncWarning23=2f,SyncTimeout23=30f;
        readonly int[] skin23=new int[16];
        const byte Start23=1,Ack23=2,Input23=3,State23=4,Refresh23=5,Abort23=6;
        int WireId23(int id)=>id==self23?0:id==0?self23:id;
        Actor ByWire23(int id)=>team[WireId23(id)];
        bool Human23(Actor a)=>inBattle23&&self23==0&&a!=null&&a.id>0&&a.id<4&&lan23.Get(a.id)!=null;
        void ConnectMenu23(string name,int cast)
        {
            Bind23(new Lan23(name,cast));
        }
        void Bind23(Lan23 connection)
        {
            lan23=connection;
            lan23.OnStart=StartLAN23;
            lan23.OnData=Packet23;
            lan23.OnDrop=Drop23;
            Application.runInBackground=true;
            homeMap23=mapChoice13;homeDiff23=Challenge.Level;
        }
        void CloseRoom23()
        {
            if(inBattle23)BackFromMatch23();
            lan23?.Dispose();lan23=null;lanNotice23="";
            Application.runInBackground=checking;
            Challenge.Select(homeDiff23);mapChoice13=homeMap23;
            Release();
        }
        void Drop23(int slot)
        {
            if(!inBattle23)return;
            TraceMatch23("drop-"+slot);
            if(slot==0){lanNotice23=T("Host disconnected","房主已断开连接");return;}
            if(slot<1||slot>3)return;
            var a=ByWire23(slot);
            string nick=a.name;
            a.netName23=null;
            controls23[slot]=new Control23();
            // The AI keeps active effects on this body until their normal
            // expiration. Slots cannot be reassigned until the next deal.
            if(self23==0)StopGuestUpgrade23(a);
            Tell(nick+"    /    AI TAKEOVER",nick+" 离开，AI 已接管");
        }
        void BackFromMatch23()
        {
            TraceMatch23("leave");
            inBattle23=paused23=finished23=invalid23=received23=loaded23=waitingForHost23=false;
            ClearFX23();
            foreach(var a in team)a.netName23=null;
            if(island16)StopIsland16();
            Title();Release();
            mapChoice13=lan23.InRoom?lan23.Map:homeMap23;
            Challenge.Select(lan23.InRoom?lan23.Difficulty:homeDiff23);
            if(lan23.Cast!=castIndex)ChooseCast(lan23.Cast,false);
        }
        void LeaveMatch23()
        {
            if(lan23.IsHost)lan23.ReturnRoom();else lan23.Leave();
            BackFromMatch23();
        }
        void StartLAN23()
        {
            self23=lan23.Slot;
            inBattle23=true;
            loaded23=finished23=invalid23=paused23=received23=waitingForHost23=false;
            winner23=follow23=-1;ack23=1;
            countdown23=-1;nextFrame23=0;inputTime23=0;switchSlot23=lastButtons23=0;
            loadedAt23=Time.realtimeSinceStartup;
            lanNotice23="";ClearFX23();
            for(int i=0;i<4;i++){controls23[i]=new Control23();rays23[i]=Vector3.zero;}
            if(self23!=0)return;
            round23=deals.Next(1,int.MaxValue);
            int map=lan23.Map==4?deals.Next(4):lan23.Map,plan=deals.Next(4);
            int used=0;
            for(int i=0;i<16;i++){
                var p=lan23.Get(i);
                skin23[i]=p==null?-1:p.Cast;
                if(p!=null)used|=1<<p.Cast;
            }
            for(int i=0;i<16;i++)if(skin23[i]<0){
                int k=(i+2)%CastCount;
                while((used&(1<<k))!=0)k=(k+1)%CastCount;
                used|=1<<k;skin23[i]=k;
            }
            LoadLAN23(map,plan);
            Send23(Start23,w=>{
                w.Write((byte)map);w.Write((byte)plan);
                foreach(int skin in skin23)w.Write((byte)skin);
                WriteSites23(w);
            });
        }
        void LoadLAN23(int map,int plan)
        {
            Challenge.Select(lan23.Difficulty);
            if(castIndex!=skin23[self23])ChooseCast(skin23[self23],false);
            for(int i=0;i<16;i++)ByWire23(i).netName23=lan23.Get(i)?.Name;
            rotationOverride=plan;mapChoice13=map;
            try{LaunchRound();Land();}
            finally{rotationOverride=-1;}
            // One shared ready check instead of independent skippable flyovers.
            StopArrival();streetActive=false;streetTime=2;lens.entry=0;fx.StopFestival();
            opening=false;loaded23=true;requestSkill12=false;quickLob=false;lunge19=false;
            for(int i=1;i<=3;i++)if(Human23(team[i])){
                var a=team[i];Vector3 best=-a.Pos;float d=float.MaxValue;
                foreach(var item in items){
                    var to=item.pos-a.Pos;
                    if(!item.gun||to.sqrMagnitude>=d||Mathf.Abs(to.y)>1.6f)continue;
                    d=to.sqrMagnitude;best=to;
                }
                a.yaw=controls23[i].yaw=Mathf.Atan2(best.x,best.z)*Mathf.Rad2Deg;
                a.body.transform.rotation=Quaternion.Euler(0,a.yaw,0);
            }
            loadedAt23=Time.realtimeSinceStartup;
            ResetWatch23();
            TraceMatch23("loaded");
        }
        void Send23(byte kind,Action<BinaryWriter> write)
        {
            using(var m=new MemoryStream(kind==State23?8192:128))
            using(var w=new BinaryWriter(m)){
                w.Write(kind);w.Write(round23);write?.Invoke(w);
                if(lan23.Send(-1,m.ToArray())){
                    if(kind==State23){states23++;lastWire23=Time.realtimeSinceStartup;}
                    else if(kind==Input23)inputs23++;
                }
            }
        }
        void Packet23(int slot,byte[] bytes)
        {
            if(!inBattle23||invalid23||!lan23.InMatch||finished23)return;
            try{
                using(var r=new BinaryReader(new MemoryStream(bytes,false))){
                    int kind=r.ReadByte(),token=r.ReadInt32();
                    if(self23!=0&&slot==0&&kind==Start23&&!loaded23){
                        round23=token;
                        int map=r.ReadByte(),plan=r.ReadByte(),used=0;
                        if(map>3||plan>3)throw new InvalidDataException();
                        for(int i=0;i<16;i++){
                            int k=r.ReadByte();
                            if(k>=CastCount||(used&(1<<k))!=0)throw new InvalidDataException();
                            skin23[i]=k;used|=1<<k;
                        }
                        LoadLAN23(map,plan);ReadSites23(r);
                        Send23(Ack23,null);
                    }else if(!loaded23||token!=round23)return;
                    else if(self23==0&&slot>=1&&slot<=3&&Human23(team[slot])){
                        if(kind==Ack23)ack23|=1<<slot;
                        if(kind==Input23&&countdown23==0){ReadInput23(slot,r);inputs23++;}
                        // Older hosts ignore the optional request. Never serialize
                        // during Poll or replay a cached packet containing one-shot FX.
                        if(kind==Refresh23&&Time.realtimeSinceStartup>=acceptRequest23){
                            refresh23=true;refreshes23++;
                            acceptRequest23=Time.realtimeSinceStartup+1;
                            TraceMatch23("refresh-request");
                        }
                    }else if(self23!=0&&slot==0&&kind==State23)ReadState23(r);
                    else if(self23!=0&&slot==0&&kind==Abort23)lanNotice23=Interrupted23;
                }
            }catch(Exception e)when(e is IOException||e is InvalidDataException||e is ArgumentException||e is IndexOutOfRangeException){
                if(checking)Debug.LogError("Rejected LAN packet "+e);
                else if(self23!=0)TraceMatch23("rejected-"+e.GetType().Name);
                if(self23!=0)invalid23=true;
            }
        }
        void PauseLAN23(bool pause)
        {
            if(finished23||!loaded23||paused23==pause)return;
            paused23=pause;
            TraceMatch23(pause?"menu-open":"menu-resume");
            if(pause){ClearEdges23();EndExam();ClearSight();StopUpgrade();Release();}
            else if(hero.alive)SetMouse();
        }
        bool UpdateLan23(float dt,bool enter,bool escape=false)
        {
            if(inBattle23){previousStage23=stage23;stage23="poll";RestoreApolloLight21();RestoreSky20();}
            lan23.Poll();
            if(inBattle23&&!lan23.InMatch)BackFromMatch23();
            if(!inBattle23){UpdateRoom23();return true;}
            if(invalid23||((!loaded23||countdown23<0||Guest23&&!received23)&&Time.realtimeSinceStartup-loadedAt23>35)){
                lanNotice23=T("Match sync failed. Please rejoin.","对局同步失败，请重新加入");
                LeaveMatch23();return true;
            }
            if(finished23){
                if(enter&&lan23.IsHost||escape)LeaveMatch23();
                return true;
            }
            // A live TCP heartbeat is not proof that the host is simulating.
            // Poll first so a resumed window can drain the newest full state.
            float now=Time.realtimeSinceStartup;
            if(Guest23&&received23){
                float age=now-lastComplete23;
                if(age>=SyncTimeout23){
                    TraceMatch23("sync-timeout");
                    lanNotice23=T("Host sync timed out. Rejoin when the host returns to the room.","房主同步超时，已离开本局。请等房主回房后重新加入。");
                    LeaveMatch23();return true;
                }
                bool waiting=age>=SyncWarning23;
                if(waitingForHost23!=waiting){
                    waitingForHost23=waiting;
                    TraceMatch23(waiting?"sync-wait":"sync-restored");
                    if(waiting){
                        switchSlot23=0;
                        if(countdown23==0)InputFrame23(.05f,Vector3.zero,0);
                        nextRequest23=now;
                    }else{
                        // Resume from the latest accepted state without dragging
                        // actors through walls from their last displayed position.
                        foreach(var a in team)if(a.alive)a.body.transform.position=goal23[a.id];
                        Physics.SyncTransforms();
                    }
                }
                if(waiting&&now>=nextRequest23){
                    Send23(Refresh23,null);refreshes23++;nextRequest23=now+2;
                }
            }
            if(loaded23&&!WatchProgress23(now))return true;
            if(escape)PauseLAN23(!paused23);
            else if(paused23){
                if(Input.GetKeyDown(KeyCode.B)){LeaveMatch23();return true;}
                if(enter)PauseLAN23(false);
            }
            if(!loaded23||waitingForHost23)return true;
            if(!Guest23&&countdown23!=0){
                if(countdown23<0){
                    foreach(var peer in lan23.Members)if((ack23&(1<<peer.Slot))==0)return true;
                    countdown23=2.5f;
                }
                countdown23=Mathf.Max(0,countdown23-dt);
                stage23="countdown";
                Broadcast23(dt,countdown23==0);
                lastComplete23=now;
                if(countdown23==0)TraceMatch23("fight");
                return true;
            }
            if(Guest23&&(!received23||countdown23!=0))return true;
            if(!hero.alive||paused23){
                if(!hero.alive&&Input.GetKeyDown(KeyCode.Space))follow23=NextWatch23(follow23);
                if(Guest23)PlayGuest23(dt,Vector3.zero,false);
                else HostFrame23(dt,Vector3.zero,false,false);
                return true;
            }
            return false;
        }
        void AfterHost23(float dt)
        {
            if(!hero.alive){UpdateDeliveries();Watch23();}
            bool humans=false;
            foreach(var p in lan23.Members)if(team[p.Slot].alive)humans=true;
            if((left<=1||!humans||clock>=Duration)&&falls.Count==0){
                foreach(var a in team)if(a.alive&&(winner23<0||a.heat<team[winner23].heat))winner23=a.id;
                Finish23();
            }
            stage23="broadcast";
            if(checking&&openingTest23&&clock>=3&&injectErrors23>0){
                injectErrors23--;
                throw new InvalidOperationException("LAN23 controlled QA failure");
            }
            Broadcast23(dt,finished23);
            HostCompleted23();
        }
        void Finish23()
        {
            finished23=true;paused23=waitingForHost23=false;
            TraceMatch23("finished");
            EndExam();ClearSight();Release();fx.Quiet();ClearSkills12();
            hands.enabled=false;arms.Root.gameObject.SetActive(false);
            lens.hit=lens.ice=0;
            fx.Sound(winner23==self23?21:8,hero.Pos,false);
        }
        int NextWatch23(int old)
        {
            for(int i=1;i<=16;i++){
                int j=(old+i)%16;
                if(j!=self23&&ByWire23(j).alive&&lan23.Get(j)!=null)return j;
            }
            for(int i=1;i<=16;i++){int j=(old+i)%16;if(ByWire23(j).alive)return j;}
            return -1;
        }
        void Watch23()
        {
            if(follow23<0||!ByWire23(follow23).alive)follow23=NextWatch23(follow23);
            if(follow23<0)return;
            var a=ByWire23(follow23);
            hands.enabled=false;arms.Root.gameObject.SetActive(false);lens.heat=a.heat;lens.hit=0;
            if(aiming||zoom>0)ClearSight();
            var pivot=a.Eye;var facing=Quaternion.Euler(11,a.yaw,0);
            Vector3 offset=facing*new Vector3(.55f,.48f,-3.2f);
            if(Physics.SphereCast(pivot,.16f,offset.normalized,out var impact,offset.magnitude,Arena))
                offset=offset.normalized*Mathf.Max(.1f,impact.distance-.05f);
            world.transform.SetPositionAndRotation(pivot+offset,facing);world.fieldOfView=71;
        }
    }
}
