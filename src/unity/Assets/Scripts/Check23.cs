using System;
using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Only used by the standalone -kopiQA acceptance run. Each process has
        // its own Unity scene and transport. No discovery packets are emitted.
        // Go through the real frame dispatcher on both sides of every menu
        // transition. Polling UpdateLan23 alone misses offline input handlers.
        IEnumerator CheckPause23(int seconds,int count,bool timeout)
        {
            const float dt=1f/30;
            float limit=Time.realtimeSinceStartup+seconds*3+50;
            float prior=clock,progress=Time.realtimeSinceStartup,longest=0;
            int stage=0,shotMask=0;
            bool host=lan23.IsHost,interrupted=false,restored=false;
            // Only the host opens the menu at the start. Guests follow later.
            float offset=host?0:1.5f;
            bool testGap=seconds>=12||timeout;
            if(host){
                for(int j=0;j<count;j++){
                    ArmSlot(team[j],1,81,1,true);team[j].Select(1);
                }
            }
            while(inBattle23&&!finished23&&Time.realtimeSinceStartup<limit){
                yield return null;
                if(host&&testGap&&clock>=9&&!interrupted){
                    // Preserve TCP heartbeats, withhold only game snapshots.
                    interrupted=true;
                    float until=Time.realtimeSinceStartup+(timeout?32f:3f);
                    while(Time.realtimeSinceStartup<until){lan23.Poll();yield return null;}
                    if(timeout)break;
                    progress=Time.realtimeSinceStartup;
                }
                int oldStage=stage;
                bool esc=false,enter=false;
                float t=clock-offset;
                if(stage==0&&t>1){esc=true;stage++;}
                else if(stage==1&&t>1.6f){esc=true;stage++;}
                else if(stage==2&&t>3){
                    HandleFocus23(false);
                    HandleFocus23(true);
                    stage++;
                }else if(stage==3&&t>3.6f){esc=true;stage++;}
                else if(stage==4&&t>5){esc=true;stage++;}
                else if(stage==5&&t>5.6f){enter=true;stage++;}
                if(clock>=seconds&&host&&!timeout){Finish23();Broadcast23(dt,true);break;}
                if(stage==6&&clock>8&&seconds>12&&!timeout){
                    // Real combat, with movement and firing from every seat.
                    // Keep the humans alive for the full observation interval.
                    if(host)for(int j=0;j<count;j++){
                        var a=team[j];
                        a.heat=Mathf.Min(62,a.heat);
                        if(a.shot>0)shotMask|=1<<j;
                    }
                    if(!UpdateLan23(dt,false)){
                        yaw=clock*24+90*self23;pitch=0;
                        Vector3 move=Vector3.forward*.75f;
                        if(host)HostFrame23(dt,move,true,false);
                        else PlayGuest23(dt,move,false,Shoot23);
                    }
                }else StepFrame23(dt,enter,esc);
                if(!inBattle23)break;
                if(stage!=oldStage){
                    Debug.Log($"LAN23 MENU stage={stage} seat={self23} clock={clock:F2} menu={paused23} phase={phase}");
                    Expect(phase==Phase.Fight&&paused23==(stage%2==1),"menu isolated "+stage);
                }
                if(!host){
                    if(waitingForHost23)interrupted=true;
                    else if(interrupted&&clock>9)restored=true;
                }
                float gap=Time.realtimeSinceStartup-progress;
                longest=Mathf.Max(longest,gap);
                if(clock>prior){prior=clock;progress=Time.realtimeSinceStartup;}
                if(gap>(timeout?35:testGap&&clock>=8.5f&&clock<9.1f?6:3)){
                    Debug.LogError($"LAN23 STALLED seat={self23} clock={clock:F2} phase={phase} menu={paused23} peers={lan23.Count} age={gap:F1}");
                    Expect(false,"clock stopped after resume");
                    break;
                }
            }
            Debug.Log($"LAN23 WATCH seat={self23} maxGap={longest:F2} clock={clock:F2} stage={stage}");
            if(timeout){
                Expect(host?lan23.Count==1:interrupted&&!inBattle23&&!lan23.InRoom&&lanNotice23!="","stalled match exits with notice");
                yield break;
            }
            Expect(stage==6&&phase==Phase.Fight&&finished23&&lan23.Count==count&&clock>=seconds,"Esc twice, focus then Esc, Enter resume, final state");
            if(testGap&&!host)Expect(restored,"sync warning cleared after new snapshots");
            if(seconds>=20&&host)Expect(shotMask==(1<<count)-1,"all humans fired, mask="+shotMask);
            if(host)yield return new WaitForSecondsRealtime(.75f);
        }

        // Standalone LAN QA only. Exercise the live frame dispatcher from
        // spawn, without pre-equipping, teleporting or advancing the clock.
        bool openingTest23;
        int injectErrors23;
        float holdUntil23;
        void OpeningInput23(float dt)
        {
            if(self23==0&&clock>=3){
                if(holdUntil23<0)holdUntil23=Time.realtimeSinceStartup-holdUntil23;
                if(Time.realtimeSinceStartup<holdUntil23)return;
            }
            bool fire=hero.armed&&clock>=1.35f&&clock%2.1f<1.58f;
            Vector3 move=clock<1.28f?Vector3.forward:clock>3?Vector3.right*Mathf.Sin(clock*1.5f):Vector3.zero;
            if(clock>2)yaw+=dt*16;
            if(Guest23)PlayGuest23(dt,move,false,fire?Shoot23:0);
            else HostFrame23(dt,move,fire,false);
        }
        IEnumerator CheckOpening23(int seconds,int count,int fpsLimit,int errorsToInject,int hold)
        {
            bool host=lan23.IsHost;
            float since=Time.realtimeSinceStartup,prior=clock,progress=since,maximum=0;
            Vector3 origin=hero.Pos;
            int sample=0;
            bool picked=false,fired=false,moved=false,waited=false;
            Expect(!hero.armed,"unarmed start");
            openingTest23=true;injectErrors23=errorsToInject;holdUntil23=hold>1?-15:hold>0?-2.65f:0;
            float startClock=clock;int frames=0;
            while(inBattle23&&!finished23&&Time.realtimeSinceStartup-since<seconds*2+15){
                yield return null;
                frames++;StepFrame23(MatchDelta23(),false,false);
                if(!inBattle23)break;
                float now=Time.realtimeSinceStartup;
                maximum=Mathf.Max(maximum,now-progress);
                if(clock>prior){progress=now;prior=clock;}
                if(now-progress>(hold>1?13:6)||phase!=Phase.Fight||paused23)break;
                waited|=waitingForHost23;
                picked|=hero.armed;
                moved|=(hero.Pos-origin).sqrMagnitude>1;
                fired|=hero.shot>0||hero.armed&&hero.Loaded<hero.Size(hero.weapon);
                if(clock>=sample){
                    Debug.Log($"TRIAL seat={self23} wall={now-since:F3} clock={clock:F3} gun={hero.WeaponId(hero.weapon)} fired={fired} max={maximum:F3}");
                    sample++;
                }
                if(host&&clock>=seconds){Finish23();Broadcast23(0,true);break;}
            }
            openingTest23=false;
            float duration=Time.realtimeSinceStartup-since;
            if(errorsToInject>=3||hold>1){
                Expect(!inBattle23&&lan23.InRoom&&!lan23.InMatch&&lan23.Count==count,"all peers returned to same room after repeated errors");
                Expect(lanNotice23!="","interrupted match notice on every seat");
            }else{
                Expect(finished23&&inBattle23&&clock>=seconds&&lan23.Count==count,"all seats passed real opening");
                Expect(moved&&picked&&fired,"moved="+moved+" picked="+picked+" fired="+fired);
                if(host&&hold==0)Expect(Mathf.Abs(clock-startClock-duration)<.75f,"combat matches real time");
                if(host&&fpsLimit<=10)Expect(ticks23>frames*4,"multiple simulation steps per rendered frame");
                if(hold>0&&!host)Expect(waited&&!waitingForHost23,"transient host stall recovered");
                if(host&&errorsToInject>0)Expect(injectErrors23==0&&failures23==0,"recovered after one injected fault");
            }
            Debug.Log($"TRIAL END clock={clock:F3} seat={self23} wall={duration:F3} maxGap={maximum:F3} phase={phase} menu={paused23} waited={waited} fpsLimit={fpsLimit} frames={frames} ticks={ticks23}");
            if(host)yield return new WaitForSecondsRealtime(.8f);
        }

        IEnumerator CheckLAN23(string[] args)
        {
            int Arg(string name,int fallback){
                int i=Array.IndexOf(args,name);
                return i>=0&&i+1<args.Length&&int.TryParse(args[i+1],out int n)?n:fallback;
            }
            int index=Arg("-seat23",0),n=Arg("-count23",2),port=Arg("-port23",47663),map=Arg("-map23",0);
            int next=Arg("-next23",n-1);
            bool host=index==0,photo=Arg("-photo23",0)==1;
            float dt=1f/30;
            int realRun=Arg("-startQA23",0);
            int fpsLimit=realRun>0?Arg("-trialFps",30):30;
            Application.targetFrameRate=fpsLimit;QualitySettings.shadowDistance=25;
            QualitySettings.antiAliasing=0;AudioListener.volume=0;
            Zh=index%2==0;mapChoice13=map;
            yield return null;
            if(host&&photo)yield return Photo("23-home");
            string[] users={"Tony","Mira","Vic","Jin"};
            // Exercise SUMMER as host, explicit guest, and the next free
            // fighter after a duplicate BRAN request. Match by nickname,
            // since the guest processes can finish loading in any order.
            int[] expected=n==2 ? new[]{Roster.Summer,Roster.Bran} :
                n==3 ? new[]{Roster.Bran,Roster.Summer,Roster.Ken} :
                       new[]{Roster.Ken,Roster.Summer,3,Roster.Bran};
            int requested=n==3&&index==1?Roster.Bran:expected[index];
            draftName23=users[index];
            ChooseCast(requested,false);
            Bind23(new Lan23(draftName23,castIndex,port,false));
            if(host)Expect(lan23.Host(map,1),"host bound");
            float finish=Time.realtimeSinceStartup+75,retry=0;
            bool checkedStart=false,positioned=false,damage=false,armed=false,ran=false,ammo=false,fallen=false;
            bool endShot=false,second=false,quitting=false;
            Vector3 initial=default;
            int steps=0,returnAt=0;
            while(Time.realtimeSinceStartup<finish){
                yield return null;
                steps++;
                bool blocked=UpdateLan23(realRun>0?MatchDelta23():dt,false);
                if(invalid23||!string.IsNullOrEmpty(lanNotice23)){
                    Expect(false,"sync "+lanNotice23+" "+lan23.Error);break;
                }
                if(!inBattle23){
                    if(checkedStart&&!second){
                        Expect(finished23==false&&lan23.InRoom,"same room after results");
                        second=true;quitting=false;checkedStart=false;endShot=false;positioned=false;
                        if(host)lan23.Configure(next,2);
                        continue;
                    }
                    if(host&&lan23.Count==n&&lan23.CanStart){
                        if(photo&&!second)yield return Photo("23-room-"+n);
                        Expect(lan23.StartMatch(),"room started");
                    }else if(!host&&!lan23.InRoom&&!lan23.Connecting&&Time.realtimeSinceStartup>retry){
                        retry=Time.realtimeSinceStartup+.5f;
                        lan23.Join("127.0.0.1:"+port);
                    }else if(!host&&lan23.InRoom&&!Ready23&&steps%4==0&&(!second||lan23.Difficulty==2)){
                        lan23.SetReady(true);
                    }
                    continue;
                }
                if(!loaded23||countdown23!=0)continue;
                if(!checkedStart){
                    checkedStart=true;
                    int assigned=0,unique=0;
                    foreach(var a in team){
                        if(a.netName23!=null)assigned++;
                        if((unique&(1<<a.model.Look))!=0)Expect(false,"duplicate fighter");
                        unique|=1<<a.model.Look;
                    }
                    Expect(team.Count==16&&assigned==n&&left==16&&hero.name==users[index],"16 seats, humans="+assigned+" AI="+(team.Count-assigned)+" local="+hero.name);
                    bool mapped=castIndex==lan23.Cast&&arms.Look==castIndex&&hero.model.Look==castIndex;
                    foreach(var p in lan23.Members)
                    {
                        var a=ByWire23(p.Slot);
                        mapped &= a.name==p.Name && a.model.Look==p.Cast && skin23[p.Slot]==p.Cast;
                        int user=Array.IndexOf(users,p.Name);
                        mapped &= user>=0&&user<expected.Length&&p.Cast==expected[user];
                    }
                    int featured=0;
                    foreach(int id in expected)featured|=1<<id;
                    Expect(mapped&&(unique&featured)==featured,"SUMMER and peer appearances match on every seat");
                    Expect(mapChoice13==(second?next:map)&&Challenge.Level==(second?2:1),"map and difficulty");
                    initial=ByWire23(1).Pos;
                    Debug.Log("LAN23 DEAL "+mapChoice13+" "+items[0].id+" "+items[2].id+" "+drops.points[0].pos+" seats="+string.Join(",",skin23));
                    if(photo&&!host&&self23==1&&!second)yield return Photo("23-guest-"+n);
                }
                int pauseRun=Arg("-pauseQA23",0);
                if(realRun>0||pauseRun>0){
                    if(realRun>0)yield return CheckOpening23(realRun,n,fpsLimit,Arg("-faultQA23",0),Arg("-holdQA23",0));
                    else yield return CheckPause23(pauseRun,n,Array.IndexOf(args,"-timeoutQA23")>=0);
                    CloseRoom23();
                    Debug.Log("LAN23 DONE errors="+errors+" seat="+index+" count="+n);
                    Application.Quit(errors==0?0:1);
                    yield break;
                }
                if(Array.IndexOf(args,"-skillQA23")>=0){
                    yield return CheckSkillsLan23(photo);
                    CloseRoom23();
                    Expect(starAge20<0&&oracleAge21<0&&skillCD12==0&&guard12==0&&skillCast12.Count==0,"skills cleared on leave");
                    Debug.Log("LAN23 DONE errors="+errors+" seat="+index+" count="+n);
                    Application.Quit(errors==0?0:1);
                    yield break;
                }
                if(second){
                    if(host&&lan23.Count<n&&!quitting){
                        Expect(!Human23(team[n-1])&&team[n-1].brain!=null&&team[n-1].netName23==null,"guest takeover");
                        Expect(team[n-1].model.Look==skin23[n-1],"takeover retains the departed player's rig");
                        Expect(left==16&&team.Count==16,"16 retained after leave");
                        quitting=true;returnAt=steps+10;
                    }
                    if(!host&&self23==n-1&&clock>.45f){
                        LeaveMatch23();Expect(!lan23.InRoom&&!inBattle23,"guest left mid-round");
                        break;
                    }
                    if(host&&quitting&&clock>1.7f){LeaveMatch23();break;}
                    if(!host&&clock>1.25f)break;
                    if(!blocked){
                        if(host)Tick(dt,Vector3.zero,false,false);
                        else PlayGuest23(dt,Vector3.zero,false,0);
                    }
                    continue;
                }
                if(finished23){
                    if(!endShot){
                        endShot=true;
                        Expect(winner23==1&&left==1&&ByWire23(1).alive,"winner is seat one");
                        Expect(ran&&armed&&ammo&&damage&&fallen,"moved="+ran+" armed="+armed+" spent="+ammo+" combat="+damage+" spectator="+fallen);
                        Expect(dispatched>0,"airdrop replicated");
                        if(photo&&host)yield return Photo("23-result-"+n);
                        returnAt=steps+30;
                    }
                    if(host&&steps>returnAt)LeaveMatch23();
                    continue;
                }
                if(blocked&&!host)continue;
                var player=ByWire23(1);
                if(!positioned&&clock<1.4f&&(player.Pos-initial).sqrMagnitude>1)ran=true;
                if(host&&!positioned&&clock>1.5f){
                    positioned=true;
                    // Put the two fighters on the flat starter street after the
                    // warm-up. Real collection, firing, heat and KO paths follow.
                    MoveTo(player,new Vector3(0,0,-3.5f));CollectGear(player);
                    Expect(player.armed,"guest picked up at spawn pad");
                    ArmSlot(player,1,81,1,true);player.Select(1);
                    MoveTo(hero,new Vector3(0,0,-9));hero.heat=97;
                    clock=10.25f;
                }
                if(clock>10){
                    armed|=player.Owns(1);
                    ammo|=player.Owns(1)&&player.Rounds(1)<player.Size(1);
                    damage|=player.eliminations>0;
                    fallen|=!ByWire23(0).alive&&left>1;
                }
                if(host&&clock>=14.5f&&!quitting){
                    quitting=true;
                    Debug.Log("LAN23 COMBAT "+player.Loaded+" ko="+player.eliminations+" host="+hero.heat+" time="+clock);
                    foreach(var a in team)if(a!=player&&a.alive){a.alive=false;a.body.enabled=false;a.model.Root.gameObject.SetActive(false);left--;}
                }
                if(host){if(!blocked)Tick(dt,Vector3.zero,false,false);}
                else{
                    bool action=self23==1;
                    if(action&&clock>10){yaw=180;pitch=0;fps=true;RefreshView();}
                    int f=action&&clock>10&&clock<13.9f?Shoot23:0;
                    PlayGuest23(dt,action&&clock<.85f?Vector3.forward:Vector3.zero,false,f);
                }
            }
            Expect(second&&checkedStart&&Time.realtimeSinceStartup<finish,"replay on second map, no timeout");
            CloseRoom23();Expect(phase==Phase.Title&&lan23==null,"closed");
            Debug.Log("LAN23 DONE errors="+errors+" seat="+index+" count="+n);
            Application.Quit(errors==0?0:1);
        }
    }
}
