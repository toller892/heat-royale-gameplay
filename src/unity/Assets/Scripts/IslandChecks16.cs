using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator IslandChecks16(){
            yield return null;
            Zh=true;fps=false;Title();mapChoice13=2;ChooseCast(1,false);rotationOverride=0;
            yield return Photo("16-lobby");
            LaunchRound();
            Expect(flying&&island16&&IslandRoute16.Active&&!melaka13,"island choice");
            int clips=0;
            for(int n=0;flying&&n<Mathf.CeilToInt(FlightSeconds/Frame)+4;n++){
                AdvanceFlight(Frame);
                if(Physics.CheckSphere(world.transform.position,.08f,Arena,QueryTriggerInteraction.Ignore)){
                    if(clips++<2)Debug.Log("ISLAND clip "+n+" at "+world.transform.position);
                }
                if(n==4||n==65||n==175||n==260||n==343||n==390)yield return Photo("16-flight"+n);
            }
            Expect(!flying&&clips==0&&clock==0,"flight, intersection samples="+clips);
            Expect(!hero.armed&&Vector3.Distance(hero.Pos,IslandRoute16.Start)<.18f,"unarmed west spawn");
            int pads=0,benches=0;
            foreach(var l in items)if(IslandRoute16.Connected(l.pos)&&MelakaRoute13.Free(l.pos,.4f))pads++;
            foreach(var p in DistrictBenches){
                if(MelakaRoute13.Free(p,.50f)&&IslandRoute16.Connected(p))benches++;else Debug.Log("ISLAND bench "+p);
            }
            Expect(benches==13&&pads==items.Count&&drops.points.Count==34,"benches="+benches+" loot="+pads+"/"+items.Count+" ammo="+drops.points.Count);
            WaitSteps(48);yield return Photo("16-start");qaMap=true;yield return Photo("16-map");qaMap=false;
            for(int n=0;n<100&&!hero.armed;n++)Tick(Frame,Vector3.forward,false,false);
            Expect(hero.armed&&hero.WeaponId(hero.weapon)==items[0].id,"hold W for first gun "+hero.Pos);
            while(clock<6.3f)Tick(Frame,Vector3.zero,false,false);
            var d=crates[Waves];
            Expect(d.Live&&!d.grounded&&d.mythic>0&&Vector3.Distance(d.pos,IslandRoute16.Prize)<.1f,"bridge delivery");
            while(clock<10.1f)Tick(Frame,Vector3.zero,false,false);
            int k=0;
            foreach(var a in team)if(a!=hero&&a.armed)k++;
            Expect(k>=13,"armed rivals="+k);
            MoveTo(hero,RV(0,0,8));Expect(!ClaimMythic(d,hero),"no claim through deck");
            MoveTo(hero,IslandRoute16.Arc(-10));yaw=84;pitch=-2;CameraPose(.01f);
            yield return Photo("16-crate");
            MoveTo(hero,IslandRoute16.Prize-Vector3.right*1.7f);
            Expect(ClaimMythic(d,hero)&&hero.Grade(hero.weapon)==6,"open central mythic");
            MoveTo(hero,RV(0,0,29));hero.heat=92;
            for(int n=0;n<60;n++)Walk(hero,Vector3.zero,false,Frame);
            Expect(hero.heat<90&&hero.heat>86,"waterfall cooling "+hero.heat);
            foreach(var a in team)if(a!=hero)a.body.enabled=false;
            void Run(Vector3 goal,int count){
                for(int n=0;n<count;n++){
                    var dir=RivalRoute.Flat(goal-hero.Pos);if(dir.magnitude<.28f)break;
                    hero.Walk(dir.normalized,false,Frame);
                }
            }
            MoveTo(hero,RV(-55,14,-19));Run(RV(-44,14,-10),240);
            for(int x=-40;x<=44;x+=4)Run(IslandRoute16.Arc(x),70);
            Expect(Vector3.Distance(hero.Pos,IslandRoute16.Arc(44))<.68f&&IslandRoute16.Connected(IslandRoute16.Prize),"cross span "+hero.Pos);
            MoveTo(hero,RV(-48,14,29));Run(RV(48,14,29),1300);
            Expect(Vector3.Distance(hero.Pos,RV(48,14,29))<.68f,"cross lower trail "+hero.Pos);
            clock=0;ResetCable16();MoveTo(hero,RV(-48,14,-26.1f));Run(Car16(0),110);
            Expect(Vector3.Distance(hero.Pos,Car16(0))<.68f,"walk into cabin "+hero.Pos);
            ArmSlot(hero,1,83,3,true);hero.Select(1);hero.reload=hero.sip=0;
            for(int n=0;n<1110;n++){
                clock+=Frame;TickCable16(Frame);hero.Walk(Vector3.zero,false,Frame);
                if(n==708){fps=true;RefreshView();yaw=0;pitch=0;arms.Equip(hero.weapon);arms.Drive(hero);for(int j=0;j<28;j++)arms.Pose(clock+Frame*j,Frame,0,true,0,0,0,0,hero.heat);
                    CameraPose(Frame);yield return Photo("16-onboard");ClickSight();
                    AdvanceSight(.32f);CameraPose(.12f);Expect(aiming&&zoom>.98f&&InScope,"cabin click sight");
                    int before=hero.Loaded;hero.trigger=0;Fire(hero,world.transform.forward);
                    Expect(hero.Loaded==before-1&&hero.shot>.9f&&!Physics.Raycast(hero.Eye,Vector3.forward,3,Arena),"fired from moving cabin through open view");
                    ClickSight();AdvanceSight(.32f);Expect(!aiming&&zoom<.02f,"release sight");}
            }
            Expect((hero.Pos-Car16(0)).magnitude<1.55f&&hero.Pos.x>41,"ride to east "+hero.Pos+" car "+Car16(0));
            Run(RV(48,14,-26.1f),110);
            Expect(hero.Pos.x>=47,"exit on east "+hero.Pos);
            fps=false;RefreshView();
            studioPose=true;hero.model.Root.gameObject.SetActive(false);
            fx.Clear(); // End the scope test before the scenic camera pass.
            foreach(var c in crates)c.root.gameObject.SetActive(false);
            foreach(var item in items)item.root.gameObject.SetActive(false);
            foreach(var agent in team)agent.model.Root.gameObject.SetActive(false);
            drops.Hide();
            IEnumerator View(string key,Vector3 eye,Vector3 aim,float time,int sky=0,float fov=58){
                clock=time;weather.At(time,eye,false,sky,time);Sky16(time);TickCable16(0);
                world.transform.SetPositionAndRotation(eye,Quaternion.LookRotation(aim-eye));world.fieldOfView=fov;
                yield return Photo("16-"+key);
            }
            yield return View("bridge",RV(-40,36,-62),RV(1,16,0),11);
            yield return View("mist",RV(-35,20,1),RV(22,15,5),41);
            yield return View("falls",RV(8,4,17),RV(0,4,35),12);
            yield return View("station",RV(-50,16,-18),RV(-46,16,-28),10);
            yield return View("cable",RV(15,19,-43),RV(-4,14,-26),11.9f);
            yield return View("jungle",RV(6,3,-46),RV(3,8,-1),52);
            yield return View("dawn",RV(-25,16,-3),RV(10,29,34),7);
            yield return View("shafts",RV(-9,2,-17),RV(21,12,16),4);
            yield return View("grove",RV(-13,4,-48),RV(8,12,-22),13);
            yield return View("understory",RV(-13,1.65f,-32),RV(5,8,-9),12);
            yield return View("rainforest",RV(-14,1.7f,7),RV(3,8,31),18);
            yield return View("summit",RV(-36,20,-8),RV(1,15,9),128);
            yield return View("storm",RV(48,16,-14),RV(10,16,7),23,3);
            studioPose=false;
            foreach(var a in team)if(a!=hero)a.body.enabled=a.alive;
            for(int i=0;i<4;i++){
                weather.SetPlan(i,i);weather.At(290,hero.Pos,false);
                Expect(!Climate.Outside(IslandRoute16.Lane(Climate.Center,3)),"final access "+i);
            }
            for(int i=0;i<4;i++){
                Title();mapChoice13=2;rotationOverride=i;LaunchRound();Land();
                int delivered=0;
                for(int j=0;j<Waves;j++){
                    clock=FirstDrop+Cadence*j+.04f;weather.At(clock,hero.Pos,false);
                    TickCable16(0);UpdateDeliveries();
                    var c=crates[j];
                    if(IslandRoute16.Connected(c.pos)&&!Climate.Outside(c.pos))delivered++;
                    if((j&1)==0){
                        var m=crates[Waves+j/2];
                        if(IslandRoute16.Connected(m.pos)&&!Climate.Outside(m.pos))delivered++;
                    }
                }
                Expect(delivered==Waves+(Waves+1)/2,"district "+i+" reachable in-circle deliveries "+delivered);
            }
            Title();mapChoice13=2;LaunchRound();Land();WaitSteps(3);
            Expect(Car16(0).x< -42&&Car16(1).x>42,"skip restores both cars");
            for(int i=0;i<2;i++){
                int other=i==0?1:0;
                MoveTo(hero,Car16(other));clock=0;
                for(int n=0;n<1100;n++){clock+=Frame;TickCable16(Frame);hero.Walk(Vector3.zero,false,Frame);}
                Expect((hero.Pos-Car16(other)).magnitude<1.7f,"cabin repeat "+other);
                ResetCable16();
            }
            Title();mapChoice13=1;LaunchRound();Land();WaitSteps(3);
            Expect(melaka13&&!island16&&Mathf.Abs(hero.Pos.z+27)<.1f,"switch to harbor");
            Title();mapChoice13=0;LaunchRound();Land();WaitSteps(3);
            Expect(!melaka13&&!island16&&Mathf.Abs(hero.Pos.z+11)<.1f,"switch to towers");
            Title();mapChoice13=2;LaunchRound();Land();WaitSteps(3);
            Expect(island16&&Mathf.Abs(hero.Pos.x+55)<.1f&&!hero.armed,"island replay");
            Title();Range();WaitSteps(3);
            Expect(practice&&!island16,"independent practice");
            Debug.Log("ISLAND16 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
