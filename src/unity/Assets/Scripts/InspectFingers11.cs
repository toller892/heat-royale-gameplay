using UnityEngine;

namespace HeatRoyale
{
    // The fifth channel is opposition. Index, middle, ring and little fingers
    // do not clamp at the same rate or to the same limit during a reach.
    internal struct Digits11
    {
        public Vector4 curl;
        public float thumb,splay;
        public Digits11(float i,float m,float r,float l,float thumb,float spread=0)
        {curl=new Vector4(i,m,l,r);this.thumb=thumb;splay=spread;}
        public static Digits11 Blend(Digits11 a,Digits11 b,float u)
        {
            a.curl=Vector4.Lerp(a.curl,b.curl,u);
            a.thumb=Mathf.Lerp(a.thumb,b.thumb,u);a.splay=Mathf.Lerp(a.splay,b.splay,u);return a;
        }
        public static Digits11 Cup=>new(.23f,.25f,.32f,.39f,.08f,.42f);
        public static Digits11 Pinch=>new(.60f,.39f,.56f,.71f,.46f,.18f);
        public static Digits11 Hook=>new(.54f,.62f,.66f,.69f,.58f,-.04f);
        public static Digits11 Spread=>new(.02f,.04f,.085f,.125f,.015f,1);
        public static Digits11 Point=>new(.03f,.63f,.73f,.78f,.55f,.08f);
    }
    internal sealed partial class CastRig
    {
        static void Fingers11(Skin skin,Transform[] list,int start,int source,Digits11 shape,float blend)
        {
            var fist=skin.clips[0].rotations[0];
            for(int k=0;k<5;k++)
            {
                float curl=k==4?shape.thumb:shape.curl[k];
                for(int j=1;j<=3;j++)
                {
                    int idx=4*k+j;
                    int b=source+idx;
                    var member=list[start+idx];
                    var target=Quaternion.Slerp(skin.bindRot[b],fist[b],Mathf.Clamp01(curl*(j==1?.93f:j==2?1.04f:1)));
                    member.localRotation=Quaternion.Slerp(member.localRotation,target,blend);
                }
            }
            // Splay at the knuckles only, relative to the current palm plane.
            var index=list[start+3];var little=list[start+11];
            var normal=Vector3.Cross(list[start+20].position-index.position,little.position-index.position).normalized;
            for(int k=0;k<4;k++)
            {
                var joint=list[start+4*k+3];
                float angle=k==0?7:k==1?1:k==2?-12:-5;
                joint.rotation=Quaternion.AngleAxis(angle*shape.splay*blend,normal)*joint.rotation;
            }
        }
        internal void ActLeft11(Vector3 pos,Quaternion rot,Digits11 shape,float u)
        {
            var wrist=bones[22];
            var canonical=Quaternion.AngleAxis(90,Vector3.up)*rest[22];
            var previous=Quaternion.Inverse(root.rotation)*wrist.rotation*Quaternion.Inverse(canonical);
            var aim=Vector3.Lerp(root.InverseTransformPoint(wrist.position),pos,u);
            Reach(-1,root,aim,Quaternion.Slerp(previous,rot,u),Hold.Fruit,1);
            Fingers11(skin,bones,2,2,shape,u);
        }
        internal Vector3 LeftJoint11(int j)=>root.InverseTransformPoint(bones[2+j].position);

        internal sealed partial class ViewHand
        {
            internal void Act11(Vector3 position,float scale,Quaternion palm,Digits11 shape,float mix)
            {
                var elbow=new Vector3(-.83f,-.89f,-.08f);
                var along=(position-elbow).normalized;
                var lower=Quaternion.FromToRotation(palm*Vector3.forward,along)*palm;
                Quaternion old=root.localRotation*bone[20].localRotation;
                root.localPosition=Vector3.Lerp(root.localPosition,position,mix);
                root.localScale=Vector3.Lerp(root.localScale,Vector3.one*scale,mix);
                root.localRotation=Quaternion.Slerp(root.localRotation,lower,mix);
                bone[20].localRotation=Quaternion.Inverse(root.localRotation)*Quaternion.Slerp(old,palm*neutral,mix);
                Fingers11(skin,bone,0,2,shape,mix);
            }
            internal void Correct11(Vector3 delta)=>root.localPosition+=delta;
            internal void Uncurl11(float weight)
            {
                for(int i=1;i<4;i++)
                    bone[i].localRotation=Quaternion.Slerp(bone[i].localRotation,skin.bindRot[offset+2+i],weight);
            }
        }
    }
}
