using UnityEngine;
using System.Collections;
using System.IO;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // All performers at identical times. Optically isolated rows
        // give side-by-side close-ups at native resolution without a UI overlay.
        IEnumerator ExpressionQA(bool movie)
        {
            yield return new WaitForSecondsRealtime(.32f);
            Title();previewGun=0;studioPose=true;
            var camera=Art.Group(transform,"Expression review").gameObject.AddComponent<Camera>();
            camera.enabled=false;camera.orthographic=true;camera.clearFlags=CameraClearFlags.SolidColor;
            camera.allowHDR=false;camera.nearClipPlane=.1f;camera.farClipPlane=5;camera.cullingMask=1<<10;
            const int size=336,rows=(CastCount+5)/6,w=6*size,h=rows*size;
            const float span=.567f;
            float[] offsets={.02f,.055f,-.023f,.014f,.022f,.024f,.033f,.005f,0,.002f,-.015f,.003f,-.015f,-.014f,-.032f,-.026f,-.018f,-.016f,.025f};
            camera.orthographicSize=span/2;camera.aspect=6;
            var previous=RenderTexture.active;
            var target=RenderTexture.GetTemporary(w,size,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var image=new Texture2D(w,h,TextureFormat.RGB24,false);
            var path=Path.Combine(folder,"Review");
            Directory.CreateDirectory(path);
            var peaks=new float[CastCount];var blinks=new int[CastCount];var rest=new int[CastCount];
            var old=new FaceBeat[CastCount];var delta=new float[CastCount];var energy=new float[CastCount];
            var drawer=new WaitForEndOfFrame();
            try
            {
                camera.targetTexture=target;
                for(int j=0;j<CastCount;j++)
                {
                    var model=cast[j];var root=model.Root;
                    root.gameObject.SetActive(true);
                    root.SetPositionAndRotation(new Vector3((j%6-2.5f)*span,60+4*(j/6)+offsets[j],0),Quaternion.Euler(0,191,0));
                    model.ImpactRig.Greet();
                    Expect(model.ImpactRig.HasActing,castNames[j]+" face bound");
                }
                for(int n=0;n<420;n++)
                {
                    int emotion=ReelMood(n/30f);
                    for(int j=0;j<CastCount;j++)
                    {
                        var model=cast[j];
                        model.previewMood=emotion;
                        for(int sub=0;sub<2;sub++)
                        {
                            model.Present((n*2+sub)*Frame,Frame,0);
                            var f=model.ImpactRig.CurrentBeat;
                            delta[j]=Mathf.Max(delta[j],Mathf.Abs(f.open-old[j].open),Mathf.Abs(f.smile-old[j].smile));
                            if(n<85)energy[j]+=Mathf.Abs(f.gazeX-old[j].gazeX)+Mathf.Abs(f.gazeY-old[j].gazeY)+
                                Mathf.Abs(f.slant-old[j].slant)+Mathf.Abs(f.smile-old[j].smile)+Mathf.Abs(f.squint-old[j].squint);
                            if(old[j].blink<.78f && f.blink>=.78f)blinks[j]++;
                            if(emotion==3&&f.blink>.83f)rest[j]|=1;
                            if(emotion==3&&f.hurt<.08f&&f.blink<.14f)rest[j]|=2;
                            if(f.sad>.61f)rest[j]|=4;
                            if(f.focus>.91f)rest[j]|=8;
                            if(f.warm>.87f)rest[j]|=16;
                            if(emotion==4)peaks[j]=Mathf.Max(peaks[j],f.joy);
                            old[j]=f;
                        }
                    }
                    if(!movie&&n!=0&&n!=13&&n!=23&&n!=36&&n!=57&&n!=109&&n!=165&&n!=191&&n!=206&&n!=237&&n!=315&&n!=418) continue;
                    yield return drawer;
                    for(int row=0;row<rows;row++)
                    {
                        camera.backgroundColor=Art.Tint(row==1?"264051":"263953");
                        camera.transform.SetPositionAndRotation(new Vector3(0,61.669f+4*row,-2.5f),Quaternion.identity);
                        camera.Render();
                        RenderTexture.active=target;
                        image.ReadPixels(new Rect(0,0,w,size),0,(rows-1-row)*size,false);
                    }
                    image.Apply(false);
                    File.WriteAllBytes(Path.Combine(path,n.ToString("D4")+".jpg"),image.EncodeToJPG(94));
                }
                for(int j=0;j<CastCount;j++)
                {
                    Expect(energy[j]>.45f,castNames[j]+" greeting motion "+energy[j]);
                    Expect(delta[j]<.15f,castNames[j]+" smooth smile and jaw "+delta[j]);
                    Expect(blinks[j]>=2&&blinks[j]<11,castNames[j]+" blink and reflex count "+blinks[j]);
                    Expect(rest[j]==31 && peaks[j]>.85f,castNames[j]+" attention, overheat, recoil, recovery, joy and loss");
                }
            }
            finally{
                camera.targetTexture=null;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);
                Destroy(image);Destroy(camera.gameObject);studioPose=false;
            }
            foreach(var m in cast)m.Root.localPosition=Vector3.zero;
            foreach(var m in cast){m.Root.localRotation=Quaternion.identity;m.Root.gameObject.SetActive(false);}
            Title();ChooseCast(4,false);previewGun=3;inspect=0;SkipSurf();
            yield return null;
            if(!Application.isBatchMode)
            {
                yield return RosterButton(new Vector2(W-55,H*.5f-69));
                Expect(actingReel && mood==5,"lobby button starts greeting");
                yield return RosterButton(new Vector2(W-55,H*.5f-15));
                Expect(actingReel && mood==1,"advance button starts focus");
            }
            else ToggleActing();
            for(int j=0;j<CastCount;j++)
            {
                ChooseCast(j,false);
                for(int a=0;a<65;a++)
                {
                    inspect=Mathf.SmoothDamp(inspect,inspectTarget,ref inspectSpeed,.16f,Mathf.Infinity,Frame);
                    LobbyIdle(Frame);
                }
                Expect(mood==5&&inspect>.98f&&hero.model.Look==j&&previewGun==3,"select and restart "+castNames[j]);
                yield return Photo("FaceLobby"+j.ToString("D2"));
            }
            ToggleActing();
            Expect(!actingReel && inspectTarget==0 && previewGun==3,"close preview preserves loadout and dolly");
            Debug.Log("ACTING DONE errors="+errors);
            Application.Quit(errors);
        }

    }
}
