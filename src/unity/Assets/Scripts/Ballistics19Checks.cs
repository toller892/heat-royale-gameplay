using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        internal Vector3 FlightHead19(int token)=>wakes[token&127].Back(0);
    }

    public sealed partial class Showdown
    {
        IEnumerator Ballistics19Checks()
        {
            yield return null;
            int families=0;
            for(int id=1;id<=Arsenal.Total;id++)
            {
                var levels=Arsenal.Get(id).levels;
                bool extended=levels[0].reach>levels[0].aiReach;
                if(extended)families++;
                foreach(var tier in levels)
                    Expect(tier.aiReach>0&&tier.reach>=tier.aiReach&&
                        (!extended||Mathf.Approximately(tier.reach,levels[0].reach*(tier.rank>=3&&tier.rank<=5?1.06f:1f))),
                        tier.sku+" range "+tier.reach+" / AI "+tier.aiReach);
            }
            Expect(families==57&&Arsenal.Level(21,1).aiReach==19&&Arsenal.Level(81,1).aiReach==42&&
                Arsenal.Level(86,6).aiReach==90,"57 expanded player ranges, original enemy reach "+families);
            foreach(bool first in new[]{true,false})
            foreach(bool ads in new[]{false,true})
            foreach(int id in new[]{21,81})
            {
                fps=first;Range();EquipTestGun(id,3);WaitSteps(36);
                if(ads){ClickSight();WaitSteps(27);}
                string label=id+(first?" fps":" tps")+(ads?" ads":" hip");
                var visible=first?arms:hero.model;
                float before=team[1].heat;
                var expected=camTarget;
                Fire(hero,Sightline(hero));
                Expect(bolts.Count==1,label+" one projectile");
                if(bolts.Count==0)continue;
                var b=bolts[0];
                float miss=Vector3.Distance(visible.Muzzle,b.start);
                Expect(miss<.0005f&&b.last==b.start&&fx.trails.FlightHead19(b.tail)==b.start,
                    label+" barrel / collision / tracer "+miss);
                Expect(Vector3.Distance(FlightPoint(b,b.focus),expected)<.055f,
                    label+" converges at "+expected+" actual "+FlightPoint(b,b.focus));
                TickFlights(.025f);
                Vector3 position=b.last;
                Expect(fx.trails.FlightHead19(b.tail)==position,label+" swept path matches flight head");
                if(id==21)yield return Photo("19-round-"+(first?"fps":"tps")+(ads?"-aim":"-hip"));
                yaw+=17;CameraPose(Frame);
                Expect(fx.trails.FlightHead19(b.tail)==position,label+" shot stayed in world space");
                WaitSteps(20);
                Expect(team[1].heat>before&&bolts.Count==0,label+" connected after camera turn");
                if(id==21)
                {
                    Vector3 right=visible.Muzzle;
                    Fire(hero,(Chest(team[1])-hero.Eye).normalized);
                    var left=visible.Muzzle;
                    Expect(bolts.Count==1&&bolts[0].start==left&&
                        Vector3.Dot(right-left,world.transform.right)>.03f,label+" distinct second muzzle "+right+" -> "+left);
                }
            }

            // A small obstruction at the physical muzzle is outside the sight
            // ray. Seeing the target over it must not allow firing through it.
            fps=true;Range();EquipTestGun(81,1);WaitSteps(42);
            var eye=hero.Eye;
            var offset=arms.Muzzle-eye;
            var screen=Art.Group(transform,"Muzzle obstruction",eye+.79f*offset);
            var testWall=screen.gameObject.AddComponent<BoxCollider>();
            testWall.size=Vector3.one*.053f;
            Physics.SyncTransforms();
            var direction=(Chest(team[1])-eye).normalized;
            Expect(!Physics.Raycast(eye,direction,6,Arena)&&Physics.Linecast(eye,arms.Muzzle,Arena),
                "near obstruction blocks barrel only");
            Fire(hero,direction);TickFlights(.043f);
            Expect(bolts.Count==0&&team[1].heat==72,"blocked shot hits nearby solid");
            screen.gameObject.SetActive(false);Destroy(screen.gameObject);

            // Keep the test line clear of scenery above the district and
            // advance only projectiles, with stationary real character bodies.
            foreach(int id in new[]{3,10,21,28,30,31,40,41,44,48,49,71,77,81,83,85,86,87,88})
            {
                Range();
                int rank=Arsenal.IsMythic(id)?6:1;
                int slot=Arsenal.Style(id);
                ArmSlot(hero,slot,id,rank,true);hero.Select(slot);
                WaitSteps(36);
                float distance=Arsenal.Level(id,rank).reach-2;
                MoveTo(hero,new Vector3(0,65,-80));
                var target=team[1];
                MoveTo(target,new Vector3(0,65,distance-80));target.heat=38;
                hero.Animate(clock,Frame);target.Animate(clock,Frame);
                yaw=pitch=0;CameraPose(Frame);
                var d=(Chest(target)-hero.Eye).normalized;
                Expect(Trace(new Ray(hero.Eye,d),hero,distance+1,out _,out var t)&&t==target,"unobstructed lane "+id);
                Fire(hero,d);
                for(int n=0;n<96;n++)
                {
                    float step=n%2==0?.05f:1/120f;
                    clock+=step;PulseTick(step);TickFlights(step);
                }
                Expect(target.heat>38&&bolts.Count==0,"HR-"+id+" hit at "+distance+" m, heat "+target.heat);
            }
            Range();EquipTestGun(84,4);WaitSteps(40);
            LobPlan19(hero,Sightline(hero),Arsenal.Level(84,4).reach,out var from,out var end,out var duration);
            Fire(hero,Sightline(hero));
            var lob=fruitPool.Find(b=>b.owner==hero);
            Expect(lob!=null&&lob.start==from&&lob.goal==end&&lob.flight==duration&&
                LobPoint19(from,end,duration,.5f).y>Vector3.Lerp(from,end,.5f).y+.25f,"throw uses its own previewed arc");
            Title();
            Debug.Log("BALLISTICS19 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
