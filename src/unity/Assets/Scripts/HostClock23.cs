using System;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Render, input and network polling run once per frame. Only combat
        // consumes this budget. Never replay a long sleep or a debugger stop.
        const float HostStep23=1f/60;
        const int MaxSteps23=15;
        double hostDebt23;
        bool tap23,dash23,use23,refresh23,hostRecovering23;
        float lastComplete23,lastWire23,nextRequest23,acceptRequest23;
        float frameAt23,maxFrame23,discarded23;
        int ticks23,states23,inputs23,stale23,failures23,refreshes23;
        string stage23,previousStage23;
        float MatchDelta23()=>inBattle23&&self23==0
            ? Mathf.Min(.25f,Time.unscaledDeltaTime) : Mathf.Min(.05f,Time.deltaTime);

        void ResetWatch23()
        {
            hostDebt23=0;
            tap23=dash23=use23=refresh23=hostRecovering23=false;
            lastComplete23=lastWire23=frameAt23=loadedAt23;
            nextRequest23=acceptRequest23=maxFrame23=discarded23=0;
            ticks23=states23=inputs23=stale23=failures23=refreshes23=0;
            nextReport23=loadedAt23+1;
            stage23=previousStage23="ready";
        }
        void TraceMatch23(string reason)
        {
            // Round and seat correlate machines without logging names or addresses.
            float now=Time.realtimeSinceStartup;
            Debug.Log($"LAN23 {reason} slot={self23} humans={lan23.Count} map={mapChoice13} clock={clock:F2} phase={phase} menu={paused23}"+
                $" round={round23} wall={now-loadedAt23:F3} countdown={countdown23:F2} stage={stage23} previous={previousStage23} ack={ack23}"+
                $" ticks={ticks23} states={states23} inputs={inputs23} stale={stale23} refresh={refreshes23}"+
                $" idle={now-lastComplete23:F3} wireAge={now-lastWire23:F3} maxFrame={maxFrame23:F3} capped={discarded23:F3}");
        }
        bool WatchProgress23(float now)
        {
            float gap=now-frameAt23;
            frameAt23=now;
            maxFrame23=Mathf.Max(maxFrame23,gap);
            if(self23==0&&countdown23==0){
                discarded23+=Mathf.Max(0,gap-.25f);
                // A single suspended frame always gets a chance to resume.
                if(hostRecovering23&&now-lastComplete23>=10f){
                    AbortRound23();
                    return false;
                }
                if(!hostRecovering23&&now-lastComplete23>=SyncWarning23){
                    TraceMatch23("host-gap");
                    hostRecovering23=refresh23=true;
                    hostDebt23=0;
                }
            }
            if(now<nextReport23)return true;
            TraceMatch23("progress");
            nextReport23=now+(now-loadedAt23<15?1:10);
            maxFrame23=0;
            return true;
        }
        void ClearEdges23()
        {
            tap23=dash23=use23=requestSkill12=quickLob=lunge19=false;
            charge=chargeExpiry=0;heldTrigger=false;
        }
        void HostFrame23(float dt,Vector3 move,bool fire,bool dash)
        {
            // Preserve a tap between simulation steps on high refresh displays.
            if(paused23||!hero.alive)ClearEdges23();
            else{
                dash23|=dash;
                use23|=!checking&&Input.GetKeyDown(KeyCode.E);
            }
            hostDebt23+=Math.Min(.25,dt);
            int steps=Math.Min(MaxSteps23,(int)((hostDebt23+1e-8)/HostStep23));
            for(int i=0;i<steps&&!finished23&&inBattle23;i++){
                hostDebt23=Math.Max(0,hostDebt23-HostStep23);
                stage23="combat";
                Tick(HostStep23,move,fire||tap23,dash23);
                tap23=dash23=use23=false;
            }
        }
        void HostCompleted23()
        {
            // Tick increments clock at entry. An exception halfway through
            // combat must not be counted as a completed step.
            ticks23++;
            lastComplete23=Time.realtimeSinceStartup;
            stage23="complete";
            if(hostRecovering23||failures23>0){
                hostRecovering23=false;
                TraceMatch23("host-restored");
            }
            failures23=0;
        }
        void HostFault23(Exception error)
        {
            // Skip the interrupted step. Do not rerun its pickups, shots or
            // casts, or publish the partial state from the catch block.
            if(++failures23==1){
                TraceMatch23("host-error-"+error.GetType().Name);
                Debug.LogException(error);
            }
            ClearEdges23();
            hostDebt23=0;
            refresh23=true;
            if(finished23||failures23>=3)AbortRound23();
        }
        string Interrupted23=>T("Match interrupted. Start a new round.","对局更新异常，已回到房间，请重新开局。");
        void AbortRound23()
        {
            TraceMatch23("host-return-room");
            lanNotice23=Interrupted23;
            // The roster update follows this optional explanation on the
            // same TCP stream. Older clients still understand ReturnRoom.
            try{Send23(Abort23,null);}
            finally{LeaveMatch23();}
        }
    }
}
