using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void Obtain10(int id,int rank,bool firstPerson=true)
        {
            fps=firstPerson;
            if(id>84)
            {
                PracticeCrate(id);WaitSteps(96);
                Expect(ClaimMythic(trialDrop,hero),"open inspection crate "+id);
            }
            else
            {
                Range();EquipTestGun(id,rank);
            }
            WaitSteps(50);announceUntil=0;
        }
        void Until10(float u)
        {
            int n=Mathf.RoundToInt((examDuration*u-examSeconds)/Frame);
            WaitSteps(n);
        }
        IEnumerator CatalogChecks10()
        {
            fps=true;Range();
            int shown=0,held=0,activeHands=0;
            var variants=new HashSet<string>();
            var stage=new WaitForEndOfFrame();
            foreach(int id in System.Linq.Enumerable.Range(1,Arsenal.Total))
            {
                var plan=InspectCatalog.Get(id);
                variants.Add(plan.title);
                for(int rank=id<=84?1:6;rank<=(id<=84?5:6);rank++)
                {
                    if(id>84)Obtain10(id,6);
                    else {EquipTestGun(id,rank);WaitSteps(23);}
                    var shell=arms.InspectionItem10;
                    int ammo=hero.Loaded;float temp=team[1].heat;
                    if(rank>=5)
                    {
                        ornaments.sigil10=0;
                        yield return null;yield return stage;
                        float start=ornaments.observed10;
                        bool active=ornaments.sigil10==id&&ornaments.rendered10>0;
                        WaitSteps(10);yield return null;yield return stage;
                        if(active&&ornaments.sigil10==id&&ornaments.rendered10>0&&ornaments.observed10!=start)held++;
                        else Expect(false,"missing persistent motion "+id);
                    }
                    var startPos=shell.position;var startRot=shell.rotation;
                    ToggleExam();
                    bool raised=examining==id&&examGrade==rank;
                    var seconds=InspectCatalog.TimeFor(id,rank);
                    int steps=Mathf.CeilToInt(seconds*20);
                    float distance=0;bool visible=false;
                    for(int j=0;j<steps/2;j++)
                    {
                        Tick(.05f,Vector3.zero,false,false);
                        distance=Mathf.Max(distance,arms.HandTravel11);
                        if(arms.Contact11.HasValue&&j>steps*.27f)
                        {
                            var screen=hands.WorldToViewportPoint(arms.Contact11.Value);
                            if(screen.x>.02f&&screen.x<.98f&&screen.y>.02f&&screen.y<.98f&&screen.z>.035f)visible=true;
                        }
                    }
                    ornaments.sigil10=0;
                    yield return null;yield return stage;
                    bool moved=(startPos-shell.position).magnitude>.055f||Quaternion.Angle(startRot,shell.rotation)>15;
                    bool live=examining==id&&ornaments.sigil10==id&&
                              (rank==6?mythShow.VertexCount>100:ornaments.rendered10>0);
                    for(int j=steps/2;j<steps-1;j++)Tick(.05f,Vector3.zero,false,false);
                    bool still=examining==id;
                    Tick(.05f,Vector3.zero,false,false);Tick(.001f,Vector3.zero,false,false);
                    bool safe=hero.Loaded==ammo&&Mathf.Abs(team[1].heat-temp)<.01f&&hero.shot==0;
                    if(visible&&distance>.047f&&!arms.Contact11.HasValue)activeHands++;
                    else Expect(false,$"Support wrist {id}/{rank}, motion={distance}, visible={visible}, cleared={!arms.Contact11.HasValue}");
                    if(raised&&moved&&live&&still&&examining==0&&safe)shown++;
                    else Expect(false,$"inspect {id}/{rank}: start {raised}, pose {moved}, effects {live}, duration {still}, ended {examining==0}, ammo safe {safe}");
                    EndExam();
                }
            }
            int finishes=Arsenal.Count*5+(Arsenal.Total-Arsenal.Count);
            Expect(variants.Count==Arsenal.Total,Arsenal.Total+" authored inspection profiles");
            Expect(activeHands==finishes,"offhand movement, visible interaction and clear on release "+activeHands+"/"+finishes);
            Expect(shown==finishes,"active animations, timing and ammo for "+shown+"/"+finishes+" finishes");
            Expect(held==Arsenal.Total,"persistent weapon effects on "+held+"/"+Arsenal.Total+" legendary or mythic models");
            Obtain10(3,5);ToggleExam();WaitSteps(135);
            int count=hero.Loaded;WaitSteps(1,true);
            Expect(examining==0&&hero.Loaded==count-1,"fire interrupts in the same frame");
            WaitSteps(75);ToggleExam();WaitSteps(12);Reload(hero,true);WaitSteps(1);
            Expect(examining==0&&hero.Reloading,"reload interrupts inspection");
            Obtain10(86,6);ToggleExam();WaitSteps(25);ClickSight();WaitSteps(19);
            Expect(examining==0&&InScope,"ADS interrupts mythic and raises optic");
            ClearSight();ToggleExam();WaitSteps(18);PickWeapon(2);WaitSteps(2);
            Expect(examining==0&&hero.weapon==2,"swap restores grip");
            ToggleExam();WaitSteps(8);ToggleExam();Expect(examining==0,"second press exits");
            ToggleExam();WaitSteps(9);WaitSteps(1);ChangeCamera();
            Expect(examining==0&&!fps,"camera toggle cancels inspection");
            Begin();ToggleExam();Expect(examining==0,"cannot inspect while unarmed");
            ArmSlot(hero,1,3,5,true);hero.Select(1);WaitSteps(38);
            ToggleExam();WaitSteps(39);clock=14;Heat(hero,team[2],5);
            Expect(examining==0,"incoming heat ends inspection");
            Title();
        }
        IEnumerator KerisCheck19()
        {
            yield return null;
            Zh=true;Title();ChooseCast(1,false);Challenge.Select(1);
            foreach(bool first in new[]{true,false})
            {
                Obtain10(Arsenal.Keris,6,first);
                string view=first?"fps":"tps";
                var actor=first?arms:hero.model;
                var cam=first?hands:world;
                bool selected=hero.IsMelee&&hero.WeaponId(hero.weapon)==Arsenal.Keris;
                Expect(selected,"equipped keris "+view);
                if(!selected)continue;
                yield return Photo("19-keris-"+view+"-ready");
                Expect(ornaments.sigil10==Arsenal.Keris&&ornaments.rendered10>0,"held jade "+view);
                int reserve=hero.Spare;
                float temp=team[1].heat;
                ToggleExam();
                Expect(examining==Arsenal.Keris&&examDuration>10,"long keris inspection "+view);
                if(examining==0)continue;
                float travel=0;
                foreach(int step in new[]{12,23,32,41,52,61,72,82,92})
                {
                    Until10(step*.01f);
                    yield return Photo("19-keris-"+view+"-"+step);
                    travel=Mathf.Max(travel,actor.HandTravel11);
                    if(step==32){
                        var hand=cam.WorldToViewportPoint(actor.Contact11??Vector3.zero);
                        Expect(actor.Contact11.HasValue&&hand.x>0&&hand.y>0&&hand.x<1&&hand.y<1&&hand.z>.035f,
                            "visible trace "+view+" "+hand);
                    }
                    if(step==52||step==61)
                        Expect(mythShow.VertexCount>800,"animated manta "+view+" "+mythShow.VertexCount);
                }
                Until10(1);WaitSteps(3);
                Expect(travel>.048f&&!actor.Contact11.HasValue&&examining==0&&mythShow.VertexCount==0,
                    "inspection finished "+view+" hand excursion "+travel);
                Expect(hero.Spare==reserve&&hero.Loaded==0&&Mathf.Abs(team[1].heat-temp)<.01f,
                    "no ammo or heat effects "+view);
                ToggleExam();Until10(.51f);WaitSteps(1,true);
                Expect(examining==0&&hero.trigger>0&&!actor.Contact11.HasValue&&mythShow.VertexCount==0,
                    "swing clears inspection "+view);
                ToggleExam();
                Expect(examining==0,"cannot inspect during blade windup "+view);
            }
            Debug.Log("KERIS19 DONE errors="+errors);Application.Quit(errors);
        }
        IEnumerator HandsQA11()
        {
            yield return null;
            Zh=true;Title();ChooseCast(1,false);Challenge.Select(1);
            foreach(int id in new[]{85,86,87,88,89,90,3,31,49,84,8,24,1,22,17,33,81,29,76,12,21,82})
            {
                Obtain10(id,id>=85?6:5);ToggleExam();
                foreach(int p in new[]{15,23,31,39,46,51,57,61,66,71,75,81,90})
                {
                    Until10(p*.01f);
                    yield return Photo("11-"+id+"-"+p);
                }
                EndExam();
            }
            foreach(int id in new[]{3,86,87,88,89,90,84})
            {
                Obtain10(id,id>=85?6:5,false);ToggleExam();
                foreach(int p in new[]{33,47,59})
                {
                    Until10(p*.01f);yield return Photo("11-tps-"+id+"-"+p);
                }
                EndExam();
            }
            // Sample contact transitions on the other two animation rigs and
            // a field glove. Fire mid-stunt and ensure no prop survives it.
            foreach(int look in new[]{0,2,7,16})
            {
                Title();ChooseCast(look,false);
                foreach(int id in new[]{22,24,84,85,86,87,88,89,90})
                {
                    Obtain10(id,id>=85?6:5);
                    ToggleExam();Until10(id==86?.495f:id==89?.46f:.39f);
                    bool handled=arms.Contact11.HasValue&&arms.HandTravel11>.035f;
                    if(id==24||id==86||id==89||id==90)yield return Photo("11-glove-"+look+"-"+id);
                    WaitSteps(1,true);WaitSteps(1);
                    Expect(handled&&examining==0&&!arms.Contact11.HasValue&&!hero.model.Contact11.HasValue,
                        $"hand action and release {look}/{id}");
                }
            }
            Debug.Log("HANDS DONE errors="+errors);Application.Quit(errors);
        }
        IEnumerator InspectFilm10()
        {
            yield return null;Zh=true;Title();ChooseCast(1,false);
            string dir=Path.Combine(folder,"film");Directory.CreateDirectory(dir);
            var stage=new WaitForEndOfFrame();
            int number=0;
            foreach(int id in new[]{86,24,87,22,85,84,88,89})
            {
                Obtain10(id,id>=85?6:5);
                float duration=InspectCatalog.TimeFor(id,id>=85?6:5);
                Debug.Log("FILM10 "+id+" stars="+number);
                // Two fixed substeps of the unmodified game clock per frame.
                for(int i=-45;i<Mathf.RoundToInt(duration*30)+9;i++)
                {
                    if(i==0)ToggleExam();
                    WaitSteps(2);
                    yield return stage;
                    var img=TakeFrame();
                    File.WriteAllBytes(Path.Combine(dir,"f"+(number++).ToString("0000")+".jpg"),img.EncodeToJPG(93));Destroy(img);
                }
            }
            Debug.Log("FILM DONE count="+number);Application.Quit();
        }
        IEnumerator InspectQA10()
        {
            yield return null;
            Zh=true;Title();ChooseCast(1,false);Challenge.Select(1);
            foreach(int id in new[]{3,31,49,85,86,87,88,89,84,17})
            {
                Obtain10(id,id>=85?6:5);
                yield return Photo("10-held-"+id);
                WaitSteps(36);yield return Photo("10-carry-"+id);
                ToggleExam();
                Expect(examining==id,"inspection raised "+id);
                foreach(int p in new[]{30,54,73,82})
                {
                    Until10(p*.01f);
                    yield return Photo("10-inspect-"+id+"-"+p);
                }
                EndExam();
            }
            foreach(int id in new[]{3,86,88,84})
            {
                Obtain10(id,id>=85?6:5,false);ToggleExam();Until10(.54f);
                yield return Photo("10-tps-"+id);
                EndExam();
            }
            yield return AnchorChecks10();
            yield return CatalogChecks10();
            Debug.Log("INSPECT DONE errors="+errors);Application.Quit(errors);
        }
    }
}
