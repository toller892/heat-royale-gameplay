using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    // Shared draw path only. Each portrait has an independent mesh, landmark
    // space, expression shader and pair of detail levels.
    sealed class PortraitRig
    {
        sealed class Parts
        {
            internal readonly Mesh near, far;
            internal readonly Material[] paint;
            internal Parts(bool bran,Mesh suit)
            {
                string name=bran?"Bran":"Ken";
                near=Read(name+"Portrait",bran);
                far=Read(name+"Field",bran);
                near.bindposes=far.bindposes=suit.bindposes;
                var skin=new Material(Resources.Load<Shader>(name+"Face")){name=name+" / skin and hair"};
                // The two mesh distances of a fighter share one mip chain.
                // Each character has independent landmark and pigment data.
                const int side=1024;
                var map=name+"Surface";
                var packed=Resources.Load<TextAsset>("Rivals/"+map);
                if(!packed||packed.dataSize!=side*side*4)throw new InvalidDataException(map);
                var surface=new Texture2D(side,side,TextureFormat.RGBA32,true,true){
                    name=name+" / relief and groom",wrapMode=TextureWrapMode.Repeat,
                    filterMode=FilterMode.Trilinear,anisoLevel=4
                };
                surface.SetPixelData(packed.GetData<byte>(),0);
                surface.Apply(true,true);
                skin.SetTexture("_"+map,surface);
                Resources.UnloadAsset(packed);
                paint=bran ? new[]{skin} : new[]{skin,new Material(Resources.Load<Shader>("KenGlass")){name="KEN / optical glass"}};
            }
        }
        static readonly Parts[] cache=new Parts[Roster.Count];
        readonly Parts parts;
        readonly SkinnedMeshRenderer view;
        readonly MaterialPropertyBlock props=new MaterialPropertyBlock();
        static readonly int Face=Shader.PropertyToID("_Expression"),Eyes=Shader.PropertyToID("_EyeLine");
        static readonly int Action=Shader.PropertyToID("_BranAction"),Thermal=Shader.PropertyToID("_ActorHeat22");
        readonly bool bran;
        bool distant;

        static Mesh Read(string file,bool bran)
        {
            var src=Resources.Load<TextAsset>("Rivals/"+file);
            using var r=new BinaryReader(new MemoryStream(src.bytes));
            if(r.ReadUInt32()!=(bran?0x324e5242:0x334e454b))throw new InvalidDataException(file);
            int count=r.ReadInt32(),indexCount=bran?r.ReadInt32():0;
            var p=new Vector3[count];var n=new Vector3[count];var c=new Color32[count];var uv=new Vector2[count];
            Vector3 Point()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            for(int i=0;i<count;++i){
                p[i]=Point();n[i]=Point();
                c[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
                uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
            }
            var m=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32,name=file,vertices=p,normals=n,colors32=c,subMeshCount=bran?1:2};
            // Each sculpt defines its own neck loops. Only those vertices
            // encode head and chest weights in their landmark pair.
            int neckPart=bran?2:7;
            var weights=new BoneWeight[count];
            for(int j=0;j<count;j++){
                bool neck=c[j].a==neckPart;
                float skull=neck?uv[j].x:1f;
                float chest=neck?uv[j].y:0f;
                if(neck)uv[j]=bran
                    ? new Vector2(-p[j].x/.000766f,226f+(1.682f-p[j].y)/.000766f)
                    : new Vector2(-p[j].x/.00167f,117f+(1.683f-p[j].y)/.00167f);
                weights[j]=new BoneWeight{boneIndex0=0,weight0=skull,
                    boneIndex1=1,weight1=Mathf.Max(0,1-skull-chest),boneIndex2=50,weight2=chest};
            }
            m.uv=uv;
            m.SetUVs(1,p);
            if(!bran){
                // Build a stable tangent frame once. The skinned tangent and
                // normal carry KEN's local smile and blink through a head turn.
                var tangent=new Vector4[count];
                for(int i=0;i<count;i++){
                    Vector3 seed=Mathf.Abs(n[i].y)>.96f?Vector3.right:Vector3.up;
                    var axis=Vector3.Cross(seed,n[i]).normalized;
                    tangent[i]=new Vector4(axis.x,axis.y,axis.z,1);
                }
                m.tangents=tangent;
                m.SetUVs(2,n);
            }
            m.boneWeights=weights;
            for(int i=0;i<m.subMeshCount;i++){
                var tri=new int[bran?indexCount:r.ReadInt32()];
                for(int j=0;j<tri.Length;j++)tri[j]=r.ReadInt32();
                m.SetTriangles(tri,i);
            }
            if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException(file+" length");
            m.RecalculateBounds();
            Resources.UnloadAsset(src);
            return m;
        }
        internal PortraitRig(Transform root,Transform[] bones,SkinnedMeshRenderer suit,int id)
        {
            bran=id==Roster.Bran;
            if(cache[id]==null||!cache[id].near||!cache[id].paint[0])cache[id]=new Parts(bran,suit.sharedMesh);
            parts=cache[id];
            var frame=Art.Group(root,Roster.Names[id]+" • portrait");
            view=frame.gameObject.AddComponent<SkinnedMeshRenderer>();
            view.sharedMesh=parts.near;
            view.bones=bones;
            view.rootBone=suit.rootBone;
            view.quality=SkinQuality.Bone4;
            view.updateWhenOffscreen=true;
            view.skinnedMotionVectors=false;
            view.localBounds=suit.localBounds;
            view.sharedMaterials=parts.paint;
            Apply(new FaceBeat{smile=bran?.263f:.333f});
        }
        internal void Range(bool stage,Vector3 at)
        {
            var camera=stage?null:Camera.main;
            bool next=camera && (at-camera.transform.position).sqrMagnitude>(distant?3.6f:5.3f);
            if(next==distant)return;
            Mesh detail=next?parts.far:parts.near;
            view.sharedMesh=detail;
            distant=next;
        }
        internal void Apply(in FaceBeat f)
        {
            float relax=Mathf.Clamp01(.78f*f.focus+f.sad+.79f*f.hurt);
            props.SetVector(Face,new Vector4(f.smile,f.open,f.lift,f.slant));
            props.SetVector(Eyes,new Vector4(f.blink,f.gazeX,f.gazeY,relax));
            if(bran)props.SetVector(Action,new Vector4(f.squint,f.bright,f.hurt,f.sad));
            view.SetPropertyBlock(props);
        }
        internal void Climate(float temp)
        {
            props.SetFloat(Thermal,temp);
            view.SetPropertyBlock(props);
        }
    }
}
