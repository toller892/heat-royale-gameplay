using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        bool studioPose;
        // Shoot the roster in the actual market using the existing lighting,
        // outfits, animation samples and weapons. No screenshots are composited.
        void LobbyLineup(float seconds)
        {
            AssignOpponents(true);studioPose=true;
            for(int j=0;j<3;j++)
            {
                var a=team[j];
                a.body.enabled=false;
                a.model.Root.gameObject.SetActive(true);
                float x=j==0?0:j==1?-1.01f:1.01f;
                a.body.transform.SetPositionAndRotation(new Vector3(x,0,-6f+(j==0?-.25f:.05f)),Quaternion.Euler(0,j==0?185:j==1?155:203,0));
                a.model.Present(seconds+j*.25f,.016f,j==0?4:j==1?2:3);
            }
            world.fieldOfView=36.5f;
            world.transform.SetPositionAndRotation(new Vector3(0,1.03f,-9.69f),Quaternion.Euler(1.1f,0,0));
            lens.focus=3.69f;
        }
        // Use the live first-person camera at the real market spawn, not the
        // lobby model or a cropped third-person frame. Begin resets every
        // temporary loadout before the standard cast checks resume.
        IEnumerator ReviewHands(int actor)
        {
            fps=true;
            Begin();
            WaitSteps(18);
            Expect(!hero.armed && hero.drinks==0 && hands.enabled && arms.Look==actor &&
                   !hero.model.Root.gameObject.activeSelf, "cast "+actor+" empty hands at spawn");
            var pair=arms.Root.GetComponentsInChildren<SkinnedMeshRenderer>();
            bool valid=pair.Length==2;
            foreach(var hand in pair)
            {
                var rig=hand.bones;
                valid &= hand.gameObject.layer==9 && rig.Length==22 &&
                        hand.sharedMesh.vertexCount>800 && hand.sharedMaterial.mainTexture!=null;
                var wrist=hands.WorldToViewportPoint(hand.rootBone.position);
                valid &= wrist.z>hands.nearClipPlane && wrist.y>.02f && wrist.y<.43f &&
                         (wrist.x<.32f || wrist.x>.68f);
            }
            Expect(valid,"cast "+actor+" two UBC hands with wrist and five digits, clear center");
            yield return Photo("empty"+actor);
            if(actor!=1)yield break;

            for(int j=0;j<320 && hero.Pos.z<10.5f;j++)
            {
                pitch=Mathf.SmoothStep(3.3f,-.47f,Mathf.InverseLerp(-11,-5,hero.Pos.z));
                Tick(Frame,Vector3.forward,false,false);
                if(j==36)
                {
                    Expect(!hero.armed && hero.pace>.8f,"SURI running unarmed");
                    yield return Photo("emptyRun1");
                }
            }
            Expect(hero.Owns(1) && hero.drinks>0,"SURI picked up a blaster and lime drink");
            Sip(hero);
            WaitSteps(22);
            Expect(hero.sip>0 && hands.enabled,"SURI drinking in first person");
            yield return Photo("drink1");

            // Keep light, heading, background and focal length consistent
            // across all four grip tests. Allow the equip animation to settle.
            Range();
            for(int w=1;w<=4;w++)
            {
                hero.Select(w);
                WaitSteps(32);
                Expect(hands.enabled && hero.weapon==w && arms.Look==actor,"SURI holding weapon "+w);
                yield return Photo("hand"+w);
            }
            WaitSteps(1,true);
            WaitSteps(5);
            yield return Photo("handThrow");
        }

        IEnumerator CastReview(bool fast)
        {
            if(fast)yield return new WaitForSecondsRealtime(.3f);
            for(int i=0;i<3;i++)
            {
                fps=false;Title();previewGun=i==0?4:i==1?2:3;
                ChooseCast(i);
                MenuPose(.016f);
                yield return Photo("cast"+i);
                var live=hero.model.Root.GetComponentInChildren<SkinnedMeshRenderer>();
                Expect(live!=null&&live.bones.Length==65&&live.sharedMesh.vertexCount>10000&&hero.model.Look==i&&arms.Look==i,"cast "+i+" model and view rig");
                if(fast)
                {
                    inspect=1;MenuPose(.016f);yield return Photo("castFace"+i);
                    Expect(live.sharedMesh.blendShapeCount==15,"cast "+i+" facial shapes");
                    for(int test=1;test<5;test++)
                    {
                        mood=test;
                        float step=0;
                        for(int j=0;j<42;j++)
                        {
                            float mouth=live.GetBlendShapeWeight(10),smile=live.GetBlendShapeWeight(7);
                            MenuPose(Frame);
                            step=Mathf.Max(step,Mathf.Abs(live.GetBlendShapeWeight(10)-mouth));
                            step=Mathf.Max(step,Mathf.Abs(live.GetBlendShapeWeight(7)-smile));
                            if(j==(test==3?5:22))yield return Photo("mood"+i+"_"+test);
                            if(test==3&&j==5)Expect(live.GetBlendShapeWeight(0)>80,"cast "+i+" flinch on hit");
                            if(test==4&&j==22)Expect(live.GetBlendShapeWeight(7)>75,"cast "+i+" cheer");
                        }
                        Expect(step<15,"cast "+i+" smooth jaw and smile "+test);
                        if(test==3)Expect(live.GetBlendShapeWeight(0)<25 && live.GetBlendShapeWeight(8)<16,
                            "cast "+i+" opens eyes before tension subsides "+live.GetBlendShapeWeight(0)+" / "+live.GetBlendShapeWeight(8));
                    }
                    mood=0;
                    float lo=1,hi=-1,lowSmile=100,peakSmile=0;
                    int blinks=0;bool closed=false;
                    for(int j=0;j<620;j++)
                    {
                        MenuPose(Frame);
                        float gaze=live.GetBlendShapeWeight(3)-live.GetBlendShapeWeight(2);
                        lo=Mathf.Min(lo,gaze);hi=Mathf.Max(hi,gaze);
                        if(j>40){
                            float smile=live.GetBlendShapeWeight(7);
                            lowSmile=Mathf.Min(lowSmile,smile);peakSmile=Mathf.Max(peakSmile,smile);
                        }
                        bool blinking=live.GetBlendShapeWeight(0)>72;
                        if(blinking&&!closed)blinks++;
                        closed=blinking;
                    }
                    Expect(blinks>=2&&blinks<=5&&hi-lo>12,"cast "+i+" idle blink and refocus");
                    Expect(peakSmile-lowSmile>3,"cast "+i+" expression varies at rest");
                    inspect=0;
                    spin=72;MenuPose(.016f);yield return Photo("castSide"+i);
                    spin=173;MenuPose(.016f);yield return Photo("castBack"+i);
                    spin=0;MenuPose(.016f);
                    previewGun=0;MenuPose(.016f);yield return Photo("castRelax"+i);
                    yield return ReviewHands(i);
                }
                fps=false;Begin();pitch=-4;
                for(int j=0;j<42;j++) Tick(Frame,Vector3.forward,false,false);
                Expect(!hero.armed&&!hands.enabled&&hero.model.Root.gameObject.activeSelf,"cast "+i+" running empty in 3P");
                yield return Photo("castRun"+i);
                for(int j=0;j<37;j++) Tick(Frame,Vector3.forward,false,false);
                Expect(hero.armed,"cast "+i+" starter gun pickup");
                hero.drinks=1;Sip(hero);WaitSteps(22);
                if(fast)yield return Photo("castSip"+i);
                WaitSteps(37);fps=true;RefreshView();WaitSteps(25);
                Expect(hands.enabled&&!hero.model.Root.gameObject.activeSelf,"cast "+i+" first person");
                yield return Photo("castArms"+i);
                fps=false;Range();WaitSteps(17);WaitSteps(1,true);WaitSteps(5);
                Expect(team[1].heat>72&&hero.model.Look==i&&tagCount>0,"cast "+i+" range hit");
                if(fast)yield return Photo("castShoot"+i);
                quickLob=true;WaitSteps(6);Expect(hero.bombCD>3&&hero.weapon==1,"cast "+i+" quick throw");
                if(fast)yield return Photo("castThrow"+i);
                fps=true;RefreshView();WaitSteps(27);hero.Select(3);WaitSteps(23);WaitSteps(1,true);
                Expect(hero.eliminations==3,"cast "+i+" chained overheat");
                Begin();Expect(!hero.armed&&castIndex==i&&hero.model.Look==i,"cast "+i+" replay keeps only style");
            }
            fps=true;Title();ChooseCast(0);previewGun=4;
            LobbyLineup(1.72f);yield return Photo("castLineup");
            studioPose=false;Title();
            if(fast){Debug.Log("KOPI DONE errors="+errors);Application.Quit(errors);}
        }
    }
}
