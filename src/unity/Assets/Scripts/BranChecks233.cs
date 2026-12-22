using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckBran233()
        {
            yield return null;
            Title();SkipSurf();Zh=true;ChooseCast(1,false);
            lobbyTime=6.81f;HeatLobbyFrame22();MenuPose(Frame);
            yield return new WaitForEndOfFrame();
            yield return null;
            yield return RosterButton(new Vector2(Mathf.Max(62,(W-1170)*.28f+56)+42,H*.5f-6));
            Expect(castIndex==Roster.Bran && hero.model.Look==Roster.Bran,"BRAN assigned from lobby shortcut");
            if(castIndex!=Roster.Bran)ChooseCast(Roster.Bran,false);
            hero.model.ImpactRig.Greet();
            lobbyTime=6.925f;HeatLobbyFrame22();
            for(int i=0;i<49;i++)MenuPose(Frame);
            yield return Photo("233-lobby");
            Expect(hero.model.ImpactRig.HasActing,"BRAN portrait available");
            previewGun=0;inspect=inspectTarget=1;HeatLobbyFrame22();
            for(int i=0;i<17;i++)MenuPose(Frame);
            yield return Photo("233-portrait");
            spin=-6;MenuPose(Frame);yield return Photo("233-front");
            spin=41;MenuPose(Frame);yield return Photo("233-profile");
            spin=-65;MenuPose(Frame);yield return Photo("233-angle");
            spin=153;MenuPose(Frame);yield return Photo("233-back");
            spin=0;
            for(int j=0;j<8;j++){
                mood=j;
                for(int t=0;t<60;t++)MenuPose(Frame);
                var expression=hero.model.ImpactRig.CurrentBeat;
                Expect(expression.smile>=0&&expression.smile<=.72f && expression.squint<=.28f &&
                    (j!=1||expression.focus>.85f)&&(j!=6||expression.smile>.45f)&&
                    (j!=7||expression.sad>.5f),"BRAN mood "+j+" smile="+expression.smile+" focus="+expression.focus+" sad="+expression.sad);
                if(j==1||j==5||j==6)yield return Photo("233-pose"+j);
            }
            mood=0;fps=true;Range();WaitSteps(45);
            yield return Photo("233-fps");
            ChangeCamera();WaitSteps(15);yield return Photo("233-third");
            Expect(!fps&&hero.model.Look==Roster.Bran&&hero.model.Root.gameObject.activeInHierarchy,"BRAN in third person");
            Begin();WaitSteps(12);yield return Photo("233-arena");
            Expect(hero.alive && hero.model.Look==Roster.Bran && team.Count==16,"BRAN combat");
            Debug.Log("BRAN233 DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
