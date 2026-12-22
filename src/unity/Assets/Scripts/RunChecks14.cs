using System.Collections;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Replay the uncut third-person path in the published Melaka recording.
        // The first pad is fixed to HR-005 so the stock and grip geometry match.
        IEnumerator RunChecks14()
        {
            yield return null;
            Title();ChooseCast(1,false);fps=false;mapChoice13=1;
            LaunchRound();Land();weaponPads[0].Stock(5,1);
            var empty=new CastRig.RunSample14();
            var held=new CastRig.RunSample14();
            var corner=new CastRig.RunSample14();
            float pickup=-1;
            for(int i=0;i<327;i++)
            {
                float t=clock;
                float Ease(float a,float b)=>ReelEase(a,b,t);
                var dir=hero.Pos.z< -7.72f?Vector3.forward:hero.Pos.x<9.64f?Vector3.right:Vector3.zero;
                yaw=78*Ease(2.9f,4.38f)-55*Ease(4.66f,6.12f);
                pitch=3.3f-4*Ease(0,1.15f)+4.4f*Ease(1.5f,3)-6*Ease(3,4.64f);
                opening=false;
                Tick(Frame,Quaternion.Euler(0,-yaw,0)*dir,false,false);
                if(!hero.armed&&i>=12)empty.Read(hero);
                if(hero.armed&&pickup<0)pickup=clock;
                if(hero.armed&&t>pickup+.28f&&t<2.9f)held.Read(hero);
                if(t>=2.9f&&t<4.54f)corner.Read(hero);
            }
            empty.Report("Melaka unarmed",Expect);
            held.Report("Melaka carry",Expect);
            corner.Report("Melaka turn",Expect);
            Expect(pickup>.6f&&pickup<1.7f&&!weaponPads[0].available&&hero.WeaponId(hero.weapon)==5,
                $"HR-005 picked up on foot at {pickup:F2}s");
            Expect(hero.Pos.x>8.6f&&Mathf.Abs(hero.Pos.z+7)<1.3f,"turned toward east pier "+hero.Pos);

            // Repeat the same inputs on an unobstructed strip of real street.
            // Avoid AI hits and loot influencing the timing of different outfits.
            for(int i=1;i<team.Count;i++)team[i].body.enabled=false;
            var home=new Vector3(0,0,-27);
            for(int c=0;c<CastCount;c++)
            {
                hero.model.Root.gameObject.SetActive(false);
                hero.model=cast[c];
                float elapsed=0;
                void Reset(Vector3 start)
                {
                    hero.Spawn(start);elapsed=0;
                    ArmSlot(hero,1,5,1,true);hero.Select(1);
                    Physics.SyncTransforms();
                    hero.Animate(0,Frame);
                }
                void Step(Vector3 input,bool burst=false)
                {
                    hero.Walk(input,burst,Frame);
                    hero.Animate(elapsed+=Frame,Frame);
                }
                Reset(home);
                var step=new CastRig.RunSample14();
                for(int i=0;i<130;i++){
                    Step(Vector3.forward);
                    if(i>=26)step.Read(hero);
                }
                step.Report(castNames[c]+" run",Expect);
                Expect(step.steps>=4&&step.contacts>8&&step.MeanSlip<.035f&&hero.Pos.z> -18,
                    castNames[c]+" full pace and planted soles");
                if(c>=3)continue;
                float start=hero.Pos.z;
                for(int i=0;i<38;i++)Step(Vector3.zero);
                float coast=hero.Pos.z-start;
                Expect(coast>0&&coast<.85f&&hero.velocity.sqrMagnitude<.01f,
                    $"{castNames[c]} braking distance {coast:F3} m");
                foreach(var direction in new[]{Vector3.right,Vector3.back})
                {
                    Reset(direction==Vector3.right?new Vector3(-6,0,-7.2f):new Vector3(0,0,-13));
                    var lateral=new CastRig.RunSample14();
                    var from=hero.Pos;
                    for(int i=0;i<114;i++){
                        Step(direction);
                        if(i>=21)lateral.Read(hero);
                    }
                    lateral.Report(castNames[c]+(direction==Vector3.right?" strafe":" reverse"),Expect);
                    Expect(Vector3.Dot(hero.Pos-from,direction)>7.5f,castNames[c]+" travelled "+direction);
                }
                Reset(home);
                var boost=new CastRig.RunSample14();
                float peak=0;
                for(int i=0;i<55;i++){
                    Step(Vector3.forward,i==22);
                    peak=Mathf.Max(peak,hero.velocity.magnitude);
                    if(i>=22)boost.Read(hero);
                }
                boost.Report(castNames[c]+" dash",Expect);
                Expect(peak>12&&hero.dash==0&&boost.contacts>=3&&boost.MaxSlip<.012f,$"{castNames[c]} dash {peak:F2} m/s and recovery");
                hero.QueueJump();
                float top=0;
                bool landed=false,silent=true;
                for(int i=0;i<78;i++){
                    Step(i<35?Vector3.forward:Vector3.zero);
                    top=Mathf.Max(top,hero.Pos.y);
                    landed|=hero.landed;
                    if(!hero.grounded&&hero.model.Footstep!=0)silent=false;
                }
                Expect(landed&&silent&&hero.grounded&&top>1&&top<1.5f,
                    $"{castNames[c]} jump apex {top:F3} m, silent flight, grounded landing");

                // Read the same muzzle Fire samples, then compare with the
                // visible barrel on the animation pass of that frame.
                foreach(int number in new[]{5,82,83,86})
                {
                    Reset(home);
                    ArmSlot(hero,1,number,number>=85?6:1,true);
                    for(int j=0;j<65;j++)Step(Vector3.forward);
                    hero.Walk(Vector3.forward,false,Frame);
                    Vector3 muzzle=hero.model.Muzzle;
                    int loaded=hero.Loaded;
                    Fire(hero,Vector3.forward);
                    hero.Animate(elapsed+=Frame,Frame);
                    float gap=Vector3.Distance(hero.model.Muzzle,muzzle);
                    float trigger=0,support=0;
                    for(int j=0;j<9;j++){
                        trigger=Mathf.Max(trigger,hero.model.TriggerError);
                        support=Mathf.Max(support,hero.model.SupportError);
                        Step(Vector3.forward);
                    }
                    Expect(loaded>hero.Loaded&&gap<.005f&&trigger<.045f&&support<.06f,
                        $"RUN14 {castNames[c]} HR-{number:D3} running shot, muzzle delta {gap*1000:F1} mm, grips {trigger*1000:F1}/{support*1000:F1} mm");
                }
            }
            hero.model.Root.gameObject.SetActive(false);
            hero.model=cast[castIndex];
            Title();
            Debug.Log("RUN14 DONE errors="+errors);
            Application.Quit(errors);
        }
    }

    internal sealed partial class CastRig
    {
        // All distances are sampled on the final skeleton after feet and wrists
        // have been solved. Slip compares the same sole point in world space.
        internal sealed class RunSample14
        {
            internal int steps,contacts;
            internal float MaxSlip=>worst;
            internal float MeanSlip=>totalSlip/Mathf.Max(1,contacts);
            readonly bool[] loaded=new bool[2];
            readonly Vector3[] previous=new Vector3[2];
            int frames;
            float totalSlip,worst,penetration,kneeOut,kneeHeight,kneeGap,ankleGap,trigger,support;
            float headingMin=360,headingMax=-360;
            bool sane=true;
            internal void Read(Actor a)
            {
                var rig=a.model.ImpactRig;
                var bones=rig.bones;
                frames++;
                if(rig.Footstep!=0)steps++;
                var right=rig.root.right;
                float Width(int l,int r)=>Mathf.Abs(Vector3.Dot(right,bones[r].position-bones[l].position));
                kneeGap=Mathf.Max(kneeGap,Width(56,61));
                ankleGap=Mathf.Max(ankleGap,Width(55,60));
                var axis=Quaternion.Inverse(rig.root.rotation)*(bones[48].position-bones[24].position);
                float angle=Mathf.Atan2(axis.z,Mathf.Abs(axis.x))*Mathf.Rad2Deg;
                headingMin=Mathf.Min(headingMin,angle);
                headingMax=Mathf.Max(headingMax,angle);
                for(int i=0;i<2;i++)
                {
                    int id=55+5*i;
                    var foot=bones[id];var knee=bones[id+1].position;var hip=bones[id+2].position;
                    kneeOut=Mathf.Max(kneeOut,Vector3.Dot(knee-hip,right)*(2*i-1));
                    kneeHeight=Mathf.Max(kneeHeight,knee.y-a.Pos.y);
                    sane&=(foot.position-hip).sqrMagnitude<1.45f&&(knee-a.Pos).sqrMagnitude<3;
                    var shoe=foot.rotation*Quaternion.Inverse(rig.rest[id]);
                    var point=foot.position+shoe*new Vector3(0,rig.look==1?-.071f:-.086f,.087f);
                    bool planted=a.grounded&&(i==0?rig.gait.left.plant:rig.gait.right.plant)>.95f;
                    if(planted&&loaded[i])
                    {
                        var slip=point-previous[i];slip.y=0;
                        totalSlip+=slip.magnitude;worst=Mathf.Max(worst,slip.magnitude);contacts++;
                    }
                    loaded[i]=planted;previous[i]=point;
                    // Ground is level y=0 over the test route. Clearance includes
                    // the rig's 3 mm safety margin, which is not part of the shoe.
                    penetration=Mathf.Max(penetration,rig.Clearance(shoe,Vector3.up)-.003f-foot.position.y);
                }
                if(a.armed&&a.weapon>0&&a.weapon<4){
                    trigger=Mathf.Max(trigger,a.model.TriggerError);
                    support=Mathf.Max(support,a.model.SupportError);
                }
            }
            internal void Report(string name,System.Action<bool,string> expect)
            {
                expect(sane&&frames>0&&penetration<.08f&&trigger<.09f&&support<.12f,
                    $"RUN14 {name} n={frames} strikes={steps} contactPairs={contacts} "+
                    $"kneeHeightCm={100*kneeHeight:F1} kneeOutCm={100*kneeOut:F1} kneeWidthCm={100*kneeGap:F1} "+
                    $"ankleWidthCm={100*ankleGap:F1} shoulderSwingDeg={headingMax-headingMin:F1} "+
                    $"slipMeanMm={1000*MeanSlip:F1} slipMaxMm={1000*worst:F1} underMm={1000*penetration:F1} "+
                    $"gripMm={1000*trigger:F1}/{1000*support:F1}");
            }
        }
    }
}
