using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    // Source A- or T-pose. Compose the fitted local frames into the inverse
    // bind, leaving all of the existing clip, grip and network poses intact.
    sealed class StudioRig
    {
        readonly SkinnedMeshRenderer skin;
        readonly int identity;
        internal static bool Uses(int id)
        {
            if(id==Roster.Summer)return true;
            if(id!=Roster.Ken&&id!=Roster.Bran)return false;
#if UNITY_EDITOR
            // Historical authoring tools address their original split head objects.
            var args=System.Environment.GetCommandLineArgs();
            if(System.Array.IndexOf(args,"-kenStudio")>=0||System.Array.IndexOf(args,"-branStudio")>=0)return false;
#endif
            return true;
        }
        static readonly string[] Channels={"BlinkL","BlinkR","Smile","Exhale","Brows","Question","LookX","LookY"};
        internal sealed class Asset
        {
            readonly Matrix4x4[] fitted=new Matrix4x4[65];
            internal readonly Mesh mesh;
            internal readonly Material finish, glass;
            internal readonly int slot;
            public Asset(int id)
            {
                slot=id;
                bool tinted=id!=Roster.Summer;
                string folder=id==Roster.Ken?"Ken2/":id==Roster.Bran?"Bran2/":"Summer2/";
                string label=Roster.Names[id]+" 2.0 / "+(id==Roster.Ken?"Helio":id==Roster.Bran?"Strait":"Solstice");
                var src=Resources.Load<TextAsset>(folder+(tinted?"Rig":"Solstice"));
                if(!src)throw new InvalidDataException("Missing "+label);
                using var r=new BinaryReader(new MemoryStream(src.bytes));
                if(r.ReadUInt32()!=(tinted?0x334c4f53:0x324c4f53))throw new InvalidDataException(label+" revision");
                int count=r.ReadInt32(),tris=r.ReadInt32(),clear=r.ReadInt32();
                for(int j=0;j<fitted.Length;j++){
                    Matrix4x4 m=Matrix4x4.identity;
                    for(int row=0;row<3;row++)for(int col=0;col<4;col++)m[row,col]=r.ReadSingle();
                    fitted[j]=m;
                }
                Vector3 V()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                var p=new Vector3[count];var n=new Vector3[count];var uv=new Vector2[count];
                var layer=new Vector2[count];var regions=new Color32[count];var weights=new BoneWeight[count];
                for(int i=0;i<count;i++){
                    p[i]=V();n[i]=V();uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                    weights[i]=new BoneWeight{boneIndex0=r.ReadByte(),boneIndex1=r.ReadByte(),boneIndex2=r.ReadByte(),boneIndex3=r.ReadByte(),
                        weight0=r.ReadSingle(),weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()};
                    layer[i]=new Vector2(r.ReadByte(),r.ReadByte()/255f);byte hand=r.ReadByte();r.ReadByte();
                    regions[i]=tinted?new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),hand):new Color32(255,255,255,hand);
                }
                mesh=new Mesh{name=label,indexFormat=count>65535?IndexFormat.UInt32:IndexFormat.UInt16,
                     vertices=p,normals=n,uv=uv,uv2=layer,boneWeights=weights,subMeshCount=clear>0?2:1};
                mesh.SetUVs(2,p);mesh.colors32=regions;
                int[] Indices(int total){
                    var indices=new int[total*3];
                    for(int i=0;i<indices.Length;i++)indices[i]=r.ReadInt32();
                    return indices;
                }
                mesh.SetTriangles(Indices(tris-clear),0);
                if(clear>0)mesh.SetTriangles(Indices(clear),1);
                var delta=new Vector3[count];
                foreach(string channel in Channels){
                    int size=r.ReadInt32();var changed=new int[size];
                    for(int i=0;i<size;i++)changed[i]=r.ReadInt32();
                    foreach(int i in changed)delta[i]=V();
                    mesh.AddBlendShapeFrame(channel,100,delta,null,null);
                    foreach(int i in changed)delta[i]=Vector3.zero;
                }
                if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Incomplete "+label);
                mesh.RecalculateBounds();
                Resources.UnloadAsset(src);
                finish=new Material(Resources.Load<Shader>("Summer2/Solstice")){name=label+" / textile"};
                finish.SetFloat("_Pigment",tinted?1f:0f);
                finish.mainTexture=Resources.Load<Texture2D>(folder+"Albedo");
                finish.SetTexture("_Packed",Resources.Load<Texture2D>(folder+"Packed"));
                if(clear>0)glass=new Material(Resources.Load<Shader>("Summer/Optical")){name=label+" / clear AR"};
                if(!finish.mainTexture||!finish.GetTexture("_Packed"))throw new InvalidDataException("Missing atlas for "+label);
            }
            // First-person finger animation is evaluated in the profile's
            // outstretched wrist frame. Use a temporary copy, never mutate the
            // A-pose mesh shared by actors, victory and lobby.
            internal void RestHands(Vector3[] points,Vector3[] normals,BoneWeight[] weights,Color32[] regions){
                for(int i=0;i<points.Length;i++){
                    if(regions[i].a!=68)continue;
                    var w=weights[i];
                    Vector3 p=Vector3.zero,n=Vector3.zero;
                    void Add(int id,float weight){
                        if(weight<=0)return;
                        p+=fitted[id].MultiplyPoint3x4(points[i])*weight;
                        n+=fitted[id].MultiplyVector(normals[i])*weight;
                    }
                    Add(w.boneIndex0,w.weight0);Add(w.boneIndex1,w.weight1);
                    Add(w.boneIndex2,w.weight2);Add(w.boneIndex3,w.weight3);
                    points[i]=p;normals[i]=n.normalized;
                }
            }
            internal void Bind(Matrix4x4[] inverse){
                for(int i=0;i<inverse.Length;i++)inverse[i]=inverse[i]*fitted[i];
                mesh.bindposes=inverse;
            }
        }
        internal StudioRig(SkinnedMeshRenderer runner,Asset model){
            skin=runner;identity=model.slot;
            skin.sharedMaterials=model.glass?new[]{model.finish,model.glass}:new[]{model.finish};
            Apply(new FaceBeat{smile=.32f});
        }
        internal void Apply(in FaceBeat f)
        {
            float lid=Mathf.Clamp01(f.blink+(1-f.blink)*(.50f*f.squint+.06f*f.focus+.06f*f.joy));
            if(identity==Roster.Ken)lid=Mathf.Clamp01(f.blink+(1-f.blink)*.03f*f.focus);
            float gaze=1-.85f*lid;
            void Set(int i,float k)=>skin.SetBlendShapeWeight(i,100*Mathf.Clamp(k,-1,1));
            Set(0,lid);Set(1,lid+.045f*lid*(1-lid));
            if(identity==Roster.Ken){
                Set(2,Mathf.Clamp((f.smile-.32f)*2f-.15f*f.hurt,-.55f,.35f));
                Set(3,.82f*f.open);Set(4,.82f*f.lift-.51f*f.focus);Set(5,.64f*f.slant);
                Set(6,.71f*f.gazeX*gaze);Set(7,.64f*f.gazeY*gaze);return;
            }
            if(identity==Roster.Bran){
                Set(2,Mathf.Clamp((f.smile-.23f)*1.27f-.21f*f.sad-.25f*f.hurt-.16f*f.focus,-.62f,.68f));
                Set(3,Mathf.Min(f.open,.42f));Set(4,f.lift-.76f*f.focus-.29f*f.hurt);
                Set(5,1.16f*f.slant);Set(6,.89f*f.gazeX*gaze);Set(7,.78f*f.gazeY*gaze);return;
            }
            Set(2,Mathf.Clamp((f.smile-.32f)*1.05f-.34f*f.sad-.24f*f.hurt-.14f*f.focus,-.8f,.55f));
            Set(3,Mathf.Clamp(f.open,0,.38f));Set(4,f.lift-.73f*f.focus-.21f*f.hurt);
            Set(5,f.slant);Set(6,f.gazeX*gaze);Set(7,f.gazeY*gaze);
        }
    }
}
