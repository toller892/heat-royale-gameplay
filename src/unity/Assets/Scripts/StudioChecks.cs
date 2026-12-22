using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator StudioChecks(int slot=Roster.Summer)
        {
            int away=slot==Roster.Bran?Roster.Ken:Roster.Bran;
            string actor=Roster.Names[slot];
            string title=actor+" 2.0 / "+(slot==Roster.Ken?"Helio":slot==Roster.Bran?"Strait":"Solstice");
            string prefix=actor.ToLowerInvariant();
            IEnumerator Shot(string name)=>Photo(name.Replace("summer-",prefix+"-"));
            yield return null;
            Title();SkipSurf();Zh=true;ChooseCast(slot,false);
            var liveModel=hero.model;
            ChooseCast(away,false);
            Expect(!liveModel.Root.gameObject.activeSelf&&hero.model.Look==away,actor+" hidden on roster change");
            ChooseCast(slot,false);
            Expect(hero.model==liveModel&&liveModel.Root.gameObject.activeInHierarchy&&arms.Look==slot
                &&portraits[slot]&&portraits[slot].IsCreated(),actor+" reselected with arms and live portrait");
            lobbyTime=6.9f;HeatLobbyFrame22();
            for(int i=0;i<54;i++)MenuPose(Frame);
            Expect(hero.model.Look==slot&&hero.model.ImpactRig.HasActing,actor+" selectable and expressive");
            var baked=new Mesh();
            CheckRosterRunner(actor,baked,new System.Collections.Generic.HashSet<Mesh>());
            var skins=liveModel.Root.GetComponentsInChildren<SkinnedMeshRenderer>();
            int channels=0;
            foreach(var skin in skins)channels+=skin.sharedMesh.blendShapeCount;
            Expect(channels==8,actor+" expression channels "+channels);
            var mainSkin=liveModel.Root.Find("Runner").GetComponent<SkinnedMeshRenderer>();
            var layer=mainSkin.sharedMaterial;
            Expect(mainSkin.bones.Length==65 && mainSkin.sharedMesh.bindposeCount==65 &&
                mainSkin.sharedMesh.name==title && mainSkin.sharedMaterials.Length==(slot==Roster.Bran?1:2) &&
                layer.mainTexture && layer.mainTexture.width==2048 && layer.GetTexture("_Packed") &&
                layer.GetTexture("_Packed").width==2048, actor+" runtime skeleton and both atlases");
            // Check the actual render weights in addition to the requested moods.
            float[] Weights(){
                var values=new float[channels];
                int n=0;
                foreach(var skin in skins)
                    for(int k=0;k<skin.sharedMesh.blendShapeCount;k++)values[n++]=skin.GetBlendShapeWeight(k);
                return values;
            }
            var initial=Weights();float maxDelta=0;
            yield return Shot("summer-lobby");
            inspect=inspectTarget=1;previewGun=0;HeatLobbyFrame22();
            for(int i=0;i<36;i++)MenuPose(Frame);
            yield return Shot("summer-close");
            studioPose=true;HeatLobbyFrame22();
            var anchor=hero.Pos;
            // Keep the same head framing through the turn, including the high knot.
            void Studio(float angle,float h=1.633f,float distance=.98f,float tilt=0){
                hero.body.transform.rotation=Quaternion.Euler(0,angle+192,0);
                if(slot!=Roster.Summer && h==1.633f)h=1.675f;
                var target=anchor+new Vector3(0,h,0);
                var view=Quaternion.Euler(tilt,0,0);
                world.transform.SetPositionAndRotation(target+view*(Vector3.back*distance),view);
                world.fieldOfView=31;
                lens.focus=distance;
                lens.portraitHead=hero.model.ImpactRig.PortraitHead;
            }
            Studio(0);yield return Shot("summer-greeting");
            for(int i=0;i<147;i++)MenuPose(Frame);
            var align=hero.model.ImpactRig.StudioAlignment;
            float bank=Mathf.DeltaAngle(0f,align.eulerAngles.z);
            Expect(Mathf.Abs(bank)<.65f,"settled head angle "+bank);
            Studio(0);
            yield return Shot("summer-front");
            if(slot==Roster.Ken){
                // Photograph both live rigs in the same camera without affecting selection.
                var first=cast[Roster.Ken];var second=cast[Roster.Bran];
                Transform l=first.Root,r=second.Root;
                var lp=new Pose(l.localPosition,l.localRotation);
                var rp=new Pose(r.localPosition,r.localRotation);
                bool wasActive=r.gameObject.activeSelf;
                try{
                    r.gameObject.SetActive(true);
                    Expect(l.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh !=
                           r.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh,"separate studio meshes");
                    void FramePair(float height,float range,float gap,float turn){
                        Studio(0,height,range);
                        l.SetPositionAndRotation(anchor-Vector3.right*gap,Quaternion.Euler(0,192-turn,0));
                        r.SetPositionAndRotation(anchor+Vector3.right*gap,Quaternion.Euler(0,192+turn,0));
                        lens.portraitHead=null;
                    }
                    FramePair(1.535f,1.52f,.314f,20);
                    for(int j=0;j<130;j++)second.Present(j*Frame,Frame,0);
                    yield return Photo("ken-and-bran");
                    FramePair(1.614f,1.216f,.254f,28);
                    yield return Photo("ken-and-bran-detail");
                    FramePair(1.245f,2.52f,.383f,30);
                    yield return Photo("ken-and-bran-uniforms");
                    FramePair(1.39f,2.21f,.35f,163);
                    yield return Photo("ken-and-bran-packs");
                    FramePair(.951f,3.91f,.48f,23);
                    yield return Photo("ken-and-bran-full");
                }finally{
                    l.SetLocalPositionAndRotation(lp.position,lp.rotation);
                    r.SetLocalPositionAndRotation(rp.position,rp.rotation);
                    r.gameObject.SetActive(wasActive);
                    Studio(0);
                }
            }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-summerTurntable")>=0)
            {
                // A closed orbit of the settled model, independent of the host frame rate.
                var end=new WaitForEndOfFrame();
                var spin=System.IO.Directory.CreateDirectory(System.IO.Path.Combine(folder,"SummerTurntable"));
                const int frames=270;
                for(int i=0;i<frames;i++)
                {
                    float t=(float)i/frames;
                    float angle=360*t-31*Mathf.Sin(2*Mathf.PI*t);
                    Studio(angle,1.633f,1.025f);
                    yield return end;
                    var frame=TakeFrame();
                    System.IO.File.WriteAllBytes(System.IO.Path.Combine(spin.FullName,i.ToString("D4")+".jpg"),frame.EncodeToJPG(97));
                    Destroy(frame);
                }
                Debug.Log(actor+" turntable frames="+frames);
            }
            Studio(0,1.55f,1.44f);yield return Shot("summer-rest");
            Studio(33);yield return Shot("summer-angle");
            Studio(-46);yield return Shot("summer-turn");
            Studio(88);yield return Shot("summer-side");
            Studio(168,1.42f,2.03f);yield return Shot("summer-back");
            Studio(134,1.675f,1.02f,32);yield return Shot("summer-top");
            Studio(0,.93f,3.68f);yield return Shot("summer-body");
            Studio(-18,1.50f,1.65f);yield return Shot("summer-waist");
            foreach(int j in new[]{1,2,3,4,5,6,7,0}){
                mood=j;
                for(int i=0;i<36;i++)MenuPose(Frame);
                var f=hero.model.ImpactRig.CurrentBeat;
                var actual=Weights();
                for(int k=0;k<channels;k++)maxDelta=Mathf.Max(maxDelta,Mathf.Abs(actual[k]-initial[k]));
                Expect(f.smile>=0&&f.smile<=1&&f.open>=0&&f.open<=1&&(j!=6||f.smile>(slot==Roster.Ken?.28f:.45f))&&(j!=1||f.focus>.85f)&&(j!=7||f.sad>.4f),"expression "+j);
                Studio(8);yield return Shot("summer-mood"+j);
            }
            Expect(maxDelta>1,actor+" visible expression weight change "+maxDelta);
            studioPose=false;fps=true;Range();WaitSteps(44);yield return Shot("summer-fps");
            Expect(hands.enabled&&arms.Root.gameObject.activeInHierarchy&&!liveModel.Root.gameObject.activeSelf,actor+" first-person visibility");
            var gloves=arms.Root.GetComponentsInChildren<SkinnedMeshRenderer>();
            Expect(gloves.Length>=2 && gloves[0].sharedMesh.vertexCount>300 && gloves[1].sharedMesh.vertexCount>300,
                actor+" two fitted gloves");
            ChangeCamera();WaitSteps(32);yield return Shot("summer-third");
            Expect(!fps&&hero.model.Look==slot&&hero.model.Root.gameObject.activeInHierarchy,actor+" visible in third person");
            // Observe the same live grip from the side, without advancing the match.
            IEnumerator Side(string name){
                var cam=world.transform;
                var pos=cam.position;var rotation=cam.rotation;float fov=world.fieldOfView;
                var basis=hero.body.transform;
                var from=hero.Pos+basis.rotation*new Vector3(-1.53f,1.40f,1.04f);
                var aim=hero.Pos+basis.rotation*new Vector3(0,1.31f,.20f);
                studioPose=true;cam.SetPositionAndRotation(from,Quaternion.LookRotation(aim-from));
                world.fieldOfView=37;
                yield return Shot(name);
                cam.SetPositionAndRotation(pos,rotation);world.fieldOfView=fov;studioPose=false;
            }
            EquipTestGun(1,2);WaitSteps(34);
            Expect(hero.IsGun&&hero.WeaponId(hero.weapon)==1&&liveModel.PadError<.002f,actor+" assault rifle seated");
            yield return Side("summer-grip");
            ClickSight();WaitSteps(25);
            float trigger=liveModel.TriggerError,support=liveModel.SupportError;
            Expect(aiming&&zoom>.99f&&!InScope&&liveModel.Root.gameObject.activeInHierarchy&&trigger<.012f&&support<.032f,
                actor+" ADS grip errors "+trigger+" "+support);
            yield return Shot("summer-ads");
            int rounds=hero.Loaded;
            WaitSteps(1,true);WaitSteps(20);Reload(hero,true);
            WaitSteps(Mathf.RoundToInt(hero.Seconds(hero.weapon)*.47f/Frame));
            Expect(hero.Reloading&&!aiming&&hero.Loaded==rounds-1&&liveModel.SupportError<.035f,
                actor+" fired, lowered sight and reached magazine, error "+liveModel.SupportError);
            yield return Side("summer-reload");
            WaitSteps(Mathf.CeilToInt(hero.reload/Frame)+6);
            Expect(!hero.Reloading&&hero.Loaded==rounds,actor+" reload completed");
            var start=hero.Pos;
            for(int i=0;i<40;i++)Tick(Frame,Vector3.forward,false,false);
            Expect(!fps&&(hero.Pos-start).sqrMagnitude>1f&&hero.velocity.sqrMagnitude>1f,actor+" running in third person");
            yield return Shot("summer-run");
            hero.QueueJump();WaitSteps(17);
            Expect(!hero.grounded&&hero.Pos.y-start.y>1&&hero.IsGun,actor+" armed jump");
            CheckRosterRunner(actor+" airborne",baked,new System.Collections.Generic.HashSet<Mesh>());
            Destroy(baked);
            yield return Shot("summer-jump");
            WaitSteps(37);
            Expect(hero.grounded&&liveModel.Root.gameObject.activeInHierarchy,actor+" landed in third person");
            ChangeCamera();WaitSteps(12);Begin();WaitSteps(12);yield return Shot("summer-fps-empty");
            ChangeCamera();WaitSteps(12);yield return Shot("summer-fight");
            Expect(hero.alive&&hero.model.Look==slot&&team.Count==16,actor+" spawned");
            Debug.Log(actor+" DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
