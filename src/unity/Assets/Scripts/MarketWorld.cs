using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    /// <summary>Festival district with four walk-through shops and a continuous KL skyline.</summary>
    public static partial class MarketWorld
    {
        const float Deck = 3.6f, Foot = 3f, Top = 9.4f, HalfStair = 1.65f;
        const float Sill = 4.36f, WindowHead = 6.48f, Roof = 7.08f;
        const string Ink = "153843", Jade = "087C73", Sea = "16AAA0", Deep = "094454",
            Mint = "89DBBA", Butter = "FFBB4E", Gold = "FFC439", Orange = "F4822F",
            Ivory = "FFF1CC", Chalk = "FFF8E3", Coral = "EA4335", Red = "B52237",
            Plum = "642738", Clay = "C75432", Blush = "F48F68", Teak = "B45C36",
            Cedar = "773A31", Cocoa = "472835", Honey = "E89953", Sand = "FBD293",
            Ocean = "245D7B", Glass = "4896B2", Ice = "86D9DE", Cloud = "DDF8F7",
            Pine = "187459", Leaf = "43A249", Lime = "93CD49", Asphalt = "736877",
            Tile = "ECAB7F", Grout = "D38C6D", Shadow = "B86651";

        static readonly int[] Sides = { -1, 1 };
        internal static float SurfaceCode(string color)
        {
            switch(color){
                case "522C30": case "702636": case "69312A": case "71392E":
                case Cedar:case Teak:case Honey:case "DD9056":case "EDA767":
                case "D7854C":case "EC9C59":case "D88B52":return .25f;
                case "E3B38F": case "CC9179": case "F6CE9E":return .34f;
                case "DC8360": case "DE906A": case "BC6953":return .42f;
                case Tile:case "E8A779":case "E7A479":case "EFB28B":case "EBA97E":return .50f;
                case Chalk:case Ivory:case Sand:case Asphalt:case "FFF5D8":case "F7DCAC":case "FFF0C9":return .75f;
                case "204D37":case "326641":case "418051":case "5E964D":case "79A34D":case "8BB452":
                case "229367":case "619653":case "98BC50":case "91BD45":case Leaf:case Pine:case Lime:return .92f;
                default:return .84f;
            }
        }

        public static Transform[] Build(Transform parent)
        {
            var plaza = new District(parent);
            plaza.Build();
            return plaza.stands;
        }

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // Small trim, vector graphics, tilework and leaves are written straight
        // to flat-shaded meshes. Their grouping is independent of collision.
        sealed class Surface
        {
            internal readonly List<Vector3> vertices = new List<Vector3>();
            internal readonly List<int> indices = new List<int>();

            internal void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                int i = vertices.Count;
                if (Vector3.Dot(Vector3.Cross(b - a, c - a), normal) < 0)
                {
                    var tmp = b; b = d; d = tmp;
                }
                vertices.Add(a); vertices.Add(b); vertices.Add(c); vertices.Add(d);
                indices.Add(i); indices.Add(i + 1); indices.Add(i + 2);
                if (a != d)
                {
                    indices.Add(i); indices.Add(i + 2); indices.Add(i + 3);
                }
            }

            internal void Triangle(Vector3 a, Vector3 b, Vector3 c, Vector3 normal)
            {
                int n = vertices.Count;
                if (Vector3.Dot(Vector3.Cross(b-a,c-a),normal)<0)
                {
                    var tmp=b; b=c; c=tmp;
                }
                vertices.Add(a); vertices.Add(b); vertices.Add(c);
                indices.Add(n); indices.Add(n+1); indices.Add(n+2);
            }

            internal void Finish(Transform parent, string color)
            {
                Transform host = Art.Group(parent, "Enamel " + color);
                var geometry = new Mesh { name = "Market details " + color };
                if (vertices.Count > 65534) geometry.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
                geometry.SetVertices(vertices);
                geometry.SetTriangles(indices, 0);
                geometry.RecalculateNormals();
                geometry.RecalculateBounds();
                host.gameObject.AddComponent<MeshFilter>().sharedMesh = geometry;
                host.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Art.Paint(color);
            }
        }

        sealed partial class District
        {
            readonly Transform root;
            internal readonly Transform[] stands=new Transform[2];
            Dictionary<string, Surface> surfaces = new Dictionary<string, Surface>();
            readonly System.Random random = new System.Random(8815);
            Transform layer;
            Font font;
            Material lettering;
            Vector3 pivot;
            Quaternion turn=Quaternion.identity;

            internal District(Transform parent)
            {
                root = Art.Group(parent, "Kuala Lumpur | Jalan Kopi");
            }

            internal void Build()
            {
                layer = Art.Group(root, "Market paving");
                Plaza();
                layer = Art.Group(root, "Kopi 88 | Structure");
                Structure();
                layer = Art.Group(root, "Kopi 88 | Stair gallery");
                Stair();
                layer = Art.Group(root, "Kopi 88 | Street elevation");
                Front();
                layer = Art.Group(root, "Kopi 88 | Counter and store");
                Furnish();
                layer = Art.Group(root, "Hawker stalls");
                Market();
                Festival();
                Boulevard();
                layer = Art.Group(root, "Perimeter");
                Perimeter();
                layer = Art.Group(root, "Skyline");
                Skyline();
                var details = Art.Group(root, "Batched decorative surfaces");
                foreach (var pair in surfaces) pair.Value.Finish(details, pair.Key);
            }

            float R(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

            void Box(string color, float x, float y, float z, float w, float h, float d,
                bool solid = false, float pitch = 0, float yaw = 0, float roll = 0)
            {
                var center=V(x,y,z);
                var size=V(w,h,d);
                var rot=Quaternion.Euler(pitch,yaw,roll);
                Prism(color,center,size,rot);
                if(solid)Solid(color==Teak||color==Honey||color==Cedar||color==Shadow?"Timber":"Wall or cover",center,size,rot);
            }

            void Round(string color, float x, float y, float z, float w, float h, float d)
            {
                Gem(color,x,y,z,w,h,d);
            }

            void Tube(string color, float x, float y, float z, float diameter, float h,
                float pitch = 0, float roll = 0)
            {
                var surface=Bucket(color);
                var axis=turn*Quaternion.Euler(pitch,0,roll);
                var up=axis*Vector3.up;
                var center=pivot+turn*V(x,y,z);
                var low=center-up*(h*.5f);
                var high=center+up*(h*.5f);
                int n=diameter<.32f?8:diameter>2?20:12;
                Vector3 Ring(int i)
                {
                    float a=i*2*Mathf.PI/n;
                    return axis*V(Mathf.Cos(a),0,Mathf.Sin(a))*(diameter*.5f);
                }
                Vector3 prev=Ring(0);
                for(int i=1;i<=n;i++)
                {
                    var next=Ring(i);
                    surface.Face(low+prev,high+prev,high+next,low+next,prev+next);
                    surface.Triangle(low,low+prev,low+next,-up);
                    surface.Triangle(high,high+next,high+prev,up);
                    prev=next;
                }
            }

            void Beam(string color, Vector3 a, Vector3 b, float w, float depth)
            {
                Prism(color,(a+b)*.5f,V(w,(b-a).magnitude,depth),
                    Quaternion.FromToRotation(Vector3.up,(b-a).normalized));
            }

            void Solid(string name, Vector3 center, Vector3 dimensions, Quaternion rotation)
            {
                var p = Art.Group(layer, name, center);
                p.localRotation = rotation;
                var body = p.gameObject.AddComponent<BoxCollider>();
                body.size = dimensions;
            }

            void Solid(string name, float x, float y, float z, float w, float h, float d)
            {
                Solid(name, V(x,y,z), V(w,h,d), Quaternion.identity);
            }

            // Generate opaque primitives in root space. Only collision and labels
            // need individual GameObjects, even when a whole shop is rotated.
            void Prism(string color, Vector3 center, Vector3 size, Quaternion localRotation)
            {
                var s=Bucket(color);
                var pos=pivot+turn*center;
                var rot=turn*localRotation;
                var u=rot*Vector3.right*(size.x*.5f);
                var v=rot*Vector3.up*(size.y*.5f);
                var w=rot*Vector3.forward*(size.z*.5f);
                var a=pos-u-v-w; var b=pos-u+v-w; var c=pos+u+v-w; var d=pos+u-v-w;
                var e=pos-u-v+w; var f=pos-u+v+w; var g=pos+u+v+w; var h=pos+u-v+w;
                s.Face(a,b,c,d,-w); s.Face(e,f,g,h,w);
                s.Face(a,b,f,e,-u); s.Face(d,c,g,h,u);
                s.Face(b,c,g,f,v); s.Face(a,d,h,e,-v);
            }

            Surface Bucket(string color)
            {
                if (!surfaces.TryGetValue(color,out var s))
                {
                    s = new Surface();
                    surfaces.Add(color,s);
                }
                return s;
            }

            void Face(string color, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal)
            {
                Bucket(color).Face(pivot+turn*a,pivot+turn*b,pivot+turn*c,pivot+turn*d,turn*normal);
            }

            void TileRect(string color, float x, float y, float z, float w, float d, float angle = 0)
            {
                var pos = V(x,y,z);
                var rot = Quaternion.Euler(0,angle,0);
                var u = rot * Vector3.right * w * .5f;
                var v = rot * Vector3.forward * d * .5f;
                Face(color,pos-u-v,pos-u+v,pos+u+v,pos+u-v,Vector3.up);
            }

            void Panel(string color,float x,float y,float z,float w,float h, float angle = 0)
            {
                var pos = V(x,y,z);
                var rot = Quaternion.Euler(0,0,angle);
                var u = rot * Vector3.right * w * .5f;
                var v = rot * Vector3.up * h * .5f;
                Face(color,pos-u-v,pos-u+v,pos+u+v,pos+u-v,Vector3.back);
            }

            // The main sign is vector art. Smaller signs use the bundled Barlow font.
            void Label(string text, float x, float y, float z, float width, float height,
                string color, float yaw = 0)
            {
                if (font == null)
                {
                    font=Resources.Load<Font>("Score");
                    var shader=Resources.Load<Shader>("StreetText");
                    if (font==null || shader==null) return;
                    font.RequestCharactersInTexture("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -.",88,FontStyle.Normal);
                    lettering=new Material(shader){mainTexture=font.material.mainTexture};
                }
                if(lettering==null) return;
                var holder = Art.Group(layer,text,V(x,y,z));
                var label = holder.gameObject.AddComponent<TextMesh>();
                label.font = font;
                label.fontStyle = FontStyle.Normal;
                label.fontSize = 88;
                label.characterSize = .1f;
                label.anchor = TextAnchor.MiddleCenter;
                label.alignment = TextAlignment.Center;
                label.richText = false;
                ColorUtility.TryParseHtmlString("#" + color,out var tint);
                label.color = tint;
                label.text = text;
                var renderer = label.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = lettering;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                var size = renderer.localBounds.size;
                float textWidth=size.x>.035f?size.x:text.Length*.397f;
                float textHeight=size.y>.035f?size.y:.638f;
                holder.localScale=V(width/textWidth,height/textHeight,1);
                holder.localRotation = Quaternion.Euler(0,yaw,0);
            }

            void Plaza()
            {
                Box(Grout,0,-.156f,1.5f,72,.3f,63);
                Solid("Level paving",0,-.2f,0,140,.4f,140);
                foreach (var s in Sides)
                {
                    Solid("Street limit",s*70.2f,6,0,.4f,16,140.8f);
                    Solid("Street limit",0,6,s*70.2f,140.8f,16,.4f);
                }

                // Two asphalt lanes, market crossing fans and terracotta paving.
                string[] paving = { Tile,"E8A779","E7A479","EFB28B","EBA97E" };
                for (int j=0;j<50;j++)
                for (int i=0;i<58;i++)
                    TileRect(paving[random.Next(paving.Length)],(i-28.5f)*1.24f,-.002f,
                        (j-24.5f)*1.26f+1.5f,1.222f,1.241f);

                foreach (var s in Sides)
                {
                    Box(Asphalt,17.55f*s,-.08f,1.5f,5.45f,.16f,63);
                    foreach(float edge in new[]{14.84f,20.26f})
                    {
                        for(int j=0;j<42;j++)
                            Box((j%2==0)?Gold:Ink,edge*s,-.013f,-29.25f+j*1.5f,.22f,.07f,1.49f);
                    }
                    for(int j=0;j<14;j++){
                        float z=-28+j*4.49f;
                        if(Mathf.Abs(z+11.5f)>2.06f&&Mathf.Abs(z-6.3f)>2.06f&&Mathf.Abs(z-18.11f)>2.06f)
                            TileRect(Ivory,17.55f*s,.007f,z,.128f,1.88f);
                    }
                    foreach(float z in new[]{-23.48f,-9.31f,4.18f,15.6f,27.76f}){
                        float x=15.21f*s;
                        TileRect("3C393B",x,.004f,z,.47f,.966f);
                        TileRect("776E65",x,.007f,z,.418f,.908f);
                        for(int bar=-4;bar<=4;bar++)
                            TileRect("282A2A",x,.011f,z+bar*.092f,.31f,.048f);
                    }
                    foreach(float z in new[]{-11.5f,6.3f,18.11f})
                        for(int i=0;i<7;i++)
                            TileRect(Ivory,(15.56f+i*.651f)*s,.009f,z,.373f,2.166f);
                    // Tile runners join the four neighbourhoods.
                    foreach(float z in new[]{-14.88f,20.658f})
                    {
                        TileRect(Clay,s*7.334f,.004f,z,14.56f,.293f);
                        TileRect(Sand,s*7.334f,.008f,z,14.567f,.086f);
                    }
                    TileRect(Clay,11.56f*s,.002f,6.327f,.201f,27.88f);
                    TileRect(Sand,11.56f*s,.005f,6.327f,.074f,27.884f);

                    // The brass-inlaid central walk stays level and unobstructed.
                    foreach(float edge in new[]{3.08f,8.43f})
                    {
                        TileRect(Clay,s*edge,.002f,-8.425f,.235f,16.74f);
                        TileRect(Sand,s*edge,.005f,-8.425f,.067f,16.75f);
                        for(int i=0;i<8;i++)
                        {
                            float z=-1.49f-i*2;
                            TileRect(Clay,s*edge,.007f,z,.361f,.361f,45);
                            TileRect(Sand,s*edge,.009f,z,.199f,.199f,45);
                        }
                    }
                }
                TileRect(Shadow,0,.002f,-.273f,16.12f,.56f);
                TileRect(Deep,0,.012f,-.309f,4.64f,.854f);
                foreach(var d in Sides)
                {
                    TileRect(Gold, .236f*d,.015f,-.366f,.592f,.117f, d*30);
                    TileRect(Gold, 1.636f*d,.015f,-.364f,.185f,.185f,45);
                }

                Box(Sand,0,-.024f,6.5f,15.95f,.052f,12.92f);
                for(int j=0;j<13;j++)
                for(int i=0;i<16;i++)
                {
                    float x=i-7.5f, z=j+.5f;
                    TileRect((i+j)%2==0 ? Ivory : "FFE3B5",x,.005f,z,.983f,.983f);
                    if(i>0 && j>0) TileRect(Jade,x-.5f,.009f,z-.5f,.207f,.207f,45);
                }
                foreach(var s in Sides)
                {
                    TileRect(Deep,s*7.38f,.012f,6.5f,.117f,12.33f);
                    TileRect(Deep,0,.012f,6.5f+s*6.11f,14.69f,.117f);
                    Rosette(s*4.39f,.02f,6,1.44f,Jade);
                }
            }

            void Rosette(float x,float y,float z,float r,string color)
            {
                for(int i=0;i<4;i++)
                    TileRect(color,x,y,z,r*1.406f,r*1.406f,22.5f*i);
                for(int i=0;i<8;i++)
                {
                    float a=i*Mathf.PI*.25f;
                    TileRect(Sand,x+Mathf.Cos(a)*r*.671f,y+.003f,z+Mathf.Sin(a)*r*.671f,
                        .17f*r,.17f*r,45);
                }
                TileRect(Gold,x,y+.004f,z,r*.76f,r*.76f,45);
                TileRect(Ink,x,y+.007f,z,r*.687f,r*.687f,45);
                TileRect(Ivory,x,y+.01f,z,r*.29f,r*.29f);
            }

            void Structure()
            {
                // Both end walls have a 4.9 m ground opening. The two side
                // passages and the central entrance share a clear 2.8 m headroom.
                foreach(var d in Sides)
                {
                    float end = d < 0 ? 0 : 13;
                    foreach(var s in Sides)
                    {
                        Box(Butter,s*5.315f,1.8f,end,5.73f,3.6f,.36f,true);
                        Box(Deep,s*5.315f,.396f,end,5.74f,.789f,.402f);
                        Box(Ivory,s*5.315f,.814f,end,5.74f,.092f,.439f);
                        Box(Ivory,s*2.593f,1.42f,end,.286f,2.84f,.587f);
                        Box(Deep,s*2.61f,.365f,end,.338f,.724f,.631f);
                        Box(Gold,s*2.61f,.795f,end,.341f,.133f,.639f);
                        Box(Ivory,s*2.615f,2.65f,end,.385f,.211f,.656f);
                    }
                    Box(Deep,0,3.2f,end,4.9f,.8f,.36f,true);
                    Box(Ivory,0,2.849f,end,4.948f,.101f,.504f);
                    // Side passages are deliberately kept free of shelving.
                    foreach(var bounds in new[]{ new Vector2(.18f,4.2f),new Vector2(8.2f,12.82f) })
                    {
                        float z = (bounds.x+bounds.y)*.5f;
                        float depth = bounds.y-bounds.x;
                        Box(Butter,d*8,1.8f,z,.36f,3.6f,depth,true);
                        Box(Jade,d*8,.43f,z,.431f,.858f,depth);
                        Box(Deep,d*8,.886f,z,.512f,.098f,depth);
                        Box(Ivory,d*8,1.984f,z,.462f,1.716f,depth-.69f);
                        Box(Deep,d*8,1.987f,z,.501f,1.55f,depth-.855f);
                        for(int j=-3;j<=3;j++)
                            Box(Jade,d*8,2+j*.194f,z,.552f,.136f,depth-1.11f);
                        Box(Teak,d*8,1.196f,z,.673f,.123f,depth-.582f);
                    }
                    Box(Jade,d*8,3.2f,6.2f,.36f,.8f,4,true);
                    foreach(float z in new[]{4.057f,8.343f})
                    {
                        Box(Ivory,d*8,1.48f,z,.579f,2.955f,.282f);
                        Box(Deep,d*8,.377f,z,.608f,.748f,.311f);
                        Box(Gold,d*8,2.657f,z,.624f,.113f,.306f);
                    }
                    Box(Teak,d*8,2.86f,6.2f,.596f,.12f,4.55f);
                    Box(Deep,d*8,3.381f,6.5f,.537f,.253f,13.436f);
                    Box(Ivory,d*8,3.606f,6.5f,.711f,.206f,13.474f);
                    Gallery(false,d);
                    Gallery(true,d);
                }

                // Four solid slabs exactly follow the perimeter of the stair void.
                foreach(var s in Sides) Slab(s*(8+HalfStair)/2,6.5f,8-HalfStair,13);
                Slab(0,Foot/2,HalfStair*2,Foot);
                Slab(0,(13+Top)/2,HalfStair*2,13-Top);
                foreach(var s in Sides)
                {
                    Box(Teak,s*1.749f,3.264f,6.5f,.174f,.235f,12.741f);
                    Box(Teak,s*5.55f,3.267f,6.5f,.162f,.218f,12.741f);
                    foreach(float z in new[]{1.81f,5.17f,8.54f,11.373f})
                        Box(Cedar,s*4.82f,3.227f,z,6.184f,.241f,.163f);
                    Runner(s*4.952f,6.5f,3.862f,10.427f,s<0?Clay:Jade);
                }
                Runner(0,1.357f,4.137f,1.761f,Jade);
                Box(Ivory,0,Roof+.093f,6.5f,16.34f,.186f,13.41f,true);
                for(int j=-3;j<=3;j++)
                    Box(Teak,j*2.316f,Roof-.06f,6.5f,.143f,.164f,12.83f);
                foreach(float z in new[]{2.4f,6.5f,10.6f})
                    Box(Cedar,0,Roof-.137f,z,15.964f,.16f,.221f);
                RoofTiles();
            }

            void Slab(float x,float z,float w,float d)
            {
                Box(Honey,x,Deck-.111f,z,w,.222f,d,true);
                // Natural stagger in the parquet follows the actual traversable floor.
                int count=Mathf.CeilToInt(d/.41f);
                string[] boards = { "DD9056","EDA767","D7854C","EC9C59","D88B52" };
                float step=d/count;
                for(int i=0;i<count;i++)
                {
                    float start=0;
                    while(start<w-.008f)
                    {
                        float a=Mathf.Min(w-start, R(1.41f,2.865f));
                        TileRect(boards[random.Next(boards.Length)],x-w*.5f+start+a*.5f,Deck+.006f,
                            z-d*.5f+(i+.5f)*step,Mathf.Max(.001f,a-.013f),step-.013f);
                        start+=a;
                    }
                }
            }

            void Runner(float x,float z,float w,float d,string color)
            {
                TileRect(Deep,x,Deck+.012f,z,w,d);
                TileRect(Sand,x,Deck+.015f,z,w-.141f,d-.141f);
                TileRect(color,x,Deck+.018f,z,w-.207f,d-.207f);
                foreach(var s in Sides)
                {
                    TileRect(Gold,x+s*(w/2-.261f),Deck+.021f,z,.052f,d-.47f);
                    TileRect(Gold,x,Deck+.021f,z+s*(d/2-.261f),w-.47f,.052f);
                }
                int n=d>4 ? 5:1;
                for(int i=0;i<n;i++)
                {
                    float row=z+(i-(n-1)*.5f)*1.784f;
                    float size=d>4 ? .94f:.59f;
                    TileRect(Sand,x,Deck+.026f,row,size,size,45);
                    TileRect(Deep,x,Deck+.029f,row,size*.772f,size*.772f,45);
                    TileRect(Gold,x,Deck+.032f,row,size*.419f,size*.419f,45);
                    foreach(var s in Sides)
                        TileRect(Sand,x+s*1.157f,Deck+.034f,row,.246f,.246f,45);
                }
            }

            void Gallery(bool side, int d)
            {
                float start=side ? .18f:-8.18f, finish=side?12.82f:8.18f;
                float mid=(start+finish)/2, width=finish-start;
                var centers=side ? new[]{2.4f,6.5f,10.6f} : new[]{-5f,0f,5f};
                float span=side?2.8f:3.26f;

                // Positive offset points outside the window, regardless of side.
                void Part(string color,float u,float y,float outward,float w,float h,float depth,bool solid=false)
                {
                    if(side) Box(color,d*(8+outward),y,u,depth,h,w,solid);
                    else Box(color,u,y,6.5f+d*(6.5f+outward),w,h,depth,solid);
                }

                Part(Butter,mid,(Sill+Deck)/2,0,width,Sill-Deck,.36f,true);
                Part(Butter,mid,(WindowHead+Roof)/2,0,width,Roof-WindowHead,.36f,true);
                Part(Deep,mid,Deck+.287f,-.186f,width,.541f,.096f);
                Part(Jade,mid,Deck+.306f,-.247f,width,.271f,.052f);
                Part(Teak,mid,Sill-.074f,-.211f,width,.148f,.286f);
                Part(Ivory,mid,Sill-.072f,.231f,width,.144f,.313f);
                Part(Deep,mid,Roof-.093f,-.193f,width,.181f,.154f);
                Part(Ivory,mid,Roof-.147f,.238f,width,.192f,.252f);
                Part(Jade,mid,Roof-.263f,.281f,width,.06f,.184f);
                float edge=start;
                foreach(float c in centers)
                {
                    float a=c-span/2;
                    Part(Butter,(edge+a)/2,(Sill+WindowHead)/2,0,a-edge,WindowHead-Sill,.36f,true);
                    edge=c+span/2;
                    foreach(var s in Sides)
                    {
                        float u=c+s*(span/2+.06f);
                        Part(Cedar,u,5.417f,-.205f,.12f,2.118f,.157f);
                        Part(Ivory,u,5.419f,.183f,.118f,2.123f,.249f);
                        Part(Jade,u+.171f*s,5.401f,-.22f,.192f,2.034f,.145f);
                        Part(Gold,u+.171f*s,5.122f,-.23f,.213f,.127f,.188f);
                        float shutter=u+s*(side ? .236f:.357f);
                        float sw=side ? .298f:.528f;
                        Part(Deep,shutter,5.401f,.236f,sw,2.028f,.175f);
                        Part(Jade,shutter,5.401f,.337f,sw-.079f,1.932f,.064f);
                        for(int i=0;i<6;i++)
                            Part(Ink,shutter,4.682f+i*.287f,.382f,sw-.145f,.082f,.057f);
                    }
                    Part(Cedar,c,6.54f,-.195f,span+.282f,.12f,.247f);
                    Part(Gold,c,6.552f,-.332f,span+.32f,.032f,.04f);
                    Part(Ivory,c,6.546f,.239f,span+.437f,.142f,.277f);
                    if(!side)
                    {
                        Arch(c,6.5f+d*6.5f,d,span);
                        if(c!=0)
                        {
                            // Projecting balcony and short rails stay below the firing sill.
                            Part(Ivory,c,3.781f,.473f,span+.347f,.206f,.918f);
                            Part(Deep,c,4.225f,.889f,span+.181f,.076f,.082f);
                            for(int i=-5;i<=5;i++)
                                Part(Ink,c+.321f*i,4.033f,.892f,.066f,.369f,.064f);
                            Blossoms(c,4.017f,6.5f+d*7.312f,2.039f,.228f);
                        }
                    }
                }
                Part(Butter,(edge+finish)/2,(Sill+WindowHead)/2,0,finish-edge,WindowHead-Sill,.36f,true);
            }

            void Arch(float x,float z,int facing,float span)
            {
                var outward=Vector3.forward*facing;
                Vector3 Point(float t,float outZ,float height) =>
                    V(x+t*span*.5f,WindowHead-.266f*t*t+height,z+facing*outZ);
                for(int i=0;i<12;i++)
                {
                    float a=i/6f-1, b=(i+1)/6f-1;
                    var p=Point(a,.321f,0); var q=Point(b,.321f,0);
                    Face(Ivory,p,Point(a,.321f,.149f),Point(b,.321f,.149f),q,outward);
                    Face(Teak,p,q,Point(b,-.218f,0),Point(a,-.218f,0),Vector3.down);
                    Face(Butter,Point(a,.242f,.125f),V(p.x,6.698f,p.z-.079f*facing),
                        V(q.x,6.698f,q.z-.079f*facing),Point(b,.242f,.125f),outward);
                    Face(Cedar,Point(a,-.218f,0),Point(a,-.218f,.19f),
                        Point(b,-.218f,.19f),Point(b,-.218f,0),-outward);
                }
                Box(Gold,x,6.591f,z+.347f*facing,.157f,.157f,.146f,false,0,0,45);
            }

            void RoofTiles()
            {
                foreach(var d in Sides)
                {
                    float outer=6.5f+d*7.291f;
                    Box(Deep,0,7.109f,outer,16.907f,.247f,.445f);
                    Box(Ivory,0,7.18f,outer+.116f*d,16.951f,.107f,.446f);
                    Box(Red,0,7.712f,6.5f+d*3.748f,16.832f,.157f,7.6f,false,7.39f*d);
                    for(int i=-22;i<=22;i++)
                        Box(i%2==0?Clay:"DB6540",i*.373f,7.823f,6.5f+d*3.749f,
                            .12f,.133f,7.611f,false,7.39f*d);
                    for(int i=1;i<=6;i++)
                        Box(Cedar,0,8.333f-i*.141f,6.5f+d*i*1.078f,16.7f,.057f,.065f);
                    Box(Ivory,d*8.194f,7.542f,6.5f,.381f,.584f,14.471f);
                    Box(Ivory,d*8.194f,7.983f,6.5f,.383f,.497f,9.496f);
                    Box(Ivory,d*8.194f,8.287f,6.5f,.386f,.236f,4.195f);
                }
                Box(Clay,0,8.299f,6.5f,16.94f,.258f,.384f);
            }

            void Stair()
            {
                const int count=18;
                float run=Top-Foot, step=run/count, rise=Deck/count;
                float pitch=-Mathf.Atan2(Deck,run)*Mathf.Rad2Deg;
                var slope=Quaternion.Euler(pitch,0,0);
                const float thickness=.22f;
                // Offset by the sloped normal so the TOP of the invisible ramp
                // exactly hits y=0 and y=3.6 at the landings, even at the seam.
                Solid("Continuous stair ramp",
                    V(0,Deck/2,(Foot+Top)/2)-slope*Vector3.up*(thickness/2),
                    V(HalfStair*2,thickness,Mathf.Sqrt(run*run+Deck*Deck)),slope);
                Solid("Stair back",0,Deck/2,Top-.016f,HalfStair*2,Deck,.032f);
                for(int i=0;i<count;i++)
                {
                    float z=Foot+step*(i+.5f);
                    float y=rise*(i+.5f);
                    Box(Cedar,0,y*.5f,z,3.266f,y,step);
                    Box(Honey,0,y-.023f,z,3.289f,.051f,step+.025f);
                    Box(Jade,0,y,z,1.997f,.026f,step+.032f);
                    Box(Deep,0,y-.097f,z-step*.5f,1.994f,.19f,.035f);
                    Box(Gold,0,y+.012f,z-step*.466f,2.071f,.033f,.033f);
                    foreach(var d in Sides)
                    {
                        TileRect(Gold,d*.851f,y+.017f,z,.087f,step);
                        // Keep the flanks solid beneath the run, leaving no
                        // invisible blocking wall in the open stairwell above.
                        Solid("Stair skirt",d*HalfStair,y*.5f,z,.138f,y,step);
                    }
                }
                foreach(var d in Sides)
                {
                    float x=HalfStair*d;
                    for(int i=0;i<=12;i++)
                    {
                        float t=i/12f;
                        float h=t*Deck;
                        bool end=i==0 || i==12;
                        float w=end ? .199f:.069f;
                        Box(end?Deep:Cedar,x,h+.472f,Foot+t*run,w,1.048f,w);
                        if(end)
                        {
                            Box(Gold,x,h+1.016f,Foot+t*run,.226f,.083f,.226f);
                            Round(Honey,x,h+1.148f,Foot+t*run,.258f,.227f,.258f);
                        }
                        float levelX=d*(HalfStair+.077f);
                        Box(Cedar,levelX,Deck+.493f,Foot+t*run,.073f,.924f,.073f);
                    }
                    float len=Mathf.Sqrt(run*run+Deck*Deck);
                    Box(Deep,x,Deck*.5f+.948f,(Foot+Top)/2,.147f,.136f,len,true,pitch);
                    Box(Gold,x,Deck*.5f+1.032f,(Foot+Top)/2,.153f,.051f,len,false,pitch);
                    Box(Deep,x,Deck*.5f+.12f,(Foot+Top)/2,.161f,.177f,len,false,pitch);
                    Solid("Stair balusters",V(x,Deck/2+.515f,(Foot+Top)/2),
                        V(.123f,.879f,len-.31f),slope);
                    float u=d*(HalfStair+.077f);
                    Box(Deep,u,Deck+.947f,(Foot+Top)/2,.15f,.135f,run);
                    Box(Gold,u,Deck+1.022f,(Foot+Top)/2,.16f,.027f,run);
                    Box(Cedar,u,Deck+.084f,(Foot+Top)/2,.174f,.165f,run);
                    Solid("Gallery side rail",u,Deck+.505f,(Foot+Top)/2,.157f,1.01f,run);
                    Box(Deep,u,Deck+.523f,Foot,.196f,1.09f,.196f);
                    Round(Gold,u,Deck+1.131f,Foot,.246f,.22f,.246f);
                }
                // The upper guard is entirely above the ground approach.
                Solid("Gallery end rail",0,Deck+.481f,Foot,3.431f,.962f,.139f);
                Box(Deep,0,Deck+.941f,Foot,3.498f,.143f,.129f);
                Box(Gold,0,Deck+1.021f,Foot,3.513f,.036f,.142f);
                for(int i=-4;i<=4;i++) Box(Cedar,i*.367f,Deck+.45f,Foot,.073f,.878f,.069f);
                Direction(2.919f,Foot-.224f,-1,"2F");
                Direction(Deck+.557f,Foot+.126f,1,"1F");
                Box(Teak,0,1.711f,Top+.023f,3.29f,3.421f,.085f);
                foreach(int j in new[]{-1,0,1})
                {
                    Box(Gold,j*1.008f,1.703f,Top+.076f,.917f,2.991f,.053f);
                    Box(Jade,j*1.008f,1.703f,Top+.103f,.855f,2.93f,.026f);
                    Box(Deep,j*1.008f,1.703f,Top+.134f,.331f,.331f,.046f,false,0,0,45);
                }
            }

            void Direction(float y,float z,int d,string word)
            {
                Box(Gold,0,y,z,2.138f,.737f,.083f);
                Box(Deep,0,y,z+.056f*d,2.064f,.661f,.042f);
                Label(word,0,y,z+.086f*d,.667f,.466f,Chalk,d<0 ? 0 : 180);
                foreach(var s in Sides)
                for(int i=0;i<2;i++)
                {
                    float x=s*.679f;
                    float centre=y+d*(i*.182f-.091f);
                    foreach(var k in Sides)
                        Box(Gold,x+.084f*k,centre,z+.092f*d,.236f,.083f,.037f,false,0,0,35*k*d);
                }
            }

            void Front()
            {
                foreach(var d in Sides)
                {
                    float x=5.369f*d;
                    // Enamel columns, transoms and a display of kaya cakes.
                    Box(Deep,x,1.782f,-.246f,4.448f,1.819f,.176f);
                    Box(Honey,x,1.843f,-.356f,4.194f,1.578f,.057f);
                    Box(Sand,x,2.18f,-.393f,4.17f,.746f,.022f);
                    Box(Cedar,x,1.811f,-.42f,4.189f,.069f,.102f);
                    for(int i=-2;i<=2;i++)
                    {
                        float u=x+i*.823f;
                        Panel(Ivory,u,2.167f,-.423f,.073f,.574f,-31);
                        Panel(Ivory,u+.131f,2.11f,-.422f,.036f,.297f,-31);
                        Box(Ivory,u,1.196f,-.466f,.622f,.071f,.187f);
                        Box(i%2==0?Clay:Jade,u,1.348f,-.458f,.486f,.247f,.144f);
                        Box(Chalk,u,1.464f,-.464f,.511f,.086f,.159f);
                        Round(Coral,u,1.567f,-.468f,.119f,.123f,.126f);
                    }
                    for(int i=0;i<=5;i++)
                        Box(Deep,x+(i-2.5f)*.823f,1.793f,-.488f,.062f,1.674f,.093f);
                    Box(Ivory,x,.936f,-.338f,4.638f,.172f,.542f);
                    for(int j=-4;j<=4;j++)
                    {
                        float u=x+.534f*j;
                        string stripe=j%2==0 ? Jade : Ivory;
                        Box(stripe,u,3.056f,-.986f,.537f,.114f,1.812f,false,-22);
                        Box(stripe,u,2.577f,-1.818f,.533f,.303f,.137f);
                        Box(j%2==0?Deep:Gold,u,2.405f,-1.825f,.533f,.094f,.149f);
                    }
                    foreach(float pos in new[]{2.824f,7.824f})
                    {
                        Box(Ivory,pos*d,1.686f,-.287f,.404f,3.281f,.412f);
                        Box(Jade,pos*d,1.67f,-.515f,.182f,2.214f,.062f);
                        Box(Deep,pos*d,.3f,-.285f,.485f,.587f,.493f);
                        Box(Gold,pos*d,2.662f,-.556f,.171f,.171f,.057f,false,0,0,45);
                        Box(Ivory,pos*d,3.012f,-.294f,.529f,.163f,.576f);
                    }
                    Lantern(d*3.227f,2.012f,-1.493f,.381f);
                    Lantern(d*7.571f,2.074f,-1.481f,.298f);
                }
                foreach(var z in new[]{0f,13f})
                {
                    float d=z==0 ? -1:1;
                    foreach(var x in new[]{-7.752f,-2.5f,2.5f,7.752f})
                    {
                        Box(Ivory,x,5.332f,z+.226f*d,.354f,3.146f,.361f);
                        Box(Deep,x,5.441f,z+.419f*d,.093f,1.77f,.042f);
                        Box(Ivory,x,6.731f,z+.268f*d,.485f,.254f,.485f);
                        Box(Gold,x,6.528f,z+.305f*d,.38f,.098f,.419f);
                        Box(Ivory,x,4.211f,z+.262f*d,.487f,.196f,.449f);
                    }
                    Box(Deep,0,3.348f,z+.225f*d,16.45f,.124f,.373f);
                    Box(Ivory,0,3.505f,z+.244f*d,16.644f,.224f,.517f);
                }
                // The primary enamel wordmark uses custom high-contrast vector lettering.
                Solid("Kopi 88 sign",0,3.482f,-.64f,5.902f,1.308f,.53f);
                Box(Cocoa,0,3.482f,-.594f,5.902f,1.308f,.407f);
                Box(Gold,0,3.482f,-.81f,5.774f,1.219f,.05f);
                Box(Ink,0,3.482f,-.848f,5.688f,1.127f,.046f);
                Brand();
                Box(Deep,0,3.451f,13.411f,4.344f,.772f,.237f);
                Label("KOPI 88",0,3.43f,13.546f,3.612f,.521f,Chalk,180);
                foreach(var s in Sides)
                {
                    Box(Gold,8.521f*s,3.494f,6.189f,.255f,.981f,3.786f);
                    Box(Deep,8.661f*s,3.494f,6.189f,.061f,.899f,3.693f);
                    Label("KOPI 88",8.704f*s,3.507f,6.189f,3.213f,.597f,Ivory,-90*s);
                }
            }

            void Brand()
            {
                const float y=3.481f, z=-.883f;
                void Oval(string color,float x,float v,float rx,float ry,float width,float depth=z)
                {
                    for(int i=0;i<24;i++)
                    {
                        float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                        Vector3 P(float theta,float inset) =>
                            V(x+(rx-inset)*Mathf.Cos(theta),v+(ry-inset)*Mathf.Sin(theta),depth);
                        Face(color,P(a,0),P(a,width),P(b,width),P(b,0),Vector3.back);
                    }
                }

                Oval(Gold,-2.185f,y,.443f,.443f,.441f);
                Oval(Ink,-1.952f,y+.004f,.089f,.086f,.043f,z-.006f);
                for(int i=0;i<12;i++)
                {
                    float a=i*Mathf.PI/12,b=(i+1)*Mathf.PI/12;
                    Vector3 P(float t,float r) =>
                        V(-2.206f+Mathf.Cos(t)*r,y+.026f-Mathf.Sin(t)*r*.813f,z-.012f);
                    Face(Ink,P(a,.242f),P(b,.242f),P(b,.001f),P(a,.001f),Vector3.back);
                }
                Panel(Ink,-2.191f,y-.221f,z-.014f,.523f,.051f);
                for(int k=-1;k<=1;k++)
                {
                    Panel(Ink,-2.201f+k*.11f,y+.126f,z-.014f,.037f,.098f,24);
                    Panel(Ink,-2.201f+k*.11f,y+.205f,z-.014f,.037f,.096f,-24);
                }
                // K
                Panel(Chalk,-1.467f,y,z,.194f,.724f);
                Panel(Chalk,-1.226f,y+.112f,z,.198f,.551f,-43);
                Panel(Chalk,-1.151f,y-.133f,z,.212f,.487f,34);
                // O, P, I
                Oval(Chalk,-.487f,y,.361f,.371f,.191f);
                Panel(Chalk,.082f,y,z,.196f,.724f);
                Panel(Chalk,.196f,y+.275f,z,.302f,.174f);
                Panel(Chalk,.189f,y-.064f,z,.308f,.167f);
                Oval(Chalk,.312f,y+.107f,.253f,.255f,.165f);
                Panel(Chalk,.771f,y,z,.198f,.724f);
                foreach(float u in new[]{1.473f,2.175f})
                {
                    Oval(Chalk,u,y+.164f,.273f,.211f,.136f);
                    Oval(Chalk,u,y-.144f,.307f,.23f,.153f);
                }
                for(int i=-1;i<=1;i++) Panel(Gold,2.648f,y+i*.204f,z,.094f,.094f,45);
            }

            // Small faceted foliage, fruit and lanterns cost only 32 quads each.
            void Gem(string color,float x,float y,float z,float w,float h,float d)
            {
                var centre=V(x,y,z);
                Vector3 Point(float theta,float tilt) => centre +
                    V(w*Mathf.Cos(theta)*Mathf.Cos(tilt),h*Mathf.Sin(tilt),
                      d*Mathf.Sin(theta)*Mathf.Cos(tilt))*.5f;
                for(int i=0;i<8;i++)
                for(int j=0;j<4;j++)
                {
                    float a=i*Mathf.PI*.25f,b=(i+1)*Mathf.PI*.25f;
                    float lo=(j-2)*.7849f,hi=(j-1)*.7849f;
                    var p=Point(a,lo); var q=Point(b,hi);
                    Face(color,p,Point(b,lo),q,Point(a,hi),(p+q)*.5f-centre);
                }
            }

            void Blossoms(float x,float y,float z,float w,float r)
            {
                Box(Clay,x,y,z,w,r,.381f);
                Box(Honey,x,y+r*.382f,z,w+.055f,r*.281f,.422f);
                for(int i=-4;i<=4;i++)
                {
                    float u=x+i*w*.102f;
                    Gem(i%2==0 ? Leaf:Pine,u,y+r*.673f,z,w*.152f,r*.992f,.404f);
                    Gem(i%3==0 ? Gold:Coral,u,y+r*1.04f,z-.054f,w*.072f,r*.588f,.174f);
                }
            }

            void Lantern(float x,float y,float z,float r)
            {
                Tube(Cocoa,x,y+r*1.377f,z,.049f,r*1.236f);
                Gem(Coral,x,y,z,r*1.83f,r*2.034f,r*1.83f);
                foreach(var s in Sides)
                {
                    Tube(Red,x,y+s*.507f*r,z,r*1.6f,.048f);
                    Tube(Gold,x,y+s*.856f*r,z,r*1.113f,.083f);
                    Tube(Cedar,x,y+s*.966f*r,z,r*.733f,.067f);
                }
                Tube(Gold,x,y-r*1.415f,z,r*.232f,r*.746f);
            }

            void Pendant(float x,float ceiling,float z)
            {
                Tube(Cocoa,x,ceiling-.206f,z,.036f,.389f);
                Tube(Deep,x,ceiling-.424f,z,.403f,.153f);
                Tube(Jade,x,ceiling-.526f,z,.699f,.128f);
                Tube(Gold,x,ceiling-.604f,z,.742f,.073f);
                Gem(Chalk,x,ceiling-.653f,z,.521f,.213f,.521f);
            }

            void Furnish()
            {
                foreach(var side in Sides)
                {
                    float x=6.65f*side;
                    // All equipment sits on the solid counter. Players can circle
                    // behind the central stair and exit through the rear arcade.
                    Box(Teak,x,.545f,2.22f,1.45f,1.09f,2.7f,true);
                    Box(Deep,x,.462f,2.22f,1.472f,.82f,2.761f);
                    Box(Jade,x,.492f,2.22f,1.486f,.614f,2.776f);
                    Box(Ivory,x,1.095f,2.22f,1.569f,.167f,2.848f,true);
                    for(int i=-2;i<=2;i++)
                    {
                        Box(Gold,x-.757f*side,.537f,2.22f+i*.499f,.044f,.284f,.277f,false,45);
                    }
                    if(side<0)
                    {
                        Box(Cocoa,x,1.296f,2.829f,.873f,.216f,.86f);
                        Box(Ivory,x,1.44f,2.829f,.814f,.095f,.812f);
                        Box(Ink,x,1.717f,3.154f,.796f,.548f,.129f,false,-9);
                        Box(Ice,x,1.727f,3.081f,.677f,.403f,.036f,false,-9);
                        for(int j=0;j<3;j++)
                        for(int k=0;k<2;k++)
                            Box(j==2?Coral:Cocoa,x+(j-1)*.216f,1.504f,2.609f+.167f*k,.188f,.049f,.126f);
                        for(int j=0;j<3;j++)
                        {
                            float t=1.33f+j*.342f;
                            Tube(Chalk,x+.268f,1.413f,t,.272f,.431f);
                            Tube(Teak,x+.268f,1.634f,t,.214f,.02f);
                        }
                    }
                    else
                    {
                        Box(Red,x,1.526f,1.716f,.997f,.682f,1.185f);
                        Box(Coral,x,1.788f,1.716f,1.125f,.251f,1.328f);
                        for(int j=-1;j<=1;j+=2)
                        {
                            Tube(Cedar,x,2.104f,1.715f+j*.304f,.422f,.395f);
                            Tube(Gold,x,2.323f,1.715f+j*.304f,.487f,.065f);
                            Tube(Ink,x-.576f,1.617f,1.715f+j*.304f,.135f,.282f);
                        }
                        // The free end of this counter is stocked by MarketProps.
                    }

                    float u=side*5.218f;
                    Box(Deep,u,2.061f,.242f,4.182f,1.85f,.128f);
                    Box(Gold,u,2.061f,.318f,4.039f,1.714f,.042f);
                    Box(Ink,u,2.061f,.339f,3.976f,1.641f,.048f);
                    Label(side<0 ? "KOPI 88":"WELCOME",u,2.504f,.386f,2.368f,.412f,Gold,180);
                    Label(side<0 ? "COFFEE  -  ICED TEA":"KUALA LUMPUR",u,2.013f,.389f,3.066f,.325f,Ivory,180);
                    Label(side<0 ? "KAYA TOAST":"MALAYSIA",u,1.596f,.389f,1.933f,.236f,Mint,180);
                    // Wall-fitted display shelves: tins, bottles and jars.
                    Box(Deep,u,1.861f,12.746f,4.258f,2.113f,.182f);
                    for(int k=0;k<3;k++)
                    {
                        float y=.904f+.658f*k;
                        Box(Cedar,u,y,12.606f,4.309f,.123f,.427f);
                        Box(Gold,u,y+.022f,12.379f,4.338f,.056f,.041f);
                        for(int i=-4;i<=4;i++)
                        {
                            float v=u+i*.437f;
                            string color=(i+k+6)%3==0?Orange:i%2==0?Sea:Ivory;
                            float h=k==1 ? .352f:.428f;
                            Box(color,v,y+h*.5f+.065f,12.578f,.282f,h,.201f);
                            Box(k==1?color:Gold,v,y+h+.101f,12.578f,k==1 ? .145f:.314f,
                                k==1 ? .154f:.065f,.182f);
                            Panel(k==1?Sand:Deep,v,y+.275f,12.473f,.153f,.117f);
                            Panel(k==1?Red:Gold,v,y+.275f,12.466f,.057f,.057f,45);
                        }
                    }
                    foreach(var k in Sides)
                        Box(Ivory,u+k*2.193f,1.867f,12.597f,.165f,2.195f,.339f);
                    Box(Ivory,u,2.964f,12.574f,4.637f,.143f,.411f);

                    foreach(var z in new[]{2.907f,9.916f})
                    {
                        Pendant(4.418f*side,Deck-.201f,z);
                        Pendant(4.536f*side,Roof,z);
                    }
                    Library(2.501f*side,12.728f,false);
                    Library(2.501f*side,.272f,true);
                    foreach(float z in new[]{.456f,12.544f})
                    {
                        float a=7.26f*side;
                        Box(Cedar,a,4.232f,z,.643f,.125f,.663f);
                        Tube(Clay,a,4.493f,z,.421f,.435f);
                        Tube(Gold,a,4.695f,z,.461f,.097f);
                        for(int k=-2;k<=2;k++)
                            Gem(k%2==0?Leaf:Pine,a+k*.125f,4.898f-.089f*Mathf.Abs(k),z,
                                .276f,.543f-.063f*Mathf.Abs(k),.285f);
                    }
                }
            }

            void Library(float x,float z,bool front)
            {
                float d=front ? 1 : -1;
                Box(Cedar,x,5.435f,z,.872f,2.367f,.173f);
                string[] covers={Sea,Gold,Red,Blush,Chalk,Leaf,Ocean};
                for(int j=0;j<4;j++)
                {
                    float y=4.384f+j*.536f;
                    Box(Cocoa,x,y,z+d*.116f,.944f,.091f,.288f);
                    for(int k=-2;k<=2;k++)
                    {
                        float h=R(.241f,.441f);
                        string color=covers[random.Next(covers.Length)];
                        Box(color,x+k*.158f,y+.046f+h*.5f,z+d*.146f,.139f,h,.169f);
                        Box(Gold,x+k*.158f,y+.126f,z+d*.234f,.118f,.025f,.018f);
                    }
                }
                Box(Honey,x,6.625f,z+.121f*d,1.011f,.111f,.338f);
            }

            void Tray(float x,float y,float z,string color)
            {
                Box(Teak,x,y+.053f,z,.978f,.101f,.795f);
                Box(Cocoa,x,y+.103f,z,.86f,.032f,.726f);
                for(int k=-1;k<=1;k++)
                for(int j=-1;j<=1;j++)
                    Gem(color,x+k*.234f+R(-.032f,.037f),y+R(.208f,.264f),z+j*.196f,
                        .256f,.242f,.263f);
            }

            void Market()
            {
                foreach(var s in Sides)
                {
                    Stall(s*11.6f,-4.5f,s<0?"SAMBAL":"KAYA TOAST",s<0 ? Coral:Orange,s<0?Red:Clay);
                    Stall(s*16,12.1f,s<0?"ICED TEA":"SATAY",s<0?Jade:Red,s<0?Deep:Plum);
                    Planter(s*6,-13.7f);
                    Planter(s*16,2);
                    // Leave the travel lane and the crossing clear. Flush steel tree
                    // grate, exposed soil, and a collar where the garland is tied.
                    float verge=s*13.43f;
                    Palm(verge,-9,5.98f,true);
                    Tube("343735",verge,.008f,-9,1.88f,.031f);
                    Tube("636059",verge,.024f,-9,1.777f,.016f);
                    Tube("4E3929",verge,.034f,-9,1.069f,.014f);
                    for(int k=0;k<26;k++) {
                        float a=360f*k/26;
                        TileRect("2B302E",verge+.706f*Mathf.Sin(a*Mathf.Deg2Rad),.034f,
                            -9+.706f*Mathf.Cos(a*Mathf.Deg2Rad),.055f,.267f,a);
                    }
                    Tube(Cocoa,verge,4.692f,-9,.633f,.175f);
                    Tube(Gold,verge,4.692f,-9,.64f,.053f);
                    Palm(s*11.1f,17.5f,6.54f,true);
                    // A string of lights bridges each stall and the taller palm.
                    Garland(V(s*13.22f,3.894f,-4.5f),V(verge,4.692f,-9));
                    Garland(V(s*14.304f,3.892f,12.1f),V(s*11.1f,5.02f,17.5f));
                    Flag(s*8.037f,5.584f,-.635f,s);
                }
            }

            void Stall(float x,float z,string name,string bright,string dark,bool importedStock=false)
            {
                Box(dark,x,.483f,z,3.693f,.957f,3.066f,true);
                Box(Teak,x,.224f,z,3.793f,.213f,3.139f);
                Box(Ivory,x,.997f,z,3.804f,.166f,3.106f,true);
                foreach(var d in Sides)
                {
                    Box(bright,x,.611f,z+d*1.564f,3.456f,.416f,.051f);
                    foreach(var k in Sides)
                    {
                        Box(Teak,x+1.669f*k,1.876f,z+1.338f*d,.137f,3.741f,.137f,true);
                        Box(Gold,x+1.669f*k,2.216f,z+1.338f*d,.188f,.166f,.188f);
                    }
                    Box(dark,x,2.854f,z+d*1.445f,3.825f,.174f,.223f);
                    Box(Cedar,x+d*1.826f,2.754f,z,.164f,.156f,3.66f);
                    for(int j=-4;j<=4;j++)
                    {
                        float u=x+j*.463f;
                        string stripe=j%2==0?bright:Ivory;
                        Box(stripe,u,3.267f,z+d*.911f,.466f,.119f,2.129f,false,27*d);
                        Box(stripe,u,2.686f,z+d*1.854f,.461f,.291f,.101f);
                        Box(j%2==0?dark:Gold,u,2.52f,z+d*1.858f,.461f,.075f,.118f);
                    }
                    Box(dark,x,3.038f,z+1.935f*d,3.298f,.648f,.116f);
                    Label(name,x,3.064f,z+2.007f*d,2.782f,.399f,Chalk,d<0 ? 0 : 180);
                    Lantern(x+d*1.63f,2.072f,z-1.671f,.251f);
                    if(!importedStock) Tray(x+d*1.102f,1.083f,z-.832f,d<0?Lime:Coral);
                }
                // Solid sloping canopy, with a clear line of sight below it.
                foreach(var d in Sides)
                    Solid("Canvas roof",V(x,3.237f,z+d*.898f),V(4.134f,.134f,2.087f),
                        Quaternion.Euler(27*d,0,0));
                Box(dark,x,3.831f,z,4.294f,.201f,.184f);
                if(importedStock) return;
                Tube(Deep,x,1.379f,z-.577f,.777f,.548f);
                Tube(Ivory,x,1.721f,z-.577f,.862f,.14f);
                Gem(Cocoa,x,1.837f,z-.577f,.173f,.19f,.173f);
                for(int i=-3;i<=3;i++)
                {
                    Tube(i%2==0?Ivory:bright,x+i*.36f,1.257f,z+.687f,.265f,.374f);
                    Tube(Teak,x+i*.36f,1.459f,z+.687f,.217f,.034f);
                }
            }

            void Planter(float x,float z)
            {
                Box(Shadow,x,.526f,z,4.4f,1.052f,1.5f,true);
                Box(Teak,x,.162f,z,4.45f,.205f,1.533f);
                Box(Sand,x,1.012f,z,4.481f,.244f,1.578f);
                Box(Cocoa,x,1.147f,z,4.101f,.062f,1.187f);
                for(int k=-4;k<=4;k++)
                foreach(var d in Sides)
                {
                    float u=x+k*.431f;
                    float v=z+d*.246f;
                    Gem(k%2==0 ? Pine:Leaf,u,1.279f,v,.808f,R(.457f,.696f),.716f);
                    Gem(k%2==0 ? Lime:Leaf,u+.111f,1.413f,v,.474f,.387f,.398f);
                    if(k%2==0) Gem(k%4==0?Coral:Gold,u,1.579f,v,.232f,.218f,.252f);
                }
            }

            void Garland(Vector3 a,Vector3 b)
            {
                Vector3 At(float t)=>Vector3.Lerp(a,b,t)-Vector3.up*(.627f*Mathf.Sin(Mathf.PI*t));
                for(int i=0;i<9;i++)
                {
                    var p=At(i/9f);
                    Beam(Cocoa,p,At((i+1)/9f),.041f,.042f);
                    if(i==0)continue;
                    if(i%3==0) Lantern(p.x,p.y-.277f,p.z,.154f);
                    else Gem(i%2==0?Ivory:Gold,p.x,p.y-.114f,p.z,.162f,.235f,.159f);
                }
            }

            void Palm(float x,float z,float h,bool collision)
            {
                if(collision){
                    var trunk=Art.Group(layer,"Palm trunk",V(x,0,z)).gameObject;
                    var stem=trunk.AddComponent<CapsuleCollider>();
                    stem.center=Vector3.up*(h*.5f);stem.height=h;stem.radius=.309f;
                    var foot=trunk.AddComponent<CapsuleCollider>();
                    foot.center=Vector3.up*.27f;foot.height=.95f;foot.radius=.386f;
                }
                Tube(Teak,x,h*.481f,z,.587f,h*.969f);
                Tube(Cedar,x,.316f,z,.771f,.624f);
                for(int j=0;j<8;j++)
                    Tube(j%2==0?Cedar:Honey,x,.73f+j*(h-.74f)/8,z,.615f,.093f);
                var crown=V(x,h,z);
                for(int j=0;j<12;j++)
                {
                    float a=j*Mathf.PI/6+R(-.08f,.08f);
                    var direction=V(Mathf.Cos(a),0,Mathf.Sin(a));
                    var across=Vector3.Cross(direction,Vector3.up);
                    float length=R(2.161f,3.339f);
                    float dip=j%3==0 ? .436f:R(-1.45f,-.643f);
                    string green=j%3==0?Lime:j%3==1?Leaf:Pine;
                    Vector3 LeafPoint(float t,float edge)
                    {
                        float widen=Mathf.Sin(t*Mathf.PI);
                        return crown+direction*(length*t)+across*(edge*(.513f*widen+.019f))
                               + Vector3.up*(dip*t+widen*(.912f-.174f*Mathf.Abs(edge)));
                    }
                    foreach(var k in Sides)
                    for(int i=0;i<5;i++)
                    {
                        float t=i*.2f, next=(i+1)*.2f;
                        var a0=LeafPoint(t,0); var a1=LeafPoint(next,0);
                        var b0=LeafPoint(t,k); var b1=LeafPoint(next,k);
                        Face(green,a0,a1,b1,b0,Vector3.up);
                        Face(k<0 ? Pine:Leaf,a0,a1,b1,b0,Vector3.down);
                    }
                    if(j%2==0)
                        Gem(j%3==0?Gold:Orange,x+direction.x*.363f,h-.264f,z+direction.z*.363f,.418f,.521f,.408f);
                }
            }

            void Flag(float x,float y,float z,int d)
            {
                // Fourteen stripes, a blue canton, a crescent and a fourteen-point star.
                const string blue="143678", ruby="E42837", sun="FFDA29";
                const float w=2.416f,h=w/2;
                var head=V(x+.149f*d,y+1.179f,z-.481f);
                Beam(Cocoa,V(x-.238f*d,y-.564f,z+.342f),head,.089f,.096f);
                Round(Gold,head.x,head.y+.035f,head.z,.203f,.198f,.203f);
                Vector3 Cloth(float u,float v,float depth=0)
                {
                    float fold=Mathf.Sin(u/w*8.134f);
                    return head+V(u*d,-v-.097f-u*.032f+.092f*fold,.16f*fold+depth);
                }
                for(int j=0;j<14;j++)
                for(int i=0;i<16;i++)
                {
                    float l=w*i/16,r=w*(i+1)/16,t=h*j/14,b=h*(j+1)/14;
                    string color=(i<8 && j<8)?blue:j%2==0?ruby:Chalk;
                    foreach(var s in Sides)
                        Face(color,Cloth(l,t),Cloth(l,b),Cloth(r,b),Cloth(r,t),s*Vector3.forward);
                }
                void RosetteOnCloth(float u,float v,float radius,string color,bool pointed,float offset)
                {
                    foreach(var s in Sides)
                    for(int i=0;i<28;i++)
                    {
                        Vector3 P(int k,float scale)
                        {
                            float a=k*Mathf.PI/14;
                            float r=radius*scale*(pointed && k%2==1 ? .392f:1);
                            return Cloth(u+r*Mathf.Sin(a),v-r*Mathf.Cos(a),offset*s);
                        }
                        Face(color,P(i,.001f),P(i,1),P(i+1,1),P(i+1,.001f),s*Vector3.forward);
                    }
                }
                RosetteOnCloth(.431f,.343f,.267f,sun,false,.016f);
                RosetteOnCloth(.513f,.343f,.233f,blue,false,.033f);
                RosetteOnCloth(.773f,.343f,.221f,sun,true,.053f);
            }

            void Perimeter()
            {
                foreach(var d in Sides)
                {
                    Box(Deep,0,.675f,70.35f*d,141,1.35f,.70f);
                    Box(Deep,70.35f*d,.675f,0,.70f,1.35f,140);
                    for(int i=0;i<70;i++)
                    {
                        string color=i%2==0?Gold:Ink;
                        Box(color,70.35f*d,1.355f,-69+i*2,.71f,.21f,1.999f);
                        Box(color,-69+i*2,1.355f,70.35f*d,1.999f,.21f,.71f);
                    }
                    Row(d,false);
                    Row(d,true);
                }
            }

            void Row(int d,bool side)
            {
                string[] tones={Blush,"68C4B5",Sand,"FEA454","F17757",Mint,"91BDE2"};
                for(int i=-8;i<=8;i++)
                {
                    float c=i*8.373f;
                    float h=R(5.943f,8.135f);
                    string tint=tones[(i+11+(side?1:0)+(d<0?2:0))%tones.Length];
                    void Part(string color,float u,float y,float offset,float width,float height,float depth)
                    {
                        if(side) Box(color,d*(74.8f+offset),y,1.5f+c+u,depth,height,width);
                        else Box(color,c+u,y,d*(74.8f+offset),width,height,depth);
                    }
                    Part(tint,0,h*.5f-.076f,3,8.361f,h+.152f,6);
                    Part(Ivory,0,h-.286f,-.132f,8.368f,.297f,.531f);
                    Part(Ivory,0,3.631f,-.147f,8.369f,.211f,.568f);
                    Part(Plum,0,1.622f,-.023f,6.743f,3.228f,.237f);
                    foreach(float u in new[]{-2.454f,0,2.454f})
                    {
                        Part(Ivory,u,4.856f,-.114f,1.734f,1.826f,.293f);
                        Part(Ocean,u,4.849f,-.309f,1.464f,1.543f,.122f);
                        Part(Glass,u,5.202f,-.378f,1.471f,.704f,.071f);
                        Part(Glass,u,1.604f,-.172f,1.685f,2.114f,.208f);
                    }
                    foreach(var s in Sides) Part(Ivory,s*3.811f,h*.5f,-.118f,.389f,h,.423f);
                    for(int j=-3;j<=3;j++) Part(j%2==0?Deep:tint,j*.965f,2.986f,-.531f,.968f,.379f,1.255f);
                }
            }

            // Radially folded drums produce the alternating silver fins and
            // blue glass of the towers. Each level has an eight-pointed plan.
            void Drum(float x,float z,float bottom,float top,float r1,float r2,
                string color,string alternate,bool star=false)
            {
                float Radius(int i) => star && (i&1)==1 ? .817f:1;
                Vector3 P(int i,float y,float r)
                {
                    float a=i*Mathf.PI*.125f;
                    return V(x+Mathf.Cos(a)*r*Radius(i),y,z+Mathf.Sin(a)*r*Radius(i));
                }
                for(int k=0;k<16;k++)
                {
                    var a=P(k,bottom,r1); var b=P(k+1,bottom,r1);
                    Face(k%2==0?color:alternate,a,b,P(k+1,top,r2),P(k,top,r2),
                        (a+b)*.5f-V(x,bottom,z));
                    Face(color,P(k,top,.002f),P(k,top,r2),P(k+1,top,r2),
                        P(k+1,top,.002f),Vector3.up);
                    Face(alternate,P(k,bottom,.002f),a,b,P(k+1,bottom,.002f),Vector3.down);
                }
            }

            void Skyline()
            {
                const string silver="DDF1F2",steel="A7C7D3", glint="8BCBE2";
                foreach(var s in Sides)
                {
                    float x=5.416f*s;
                    const float z=45;
                    foreach(var section in new[]{
                        V(0,6.26f,4.594f), V(6.26f,22.67f,4.013f), V(22.67f,28.511f,3.61f),
                        V(28.511f,32.13f,3.184f), V(32.13f,34.63f,2.612f), V(34.63f,36.4f,1.923f) })
                    {
                        float r=section.z;
                        Drum(x,z,section.x,section.y,r,r,Ocean,Glass,true);
                        for(float y=section.x+.13f;y<section.y-.14f;y+=.904f)
                            Drum(x,z,y,y+.162f,r+.147f,r+.147f,silver,steel,true);
                        Drum(x,z,section.y-.239f,section.y,r+.149f,r+.149f,silver,Cloud,true);
                        for(int k=0;k<8;k++)
                        {
                            float a=k*Mathf.PI*.25f;
                            Box(glint,x+r*Mathf.Cos(a),.5f*(section.y+section.x),
                                z+r*Mathf.Sin(a),.109f,section.y-section.x,.109f);
                        }
                    }
                    Drum(x,z,36.42f,38.34f,1.59f,.581f,silver,steel);
                    for(int j=0;j<4;j++)
                        Tube(silver,x,38.413f+j*.591f,z,.985f-j*.17f,.111f);
                    Tube(Cloud,x,40.391f,z,.241f,4.637f);
                    Tube(Cloud,x,43.357f,z,.119f,2.143f);
                    Gem(Coral,x,44.441f,z,.216f,.217f,.214f);
                }
                Box(Ocean,0,18.603f,45,10.776f,1.821f,1.806f);
                for(int i=-1;i<=1;i++)
                    Box(Cloud,0,18.603f+i*.827f,45,10.913f,.123f,2.039f);
                foreach(var d in Sides)
                {
                    for(int i=-6;i<=6;i++)
                        Box(steel,i*.689f,18.67f,45+d*.921f,.094f,1.682f,.108f);
                    foreach(var s in Sides)
                        Beam(Cloud,V(s*2.801f,14.693f,45+d*.539f),V(s*.594f,17.82f,45+d*.809f),.243f,.226f);
                }

                // Menara KL and the stepped glass blocks beyond the market.
                const float tx=-40.5f,tz=30.9f;
                Drum(tx,tz,0,20.3f,1.354f,.774f,Ivory,Cloud);
                Drum(tx,tz,20,22.381f,1.036f,3.902f,Cloud,steel);
                Drum(tx,tz,22.32f,24.981f,3.862f,3.384f,Ocean,Glass);
                foreach(float h in new[]{22.364f,23.732f,24.884f}) Tube(Cloud,tx,h,tz,7.837f,.385f);
                Drum(tx,tz,25,26.738f,3.761f,1.477f,silver,steel);
                for(int i=0;i<9;i++) Tube(i%2==0 ? Coral:Cloud,tx,27.176f+i*1.006f,tz,.988f-i*.096f,1.015f);
                Gem(Coral,tx,35.721f,tz,.427f,.447f,.423f);

                string[] colors={"6EA4BC","80AFBF","C6DFE3","F4BBA8","5B889F","BEC8D0"};
                for(int k=0;k<4;k++)
                for(int i=-6;i<=6;i++)
                {
                    float along=i*13.8f+R(-1.341f,1.644f);
                    bool side=k<2;
                    float depth=(k%2==1?1:-1)*R(85.681f,102.51f);
                    if(k==3 && Mathf.Abs(along)<12)continue;
                    float x=side ? depth:along;
                    float z=side ? along:depth;
                    float w=R(5.414f,10.998f),d=R(5.484f,9.692f),h=R(11.017f,29.932f);
                    string color=colors[random.Next(colors.Length)];
                    Box(color,x,h*.5f,z,w,h,d);
                    Box(steel,x,h+.183f,z,w+.274f,.479f,d+.293f);
                    Box(color,x,h+.871f,z,w*.658f,1.486f,d*.638f);
                    if(i%2==0)
                    {
                        for(float y=3;y<h-.492f;y+=2.897f)
                            Box(i%4==0 ? Ocean:Glass,x,y,z,w+.118f,.837f,d+.109f);
                    }
                    else
                    {
                        for(int j=-2;j<=2;j++)
                        {
                            if(side) Box(Glass,x,h*.5f,z+j*d*.185f,w+.095f,h-.393f,.467f);
                            else Box(Glass,x+j*w*.185f,h*.5f,z,.588f,h-.393f,d+.096f);
                        }
                    }
                }
            }
        }
    }
}
