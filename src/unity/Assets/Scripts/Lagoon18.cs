using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // The actual playable seabed is kept collision-free here. These meshes
    // are drawn by the world camera only, behind the playable boardwalks.
    internal static class Lagoon18
    {
        public static void Build(Transform parent)
        {
            var root=Art.Group(parent,"Sulawesi Sea • Bohey Dulang caldera");
            Sea(root);
            new Islands().Build(root);
        }

        // A periodic field of refracted wave cells. Two differently oriented
        // samples advect in the shader, so the seams don't track the camera.
        static Texture2D Ripples()
        {
            const int n=256,cells=16;
            var tex=new Texture2D(n,n,TextureFormat.RGBA32,true,true){
                name="Suluk Sea • wave slopes and light cells",wrapMode=TextureWrapMode.Repeat,
                filterMode=FilterMode.Trilinear,anisoLevel=4
            };
            var rng=new System.Random(879);
            var origins=new Vector2[cells*cells];
            for(int i=0;i<origins.Length;i++)
                origins[i]=new Vector2(.13f+.74f*(float)rng.NextDouble(),.13f+.74f*(float)rng.NextDouble());
            var colors=new Color32[n*n];
            for(int j=0;j<n;j++)for(int i=0;i<n;i++){
                float x=(float)i/n,y=(float)j/n,dx=x*cells,dy=y*cells;
                int cx=(int)dx,cy=(int)dy;
                float f=8,g=9;
                for(int k=cy-1;k<=cy+1;k++)for(int l=cx-1;l<=cx+1;l++){
                    Vector2 cell=origins[(k&(cells-1))*cells+(l&(cells-1))];
                    float a=dx-l-cell.x,b=dy-k-cell.y;
                    float s=a*a+b*b;
                    if(s<f){g=f;f=s;}else if(s<g)g=s;
                }
                float u=2*PI*x,v=2*PI*y;
                float crest=Sqrt(g)-Sqrt(f);
                float bend=Sin(4*u+v)+.52f*Cos(3*v-7*u)+.16f*Sin(14*v+5*u);
                float phase=v*8+u*3+1.7f*bend;
                float sx=Sin(phase)+.61f*Sin(u*11+v*3+2*bend)+.31f*Cos(17*v+u*23-bend);
                float sy=Cos(5*u-9*v+1.14f*bend)+.58f*Sin(13*v+4*u+bend)+.37f*Cos(11*u+29*v+2*bend);
                colors[j*n+i]=new Color(.5f+.243f*sx,.5f+.244f*sy,Exp(-23*crest*crest),Clamp01(1f-Sqrt(f)*1.56f));
            }
            tex.SetPixels32(colors);tex.Apply(true,true);
            return tex;
        }
        static void Sea(Transform root)
        {
            const int radius=72,width=radius*2+1;
            float Coord(int i){
                float a=Abs(i);
                return Sign(i)*(a*1.5f+.85f*Pow(Max(0,a-49),2));
            }
            var points=new Vector3[width*width];var tris=new int[(width-1)*(width-1)*6];
            int next=0;
            for(int j=0;j<width;j++)for(int i=0;i<width;i++){
                int k=j*width+i;
                points[k]=new Vector3(Coord(i-radius),0,Coord(j-radius));
                if(i==0||j==0)continue;
                tris[next++]=k-width-1;tris[next++]=k-1;tris[next++]=k;
                tris[next++]=k-width-1;tris[next++]=k;tris[next++]=k-width;
            }
            var mesh=new Mesh{name="Tidal shelf",vertices=points,triangles=tris};
            mesh.bounds=new Bounds(new Vector3(0,-1.5f,0),new Vector3(1120,3,1120));
            mesh.UploadMeshData(true);
            var go=Art.Group(root,"Tidal shelf • reflected sea").gameObject;
            go.layer=4;
            go.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=go.AddComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=true;
            var mat=new Material(Resources.Load<Shader>("Lagoon18Water"));
            mat.SetTexture("_Ripples18",Ripples());
            renderer.sharedMaterial=mat;
        }

        sealed class Islands
        {
            readonly List<Vector3> pts=new List<Vector3>();
            readonly List<int> tris=new List<int>();
            readonly List<Color32> colors=new List<Color32>();
            readonly System.Random random=new System.Random(456360);
            float J(float min,float max)=>Lerp(min,max,(float)random.NextDouble());
            int At(Vector3 w,Color shade){int i=pts.Count;pts.Add(w);colors.Add(shade);return i;}
            void Tri(int i,int j,int k){tris.Add(i);tris.Add(j);tris.Add(k);}
            static Vector3 Rad(float a)=>new Vector3(Sin(a),0,Cos(a));
            static readonly Vector3 up=Vector3.up;
            // A bent, tapering strip rather than a cone. A series of saddles
            // along the old rim gives the impression of a half-flooded crater.
            void Rim(float from,float to,float radius,float halfWidth,float top,int columns,float offset)
            {
                const int rows=29;
                int start=pts.Count;
                for(int i=0;i<=columns;i++){
                    float f=(float)i/columns,a=Lerp(from,to,f)*Deg2Rad;
                    var dir=Rad(a);var tan=Rad(a+PI*.5f);
                    float c=Clamp01(Sin(f*PI)),length=Pow(c,.48f);
                    float radial=radius+8*Cos(a*6+offset)+5*Sin(a*9-offset)+2.1f*Sin(a*21);
                    float swell=length*(.87f+.16f*Cos(11*a+offset)+.121f*Cos(29*a+.74f*offset));
                    float peak=top*Pow(c,.73f)*(.83f+.19f*Sin(14*a+offset)+.075f*Cos(38*a)+.06f*Sin(53*a-offset));
                    for(int j=0;j<rows;j++){
                        float s=2f*j/(rows-1)-1;
                        float b=Abs(s+.103f*Sin(8*a+offset));
                        float h=Pow(Clamp01(1-b*b*1.5f),1.82f);
                        float spur=Mathf.PerlinNoise(a*38.3f+offset,s*2.8f+5.4f)-.48f;
                        float y=Lerp(-2.75f,1.1f,Clamp01((1-Abs(s))*5f))*length+peak*h*(1+spur*.42f);
                        y+=J(-.018f,.018f)*top*h;
                        if(i==0||i==columns||j==0||j==rows-1)y=-3.7f;
                        float r=radial+s*swell*halfWidth+spur*4f+J(-1.0f,1.0f);
                        var p=dir*r+up*y+tan*J(-.41f,.41f);
                        float grade=Clamp01(.35f+h*.33f+spur+.16f*Sin(a*53.1f));
                        var tint=Color.Lerp(new Color(.047f,.232f,.24f),new Color(.28f,.54f,.212f),grade);
                        tint=Color.Lerp(new Color(.94f,.866f,.632f),tint,SmoothStep(0,1,InverseLerp(-.39f,1.61f,y)));
                        int id=At(p,tint);
                        if(j*i!=0){
                            Tri(id-rows-1,id,id-1);Tri(id-rows-1,id-rows,id);
                        }
                    }
                }
                // Broken treelines on top and at the toes of the cliffs.
                for(int i=2;i<columns-1;i++){
                    for(int j=4;j<rows-3;j++){
                        var p=pts[start+i*rows+j];
                        if(p.y<.6f || J(0,1)>(j<11||j>=20?.47f:.26f))continue;
                        Crown(p,J(1.54f,3.8f),J(.92f,2.3f));
                    }
                }
            }
            void Crown(Vector3 p,float r,float h){
                var tint=Color.Lerp(new Color(.041f,.215f,.155f),new Color(.329f,.54f,.177f),J(.08f,.96f));
                int apex=At(p+up*h,tint*1.06f);
                int basePoint=At(p-up*r,tint*.56f);
                float spin=J(0,2);
                for(int n=0;n<5;n++)At(p+Rad(n*PI*.4f+spin)*r*J(.82f,1.21f)+up*h*J(-.37f,.58f),tint*J(.72f,1.15f));
                for(int n=0;n<5;n++){
                    int l=basePoint+1+n,k=basePoint+1+(n+1)%5;
                    Tri(apex,l,k);Tri(basePoint,k,l);
                }
            }
            public void Build(Transform root){
                Rim(-54,1,188,35,58,118,3.9f);
                Rim(5,54,179,31,42,104,7.7f);
                Rim(62,114,205,36,30,90,11.27f);
                Rim(-130,-63,221,35,28,94,5.58f);
                Rim(127,146,178,19,8,46,8.34f);
                Rim(-22,36,259,39,48,78,9.85f);
                var mesh=new Mesh{name="Bohey Dulang • forested rim",indexFormat=IndexFormat.UInt32};
                mesh.SetVertices(pts);mesh.SetColors(colors);mesh.SetTriangles(tris,0);
                mesh.RecalculateNormals();mesh.UploadMeshData(true);
                var go=Art.Group(root,mesh.name).gameObject;
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=go.AddComponent<MeshRenderer>();
                renderer.sharedMaterial=new Material(Resources.Load<Shader>("Lagoon18Rim"));
                renderer.shadowCastingMode=ShadowCastingMode.Off;
                renderer.receiveShadows=false;
            }
        }
    }
}
