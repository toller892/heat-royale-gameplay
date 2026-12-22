using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Test the actual scaled IMGUI controls without moving the desktop pointer.
        // One down/up cycle spans two layout passes to preserve GUI hotControl.
        int buttonPass;
        Vector2 buttonScreenPoint;
        bool RunRosterButtonTest()
        {
            if(buttonPass==0 || Event.current.type!=EventType.Layout)return false;
            var ev=Event.current;
            var saved=new Event(ev);
            try
            {
                ev.type=buttonPass==2?EventType.MouseDown:EventType.MouseUp;ev.button=0;ev.clickCount=1;
                ev.mousePosition=GUIUtility.ScreenToGUIPoint(buttonScreenPoint);
                if(armoryOpen)ArmoryPanel();
                else if(phase==Phase.Title)Lobby();
                else if(phase==Phase.Paused)Dialog();
            }
            finally
            {
                ev.type=saved.type;
                ev.button=saved.button;
                ev.clickCount=saved.clickCount;
                ev.mousePosition=saved.mousePosition;
                buttonPass--;
            }
            return true;
        }
        IEnumerator RosterButton(Vector2 at)
        {
            buttonScreenPoint=at*scale;
            buttonPass=2;
            for(int frame=0;frame<10&&buttonPass>0;frame++)yield return null;
            if(buttonPass!=0){Expect(false,"IMGUI did not draw both button passes");buttonPass=0;}
        }
        IEnumerator RosterControls()
        {
            Title();ChooseCast(1,false);SkipSurf();
            yield return null;
            var origin=new Vector2(Mathf.Max(62,(W-1170)*.28f+56),H*.5f-18);
            for(int page=1;page<castPages.Length;page++)
            {
                yield return RosterButton(origin+new Vector2(340,12));
                Expect(castIndex==Mathf.Min(page*CardsPerPage+1,CastCount-1),"page column or final card "+page);
            }
            Expect(castIndex==Roster.Bran && hero.model==cast[Roster.Bran],"last page selects BRAN");
            yield return RosterButton(origin+new Vector2(340,12));
            Expect(castIndex==1,"page wraps forward to SURI in the second column");
            yield return RosterButton(origin+new Vector2(199,12));
            Expect(castIndex==Roster.Bran,"previous page wraps back to BRAN");
            yield return RosterButton(origin+new Vector2(70,74));
            Expect(castIndex==Roster.Ken,"select KEN from the first card");
            yield return RosterButton(origin+new Vector2(222,74));
            Expect(castIndex==Roster.Bran,"select BRAN from the second card");
            yield return RosterButton(origin+new Vector2(374,74));
            Expect(castIndex==Roster.Summer&&hero.model==cast[Roster.Summer],"select SUMMER from the third card");
            yield return RosterButton(origin+new Vector2(101,12));
            Expect(castIndex==Roster.Ken,"quick-select KEN");
            yield return RosterButton(origin+new Vector2(155,12));
            Expect(castIndex==Roster.Summer&&arms.Look==Roster.Summer,"quick-select SUMMER");
            yield return RosterButton(origin+new Vector2(42,12));
            Expect(castIndex==Roster.Bran,"quick-select BRAN");
            yield return RosterButton(origin+new Vector2(199,12));
            Expect(castIndex==16,"select GINGER on preceding full page");
            yield return RosterButton(origin+new Vector2(70,74));
            Expect(castIndex==15 && hero.model==cast[15],"choose COCO from card");
            yield return RosterButton(origin+new Vector2(140,160));
            Expect(phase==Phase.Fight,"play button starts match");
            Pause();
            yield return RosterButton(new Vector2(W*.5f+145,H*.5f+130));
            Expect(phase==Phase.Title&&castIndex==15&&hero.model==cast[15],"pause button returns to roster keeping COCO");
        }

        // -rosterQA can run by itself or alongside the usual -kopiQA switch.
        IEnumerator RosterQA()
        {
            yield return new WaitForSecondsRealtime(.35f);
            if(!Application.isBatchMode)yield return RosterControls();
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-atelier")>=0){
                yield return RosterStudio();Application.Quit(errors);yield break;
            }
            var names=new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            var meshes=new HashSet<Mesh>();
            var seenOpponents=new HeroModel[CastCount];
            var baked=new Mesh {name="Roster pose check"};
            bool complete=cast.Length==CastCount && sleeves.Length==CastCount &&
                castNames.Length==CastCount && castDetails.Length==CastCount &&
                castTones.Length==CastCount && portraits.Length==CastCount &&
                FaceHeight.Length==CastCount && FaceDistance.Length==CastCount && Roster.Motions.Length==CastCount;
            Expect(complete,"roster models, labels, portraits and swatches agree");
            if(!complete){Destroy(baked);Application.Quit(errors);yield break;}

            for(int slot=0;slot<CastCount;slot++)
            {
                string player=castNames[slot];
                Expect(!string.IsNullOrWhiteSpace(player)&&names.Add(player),"unique fighter "+slot+" "+player);
                fps=false;Title();previewGun=1;ChooseCast(slot,false);
                for(int sample=0;sample<12;sample++)MenuPose(Frame);
                Expect(castIndex==slot && hero.model==cast[slot] && arms==sleeves[slot] &&
                    hero.model.Look==slot && arms.Look==slot && portraits[slot] && portraits[slot].IsCreated(),
                    player+" selected with matching portrait and arms");
                CheckRosterRunner(player,baked,meshes);
                yield return Photo("Select"+slot.ToString("D2"));

                fps=true;Begin();
                CheckMatchRoster(slot,seenOpponents);
                Expect(hands.enabled && arms.Root.gameObject.activeInHierarchy &&
                    !hero.model.Root.gameObject.activeSelf && arms.Look==slot,
                    player+" active first person");
                if(slot>=3)
                {
                    Range();WaitSteps(31);
                    var left=arms.Root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                    Expect(left.Length>=2 && left[0].sharedMaterial.name.Contains("Field glove "+slot),
                        player+" first-person field gloves");
                    if(slot==Roster.Ken||slot==Roster.Bran||slot==Roster.Summer)
                    {
                        bool ownHands=left.Length>=2;
                        for(int i=0;i<2&&ownHands;i++)
                            ownHands=left[i].sharedMesh.name.Contains(player)&&left[i].sharedMesh.vertexCount>100;
                        Expect(ownHands,player+" uses two independent first-person hand meshes");
                    }
                    WaitSteps(1,true);WaitSteps(4);
                    Expect(hero.Loaded<12 && hero.Loaded>=0,player+" shot and magazine");
                    if(slot==3||slot==7||slot==14)yield return Photo("Hand"+slot);
                    Begin();CheckMatchRoster(slot,seenOpponents);
                }
                if(slot==CastCount-1)
                {
                    Range();WaitSteps(30);
                    Expect(practice && left==4 && hero.armed && hero.model.Look==slot &&
                        hands.enabled && arms.Look==slot && team[1].model.Look==1 &&
                        team[2].model.Look==2 && team[3].model.Look==0 &&
                        team[3].model==seenOpponents[0] && team[3].model.Root.parent==team[3].body.transform,
                        "range keeps SURI, KAI, RIO targets with "+player);
                    yield return Photo("RosterFirstPerson");
                    Begin();
                    CheckMatchRoster(slot,seenOpponents);
                }

                // A real end-of-match tick triggers the regular presentation.
                // Skip only the time otherwise spent waiting for AI eliminations.
                IsolateRivals(0);
                Tick(Frame,Vector3.zero,false,false);
                FinishSteps(slot==CastCount-1?112:44);
                Expect(phase==Phase.Over && won && onStage && performer!=null &&
                    performer.Look==slot && performer.Root.gameObject.activeInHierarchy &&
                    !hands.enabled && lens.victory,player+" on victory podium");
                if(slot==CastCount-1)yield return Photo("RosterVictory");

                fps=false;Begin();
                CheckMatchRoster(slot,seenOpponents);
                Expect(phase==Phase.Fight && !onStage && !portraitStage.enabled && !practice &&
                    left==team.Count && hero.alive && !hero.armed && hero.model.Look==slot &&
                    hero.model.Root.gameObject.activeInHierarchy && arms.Look==slot && castIndex==slot,
                    player+" keeps selection and starts unarmed after restart");
            }
            Destroy(baked);
            // Also exercise the knockout and defeat route on a new fighter.
            var winner=podiumFighters[CastCount-1];
            IsolateRivals(5);clock=62;hero.heat=99;
            Strike(team[1],hero,21,3);
            Tick(Frame,Vector3.zero,false,false);FinishSteps(150);
            Expect(phase==Phase.Over && !won && onStage && !lens.victory && performer!=null &&
                   performer.Look==CastCount-1 && performer==winner,"last fighter reused on defeat");
            yield return Photo("RosterDefeat");
            Title();
            yield return RosterStudio();
            Debug.Log("ROSTER DONE errors="+errors+" fighters="+names.Count+" meshes="+meshes.Count);
            Application.Quit(errors);
        }

        void CheckRosterRunner(string player,Mesh baked,HashSet<Mesh> meshes)
        {
            var runner=hero.model.Root.Find("Runner");
            var skin=runner ? runner.GetComponent<SkinnedMeshRenderer>() : null;
            if(!skin || !skin.enabled || !skin.sharedMesh || !skin.gameObject.activeInHierarchy)
            {
                Expect(false,player+" has no active Runner mesh");
                return;
            }
            var mesh=skin.sharedMesh;
            Expect(meshes.Add(mesh),player+" independent runner mesh");
            var materials=skin.sharedMaterials;
            bool valid=materials.Length>=mesh.subMeshCount && materials.Length>0;
            foreach(var m in materials)
                valid &= m && m.shader && m.shader.isSupported && m.shader.name!="Hidden/InternalErrorShader";
            Expect(valid,player+" supported materials");
            // The renderer may use generous manual culling bounds. Measure the
            // deformed mesh itself to catch invalid or exploded bone transforms.
            baked.Clear();
            skin.BakeMesh(baked);
            baked.RecalculateBounds();
            var bounds=baked.bounds;
            var size=bounds.size;
            Expect(baked.vertexCount>0 && size.x>0 && size.y>0 && size.z>0 &&
                size.sqrMagnitude<36 && bounds.center.sqrMagnitude<25,
                player+" posed bounds "+bounds);
        }

        void CheckMatchRoster(int slot,HeroModel[] seenOpponents)
        {
            var participants=new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
            bool valid=hero.name=="YOU" && hero.model.Look==slot && castIndex==slot && !practice && hero.alive;
            participants.Add(castNames[slot]);
            for(int i=1;i<team.Count;i++)
            {
                var bot=team[i];
                int id=bot.model.Look;
                int expected=i+2==slot?0:i+2;
                if(seenOpponents[expected]==null)seenOpponents[expected]=bot.model;
                valid &= bot.alive && id==expected && bot.name==castNames[expected] &&
                         bot.model==seenOpponents[expected] && bot.model.Root.parent==bot.body.transform &&
                         bot.model.Root.gameObject.activeInHierarchy && participants.Add(bot.name);
            }
            Expect(valid && participants.Count==team.Count,
                castNames[slot]+" correct distinct names and cached opponent rigs ("+participants.Count+")");
        }

        // One actual orthographic render per row. Isolate layer 10 above the
        // level and restore the original transforms even if readback fails.
        IEnumerator RosterStudio()
        {
            for(int start=3;start<CastCount;start+=5)
            {
                int count=Mathf.Min(5,CastCount-start);
                yield return RosterLineup(start,count);
                yield return RosterLineup(start,count,0,true,"Face");
                yield return RosterLineup(start,count,-50,true,"Turn");
                yield return RosterLineup(start,count,-90,false,"Side");
                yield return RosterLineup(start,count,151,false,"Back");
                yield return RosterLineup(start,count,-35,false,"Gear",1);
            }
        }
        IEnumerator RosterLineup(int first,int count,float yawOffset=0,bool detail=false,string shot="Row",int gun=0)
        {
            const int width=2400,height=960;
            var camera=Art.Group(transform,"Roster studio").gameObject.AddComponent<Camera>();
            camera.enabled=false;
            camera.orthographic=true;
            camera.orthographicSize=detail?.62f:1.11f;
            camera.aspect=(float)width/height;
            camera.nearClipPlane=.1f; camera.farClipPlane=7;
            camera.allowHDR=false;camera.cullingMask=1<<10;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=Art.Tint("28415A");
            camera.transform.SetPositionAndRotation(new Vector3(0,detail?61.398f:61,-3),Quaternion.identity);
            var previous=RenderTexture.active;
            var target=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.Default,4);
            var image=new Texture2D(width,height,TextureFormat.RGB24,false);
            var previousPoses=new Pose[count];
            var previousActive=new bool[count];
            int moved=0;
            try
            {
                camera.targetTexture=target;
                for(int j=0;j<count;j++)
                {
                    var model=cast[first+j];
                    var root=model.Root;
                    previousPoses[j]=new Pose(root.localPosition,root.localRotation);
                    previousActive[j]=root.gameObject.activeSelf;
                    moved++;
                    root.gameObject.SetActive(true);
                    root.SetPositionAndRotation(new Vector3((j-(count-1)*.5f)*(detail?.62f:1.105f),60,0),
                        Quaternion.Euler(0,180+yawOffset,0));
                    model.previewMood=0;
                    for(int i=0;i<14;i++)model.Present(1.25f,Frame,gun);
                }
                // Complete skinning for every active rig before a second camera reads it.
                yield return new WaitForEndOfFrame();
                camera.Render();
                RenderTexture.active=target;
                image.ReadPixels(new Rect(0,0,width,height),0,0);
                image.Apply(false);
                string file="Roster"+shot+(1+(first-3)/5).ToString("D2")+".jpg";
                File.WriteAllBytes(Path.Combine(folder,file),image.EncodeToJPG(97));
                Debug.Log("KOPI photo="+file+" slots "+first+"-"+(first+count-1));
            }
            finally
            {
                for(int j=0;j<moved;j++)
                {
                    var root=cast[first+j].Root;
                    root.SetLocalPositionAndRotation(previousPoses[j].position,previousPoses[j].rotation);
                    root.gameObject.SetActive(previousActive[j]);
                }
                camera.targetTexture=null;
                RenderTexture.active=previous;
                RenderTexture.ReleaseTemporary(target);
                Destroy(image);
                Destroy(camera.gameObject);
            }
        }
    }
}
