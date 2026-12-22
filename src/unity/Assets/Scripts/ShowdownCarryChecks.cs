using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void CheckCarry061()
        {
            bool oldView=fps;
            int previous=castIndex;
            fps=false;
            for(int c=0;c<3;c++)
            {
                Title();ChooseCast(c);
                Range();
                for(int w=1;w<=3;w++)
                {
                    hero.Select(w);
                    var model=hero.model;
                    zoom=0;pitch=0;WaitSteps(28);
                    var resting=model.Muzzle;
                    float gap=0,trigger=0,support=0;
                    bool forward=true;
                    for(int j=0;j<40;j++)
                    {
                        zoom=Mathf.Clamp01(j/12f);
                        pitch=21*Mathf.Sin(j*.171f);
                        WaitSteps(1);
                        gap=Mathf.Max(gap,model.PadError);
                        trigger=Mathf.Max(trigger,model.TriggerError);
                        support=Mathf.Max(support,model.SupportError);
                        var axis=Quaternion.Euler(-pitch,yaw,0)*Vector3.forward;
                        forward&=Vector3.Dot(axis,model.GunAxis)>.965f;
                    }
                    string key=" model="+c+" gun="+w;
                    Expect(forward&&gap<.002f&&(model.Muzzle-resting).sqrMagnitude>.0001f,
                        "stock pivot and muzzle"+key+" error="+gap);
                    Expect(trigger<.012f&&support<.032f,"grip contacts"+key+" errors="+trigger+" "+support);
                    zoom=pitch=0;
                    hero.UseRound();Reload(hero,true);
                    float reloadGap=0;
                    for(int j=0;j<110;j++)
                    {
                        WaitSteps(1);
                        reloadGap=Mathf.Max(reloadGap,model.SupportError);
                    }
                    Expect(!hero.Reloading && reloadGap<.035f,"magazine hand"+key+" error="+reloadGap);
                }
            }
            fps=oldView;Title();ChooseCast(previous);
        }
    }
}
