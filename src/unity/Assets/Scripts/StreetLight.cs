using UnityEngine;

namespace HeatRoyale
{
    // One reflected camera, independent river and street projections.
    // Keep the render targets warm when the view crosses a shoreline.
    public sealed partial class Lens
    {
        Camera source,reflection;
        RenderTexture puddles,riverMirror;
        static readonly int River=Shader.PropertyToID("_RiverMirror13");
        static readonly int RiverVP=Shader.PropertyToID("_RiverMatrix13");
        static readonly int RiverValid=Shader.PropertyToID("_RiverWeight13");
        Material contact,glow15;
        static readonly int Water=Shader.PropertyToID("_RainMirror");
        static readonly int WaterVP=Shader.PropertyToID("_RainMatrix");
        static readonly int Wet=Shader.PropertyToID("_RainWeight");
        static readonly int Pool17=Shader.PropertyToID("_PoolMirror17");
        readonly Plane[] streamPlanes17=new Plane[6];

        // One oblique pass at most. During the offshore camera move the ocean
        // dominates. On the island the creek is the only plane seen up close.
        int MirrorTarget17()
        {
            if(!IslandRoute16.Active||!source||source.orthographic)return 0;
            Vector3 p=source.transform.position;
            GeometryUtility.CalculateFrustumPlanes(source,streamPlanes17);
            if(p.z< -94&&p.y>18&&aerial>.01f)return 2;
            if(p.y>=39||Mathf.Abs(p.x)>51)return 0;
            if(GeometryUtility.TestPlanesAABB(streamPlanes17,
                new Bounds(new Vector3(0,.018f,28),new Vector3(17.5f,.09f,19))))return 1;
            for(int k=0;k<8;k++){
                float z=-70+k*12;
                if(GeometryUtility.TestPlanesAABB(streamPlanes17,
                    new Bounds(new Vector3(0,.018f,z),new Vector3(13,.09f,12.12f))))return 1;
            }
            return 0;
        }
        void InitLighting()
        {
            source=GetComponent<Camera>();
            glow15=new Material(Resources.Load<Shader>("Glow15"));
            contact=new Material(Resources.Load<Shader>("Contact"));
            Shader.SetGlobalFloat(Pool17,0);Shader.SetGlobalFloat(Wet,0);
        }
        void DropMirror()
        {
            Shader.SetGlobalFloat(Pool17,0);Shader.SetGlobalFloat(Wet,0);
            Shader.SetGlobalTexture(Water,Texture2D.blackTexture);
            if(reflection)reflection.targetTexture=null;
            if(puddles){puddles.Release();Destroy(puddles);puddles=null;}
            Shader.SetGlobalFloat(RiverValid,0);
            Shader.SetGlobalTexture(River,Texture2D.blackTexture);
            if(riverMirror){riverMirror.Release();Destroy(riverMirror);riverMirror=null;}
        }
        void OnPreCull()
        {
            Shader.SetGlobalFloat(RiverValid,0);
            Shader.SetGlobalFloat(Pool17,0);
            Shader.SetGlobalFloat(Wet,0);
            if(!source||startup||showcase||source.orthographic||source.transform.forward.y>.69f)return;
            float wet=Shader.GetGlobalVector("_KopiSky").y;
            Vector4 sea=Shader.GetGlobalVector("_Tide18");
            bool lagoon=sea.x>.5f;
            int pool=lagoon?3:MirrorTarget17();
            float planeY=lagoon?sea.y:pool==2?-22f:pool==1?.018f:0;
            var eye=source.transform.position;
            bool street=eye.y>planeY+.046f&&(pool!=0||(!IslandRoute16.Active&&aerial<=.01f&&wet>=.018f));
            bool river=false;
            if(MelakaRoute13.Active&&eye.y>-.314f&&Mathf.Abs(eye.z)<39&&aerial<=.01f){
                GeometryUtility.CalculateFrustumPlanes(source,streamPlanes17);
                river=GeometryUtility.TestPlanesAABB(streamPlanes17,
                    new Bounds(new Vector3(0,-.36f,0),new Vector3(142,.02f,10.02f)));
            }
            if(!street&&!river)return;
            if(!reflection)
            {
                reflection=new GameObject("Monsoon / reflected street",typeof(Camera)).GetComponent<Camera>();
                reflection.enabled=false;
                reflection.gameObject.hideFlags=HideFlags.HideAndDontSave;
            }
            if(river){
                // The river is always 36 cm below the street, including in a monsoon.
                RenderMirror(ref riverMirror,-.36f,Mathf.Clamp(source.pixelWidth/2,256,768),River,RiverVP);
                Shader.SetGlobalFloat(RiverValid,1);
            }
            if(street){
                int w=lagoon?Mathf.Clamp(source.pixelWidth/2,320,832):
                    pool!=0?Mathf.Clamp(source.pixelWidth*3/8,240,608):Mathf.Clamp(source.pixelWidth/2,256,860);
                // A rough wet road can use a smaller target on both banks.
                if(MelakaRoute13.Active)w=Mathf.Clamp(source.pixelWidth/4,192,448);
                RenderMirror(ref puddles,planeY,w,Water,WaterVP);
                Shader.SetGlobalFloat(Pool17,pool);
                Shader.SetGlobalFloat(Wet,pool!=0?0:wet);
            }
        }
        void RenderMirror(ref RenderTexture target,float planeY,int w,int texture,int matrix)
        {
            int h=Mathf.Clamp(Mathf.RoundToInt(w/source.aspect),112,720);
            if(!target||target.width!=w||target.height!=h){
                if(target){reflection.targetTexture=null;target.Release();Destroy(target);}
                target=new RenderTexture(w,h,16,RenderTextureFormat.ARGB32){
                    name=texture==River?"Melaka River":"Wet ground",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
                };
                target.Create();
            }
            reflection.CopyFrom(source);reflection.enabled=false;
            reflection.depthTextureMode=DepthTextureMode.None;
            reflection.allowMSAA=false;reflection.allowHDR=false;
            reflection.renderingPath=RenderingPath.Forward;
            reflection.targetTexture=target;
            reflection.cullingMask=source.cullingMask & ((1<<0)|(1<<10));
            var mirror=Matrix4x4.Scale(new Vector3(1,-1,1));
            mirror.m13=2f*planeY;
            var p=source.transform.position;
            reflection.transform.SetPositionAndRotation(mirror.MultiplyPoint3x4(p),
                Quaternion.LookRotation(mirror.MultiplyVector(source.transform.forward),-mirror.MultiplyVector(source.transform.up)));
            var view=source.worldToCameraMatrix*mirror;
            reflection.worldToCameraMatrix=view;
            var origin=view.MultiplyPoint(new Vector3(0,planeY+.035f,0));
            var up=view.MultiplyVector(Vector3.up).normalized;
            reflection.projectionMatrix=source.CalculateObliqueMatrix(new Vector4(up.x,up.y,up.z,-Vector3.Dot(origin,up)));
            Shader.SetGlobalTexture(texture,Texture2D.blackTexture);
            bool previous=GL.invertCulling;
            try{
                GL.invertCulling=!previous;
                reflection.Render();
            }finally{GL.invertCulling=previous;}
            // The lookup uses bottom-left texture UVs, just as ReadPixels does.
            // Keep Unity's canonical XY projection, without Metal's render-target flip.
            Shader.SetGlobalMatrix(matrix,reflection.projectionMatrix*view);
            Shader.SetGlobalTexture(texture,target);
        }
        void StopLighting()
        {
            DropMirror();if(reflection)Destroy(reflection.gameObject);
            if(contact)Destroy(contact);
            if(glow15)Destroy(glow15);
            if(air17)Destroy(air17);
        }
        internal Transform portraitHead;
        void AmbientFrame(RenderTexture src,RenderTexture dst)
        {
            float hf=Mathf.Tan(.5f*source.fieldOfView*Mathf.Deg2Rad);
            if(IslandRoute16.Active)contact.SetMatrix("_FromCam16",source.transform.localToWorldMatrix);
            // Track the posed head after the lobby camera has finished moving.
            Vector4 portrait=Vector4.zero;
            if(focus>0 && portraitHead && portraitHead.gameObject.activeInHierarchy){
                Vector3 view=source.transform.InverseTransformPoint(portraitHead.position);
                portrait=new Vector4(view.x,view.y,view.z,1);
            }
            contact.SetVector("_PortraitCenter",portrait);
            contact.SetVector("_KopiLens",new Vector4(hf*source.aspect,hf,focus>0?.64f:1f,rain));
            if(IslandRoute16.Active){RidgeFrame17(src,dst,hf);return;}
            // Diffuse emissive highlights before composition. Never bloom
            // the on-screen reticle, text, close inspection view or HUD.
            if(focus>0||!MelakaRoute13.Active){
                contact.SetTexture("_Halo15",Texture2D.blackTexture);
                Graphics.Blit(src,dst,contact);
                return;
            }
            int w=Mathf.Max(1,src.width/4),h=Mathf.Max(1,src.height/4);
            var small=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32);
            var broad=RenderTexture.GetTemporary(Mathf.Max(1,w/2),Mathf.Max(1,h/2),0,RenderTextureFormat.ARGB32);
            try{
                small.filterMode=broad.filterMode=FilterMode.Bilinear;
                small.wrapMode=broad.wrapMode=TextureWrapMode.Clamp;
                Graphics.Blit(src,small,glow15,0);
                Graphics.Blit(small,broad,glow15,1);
                Graphics.Blit(broad,small,glow15,1);
                contact.SetTexture("_Halo15",small);
                Graphics.Blit(src,dst,contact);
            }finally{
                contact.SetTexture("_Halo15",Texture2D.blackTexture);
                RenderTexture.ReleaseTemporary(broad);RenderTexture.ReleaseTemporary(small);
            }
        }
    }
}
