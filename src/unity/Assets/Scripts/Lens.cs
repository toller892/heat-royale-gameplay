using UnityEngine;
namespace HeatRoyale
{
    [RequireComponent(typeof(Camera))]
    public sealed partial class Lens : MonoBehaviour
    {
        Material mat,studio,festival;
        internal Material startup;
        internal Color inspectTint;
        public bool showcase,victory;
        internal bool lateOptic221;
        public RenderTexture performer;
        public float stageTime,entry,aerial;
        public float focus,scope,focusBlend=1;
        public float heat, ice, hit,rain;
        internal float prowl,glare,dew;
        void OnDestroy(){StopLighting();if(mat)Destroy(mat);if(studio)Destroy(studio);if(festival)Destroy(festival);}
        void Awake() { InitLighting(); festival=new Material(Resources.Load<Shader>("Festival"));studio=new Material(Resources.Load<Shader>("Studio"));mat=new Material(Resources.Load<Shader>("Thermal")); }
        void OnRenderImage(RenderTexture src,RenderTexture dst)
        {
            if(startup){Graphics.Blit(src,dst,startup);return;}
            if(showcase)
            {
                festival.SetTexture("_Fighter",performer);
                festival.SetFloat("_Victory",victory?1:0);
                festival.SetFloat("_Age",stageTime);
                Graphics.Blit(src,dst,festival);return;
            }
            bool depth=source.depthTextureMode!=DepthTextureMode.None&&!source.orthographic;
            bool plain=!inClimate22&&prowl<=0&&glare<=0&&focus<=0&&aerial<=0&&entry<=0&&scope<=0&&heat<60&&ice<=0&&hit<=0&&rain<=.01f;
            if(plain){if(depth)AmbientFrame(src,dst);else Graphics.Blit(src,dst);return;}
            RenderTexture shaded=null;
            try{
                if(depth){
                    shaded=RenderTexture.GetTemporary(src.width,src.height,0,src.format);
                    AmbientFrame(src,shaded);src=shaded;
                }
                if(focus>0){studio.SetColor("_Inspect",inspectTint);studio.SetFloat("_Blend",focusBlend);studio.SetFloat("_Focus",focus);Graphics.Blit(src,dst,studio);return;}
                LensClimate22(depth);
                mat.SetFloat("_Aerial",aerial);mat.SetFloat("_Entry",entry);mat.SetFloat("_Wet",rain*(1-dew));mat.SetFloat("_Prowl",prowl);mat.SetFloat("_Glare",glare);mat.SetFloat("_Optic",lateOptic221?0:scope);
                mat.SetVector("_Levels",new Vector4((1-dew)*Mathf.InverseLerp(58,82,heat),Mathf.InverseLerp(76,96,heat),ice,hit));
                Graphics.Blit(src,dst,mat);
            }
            finally{if(shaded)RenderTexture.ReleaseTemporary(shaded);}
        }
    }
}
