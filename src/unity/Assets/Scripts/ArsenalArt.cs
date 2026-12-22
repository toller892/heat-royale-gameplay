using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.IO;

namespace HeatRoyale
{
    /// <summary>One rigid draw per SKU. The five finishes can share a mesh
    /// only when the entire input geometry and all swatches match.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static partial class ArsenalArt
    {
        internal sealed class Form
        {
            internal Mesh mesh;
            internal Vector3 tip;
            internal bool stock;
        }
        sealed class Clip
        {
            internal Mesh mesh;
            internal int nodes,frames;
            internal float span;
            internal Vector4[] palette;
        }
        // Tables of little-endian byte offsets produced by Tools/bake-arsenal.mjs.
        // Read only the new models needed by this loadout.
        sealed class Book
        {
            readonly BinaryReader reader;
            readonly int[] offsets;
            public Book(string name,int count)
            {
                var asset=Resources.Load<TextAsset>(name);
                reader=new BinaryReader(new MemoryStream(asset.bytes,false));
                Resources.UnloadAsset(asset);
                if(reader.ReadInt32()!=count)throw new InvalidDataException(name);
                offsets=new int[count];
                for(int i=0;i<count;i++)offsets[i]=reader.ReadInt32();
            }
            public int Offset(int index)=>offsets[index];
            public BinaryReader Open(int offset){reader.BaseStream.Position=offset;return reader;}
        }
        static Book guns,sigils,mythicModels,mythicEmblems;
        static readonly Dictionary<int,Form> shapes=new Dictionary<int,Form>();
        static readonly Clip[] clips=new Clip[Arsenal.Total+1];
        // Rank 5 and 6 have individual animated enamel. Earlier grades share paint.
        static readonly Material[] paint=new Material[Arsenal.Total+7];
        static readonly Vector4[] pose=new Vector4[64*3];
        static Material emblem;
        static MaterialPropertyBlock state;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Clear()
        {
            guns=sigils=mythicModels=mythicEmblems=null;shapes.Clear();
            System.Array.Clear(clips,0,clips.Length);
            System.Array.Clear(paint,0,paint.Length);
            emblem=null;state=null;
            if(bladeIcon19)Object.Destroy(bladeIcon19);
            bladeIcon19=null;
            if(helioIcon20)Object.Destroy(helioIcon20);
            helioIcon20=null;
            if(oracleIcon21)Object.Destroy(oracleIcon21);
            oracleIcon21=null;
        }
        static Mesh ReadMesh(BinaryReader r,string label,bool animated)
        {
            int count=r.ReadInt32(),length=r.ReadInt32();
            var p=new Vector3[count];var n=new Vector3[count];var c=new Color32[count];
            var bone=animated?new Vector2[count]:null;
            var ix=new ushort[length];
            float scale=animated?1f/4096:1f/16384;
            for(int i=0;i<count;i++)
            {
                p[i]=new Vector3(r.ReadInt16(),r.ReadInt16(),r.ReadInt16())*scale;
                n[i]=new Vector3(r.ReadSByte(),r.ReadSByte(),r.ReadSByte())*(1f/127);
                c[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
                var node=r.ReadByte();
                if(animated)bone[i].x=node*3;
            }
            System.Buffer.BlockCopy(r.ReadBytes(length*2),0,ix,0,length*2);
            var mesh=new Mesh{name=label,vertices=p,normals=n,colors32=c};
            if(animated)mesh.uv=bone;
            mesh.SetIndices(ix,MeshTopology.Triangles,0);
            if(animated)mesh.bounds=new Bounds(Vector3.zero,Vector3.one*12);
            mesh.UploadMeshData(true);
            return mesh;
        }
        internal static Form Shape(int id,int rank)
        {
            bool mythic=Arsenal.IsMythic(id);
            if(mythic!=(rank==6))throw new InvalidDataException("Invalid finish for weapon "+id);
            if(id==90)return BladeShape19();
            if(id==92)return OracleShape21();
            if(id==91)return HelioShape20();
            Book book=mythic?(mythicModels??=new Book("MythicModels",5)):(guns??=new Book("ArsenalModels",420));
            int offset=book.Offset(mythic?id-85:(id-1)*5+rank-1);
            // Files have separate address spaces. The sign tags the archive.
            int key=mythic?-offset:offset;
            if(!shapes.TryGetValue(key,out var form)||!form.mesh)
            {
                var r=book.Open(offset);
                form=shapes[key]=new Form{
                    tip=new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle()),
                    stock=r.ReadSingle()>.5f,
                    mesh=ReadMesh(r,Arsenal.Get(id).id,false)
                };
            }
            return form;
        }
        static Material Paint(int id,int rank)
        {
            int key=rank<5?rank:id+6;
            if(!paint[key])
            {
                var m=paint[key]=new Material(Resources.Load<Shader>("ArsenalEnamel"));
                m.SetColor("_Trim",Arsenal.Tint(rank));
                m.SetFloat("_Grade",rank);
                m.name="Armory • "+Arsenal.Quality(rank);
                if(rank>=5)
                {
                    var score=InspectCatalog.Get(id);
                    m.SetColor("_Thread",score.trim);
                    m.SetVector("_Pattern",new Vector4(score.move,score.accent,score.beat*score.spin,id));
                    m.name+=" • "+score.title;
                }
            }
            return paint[key];
        }
        internal static Form Assign(Transform shell,int id,int rank)
        {
            var form=Shape(id,rank);
            shell.GetComponent<MeshFilter>().sharedMesh=form.mesh;
            shell.GetComponent<MeshRenderer>().sharedMaterial=Paint(id,rank);
            shell.name=Arsenal.Level(id,rank).sku;
            return form;
        }
        public static Transform Spawn(Transform parent,int id,int rank)
        {
            var shell=Art.Group(parent,"Weapon");
            if(parent)shell.gameObject.layer=parent.gameObject.layer;
            shell.gameObject.AddComponent<MeshFilter>();
            shell.gameObject.AddComponent<MeshRenderer>();
            Assign(shell,id,rank);
            return shell;
        }
        static Clip Signature(int id)
        {
            if(clips[id]!=null&&clips[id].mesh)return clips[id];
            bool mythic=Arsenal.IsMythic(id);
            if(id==90)return clips[id]=BladeSeal19();
            if(id==92)return clips[id]=OracleSeal21();
            if(id==91)return clips[id]=HelioSeal20();
            Book book=mythic?(mythicEmblems??=new Book("MythicEmblems",5)):(sigils??=new Book("ArsenalEmblems",84));
            var r=book.Open(book.Offset(mythic?id-85:id-1));
            var clip=new Clip{nodes=r.ReadInt32(),frames=r.ReadInt32()};
            float duration=r.ReadSingle();
            clip.span=r.ReadSingle();
            if(clip.nodes>64||clip.frames<2||duration<=0||clip.span<=0)
                throw new InvalidDataException("Bad legendary clip "+id);
            clip.mesh=ReadMesh(r,Arsenal.Get(id).id+" • awakening",true);
            clip.palette=new Vector4[clip.frames*clip.nodes*3];
            for(int i=0;i<clip.palette.Length;i++)
                clip.palette[i]=new Vector4(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            return clips[id]=clip;
        }
        internal static void Project(int id,float progress,Camera cam,Vector3 center,float size)
            =>Project(id,progress,cam,center,size,cam.transform.rotation,10);
        internal static void Project(int id,float progress,Camera cam,Vector3 center,float size,Quaternion orientation,int layer)
            =>Project(id,progress,cam,center,size,orientation,layer,1);
        internal static void Project(int id,float progress,Camera cam,Vector3 center,float size,Quaternion orientation,int layer,float depth)
        {
            var clip=Signature(id);
            if(!emblem)emblem=new Material(Resources.Load<Shader>("ArsenalEmblem"));
            if(state==null)state=new MaterialPropertyBlock();
            float frame=Mathf.Clamp01(progress)*(clip.frames-1);
            int a=Mathf.Min(clip.frames-2,(int)frame),rows=clip.nodes*3;
            int start=rows*a;
            for(int i=0;i<rows;i++)
                pose[i]=Vector4.LerpUnclamped(clip.palette[start+i],clip.palette[start+i+rows],frame-a);
            state.SetVectorArray("_Pose",pose);
            var p=new RenderParams(emblem){camera=cam,layer=layer,matProps=state,
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false};
            Graphics.RenderMesh(p,clip.mesh,0,Matrix4x4.TRS(center,orientation,new Vector3(1,1,depth)*(size/clip.span)));
        }
        public static int ValidateMythics()
        {
            int count=0;
            var seen=new HashSet<Mesh>();
            for(int id=85;id<=Arsenal.Total;id++)
            {
                var f=Shape(id,6);
                if(seen.Add(f.mesh)&&f.mesh.vertexCount>3000&&f.tip.z>.8f&&f.tip.z<1.4f&&
                   Mathf.Abs(f.tip.y)<.18f&&Paint(id,6).shader.isSupported)count++;
                var clip=Signature(id);
                if(seen.Add(clip.mesh)&&clip.frames==81&&clip.nodes>=5&&
                   Resources.Load<Shader>("ArsenalEmblem").isSupported)count++;
            }
            return count;
        }
        public static int ValidateAll()
        {
            int checkedAssets=0;
            for(int i=1;i<=84;i++)
            {
                for(int r=1;r<=5;r++)
                {
                    var shape=Shape(i,r);
                    if(shape.mesh.vertexCount>0&&Paint(i,r).shader.isSupported&&
                       (Arsenal.IsThrow(i)?shape.tip==Vector3.zero:shape.tip.z>.3f))checkedAssets++;
                }
                var clip=Signature(i);
                if(clip.mesh.vertexCount>0&&clip.frames==81&&clip.nodes>0&&
                   Resources.Load<Shader>("ArsenalEmblem").isSupported)checkedAssets++;
            }
            return checkedAssets;
        }
    }
}
