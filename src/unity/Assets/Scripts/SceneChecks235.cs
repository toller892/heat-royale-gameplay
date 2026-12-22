using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void ContactChecks235(int map){
            Physics.SyncTransforms();
            int crateCount=0,unsupported=0,penetrating=0;
            foreach(var c in covers)if(c.kind==CoverKind.Crate){
                crateCount++;
                var box=c.box;
                var center=box.transform.TransformPoint(box.center);
                var half=Vector3.Scale(box.transform.lossyScale,box.size)*.5f;
                if(!Physics.Raycast(center+Vector3.down*(half.y-.026f),Vector3.down,.115f,Arena,QueryTriggerInteraction.Ignore)){
                    unsupported++;Debug.Log("SUPPORT map="+map+" at "+center);
                }
                foreach(var other in Physics.OverlapBox(center,half-Vector3.one*.045f,box.transform.rotation,Arena,QueryTriggerInteraction.Ignore)){
                    if(other==box||other.transform.IsChildOf(c.root))continue;
                    if(Physics.ComputePenetration(box,box.transform.position,box.transform.rotation,
                         other,other.transform.position,other.transform.rotation,out var axis,out var amount)&&amount>.055f){
                        penetrating++;Debug.Log("OVERLAP map="+map+" at "+center+" with "+other.name+" depth "+amount+" axis "+axis);
                    }
                }
            }
            Debug.Log("CRATES map="+map+" checked="+crateCount+" support issues="+unsupported+" overlap="+penetrating);
            Expect(unsupported==0&&penetrating==0,"crate support and clearance map="+map);
            if(map==0){
                foreach(int s in new[]{-1,1}){
                    Expect(!Physics.CheckCapsule(RV(s*18,.52f,-9),RV(s*18,1.5f,-9),.4f,Arena),"crossing clear "+s);
                    Expect(Physics.CheckSphere(RV(s*13.43f,1,-9),.2f,Arena),"palm stem "+s);
                }
            }
            if(map==3){
                int joins=0,issues=0;
                void Walkway(Vector3 p){
                    joins++;
                    if(!Physics.Raycast(p+Vector3.up*.24f,Vector3.down,out var hit,.32f,Arena)||
                        Mathf.Abs(hit.point.y)>.015f||Physics.CheckCapsule(p+Vector3.up*.45f,p+Vector3.up*1.46f,.38f,Arena)){
                        issues++;Debug.Log("DECK contact "+p);
                    }
                }
                for(int n=0;n<12;n++)Walkway(RV(0,0,36.06f+n*.08f));
                foreach(int z in new[]{-40,-20,0,20,40})
                    foreach(float x in new[]{37.5f,54.5f})
                        for(int n=0;n<12;n++)Walkway(RV(x-.44f+n*.08f,0,z));
                Expect(issues==0,"pier joints "+joins+" issues="+issues);
            }
            if(map==0)return;
            if(map==1){
                // Full out-and-back transit. Use the actual motor on each pier's
                // ferry without any AI weapon impulses. Check every tick.
                for(int boat=0;boat<2;boat++){
                    clock=0;TickRiver13(0);Physics.SyncTransforms();
                    MoveTo(hero,FerryPoint13(boat)+RV(.57f,0,-1.02f));
                    for(int n=0;n<15;n++)hero.Walk(Vector3.zero,false,Frame);
                    var initial=hero.Pos-FerryPoint13(boat);
                    float slip=0;
                    int lifted=0;
                    for(int n=1;n<=960;n++){
                        clock=n/60f;TickRiver13(1/60f);
                        hero.Walk(Vector3.zero,false,1/60f);
                        if(!hero.grounded)lifted++;
                        slip=Mathf.Max(slip,Vector3.Distance(hero.Pos-FerryPoint13(boat),initial));
                    }
                    Expect(slip<.015f&&lifted==0,"full ferry circuit "+boat+" max slip (m)="+slip+" lost grounding="+lifted);
                }
                MoveTo(hero,RV(0,0,-27));
            }
            PrepareFalls();
            int errorsHere=0;
            for(int frame=0;frame<36;frame++){
                clock=(map==2?7.2f:4.2f)+frame/60f;
                if(map==1)TickRiver13(1/60f);
                if(map==2)MoveCable16(clock,false);
                if(map==3)Rig18.Tick(clock,null);
                SampleSurfaces();
                for(int k=1;k<=2;k++){
                    MoveSurfaces(k*.5f);
                    fallPhysics.Simulate(1/120f);
                }
                foreach(var s in movingSurfaces)if(s.shape.enabled!=s.source.enabled||
                    Vector3.Distance(s.body.position,s.source.transform.TransformPoint(s.source.center))>.0025f)errorsHere++;
            }
            Expect(movingSurfaces.Count>0&&errorsHere==0,"map="+map+" moving collision shapes="+movingSurfaces.Count+" missed targets="+errorsHere);
        }

        // Replay the same landmarks with matched camera, time, tide and rain.
        IEnumerator SceneChecks235(){
            yield return null;
            bakingMaps221=studioPose=true;fps=false;rotationOverride=0;
            for(int i=0;i<4;i++){
                Title();mapChoice13=i;LaunchRound();StopIntro18();Land();StopArrival();
                studioPose=true;hands.enabled=false;streetActive=opening=false;
                lens.aerial=lens.entry=lens.focus=lens.rain=0;
                fx.Clear();drops.Hide();
                foreach(var a in team)a.model.Root.gameObject.SetActive(false);
                foreach(var l in items)l.root.gameObject.SetActive(false);
                foreach(var c in crates)c.root.gameObject.SetActive(false);
                ContactChecks235(i);
                IEnumerator FrameAt(string key,Vector3 p,Vector3 aim,float t=10,int sky=0,float fov=62){
                    clock=t;weather.At(t,p,false,sky,t);lens.rain=weather.rain;
                    if(i==0) ShowHorizon(1);
                    if(i==1){LightMelaka13(t);TickRiver13(0);}
                    if(i==2){Sky16(t);TickCable16(0);}
                    if(i==3){Sun18(t,t);Rig18.Tick(t,null);}
                    world.transform.SetPositionAndRotation(p,Quaternion.LookRotation(aim-p));world.fieldOfView=fov;
                    yield return null;
                    yield return Photo("scene-"+i+"-"+key);
                }
                switch(i){
                    case 0:
                        yield return FrameAt("street",RV(-3,1.65f,-12),RV(1,2.25f,1));
                        yield return FrameAt("shop",RV(-2,1.65f,-2),RV(1,1.4f,5));
                        yield return FrameAt("corner",RV(14,1.7f,-14),RV(24,2.1f,2));
                        yield return FrameAt("towers",RV(-16,17,-20),RV(0,17,45),12,0,49);
                        yield return FrameAt("inside",RV(1,1.65f,1.1f),RV(1,1.38f,-6),30,3);
                        yield return FrameAt("rain",RV(-3,1.65f,-12),RV(1,2.25f,1),30,3);
                        break;
                    case 1:
                        yield return FrameAt("square",RV(4.2f,2.35f,6.1f),RV(-4,4.55f,20),23);
                        yield return FrameAt("river",RV(-5.7f,1.4f,-3.1f),RV(-16,1,1),33);
                        yield return FrameAt("lane",RV(-.7f,1.7f,-29),RV(0,3,-8),94);
                        yield return FrameAt("bank",RV(-13,.58f,1.95f),RV(-21,.37f,5.25f),46);
                        yield return FrameAt("wetquay",RV(-11,1.6f,-6.95f),RV(-18,.6f,-2),34,3);
                        yield return FrameAt("night",RV(-5.7f,1.4f,-3.1f),RV(-16,1,1),168,3);
                        break;
                    case 2:
                        yield return FrameAt("bridge",RV(-37,18,-13),RV(1,15,8),41);
                        yield return FrameAt("deck",RV(-13,15.65f,6.4f),RV(14,15.2f,6),40);
                        yield return FrameAt("falls",RV(8,3,17),RV(0,4,35),12);
                        yield return FrameAt("cable",CablePoint16(0,11)+RV(.3f,1.55f,.35f),CablePoint16(0,11)+RV(2,1,-3.5f),11,3);
                        yield return FrameAt("station",RV(-50,16,-18),RV(-46,16,-28),10);
                        yield return FrameAt("forest",RV(-14,1.7f,7),RV(3,8,31),18);
                        break;
                    case 3:
                        yield return FrameAt("dive",RV(-25,2.7f,0),RV(0,4,0));
                        yield return FrameAt("walk",RV(34,1.7f,-17),RV(38,1.3f,9));
                        yield return FrameAt("join",RV(2.2f,1.65f,35.8f),RV(.1f,0,40));
                        yield return FrameAt("village",RV(-46,1.7f,0),RV(-51,2,-18));
                        yield return FrameAt("beach",RV(-31,1.64f,-13),RV(-18,-1,-29));
                        yield return FrameAt("waterline",RV(-20,-.36f,-6),RV(-26,-.87f,-2.44f),52);
                        yield return FrameAt("monsoon",RV(45,1.65f,-10),RV(32,.9f,-10),30,3);
                        yield return FrameAt("high",RV(23,8,-25),RV(48,1,-5),55);
                        break;
                }
                studioPose=false;
            }
            bakingMaps221=false;
            Title();SwitchMap13(0);
            Debug.Log("SCENE235 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
