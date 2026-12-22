using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckCover()
        {
            bool view=fps, savedLocale=Zh;
            Expect(covers.Count==24&&coverByCollider.Count==26,"12 shipping crates, 2 stands, 10 glass panes");
            for(int v=0;v<2;v++)
            {
                fps=v==1;
                Range();
                for(int i=0;i<3;i++)
                {
                    CoverPractice();
                    var obj=examples[i];
                    WaitSteps(24);
                    string key=(fps?"1P":"3P")+" "+obj.kind;
                    Expect(coverDrill==i && coverAim==obj&&obj.life==obj.full && hands.enabled==fps &&
                        hero.model.Root.gameObject.activeSelf!=fps,"break practice target "+key+" at "+hero.Pos);
                    yield return Photo("before"+v+i);
                    var from=hero.Eye;
                    var endpoint=obj.center+(obj.center-hero.Eye).normalized*.65f;
                    Expect(Physics.Linecast(from,endpoint,Arena),"blocks a live round "+key);
                    WaitSteps(1,true);
                    if(i<2)
                    {
                        Expect(obj.life==obj.full-8&&obj.scars[0]&&obj.scars[0].gameObject.activeInHierarchy,
                            "first hit leaves a split "+key+" "+obj.life);
                        WaitSteps(13);
                        yield return Photo("split"+v+i);
                        WaitSteps(1,true);WaitSteps(13);WaitSteps(1,true);
                    }
                    WaitSteps(11);
                    Expect(obj.life==0&&!obj.root.gameObject.activeSelf&&obj.proxies.TrueForAll(c=>!c.enabled)
                        &&!Physics.Linecast(from,endpoint,Arena),"both collision scenes and firing lane opened "+key+" "+obj.life);
                    Expect(shardCount==(i==0?14:i==1?28:24),"physical debris "+key+" count="+shardCount);
                    if(shardCount>0){
                        var at=fragments[0].body.position;
                        Pause();
                        Expect(phase==Phase.Paused&&fragments[0].body.position==at,"pause freezes fragments "+key);
                        Pause();
                        WaitSteps(2);
                        Expect((fragments[0].body.position-at).sqrMagnitude>.0000001f,"debris carries momentum "+key);
                    }
                    yield return Photo("burst"+v+i);
                    if(i==1 && v==0){Zh=false;yield return Photo("burstEN");Zh=savedLocale;}
                    if(i==0 || (i==1 && v==1))
                    {
                        for(int j=0;j<(i==1?90:84);j++)Tick(Frame,Vector3.forward,false,false);
                        Expect(hero.Pos.z>obj.center.z+(i==1?.56f:.76f),"walk through destroyed cover "+key+" "+hero.Pos);
                    }
                    WaitSteps(154);
                    Expect(shardCount==0,"fragment lifetime bounded "+key);
                    yield return Photo("after"+v+i);
                }
            }
            fps=true;Range();CoverPractice();WaitSteps(16);hero.Select(2);WaitSteps(23);
            WaitSteps(1,true);WaitSteps(36);WaitSteps(1,true);
            Expect(examples[0].life==0,"fan destroys wooden cover");
            CoverPractice();WaitSteps(16);hero.Select(3);WaitSteps(24);WaitSteps(1,true);
            Expect(examples[1].life==0,"beam destroys stand");
            Range();CoverPractice();WaitSteps(21);quickLob=true;WaitSteps(45);
            Expect(examples[0].life==0,"direct durian destroys the crate");
            Range();var fruit=examples[1];BlastCover(new Vector3(5,1,1),6,hero);
            Expect(fruit.life==fruit.full,"shop wall protects a stand from splash");
            BurstHeat(fruit.center-Vector3.forward*1.5f,hero);
            var spare=examples[0];
            int food=0,boards=0;
            for(int j=0;j<shardCount;j++)
            {
                if(fragments[j].filter.sharedMesh==slat)boards++;
                else if(fragments[j].filter.sharedMesh!=triangle)food++;
            }
            Expect(fruit.life==0&&food==14,"overheat wave releases all 14 pieces of produce, found "+food);
            Expect(spare.life==0&&boards==28&&shardCount==42,"same wave breaks adjacent crate too, boards="+boards+" count="+shardCount);
            Range();
            var guard=team[1];
            MoveTo(guard,spare.center-Vector3.up*.735f-Vector3.forward*3);
            guard.Get(3);guard.Select(3);guard.Animate(0,Frame);
            Fire(guard,(spare.center-guard.Eye).normalized);
            Expect(guard.Loaded==3&&spare.life==0&&shardCount==14,"rival fire breaks intact cover too");
            foreach(var c in covers)if(c.life>0)HitCover(c,c.center,Vector3.forward,36,hero);
            Expect(shardCount==96,"simultaneous breakage stays inside fragment pool");
            WaitSteps(9);fps=view;Begin();
            Expect(covers.TrueForAll(c=>c.root.gameObject.activeSelf&&c.life==c.full&&c.proxies.TrueForAll(b=>b.enabled))
                && shardCount==0&&coverDrill<0&&!hero.armed,"replay restores cover, clears debris and practice loadout");
            foreach(var c in covers)
                if(c.kind==CoverKind.Crate)
                {
                    bool clear=true;
                    foreach(var l in items)clear&=(l.pos-c.box.ClosestPoint(l.pos)).sqrMagnitude>.15f;
                    foreach(var d in drops.points)clear&=(d.pos-c.box.ClosestPoint(d.pos)).sqrMagnitude>.15f;
                    Expect(clear,"crate clear of pickups "+c.center);
                }
            Title();
        }
    }
}
