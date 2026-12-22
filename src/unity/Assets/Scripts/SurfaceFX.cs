using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        static readonly Color ember=Art.Tint("FF970B"),hotCore=Art.Tint("FFF8A7"),
            sawdust=Art.Tint("FFC670"),woodEdge=Art.Tint("8F4524"),
            grit=Art.Tint("998884"),chalk=Art.Tint("FFF3DC");

        // Fragments leave the actual hit plane, then fall in world space. Width
        // remains bounded in screen pixels, including shots straight into cover.
        void SurfaceHit(Shot s)
        {
            float t=s.age,u=t/s.life;
            var n=s.normal;
            var p=s.end+.021f*n;
            float z=Z(p);if(z<.16f||z>62)return;
            bool glass=s.finish==Finish.Glass;
            bool metal=glass||s.finish==Finish.Steel,timber=s.finish==Finish.Timber;
            float fade=(1-u*u)*(s.own?1:.64f);
            float size=Mathf.Clamp(9/z,.46f,1.46f)*(s.own?1:.72f);
            var tangent=Vector3.Cross(n,Mathf.Abs(n.y)>.86f?Vector3.forward:Vector3.up).normalized;
            var bitangent=Vector3.Cross(n,tangent);
            Vector3 refl=Vector3.Reflect((p-s.start).normalized,n);
            if(u<.34f)Star(p,s.gun,21*size*(1-u/.34f),fade,.31f);
            const float GoldenAngle=2.399963f;
            for(int j=0;j<(metal?13:timber?10:8);j++)
            {
                float angle=GoldenAngle*j+p.z*.26f+p.y;
                var radial=Mathf.Sin(angle)*tangent+Mathf.Cos(angle)*bitangent;
                float speed=(.6f+.53f*(j*11%7)/6f)*(metal?5.3f:timber?3.7f:2.7f);
                Vector3 v=(radial+.62f*n+.33f*refl)*speed;
                var q=p+v*t-Vector3.up*(t*t*4.91f);
                if(metal)
                {
                    var end=q+(v-Vector3.up*(9.81f*t))*(.071f*(1-u));
                    Stroke(q,end,size*6,0,C(glass?glow[2]:ember,fade));
                    Stroke(q,end,size*2.7f,0,C(glass?Color.white:hotCore,fade));
                    if(j%3==0)Star(q,glass?2:3,4*size*(1-u),fade,angle);
                }
                else
                {
                    var a=Rad(angle+t*(j%2==0?10:-14));
                    var r=size*pixel*z*(1-u*.84f);
                    var b=Vector3.Cross(a,forward)*(r*(timber?2.4f:4.5f));
                    var d=a*(r*(timber?10:5));
                    Quad(q-d-b,q-d+b,q+d-.61f*b,q+d+b,C(timber?woodEdge:grit,fade),C(timber?sawdust:chalk,fade));
                    if(!timber && j%2==0)
                    {
                        var dust=Vector3.Lerp(p,q,.6f)+Vector3.up*t*.43f;
                        Ring(dust,18*size*(.19f+u),19*size*(.19f+u),C(chalk,.39f*fade));
                    }
                }
            }
        }
    }
}
