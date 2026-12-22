using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // North bank of the Melaka arena. The canal is at z = 0. Dimensions in metres.
    internal static class MelakaNorth13
    {
        internal static void Build(Transform root) => new Quarter(root).Build();

        sealed class Quarter
        {
            const string Red="C44F3B", Red2="A53E31", Highlight="DF7054", Deep="762F2C", Tile="AF5033",
                White="FFF5D8", Stone="DBB887", Ivory="F7DCAC", Wood="773A31", Bark="522C30", Char="2C2535",
                Teal="123E44", Green="276A54", Jade="3D9173", Blue="2D788B", Mint="91CFBC", Glint="FFE492",
                Gold="F8AA33", Brick="A86647", Clay="AB5033", Sage="619653", Leaf="229367", Grass="98BC50";
            readonly Transform root;
            readonly List<Vector3> p=new List<Vector3>(96000);
            readonly List<Color32> c=new List<Color32>(96000);
            readonly List<int> ix=new List<int>(150000);
            readonly Dictionary<string,Color32> inks=new Dictionary<string,Color32>();
            readonly System.Random rng=new System.Random(13579);
            readonly int[] signs={-1,1};
            readonly Vector3 U=Vector3.up,F=Vector3.forward,R=Vector3.right;
            static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
            static Quaternion Turn(float degrees)=>Quaternion.Euler(0,degrees,0);
            float Rand(float lo,float hi)=>Lerp(lo,hi,(float)rng.NextDouble());
            Color32 Paint(string col)
            {
                if(!inks.TryGetValue(col,out var value)){
                    value=Art.Tint(col); value.a=(byte)(255*MarketWorld.SurfaceCode(col));inks.Add(col,value);
                }
                return value;
            }
            Vector3 pivot;
            Quaternion rot=Quaternion.identity;
            void Frame(float x=0,float y=0,float z=0,float angle=0){pivot=V(x,y,z);rot=Turn(angle);}
            Vector3 W(Vector3 point)=>pivot+rot*point;
            readonly Font font;
            readonly Material lettering;
            internal Quarter(Transform parent)
            {
                root=Art.Group(parent,"Dutch Square • Saint Paul's Hill");
                font=Resources.Load<Font>("Score");
                var shader=Resources.Load<Shader>("StreetText");
                if(font&&shader){
                    font.RequestCharactersInTexture("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -.",88,FontStyle.Normal);
                    lettering=new Material(shader){mainTexture=font.material.mainTexture};
                }
            }
            void Label(string text,float x,float y,float z,float width,float height,string col=White)
            {
                if(!lettering)return;
                var t=Art.Group(root,text,W(V(x,y,z)));
                var label=t.gameObject.AddComponent<TextMesh>();
                label.font=font;label.fontSize=88;label.characterSize=.1f;label.anchor=TextAnchor.MiddleCenter;
                label.alignment=TextAlignment.Center;label.color=Art.Tint(col);label.text=text;
                var render=t.GetComponent<MeshRenderer>();
                render.sharedMaterial=lettering;render.shadowCastingMode=ShadowCastingMode.Off;render.receiveShadows=false;
                var bounds=render.localBounds.size;
                t.localScale=V(width/Max(.04f,bounds.x),height/Max(.04f,bounds.y),1);t.localRotation=rot;
            }
            void Face(string col,Vector3 a,Vector3 b,Vector3 d,Vector3 e)
            {
                int n=p.Count;var color=Paint(col);
                p.Add(W(a));p.Add(W(b));p.Add(W(d));p.Add(W(e));
                for(int j=0;j<4;j++)c.Add(color);
                ix.Add(n);ix.Add(n+1);ix.Add(n+2);
                ix.Add(n);ix.Add(n+2);ix.Add(n+3);
            }
            void Solid(string name,Vector3 center,Vector3 size,Quaternion q)
            {
                var holder=Art.Group(root,name,W(center));holder.localRotation=rot*q;
                holder.gameObject.AddComponent<BoxCollider>().size=size;
            }
            void Block(string col,Vector3 center,Vector3 size,Quaternion q,bool solid=false)
            {
                var a=(q*R)*(.5f*size.x);var b=(q*U)*(.5f*size.y);var d=(q*F)*(.5f*size.z);
                void Side(Vector3 normal,Vector3 x,Vector3 y)
                {
                    var v=center+normal;
                    Face(col,v-x-y,v+x-y,v+x+y,v-x+y);
                    v=center-normal;
                    Face(col,v+x-y,v-x-y,v-x+y,v+x+y);
                }
                Side(d,a,b);Side(b,d,a);Side(a,b,d);
                if(solid)Solid("Masonry",center,size,q);
            }
            void B(string col,float x,float y,float z,float w,float h,float d,bool solid=false)
                => Block(col,V(x,y,z),V(w,h,d),Quaternion.identity,solid);
            void Beam(string col,Vector3 a,Vector3 b,float width,float depth)
            {
                var t=b-a;
                if(t.sqrMagnitude<.000001f)return;
                Block(col,(a+b)*.5f,V(width,t.magnitude+.008f,depth),Quaternion.FromToRotation(U,t.normalized));
            }
            // Faceted body of revolution. A negative y-axis facing -z is used for clock relief.
            void Lathe(string col,Vector3 pt,float bottom,float top,float height,int sides=12,bool forward=false,float phase=0)
            {
                Vector3 Point(float x,float y,float z)=>pt+(forward?V(x,z,-y):V(x,y,z));
                float a=phase;
                for(int i=0;i<sides;i++)
                {
                    float b=phase+(i+1)*PI*2/sides;
                    var l=Point(Sin(a)*bottom,0,Cos(a)*bottom);var r=Point(Sin(b)*bottom,0,Cos(b)*bottom);
                    var t=Point(Sin(a)*top,height,Cos(a)*top);var s=Point(Sin(b)*top,height,Cos(b)*top);
                    Face(col,l,r,s,t);
                    if(top>0)Face(col,t,s,Point(0,height,0),Point(0,height,0));
                    if(bottom>0)Face(col,r,l,pt,pt);
                    a=b;
                }
            }
            void Ball(string col,Vector3 at,float x,float y,float z,int sides=7)
            {
                Vector3 S(float theta,float h)=>at+V(Sin(theta)*Cos(h)*x,Sin(h)*y,Cos(theta)*Cos(h)*z);
                for(int k=-2;k<2;k++)
                for(int i=0;i<sides;i++){
                    float a=i*PI*2/sides,b=(i+1)*PI*2/sides,v=k*PI/4,u=v+PI/4;
                    Face(col,S(a,v),S(b,v),S(b,u),S(a,u));
                }
            }
            void Light(float x,float y,float z,float width,float h,string col="FFD479")
                =>MelakaLights13.Bulb(root,W(V(x,y,z)),V(width,h,width),col);
            void Band(string col,float x,float y,float z,float inner,float outer,float d,int n=16)
            {
                for(int i=0;i<n;i++){
                    float a=(i+.5f)*PI/n,angle=90-a*Rad2Deg;
                    Block(col,V(x+Cos(a)*(outer+inner)*.5f,y+Sin(a)*(outer+inner)*.5f,z),
                        V(2*outer*Tan(PI/(2*n)),outer-inner,d),Quaternion.Euler(0,0,-angle));
                }
            }
            void Door(string col,float radius,float baseHeight,float top,float thickness)
            {
                // The arch is hollow for the full depth. No wall across its opening.
                for(int i=0;i<20;i++){
                    var a=PI*i/20;var b=(i+1)*PI/20;
                    float x0=Cos(a)*radius,x1=Cos(b)*radius,y0=baseHeight+Sin(a)*radius,y1=baseHeight+Sin(b)*radius;
                    Face(col,V(x0,y0,0),V(x1,y1,0),V(x1,top,0),V(x0,top,0));
                    Face(col,V(x0,y0,thickness),V(x0,top,thickness),V(x1,top,thickness),V(x1,y1,thickness));
                    Face(col,V(x1,y1,0),V(x0,y0,0),V(x0,y0,thickness),V(x1,y1,thickness));
                }
                Solid("Arch lintel",V(0,(top+baseHeight+radius)*.5f,thickness*.5f),V(radius*2,top-baseHeight-radius,thickness),Quaternion.identity);
            }
            void Shutter(float x,float y,float z,float w,float h,bool lit=false)
            {
                B(Deep,x+.06f,y-.055f,z-.033f,w+.44f,h+.35f,.08f);
                B(White,x,y,z-.1f,w+.3f,h+.27f,.15f);
                B(Teal,x,y,z-.19f,w,h,.06f);
                B(Ivory,x,y-h*.5f-.12f,z-.2f,w+.54f,.18f,.36f);
                B(White,x,y+h*.5f+.125f,z-.13f,w+.49f,.15f,.27f);
                // Use the last bay as a glazed casement. The slats on closed
                // bays throw their own shadows into the dark green recess.
                int rows=Clamp(RoundToInt(h/.175f),7,19);
                bool glass=lit || (y>5 && h<2.5f && Cos(x*3.4f+z)>.62f);
                foreach(int side in signs){
                    float cx=x+side*.249f*w;
                    B(Green,cx,y,z-.243f,w*.448f,h-.088f,.081f);
                    float span=h-.24f;
                    B(Teal,cx,y,z-.278f,w*.359f,span,.032f);
                    if(glass){
                        for(int k=0;k<4;k++)for(int j=-1;j<=1;j+=2)
                            B(lit?(k<2?"F3B777":"FFE1A4"):(k<2?"355554":"638682"),
                                cx+j*w*.084f,y+(k-1.5f)*span*.246f,z-.3f,w*.146f,span*.222f,.025f);
                    }
                    else{
                        for(int k=0;k<rows;k++)
                            Block(k%4==0?"2F705C":"347862",V(cx,y+(k-(rows-1)*.5f)*span/rows,z-.31f),
                                V(w*.36f,.895f*span/rows,.046f),Quaternion.Euler(28,0,0));
                        foreach(int d in signs)
                            B(Char,cx+.167f*w*side,y+d*.34f*h,z-.368f,w*.127f,.042f,.033f);
                    }
                }
                B(Stone,x,y-h*.5f-.202f,z-.157f,w+.385f,.128f,.3f);
                B("F4E4CB",x,y+h*.5f+.224f,z-.097f,w+.326f,.071f,.215f);
                if(lit)Light(x,y,z-.326f,.138f,.19f);
            }
            void Roof(float half,float z0,float z1,float y,float rise,bool lengthwise)
            {
                float along=z1-z0;
                float pitch=Atan2(rise,half)*Rad2Deg,len=Sqrt(rise*rise+half*half);
                Vector3 P(float s,float t,float h)=>lengthwise?V(s,h,t):V(t,h,s);
                foreach(var sign in signs){
                    var center=P(half*.5f*sign,(z0+z1)*.5f,y+rise*.5f);
                    Quaternion q=Turn(lengthwise?0:-90)*Quaternion.Euler(0,0,-sign*pitch);
                    Block(Deep,center-U*.17f,V(len+.05f,.27f,along+.085f),q);
                    Block(Tile,center,V(len,.2f,along),q);
                    for(int i=0;i<16;i++){
                        float t=(i+.5f)/16;
                        Block(i%4==2?"AE4C31":"CA6140",P(half*t*sign,(z0+z1)*.5f,y+rise*(1-t)+.122f),V(.08f,.05f,along),q);
                    }
                    for(float j=z0+.12f;j<z1;j+=.342f)
                        Block("C55A39",P(half*.5f*sign,j,y+rise*.5f+.14f),V(len,.085f,.115f),q);
                    for(float t=z0+.31f;t<z1;t+=.62f)
                    {
                        var tip=P((half-.216f)*sign,t,y-.224f);
                        Block(Bark,tip,lengthwise?V(.601f,.19f,.127f):V(.127f,.19f,.601f),Quaternion.identity);
                    }
                    foreach(float j in new[]{z0,z1})
                        Block(White,P(half*.5f*sign,j,y+rise*.5f),V(len+.12f,.36f,.24f),q);
                }
                Block(Clay,P(0,(z0+z1)*.5f,y+rise+.145f),lengthwise?V(.5f,.36f,along+.37f):V(along+.37f,.36f,.5f),Quaternion.identity);
            }
            // Half-round transom inside the arch above each fixed shutter.
            void Fanlight15(float x,float y,float z,float radius)
            {
                for(int i=0;i<12;i++){
                    float a=PI*i/12,b=PI*(i+1)/12;
                    var origin=V(x,y,z);
                    Face("1D454A",origin,origin+radius*(Cos(b)*R+Sin(b)*U),
                        origin+radius*(Cos(a)*R+Sin(a)*U),origin);
                    if(i==0 || i%2!=0)continue;
                    Beam(Stone,origin-F*.033f,origin-F*.033f+radius*(Cos(a)*R+Sin(a)*U),.038f,.04f);
                }
            }
            void Clock()
            {
                Frame(-7,0,17);
                B(Red2,0,5.35f,0,3.64f,10.7f,3.64f,true);
                B(Red,0,3.25f,0,3.69f,6.5f,3.69f);
                for(int j=0;j<4;j++){
                    Frame(-7,0,17,j*90);
                    foreach(int side in signs){
                        float x=side*1.61f;
                        B(Highlight,x,3.43f,-1.89f,.36f,6.6f,.21f);
                        B(Ivory,x,3.56f,-2,.11f,5.26f,.07f);
                        B(White,x,8.57f,-1.87f,.255f,3.12f,.18f);
                        B(Deep,x,8.53f,-1.963f,.098f,2.69f,.025f);
                    }
                    Shutter(0,3.31f,-1.86f,1.14f,2.96f);
                    Fanlight15(0,5.12f,-1.872f,.454f);
                    Band(White,0,5.12f,-2,.45f,.69f,.18f);
                    B(White,0,5.1f,-2.02f,1.51f,.17f,.14f);
                    Lathe(Deep,V(0,8.58f,-1.8f),1.45f,1.46f,.16f,32,true);
                    Lathe(Ivory,V(0,8.58f,-1.96f),1.37f,1.31f,.125f,32,true);
                    Lathe(Char,V(0,8.58f,-2.085f),1.23f,1.22f,.1f,32,true);
                    Lathe(White,V(0,8.58f,-2.185f),1.125f,1.125f,.048f,32,true);
                    for(int i=0;i<60;i++)
                    {
                        if(i%5==0)continue;
                        float t=i*PI/30;
                        Block(Bark,V(1.025f*Sin(t),8.58f+1.025f*Cos(t),-2.246f),
                            V(.021f,.069f,.019f),Quaternion.Euler(0,0,-i*6));
                    }
                    for(int k=0;k<12;k++)
                    {
                        var angle=PI*k/6;
                        Block(Char,V(.949f*Sin(angle),8.58f+.949f*Cos(angle),-2.25f),
                            V(k%3==0?.113f:.061f,k%3==0?.27f:.16f,.04f),Quaternion.Euler(0,0,-30*k));
                    }
                    Beam(Char,V(0,8.58f,-2.29f),V(-.48f,8.92f,-2.29f),.126f,.075f);
                    Beam(Char,V(0,8.58f,-2.29f),V(.64f,9.09f,-2.29f),.088f,.06f);
                    Lathe(Gold,V(0,8.58f,-2.34f),.13f,.13f,.074f,14,true);
                }
                Frame(-7,0,17);
                foreach(float h in new[]{.17f,.54f,6.3f,6.74f,10.22f,10.58f}){
                    B(Deep,0,h-.115f,0,4,.17f,4);
                    B(h<1?Stone:White,0,h,0,4.21f,.16f,4.21f);
                }
                Lathe(Deep,V(0,10.73f,0),3.32f,1.42f,1.6f,4,false,PI*.25f);
                Lathe(Red,V(0,10.91f,0),3.24f,1.35f,1.6f,4,false,PI*.25f);
                B(White,0,12.4f,0,2.24f,.25f,2.24f); B(Teal,0,13,0,1.74f,1.24f,1.74f);
                for(int k=0;k<4;k++){
                    Frame(-7,0,17,k*90);
                    B(Ivory,.86f,13.06f,-.86f,.2f,1.36f,.22f);
                    for(int j=0;j<4;j++)B(Green,0,12.69f+.206f*j,-.9f,1.4f,.095f,.15f);
                }
                B(Ivory,0,13.69f,0,2.18f,.17f,2.18f);
                Lathe(Deep,V(0,13.79f,0),1.75f,.16f,2.78f,4,false,PI*.25f);
                Lathe(Gold,V(0,16.58f,0),.21f,.02f,1.8f,8);
                Ball(Glint,V(0,16.68f,0),.27f,.27f,.27f);
                Frame();
            }
            void Church()
            {
                Frame(10,0,25);
                foreach(int s in signs){
                    B(Red2,s*6.67f,4.06f,6.5f,.66f,8.12f,12.82f,true);
                    B(Deep,s*6.98f,.34f,6.5f,.24f,.68f,13);
                    for(int k=1;k<5;k++){
                        B(Wood,6.33f*s,3.97f,k*2.59f,.37f,7.94f,.32f);
                        B(Ivory,6.24f*s,6.62f,k*2.59f,.5f,.19f,.55f);
                    }
                }
                B(Ivory,0,8.11f,6.5f,13.5f,.22f,13,true);
                B("E8A779",0,.012f,6.5f,13.28f,.027f,13);
                for(int i=0;i<5;i++){
                    B(Bark,0,7.82f,i*2.59f+1.2f,13.46f,.46f,.25f);
                    for(int k=-1;k<=1;k+=2)Beam(Wood,V(6.3f*k,6.6f,i*2.59f+1.2f),V(4.73f*k,7.9f,i*2.59f+1.2f),.24f,.25f);
                }
                for(int j=0;j<4;j++){
                    float x=(j%2==0?1:-1)*4.34f;
                    float z=j<2?4.3f:9f;
                    B(Wood,x,.59f,z,2.68f,1.18f,.39f,true);
                    B("DD9056",x,.44f,z-.4f,2.68f,.15f,.73f);
                    foreach(int s in signs)B(Bark,x+s*1.04f,.21f,z-.5f,.2f,.43f,.41f);
                }
                for(float z=3.4f;z<12;z+=5.9f){
                    B(Char,0,7.22f,z,.053f,1.83f,.053f);
                    Lathe(Gold,V(0,6.1f,z),1.27f,.83f,.27f);
                    for(int j=0;j<6;j++)Light(1.01f*Cos(PI*j/3),6.5f,z+1.01f*Sin(PI*j/3),.25f,.44f);
                }
                Roof(7.66f,-.47f,13.58f,8.3f,3.61f,true);
                for(int k=0;k<2;k++){
                    Frame(10,0,k==0?25:38,k*180);
                    Door(Red,1.72f,2.84f,8.2f,.61f);
                    foreach(int s in signs){
                        B(Red,s*4.36f,4.1f,.3f,5.28f,8.2f,.6f,true);
                        B(Ivory,s*1.9f,1.42f,-.14f,.36f,2.84f,.34f);
                        B(White,s*1.95f,2.81f,-.16f,.63f,.23f,.42f);
                        B(White,s*2.78f,3.53f,-.125f,.38f,7.06f,.28f);
                        B(White,s*6.58f,3.53f,-.125f,.44f,7.06f,.28f);
                        Shutter(s*4.68f,2.56f,0,1.52f,3.03f);
                        Fanlight15(s*4.68f,4.33f,-.063f,.693f);
                        Band(Ivory,s*4.68f,4.33f,-.12f,.67f,.93f,.22f);
                        // Bases, capitals and shadow lines on the plaster pilasters.
                        foreach(float pier in new[]{2.78f,6.58f}){
                            B(Stone,pier*s,.42f,-.193f,.636f,.832f,.304f);
                            B(White,pier*s,.864f,-.183f,.69f,.124f,.374f);
                            B(Ivory,pier*s,6.669f,-.151f,.552f,.306f,.348f);
                            B(White,pier*s,6.809f,-.214f,.72f,.104f,.408f);
                        }
                        B(Stone,s*4.36f,.32f,-.15f,5.12f,.64f,.2f);
                        B(Deep,s*4.36f,.49f,-.28f,5.12f,.13f,.1f);
                    }
                    Band(Ivory,0,2.84f,-.125f,1.72f,2.1f,.32f,24);
                    B(White,0,4.76f,-.27f,.42f,.62f,.2f);
                    B(White,0,7.05f,-.194f,14.28f,.255f,.31f);
                    B(Deep,0,7.29f,-.166f,14.24f,.155f,.27f);
                    B(Highlight,0,8.09f,.18f,14.06f,1.49f,.61f);
                    // Stepped Dutch pediment with curved scrolled shoulders.
                    for(int j=0;j<15;j++){
                        float w=14-10.46f*Pow((j+1)/15f,.75f);
                        B(Red,0,8.89f+j*.244f,.19f,w,.25f,.64f);
                    }
                    foreach(int s in signs){
                        Vector3 prev=V(7*s,8.42f,-.194f);
                        for(int j=1;j<=24;j++){
                            float f=j/24f;
                            var at=V((7-5.33f*f)*s,8.42f+4.4f*f+.34f*Sin(f*PI*2),-.194f);
                            Beam(Ivory,prev,at,.29f,.4f);prev=at;
                        }
                        Lathe(White,V(s*5.71f,9.4f,-.22f),.598f,.598f,.225f,18,true);
                        Lathe(Red2,V(s*5.71f,9.4f,-.46f),.37f,.37f,.04f,18,true);
                        Lathe(Ivory,V(s*5.71f,9.4f,-.53f),.198f,.198f,.04f,14,true);
                    }
                    Lathe(White,V(0,9.26f,-.22f),1.27f,1.27f,.24f,32,true);
                    Lathe(Teal,V(0,9.26f,-.47f),1,1,.09f,24,true);
                    for(int i=0;i<8;i++){
                        float a=i*PI/4;
                        Beam(Ivory,V(0,9.26f,-.59f),V(Cos(a),9.26f+Sin(a),-.59f),.072f,.073f);
                    }
                    if(k==0){
                        Label("CHRIST CHURCH MELAKA",0,6.19f,-.34f,10.02f,1.15f);
                        Label("1753",0,5.33f,-.34f,1.48f,.66f,Glint);
                        B(Red2,0,13.1f,.17f,3.37f,2.4f,.92f);
                        B(Teal,0,13.27f,-.339f,1.4f,1.59f,.14f);
                        Band(White,0,13.25f,-.42f,.68f,.86f,.17f);
                        Lathe(Gold,V(0,12.83f,-.55f),.488f,.21f,.75f);
                        B(White,0,14.36f,.17f,3.81f,.255f,1.1f);
                        B(White,0,15.53f,.17f,.23f,2.26f,.3f);
                        B(White,0,15.94f,.17f,1.56f,.21f,.3f);
                    }
                }
                for(int s=-1;s<=1;s+=2){
                    Frame(10+s*7,0,31.5f,-s*90);
                    for(int i=-1;i<=1;i++)Shutter(i*3.92f,3.8f,0,1.7f,3.9f);
                    B(Ivory,0,7,0,13,.24f,.4f);
                }
                Frame();
            }
            void Hall(float x,float z,int bays,float length,bool main)
            {
                float width=3.75f*bays,depth=length*.5f;
                Frame(x,0,z);
                B(main?Red2:Red,0,4.22f,0,width,8.44f,length,true);
                Roof(depth+.55f,-width/2-.44f,width/2+.44f,8.74f,2.99f,false);
                for(int k=0;k<4;k++)
                {
                    float w=k%2==0?width:length,d=k%2==0?depth:width*.5f;
                    Frame(x,0,z,k*90);
                    B(Stone,0,.35f,-d,w+.27f,.71f,.32f);
                    B(Ivory,0,.66f,-d-.14f,w+.21f,.14f,.24f);
                    B(White,0,4.19f,-d,w+.28f,.29f,.42f);
                    B(Deep,0,4.41f,-d,w+.18f,.17f,.24f);
                    B(White,0,8.29f,-d,w+.4f,.28f,.51f);
                    B(Highlight,0,8.55f,-d,w+.56f,.22f,.303f);
                    bool side=k%2==1;
                    if(side){
                        for(int j=0;j<14;j++)
                            B(Red,0,8.65f+j*.22f,-d,length*(14-j)/14,.249f,.43f);
                        Shutter(0,9.55f,-d-.15f,1.63f,1.46f);
                    }
                    int n=side?3:bays;
                    for(int i=0;i<n;i++){
                        float cx=(i+.5f)*w/n-w*.5f;
                        Shutter(cx,6.34f,-d,1.61f,2.34f,i==n-1&&k==0);
                        if(k!=0||!main)Shutter(cx,2.42f,-d,1.41f,1.98f);
                        else{
                            float mid=-d-.11f;
                            B(Deep,cx,1.19f,mid,2.71f,2.38f,.08f);
                            Lathe(Deep,V(cx,2.235f,mid),1.35f,1.35f,.07f,24,true);
                            Band(White,cx,2.21f,mid-.14f,1.36f,1.55f,.23f);
                            B(Teal,cx,1.37f,mid-.14f,1.88f,2.74f,.12f);
                            B(White,cx,2.73f,mid-.18f,1.91f,.1f,.15f);
                            foreach(int leafSide in signs){
                                B(Bark,cx+.142f*leafSide,1.182f,mid-.24f,.09f,.272f,.041f);
                                Lathe(Gold,V(cx+.142f*leafSide,1.247f,mid-.258f),.055f,.041f,.087f,8,true);
                            }
                            for(int j=-1;j<=1;j++)B(Jade,cx+j*.44f,1.37f,mid-.208f,.061f,2.62f,.04f);
                            foreach(int s in signs)B(Ivory,cx+1.47f*s,1.1f,mid-.16f,.17f,2.2f,.21f);
                            B(Gold,cx,3.68f,mid-.29f,.31f,.38f,.28f);
                        }
                    }
                    foreach(int s in signs)
                    for(int j=0;j<14;j++)B(j%2==0?Ivory:White,s*(w*.5f-.256f),.81f+.51f*j,-d-.08f,j%2==0?.71f:.45f,.46f,.21f);
                    if(k==0&&main){
                        B(Deep,0,4.27f,-d-.43f,8.77f,1.04f,.21f);
                        B(Gold,0,4.27f,-d-.56f,8.43f,.85f,.07f);
                        B(Teal,0,4.27f,-d-.6f,8.3f,.74f,.04f);
                        Label("STADTHUYS",0,4.27f,-d-.65f,5.86f,.75f);
                    }
                }
                Frame();
            }
            void Steps(float x)
            {
                Frame(x,0,40);
                var slope=Quaternion.Euler(-Atan(.5f)*Rad2Deg,0,0);
                Solid("Continuous hill path",V(0,3,6)-slope*Vector3.up*.11f,V(5.05f,.22f,Sqrt(180)),slope);
                for(int j=0;j<30;j++){
                    float y=(j+.5f)*.2f,z=(j+.5f)*.4f;
                    B(Wood,0,y*.5f,z,5,y,.4f);
                    B(j%2==1?Stone:Ivory,0,y-.036f,z,4.96f,.072f,.42f);
                    foreach(int s in signs)B(Brick,2.64f*s,(y+.59f)*.5f,z,.36f,y+.59f,.4f,true);
                }
                foreach(int s in signs){
                    Block(White,V(s*2.64f,.59f+3,6),V(.51f,.135f,Sqrt(180)),slope);
                    Block(Bark,V(s*2.64f,4.395f,6),V(.16f,.14f,Sqrt(180)),slope);
                    for(int i=0;i<7;i++){
                        B(Ivory,s*2.64f,1+ i,2*i,.27f,1.06f,.26f);
                        Ball(Gold,V(s*2.64f,1.55f+i,2*i),.18f,.19f,.18f);
                    }
                }
                Frame();
            }
            void Gate()
            {
                Frame(-26,0,48);
                Door(Brick,2,2.95f,6.5f,2.84f);
                Band(Stone,0,2.96f,-.18f,2,2.68f,.37f,21);
                for(int j=0;j<13;j++){
                    float a=(j+.5f)*PI/13;
                    Block(j%3==1?Ivory:"C79162",V(2.4f*Cos(a),2.96f+2.4f*Sin(a),-.374f),
                        V(.486f,.61f,.16f),Quaternion.Euler(0,0,a*Rad2Deg-90));
                }
                foreach(int s in signs){
                    B(Brick,s*4.55f,3.25f,1.42f,5.1f,6.5f,2.84f,true);
                    B("986040",s*8.11f,2.82f,1.43f,2.04f,5.65f,3.86f,true);
                    B(Brick,s*7.63f,1.28f,-.77f,2.9f,2.56f,2.08f,true);
                    for(int k=0;k<13;k++){
                        B(k%3==2?Stone:"CE9561",s*2.39f,.235f+k*.474f,-.23f,.73f,.411f,.5f);
                        B(k%3==0?"D69862":"A7603C",s*6.93f,.235f+k*.474f,-.27f,.49f,.426f,.64f);
                        for(int j=0;j<4;j++)B(Rand(0,1)>.5f?"BF7853":"9A5E43",s*(3.2f+.866f*j+Rand(-.19f,.21f)),.235f+k*.474f,-.04f,Rand(.56f,.9f),.422f,.15f);
                    }
                    B(Char,s*4.68f,3.14f,-.16f,.3f,1.8f,.11f);
                    B(Char,s*4.68f,3.52f,-.16f,.91f,.33f,.11f);
                    B(Stone,s*4.68f,4.32f,-.17f,.86f,.15f,.17f);
                    for(int j=0;j<5;j++) B(Brick,s*(2.31f+j*1.05f),6.81f,1.43f,.64f,.68f,2.4f);
                }
                B(Stone,0,6.46f,1.4f,14.32f,.26f,3.55f);
                B(Brick,0,7.51f,1.4f,4.34f,1.81f,2.81f,true);
                for(int j=0;j<6;j++) B(Brick,0,8.41f+j*.16f,1.36f,.8f+(6-j)*.56f,.18f,2.68f);
                Lathe(Ivory,V(0,7.58f,-.02f),.73f,.73f,.21f,5,true);
                Lathe(Deep,V(0,7.58f,-.255f),.566f,.566f,.04f,5,true);
                Label("1511",0,7.63f,-.32f,.76f,.57f);
                B(Stone,0,5.91f,-.16f,4.44f,.71f,.31f);
                Label("A FAMOSA",0,5.91f,-.335f,3.81f,.6f,Bark);
                Frame();
            }
            void Hill()
            {
                B(Brick,4,2.94f,60,32,5.88f,16,true);
                B(Grass,4,5.94f,60,32,.12f,16,true);
                B("DBB887",4,6.01f,57.2f,26.3f,.02f,5.84f);
                foreach(int s in signs)B(Ivory,5+s*9,6.015f,53.3f,5,.035f,2.6f);
                for(int j=0;j<80;j++){
                    var x=Rand(-11.43f,19.43f);var y=Rand(1.1f,5.7f);
                    B(j%2==0?"9D593D":"BD7F54",x,y,51.98f,.87f,.37f,.116f);
                }
                for(int i=0;i<13;i++){
                    float x=-10.85f+2.46f*i;
                    if(Abs(x+4)<4||Abs(x-14)<4)continue;
                    B(Sage,x,1.74f,50.07f,2.45f,3.48f,3.88f,true);
                    B(Grass,x,3.38f,50,2.49f,.36f,4.1f);
                    Ball(Leaf,V(x,3.8f,50.67f),1.32f,1.23f,1.15f);
                    Ball(Sage,V(x,4.74f,51.4f),1.41f,1.26f,1.1f);
                }
                Steps(-4);Steps(14);
                // Broken nave open to the sky. Four distinct firing lanes among the piers.
                Frame(4,6,61);
                Door("B06A47",1.7f,2.35f,6.6f,.8f);
                Band(Ivory,0,2.35f,-.14f,1.7f,2.03f,.23f);
                B(Stone,0,6.71f,.39f,5.25f,.33f,1.24f);
                for(int i=0;i<7;i++)B(Brick,0,6.96f+i*.244f,.37f,4.87f-i*.59f,.25f,.84f);
                foreach(int s in signs){
                    B(Brick,s*3.47f,3.3f,.4f,3.54f,6.6f,.8f,true);
                    B(Ivory,s*1.86f,1.18f,-.16f,.35f,2.36f,.22f);
                    B(Stone,s*4.97f,3.35f,.41f,.61f,6.69f,1.17f);
                    for(int j=0;j<26;j++){
                        float x=s*Rand(2.33f,4.44f),y=Rand(.11f,6.46f);
                        B(j%2==0?"A25F45":"CB8B64",x,y,-.036f,Rand(.32f,.74f),.225f,.095f);
                    }
                    for(int i=1;i<4;i++){
                        float h=Rand(3.15f,6.1f),x=s*4.96f,z=i*1.99f;
                        B(Brick,x,h*.5f,z,.69f,h,.95f,true);
                        B(Stone,x,h,z,.83f,.22f,1.12f);
                        B("AF7355",x,.55f,z-.8f,.68f,1.1f,.85f,true);
                    }
                }
                Frame();
                B(White,-6.6f,10.56f,63,3.13f,9.12f,3.13f,true);
                B(Stone,-6.6f,15.13f,63,3.83f,.47f,3.83f);
                Lathe(Teal,V(-6.6f,15.4f,63),1.23f,1.23f,1.66f);
                Lathe(Deep,V(-6.6f,17.06f,63),1.91f,.15f,1.11f);
                for(int k=0;k<6;k++){
                    float a=k*PI/3;
                    Light(-6.6f+Sin(a)*1.19f,16.28f,63+Cos(a)*1.19f,.55f,1.18f);
                }
                for(int j=0;j<3;j++)B(Teal,-6.6f,7.6f+2.6f*j,61.416f,.5f,.98f,.21f);
                foreach(int s in signs){
                    B(Brick,4+4.5f*s,6.57f,52.45f,4.83f,1.14f,.83f,true);
                    B(Stone,4+4.5f*s,7.11f,52.45f,4.94f,.19f,.88f);
                }
                Gate();
            }
            void Fountain()
            {
                Frame(10,0,15);
                for(int i=0;i<4;i++)
                    Solid("Octagonal fountain",U*.337f,V(5.25f,.674f,2.17f),Turn(45*i));
                // Venetian compass inlay around the basin. Shallow tops stay clear of the rain plane.
                for(int i=0;i<32;i++){
                    var q=Turn(i*11.25f);
                    Block(i%2==0?Red2:White,q*V(0,.021f,3.27f),V(.58f,.024f,.472f),q);
                    Block(i%4==0?Ivory:Clay,q*V(0,.018f,3.77f),V(.669f,.024f,.198f),q);
                }
                Lathe(Stone,Vector3.zero,2.97f,2.71f,.39f,24);
                Lathe(Ivory,U*.39f,2.71f,2.84f,.27f,24);
                Lathe(Blue,U*.65f,2.58f,2.57f,.045f,24);
                Lathe("45C5C3",U*.68f,2.47f,2.47f,.04f,24);
                B("5B4745",0,2.17f,0,.71f,3.7f,.71f,true);
                Lathe("704639",U*.69f,.97f,.48f,1.63f);
                foreach(float y in new[]{2.1f,3.22f}){
                    float w=y<3?1.59f:1.07f;
                    Lathe(Teal,U*y,.46f,w,.38f);
                    Lathe(Gold,U*(y+.38f),w,w,.103f);
                    Lathe("61E7E2",U*(y+.49f),w-.08f,w-.08f,.067f);
                    for(int i=0;i<8;i++){
                        float a=i*PI/4;
                        var d=R*Cos(a)+F*Sin(a);
                        var last=U*(y+.53f)+d*(w-.13f);
                        for(int n=1;n<=9;n++){
                            float t=n/9f;
                            var next=U*(y+.53f+.35f*Sin(t*PI)-(y<3?1.99f:1.12f)*t*t)+d*(w-.13f+.512f*t);
                            Beam(i%2==0?"8BF9F2":"54C9E0",last,next,.049f,.043f);
                            last=next;
                        }
                    }
                }
                Lathe(Teal,U*3.65f,.34f,.13f,.84f);
                Ball(Glint,U*4.48f,.222f,.222f,.222f);
                Frame();
            }
            void Tree(float x,float z,float y=0)
            {
                float h=Rand(3.45f,5.49f);
                B(Wood,x,y+h*.5f,z,.48f,h,.45f,true);
                Lathe(Bark,V(x,y,z),.45f,.23f,h);
                // Keep the existing trunk collider and random sequence. A
                // separate seed varies branching without moving other props.
                var canopy=new System.Random(RoundToInt(193*x+443*z));
                float Range15(float low,float high)=>Lerp(low,high,(float)canopy.NextDouble());
                // Each spray fans away from its branch. Dark core leaves hide
                // the joints, while thinner lighter pairs catch the high sun.
                var colours=new[]{"204D37","326641","418051","5E964D","79A34D","8BB452"};
                for(int j=0;j<10;j++){
                    float a=j*2.4f+x;
                    Vector3 axis=V(Sin(a),0,Cos(a));
                    Vector3 crown=V(x,y+h,z)+axis*Range15(.96f,1.59f)+U*Range15(-.37f,.91f);
                    if(j>=8)crown=V(x,y+h+1.35f,z)+axis*.56f;
                    Vector3 elbow=V(x,y+h-1.217f,z)+axis*.68f;
                    Beam(Bark,V(x,y+h-1.87f,z),elbow,.172f,.155f);
                    Beam(Wood,elbow,crown,.12f,.121f);
                    Ball("204D37",crown,.80f,.55f,.71f,6);
                    for(int k=0;k<47;k++){
                        float t=2.39996f*k+j;
                        float yTip=Range15(-.48f,.86f);
                        var dir=V(Cos(t),yTip,Sin(t)).normalized;
                        var cross=V(-Sin(t),0,Cos(t));
                        var spray=crown+dir*Range15(.39f,.85f);
                        float lift=Range15(-.75f,.24f);
                        float r=Range15(.46f,.81f);
                        int shade=Clamp(RoundToInt(1.57f+1.82f*yTip+Range15(-.9f,.88f)),0,4);
                        for(int f=-1;f<2;f++){
                            var across=cross*(r*.185f);
                            var end=spray+dir*r+cross*(f*.31f)+U*(lift*r+.07f*(1-f*f));
                            var m=(spray+end)*.5f+U*Range15(.06f,.22f);
                            var tilt=U*(f*.071f);
                            var veer=across+tilt;
                            Face(colours[shade+(f==0?1:0)],spray,m+veer,end,m-veer);
                            Face(colours[shade],spray,m-veer,end,m+veer);
                        }
                    }
                }
            }
            void Streetlamp(float x,float z)
            {
                // Fluted cast-iron pedestal and tapered six-pane lantern.
                Lathe(Teal,V(x,0,z),.26f,.142f,.89f,8);
                B(Teal,x,2,z,.149f,3.96f,.149f,true);
                Lathe(Char,V(x,.062f,z),.274f,.26f,.11f,8);
                Lathe(Teal,V(x,.86f,z),.198f,.118f,.144f,8);
                Lathe(Teal,V(x,1,z),.109f,.081f,2.73f,10);
                foreach(float cy in new[]{.894f,3.289f,3.617f})
                    Lathe("926733",V(x,cy,z),.126f,.127f,.057f,10);
                Lathe(Teal,V(x,3.684f,z),.131f,.338f,.216f,6);
                Lathe(Char,V(x,3.879f,z),.357f,.36f,.074f,6);
                Light(x,4.29f,z,.538f,.745f,"FFE9B9");
                for(int j=0;j<6;j++){
                    Vector3 v=V(Sin(j*PI/3),0,Cos(j*PI/3));
                    Beam(Teal,V(x,3.926f,z)+v*.306f,V(x,4.681f,z)+v*.373f,.038f,.041f);
                }
                Lathe(Char,V(x,4.638f,z),.431f,.472f,.072f,6);
                Lathe(Teal,V(x,4.704f,z),.467f,.089f,.295f,6);
                Lathe(Char,V(x,4.998f,z),.068f,.01f,.159f,8);
            }
            void Garden(float x,float z)
            {
                B(Brick,x,.39f,z,4.03f,.78f,1.44f,true);
                B(Ivory,x,.76f,z,4.14f,.155f,1.52f);
                for(int i=0;i<7;i++){
                    float cx=x+(i-3)*.55f;
                    Ball(i%2==1?Sage:Leaf,V(cx,.94f,z),.58f,.435f,.61f,5);
                    for(int j=0;j<2;j++)
                        Ball(i%2==0?"FC5979":Gold,V(cx+Rand(-.14f,.14f),Rand(1.159f,1.39f),z+Rand(-.41f,.41f)),.17f,.164f,.19f,5);
                }
            }
            internal void Build()
            {
                Clock();Church();Hall(-16.5f,32,6,12,true);Hall(30,32,4,10,false);
                Hill();Fountain();
                // Decorative pavers beside the central processional lane.
                for(int side=-1;side<=1;side+=2){
                    B(Ivory,side*2.81f,.014f,16, .66f,.024f,14);
                    for(int k=0;k<22;k++){
                        float z=9.31f+k*.637f;
                        Block(k%3==0?Deep:Clay,V(side*2.81f,.028f,z),V(.348f,.014f,.348f),Turn(45));
                    }
                    B(Brick,side*2.46f,.017f,16,.078f,.026f,14);
                    B(Brick,side*3.16f,.017f,16,.078f,.026f,14);
                }
                foreach(var s in signs){
                    Tree(s*21,13);Tree(s*34,24);Tree(s*35,40);
                    Garden(s*17,11.4f);Garden(s*15.36f,22.64f);
                    Streetlamp(3.9f*s,10.9f);Streetlamp(3.9f*s,23.29f);
                    Streetlamp(24*s,21.2f);
                }
                Tree(-12.82f,20);Tree(20,34);Tree(-34,58);
                Tree(24,55);Tree(36,66);Tree(-19,64);
                Garden(-33.42f,34);Garden(24,43);Garden(32.44f,51.32f);
                Frame(-22,0,17);
                B(Teal,0,1.71f,0,.16f,3.42f,.16f,true);
                foreach(int side in signs){
                    B(White,side*.49f,2.51f+side*.32f,0,2.49f,.56f,.14f);
                    B(Teal,side*.49f,2.51f+side*.32f,-.09f,2.41f,.51f,.07f);
                    Label(side<0?"A FAMOSA":"DUTCH SQUARE",side*.49f,2.51f+side*.32f,-.15f,2.14f,.4f);
                }
                Frame();
                var m=new Mesh{name="Red quarter and hill relief",indexFormat=IndexFormat.UInt32};
                m.SetVertices(p);m.SetColors(c);m.SetTriangles(ix,0);
                m.RecalculateNormals();m.RecalculateBounds();
                root.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
                root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.VertexPaint;
            }
        }
    }
}
