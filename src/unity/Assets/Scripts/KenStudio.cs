#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Use the same head-relative framing before and after skinning in
        // native coordinates, independent of the idle animation and FOV.
        IEnumerator KenStudio()
        {
            yield return null;
            yield return null;
            Title();SkipSurf();Zh=true;ChooseCast(Roster.Ken,false);
            lobbyTime=6.925f;previewGun=0;inspect=inspectTarget=1;
            spin=0;ignite22=-4;HeatLobbyFrame22();
            for(int i=0;i<50;i++)MenuPose(Frame);
            var rig=hero.model.ImpactRig;
            var face=System.Array.Find(hero.model.Root.GetComponentsInChildren<SkinnedMeshRenderer>(),
                f=>f.sharedMesh && f.sharedMesh.name=="KenPortrait");
            Expect(face && face.bones[0]==rig.PortraitHead && face.sharedMesh.subMeshCount==2 &&
                   face.sharedMaterials.Length==2 && rig.HasActing,"KEN head attachment and glasses");
            if(!face||!captureStage){UnityEditor.EditorApplication.Exit(1);yield break;}
            void CheckNeck(){
                var mesh=face.sharedMesh;
                var parts=mesh.colors32;
                var weights=mesh.boneWeights;
                bool jaw=false,throat=false,collar=false;
                bool attached=face.bones.Length==65 && mesh.bindposeCount==65;
                for(int i=0;i<parts.Length;i++){
                    var w=weights[i];
                    if(parts[i].a!=7){
                        attached &= w.boneIndex0==0 && w.weight0>.9999f;
                        continue;
                    }
                    jaw |= w.weight0>.99f;
                    throat |= w.weight1>.55f;
                    collar |= w.weight2>.99f;
                    attached &= Mathf.Abs(w.weight0+w.weight1+w.weight2-1)<.0001f;
                }
                Expect(attached&&jaw&&throat&&collar,mesh.name+" KEN head, throat and collar weights");
            }
            CheckNeck();
            var map=face.sharedMaterial.GetTexture("_KenSurface") as Texture2D;
            Expect(map && map.width==1024 && map.height==1024 && map.mipmapCount==11 && map.filterMode==FilterMode.Trilinear,
                "KEN material detail and mip chain");
            var path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../frames/ken237"));
            Directory.CreateDirectory(path);
            var body=hero.body.transform;
            var bind=face.sharedMesh.bindposes[0];
            Matrix4x4 Anchor()=>rig.PortraitHead.localToWorldMatrix*bind;
            var saved=new MaterialPropertyBlock();
            face.GetPropertyBlock(saved);
            var pose=new MaterialPropertyBlock();
            face.GetPropertyBlock(pose);
            pose.SetVector("_Expression",new Vector4(.333f,0,0,0));
            pose.SetVector("_EyeLine",Vector4.zero);
            face.SetPropertyBlock(pose);
            for(int i=0;i<3;i++)yield return null;
            void Capture(string file,int quality){
                var photo=TakeFrame();
                File.WriteAllBytes(Path.Combine(path,file+".jpg"),photo.EncodeToJPG(quality));
                Destroy(photo);
            }
            IEnumerator Snapshot(string name,float yaw,Vector3 target,float height){
                body.rotation=Quaternion.Euler(0,234+yaw,0);
                var center=Anchor().MultiplyPoint3x4(target);
                var offset=Anchor().MultiplyVector(Quaternion.Euler(0,-yaw,0)*Vector3.forward);
                world.transform.SetPositionAndRotation(center+offset,Quaternion.LookRotation(-offset,Anchor().MultiplyVector(Vector3.up)));
                lens.focus=offset.magnitude;
                world.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(height*.5f*Anchor().MultiplyVector(Vector3.up).magnitude/lens.focus);
                HeatLobbyFrame22();
                yield return null;
                Capture(name,99);
            }
            var skull=new Vector3(0,1.674f,-.007f);
            yield return Snapshot("front",0,skull,.386f);
            yield return Snapshot("quarter",31,skull,.386f);
            yield return Snapshot("profile",87,skull,.386f);
            yield return Snapshot("other",-92,skull,.386f);
            yield return Snapshot("nape",143,skull,.386f);
            yield return Snapshot("back",180,skull,.386f);
            yield return Snapshot("portrait",17,new Vector3(0,1.603f,.006f),.540f);
            var eye=new Vector3(-.040f,1.692f,.075f);
            yield return Snapshot("detailFront",0,new Vector3(0,1.657f,.068f),.272f);
            yield return Snapshot("detailQuarter",32,new Vector3(0,1.657f,.061f),.272f);
            yield return Snapshot("detailEye",9,eye,.064f);
            yield return Snapshot("detailHair",12,new Vector3(0,1.776f,.054f),.148f);
            yield return Snapshot("detailEar",88,new Vector3(-.096f,1.661f,-.015f),.102f);
            pose.SetVector("_EyeLine",new Vector4(1,0,0,0));
            face.SetPropertyBlock(pose);
            yield return Snapshot("detailBlink",9,eye,.064f);
            face.SetPropertyBlock(saved);
            for(int state=0;state<8;state++){
                mood=state;
                bool subtle=true;
                for(int j=0;j<55;j++){
                    MenuPose(Frame);
                    var e=rig.CurrentBeat;
                    subtle &= e.smile>=0 && e.smile<=.42f && e.squint==0;
                }
                float weight=rig.CurrentBeat.smile;
                Expect(subtle && (state!=0&&state!=5&&state!=6||weight>.24f),
                    "KEN expression "+state+" smile="+weight);
                if(state==1||state==5||state==6)
                    yield return Snapshot("pose"+state,0,skull,.386f);
            }
            mood=0;fps=false;
            rig.KenStudioDistance(false,Vector3.one*800);
            Expect(face.sharedMesh.name=="KenField"&&face.sharedMesh.subMeshCount==2,"KEN field rig");
            CheckNeck();
            yield return Snapshot("field",31,skull,.386f);
            rig.KenStudioDistance(true,rig.PortraitHead.position);
            Expect(face.sharedMesh.name=="KenPortrait","KEN portrait restored");
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-kenClose")>=0){
                Directory.CreateDirectory(Path.Combine(path,"close"));
                hero.model.previewMood=0;rig.Greet();
                const float dt=1/30f;
                float Ease(float t,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
                float Bell(float t,float p,float d)=>Mathf.Exp(-Mathf.Pow((t-p)/d,2));
                var head=rig.PortraitHead;
                for(int i=0;i<240;i++){
                    float t=i*dt;
                    float yaw=82*Ease(t,.63f,2.7f)-135*Ease(t,4.45f,6.68f)+53*Ease(t,6.72f,7.93f);
                    lobbyTime=6.925f+t;
                    body.rotation=Quaternion.Euler(0,234+yaw,0);
                    hero.model.Present(t+2,dt,0);
                    var q=head.localRotation;
                    head.rotation=Quaternion.AngleAxis(8*Bell(t,1.42f,.48f)-6*Bell(t,5.8f,.53f),Vector3.up)*head.rotation;
                    head.rotation=Quaternion.AngleAxis(-12*Bell(t,3.1f,.38f)+10*Bell(t,3.9f,.34f),hero.model.Root.right)*head.rotation;
                    var center=Anchor().MultiplyPoint3x4(skull);
                    var direction=Quaternion.Euler(0,234,0)*Vector3.forward;
                    world.transform.SetPositionAndRotation(center+direction,Quaternion.LookRotation(-direction,Vector3.up));
                    lens.focus=1f;
                    world.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan((.194f+.005f*Mathf.Cos(.785398f*t))*Anchor().MultiplyVector(Vector3.up).magnitude);
                    HeatLobbyFrame22();
                    yield return null;
                    Capture("close/"+i.ToString("D4"),96);
                    head.localRotation=q;
                }
                Debug.Log("KEN 240 motion frames");
            }
            Begin();WaitSteps(18);
            Expect(hero.alive&&hero.model.Look==Roster.Ken&&team.Count==16,"KEN combat");
            Debug.Log("KEN studio done errors="+errors+" at "+path);
            UnityEditor.EditorApplication.Exit(errors);
        }
    }

    internal sealed partial class CastRig
    {
        internal void KenStudioDistance(bool stage,Vector3 at)=>portrait.Range(stage,at);
    }
}
#endif
