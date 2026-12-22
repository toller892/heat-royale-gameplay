using UnityEngine;
using UnityEngine.Rendering;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Cache the static ground footprint and canopy as two scales of ambient
        // shadowing. This runs once per district, independently of camera depth.
        readonly RenderTexture[] shelters = new RenderTexture[4];
        void BindFootprint15()
        {
            int district=shoal18?3:island16?2:melaka13?1:0;
            var map=shelters[district];
            if(!map || !map.IsCreated()){
                if(!map)map=new RenderTexture(1024,1024,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear){
                    name="Static shelter "+district,
                    wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,
                    useMipMap=true,autoGenerateMips=false
                };
                map.Create();
                var mat=new Material(Resources.Load<Shader>("StreetFootprint15"));
                using(var cmd=new CommandBuffer { name="Market | cache sky access" }){
                    cmd.SetRenderTarget(map);
                    cmd.ClearRenderTarget(false,true,Color.clear);
                    foreach(var renderer in decor.GetComponentsInChildren<MeshRenderer>()){
                        if(!renderer.enabled||!renderer.sharedMaterial)continue;
                        if(renderer.sharedMaterial!=Art.VertexPaint&&
                           !(island16&&renderer.sharedMaterial.shader.name=="HeatRoyale/Bridge17Glass"))continue;
                        if(!renderer.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh)continue;
                        if(MovingShelter(f.transform)||f.sharedMesh==crateMesh)continue;
                        if(f.TryGetComponent<Collider>(out var part)&&coverByCollider.ContainsKey(part))continue;
                        cmd.DrawMesh(f.sharedMesh,f.transform.localToWorldMatrix,mat,0,0);
                    }
                    cmd.GenerateMips(map);
                    Graphics.ExecuteCommandBuffer(cmd);
                }
                Destroy(mat);
                shelters[district]=map;
            }
            Shader.SetGlobalTexture("_Shelter15",map);
        }
        bool MovingShelter(Transform t){
            if(island16){
                foreach(var c in cabins16)if(c&&t.IsChildOf(c))return true;
                foreach(var guard in barriers16)if(guard&&t.IsChildOf(guard))return true;
            }
            if(shoal18&&Rig18.OnLift(t))return true;
            if(!melaka13)return false;
            foreach(var f in ferry13)if(f&&t.IsChildOf(f))return true;
            return false;
        }
        void DropFootprints15(){
            Shader.SetGlobalTexture("_Shelter15",Texture2D.blackTexture);
            foreach(var map in shelters)if(map){map.Release();Destroy(map);}
        }
    }
}
