using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    // A shallow curved mouth seated against Lime's short snout. The midline,
    // corners and aperture move separately, including a small lower lip.
    internal sealed class LimeActing
    {
        internal Vector4 Eyes {get;private set;}
        readonly SkinnedMeshRenderer mouth;
        const int Steps=24,Rows=5;
        static Vector3[] Pose(float smile,float open,float frown)
        {
            var points=new Vector3[(Steps+1)*Rows];
            for(int i=0;i<=Steps;i++)
            {
                float u=2f*i/Steps-1,x=u*(44+10*smile-6*frown);
                float a=u*u,b=1-a,depth=171.5f-.0034f*x*x;
                float curve=1579+a*(5+13*smile-12*frown)+2*smile*u+2*frown;
                float width=Mathf.Sqrt(b);
                for(int j=0;j<Rows;j++)
                {
                    float dy=width*(3.0f-j*1.5f+open*(j==0?3:j==1?1:j==2?-10:j==3?-17:-20));
                    float z=depth+.33f*Mathf.Min(0,curve+dy-1580)+2.1f*width;
                    points[i*Rows+j]=new Vector3(x,curve+dy,z)*.001f;
                }
            }
            return points;
        }
        // The shared geometry has immutable deltas and each renderer has its own weights.
        static Mesh lips;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NewSession()=>lips=null;
        internal LimeActing(Transform root,Transform[] bones,SkinnedMeshRenderer body)
        {
            var node=Art.Group(root,"Lime / grin");
            node.SetParent(bones[0],true);
            mouth=node.gameObject.AddComponent<SkinnedMeshRenderer>();
            mouth.sharedMaterial=body.sharedMaterial;
            mouth.rootBone=bones[0];mouth.bones=new[]{bones[0]};
            mouth.updateWhenOffscreen=true;
            mouth.shadowCastingMode=ShadowCastingMode.Off;
            if(!lips)
            {
                var p=Pose(0,0,0);
                var color=new Color32[p.Length];var weights=new BoneWeight[p.Length];
                var normals=new Vector3[p.Length];
                int[] tri=new int[Steps*(Rows-1)*6];int k=0;
                for(int i=0;i<p.Length;i++)
                {
                    color[i]=i%Rows==3?new Color32(206,83,74,64):new Color32(45,38,48,64);
                    weights[i]=new BoneWeight{weight0=1};
                    normals[i]=Vector3.forward;
                    if(i>=Steps*Rows||i%Rows==Rows-1)continue;
                    tri[k++]=i;tri[k++]=i+1;tri[k++]=i+Rows;
                    tri[k++]=i+1;tri[k++]=i+Rows+1;tri[k++]=i+Rows;
                }
                lips=new Mesh{name="Lime lip contours",vertices=p,normals=normals,colors32=color,
                    triangles=tri,boneWeights=weights,bindposes=new[]{bones[0].worldToLocalMatrix*node.localToWorldMatrix}};
                void Add(string name,Vector3[] q)
                {
                    for(int i=0;i<p.Length;i++)q[i]-=p[i];
                    lips.AddBlendShapeFrame(name,100,q,null,null);
                }
                Add("Smile",Pose(1,0,0));Add("Jaw",Pose(0,1,0));Add("Frown",Pose(0,0,1));
            }
            mouth.sharedMesh=lips;mouth.localBounds=new Bounds(Vector3.zero,Vector3.one*4);
        }
        internal void Apply(in FaceBeat f)
        {
            float pinch=Mathf.Clamp01(f.squint*.81f+.26f*f.focus+.17f*f.smile+.15f*f.sad);
            Eyes=new Vector4(f.gazeX,f.gazeY,Mathf.Lerp(pinch,1,f.blink),f.smile-f.sad);
            mouth.SetBlendShapeWeight(0,100*f.smile);
            mouth.SetBlendShapeWeight(1,100*f.open);
            mouth.SetBlendShapeWeight(2,100*Mathf.Clamp01(f.hurt+f.sad+.43f*f.warm+.24f*f.focus));
        }
    }
}
