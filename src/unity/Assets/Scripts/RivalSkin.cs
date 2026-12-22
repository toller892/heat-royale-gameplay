using UnityEngine;
using System.IO;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // A motion profile owns the 65 bind transforms and the locomotion clips.
        // The visible mesh comes from a different artist file for each opponent.
        sealed class RivalSkin
        {
            public readonly Material paint;
            public readonly StudioRig.Asset studio;
            public readonly Mesh mesh;
            public RivalSkin(int id)
            {
                string name=Roster.Names[id];
                if(StudioRig.Uses(id)){
                    studio=new StudioRig.Asset(id);
                    mesh=studio.mesh;paint=studio.finish;
                    return;
                }
                var file=Resources.Load<TextAsset>("Rivals/"+name);
                if(!file)throw new InvalidDataException("Missing roster asset "+name);
                using var reader=new BinaryReader(new MemoryStream(file.bytes));
                if(reader.ReadInt32()!=0x48525232||reader.ReadInt32()!=id)
                    throw new InvalidDataException("Wrong roster asset "+name);
                int n=reader.ReadInt32(), count=reader.ReadInt32();
                Vector3 ReadPoint()=>new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle());
                var pos=new Vector3[n];var normal=new Vector3[n];var uv=new Vector2[n];
                var cavity=new Vector2[n];var color=new Color32[n];var weights=new BoneWeight[n];
                for(int i=0;i<n;i++){
                    var p=pos[i]=ReadPoint();var a=normal[i]=ReadPoint();
                    uv[i]=new Vector2(Mathf.Abs(a.x)>.71f?p.z:p.x,Mathf.Abs(a.y)>.74f?p.z:p.y);
                    color[i]=new Color32(reader.ReadByte(),reader.ReadByte(),reader.ReadByte(),reader.ReadByte());
                    weights[i]=new BoneWeight{boneIndex0=reader.ReadByte(),boneIndex1=reader.ReadByte(),
                        boneIndex2=reader.ReadByte(),boneIndex3=reader.ReadByte(),weight0=reader.ReadSingle(),
                        weight1=reader.ReadSingle(),weight2=reader.ReadSingle(),weight3=reader.ReadSingle()};
                    cavity[i].x=reader.ReadSingle();
                }
                int[] indices=new int[count];for(int i=0;i<count;i++)indices[i]=reader.ReadInt32();
                if(id==11)
                {
                    // Eye highlights used to be opaque white beads. New highlights
                    // follow the moving iris and disappear under the upper lid.
                    // The muzzle follows the jaw. Fade into the original neck
                    // weights below the lip rather than dragging it with the shoulders.
                    for(int i=0;i<n;i++)
                    {
                        float k=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.52f,1.57f,pos[i].y));
                        if(k<=0||weights[i].boneIndex0!=0)continue;
                        var b=weights[i];b.weight0=Mathf.Lerp(b.weight0,1,k);
                        b.weight1*=1-k;b.weight2*=1-k;b.weight3*=1-k;weights[i]=b;
                    }
                    int keep=0;
                    for(int i=0;i<count;i+=3)
                        if(color[indices[i]].a!=191)
                        {
                            indices[keep++]=indices[i];indices[keep++]=indices[i+1];indices[keep++]=indices[i+2];
                        }
                    System.Array.Resize(ref indices,keep);
                }
                mesh=new Mesh{indexFormat=n>65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16,name=name+(id==Roster.Ken||id==Roster.Bran||id==Roster.Summer?" / Atelier":" / Quaternius"),vertices=pos,normals=normal,colors32=color,uv=uv,boneWeights=weights,triangles=indices};
                mesh.SetUVs(1,pos);mesh.SetUVs(2,cavity);
                mesh.RecalculateBounds();
                paint=new Material(Resources.Load<Shader>("RivalLit")){name=name+" / game finish"};
                paint.SetFloat("_Look",id);
                paint.SetColor("_TrimColor",Roster.Details[id]);
                Resources.UnloadAsset(file);
            }
        }
        static readonly RivalSkin[] rivals=new RivalSkin[Roster.Names.Length];
        readonly int identity;
    }
}
