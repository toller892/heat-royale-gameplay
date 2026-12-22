using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Lens
    {
        Material air17;
        void RidgeFrame17(RenderTexture src,RenderTexture dst,float hf)
        {
            if(!air17)air17=new Material(Resources.Load<Shader>("ForestAir17"));
            air17.SetMatrix("_FromCam16",source.transform.localToWorldMatrix);
            air17.SetVector("_KopiLens",new Vector4(hf*source.aspect,hf,0,0));
            var air=RenderTexture.GetTemporary(Mathf.Max(1,src.width/2),Mathf.Max(1,src.height/2),0,
                RenderTextureFormat.ARGBHalf,RenderTextureReadWrite.Linear);
            try{
                air.filterMode=FilterMode.Bilinear;
                air.wrapMode=TextureWrapMode.Clamp;
                Graphics.Blit(src,air,air17);
                contact.SetTexture("_Forest17",air);
                contact.SetTexture("_Halo15",Texture2D.blackTexture);
                Graphics.Blit(src,dst,contact);
            }finally{
                contact.SetTexture("_Forest17",Texture2D.blackTexture);
                RenderTexture.ReleaseTemporary(air);
            }
        }
    }
}
