using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator MelakaChecks13()
        {
            yield return new WaitForSecondsRealtime(.28f);
            Zh=true;fps=false;Challenge.Select(1);
            Title();mapChoice13=1;
            var cityPlan=districtPlan;
            for(int i=0;i<82;i++)LobbyIdle(Frame);
            Expect(phase==Phase.Title&&!flying&&!melaka13&&!MelakaRoute13.Active,
                "map choice waits for launch");
            yield return Photo("map-lobby");

            LaunchRound();
            Expect(flying&&melaka13&&MelakaRoute13.Active&&!streetActive,"Melaka opens with aerial");
            if(!melaka13)
            {
                Debug.Log("MELAKA13 DONE errors="+errors);Application.Quit(errors);yield break;
            }
            int clipped=0;var start=hero.Pos;
            for(int n=0;flying&&n<Mathf.CeilToInt(FlightSeconds/Frame)+4;n++){
                AdvanceFlight(Frame);
                if(Physics.CheckSphere(world.transform.position,.075f,Arena,QueryTriggerInteraction.Ignore))clipped++;
                if(n==45)yield return Photo("map-arrive");
            }
            Expect(clipped==0,"flyover clearance, blocked frames "+clipped);
            Expect(!flying&&streetActive&&phase==Phase.Fight&&clock==0&&!hero.armed&&left==16&&
                hero.Pos==start&&Vector3.Distance(start,new Vector3(0,0,-27))<.12f,
                "landing hands control back on Jonker Walk, clock and spawns held "+hero.Pos);
            CheckMelakaRoutes13();
            int badBench=0;
            foreach(var b in DistrictBenches)if(!MelakaRoute13.Free(b,.56f)||!Physics.Raycast(b+Vector3.up*.24f,Vector3.down,.54f,1)){
                Debug.Log("MELAKA blocked bench "+b);badBench++;
            }
            Expect(badBench==0,"accessible mod stations "+(DistrictBenches.Length-badBench));
            Expect(drops.points.Count>=20,"clear replenishment sites "+drops.points.Count);
            int upstairs=0,terrace=0;
            foreach(var pad in weaponPads){
                if(pad.pos.y>3&&pad.pos.z<0&&pad.pos.y<5)upstairs++;
                if(pad.pos.y>7)terrace++;
            }
            Expect(upstairs>=2&&terrace>=4,"upstairs weapons "+upstairs+" terrace "+terrace);
            
            Expect(districtPlan!=cityPlan&&districtPlan&&districtPlan.IsCreated(),
                "new district uses its own survey texture");
            WaitSteps(15);
            yield return Photo("map-start");
            qaMap=true;yield return Photo("map-radar");qaMap=false;
            var first=items[0];
            for(int i=0;i<108&&!hero.armed;i++)Tick(Frame,Vector3.forward,false,false);
            Expect(hero.armed&&!first.available&&hero.WeaponId(hero.weapon)==first.id&&hero.Grade(hero.weapon)==1,
                "walk from gate to first common firearm "+hero.Pos+" pad "+first.pos);

            // Keep the combat clock stopped and other runners off this test path.
            // Only the start of each independent traversal is placed by the harness.
            foreach(var a in team)if(a!=hero)a.body.enabled=false;
            CheckMelakaWalk13();
            foreach(var a in team)if(a!=hero)a.body.enabled=a.alive;
            Physics.SyncTransforms();

            // Let normal match code dispatch, drop and move the cargo, including
            // all the intervening AI, collision and weather ticks.
            MoveTo(hero,new Vector3(21,7.2f,-18));
            while(clock<FirstDrop-.04f)Tick(Frame,Vector3.zero,false,false);
            Expect(dispatched==0&&ferryBox13[0]==null,"no premature cargo");
            WaitSteps(6);
            var box=ferryBox13[0];
            Expect(box!=null&&box.Live&&!box.grounded&&box.mythic>0&&box.parachute.gameObject.activeSelf,
                "first mythic is airborne over the ferry");
            int drift=0;
            while(clock<10f){
                Tick(Frame,Vector3.zero,false,false);
                if(box!=null&&Vector3.Distance(box.pos,FerryPoint13(0))>.03f)drift++;
            }
            int armed=0;foreach(var a in team)if(a!=hero&&a.armed)armed++;
            Debug.Log("MELAKA13 rivals armed at 10 seconds="+armed);
            Expect(box!=null&&box.grounded&&box.Live&&drift==0&&box.mythic>0,
                "crate reaches deck without drift, detached frames "+drift);
            if(box!=null&&box.grounded&&hero.alive)
            {
                int prize=box.mythic;
                MoveTo(hero,new Vector3(10,0,-5.5f));
                yaw=0;pitch=-9;
                for(int n=0;n<90&&hero.Pos.z< -1.38f;n++)Tick(Frame,Vector3.forward,false,false);
                WaitSteps(18);
                var at=hero.Pos;
                var initial=at-FerryPoint13(0);
                Expect(Mathf.Abs(initial.z)<1.4f&&Mathf.Abs(initial.x)<1.1f&&hero.Pos.y>-.08f&&nearMyth==box,
                    "south jetty to deck "+hero.Pos);
                // Keep the normal combat test. Record incoming fire independently
                // so a real hit can be distinguished from platform slippage.
                float previousHit=lastPlayerHit;
                for(int frame=0;frame<84;frame++){
                    var relative=hero.Pos-FerryPoint13(0);
                    Tick(Frame,Vector3.zero,false,false);
                    var driftThisFrame=(hero.Pos-FerryPoint13(0))-relative;
                    if(lastPlayerHit!=previousHit||driftThisFrame.sqrMagnitude>.000016f)
                        Debug.Log("MELAKA transit at "+clock+" last hit "+lastPlayerHit+" shift "+driftThisFrame.ToString("F4")+" velocity "+hero.velocity+" grounded="+hero.grounded);
                    previousHit=lastPlayerHit;
                }
                yield return Photo("map-ferry");
                var offset=hero.Pos-FerryPoint13(0);
                Expect(hero.grounded&&Mathf.Abs(hero.Pos.x-at.x)>.65f&&
                    Vector3.Distance(offset,initial)<.12f&&nearMyth==box,
                    "rider and open prompt stay on moving deck "+offset);
                Expect(ClaimMythic(box,hero)&&!box.Live&&hero.WeaponId(hero.weapon)==prize&&
                    hero.Grade(hero.weapon)==6&&!ClaimMythic(box,hero),"claim ferry mythic exactly once "+prize);
            }
            else Expect(false,"ferry test requires a live player and a landed crate");

            LightMelaka13(150);
            Expect(dusk13>.95f&&Shader.GetGlobalVector("_Melaka13").y>.95f,
                "night lighting and lantern material share the same fade");
            LightMelaka13(clock);
            yield return Album13();
            // Fast-forward dispatch boundaries without simulating unrelated duels.
            int valid=0;
            for(int i=1;i<Waves;i++){
                clock=FirstDrop+i*Cadence+.01f;
                weather.At(clock,hero.Pos,false);
                TickRiver13(Frame);UpdateDeliveries();
                if(i==2)Expect((crates[Waves+1].pos-RV(0,0,17)).sqrMagnitude<.01f,"second mythic over square");
                if(i==4)Expect(ferryBox13[1]!=null&&ferryBox13[1].pos==FerryPoint13(1),"third mythic over west boat");
                if(dispatched==i+1&&MelakaRoute13.Connected(crates[i].pos)&&!Climate.Outside(crates[i].pos))valid++;
            }
            Expect(valid==Waves-1,"remaining drops on accessible land inside ring "+valid);
            for(int i=0;i<4;i++){
                rotationOverride=i;LaunchRound();Land();
                weather.At(290,hero.Pos,false);
                Expect(MelakaRoute13.Connected(Climate.Center)&&Climate.Radius==11,"reachable final zone "+Climate.Center);
            }
            rotationOverride=-1;
            

            Title();mapChoice13=0;LaunchRound();Land();WaitSteps(3);
            Expect(!melaka13&&!MelakaRoute13.Active&&!practice&&!flying&&streetActive&&
                Mathf.Abs(hero.Pos.z+11)<.2f&&items[0].pos==originalPads[0]&&!HasMythic(hero),
                "return to Twin Towers resets route graph, loot and inventory");
            Expect(districtPlan==cityPlan&&Shader.GetGlobalVector("_Melaka13")==Vector4.zero&&
                ferryBox13[0]==null&&!ferry13[0].gameObject.activeInHierarchy,
                "Kuala Lumpur restores original survey, clears ferry and harbor lighting");
            Title();mapChoice13=1;Range();WaitSteps(3);
            Expect(practice&&!flying&&!melaka13&&!MelakaRoute13.Active&&left==4&&hero.Owns(1),
                "training stays in range even with Melaka selected");
            Title();mapChoice13=3;CycleMap13();
            Expect(mapChoice13==4,"random follows Semporna");
            int[] draws=new int[4];
            for(int n=0;n<96;n++)draws[ChooseMap13()]++;
            Expect(System.Array.TrueForAll(draws,k=>k>0),"all maps drawn "+string.Join("/",draws));
            LaunchRound();Land();WaitSteps(3);
            var spawn=shoal18?Semporna18.Start:island16?IslandRoute16.Start:RV(0,0,melaka13?-27:-11);
            Expect(!flying&&streetActive&&!practice&&melaka13==MelakaRoute13.Active&&
                island16==IslandRoute16.Active&&shoal18==Semporna18.Active&&
                (hero.Pos-spawn).magnitude<.2f,"random deployment uses matching routes and spawn");
            CycleMap13();Expect(mapChoice13==0,"map cycle wraps");
            Title();
            Debug.Log("MELAKA13 DONE errors="+errors);
            Application.Quit(errors);
        }

        void CheckMelakaRoutes13()
        {
            var lanes=MelakaRoute13.Lanes;
            Expect(lanes.Count>500&&lanes.TrueForAll(MelakaRoute13.OnLand)&&
                lanes.Exists(p=>p.z < -45)&&lanes.Exists(p=>p.z>45),
                "dry connected route graph across both banks "+lanes.Count);
            foreach(int x in new[]{-27,0,27})
                Expect(MelakaRoute13.Connected(new Vector3(x,0,0)),"bridge route "+x);
            var unique=new HashSet<int>();
            foreach(var item in weaponPads)if(item.available&&item.pos==item.root.position)unique.Add(item.id);
            Expect(unique.Count==84,"84 active weapons in the district, unique count "+unique.Count);
            var starts=new HashSet<Vector3>();var guns=new HashSet<Vector3>();
            for(int i=0;i<15;i++)
            {
                var spawn=MelakaRoute13.spawn[i];var gun=MelakaRoute13.guns[i];
                var pad=weaponPads.Find(p=>(p.pos-gun).sqrMagnitude<.01f);
                Expect(starts.Add(spawn)&&guns.Add(gun)&&MelakaRoute13.Connected(spawn)&&
                    MelakaRoute13.Connected(gun)&&Vector3.Distance(team[i+1].Pos,spawn)<.12f&&
                    pad!=null&&pad.available&&!Arsenal.IsThrow(pad.id),
                    "rival "+(i+1)+" starts "+spawn+" firearm "+gun);
            }
        }

        void CheckMelakaWalk13()
        {
            void Stop(){
                for(int n=0;n<18;n++)hero.Walk(Vector3.zero,false,Frame);
            }
            void StartAt(Vector3 p){MoveTo(hero,p);Stop();}
            void WalkTo(Vector3 p,string path,bool jump=false){
                var delta=p-hero.Pos;delta.y=0;
                var dir=delta.normalized;bool queued=false,airborne=false;
                for(int n=0;n<310&&Vector3.Dot(p-hero.Pos,dir)>.35f;n++){
                    if(jump&&!queued&&hero.Pos.x>=15.35f){hero.QueueJump();queued=true;}
                    hero.Walk(dir,false,Frame);
                    if(queued&&!hero.grounded&&hero.Pos.y>7.95f)airborne=true;
                }
                Stop();
                Expect(hero.grounded&&(!jump||airborne)&&Vector3.Distance(p,hero.Pos)<.56f,
                    path+" reached "+hero.Pos+" expected "+p);
            }
            StartAt(new Vector3(9,0,-23.8f));
            WalkTo(new Vector3(9,3.6f,-11.65f),"Nyonya House upper floor");
            Expect(Climate.Inside(hero.Pos),"upstairs is sheltered");
            WalkTo(new Vector3(13,3.6f,-11.65f),"turn on upper landing");
            WalkTo(new Vector3(13,7.2f,-20.3f),"second stair to roof");
            Expect(!Climate.Inside(hero.Pos),"terrace exposed to weather");
            WalkTo(new Vector3(21,7.2f,-20.3f),"running jump across roof gap",true);
            foreach(float x in new[]{-27f,0f,27f}){
                StartAt(new Vector3(x,0,-6.8f));
                WalkTo(new Vector3(x,0,6.8f),"bridge crossing "+x);
            }
            StartAt(new Vector3(10,0,23));
            WalkTo(new Vector3(10,0,31.5f),"church central aisle");
            Expect(Climate.Inside(hero.Pos),"church is sheltered");
            WalkTo(new Vector3(10,0,39.25f),"church rear exit");
            foreach(float x in new[]{-4f,14f}){
                StartAt(new Vector3(x,0,39.45f));
                WalkTo(new Vector3(x,6,54.35f),"hill ascent "+x);
            }
        }
    }
}
