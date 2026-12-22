using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // The main shadow cascades follow the player. For the air between the
        // camera and those surfaces we need the whole ridge, including trees
        // behind the camera. Cache the two surrounding solar positions.
        const int SunSteps17=72;
        readonly int[] sunFrames17={-1,-1};
        readonly Matrix4x4[] sunMatrices17=new Matrix4x4[2];
        readonly RenderTexture[] sunMaps17=new RenderTexture[2];
        Material sunPass17;
        static Quaternion SunArc17(float t)=>Quaternion.Euler(19f+20f*t,221f+24f*t,0);
        void TraceSun17(int step)
        {
            int slot=step&1;
            var map=sunMaps17[slot];
            if(map&&map.IsCreated()&&sunFrames17[slot]==step)return;
            if(!sunPass17)sunPass17=new Material(Resources.Load<Shader>("RidgeShadow17"));
            if(!map){
                map=sunMaps17[slot]=new RenderTexture(1024,1024,0,RenderTextureFormat.RHalf,RenderTextureReadWrite.Linear){
                    name="Langkawi canopy "+slot,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
                };
            }
            if(!map.IsCreated())map.Create();
            Vector3 toSun=SunArc17((float)step/SunSteps17)*Vector3.back;
            Vector3 x=Vector3.Cross(Vector3.up,toSun).normalized;
            Vector3 y=Vector3.Cross(toSun,x);
            Matrix4x4 m=Matrix4x4.identity;
            m.SetRow(0,new Vector4(x.x/232,x.y/232,x.z/232,.5f));
            m.SetRow(1,new Vector4(y.x/174,y.y/174,y.z/174,.435f));
            m.SetRow(2,new Vector4(toSun.x,toSun.y,toSun.z,136f));
            using(var cb=new CommandBuffer{name="Langkawi • light through canopy"}){
                cb.SetRenderTarget(map);
                cb.ClearRenderTarget(false,true,Color.clear);
                cb.SetGlobalMatrix("_WriteSun17",m);
                foreach(var r in islandWorld16.GetComponentsInChildren<MeshRenderer>()){
                    if(!r.enabled||r.shadowCastingMode==ShadowCastingMode.Off||!r.sharedMaterial||
                        r.sharedMaterial.renderQueue>2500||r.transform.IsChildOf(cabins16[0])||
                        r.transform.IsChildOf(cabins16[1])||!r.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh)continue;
                    var mesh=f.sharedMesh;
                    for(int s=0;s<mesh.subMeshCount;s++)cb.DrawMesh(mesh,r.localToWorldMatrix,sunPass17,s,0);
                }
                Graphics.ExecuteCommandBuffer(cb);
            }
            sunMatrices17[slot]=m;sunFrames17[slot]=step;
        }
        void LightAir17(float t)
        {
            if(!cabins16[1])return;
            int frame=Mathf.FloorToInt(t*SunSteps17);
            TraceSun17(frame);TraceSun17(frame+1);
            int a=frame&1,b=1-a;
            Shader.SetGlobalTexture("_SunDepthA17",sunMaps17[a]);
            Shader.SetGlobalTexture("_SunDepthB17",sunMaps17[b]);
            Shader.SetGlobalMatrix("_SunA17",sunMatrices17[a]);
            Shader.SetGlobalMatrix("_SunB17",sunMatrices17[b]);
            Shader.SetGlobalFloat("_SunMix17",t*SunSteps17-frame);
        }
        void DisposeAir17()
        {
            for(int k=0;k<2;k++){
                if(sunMaps17[k]){sunMaps17[k].Release();Destroy(sunMaps17[k]);}
                sunFrames17[k]=-1;
            }
            if(sunPass17)Destroy(sunPass17);
        }
    }
}
