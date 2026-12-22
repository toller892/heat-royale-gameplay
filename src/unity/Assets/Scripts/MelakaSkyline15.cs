using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // Low-detail roofscape outside the 70 m play square. The bridge and quays
    // continue the existing water plane. No colliders, lights or map markers.
    internal sealed class MelakaSkyline15
    {
        readonly List<Vector3> vertices=new List<Vector3>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<int> indices=new List<int>();
        readonly Dictionary<string,Color32> palette=new Dictionary<string,Color32>();
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static readonly Vector3 U=Vector3.up,R=Vector3.right,F=Vector3.forward;
        const string Stone="BCA07C",Pale="E3D2B4",Brick="954B39",Dark="38494A",Wood="503733";
        static readonly string[] walls={"BF8D66","A6755B","B2755B","BCB194","798E82","CF996F","A16D56"};
        static readonly string[] roof={"9A4831","733D34","AC5D3E","845144"};
        System.Random rng;
        float Range(float a,float b)=>Lerp(a,b,(float)rng.NextDouble());
        void Face(string col,Vector3 a,Vector3 b,Vector3 c,Vector3 d)
        {
            if(!palette.TryGetValue(col,out var tint)){
                tint=Art.Tint(col);
                tint.a=(byte)(MarketWorld.SurfaceCode(col)*255);
                palette.Add(col,tint);
            }
            int n=vertices.Count;
            vertices.Add(a);vertices.Add(b);vertices.Add(c);vertices.Add(d);
            for(int i=0;i<4;i++)colors.Add(tint);
            indices.Add(n);indices.Add(n+1);indices.Add(n+2);
            if(a!=d){indices.Add(n);indices.Add(n+2);indices.Add(n+3);}
        }
        void Panel(string col,float x,float y,float z,float w,float h)
        {
            var p=V(x,y,z);var u=R*w*.5f;var v=U*h*.5f;
            Face(col,p-u-v,p-u+v,p+u+v,p+u-v);
        }
        void Box(string col,float x,float y,float z,float w,float h,float d)
        {
            var p=V(x,y,z);var u=R*w*.5f;var v=U*h*.5f;var f=F*d*.5f;
            Panel(col,x,y,z-d*.5f,w,h);
            Face(col,p+u-v-f,p+u+v-f,p+u+v+f,p+u-v+f);
            Face(col,p-u-v+f,p-u+v+f,p-u+v-f,p-u-v-f);
            Face(col,p-u+v-f,p-u+v+f,p+u+v+f,p+u+v-f);
        }
        void Hip(string col,Vector3 p,float w,float d,float rise,float ridge)
        {
            var a=p-R*w-F*d;var b=p-R*w+F*d;
            var c=p+R*w+F*d;var e=p+R*w-F*d;
            var l=p+U*rise-R*ridge;var r=p+U*rise+R*ridge;
            Face(col,a,l,r,e);Face(col,e,r,c,e);Face(col,c,r,l,b);Face(col,b,l,a,b);
        }
        void Leaves(Vector3 center,float radius,float h,string tone)
        {
            for(int i=0;i<6;i++){
                float t=i*PI/3,b=t+PI/3;
                var a=center+V(Cos(t)*radius,0,Sin(t)*radius);
                var d=center+V(Cos(b)*radius,0,Sin(b)*radius);
                Face(tone,a,center+U*h,d,a);
                Face("355946",d,center-U*(.84f*h),a,d);
            }
        }
        void Tree(float x,float z,float h)
        {
            Box(Wood,x,h*.41f,z,.48f,h*.84f,.48f);
            for(int j=0;j<6;j++)
            {
                var p=V(x+Sin(j*2.4f)*1.38f,h+Range(-1.35f,.48f),z+Cos(j*2.4f)*1.13f);
                Leaves(p,Range(1.53f,2.49f),Range(1.35f,2.22f),j%2==0?"547249":"456C4B");
            }
            Leaves(V(x-.52f,h+.94f,z),2.11f,1.62f,"6C834B");
        }
        void Bridge()
        {
            // Single masonry arch. The soffit, spandrels and railings are visible
            // through one another even from a camera down at water level.
            const float z=80.1f;
            for(int i=0;i<18;i++){
                float t=i*PI/18,b=(i+1)*PI/18;
                Vector3 P(float angle,float r)=>V((4.66f+r)*Cos(angle),-.48f+(3.28f+r)*Sin(angle),z);
                var a=P(t,0);var c=P(b,0);var u=P(t,.34f);var v=P(b,.34f);
                Face(i%3==0?Stone:Pale,a,c,v,u);
                Face("60443B",c,a,a+F*3.25f,c+F*3.25f);
                Face(Brick,u,v,V(v.x,3.38f,z),V(u.x,3.38f,z));
            }
            for(int sign=-1;sign<=1;sign+=2){
                Box(Brick,sign*6.65f,1.42f,z+1.61f,3.31f,3.92f,3.22f);
                Box(Stone,sign*5.02f,1.42f,z+1.54f,.42f,3.92f,3.46f);
                Box(Pale,sign*4.96f,4.01f,z,.51f,1.26f,.54f);
                Box(Brick,sign*4.96f,4.69f,z,.68f,.17f,.67f);
                Box(Dark,sign*4.96f,5.12f,z,.14f,.76f,.14f);
                Hip(Dark,V(sign*4.96f,5.97f,z),.44f,.44f,.34f,0);
                Box("F6C88B",sign*4.96f,5.72f,z,.52f,.56f,.48f);
            }
            Box(Pale,0,3.39f,z+1.51f,16,.24f,3.62f);
            for(int j=-16;j<=16;j++)
                Box(Brick,j*.49f,3.95f,z,.105f,.94f,.136f);
            Box(Wood,0,4.39f,z,16,.13f,.22f);
            // The channel turns out of view beyond a shaded, tree-lined quay.
            Box("655952",0,.26f,114,23,1.83f,6);
            Box(Stone,0,1.22f,114,23,.2f,6.2f);
            for(int i=-2;i<=2;i++)Tree(i*4.13f,113,Range(6,9.8f));
            for(int s=-1;s<=1;s+=2){
                Box("806958",s*6.64f,-.23f,92.68f,3.42f,1.12f,43.36f);
                Box(Stone,s*5.25f,.37f,92.8f,.69f,.14f,43.6f);
                for(int i=0;i<4;i++)Tree(s*6.2f,76.38f+i*9.48f,Range(5.98f,9.08f));
                for(int j=0;j<4;j++){
                    float z1=87.1f+6.4f*j;
                    float h=Range(5,9);
                    Box(walls[j],s*11,h*.5f,z1,7,h,6.36f);
                    Hip(roof[j],V(s*11,h,z1),3.79f,3.54f,1.88f,2.02f);
                }
            }
        }
        void Tower(float x,float z,float h)
        {
            Box(Stone,x,h*.5f,z,5,h,5);
            Box(Brick,x,h-.3f,z,5.54f,.65f,5.54f);
            Box(Pale,x,h+1.59f,z,4.18f,3.44f,4.18f);
            for(int k=-1;k<=1;k++)Panel(Dark,x+k*1.22f,h+1.64f,z-2.14f,.758f,2.28f);
            Hip("385459",V(x,h+3.23f,z),2.95f,2.95f,1.84f,0);
            Box(Stone,x,h+5,z,1.73f,1.39f,1.73f);
            Hip("385459",V(x,h+5.56f,z),1.47f,1.47f,1.86f,0);
            Box(Wood,x,h+7.88f,z,.17f,1.7f,.17f);
        }
        internal void Build(Transform root,int quadrant,bool river)
        {
            rng=new System.Random(14273+quadrant*56);
            if(river)Bridge();
            for(int s=-1;s<=1;s+=2){
                float gap=river?5.1f:0;
                Box("AE8663",s*(115+gap)*.5f,river?-.62f:-.69f,94,115-gap,1.18f,46);
            }
            // Stagger the two ridgelines so neither reads like a perimeter wall.
            for(int row=0;row<2;row++){
                float x=-99;
                while(x<99){
                    float w=Range(7.2f,14.4f);
                    float u=x+w*.5f;
                    x+=w;
                    if(river && Abs(u)<8f+w*.5f)continue;
                    float z=Range(91,94)+row*13;
                    float h=Range(8.3f,14.6f)+row*Range(1,5);
                    Box(walls[rng.Next(7)],u,h*.5f,z,w-.08f,h,9);
                    Hip(roof[rng.Next(4)],V(u,h,z),w*.5f+.28f,5.05f,Range(1.81f,3.34f),w*Range(.19f,.44f));
                    Box(Pale,u,h-.41f,z-4.46f,w,.283f,.53f);
                    for(int j=-1;j<=1;j++)
                        Panel(Dark,u+w*.29f*j,h-2.29f,z-4.62f,1.58f,2.39f);
                    if(row==0 && rng.Next(3)!=0)Tree(u,86,Range(9,14));
                }
            }
            for(int j=-5;j<=5;j++){
                float x=13.63f*j+Range(-3,3);
                if(river && Abs(x)<7)continue;
                Tree(x,72.7f,Range(6.38f,10.89f));
            }
            if(quadrant==0 || quadrant==1)Tower(quadrant==0?39:-24,101,quadrant==0?15.6f:12.3f);
            else{
                // Layered hipped roofs on the opposite bank.
                float x=quadrant==2?-35:28;
                Box(Pale,x,6,103,14,12,14);
                for(int i=0;i<3;i++){
                    float span=8.9f-2.49f*i;
                    Hip("4B665D",V(x,11.85f+i*3,103),span,span,3.9f,0);
                    if(i<2)Box(Wood,x,13.13f+i*3,103,span*1.24f,3.23f,span*1.24f);
                }
                Box(Stone,x,22.15f,103,.19f,1.59f,.19f);
            }
            var m=new Mesh{name="Distant quays and ridge tiles",indexFormat=IndexFormat.UInt32};
            m.SetVertices(vertices);m.SetColors(colors);m.SetTriangles(indices,0);
            m.RecalculateNormals();m.RecalculateBounds();
            var host=Art.Group(root,m.name);
            host.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
            host.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.VertexPaint;
        }
    }
}
