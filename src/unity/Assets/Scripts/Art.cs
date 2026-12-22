using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public static class Art
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache() { paints.Clear(); vertex=flat=null; }
        static readonly Dictionary<string, Material> paints = new Dictionary<string, Material>();
        static Material vertex, flat;
        public static Material VertexPaint => vertex ? vertex : (vertex = new Material(Resources.Load<Shader>("MarketLit")));
        public static Material Flat => flat ? flat : (flat = new Material(Resources.Load<Shader>("Candy")));
        public static Color Tint(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex.StartsWith("#") ? hex : "#"+hex, out var c) ? c : Color.white;
        }
        public static Material Paint(string hex)
        {
            if (!paints.TryGetValue(hex,out Material m) || !m)
                paints[hex] = m = new Material(VertexPaint) {color=Tint(hex), name=hex};
            return m;
        }
        public static Transform Group(Transform parent,string name,Vector3 localPosition=default)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent,false);
            t.localPosition=localPosition;
            return t;
        }
        static Transform Piece(PrimitiveType primitive,Transform parent,string name,Vector3 p,Vector3 s,string hex,bool solid,Vector3 r)
        {
            var o=GameObject.CreatePrimitive(primitive);
            o.name=name;
            Transform t=o.transform;
            t.SetParent(parent,false); t.localPosition=p; t.localEulerAngles=r;
            if(primitive==PrimitiveType.Cylinder) s.y*=.5f;
            t.localScale=s;
            o.GetComponent<Renderer>().sharedMaterial=Paint(hex);
            if(!solid) Object.DestroyImmediate(o.GetComponent<Collider>());
            return t;
        }
        public static Transform Box(Transform parent,string name,Vector3 localPosition,Vector3 size,string hex,bool solid=false,Vector3 rotation=default)
            => Piece(PrimitiveType.Cube,parent,name,localPosition,size,hex,solid,rotation);
        public static Transform Ball(Transform parent,string name,Vector3 localPosition,Vector3 size,string hex,bool solid=false,Vector3 rotation=default)
            => Piece(PrimitiveType.Sphere,parent,name,localPosition,size,hex,solid,rotation);
        public static Transform Cylinder(Transform parent,string name,Vector3 localPosition,Vector3 size,string hex,bool solid=false,Vector3 rotation=default)
            => Piece(PrimitiveType.Cylinder,parent,name,localPosition,size,hex,solid,rotation);

        // Bake once in root space. Keep colliders and animation pivots independent of the render mesh.
        public static void Batch(Transform parent,bool architecture=false,bool timberUV=false)
        {
            var filters=parent.GetComponentsInChildren<MeshFilter>();
            var verts=new List<Vector3>(); var norms=new List<Vector3>();
            var cols=new List<Color32>(); var tris=new List<int>();
            // Only boardwalk batches need local coordinates for the
            // grain, edge bevel and screw sockets. Preserve them over batching.
            var plankUV=timberUV?new List<Vector4>():null;
            int part=0;
            void Flush()
            {
                if(verts.Count==0)return;
                var mesh=new Mesh{name=parent.name+" / "+(++part),indexFormat=IndexFormat.UInt32};
                mesh.SetVertices(verts); mesh.SetNormals(norms); mesh.SetColors(cols);
                if(plankUV!=null){mesh.SetUVs(0,plankUV);plankUV.Clear();}
                mesh.SetTriangles(tris,0); mesh.UploadMeshData(true);
                var obj=Group(parent,mesh.name).gameObject;
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                obj.AddComponent<MeshRenderer>().sharedMaterial=VertexPaint;
                verts.Clear(); norms.Clear(); cols.Clear(); tris.Clear();
            }
            foreach (var f in filters)
            {
                var r=f.GetComponent<MeshRenderer>(); var m=f.sharedMesh;
                if(!r || !r.enabled || !m || !m.isReadable || !r.sharedMaterial ||
                   r.sharedMaterial.shader!=VertexPaint.shader) continue;
                if(verts.Count>95000)Flush();
                var local = parent.worldToLocalMatrix*f.transform.localToWorldMatrix;
                var normal = local.inverse.transpose;
                Color tint=r.sharedMaterial.color;
                // Opaque market batches reserve vertex alpha for the finish.
                // No extra draws and no world-space grain on carried props.
                if(f.name=="Lit glass 13")tint.a=30f/255f;
                else if(architecture&&!m.HasVertexAttribute(VertexAttribute.Color))
                    tint.a=MarketWorld.SurfaceCode(r.sharedMaterial.name);
                bool across=timberUV&&(f.name=="Chengal boards"||f.name=="Sea steps");
                bool plank=timberUV&&(across||f.name=="Plank"||f.name=="Deck plank");
                Vector3 dim=f.transform.localScale;
                if(plank)tint.a=(across?12f:Mathf.Abs(local.m00)<.01f?10f:9f)/255f;
                if(plankUV!=null&&f.name=="Piling")tint.a=11f/255f;
                var p=m.vertices; var n=m.normals; var c=m.colors32; int start=verts.Count;
                for(int i=0;i<p.Length;i++)
                {
                    verts.Add(local.MultiplyPoint3x4(p[i]));
                    if(timberUV){
                        Vector4 board=new Vector4(p[i].x*dim.x,p[i].z*dim.z,dim.x*.5f,dim.z*.5f);
                        if(across)board=new Vector4(-board.y,board.x,board.w,board.z);
                        plankUV.Add(plank?board:Vector4.zero);
                    }
                    norms.Add(n.Length==p.Length?normal.MultiplyVector(n[i]).normalized:Vector3.up);
                    cols.Add(c.Length==p.Length?(Color32)((Color)c[i]*tint):(Color32)tint);
                }
                var ix=m.triangles; bool flip=local.determinant<0;
                for(int i=0;i<ix.Length;i+=3)
                {
                    tris.Add(start+ix[i]); tris.Add(start+ix[i+(flip?2:1)]); tris.Add(start+ix[i+(flip?1:2)]);
                }
                r.enabled=false;
            }
            Flush();
        }

        public static void Layer(Transform t,int layer)
        {
            t.gameObject.layer=layer;
            foreach(Transform child in t) Layer(child,layer);
        }
    }
}
