using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Process the last 3D camera, including the weapon. IMGUI (health,
        // crosshair, map and subtitles) is composited afterwards. The field is
        // presentational only and never drives the shot ray or heat budget.
        float perceived221,zoneHeat222;
        Material feverPaint221;
        Camera feverCamera221;
        CommandBuffer feverPass221;
        int copyWidth221,copyHeight221;
        bool pyramid221;
        static readonly int feverCopy221=Shader.PropertyToID("_MirageSource221");
        static readonly int zoneState222=Shader.PropertyToID("_Zone222");
        static readonly int feverState221=Shader.PropertyToID("_Fever221");

        void StopFever221()
        {
            if(feverCamera221 && feverPass221!=null)
                feverCamera221.RemoveCommandBuffer(CameraEvent.AfterEverything,feverPass221);
            feverCamera221=null;
            if(lens)lens.lateOptic221=false;
        }
        void FreeFever221()
        {
            StopFever221();
            feverPass221?.Release();feverPass221=null;
            if(feverPaint221)Destroy(feverPaint221);
        }
        void FeverFrame221()
        {
            bool exposed=zoneHeat222>0;
            bool bodyFever=perceived221>44&&examining==0&&!sunLift20&&!oracleWatch21;
            if(!playing22||phase!=Phase.Fight||!hero.alive||(!exposed&&!bodyFever)||
                flying||armoryOpen||previewSequence){
                StopFever221();return;
            }
            Camera last=hands.enabled?hands:world;
            int w=last.pixelWidth,h=last.pixelHeight;
            if(w<16||h<16){StopFever221();return;}
            if(!feverPaint221){
                var shader=Resources.Load<Shader>("Fever221");
                if(!shader||!shader.isSupported)return;
                feverPaint221=new Material(shader);
                feverPass221=new CommandBuffer{name="Heat Royale / heat distortion"};
            }
            bool blur=exposed||perceived221>68;
            if(feverCamera221!=last||copyWidth221!=w||copyHeight221!=h||blur!=pyramid221){
                StopFever221();
                feverPass221.Clear();
                copyWidth221=w;copyHeight221=h;pyramid221=blur;
                var image=new RenderTextureDescriptor(w,h,RenderTextureFormat.ARGB32,0){
                    msaaSamples=1,useMipMap=blur,autoGenerateMips=false,mipCount=blur?6:1
                };
                feverPass221.GetTemporaryRT(feverCopy221,image,blur?FilterMode.Trilinear:FilterMode.Bilinear);
                feverPass221.Blit(BuiltinRenderTextureType.CameraTarget,feverCopy221);
                if(blur)feverPass221.GenerateMips(new RenderTargetIdentifier(feverCopy221));
                feverPass221.Blit(feverCopy221,BuiltinRenderTextureType.CameraTarget,feverPaint221);
                feverPass221.ReleaseTemporaryRT(feverCopy221);
                last.AddCommandBuffer(CameraEvent.AfterEverything,feverPass221);
                feverCamera221=last;
            }
            float cooling=Max(cool22,drink22);
            feverPaint221.SetVector(feverState221,new Vector4(perceived221,clock,zoom,cooling));
            feverPaint221.SetFloat(zoneState222,zoneHeat222);
            feverPaint221.SetFloat("_Optic",lens.scope);
            lens.lateOptic221=true;
        }
    }
}
