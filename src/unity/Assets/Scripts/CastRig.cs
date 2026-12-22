using System.IO;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    // The actor is the only physics body. Quaternius' 65-bone rig and the
    // wardrobe are visual children, shared mesh/clip data per style.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed partial class CastRig
    {
        class Clip
        {
            public float duration;
            public Quaternion[][] rotations;
            public Vector3[] moves;
            public int count;
            public void Sample(float t,out int a,out int b,out float f)
            {
                float offset=Mathf.Repeat(t,duration)/duration*(count-1);
                a=Mathf.FloorToInt(offset);b=Mathf.Min(count-1,a+1);f=offset-a;
            }
        }
        class Skin
        {
            public string[] name=new string[65];
            public int[] parent=new int[65];
            public Vector3[] bindPos=new Vector3[65];
            public Quaternion[] bindRot=new Quaternion[65];
            public Mesh mesh;
            public Material mat,handMaterial;
            public Clip[] clips=new Clip[7];
            static Vector3 V(BinaryReader r)=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            static Quaternion Q(BinaryReader r)=>new Quaternion(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
            public Skin(int look)
            {
                var stream=Resources.Load<TextAsset>("Cast/Runner"+look);
                using var r=new BinaryReader(new MemoryStream(stream.bytes));
                if(r.ReadInt32()!=0x33434255)throw new InvalidDataException("UBC format");
                for(int i=0;i<65;i++){
                    name[i]=new string(r.ReadChars(r.ReadInt32()));parent[i]=r.ReadInt32();
                    bindPos[i]=V(r);bindRot[i]=Q(r);
                }
                int n=r.ReadInt32(); var p=new Vector3[n];var normals=new Vector3[n];
                var uv=new Vector2[n];var codes=new Vector2[n];var color=new Color32[n];var weights=new BoneWeight[n];
                for(int i=0;i<n;i++)
                {
                    p[i]=V(r);normals[i]=V(r);
                    uv[i]=new Vector2(r.ReadSingle(),r.ReadSingle());codes[i]=new Vector2(r.ReadSingle(),r.ReadSingle());
                    color[i]=new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),r.ReadByte());
                    weights[i]=new BoneWeight{boneIndex0=r.ReadByte(),boneIndex1=r.ReadByte(),boneIndex2=r.ReadByte(),boneIndex3=r.ReadByte(),
                      weight0=r.ReadSingle(),weight1=r.ReadSingle(),weight2=r.ReadSingle(),weight3=r.ReadSingle()};
                }
                FitWristbands(look,p,normals,codes);
                int[] ix=new int[r.ReadInt32()];for(int i=0;i<ix.Length;i++)ix[i]=r.ReadInt32();
                mesh=new Mesh{name="UBC / "+look,vertices=p,normals=normals,uv=uv,uv2=codes,colors32=color,boneWeights=weights,triangles=ix};
                mesh.SetUVs(2,p);
                mesh.RecalculateTangents();
                mat=new Material(Resources.Load<Shader>("CastLit"));
                var bodyType=look==1?"Female":"Male";
                mat.SetTexture("_SkinNormal",Resources.Load<Texture2D>("Cast/T_Superhero_"+bodyType+"_Normal"));
                mat.SetTexture("_RoughMap",Resources.Load<Texture2D>("Cast/T_Superhero_"+bodyType+"_Roughness"));
                mat.SetTexture("_EyeNormal",Resources.Load<Texture2D>("Cast/T_Eye_Normal"));
                mat.SetTexture("_HairNormal",Resources.Load<Texture2D>("Cast/T_Hair_"+(look==1?"2":"1")+"_Normal"));
                mat.SetFloat("_Look",look);
                mat.mainTexture=Resources.Load<Texture2D>("Cast/T_Superhero_"+(look==1?"Female_Light_BaseColor":look==0?"Male_Ligh":"Male_Dark"));
                mat.SetTexture("_Eye",Resources.Load<Texture2D>("Cast/T_Eye_Brown"));
                mat.SetTexture("_Hair",Resources.Load<Texture2D>("Cast/T_Hair_"+(look==1?"2":"1")+"_BaseColor"));
                for(int k=0;k<clips.Length;k++)
                {
                    var c=clips[k]=new Clip{count=r.ReadInt32(),duration=r.ReadSingle()};
                    c.moves=new Vector3[c.count];c.rotations=new Quaternion[c.count][];
                    for(int i=0;i<c.count;i++)c.moves[i]=V(r);
                    for(int i=0;i<c.count;i++){
                        var q=c.rotations[i]=new Quaternion[65];for(int j=0;j<65;j++)q[j]=Q(r);
                    }
                }
                Resources.UnloadAsset(stream);
            }
        }
        static readonly Skin[] cache=new Skin[3];
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset(){System.Array.Clear(cache,0,cache.Length); System.Array.Clear(rivals,0,rivals.Length);}
        readonly Transform[] bones=new Transform[65];
        internal Transform PortraitHead => bones[0];
        readonly Quaternion[] rest=new Quaternion[65];
        readonly Skin skin;
        readonly int look;
        readonly Transform root;
        readonly SkinnedMeshRenderer body;
        readonly MaterialPropertyBlock heat=new MaterialPropertyBlock();
        int Index(string name)=>System.Array.IndexOf(skin.name,name);
        public CastRig(Transform root,int look)
        {
            identity=look;
            var guest=identity<3?null:rivals[identity]??(rivals[identity]=new RivalSkin(identity));
            look=Roster.Motions[identity];
            this.root=root;this.look=look;skin=cache[look]??(cache[look]=new Skin(look));
            var geometry=guest==null?skin.mesh:guest.mesh;
            bool bind=geometry.bindposeCount==0;
            var back=new Matrix4x4[65];
            for(int i=64;i>=0;i--)
            {
                int h=skin.parent[i];
                var b=bones[i]=Art.Group(h<0?root:bones[h],skin.name[i],skin.bindPos[i]);
                b.localRotation=skin.bindRot[i];back[i]=b.worldToLocalMatrix*root.localToWorldMatrix;
                rest[i]=Quaternion.Inverse(root.rotation)*b.rotation;
            }
            if(bind){
                if(guest?.studio!=null)guest.studio.Bind(back);
                else geometry.bindposes=back;
            }
            body=Art.Group(root,"Runner").gameObject.AddComponent<SkinnedMeshRenderer>();
            body.sharedMesh=geometry;body.sharedMaterial=guest==null?skin.mat:guest.paint;body.bones=bones;body.rootBone=bones[64];
            body.quality=SkinQuality.Bone4;body.localBounds=new Bounds(Vector3.zero,Vector3.one*4.4f);
            body.updateWhenOffscreen=true;body.skinnedMotionVectors=false;body.shadowCastingMode=ShadowCastingMode.On;
            InitRhythm();
            if(guest!=null){EquipRival();return;}
            var headSpace=Art.Group(root,"Headwear");
            headSpace.SetParent(bones[0],true);
            CastAccessories.Fit(headSpace,look);
            var chest=Art.Group(root,"Street gear");chest.SetParent(bones[50],true);
            var waist=Art.Group(root,"Hip gear");waist.SetParent(bones[63],true);
            CastDetails.Fit(chest,waist,look);
            for(int side=-1;side<=1;side+=2)
            {
                var foot=bones[Index(side>0?"foot_r":"foot_l")];
                var space=Art.Group(root,"High tops");space.position=foot.position;space.SetParent(foot,true);
                CastKicks.Fit(space,look,side);
            }
            bones[0].localScale=Vector3.one*(look==1?1.145f:1.12f);
            InitFace();
            if(look==2)root.localScale=new Vector3(.967f,1.02f,.967f);
        }
        float pathTime;
        bool hot;
        static readonly int HeatState22=Shader.PropertyToID("_ActorHeat22");
        internal void Apply(float t,float dt,float pace,float dash,float pitch,float celsius,bool armed,bool show,Actor actor,float shot,float sip,int preview)
        {
            // An immediate restart may place the same rig at the same spot.
            if(t==0&&!show){pathTime=0;gait=default;}
            if(idleHeat22>0)bones[50].localPosition=skin.bindPos[50];
            var idle=skin.clips[0];var jog=skin.clips[1];var sprint=skin.clips[2];
            Quaternion toLocal=Quaternion.Inverse(root.rotation);
            bool grounded=actor==null||actor.grounded;
            var localVel=actor==null?Vector3.zero:toLocal*actor.velocity;
            float speed=new Vector2(localVel.x,localVel.z).magnitude;
            float stride=Mathf.Lerp(1.55f,3.7f,Mathf.Clamp01(speed/5.7f));
            stride=Mathf.Lerp(stride,5.8f,Mathf.InverseLerp(6f,16f,speed));
            if(grounded&&!show)pathTime=Mathf.Repeat(pathTime+dt*speed/stride*jog.duration,jog.duration);
            idle.Sample(t+identity*.77f+(actor==null?0:actor.id*.317f),out int i,out int j,out float u);
            jog.Sample(pathTime,out int k,out int l,out float v);
            sprint.Sample(pathTime*sprint.duration/jog.duration,out int m,out int n,out float w);
            float run=Mathf.SmoothStep(0,1,pace);float boost=Mathf.Min(dash*2,1);
            Vector3 move=Vector3.Lerp(Vector3.Lerp(idle.moves[i],idle.moves[j],u),
              Vector3.Lerp(Vector3.Lerp(jog.moves[k],jog.moves[l],v),Vector3.Lerp(sprint.moves[m],sprint.moves[n],w),boost),run);
            bones[63].localPosition=skin.bindPos[63]+move;
            for(int r=0;r<65;r++)
            {
                var q=Quaternion.Lerp(idle.rotations[i][r],idle.rotations[j][r],u);
                if(run>0)
                {
                    Quaternion walk=Quaternion.Lerp(jog.rotations[k][r],jog.rotations[l][r],v);
                    if(boost>0)walk=Quaternion.Lerp(walk,Quaternion.Lerp(sprint.rotations[m][r],sprint.rotations[n][r],w),boost);
                    q=Quaternion.Lerp(q,walk,run);
                }
                bones[r].localRotation=q;
            }
            MotionPose(dt,localVel,actor==null?Vector3.zero:toLocal*actor.acceleration,grounded,
                actor?.takeoff??0,actor?.impact??0,actor?.yawRate??0,armed,show);
            WaitInSun22(show,preview);
            LiftChest22();
            FacePose(dt,pace,dash,celsius,shot,sip,actor,show,preview);
            if(show)celsius=Mathf.Lerp(36.5f,73,beat.warm);
            // Eyes acquire a new target before the neck follows. Add small changes of
            // posture over the original head motion without steering the player's aim.
            // The studio rigs rest level. Each greeting provides its own head tilt.
            bool studioMenu=show&&studio!=null;
            var face=root.rotation*Quaternion.Euler((show?(studioMenu?1f:5f):-pitch*.76f)+lookPitch,
                (show?-12:0)+lookYaw,(show&&!studioMenu?(look==1?3:look==2?-5:-2):0)+lookRoll)*rest[0];
            bones[0].rotation=Quaternion.Slerp(bones[0].rotation,face,studioMenu?1f:show?.88f:.81f);
            if(!show)ApplyFlinch(dt);
            portrait?.Range(show,bones[0].position);
            bool live22=!show&&actor!=null&&actor.alive;
            if(hot||live22||celsius>52||limeFace!=null){
                portrait?.Climate(live22?celsius:0);
                hot=live22||celsius>52;
                heat.SetFloat(HeatState22,live22?celsius:0);
                float warning=Mathf.SmoothStep(0,1,Mathf.InverseLerp(52,100,celsius))*(.9f+.1f*Mathf.Sin(t*10));
                heat.SetColor("_Color",new Color(1+.53f*warning,1-.45f*warning,1-.53f*warning));
                if(limeFace!=null)heat.SetVector("_Gecko",limeFace.Eyes);
                body.SetPropertyBlock(hot||limeFace!=null?heat:null);
            }
        }
        internal Quaternion StudioAlignment=>Quaternion.Inverse(root.rotation)*bones[0].rotation*Quaternion.Inverse(rest[0]);
        internal Vector3 Chest=>root.InverseTransformPoint(bones[50].position);
    }
}
