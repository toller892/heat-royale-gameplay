using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal sealed partial class MythicInspectionFX
    {
        // One normalized timeline. Each world-space seed grows at the
        // moving hand, releases, then closes on a real muzzle or fore-end.
        void Stage11(int id,bool first)
        {
            int tint=id==85?0xFF4922:id==86?0x65E6FF:id==87?0xA25DFF:id==88?0x0EDFE2:0xFFCC48;
            int night=id==85?0x4B0A27:id==86?0x07124F:id==87?0x220E4B:id==88?0x031D50:0x012C48;
            float strike=id==85?.56f:id==86?.54f:id==87?.565f:id==88?.57f:.51f;
            float lead=id==87?.22f:id==86?.26f:.385f;
            float dim=S(lead,strike-.026f,t)*S(.839f,.68f,t);
            float kick=S(strike-.008f,strike+.006f,t)*S(strike+.068f,strike+.006f,t);
            float stage=alpha;
            if(dim>.001f)
            {
                // A falloff behind the scene outlines the bright silhouettes.
                // The weapon and the player's arm still occlude it by depth.
                alpha=stage*dim;
                Vector3 back=crown+P(0,0,.82f);
                Glow(back,first?5.83f:3.86f,night,first?.87f:.7f);
                Glow(back,2.91f,night,.59f);
                Glow(back,1.96f,tint,.17f+.56f*kick);
                alpha=stage;
            }
            if(t<lead+.12f)
            {
                float v=S(.18f,.29f,t)*S(lead+.12f,lead,t);
                Glow(grip,.28f,tint,.53f*v);
                if(v>.01f)Star(grip,.082f*v,Milk,14*t);
            }
            switch(id)
            {
                case 85:Dragon(crown+P(0,first?-.169f:0));break;
                case 86:Moon(crown+P(first?.286f:-.24f,first?-.122f:-.476f));break;
                case 87:Drums(crown+P(0,first?-.083f:0));break;
                case 88:Whale(crown);break;
                case 89:Peacock(crown+P(first?.231f:.046f,first?.092f:.123f));break;
            }
            if(t<.695f)return;
            // Last pulse travels the weapon from backplate to muzzle. The
            // residue follows the material: ice chips, fire, rain or quills.
            alpha=stage*S(.695f,.785f,t)*S(.943f,.883f,t);
            float charge=InverseLerp(.719f,.893f,t);
            for(int i=0;i<19;i++)
            {
                float u=charge*1.28f-i*.0175f;
                if(u<0||u>1)continue;
                float h=t*21+i*.53f;
                var q=Socket(u,.236f+.018f*Sin(i),h);
                if(id==87)Thunder(q,Socket(u,.242f,h+.99f),.005f);
                else if(id==88)Ring(q,.056f,.007f,Sky,.95f);
                else if(id==86)Jewel(q,R(h)*.107f,.037f,Milk,Sky);
                else if(id==89)Jewel(q,R(h)*.12f,.038f,Sun,0x0BE7B3);
                else Tri(q-P(.056f,0),q+P(.056f,0),q+P(.04f,.225f),Gold,Milk);
            }
            float flare=S(.811f,.855f,t)*S(.932f,.858f,t);
            Glow(Socket(1),.69f,tint,.83f*flare);
            Star(Socket(1),.32f*flare,Milk,t*12);
            alpha=stage;
        }
        // Advance a succession of tapered, perspective-projected ribs.
        // Surface normals rotate around the animated 3D centreline.
        void Lathe(Vector3 a,Vector3 b,Vector3 da,Vector3 db,float ra,float rb,
            int belly,int shadow,int paint,int edge)
        {
            Vector3 va=Normal(da),vb=Normal(db);
            var za=Vector3.Cross(va,da.normalized);
            var zb=Vector3.Cross(vb,db.normalized);
            Vector3 aa=a-va*ra,bb=b-vb*rb;
            int last=belly;
            for(int j=1;j<=10;j++)
            {
                float ang=PI*j*.1f;
                var na=a+ra*(za*Sin(ang)-va*Cos(ang));
                var nb=b+rb*(zb*Sin(ang)-vb*Cos(ang));
                int next=j<3?belly:j<=5?shadow:j<=8?paint:edge;
                int n=vertices.Count;
                var lo=Shade(last);var hi=Shade(next);
                Vertex(aa,lo);Vertex(bb,lo);Vertex(na,hi);Vertex(nb,hi);
                Face(n,n+1,n+2);Face(n+2,n+1,n+3);
                aa=na;bb=nb;last=next;
            }
        }
        void Scatter(Vector3 p,float u,int c,int n,float width,float tilt)
        {
            if(u<=0||u>=1)return;
            for(int i=0;i<n;i++)
            {
                float h=2.39996f*i+tilt;
                var d=R(h);
                d.y*=.72f;
                float v=1-(1-u)*(1-u);
                var a=p+d*(width*v*(.53f+.49f*Abs(Sin(i*17))))+P(0,-u*u*.45f,.94f*Sin(i*41)*v);
                float w=(.03f+.041f*Abs(Cos(i*11)))*(1-u*u);
                Jewel(a,d*(w*(2.3f+Sin(i))),w*.54f,c,Milk);
                if(i%4==0)Star(a,w*1.8f,Milk,h+u*3);
            }
        }
    }
}
