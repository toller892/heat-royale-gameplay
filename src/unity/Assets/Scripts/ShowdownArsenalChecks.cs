using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator ArsenalChecks(bool quick)
        {
            yield return null;
            Zh=true;fps=false;Challenge.Select(1);CheckAudio09();
            lobbyTime=2;ChooseCast(1,false);Title();LobbyIdle(.05f);
            yield return Photo("09-menu");
            if(!Application.isBatchMode)
            {
                var origin=new Vector2(Mathf.Max(62,(W-1170)*.28f+56),H*.5f-334);
                foreach(int n in new[]{0,2,1})
                {
                    yield return RosterButton(origin+new Vector2(154+n*114,295));
                    Expect(Challenge.Level==n,"lobby challenge button "+n);
                    if(n==2)yield return Photo("09-hell");
                }
                yield return RosterButton(origin+new Vector2(330,597));
                Expect(armoryOpen,"click armory button in lobby");
                var corner=new Vector2(W*.5f-562,H*.5f-341);
                yield return RosterButton(corner+new Vector2(1063,81));
                Expect(catalogId==85&&catalogRank==6,"mythic tab click");
                yield return RosterButton(corner+new Vector2(127,458));
                Expect(catalogId==91&&catalogRank==6,"solar tile open");
                yield return RosterButton(corner+new Vector2(391,458));
                Expect(catalogId==92&&catalogRank==6,"oracle tile open");
                yield return RosterButton(corner+new Vector2(370,246));
                Expect(catalogId==88&&catalogRank==6,"fourth mythic tile");
                Turntable();yield return Photo("09-mythic");
                Zh=false;yield return Photo("09-en");Zh=true;
                yield return RosterButton(corner+new Vector2(825,648));
                Expect(practice&&!HasMythic(hero)&&trialDrop!=null&&!ClaimMythic(trialDrop,hero),"range has no direct mythic spawn");
                WaitSteps(99);Expect(nearMyth!=null&&nearMyth.mythic==88,"practice box E prompt");
                yield return Photo("09-practice");
                Title();OpenArmory();
                yield return RosterButton(corner+new Vector2(6*112.8f+54,80));
                yield return RosterButton(corner+new Vector2(365,256));
                yield return RosterButton(corner+new Vector2(595+3*109.6f,406));
                Expect(catalogId==64&&catalogRank==4,"click a category, a device and epic");
                yield return RosterButton(corner+new Vector2(825,648));
                Expect(!armoryOpen&&practice&&hero.WeaponId(hero.weapon)==64&&hero.Grade(hero.weapon)==4,"click equip and play from armory");
                Title();
            }
            catalogRank=5;catalogId=1;OpenArmory();
            yield return Photo("09-armory");
            catalogId=60;catalogRank=4;Turntable();
            yield return Photo("09-throw");
            catalogId=31;catalogRank=5;Turntable();
            yield return Photo("09-scope-card");
            TryGun();
            Expect(practice&&hero.WeaponId(hero.weapon)==31&&hero.Grade(hero.weapon)==5,"catalog to range");
            WaitSteps(28);ClickSight();WaitSteps(20);
            Expect(InScope,"31 scope toggle");
            yield return Photo("09-scope");
            ClickSight();WaitSteps(20);Expect(!InScope,"scope exit");
            if(!quick)
            {
                yield return MythicArtTour09();yield return MythicCombatChecks09();
                yield return BallisticChecks09();
                yield return DistrictPhotos08();yield return ArtTour08();
                yield return TestAllFire();yield return CombatChecks08();
            }
            fps=false;rotationOverride=1;
            float prior=0;
            for(int n=0;n<3;n++)
            {
                Challenge.Select(n);Begin();
                clock=FirstDrop;UpdateDeliveries();
                var fresh=crates[Waves];int gift=fresh.mythic;
                MoveTo(team[3],fresh.pos);
                clock=FirstDrop+FallTime+Challenge.Grace-.05f;UpdateDeliveries();
                Expect(fresh.mythic==gift&&!HasMythic(team[3]),"player gets first claim, mode "+n);
                clock+=.1f;UpdateDeliveries();
                Expect(!fresh.Live&&team[3].FindWeapon(gift)>0,"bot can contest after "+Challenge.Grace+"s");
                clock=20;
                float before=hero.heat;
                Heat(hero,team[1],20);float delta=hero.heat-before;
                Expect(delta>prior&&Mathf.Abs(delta-4.76f*Challenge.Incoming)<.002f,"challenge "+n+" hit temp delta "+delta);
                prior=delta;
            }
            Challenge.Select(1);Begin();
            CheckDistrict08();
            Begin();
            Expect(!hero.armed&&hero.parts==0&&hero.cores==0&&Duration==300,"fresh player and match length");
            var unique=new HashSet<int>();
            foreach(var p in weaponPads)if(p.available&&p.rank>=1&&p.rank<=4&&p.pos==p.root.position)unique.Add(p.id);
            Expect(unique.Count==84&&weaponPads.Count==84,"84 unique placements");
            WaitSteps(113);
            yield return Photo("09-street");
            qaMap=true;yield return Photo("09-map");qaMap=false;
            var first=items[0];
            for(int k=0;k<105&&!hero.armed;k++)Tick(Frame,Vector3.forward,false,false);
            Expect(hero.armed&&hero.WeaponId(hero.weapon)==first.id&&hero.Grade(hero.weapon)==1,"walk forward to collect one random common gun");
            int initial=hero.weapon;
            hero.UseRound();int loaded=hero.Loaded,spare=hero.Spare;
            first.Stock(first.id,2);first.Reset();CollectGear(hero);
            Expect(!first.available&&hero.Grade(initial)==2&&hero.Loaded==loaded&&hero.Spare==spare,"better duplicate keeps bullets");
            ArmSlot(hero,2,16,3);hero.Select(2);
            nearby=null;HoldSalvage(true,.32f);HoldSalvage(false,Frame);
            Expect(hero.Owns(2)&&hero.parts==0,"cancel salvage");
            HoldSalvage(true,.67f);HoldSalvage(true,.67f);HoldSalvage(false,Frame);
            Expect(hero.parts==2&&!hero.Owns(2)&&hero.weapon==initial,"hold X dismantles once and switches");
            ArmSlot(hero,2,13,1);ArmSlot(hero,3,34,2);
            first.Stock(35,4);first.Reset();WorkshopFocus();
            HoldSalvage(true,.67f);HoldSalvage(false,Frame);
            Expect(!first.available&&hero.parts==5&&hero.Owns(1),"scrap a floor item before inventory");
            first.Stock(12,2);first.Reset();WorkshopFocus();SwapNearby();
            Expect(hero.WeaponId(1)==12&&hero.parts==6&&!first.available,"swap at capacity, recover replaced weapon");
            ArmSlot(hero,1,1,1,true);hero.Select(1);hero.UseRound();loaded=hero.Loaded;
            MoveTo(hero,DistrictBenches[0]+Vector3.back*1.75f);clock=11;
            WorkshopFocus();StartUpgrade();WorkOnGun(1.91f,false);
            Expect(bench==0&&upgradeSlot==1&&hero.parts==6&&hero.Grade(1)==1,"near first table, no early spend");
            Heat(hero,team[1],3);WorkOnGun(.31f,false);
            Expect(upgradeSlot==0&&hero.parts==6&&hero.Grade(1)==1,"real hit interrupts, full refund");
            StartUpgrade();WorkOnGun(.6f,false);MoveTo(hero,new Vector3(0,0,-11));WorkshopFocus();
            WorkOnGun(2,false);Expect(upgradeSlot==0&&hero.parts==6&&hero.Grade(1)==1,"leaving station cancels");
            MoveTo(hero,DistrictBenches[0]+Vector3.back*2);WorkshopFocus();
            StartUpgrade();WorkOnGun(1.1f,false);yaw=0;pitch=-6;CameraPose(Frame);
            yield return Photo("09-mod");
            WorkOnGun(.91f,false);
            for(int g=2;g<=3;g++){StartUpgrade();WorkOnGun(2,false);}
            StartUpgrade();
            Expect(hero.parts==0&&hero.Grade(1)==4&&hero.Loaded==loaded&&upgradeSlot==0,"1 + 2 + 3 parts, no core no legendary, ammo preserved");
            MoveTo(hero,new Vector3(0,0,-11));hero.body.transform.rotation=Quaternion.identity;
            clock=FirstDrop-.02f;UpdateDeliveries();Expect(dispatched==0,"drop timer gated");
            clock=FirstDrop;weather.At(clock,hero.Pos,true);UpdateDeliveries();
            var box=crates[0];var special=crates[Waves];
            Expect(dispatched==1&&!box.grounded&&box.cores==1&&box.parachute.gameObject.activeSelf,"first gold at 6s");
            Expect(!special.grounded&&special.mythic>0&&special.parachute.gameObject.activeSelf,"first mythic at 6s");
            var ids=new HashSet<int>{special.mythic};
            var deltaPos=special.pos-hero.Pos;
            clock=FirstDrop+3.06f;UpdateDeliveries();WorkshopFocus();
            announceUntil=0;yaw=Mathf.Atan2(deltaPos.x,deltaPos.z)*Mathf.Rad2Deg;pitch=13;CameraPose(Frame);
            yield return Photo("09-airdrop");
            qaMap=true;yield return Photo("09-drops-map");qaMap=false;
            clock=FirstDrop+FallTime+.05f;MoveTo(team[1],box.pos);UpdateDeliveries();
            Expect(box.grounded&&team[1].cores==1&&box.cores==0,"rival takes landed core");
            Pop(team[1],hero);MoveTo(hero,box.pos);UpdateDeliveries();
            Expect(hero.cores==1&&team[1].cores==0,"recover core after KO");
            MoveTo(hero,DistrictBenches[0]+Vector3.back*2.1f);WorkshopFocus();
            StartUpgrade();WorkOnGun(2,false);StartUpgrade();
            Expect(hero.cores==0&&hero.Grade(1)==5&&upgradeSlot==0,"legendary costs one core, cannot over-upgrade");
            MoveTo(hero,special.pos);UpdateDeliveries();
            Expect(nearMyth==special&&ClaimMythic(special,hero)&&!ClaimMythic(special,hero)&&hero.Grade(hero.weapon)==6,"open mythic box exactly once");
            MoveTo(hero,DistrictBenches[0]+Vector3.back*2);WorkshopFocus();StartUpgrade();
            Expect(upgradeSlot==0,"cannot craft or modify a mythic");
            for(int i=1;i<Waves;i++)
            {
                clock=FirstDrop+i*Cadence;weather.At(clock,hero.Pos,true);UpdateDeliveries();
                Expect(dispatched==i+1&&crates[i].cores==1&&!Climate.Outside(crates[i].pos),"safe gold drop "+(i+1));
                if(i%2==0||i==1||i==3||i==5)
                {
                    var myth=crates[Waves+(i==1?mythDeck.Length:i==3?mythDeck.Length+1:i==5?mythDeck.Length+2:i/2)];
                    Expect(ids.Add(myth.mythic)&&Arsenal.IsMythic(myth.mythic)&&!Climate.Outside(myth.pos),"unique safe mythic in wave "+(i+1));
                }
            }
            clock=299;UpdateDeliveries();Expect(dispatched==10&&ids.Count==8&&ids.Contains(90)&&ids.Contains(91)&&ids.Contains(92),"18 crates, 8 distinct mythics");
            Begin();
            Expect(!hero.armed&&hero.cores==0&&hero.parts==0&&dispatched==0&&crates.TrueForAll(c=>!c.Live),"restart clears all gear and drops");
            clock=Duration-.08f;
            WaitSteps(7);
            Expect(phase==Phase.Over,"match timeout triggers result");
            rotationOverride=-1;
            Debug.Log("ARSENAL DONE errors="+errors);Application.Quit(errors);
        }
        IEnumerator TestAllFire()
        {
            fps=true;Range();WaitSteps(18);
            int successes=0,voiced=0;
            for(int id=1;id<=84;id++)
            {
                for(int q=1;q<=5;q++)
                {
                    ClearBombs();Targets();
                    EquipTestGun(id,q);
                    if(!team[1].alive)Targets();
                    hero.sip=0;hero.reload=0;yaw=0;pitch=-2.6f;
                    Tick(Frame,Vector3.zero,false,false);
                    var spec=Arsenal.Level(id,q);
                    var firing=(team[1].Eye-hero.Eye).normalized;
                    int loaded=hero.Loaded;
                    Fire(hero,firing);
                    bool ok=Arsenal.IsThrow(id)?hero.bombCD>0:
                        loaded==spec.mag&&hero.Loaded==spec.mag-1&&Mathf.Abs(hero.trigger-spec.interval)<.001f;
                    if(!ok)Debug.LogError("ARSENAL FIRE "+spec.sku+" loaded="+hero.Loaded+" cd="+hero.trigger+" bomb="+hero.bombCD);
                    else successes++;
                    int steps=Arsenal.IsThrow(id)?35:id>=61&&id<=70?20:3;
                    for(int k=0;k<steps;k++)Tick(.04f,Vector3.zero,false,false);
                    if(!Arsenal.IsThrow(id)&&hero.Loaded>0)
                    {
                        Reload(hero,true);
                        if(!hero.Reloading||Mathf.Abs(hero.reload-spec.reload)>.001f)Expect(false,"reload "+spec.sku);
                        hero.LoadTick(4,true);
                    }
                }
                if(fx.ReportsPlayed(id)>0)voiced++;
                if(id%4==0){Debug.Log("09 FIRE through "+id+" / "+successes);yield return null;}
            }
            Expect(voiced==84,"84 standard weapon reports triggered from the firing path, got "+voiced);
            Expect(successes==420,"fired every grade, projectile cooldown or magazine and interval 420/420");
        }
        IEnumerator Pace08()
        {
            yield return null;
            const float dt=.05f;
            fps=true;Application.targetFrameRate=-1;
            for(int run=0;run<3;run++)
            {
                Challenge.Select(run);rotationOverride=run;Begin();opening=false;
                // A no-fire run, a roaming player following a rival route with
                // normal damage, and a spectator sampling late-game AI density.
                var ai=new RivalBrain(1);
                float next=10;
                int hitsTaken=0,delivered=0;
                for(int i=0;phase==Phase.Fight&&i<6020;i++)
                {
                    Vector3 step=Vector3.zero;
                    bool shooting=false,dashNow=false;
                    if(run==0){if(!hero.armed&&i<45)step=Vector3.forward;}
                    else
                    {
                        if(run==2)hero.heat=36.5f;
                        var cmd=ai.Think(hero,team,items,clock,dt,drops);
                        var aim=cmd.aim.normalized;
                        yaw=Mathf.Atan2(aim.x,aim.z)*Mathf.Rad2Deg;
                        pitch=Mathf.Asin(Mathf.Clamp(aim.y,-1,1))*Mathf.Rad2Deg;
                        step=Quaternion.Euler(0,-yaw,0)*cmd.move;
                        if(cmd.weapon>0)hero.Select(cmd.weapon);
                        if(cmd.drink)Sip(hero);
                        shooting=cmd.shoot&&run==1;dashNow=cmd.dash;
                    }
                    float old=hero.heat;Tick(dt,step,shooting,dashNow);
                    if(hero.heat>old+1)hitsTaken++;
                    if(delivered!=dispatched)
                    {
                        delivered=dispatched;
                        var drop=crates[delivered-1];bool pair=delivered==2||delivered==4||delivered==6||delivered%2!=0;
                        float expected=FirstDrop+(delivered-1)*Cadence;
                        Expect(Mathf.Abs(drop.time-expected)<.06f&&(!pair||
                            Arsenal.IsMythic(crates[Waves+(delivered==2?mythDeck.Length:delivered==4?mythDeck.Length+1:delivered==6?mythDeck.Length+2:delivered/2)].mythic)),"mode "+run+" wave "+delivered+" at "+drop.time);
                    }
                    if(clock>=next)
                    {
                        int armed=team.FindAll(a=>a.armed&&a.alive).Count;
                        Debug.Log($"PACE {run} t={clock:F0} alive={left} armed={armed} player={hero.heat:F1} pos={hero.Pos} ko={hero.eliminations} drops={dispatched}");
                        next+=30;
                    }
                    if(i%45==0)yield return null;
                }
                Debug.Log($"PACE RESULT {run} elapsed={clock:F1} alive={left} ko={hero.eliminations} hits={hitsTaken} cause={lastCause}");
            }
            Debug.Log("PACE DONE");Application.Quit(errors);
        }
    }
}
