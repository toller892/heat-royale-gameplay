using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Fire the acquired weapon through the normal action path. Use cooler
        // targets to keep an early KO from hiding later hits in the same volley.
        IEnumerator MythicCombatChecks09()
        {
            bool saved=fps;
            const float baseTemp=39;
            float Added(int n)=>team[n].heat-baseTemp;
            bool Near(float x,float y)=>Mathf.Abs(x-y)<.035f;
            for(int id=85;id<=89;id++)
            {
                fps=true;PracticeCrate(id);WaitSteps(92);
                if(!ClaimMythic(trialDrop,hero))
                {
                    Expect(false,"no practice handoff for combat simulation "+id);
                    continue;
                }
                WaitSteps(96);announceUntil=0;
                for(int n=1;n<=3;n++)team[n].heat=baseTemp;
                var center=team[1];
                if(id==85)MoveTo(team[2],new Vector3(-1.84f,0,-2.8f));
                if(id==86)
                {
                    ClickSight();WaitSteps(19);
                    float factor=Mathf.Tan(36*Mathf.Deg2Rad)/Mathf.Tan(.5f*world.fieldOfView*Mathf.Deg2Rad);
                    Expect(InScope&&Near(factor,6)&&Near(AimScale*6,1),"HR-086 six-power optic and matching sensitivity");
                    yield return Photo("myth09-scope-86");
                    ClickSight();WaitSteps(17);Expect(!InScope&&!aiming,"HR-086 click exits scope");
                    MoveTo(team[1],new Vector3(0,0,-5.9f));
                    MoveTo(team[2],new Vector3(.115f,0,-3.96f));
                    MoveTo(team[3],new Vector3(-.12f,0,-2.10f));
                }
                if(id==87)
                {
                    // A fourth target exercises the third transfer.
                    team[4].Spawn(new Vector3(-1.42f,0,-5.55f));
                    team[4].yaw=180;team[4].heat=baseTemp;
                    Physics.SyncTransforms();
                }
                if(id==89)
                {
                    MoveTo(team[2],new Vector3(-1.82f,0,-2.8f));
                    MoveTo(team[3],new Vector3(1.82f,0,-2.8f));
                }
                WaitSteps(10);
                float heat=Arsenal.Level(id,6).heat;
                float InitialDistance()=>Vector3.Distance(team[2].Pos,center.Pos);
                float outer=InitialDistance();
                int loaded=hero.Loaded;
                // Aim just above chest height on the line of three targets.
                var aim=id==86?Vector3.forward:(Chest(center)-hero.Eye).normalized;
                Fire(hero,aim);
                RangeSlow(true);
                Expect(fx.ReportsPlayed(id)>0,"mythic audio "+id);
                Expect(hero.Loaded==loaded-1&&Near(hero.trigger,Arsenal.Level(id,6).interval),
                       "mythic round and recovery "+id);
                if(id==85)
                {
                    WaitSteps(6);
                    Expect(Added(1)==0,"HR-085 dragon orb has travel time");
                    yield return Photo("myth09-orb-85");
                    WaitSteps(10);
                    Expect(Near(Added(1),heat-4)&&Added(2)>0&&Added(3)==0,
                        $"HR-085 direct and bounded splash {Added(1):F2}/{Added(2):F2}/{Added(3):F2}");
                    yield return Photo("myth09-fire-85");
                    WaitSteps(16);Expect(Near(Added(1),heat-2),"HR-085 first ember");
                    WaitSteps(20);Expect(Near(Added(1),heat),"HR-085 second ember");
                }
                if(id==86)
                {
                    bool pass=true;
                    for(int n=1;n<=3;n++)
                        pass&=Near(Added(n),heat*Mathf.Pow(.74f,n-1))&&Near(Traits(team[n]).frozen-clock,.78f);
                    Expect(pass,$"HR-086 three penetrations and frost {Added(1):F2}/{Added(2):F2}/{Added(3):F2}");
                    WaitSteps(5);yield return Photo("myth09-fire-86");
                    WaitSteps(47);
                    Expect(Traits(center).frozen<clock,"HR-086 frost expires");
                }
                if(id==87)
                {
                    var amounts=new[]{Added(1),Added(2),Added(3),Added(4)};
                    System.Array.Sort(amounts);
                    bool pass=Near(Added(1),heat);
                    for(int n=0;n<4;n++)pass&=Near(amounts[3-n],heat*Mathf.Pow(.76f,n));
                    Expect(pass,$"HR-087 chain falls off over three hops {Added(1):F2}/{Added(2):F2}/{Added(3):F2}/{Added(4):F2}");
                    WaitSteps(5);yield return Photo("myth09-fire-87");
                }
                if(id==88)
                {
                    WaitSteps(13);yield return Photo("myth09-orb-88");
                    WaitSteps(28);
                    Expect(Added(1)==0&&Added(2)==0&&InitialDistance()<outer-.32f,
                        $"HR-088 well pulls before detonation {outer:F2} to {InitialDistance():F2}");
                    yield return Photo("myth09-fire-88");
                    WaitSteps(26);Expect(Added(1)==0,"HR-088 fuse has not fired early");
                    WaitSteps(10);
                    Expect(Added(1)>0&&Added(2)>0&&Added(3)>0&&Added(1)<=heat+.01f,
                        $"HR-088 delayed radial release {Added(1):F2}/{Added(2):F2}/{Added(3):F2}");
                    yield return Photo("myth09-release-88");
                }
                if(id==89)
                {
                    Expect(Near(Added(1),6)&&Added(2)>0&&Added(3)>0,
                        $"HR-089 fan covers all three lanes {Added(1):F2}/{Added(2):F2}/{Added(3):F2}");
                    WaitSteps(5);yield return Photo("myth09-fire-89");
                    float leftHeat=Added(2),rightHeat=Added(3),initial=Added(1);
                    WaitSteps(50);ClickSight();WaitSteps(18);
                    Fire(hero,(Chest(center)-hero.Eye).normalized);
                    Expect(Near(Added(1)-initial,heat)&&Added(2)==leftHeat&&Added(3)==rightHeat,
                        $"HR-089 focused five-quill cap {Added(1)-initial:F2} and narrow spread");
                    WaitSteps(5);yield return Photo("myth09-aim-89");
                }
                Expect(ArsenalFX.pool[1].id==id&&ArsenalFX.pool[1].life>0,"mythic contact signature "+id);
            }
            fps=saved;Title();
            Debug.Log("MYTHIC COMBAT09 COMPLETE errors="+errors);
        }
    }
}
