#if UNITY_EDITOR
using System.Collections;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator BranStudio()
        {
            yield return null;yield return null;
            Title();SkipSurf();Zh=true;ChooseCast(Roster.Bran,false);
            lobbyTime=6.925f;HeatLobbyFrame22();
            previewGun=0;inspect=inspectTarget=1;spin=0;ignite22=-4;HeatLobbyFrame22();
            for(int i=0;i<50;i++)MenuPose(Frame);
            var mesh=System.Array.Find(hero.model.Root.GetComponentsInChildren<SkinnedMeshRenderer>(),
                s=>s.sharedMesh.name=="BranPortrait");
            Expect(mesh && mesh.bones.Length==65,"BRAN continuous neck rig");
            if(!mesh||!captureStage){Debug.LogError("BRAN no capture surface");UnityEditor.EditorApplication.Exit(1);yield break;}
            var head=mesh.bones[0];
            var probe=new Mesh();
            for(int i=0;i<3;i++)yield return null;
            var location=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../frames/bran233"));
            Directory.CreateDirectory(location);
            Vector3 chinLift=default,chinLow=default;
            IEnumerator Snapshot(string name,float turn,float pitchAdjust=0,float look=0,float magnify=1,bool ear=false){
                spin=turn;
                MenuPose(Frame);
                if(name=="field")hero.model.ImpactRig.SetBranDistanceForStudio(false,Vector3.one*800);
                var q=head.localRotation;
                head.rotation=Quaternion.AngleAxis(look,Vector3.up)*head.rotation;
                head.rotation=Quaternion.AngleAxis(pitchAdjust,hero.model.Root.right)*head.rotation;
                var center=hero.Pos+Vector3.up*1.633f;

                center.x=head.position.x;center.z=head.position.z;center.y+=.016f;
                if(ear){
                    // Split by bind-space side, then frame the nearer pinna in the posed mesh.
                    mesh.BakeMesh(probe);
                    var bind=mesh.sharedMesh.vertices;
                    var posed=probe.vertices;
                    var ids=probe.colors32;
                    var ears=new Bounds[2];
                    var count=new int[2];
                    for(int i=0;i<ids.Length;i++){
                        if(ids[i].a!=1)continue;
                        int side=bind[i].x<0?0:1;
                        var point=mesh.transform.TransformPoint(posed[i]);
                        if(count[side]++==0)ears[side]=new Bounds(point,Vector3.zero);
                        else ears[side].Encapsulate(point);
                    }
                    bool found=count[0]>0&&count[1]>0;
                    Expect(found,"BRAN both ears in "+name);
                    if(!found){head.localRotation=q;yield break;}
                    var eye=world.transform.position;
                    center=(ears[0].center-eye).sqrMagnitude<(ears[1].center-eye).sqrMagnitude
                        ?ears[0].center:ears[1].center;
                }
                world.transform.rotation=Quaternion.LookRotation(center-world.transform.position,Vector3.up);
                world.fieldOfView=46/magnify;
                lens.focus=Vector3.Distance(center,world.transform.position);
                HeatLobbyFrame22();
                // SkinnedMeshRenderer updates after the next render loop.
                yield return null;
                if(name=="field")Expect(mesh.sharedMesh.name=="BranField","BRAN field frame");
                var photo=TakeFrame();
                File.WriteAllBytes(Path.Combine(location,name+".jpg"),photo.EncodeToJPG(96));
                Destroy(photo);
                if(name=="lift"||name=="lower"){
                    mesh.BakeMesh(probe);
                    var uv=probe.uv;
                    int i=System.Array.FindIndex(uv,m=>Mathf.Abs(m.x)<1 && m.y>405);
                    if(name=="lift")chinLift=probe.vertices[i];
                    else chinLow=probe.vertices[i];
                }
                head.localRotation=q;
            }
            yield return Snapshot("front",-4);
            yield return Snapshot("turned",15);
            yield return Snapshot("quarter",27);
            yield return Snapshot("profile",82);
            yield return Snapshot("other",-93);
            yield return Snapshot("nape",143);
            yield return Snapshot("lift",86,-16,-7);
            yield return Snapshot("lower",84,16,-7);
            Expect(Vector3.Distance(chinLift,chinLow)>.024f,"BRAN chin motion "+(chinLift-chinLow).magnitude);
            yield return Snapshot("twist",32,8,31);
            yield return Snapshot("back",176);
            yield return Snapshot("lobby",9,0,0,.84f);
            for(int pose=0;pose<8;pose++){
                mood=pose;
                for(int f=0;f<58;f++)MenuPose(Frame);
                var e=hero.model.ImpactRig.CurrentBeat;
                Expect(e.smile>=0&&e.smile<.72f && e.squint<=.28f &&
                    (pose!=1||e.focus>.85f)&&(pose!=6||e.smile>.45f)&&
                    (pose!=7||e.sad>.5f),"BRAN expression "+pose+" smile="+e.smile);
                if(pose==1||pose==5||pose==6)yield return Snapshot("pose"+pose,-4);
            }
            mood=0;fps=false;
            var portrait=hero.model.ImpactRig;
            portrait.SetBranDistanceForStudio(false,Vector3.one*800);
            Expect(mesh.sharedMesh.name=="BranField"&&mesh.sharedMesh.bindposeCount==65,"BRAN field rig switches at range");
            yield return Snapshot("field",20);
            portrait.SetBranDistanceForStudio(true,head.position);
            Expect(mesh.sharedMesh.name=="BranPortrait","BRAN portrait restored");
            bool close=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-branClose")>=0;
            if(close||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-branMotion")>=0)
                yield return BranMotion(head,Path.Combine(location,close?"close":"motion"),close);
            yield return CompareCrowns(location);
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-branEars")>=0){
                yield return Snapshot("earLeft",82,magnify:4.2f,ear:true);
                yield return Snapshot("earRight",-93,magnify:4.2f,ear:true);
                yield return Snapshot("earRear",143,magnify:4.2f,ear:true);
            }
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-branDetail")>=0)
                yield return BranDetails(mesh,head,location);
            Destroy(probe);
            Begin();WaitSteps(18);
            Expect(hero.alive&&hero.model.Look==Roster.Bran&&team.Count==16,"BRAN combat");
            Debug.Log("BRAN studio done errors="+errors+" at "+location);
            UnityEditor.EditorApplication.Exit(errors);
        }

        // Frame in BRAN's bind space. The camera follows the posed head, so
        // either inspection sequence can precede these four matching shots.
        IEnumerator BranDetails(SkinnedMeshRenderer mesh,Transform head,string path)
        {
            var surface=mesh.sharedMaterial.GetTexture("_BranSurface") as Texture2D;
            Expect(surface && surface.width==1024 && surface.height==1024 && surface.mipmapCount==11 &&
                   surface.filterMode==FilterMode.Trilinear,"BRAN material data and mip chain");
            var saved=new MaterialPropertyBlock();
            mesh.GetPropertyBlock(saved);
            var pose=new MaterialPropertyBlock();
            mesh.GetPropertyBlock(pose);
            pose.SetVector("_Expression",new Vector4(.26f,0,0,0));
            pose.SetVector("_EyeLine",Vector4.zero);
            pose.SetVector("_BranAction",Vector4.zero);
            mesh.SetPropertyBlock(pose);
            var body=hero.body.transform;
            var rotation=body.rotation;
            var bind=mesh.sharedMesh.bindposes[0];
            lobbyTime=6.925f;
            IEnumerator Detail(string name,float yaw,Vector3 target,float height)
            {
                body.rotation=Quaternion.Euler(0,234+yaw,0);
                var frame=head.localToWorldMatrix*bind;
                var center=frame.MultiplyPoint3x4(target);
                var offset=frame.MultiplyVector(Quaternion.Euler(0,-yaw,0)*Vector3.forward);
                var up=frame.MultiplyVector(Vector3.up);
                world.transform.SetPositionAndRotation(center+offset,Quaternion.LookRotation(-offset,up));
                lens.focus=offset.magnitude;
                world.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(height*.5f*up.magnitude/lens.focus);
                HeatLobbyFrame22();
                yield return null;
                var photo=TakeFrame();
                File.WriteAllBytes(Path.Combine(path,name+".jpg"),photo.EncodeToJPG(99));
                Destroy(photo);
                Expect(mesh.sharedMesh.name=="BranPortrait","BRAN portrait detail "+name);
            }
            yield return Detail("detailFront",0,new Vector3(0,1.655f,.072f),.275f);
            yield return Detail("detailQuarter",32,new Vector3(0,1.655f,.055f),.275f);
            yield return Detail("detailEye",9,new Vector3(-.039f,1.694f,.071f),.061f);
            yield return Detail("detailHair",12,new Vector3(0,1.771f,.058f),.141f);
            pose.SetVector("_EyeLine",new Vector4(1f,0,0,0));
            mesh.SetPropertyBlock(pose);
            yield return Detail("detailBlink",9,new Vector3(-.039f,1.694f,.071f),.061f);
            body.rotation=rotation;
            mesh.SetPropertyBlock(saved);
        }

        // Orthographic camera. All three models use one scale and light.
        IEnumerator CompareCrowns(string path)
        {
            int[] castIds={3,Roster.Bran,2};
            var prev=new Pose[3];
            var active=new bool[3];
            var cam=Art.Group(transform,"Crown reference").gameObject.AddComponent<Camera>();
            cam.enabled=false;cam.orthographic=true;cam.orthographicSize=.255f;
            cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Art.Tint("354C63");
            cam.nearClipPlane=.1f;cam.farClipPlane=6;cam.cullingMask=1<<10;
            cam.transform.SetPositionAndRotation(new Vector3(0,61.657f,-2),Quaternion.identity);
            const int width=1620,height=640;
            var rt=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            cam.aspect=(float)width/height;cam.targetTexture=rt;
            var tex=new Texture2D(width,height,TextureFormat.RGB24,false);
            for(int j=0;j<3;j++){
                var model=cast[castIds[j]];
                Transform r=model.Root;
                prev[j]=new Pose(r.localPosition,r.localRotation);
                active[j]=r.gameObject.activeSelf;r.gameObject.SetActive(true);
                r.SetPositionAndRotation(new Vector3((j-1)*.417f+(j==0?.067f:j==1?.033f:0),60+(j==0?-.017f:j==1?.031f:-.038f),0),Quaternion.Euler(0,278,0));
                model.previewMood=0;
                for(int k=0;k<33;k++)model.Present(1.25f,Frame,0);
            }
            yield return null;
            var old=RenderTexture.active;
            cam.Render();RenderTexture.active=rt;
            tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();
            File.WriteAllBytes(Path.Combine(path,"profiles.jpg"),tex.EncodeToJPG(98));
            RenderTexture.active=old;cam.targetTexture=null;
            RenderTexture.ReleaseTemporary(rt);Destroy(cam.gameObject);Destroy(tex);
            for(int j=0;j<3;j++){
                var root=cast[castIds[j]].Root;
                root.SetLocalPositionAndRotation(prev[j].position,prev[j].rotation);
                root.gameObject.SetActive(active[j]);
            }
        }

        // Replay the same portrait rig on a fixed visual clock. The two
        // additional nods exercise the contact area under the chin.
        IEnumerator BranMotion(Transform head,string path,bool close)
        {
            Directory.CreateDirectory(path);
            hero.model.ImpactRig.Greet();
            hero.model.previewMood=0;
            const float dt=1/30f;
            float Ease(float t,float a,float b)=>Mathf.SmoothStep(0,1,Mathf.InverseLerp(a,b,t));
            float Bell(float t,float peak,float span)=>Mathf.Exp(-Mathf.Pow((t-peak)/span,2));
            for(int i=0;i<240;i++){
                float t=i*dt;
                float orbit=86*Ease(t,.58f,2.64f)-141*Ease(t,4.53f,6.98f)+51*Ease(t,6.94f,8.1f);
                float glance=10*Bell(t,1.35f,.5f)-9*Bell(t,5.4f,.51f);
                float pitch=-14*Bell(t,3.04f,.378f)+12*Bell(t,3.97f,.364f)-2*Bell(t,5.93f,.67f);
                lobbyTime=6.92f+t;
                hero.body.transform.rotation=Quaternion.Euler(0,234+orbit,0);
                hero.model.Present(t+2,dt,0);
                var q=head.localRotation;
                head.rotation=Quaternion.AngleAxis(glance,Vector3.up)*head.rotation;
                head.rotation=Quaternion.AngleAxis(pitch,hero.model.Root.right)*head.rotation;
                var center=head.position;center.y=hero.Pos.y+(close?1.642f:1.651f);
                world.transform.rotation=Quaternion.LookRotation(center-world.transform.position,Vector3.up);
                world.fieldOfView=close?28.5f+.85f*Mathf.Cos(.785398f*t):44+1.55f*Mathf.Cos(.785398f*t);
                lens.focus=Vector3.Distance(center,world.transform.position);
                HeatLobbyFrame22();
                yield return null;
                var shot=TakeFrame();
                File.WriteAllBytes(Path.Combine(path,i.ToString("D4")+".jpg"),shot.EncodeToJPG(95));
                Destroy(shot);
                head.localRotation=q;
            }
            Debug.Log("BRAN 240 motion frames");
        }
    }
}
namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        internal void SetBranDistanceForStudio(bool stage,Vector3 at)=>portrait.Range(stage,at);
    }
}
#endif
