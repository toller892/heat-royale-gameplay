using UnityEngine;
using Ring = HeatRoyale.HeroSculpt.Ring;

namespace HeatRoyale
{
    internal static class Wristwear
    {
        internal static void Fit(Transform wrist,int look,int side)
        {
            HeroSculpt.Part(wrist,"Woven band "+look+(side<0?" L":" R"),
                b=>Weave(b,look,side),true);
        }

        static void Weave(HeroSculpt b,int look,int side)
        {
            bool slim=look==1, left=side<0;
            int cloth=slim?0x144566:look==2?0x281F40:0x086965;
            int binding=slim?0xDF631A:look==2?0x6742A1:0x10394B;
            int thread=slim?0xF4BF61:look==2?0xAADA38:0x5ACFBC;
            int enamel=slim?0xFF802C:look==2?0xB0E63E:0xFFC04B;

            // The forearm cross section is oblique, especially on the male rig.
            // Work in millimetres along its principal axes. Positive d is toward the palm.
            float tilt=(slim?-9f:-42f)*side*Mathf.Deg2Rad;
            Vector3 x=new Vector3(Mathf.Cos(tilt),Mathf.Sin(tilt),0);
            Vector3 y=Vector3.Cross(Vector3.forward,x);
            Vector3 center=new Vector3(side*(slim?3f:6f),slim?-1f:-7f,-41f);
            float half=left?16.5f:14.5f;
            float W(float d)=>slim?35.6f-.035f*d:42.8f-.21f*d;
            float H(float d)=>slim?27.6f-.10f*d:34.9f-.105f*d;
            Ring Edge(float d,float lift)=>new Ring((center+Vector3.forward*d)*.001f,
                (W(d)+lift)*.001f,(H(d)+lift)*.001f);
            Vector3 Surface(float a,float d,float lift=0)
            {
                var section=Edge(d,lift);
                return section.p+x*(Mathf.Cos(a)*section.w)+y*(Mathf.Sin(a)*section.h);
            }

            // Fold the ends back into the skin so the band stays closed when the hand bends.
            b.Loft(cloth,x,36,Edge(-half,-10),Edge(-half+.08f,-2),
                Edge(-half+.7f,-.55f),Edge(-half+1.9f,0),
                Edge(half-1.9f,0),Edge(half-.7f,-.55f),
                Edge(half-.08f,-2),Edge(half,-10));
            float hem=half-4.2f;
            b.Loft(binding,x,36,Edge(hem-2.6f,-.25f),Edge(hem-2.1f,.36f),
                Edge(hem+1.8f,.36f),Edge(hem+2.5f,-.35f));

            // Two short diagonal woven bars on the back of each wrist.
            float top=Mathf.PI*.5f-tilt;
            float seam=top+side*(left?.64f:.14f);
            for(int i=0;i<2;i++)
            {
                float a=seam+side*i*.105f;
                Ring Stitch(float t,float radius)=>new Ring(
                    Surface(a+side*.13f*t,-3+13*t,.15f),radius,.00054f);
                b.Loft(i==0?thread:binding,x,8,Stitch(0,0),Stitch(.12f,.00115f),
                    Stitch(.5f,.00115f),Stitch(.88f,.00115f),Stitch(1,0));
            }
            if(!left)return;

            // Low profile enamel tab on the dorsal face, angled slightly toward the thumb.
            float angle=top+.10f;
            Vector3 p=Surface(angle,-1);
            Vector3 along=Surface(angle,1)-Surface(angle,-3);
            Vector3 around=Surface(angle+.03f,-1)-Surface(angle-.03f,-1);
            Quaternion q=Quaternion.LookRotation(Vector3.Cross(around.normalized,along.normalized),along.normalized);
            Vector3 Face(float mm)=>p+q*Vector3.forward*(mm*.001f);
            b.Box(binding,Face(.15f),new Vector3(.024f,.021f,.0042f),.002f,q.eulerAngles,2);
            b.Box(0x122333,Face(2.3f),new Vector3(.021f,.018f,.0016f),.00075f,q.eulerAngles,2);
            Vector2 P(float a,float d)=>new Vector2(a,d);
            b.Badge(enamel,Face(3),q,.001f,.00047f,P(.35f,.25f),
                P(-4.3f,-.8f),P(-.7f,6.1f),P(3.4f,6.1f),P(.95f,1.05f),
                P(4.5f,1.05f),P(-2.3f,-6.1f),P(-.75f,-.8f));
        }
    }
}
