using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckKen232()
        {
            yield return null;
            Title();SkipSurf();Zh=true;ChooseCast(1,false);
            lobbyTime=6.81f;HeatLobbyFrame22();MenuPose(Frame);
            yield return Photo("232-home");
            var link=new Vector2(Mathf.Max(62,(W-1170)*.28f+56)+101,H*.5f-6);
            yield return RosterButton(link);
            Expect(castIndex==Roster.Ken,"KEN quick selection");
            hero.model.ImpactRig.Greet();
            lobbyTime=6.925f;HeatLobbyFrame22();
            for(int j=0;j<46;j++)MenuPose(Frame);
            yield return Photo("232-ken");
            Expect(castIndex==18 && hero.model.Look==18 && hero.model.ImpactRig.HasActing,"KEN animated in lobby");
            previewGun=0;inspect=inspectTarget=1;HeatLobbyFrame22();
            for(int j=0;j<20;j++)MenuPose(Frame);
            yield return Photo("232-close");
            spin=43;MenuPose(Frame);yield return Photo("232-profile");
            spin=135;MenuPose(Frame);yield return Photo("232-back");
            spin=-5;MenuPose(Frame);yield return Photo("232-front");
            foreach(int state in new[]{0,1,2,3,4,5,6,7}){
                mood=state;bool subtle=true;
                for(int j=0;j<55;j++){
                    MenuPose(Frame);var f=hero.model.ImpactRig.CurrentBeat;
                    subtle &= f.smile<=.42f && f.squint==0;
                }
                float level=hero.model.ImpactRig.CurrentBeat.smile;
                Expect(subtle && (state!=0&&state!=5&&state!=6||level>.24f),"KEN subtle smile and open eyes in pose "+state+" weight="+level);
                if(state==6)yield return Photo("232-win-pose");
            }
            mood=0;
            fps=true;Range();WaitSteps(45);
            yield return Photo("232-fps");
            ChangeCamera();WaitSteps(15);yield return Photo("232-third");
            Expect(!fps&&hero.model.Look==18&&hero.model.Root.gameObject.activeInHierarchy,"KEN active in third person");
            Begin();WaitSteps(12);yield return Photo("232-arena");
            Expect(hero.alive && hero.model.Look==18 && team.Count==16,"KEN combat");
            Debug.Log("KEN232 DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
