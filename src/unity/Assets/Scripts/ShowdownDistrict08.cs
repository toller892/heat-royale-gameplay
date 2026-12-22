using UnityEngine;
using System.Collections;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator DistrictPhotos08()
        {
            bool view=fps, prior=studioPose;
            fps=false;
            Begin();
            WaitSteps(114);
            studioPose=true;
            hero.model.Root.gameObject.SetActive(false);
            world.fieldOfView=59;
            void LensAt(Vector3 pos,Vector3 aim)
            {
                world.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(aim-pos));
            }
            LensAt(new Vector3(-6,4.1f,-32),new Vector3(1,4.2f,-52));
            yield return Photo("city08-south");
            LensAt(new Vector3(42,4.2f,-13),new Vector3(54,2f,0));
            yield return Photo("city08-circuit");
            LensAt(new Vector3(-50,3.4f,-18),new Vector3(-52,3.05f,0));
            yield return Photo("city08-park");
            LensAt(new Vector3(-3,3.4f,21),new Vector3(0,4.9f,45));
            yield return Photo("city08-gate");
            LensAt(new Vector3(36,5.86f,36),new Vector3(51,1.94f,51));
            yield return Photo("city08-yard");
            world.fieldOfView=64;
            float far=world.farClipPlane;
            world.farClipPlane=308;
            ShowHorizon(1);
            LensAt(new Vector3(30,104,-64),new Vector3(0,0,0));
            yield return Photo("city08-loop");
            ShowHorizon(0);world.farClipPlane=far;
            // Walk across the former perimeter walls into all four new areas
            // using the live capsule; no teleports across the old street limits.
            for(int k=0;k<4;k++)
            {
                Vector3 dir=k==0?Vector3.forward:k==1?Vector3.right:k==2?Vector3.left:Vector3.back;
                MoveTo(hero,dir*((k==0||k==3)?29:34.5f));
                hero.yaw=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;
                for(int i=0;i<90;i++)hero.Walk(dir,false,1/60f);
                Expect(Vector3.Dot(hero.Pos,dir)>((k==0||k==3)?36:41)&&hero.grounded,"outer street crossing "+k+" "+hero.Pos);
            }
            fps=view;studioPose=prior;
            Begin();
        }
        // Run after a fresh Begin(). Exercise the same layer masks, capsule
        // sizes and shortest-path table used by the active roster.
        void CheckDistrict08()
        {
            int region=weather.district,forecast=weather.ForecastIndex;
            Physics.SyncTransforms();
            int tested=0;
            var blocked=new System.Collections.Generic.List<string>();
            void CheckPoint(Vector3 p,string tag,bool sky=false)
            {
                tested++;
                if(!Physics.Raycast(p+Vector3.up*.2f,Vector3.down,.24f,Arena))
                    blocked.Add(tag+" missing floor "+p);
                if(Physics.CheckCapsule(p+Vector3.up*.43f,p+Vector3.up*1.37f,.34f,Arena,
                    QueryTriggerInteraction.Ignore))blocked.Add(tag+" obstacle "+p);
                if(!RivalRoute.DistrictRoute(p))blocked.Add(tag+" no route "+p);
                if(sky && Physics.Raycast(p+Vector3.up*.15f,Vector3.up,32,Arena))
                    blocked.Add(tag+" not open "+p);
            }
            foreach(var p in RivalBrain.Spawns)CheckPoint(p,"Spawn");
            foreach(var item in items)CheckPoint(item.pos,item.gun?"Gun":"Drink");
            foreach(var p in DistrictBenches)CheckPoint(p,"Workbench");
            foreach(var p in DistrictDrops)CheckPoint(p,"Sky drop",true);
            foreach(var p in drops.points)CheckPoint(p.pos,"Ammo");
            foreach(int sx in new[]{-1,1})
            foreach(int sz in new[]{-1,1})CheckPoint(StreetPoint(68*sx,68*sz),"Edge");
            Expect(blocked.Count==0,"district routes "+tested+" - "+string.Join(" / ",blocked));
            Expect(drops.points.Count==34,"district ammo count "+drops.points.Count);
            Expect(covers.Count==56,"destructible cover "+covers.Count);
            Expect(Duration==300,"match time budget");
            for(int regionIndex=0;regionIndex<4;regionIndex++)
            {
                weather.SetPlan(regionIndex,regionIndex);
                weather.At(0,hero.Pos,false);
                bool nested=Climate.Radius==Climate.StartRadius;
                int[] budget=new int[4];
                bool valid=true;
                for(int time=0;time<Duration;time++)
                {
                    var center=Climate.Center;
                    float old=Climate.Radius;
                    int ahead=weather.nextSky;
                    bool shift=weather.next==time;
                    weather.At(time,hero.Pos,false);
                    budget[weather.sky]++;
                    valid&=(!shift||ahead==weather.sky)&&weather.next>time&&weather.boundary>time;
                    nested&=(center-Climate.Center).magnitude+Climate.Radius<=old+.001f &&
                        (weather.nextCenter-Climate.Center).magnitude+weather.nextRadius<=Climate.Radius+.001f;
                }
                Expect(valid&&budget[0]==82&&budget[1]==99&&budget[2]==84&&budget[3]==35,
                    "forecast budget, district "+regionIndex);
                Expect(nested&&Climate.Radius==11&&!Climate.Outside(RivalRoute.LaneNear(Climate.Center,3)),
                    "continuous moving circle, district "+regionIndex);
            }
            weather.SetPlan(region,forecast);
            weather.At(clock,hero.Pos,!practice);
        }
    }
}
