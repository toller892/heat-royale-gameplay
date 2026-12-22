using System.Collections;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator MaterialReview()
        {
            yield return new WaitForSecondsRealtime(.4f);
            const float dt=1f/60;
            Zh=true;
            for(int i=0;i<3;i++){
                Title();ChooseCast(i);previewGun=i==0?1:i==1?3:2;
                for(int k=0;k<36;k++)hero.model.Present(1.4f,dt,previewGun);
                var pos=new Vector3(1f,.877f,-10.10f);
                var at=hero.Pos;
                float angle=Mathf.Atan2(at.x-pos.x,at.z-pos.z)*Mathf.Rad2Deg;
                float right=Mathf.Atan(Mathf.Min(.42f,.235f*world.aspect)*2f*Mathf.Tan(25.6f*Mathf.Deg2Rad))*Mathf.Rad2Deg;
                hero.body.transform.rotation=Quaternion.Euler(0,242,0);
                world.transform.SetPositionAndRotation(pos,Quaternion.Euler(-.72f,angle-right,0));
                lens.focus=Vector3.Dot(at-pos,world.transform.forward);
                yield return Photo("Fit"+i);
                studioPose=true;
                var head=hero.model.ImpactRig.SkullCenter;
                pos=at+(pos-at)*.23f;pos.y=head.y-.014f;
                world.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(head-pos));
                world.fieldOfView=35; lens.focus=Vector3.Distance(head,pos);
                yield return Photo("Portrait"+i);
                studioPose=false;
            }
            Title();ChooseCast(0);LobbyLineup(1.2f);yield return Photo("Trio");studioPose=false;
            Title();ChooseCast(1);fps=false;
            Begin();WaitSteps(60);
            yield return Photo("SunMatch");
            for(int j=0;j<=2;j++){
                weather.SetPlan(0,0);
                var moment=j==0?3:j==1?26:39;
                weather.At(moment,hero.Pos,false);lens.rain=weather.rain;
                studioPose=true;hero.model.Root.gameObject.SetActive(false);
                world.transform.SetPositionAndRotation(new Vector3(1.9f,1.49f,-9.38f),Quaternion.Euler(5.1f,-10,0));
                world.fieldOfView=68;yield return null;yield return null;
                yield return Photo("Square"+j);
                var rt=Shader.GetGlobalTexture("_RainMirror") as RenderTexture;
                if(j==2){
                    Expect(rt&&rt.IsCreated()&&Shader.GetGlobalFloat("_RainWeight")>.9f,"rain mirror online");
                    if(rt){
                        var old=RenderTexture.active;
                        var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
                        try{
                            RenderTexture.active=rt;
                            tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
                            System.IO.File.WriteAllBytes(System.IO.Path.Combine(folder,"Mirror.jpg"),tex.EncodeToJPG(94));
                        }finally{ RenderTexture.active=old;Destroy(tex); }
                    }
                    for(int k=0;k<15;k++)yield return null;
                    double start=Time.realtimeSinceStartupAsDouble;
                    for(int k=0;k<120;k++)yield return null;
                    Debug.Log("RAIN SQUARE 120 frames "+(120/(Time.realtimeSinceStartupAsDouble-start)).ToString("F1")+" fps");
                }else Expect(!rt&&Shader.GetGlobalFloat("_RainWeight")==0,"dry mirror offline");
                world.transform.SetPositionAndRotation(new Vector3(-3.52f,1.35f,-4.36f),Quaternion.Euler(3,68,0));
                yield return null;yield return null;yield return Photo("Lane"+j);
                lens.rain=0;
                world.transform.SetPositionAndRotation(new Vector3(-3.43f,1.67f,1.41f),Quaternion.Euler(4.5f,17,0));
                yield return null;yield return null;yield return Photo("Room"+j);
            }
            studioPose=false;Title();ChooseCast(2);fps=true;Range();WaitSteps(32);
            yield return Photo("FirstPerson");
            Expect(world.enabled&&hands.enabled&&hero.armed,"first person armed");
            CycleRangeWeather();
            for(int k=0;k<100;k++){WaitSteps(2);yield return null;}
            pitch=8;WaitSteps(8);
            yield return Photo("RangeMonsoon");
            Expect(weather.sky==3&&weather.rain>.95f&&Climate.Radius==52&&hero.armed,"range rain does not start the zone");
            Expect(Shader.GetGlobalFloat("_RainWeight")>.9f,"first-person ground reflections");
            CycleRangeWeather();
            for(int k=0;k<100;k++){WaitSteps(2);yield return null;}
            yield return Photo("RangeSun");
            Expect(weather.sky==2&&weather.sun>.95f&&Shader.GetGlobalFloat("_RainWeight")==0,"heatwave releases rain resources");
            CycleRangeWeather();WaitSteps(3);
            Expect(weather.sky==0,"range clear");
            CycleRangeWeather();Range();WaitSteps(2);
            Expect(weather.sky==0&&rangeSky==0,"reset clears preview");
            Debug.Log("MATERIAL DONE errors="+errors);
            Application.Quit(errors);
        }
    }
}
