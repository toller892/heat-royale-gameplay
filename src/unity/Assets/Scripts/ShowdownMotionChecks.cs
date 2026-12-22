using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckMotion(bool solo)
        {
            if(solo)yield return new WaitForSecondsRealtime(.22f);
            Title();ChooseCast(1);fps=false;
            yield return Photo("newLobby");
            Begin();WaitSteps(10);
            var locations=drops.points.ConvertAll(b=>b.pos);
            bool valid=locations.Count==34;
            for(int i=0;i<locations.Count;i++){
                for(int j=0;j<i;j++)valid &= Vector3.Distance(locations[i],locations[j])>4.9f;
                valid &= Physics.Raycast(locations[i]+Vector3.up*.28f,Vector3.down,.39f,1);
            }
            Debug.Log("KOPI SUPPLIES "+string.Join(" ",locations));
            Expect(valid&&locations.Exists(p=>p.y>3),"34 spaced cases with floors including gallery");
            // Match the training gun that the 12-round assertions below use.
            // A random arsenal pickup has a variable magazine size.
            Begin();weaponPads[0].Stock(81,1);WaitSteps(10);
            int fresh=0;
            for(int i=0;i<Mathf.Min(drops.points.Count,locations.Count);i++)
                if(drops.points[i].pos!=locations[i])fresh++;
            Expect(fresh>=8,"new supply layout, changed "+fresh);
            Tick(Frame,Vector3.forward,false,false);float start=hero.velocity.z;
            for(int i=0;i<15;i++)Tick(Frame,Vector3.forward,false,false);
            Expect(start>0&&start<1.5f&&hero.velocity.z>5.4f,"physical acceleration");
            yield return Photo("jog");
            hero.QueueJump();
            float apex=0;int jumps=0;bool contact=false;
            for(int i=0;i<44;i++)
            {
                if(i==9)hero.QueueJump();
                Tick(Frame,Vector3.forward,false,false);
                if(hero.jumped)jumps++;
                if(hero.landed)contact=true;
                apex=Mathf.Max(apex,hero.Pos.y);
                if(i==17)yield return Photo("jump");
                if(i==42)yield return Photo("touchdown");
            }
            Expect(contact&&hero.grounded&&hero.impact>.25f&&jumps==1&&apex>1.16f&&apex<1.32f,
                "single ballistic takeoff, no air jump, impact, height="+apex);
            for(int i=0;i<12;i++)Tick(Frame,Vector3.forward,false,false);
            Tick(Frame,Vector3.zero,false,false);
            float brake=hero.velocity.z;
            WaitSteps(14);
            Expect(brake>2&&brake<5.7f && hero.velocity.magnitude<.08f,"braking and rest");
            Expect(hero.weapon==1&&hero.Loaded==12&&hero.Spare==12,"spawn empty then one loaded and one spare");
            yield return Photo("ammunition");
            if(drops.points.Count>0)
            {
                var pack=drops.points[0];
                var delta=pack.pos-hero.Pos;
                yaw=Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg;pitch=-11;WaitSteps(9);
                yield return Photo("case");
                for(int i=0;i<27&&pack.available;i++)Tick(Frame,Vector3.forward,false,false);
                Expect(!pack.available&&hero.Spare==24,"physical contact collects a case");
                yield return Photo("supplied");
                drops.Tick(clock+29.9f);bool early=pack.available;
                drops.Tick(clock+30.1f);
                Expect(!early&&pack.available,"case available again after 30 seconds");
            }
            Range();WaitSteps(10);
            for(int j=0;j<31;j++)Tick(Frame,Vector3.left*.355f,false,false);
            float slow=-hero.velocity.x;
            for(int j=0;j<29;j++)Tick(Frame,Vector3.right,false,false);
            Expect(slow>1.92f&&slow<2.2f&&hero.velocity.x>5.6f,"slow walk into lateral reversal");
            yield return Photo("strafe");
            for(int j=0;j<23;j++)Tick(Frame,Vector3.back,false,false);
            Expect(hero.velocity.z< -5.55f,"reverse direction and retain aim");
            yield return Photo("reverse");
            WaitSteps(21);float rotation=yaw;
            for(int j=0;j<15;j++){yaw+=5;WaitSteps(1);}
            Expect(hero.yawRate>200&&yaw-rotation>70,"turn in place");
            yield return Photo("pivot");
            Range();WaitSteps(4);
            Tick(Frame,Vector3.forward,false,true);
            Expect(hero.dash>.8f&&hero.cooldown>2.9f&&hero.velocity.z>13,"ground dash separate from jump");
            Range();WaitSteps(5);
            // A low test ceiling is scoped to this one collision check.
            var ceiling=new GameObject("QA • temporary low ceiling");
            ceiling.transform.position=hero.Pos+Vector3.up*2.44f;
            ceiling.AddComponent<BoxCollider>().size=new Vector3(3,.2f,3);
            Physics.SyncTransforms();
            hero.QueueJump();float limited=0;
            for(int i=0;i<52;i++){WaitSteps(1);limited=Mathf.Max(limited,hero.Pos.y);}
            ceiling.SetActive(false);Destroy(ceiling);
            Expect(limited>.4f&&limited<.65f&&hero.grounded,"head contact, gravity and recovery "+limited);
            fps=true;Range();WaitSteps(20);
            Expect(drops.points.Count==0,"no arena pickups in practice");
            pitch=2;WaitSteps(3,true);WaitSteps(10);
            Reload(hero,true);
            WaitSteps(16,true);
            Expect(hero.Reloading&&hero.Loaded==11,"manual reload blocks shots");
            yield return Photo("reload");
            hero.Select(2);WaitSteps(1);
            Expect(hero.Loaded==6&&hero.Spare==6&&!hero.Reloading,"switch interrupts reload and preserves ammunition");
            hero.Select(3);WaitSteps(1);Expect(hero.Loaded==4&&hero.Spare==4,"solar capacity");
            hero.Select(1);Expect(hero.Loaded==11,"separate magazine per slot");
            Reload(hero,true);WaitSteps(85);
            Expect(hero.Loaded==12&&hero.Spare==12&&!hero.Reloading,"practice replenishes spares");
            for(int rate=30;rate<=120;rate*=2)
            {
                Range();WaitSteps(3);hero.QueueJump();float high=0;
                for(int j=0;j<rate;j++){
                    Tick(1f/rate,Vector3.zero,false,false);
                    high=Mathf.Max(high,hero.Pos.y);
                }
                Expect(high>1.17f&&high<1.3f&&hero.grounded,"jump at "+rate+" Hz, apex="+high);
            }
            Begin();hero.Get(1);pitch=68;WaitSteps(21);
            int spent=0;
            for(int i=0;i<310&&!hero.Reloading;i++)
            {
                int old=hero.Loaded;
                Tick(Frame,Vector3.zero,true,false);
                if(hero.Loaded<old)spent++;
            }
            Expect(hero.Reloading&&hero.Loaded==0&&spent==12,"only 12 shots before automatic reload");
            WaitSteps(34);yield return Photo("insert");
            WaitSteps(55);
            Expect(hero.Loaded==12&&hero.Spare==0,"automatic reload consumes exactly one spare");
            WaitSteps(220,true);
            Expect(!hero.Reloading&&hero.Loaded==0&&hero.Spare==0&&hero.shot==0,"dry fire stops");
            pitch=-1;WaitSteps(2);yield return Photo("dry");
            if(drops.points.Count>0)MoveTo(hero,drops.points[0].pos);
            WaitSteps(81);
            Expect(hero.Loaded==12&&hero.Spare==0,"dry gun auto-loads on supply");
            WaitSteps(1,true);WaitSteps(15);hero.Resupply();Reload(hero,true);WaitSteps(80);
            Expect(hero.Loaded==12&&hero.Spare==11,"tactical reload conserves partial ammunition");
            hero.Get(2);hero.Get(3);int add=hero.Resupply();
            Expect(add==22 && hero.Spare==23,"case grants one magazine per carried gun");
            Begin();WaitSteps(1);Expect(!hero.armed&&hero.Loaded==0&&hero.Spare==0&&!hero.Reloading,"new round clears ammunition");
            fps=false;RefreshView();Pause();yield return Photo("paused04");Pause();
            if(solo){Debug.Log("KOPI DONE errors="+errors);Application.Quit(errors);}
        }
    }
}
