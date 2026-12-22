using UnityEngine;
using System.Collections;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void FinishSteps(int count)
        {
            for(int j=0;j<count;j++)StepEnd(ImpactTime(Frame));
        }
        void IsolateRivals(int count)
        {
            for(int j=1;j<team.Count;j++)
            {
                var other=team[j];other.alive=j<=count;
                other.body.enabled=other.alive;
                other.model.Root.gameObject.SetActive(other.alive);
                other.trigger=10;
            }
            left=count+1;
        }
        IEnumerator FestivalChecks()
        {
            yield return new WaitForSecondsRealtime(.32f);
            Welcome();
            lobbyTime=.25f;MenuPose(Frame);
            yield return Photo("curtain");
            lobbyTime=1.04f;MenuPose(Frame);
            yield return Photo("lobby62");
            for(int i=0;i<3;i++)
            {
                Title();ChooseCast(i);fps=i==2;Zh=i!=0;
                Begin();WaitSteps(17);
                Expect(streetActive&&arrivalRenderer.enabled&&lens.entry>0&&!onStage,"street lights on "+i);
                yield return Photo("entry"+i);
                Pause();Expect(phase==Phase.Paused&&streetActive,"pause keeps starting mark");Pause();
                for(int n=0;n<100;n++)Tick(Frame,Vector3.forward,false,false);
                Expect(hero.armed && !streetActive && !arrivalRenderer.enabled && lens.entry==0,"play during entrance "+i);
                IsolateRivals(0);hero.eliminations=4;biggest=2;clock=88.4f;
                Tick(Frame,Vector3.zero,false,false);
                Expect(phase==Phase.Over&&won&&finishRank==1&&!onStage,"last runner wins "+i);
                FinishSteps(50);yield return Photo("raise"+i);
                FinishSteps(73);
                Expect(onStage&&portraitStage.enabled&&lens.showcase&&lens.victory&&!hands.enabled&&performer.Look==i,"performer wins "+i);
                yield return Photo("victory"+i);
                Begin();Expect(!onStage&&!portraitStage.enabled&&!lens.showcase&&hero.heat==36.5f&&!hero.armed&&left==16,"restart clean "+i);
                WaitSteps(3);clock=62;IsolateRivals(5);
                hero.heat=99;hero.eliminations=2;biggest=1;
                Strike(team[1],hero,21,3);
                Tick(Frame,Vector3.zero,false,false);
                Expect(phase==Phase.Over&&!won&&!hero.alive&&finishRank==6&&lastCause.Contains(GunName(3)),"loss by weapon "+i);
                FinishSteps(43);
                Expect(!onStage,"preserve actual burst before defeat");
                if(i==1)yield return Photo("endBlast62");
                FinishSteps(80);
                yield return Photo("bow"+i);
                FinishSteps(90);
                Expect(onStage&&!lens.victory&&performer.Look==i&&!arrivalRenderer.enabled,"defeat on podium "+i);
                yield return Photo("defeat"+i);
                Title();Expect(phase==Phase.Title&&!portraitStage.enabled&&!onStage,"exit stage "+i);
            }
            fps=false;Zh=true;ChooseCast(1);
            Begin();IsolateRivals(3);hero.heat=65;team[1].heat=49;team[2].heat=72;team[3].heat=58;
            clock=Duration;Tick(Frame,Vector3.zero,false,false);FinishSteps(158);
            Expect(!won&&finishRank==3&&hero.alive&&onStage,"timeout ranks cooler survivors");
            yield return Photo("timeout62");
            Begin();IsolateRivals(3);hero.heat=39;
            for(int i=1;i<=3;i++)team[i].heat=68;
            clock=Duration;Tick(Frame,Vector3.zero,false,false);FinishSteps(156);
            Expect(won&&finishRank==1&&hero.alive&&onStage,"coolest at timeout");
            yield return Photo("buzzer62");
            Range();Expect(!streetActive&&!arrivalRenderer.enabled&&!onStage&&!lens.showcase&&practice,"range remains immediate");
            Title();OpenPreview();for(int j=0;j<20;j++)PlayPreview(Frame);
            Expect(previewSequence&&streetActive&&!flying&&previewPart==0,"P starts street preview without map");
            for(int j=0;j<212;j++)PlayPreview(Frame);
            Expect(phase==Phase.Over&&previewSequence&&onStage&&won,"preview victory");
            yield return Photo("preview62");
            NextPreview();for(int j=0;j<155;j++)PlayPreview(Frame);
            Expect(!won&&onStage&&previewSequence,"P advances to defeat");
            Title();Expect(!onStage&&!previewSequence&&!arrivalRenderer.enabled,"escape preview");
            OpenPreview();for(int j=0;j<900&&previewSequence;j++)PlayPreview(Frame);
            Expect(!previewSequence&&phase==Phase.Title,"show returns to menu");
            Debug.Log("FESTIVAL DONE errors="+errors);Application.Quit(errors);
        }
        void ShowcaseStep(int frame)
        {
            if(frame<100)
            {
                if(frame==0)Welcome();
                lobbyTime=frame*Frame;MenuPose(Frame);return;
            }
            if(frame<286)
            {
                if(frame==100){fps=false;Begin();}
                int t=frame-100;
                Tick(Frame,t>20&&t<133?Vector3.forward:Vector3.zero,false,false);
                if(t==184)Expect(hero.armed&&!streetActive,"film entry straight to pickup");
                return;
            }
            if(frame<626)
            {
                if(frame==286)
                {
                    IsolateRivals(1);clock=66;hero.eliminations=5;biggest=2;
                    MoveTo(hero,new Vector3(0,0,-11));MoveTo(team[1],new Vector3(.7f,0,-5.38f));
                    hero.Get(3);hero.Select(3);team[1].heat=91;yaw=-5.31f;pitch=-3.36f;
                }
                if(phase==Phase.Over)StepEnd(ImpactTime(Frame));
                else
                {
                    // Move the scripted operator's shoulder camera along with
                    // the last runner during the cut. Shoot with the live inputs.
                    if(team[1].alive)
                    {
                        Vector3 d=team[1].Pos+Vector3.up*1.15f-hero.Eye;
                        float h=Mathf.Max(1.15f,new Vector2(d.x,d.z).magnitude);
                        float z=Mathf.Sqrt(h*h-.76f*.76f);
                        yaw=Mathf.Rad2Deg*(Mathf.Atan2(d.x,d.z)-Mathf.Asin(.76f/h));
                        pitch=Mathf.Rad2Deg*(Mathf.Atan2(d.y,z)-Mathf.Asin(.36f/Mathf.Sqrt(z*z+d.y*d.y)));
                    }
                    Tick(ImpactTime(Frame),Vector3.zero,frame==314,false);
                }
                if(frame==598)Expect(phase==Phase.Over&&won&&onStage&&hero.eliminations==6,"film actual last opponent KO and victory");
                return;
            }
            if(frame<1092)
            {
                if(frame==626){Title();ChooseCast(2);fps=true;Begin();}
                if(frame==750)
                {
                    clock=74.31f;IsolateRivals(3);hero.heat=99;hero.eliminations=2;biggest=1;
                    MoveTo(team[1],new Vector3(.2f,0,-4.8f));
                    team[1].Get(1);team[1].trigger=0;
                    Fire(team[1],(hero.Eye-team[1].Eye).normalized);
                }
                if(phase==Phase.Over)StepEnd(ImpactTime(Frame));
                else Tick(ImpactTime(Frame),Vector3.zero,false,false);
                if(frame==1074)Expect(phase==Phase.Over&&!won&&onStage&&lastCause.Contains(team[1].name),"film first person blast and loss");
                return;
            }
            if(frame==1092){Title();ChooseCast(0);fps=false;OpenPreview();NextPreview();}
            PlayPreview(Frame);
        }
    }
}
