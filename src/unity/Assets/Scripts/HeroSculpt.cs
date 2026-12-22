using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    // Bake a rigid part once. All its enamel, seams, trim and skin share one
    // renderer. Animated joints stay separate. No primitive colliders or
    // hidden source objects are created.
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal sealed class HeroSculpt
    {
        static readonly Dictionary<string, Mesh> library = new Dictionary<string, Mesh>();
        static Material trim;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NewSession()
        {
            library.Clear();
            trim = null;
        }

        // Only these costume pieces use the extra shading channel. The other
        // callers (weapons, projectiles and pickups) keep their original paint.
        enum Accessory { None, Cap, Headband, Headset, Pendant, Pouch, Sling, Shoe, Wrist }
        enum Surface { Textile, Leather, Rubber, Enamel, Alloy, Lens, Accent }
        enum Form { Loft, Rod, Orb, Box, Badge }
        Accessory accessory;
        Surface finish;
        List<Vector4> detail;

        static Accessory Identify(string key)
        {
            switch (key)
            {
                case "Mango | Circuit": return Accessory.Cap;
                case "Mango | Medal": return Accessory.Pendant;
                case "Kaya | Hibiscus": return Accessory.Headband;
                case "Kaya | Ribbon": return Accessory.Sling;
                case "Rio | Solar club": return Accessory.Cap;
                case "Suri | Citrus track": return Accessory.Headband;
                case "Kai | Bassline": return Accessory.Headset;
                case "Rio | Solar pendant": return Accessory.Pendant;
                case "Suri | Track pouch": return Accessory.Pouch;
                case "Kai | Console sling": return Accessory.Sling;
            }
            if (key.StartsWith("Market kicks ",StringComparison.Ordinal)) return Accessory.Shoe;
            if (key.StartsWith("Woven band ",StringComparison.Ordinal)) return Accessory.Wrist;
            return Accessory.None;
        }

        // Classify an entire authored shape, never individual vertices. Shared
        // swatches such as the gold headband and gold hoops have different finishes.
        Surface Coating(Form form,int color,float y=0)
        {
            switch (accessory)
            {
                case Accessory.Cap:
                    if (form==Form.Loft) return Surface.Textile;
                    if (color==0x354D88 || color==0x112458 || color==0x1D65A3 || color==0x84DDF0)
                        return Surface.Lens;
                    if (color==0xFFB521) return Surface.Alloy;
                    return Surface.Enamel;
                case Accessory.Headband:
                    if (form==Form.Loft && y>1.67f) return Surface.Textile;
                    return form==Form.Badge || form==Form.Rod ? Surface.Enamel : Surface.Alloy;
                case Accessory.Headset:
                    if (color==0xC7E6F9 || color==0x703ED1) return Surface.Alloy;
                    if (color==0xA7FF18 || color==0xE0FF70) return Surface.Accent;
                    if (color==0x171126 || form==Form.Loft) return Surface.Leather;
                    return Surface.Enamel;
                case Accessory.Pendant:
                    return form==Form.Badge || color==0xAC1928 ? Surface.Enamel : Surface.Alloy;
                case Accessory.Pouch:
                    if (color==0xFFC028) return Surface.Alloy;
                    if (form==Form.Badge || color==0xFF5128) return Surface.Enamel;
                    return Surface.Leather;
                case Accessory.Sling:
                    if (form==Form.Loft) return Surface.Textile;
                    if (color==0xB6FA25 || color==0xC3AEFF) return Surface.Accent;
                    return color==0x19152F ? Surface.Leather : Surface.Enamel;
                case Accessory.Shoe:
                    if (form==Form.Badge) return y<.05f ? Surface.Rubber : Surface.Enamel;
                    if (form==Form.Box && y<.035f) return Surface.Rubber;
                    if (form==Form.Rod && y>.065f) return Surface.Textile;
                    return Surface.Leather;
                case Accessory.Wrist:
                    if (form==Form.Loft) return Surface.Textile;
                    return form==Form.Badge ? Surface.Alloy : Surface.Enamel;
                default: return Surface.Textile;
            }
        }

        readonly List<Vector3> points = new List<Vector3>();
        readonly List<Vector3> normals = new List<Vector3>();
        readonly List<Color32> paint = new List<Color32>();
        readonly List<int> triangles = new List<int>();
        const float Tau = Mathf.PI * 2f;

        public static Transform Part(Transform parent, string key, Action<HeroSculpt> draw, bool overlay = false)
        {
            var style = Identify(key);
            if (!library.TryGetValue(key, out var mesh) || !mesh)
            {
                var b = new HeroSculpt { accessory=style };
                if (style!=Accessory.None) b.detail=new List<Vector4>();
                draw(b);
                mesh = new Mesh { name = "Hero " + key };
                if (b.points.Count >= 65535) mesh.indexFormat = IndexFormat.UInt32;
                mesh.SetVertices(b.points);
                mesh.SetNormals(b.normals);
                mesh.SetColors(b.paint);
                if (b.detail!=null) mesh.SetUVs(0,b.detail);
                mesh.SetTriangles(b.triangles, 0);
                mesh.RecalculateBounds();
                library[key] = mesh;
            }

            var node = Art.Group(parent, key);
            node.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = node.gameObject.AddComponent<MeshRenderer>();
            if (style==Accessory.None) renderer.sharedMaterial = Art.VertexPaint;
            else
            {
                if (!trim) trim=new Material(Resources.Load<Shader>("HeroTrim")) { name="Cast accessories" };
                renderer.sharedMaterial=trim;
            }
            if (overlay)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
            return node;
        }

        int Vertex(int rgb, Vector3 p, Vector3 n)
        {
            int id = points.Count;
            points.Add(p);
            normals.Add(n);
            paint.Add(new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255));
            // Preserve local metres even if Unity batches rigid parts in world space.
            detail?.Add(new Vector4(p.x,p.y,p.z,(float)finish));
            return id;
        }

        void Tri(int a, int b, int c)
        {
            triangles.Add(a);
            triangles.Add(b);
            triangles.Add(c);
        }

        void Quad(int a, int b, int c, int d)
        {
            Tri(a, b, c);
            Tri(a, c, d);
        }

        // Section widths and heights are radii. The across vector is projected
        // onto each ring, preventing the padded glove from twisting at a bend.
        public readonly struct Ring
        {
            public readonly Vector3 p;
            public readonly float w, h;
            public Ring(Vector3 p, float w, float h)
            {
                this.p = p;
                this.w = w;
                this.h = h;
            }
        }

        public void Loft(int c, Vector3 across, int sides, params Ring[] rings)
        {
            if (detail!=null && rings.Length>0) finish=Coating(Form.Loft,c,rings[0].p.y);
            int start = points.Count;
            for (int i = 0; i < rings.Length; i++)
            {
                Ring r = rings[i];
                var a = rings[Math.Max(0, i - 1)];
                var b = rings[Math.Min(rings.Length - 1, i + 1)];
                Vector3 tangent = (b.p - a.p).normalized;
                Vector3 y = Vector3.Cross(tangent, across).normalized;
                if (y.sqrMagnitude < 0.5f) y = Perpendicular(tangent);
                Vector3 x = Vector3.Cross(y, tangent);
                float length = Mathf.Max(0.00001f, (b.p - a.p).magnitude);
                for (int j = 0; j < sides; j++)
                {
                    float u = Mathf.Cos(j * Tau / sides), v = Mathf.Sin(j * Tau / sides);
                    var p = r.p + x * (u * r.w) + y * (v * r.h);
                    float slope = ((b.w - a.w) * u * u + (b.h - a.h) * v * v) / length;
                    Vector3 normal = (x * (u * r.h) + y * (v * r.w)).normalized - tangent * slope;
                    if (r.w < 0.00001f && r.h < 0.00001f) normal = i == 0 ? -tangent : tangent;
                    Vertex(c, p, normal.normalized);
                    if (i == 0) continue;
                    int first = start + (i - 1) * sides;
                    int k = first + j, l = first + (j + 1) % sides;
                    if (a.w > 0f) Tri(k, l, k + sides);
                    if (r.w > 0f) Tri(l, l + sides, k + sides);
                }
            }
        }

        static Vector3 Perpendicular(Vector3 n)
        {
            return Vector3.Cross(n, Mathf.Abs(n.y) > 0.89f ? Vector3.right : Vector3.up).normalized;
        }

        public void Rod(int c, Vector3 a, Vector3 b, float r, float tip = -1f, int sides = 16)
        {
            if (detail!=null) finish=Coating(Form.Rod,c,a.y);
            if (tip < 0) tip = r;
            Vector3 delta = b - a;
            float distance = delta.magnitude;
            if (distance < 0.00001f) return;
            Vector3 axis = delta / distance;
            Vector3 x = Perpendicular(axis), y = Vector3.Cross(axis, x);
            int low = Vertex(c, a, -axis), high = Vertex(c, b, axis);
            int start = points.Count;
            for (int j = 0; j < sides; j++)
            {
                float t = j * Tau / sides;
                var radial = x * Mathf.Cos(t) + y * Mathf.Sin(t);
                var n = (radial + axis * ((r - tip) / distance)).normalized;
                Vector3 p = a + radial * r, q = b + radial * tip;
                Vertex(c, p, n);
                Vertex(c, q, n);
                Vertex(c, p, -axis);
                Vertex(c, q, axis);
                int u = start + j * 4, v = start + ((j + 1) % sides) * 4;
                Quad(u, v, v + 1, u + 1);
                Tri(low, v + 2, u + 2);
                Tri(high, u + 3, v + 3);
            }
        }

        public void Orb(int c, Vector3 p, Vector3 r, Vector3 euler = default, int n = 14)
        {
            if (detail!=null) finish=Coating(Form.Orb,c);
            Quaternion q = Quaternion.Euler(euler);
            int start = points.Count, rows = Math.Max(5, n / 2);
            for (int i = 0; i <= rows; i++)
            {
                float lat = (i / (float)rows - 0.5f) * Mathf.PI;
                for (int j = 0; j < n; j++)
                {
                    float a = j * Tau / n;
                    Vector3 u = new Vector3(Mathf.Cos(a) * Mathf.Cos(lat), Mathf.Sin(lat), -Mathf.Sin(a) * Mathf.Cos(lat));
                    var normal = new Vector3(u.x / r.x, u.y / r.y, u.z / r.z).normalized;
                    Vertex(c, p + q * Vector3.Scale(u, r), q * normal);
                    if (i == 0) continue;
                    int first = start + (i - 1) * n, k = first + j, l = first + (j + 1) % n;
                    if (i > 1) Tri(k, l, k + n);
                    if (i < rows) Tri(l, l + n, k + n);
                }
            }
        }

        // Faceted five-sided spike with a brighter point. Winding follows
        // the local tangent frame, including the far side of the fruit.
        public void Spine(int baseColor,int tipColor,Vector3 p,Vector3 axis,float radius,float length)
        {
            Vector3 x=Perpendicular(axis), y=Vector3.Cross(axis,x), top=p+axis*length;
            Vector3 Foot(int i)=>p+radius*(x*Mathf.Cos(i*Tau/5)+y*Mathf.Sin(i*Tau/5));
            for(int i=0;i<5;i++)
            {
                Vector3 a=Foot(i), b=Foot(i+1), n=Vector3.Cross(b-a,top-a).normalized;
                Tri(Vertex(baseColor,a,n),Vertex(baseColor,b,n),Vertex(tipColor,top,n));
            }
        }

        // Rounded cuboid with analytic edge normals. Face interiors use a
        // single quad even when the corner fillets have several segments.
        static float Grid(int i, int divisions, float half, float round)
        {
            if (divisions == 0) return i == 0 ? -half : half;
            if (i <= divisions) return -half + round * i / divisions;
            return half - round * (2 * divisions + 1 - i) / divisions;
        }

        public void Box(int c, Vector3 p, Vector3 size, float radius = 0f, Vector3 euler = default, int bevel = 1)
        {
            if (detail!=null) finish=Coating(Form.Box,c,p.y);
            var half = size * 0.5f;
            float r = Mathf.Min(radius, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.997f);
            var inner = half - Vector3.one * r;
            Quaternion q = Quaternion.Euler(euler);
            int d = r > 0 ? bevel : 0, edge = d * 2 + 2;
            for (int face = 0; face < 6; face++)
            {
                int w = face / 2, u = (w + 1) % 3, v = (w + 2) % 3;
                float sign = face % 2 == 0 ? 1f : -1f;
                int start = points.Count;
                for (int j = 0; j < edge; j++)
                for (int i = 0; i < edge; i++)
                {
                    Vector3 raw = Vector3.zero, normal = Vector3.zero;
                    raw[w] = half[w] * sign;
                    raw[u] = Grid(i, d, half[u], r);
                    raw[v] = Grid(j, d, half[v], r) * sign;
                    normal[w] = sign;
                    if (d > 0)
                    {
                        var inset = Vector3.Min(inner, Vector3.Max(-inner, raw));
                        normal = (raw - inset).normalized;
                        raw = inset + normal * r;
                    }
                    Vertex(c, p + q * raw, q * normal);
                    if (i == 0 || j == 0) continue;
                    int k = start + (j - 1) * edge + i - 1;
                    Quad(k, k + 1, k + 1 + edge, k + edge);
                }
            }
        }

        // Relief badge on the local XY plane, front normal +Z. The first
        // point is a center chosen inside all triangles of the face.
        public void Badge(int c, Vector3 p, Quaternion q, float height, float depth, Vector2 center, params Vector2[] outline)
        {
            if (detail!=null) finish=Coating(Form.Badge,c,p.y);
            Vector3 normal = q * Vector3.forward;
            Vector3 lift = normal * depth;
            Vector3 At(Vector2 xy) => p + q * new Vector3(xy.x * height, xy.y * height, 0f);
            int hub = Vertex(c, At(center) + lift, normal);
            for (int i = 0; i < outline.Length; i++)
            {
                var a = At(outline[i]);
                var b = At(outline[(i + 1) % outline.Length]);
                if (Vector3.Dot(Vector3.Cross(a + lift - points[hub], b + lift - points[hub]), normal) < 0f)
                {
                    Vector3 tmp = a; a = b; b = tmp;
                }
                Tri(hub, Vertex(c, a + lift, normal), Vertex(c, b + lift, normal));
                if (depth <= 0f) continue;
                Vector3 side = Vector3.Cross(b - a, normal).normalized;
                Quad(Vertex(c, a, side), Vertex(c, b, side), Vertex(c, b + lift, side), Vertex(c, a + lift, side));
            }
        }
    }
}
