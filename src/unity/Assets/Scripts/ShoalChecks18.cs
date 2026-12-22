using System.Collections;
using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator ShoalChecks18(){
            yield return null;
            Zh=true;fps=false;Title();mapChoice13=3;ChooseCast(1,false);rotationOverride=0;Challenge.Select(1);
            yield return Photo("18-lobby");LaunchRound();
            Expect(flying&&shoal18&&Semporna18.Active&&!island16&&!melaka13,"Semporna selected");
            int blocked=0;float maxSpin=0;
            var last=world.transform.rotation;
            for(int j=0;flying&&j<972;j++){
                AdvanceFlight(Frame);
                maxSpin=Mathf.Max(maxSpin,Quaternion.Angle(last,world.transform.rotation));last=world.transform.rotation;
                if(Physics.CheckSphere(world.transform.position,.08f,Arena,QueryTriggerInteraction.Ignore)){
                    if(blocked++<5)Debug.Log("SHOAL camera clip "+j+" at "+world.transform.position);
                }
                if(j==12||j==120||j==243||j==416||j==510||j==625||j==723||j==810||j==903)yield return Photo("18-flight"+j.ToString("D3"));
            }
            Expect(!flying&&blocked==0&&maxSpin<2.8f,"camera clips="+blocked+" max degrees/frame="+maxSpin);
            Expect(!hero.armed&&left==16&&clock==0&&(hero.Pos-Semporna18.Start).magnitude<.16f,"empty spawn, clock stopped");
            int guns=0,benches=0,upper=0;
            foreach(var l in items){if(ShoalRoute18.Connected(l.pos)&&MelakaRoute13.Free(l.pos,.38f))guns++;if(l.pos.y>3)upper++;}
            foreach(var v in docks18)if(ShoalRoute18.Connected(v)&&MelakaRoute13.Free(v,.43f))benches++;else Debug.Log("SHOAL bench "+v);
            Expect(guns==items.Count&&upper>=4&&benches==13&&drops.points.Count==34,"pads="+guns+"/"+items.Count+" upstairs="+upper+" benches="+benches+" ammo="+drops.points.Count);
            WaitSteps(46);yield return Photo("18-start");qaMap=true;yield return Photo("18-map");qaMap=false;
            for(int j=0;j<98&&!hero.armed;j++)Tick(Frame,Vector3.forward,false,false);
            Expect(hero.armed,"first weapon on W");
            while(clock<10.15f)Tick(Frame,Vector3.zero,false,false);
            int armed=0;foreach(var rival in team)if(rival.armed&&rival!=hero)armed++;
            Expect(armed>=12,"rivals armed "+armed);
            var d=crates[Waves];Expect(d.Live&&d.grounded&&d.mythic>0&&(d.pos-Semporna18.Prize).sqrMagnitude<.1f,"helipad delivery");
            MoveTo(hero,Vector3.zero);Expect(!ClaimMythic(d,hero),"floor isolation");
            foreach(var a in team)if(a!=hero)a.body.enabled=false;
            void Reach(Vector3 target,int ticks,string msg,float dist=.65f){
                for(int j=0;j<ticks;j++){var dir=RivalRoute.Flat(target-hero.Pos);if(dir.sqrMagnitude<.045f)break;hero.Walk(dir.normalized,false,Frame);}
                for(int j=0;j<8;j++)hero.Walk(Vector3.zero,false,Frame);
                Expect((hero.Pos-target).magnitude<dist,msg+" "+hero.Pos);
            }
            MoveTo(hero,RV(-30,0,0));Reach(RV(-13,0,0),250,"bridge to rig");
            MoveTo(hero,RV(-9,0,-6.6f));Reach(RV(-9,5,6),240,"west ladder");Reach(RV(-3,5,6),115,"upper landing");
            MoveTo(hero,RV(-2.2f,5,0));yaw=90;pitch=-7;CameraPose(.03f);yield return Photo("18-mythic");
            Expect(ClaimMythic(d,hero)&&hero.Grade(hero.weapon)==6,"take mythic on roof");
            MoveTo(hero,RV(9,0,6.6f));Reach(RV(9,5,-6),240,"east ladder");
            Rig18.Tick(0,null);MoveTo(hero,RV(3.8f,0,-9));
            for(int j=0;j<=454;j++){Rig18.Tick(j*Frame,hero);hero.Walk(Vector3.zero,false,Frame);}
            Expect(Mathf.Abs(hero.Pos.y-5)<.25f,"lift boards and ascends "+hero.Pos);
            Reach(RV(3.8f,5,-5),110,"leave lift");
            MoveTo(hero,RV(28,0,0));Reach(RV(58,0,0),430,"east passage");
            MoveTo(hero,RV(-29,0,40));Reach(RV(33,0,40),840,"north route");
            foreach(float cx in new[]{-38,46})foreach(int sign in new[]{1,-1}){
                float z=(cx<0?11:30)*sign-4.6f;
                MoveTo(hero,RV(cx-5.32f,0,z));Reach(RV(cx+2.74f,3.6f,z),180,"villa floor "+cx+" "+z,.89f);
            }
            Sun18(0,0);MoveTo(hero,RV(-31,0,Semporna18.Shoal(-31)));
            for(int j=0;j<870&&hero.Pos.x<33;j++){
                float x=hero.Pos.x;
                var wish=RV(1,0,Semporna18.Shoal(x+1)-hero.Pos.z);
                hero.Walk(wish.normalized,false,Frame);
            }
            Expect(hero.Pos.x>31&&hero.Pos.y>-.41f,"ebb sandbar crossing "+hero.Pos);
            Sun18(53,53);MoveTo(hero,RV(-6,-1.5f,Semporna18.Shoal(-6)));
            for(int j=0;j<150;j++)hero.Walk(Vector3.right,false,Frame);
            Expect(hero.Pos.x< -7,"flood current opposes shortcut "+hero.Pos);
            MoveTo(hero,RV(-20,-2.57f,-8.8f));Reach(RV(-20,0,-2.7f),205,"shore steps");
            MoveTo(hero,RV(20,-2.57f,18));hero.heat=85;
            for(int n=0;n<50;n++)Walk(hero,Vector3.zero,false,Frame);
            Expect(hero.heat<84,"shallows cool "+hero.heat);
            studioPose=true;StopArrival();fx.Clear();drops.Hide();
            foreach(var a in team)a.model.Root.gameObject.SetActive(false);
            foreach(var c in crates)c.root.gameObject.SetActive(false);
            foreach(var l in items)l.root.gameObject.SetActive(false);
            IEnumerator View(string tag,Vector3 p,Vector3 aim,float time=4,int sky=0){
                clock=time;weather.At(time,p,false,sky,time);Sun18(time,time);Rig18.Tick(time,null);
                world.transform.SetPositionAndRotation(p,Quaternion.LookRotation(aim-p));world.fieldOfView=61;
                yield return Photo("18-"+tag);
            }
            yield return View("deck",RV(-25,3.3f,0),RV(0,5,0));
            yield return View("rig",RV(-25,14,-25),RV(0,4,0));
            yield return View("kapalai",RV(23,8,-25),RV(48,1,-5));
            yield return View("walk",RV(34,2,-17),RV(38,2,9));
            yield return View("ebb",RV(-15,13,-62),RV(6,-1,-39));
            yield return View("flood",RV(-15,13,-62),RV(6,-1,-39),55);
            yield return View("squall",RV(-6,19,28),RV(2,2,0),63,3);
            yield return View("village",RV(-46,2.1f,0),RV(-51,2,-18));
            studioPose=false;
            for(int z=0;z<4;z++){
                Title();mapChoice13=3;rotationOverride=z;LaunchRound();Land();
                int good=0;
                for(int j=0;j<Waves;j++){
                    clock=FirstDrop+Cadence*j+.04f;weather.At(clock,hero.Pos,false);Sun18(clock,clock);UpdateDeliveries();
                    bool Ok(Vector3 p)=>ShoalRoute18.Connected(p)&&!Climate.Outside(p);
                    if(Ok(crates[j].pos))good++;if((j&1)==0&&Ok(crates[Waves+j/2].pos))good++;
                    if(j==5&&Ok(crates[Waves+mythDeck.Length+2].pos))good++;
                    if(j==3&&Ok(crates[Waves+mythDeck.Length+1].pos))good++;
                    if(j==1&&Ok(crates[Waves+mythDeck.Length].pos))good++;
                }
                Expect(good==18,"in-circle drops "+z+" "+good);
            }
            for(int n=0;n<4;n++){
                Title();mapChoice13=n;LaunchRound();AdvanceFlight(.8f);
                Expect(guide18.clip&&score18.clip&&Mathf.Abs(guide18.clip.length-FlightSeconds)<.1f&&Mathf.Abs(score18.clip.length-FlightSeconds)<.1f,"both tracks "+n+" duration "+FlightSeconds);
                Expect(guide18.clip.channels==2&&guide18.clip.frequency==44100&&guide18.clip.samples==Mathf.RoundToInt(44100*FlightSeconds),
                    "stereo guide "+n+" frames "+guide18.clip.samples);
                yield return new WaitForSecondsRealtime(.32f);
                Expect(guide18.isPlaying&&score18.isPlaying&&score18.time>.03f&&
                    Mathf.Abs(guide18.time-score18.time)<.07f,"native stems in sync "+n+" "+guide18.time+" / "+score18.time);
                Pause();
                float head=score18.time;
                yield return new WaitForSecondsRealtime(.11f);
                Expect(!guide18.isPlaying&&!score18.isPlaying&&Mathf.Abs(head-score18.time)<.05f,"audio paused "+n);
                Pause();
                yield return new WaitForSecondsRealtime(.17f);
                Expect(guide18.time>head+.04f&&score18.time>head+.04f&&Mathf.Abs(guide18.time-score18.time)<.07f,"audio resumed "+n);
                Land();
                Expect(!flying&&!guide18.isPlaying&&!score18.isPlaying&&clock==0&&streetActive,"skip clean "+n);
            }
            Title();Range();WaitSteps(4);
            Expect(practice&&!shoal18&&!Semporna18.Active&&Shader.GetGlobalVector("_Tide18").x==0,"practice is independent");
            Debug.Log("SHOAL18 DONE errors="+errors);Application.Quit(errors);
        }
        IEnumerator TravelFilm18(){
            yield return null;
            int num=0;
            foreach(int map in new[]{3,0,1,2}){
                var dir=Path.Combine(folder,"Film18-"+map);Directory.CreateDirectory(dir);
                Title();Zh=true;fps=false;mapChoice13=map;ChooseCast(1,false);rotationOverride=0;
                Challenge.Select(1);Time.captureFramerate=30;
                LaunchRound();
                var eof=new WaitForEndOfFrame();
                int n=Mathf.RoundToInt(30*FlightSeconds);
                for(int j=0;j<n;j++){
                    if(j>0){AdvanceFlight(Frame);AdvanceFlight(Frame);}
                    yield return eof;
                    var tex=TakeFrame();File.WriteAllBytes(Path.Combine(dir,j.ToString("D4")+".jpg"),tex.EncodeToJPG(92));Destroy(tex);num++;
                }
                Land();Time.captureFramerate=0;
                Debug.Log("INTRO18 map="+map+" frames="+n);
            }
            Debug.Log("TRAVEL18 DONE frames="+num);Application.Quit(errors);
        }
    }
}
