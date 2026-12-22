using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        internal List<Actor> sunlight20;
        internal float exposure20;
        internal Actor protectedSun20;
        internal bool hideLocal20;
        void RenderBurn20()
        {
            if(sunlight20==null||exposure20<0)return;
            float t=exposure20;
            foreach(var a in sunlight20)
            {
                if(!a.alive||a==protectedSun20||(a.id==0&&hideLocal20)||Climate.Inside(a.Pos))continue;
                Vector3 p=a.Pos;float z=Z(p+Vector3.up);
                if(z<.62f||z>65||Abs(Vector3.Dot(p-eye,right))>z*1.44f)continue;
                float size=Clamp(11/z,.55f,2.1f);
                for(int j=0;j<18;j++)
                {
                    float seed=j*9.53f+a.id*2.64f;
                    float u=Repeat(t*(.85f+.07f*(j%6))+seed,1);
                    float angle=seed+u*1.66f;
                    var ring=new Vector3(Cos(angle),0,Sin(angle))*(.31f+.07f*Cos(seed*11+t*6));
                    Vector3 point=p+ring+Vector3.up*(u*2.05f+.15f*Sin(seed));
                    float alpha=Sin(u*PI);
                    var rise=(Vector3.up+right*(.34f*Sin(seed+t*4)))*(.07f+.09f*alpha);
                    Stroke(point,point+rise,5.8f*size,0,new Color(1,.17f,.015f,.6f*alpha));
                    Stroke(point,point+rise*.74f,2.5f*size,.64f,new Color(1,.89f,.14f,alpha));
                }
            }
        }
    }
}
