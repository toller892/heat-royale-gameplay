using UnityEngine;

namespace HeatRoyale
{
    public static partial class MarketWorld
    {
        sealed partial class District
        {
            const string Aubergine="43215C", Violet="7041AE", Lilac="AA78E6", Orchid="DFB3F6",
                Raspberry="E22D68", Petal="FF9EB1", Melon="FF7345", Citrus="FFE45B", LimeIce="B6F8E0",
                Lagoon="008888", Spruce="07505A", Hibiscus="E83137", Burgundy="731737", Crimson="A51231";

            enum Kitchen { Chilli, Ice, Mango }

            readonly struct Menu
            {
                internal readonly Kitchen kind;
                internal readonly string name, item, wall, main, dark, accent, light;

                internal Menu(Kitchen kind,string name,string item,string wall,string main,
                    string dark,string accent,string light)
                {
                    this.kind=kind;
                    this.name=name;
                    this.item=item;
                    this.wall=wall;
                    this.main=main;
                    this.dark=dark;
                    this.accent=accent;
                    this.light=light;
                }
            }

            void Festival()
            {
                layer=Art.Group(root,"Street festival");
                foreach(var d in Sides)
                {
                    ProduceTable(d);
                    Stall(d*8,25.6f,d<0?"BURGER 88":"SUGAR BAR",d<0?Orange:Sea,d<0?Red:Deep,true);
                    Stall(d*24,23,d<0?"SUSHI BAR":"FRESH MIX",d<0?Gold:Petal,d<0?Teak:Raspberry,true);
                    Planter(d*20,-20.5f);
                    Planter(d*28,-14.5f);
                    Palm(d*29,18.5f,7.235f,true);
                    Palm(d*28,-24,6.45f,true);
                    Palm(d*14,-26,7.716f,true);
                    Palm(d*19,28,6.48f,true);
                    // The street-facing palms are rooted within solid planters.
                    Palm(d*14.57f,2,7.045f,false);
                    Palm(d*4.64f,-13.7f,7.997f,false);
                    Palm(d*18.613f,-20.5f,6.788f,false);
                    // Extend the existing stall posts rather than adding street obstacles.
                    Mast(d*9.931f,-3.162f,7.886f);
                    Mast(d*14.331f,10.762f,6.508f);
                    Mast(d*9.669f,24.262f,6.677f);
                    Mast(d*22.331f,21.662f,6.592f);
                    Bunting(V(d*9.931f,7.719f,-3.162f),V(d*14.331f,6.357f,10.762f),1.531f,15);
                    Bunting(V(d*9.669f,6.532f,24.262f),V(d*22.331f,6.442f,21.662f),1.24f,14);
                    Bunting(V(d*14.331f,6.357f,10.762f),V(d*22.331f,6.442f,21.662f),1.48f,14);
                    Bunting(V(d*9.931f,7.719f,-3.162f),V(d*4.64f,6.294f,-13.7f),1.344f,13);
                    Garland(V(d*4.64f,5.36f,-13.7f),V(d*6.617f,4.677f,-16.56f));
                    Garland(V(d*9.669f,6.097f,24.262f),V(d*11.1f,5.501f,17.5f));
                }
                Bunting(V(-9.931f,7.719f,-3.162f),V(9.931f,7.719f,-3.162f),1.636f,22,true);
                Bunting(V(-9.669f,6.377f,24.262f),V(9.669f,6.377f,24.262f),1.332f,22);
                WelcomeTile();

                Cafe(new Menu(Kitchen.Chilli,"CHILLI CLUB","SAMBAL  -  SATAY",Blush,Hibiscus,Burgundy,
                    Gold,Ivory),V(-27.5f,0,.5f),-90);
                Cafe(new Menu(Kitchen.Ice,"MINT ICE","SHAVED ICE  -  CENDOL",LimeIce,Sea,Spruce,
                    Raspberry,Chalk),V(27.5f,0,.5f),90);
                Cafe(new Menu(Kitchen.Mango,"MANGO POP","JUICE  -  FRUIT",Butter,Violet,Aubergine,
                    Melon,Citrus),V(0,0,-22.5f),180);
                // Subsequent skyline and perimeter meshes are authored in world space.
                pivot=Vector3.zero;
                turn=Quaternion.identity;
            }

            void Mast(float x,float z,float h)
            {
                Box(Cedar,x,h*.5f,z,.107f,h,.108f);
                Box(Gold,x,h-.194f,z,.135f,.322f,.132f);
                Gem(Coral,x,h+.042f,z,.257f,.292f,.254f);
            }

            void ProduceTable(int d)
            {
                float x=5*d;
                // Batch each produce stand with its labels and CC0 fruit
                // separately so its entire footprint can be removed in play.
                var staticLayer=layer;
                var fixedFaces=surfaces;
                layer=stands[d<0?0:1]=Art.Group(root,"Produce kiosk");
                surfaces=new System.Collections.Generic.Dictionary<string,Surface>();
                // Clear top plane for the fruit pack, centred at (±5, 1.06, -1.1).
                Solid("Produce stand",x,.529f,-1.1f,2.86f,1.056f,1.04f);
                Box(Teak,x,.496f,-1.1f,2.737f,.975f,.937f);
                Box(Honey,x,.986f,-1.1f,2.86f,.148f,1.04f);
                Box(Cocoa,x,.091f,-1.1f,2.817f,.182f,.986f);
                for(int j=-3;j<=3;j++)
                    Box(j%2==0?Jade:Sea,x+j*.373f,.556f,-1.581f,.349f,.741f,.048f);
                foreach(var s in Sides)
                {
                    Box(Deep,x+s*1.356f,.539f,-1.599f,.124f,.778f,.101f);
                    Box(Gold,x+s*.94f,.569f,-1.625f,.141f,.141f,.061f,false,0,0,45);
                }
                Box(Ivory,x,.551f,-1.629f,1.384f,.549f,.078f);
                Label(d<0?"FRESH":"LOCAL",x,.548f,-1.681f,1.128f,.334f,Deep);
                TileRect(Shadow,x,.009f,-1.073f,3.087f,1.411f);
                Solid("Produce stand",x,1.258f,-1.1f,2.66f,.40f,.91f);
                foreach(var entry in surfaces)entry.Value.Finish(layer,entry.Key);
                layer=staticLayer;
                surfaces=fixedFaces;
            }

            // Sewn triangular pennants with two faces and faceted warm bulbs.
            // Leave the centreline above the starting reticle clear of pennants.
            void Bunting(Vector3 a,Vector3 b,float sag,int count,bool hero=false)
            {
                string[] ribbon={Coral,Citrus,Sea,Ivory,Raspberry,Butter,Ice};
                var along=(b-a).normalized;
                var normal=Vector3.Cross(Vector3.up,along).normalized;
                Vector3 At(float t) => Vector3.Lerp(a,b,t)-Vector3.up*(4*sag*t*(1-t));
                for(int i=0;i<count;i++)
                {
                    float u=(float)i/count,v=(i+1f)/count;
                    var p=At(u);
                    var q=At(v);
                    Beam(Ink,p,q,.027f,.028f);
                    if(i>0)
                    {
                        Box(Cocoa,p.x,p.y-.066f,p.z,.069f,.136f,.071f);
                        Gem("FFF3A9",p.x,p.y-.173f,p.z,.155f,.187f,.157f);
                    }
                    if(hero && Mathf.Abs(i+.5f-count*.5f)<1.4f)continue;
                    var left=Vector3.Lerp(p,q,.151f);
                    var right=Vector3.Lerp(p,q,.849f);
                    var tip=(p+q)*.5f-Vector3.up*(i%2==0 ? .656f:.559f)+normal*.089f+along*.042f;
                    var color=Bucket(ribbon[(i+count)%ribbon.Length]);
                    color.Triangle(left,right,tip,normal);
                    color.Triangle(left,right,tip,-normal);
                    var stripe=Bucket(i%2==0?Gold:Chalk);
                    foreach(var s in Sides)
                    {
                        var lift=normal*(.007f*s);
                        stripe.Face(Vector3.Lerp(left,tip,.156f)+lift,Vector3.Lerp(right,tip,.156f)+lift,
                            Vector3.Lerp(right,tip,.213f)+lift,Vector3.Lerp(left,tip,.213f)+lift,s*normal);
                    }
                }
            }

            void WelcomeTile()
            {
                // A low-contrast rosette under the hovering starting weapon.
                for(int i=0;i<16;i++)
                {
                    float a=i*Mathf.PI/8;
                    var n=V(Mathf.Cos(a),0,Mathf.Sin(a));
                    var r=V(-n.z,0,n.x);
                    var c=V(0,.006f,-3.5f);
                    Face(i%2==0?Honey:Sand,c+n*1.226f-r*.213f,c+n*1.738f,
                        c+n*1.226f+r*.213f,c+n*.816f,Vector3.up);
                    float angle=-22.5f*i;
                    TileRect(Clay,n.x*1.89f,.006f,n.z*1.89f-3.5f,.137f,.137f,angle+45);
                    TileRect(Clay,n.x*.758f,.006f,n.z*.758f-3.5f,.071f,.303f,angle);
                }
            }

            // All cafes share the same collision contract in local coordinates.
            // The street entrance faces -Z. Four passages connect to the two aisles.
            void Cafe(Menu m,Vector3 centre,float heading)
            {
                pivot=centre;
                turn=Quaternion.Euler(0,heading,0);
                layer=Art.Group(root,m.name,centre);
                layer.localRotation=turn;
                ShopShell(m);
                ShopPaving(m);
                ShopFront(m);
                ShopInterior(m);
                switch(m.kind)
                {
                    case Kitchen.Chilli: SpiceRoof(m); break;
                    case Kitchen.Ice: IceRoof(m); break;
                    default: JuiceRoof(m); break;
                }
                // Central flat pedestal reserved for the large 3D food sculpture.
                Box(m.dark,0,4.469f,-5.5f,3.837f,.354f,2.429f);
                Box(m.accent,0,4.649f,-5.5f,3.764f,.122f,2.374f);
                Box(m.light,0,4.707f,-5.5f,3.686f,.026f,2.333f);
            }

            void ShopShell(Menu m)
            {
                const float h=4.068f;
                foreach(var d in Sides)
                {
                    float z=5.6f*d;
                    float x=6.8f*d;
                    // Sides with 4 m openings, flanking shutters and tile wainscot.
                    foreach(var k in Sides)
                    {
                        float u=k*3.71f;
                        Box(m.wall,x,h*.5f,u,.36f,h,3.42f,true);
                        Box(m.dark,x,.428f,u,.406f,.877f,3.42f);
                        Box(m.main,x,.512f,u,.424f,.421f,3.42f);
                        Box(m.light,x,.882f,u,.492f,.133f,3.42f);
                        Box(m.dark,x,1.986f,u,.451f,1.835f,2.734f);
                        Box(m.main,x,1.979f,u,.474f,1.652f,2.563f);
                        for(int j=0;j<6;j++)
                            Box(m.dark,x,1.358f+j*.249f,u,.536f,.098f,2.38f);
                        Box(m.light,x,1.099f,u,.617f,.115f,2.864f);
                        Box(m.main,x,3.51f,u,.441f,.712f,3.431f);
                        for(int j=-2;j<=2;j++)
                            Box(m.light,x,3.486f,u+j*.561f,.468f,.199f,.199f,false,45);

                        // Street and rear elevations have wider central doors.
                        float v=4.59f*k;
                        Box(m.wall,v,h*.5f,z,4.78f,h,.36f,true);
                        Box(m.dark,v,.437f,z,4.78f,.874f,.439f);
                        Box(m.main,v,.502f,z,4.783f,.471f,.464f);
                        Box(m.light,v,.901f,z,4.782f,.115f,.548f);
                        Box(m.dark,2.333f*k,1.514f,z,.266f,3.028f,.564f);
                        Box(m.light,2.341f*k,1.544f,z,.167f,2.708f,.601f);
                        Box(m.accent,2.344f*k,2.721f,z,.273f,.148f,.648f);
                        Box(m.dark,x,1.481f,k*2.14f,.557f,2.962f,.274f);
                        Box(m.light,x,1.481f,k*2.14f,.628f,2.712f,.144f);
                        Box(m.accent,x,2.715f,k*2.138f,.669f,.184f,.264f);
                        Box(m.light,k*6.761f,2.005f,z,.433f,3.956f,.543f);
                        Box(m.main,k*6.761f,2.12f,z,.213f,2.845f,.646f);
                        Box(m.dark,k*6.761f,.339f,z,.498f,.669f,.672f);
                    }
                    Box(m.dark,0,3.474f,z,4.4f,1.188f,.36f,true);
                    Box(m.dark,x,3.474f,0,.36f,1.188f,4,true);
                    Box(m.light,x,2.95f,0,.56f,.139f,4.166f);
                    Box(m.light,0,2.95f,z,4.524f,.139f,.579f);
                    Box(m.dark,x,3.951f,0,.598f,.191f,11.881f);
                    Box(m.dark,0,3.954f,z,14.221f,.189f,.623f);
                    Box(m.accent,x,3.871f,0,.615f,.068f,11.883f);
                    Box(m.accent,0,3.863f,z,14.239f,.066f,.66f);

                    Box(m.light,d*7.069f,3.476f,0,.263f,.852f,3.581f);
                    Box(m.dark,d*7.224f,3.476f,0,.111f,.76f,3.462f);
                    Label(m.name,d*7.304f,3.456f,0,3.076f,.513f,Chalk,-90*d);
                }
                Box(m.light,0,4.18f,0,14.445f,.224f,12.009f,true);
                foreach(float u in new[]{-5f,-2f,2f,5f})
                    Box(Cedar,u,3.994f,0,.148f,.161f,10.866f);
                foreach(float v in new[]{-3.557f,0,3.557f})
                    Box(Teak,0,3.879f,v,13.395f,.223f,.197f);

                // Rear arcade, with wall-mounted medallions facing the back route.
                Box(m.dark,0,3.486f,5.865f,4.025f,.831f,.236f);
                Label(m.name,0,3.469f,6.009f,3.441f,.551f,Chalk,180);
                foreach(var d in Sides)
                {
                    float x=d*4.59f;
                    Box(m.dark,x,2.127f,5.828f,3.65f,2.061f,.164f);
                    Box(m.main,x,2.127f,5.935f,3.444f,1.906f,.062f);
                    Box(m.light,x,1.039f,5.842f,3.857f,.132f,.513f);
                    Emblem(m,V(x,2.125f,5.972f),Vector3.left,Vector3.forward,.865f);
                    foreach(var s in Sides)
                        Box(m.light,x+s*1.338f,2.123f,5.997f,.192f,.192f,.073f,false,0,0,45);
                }
            }

            void ShopPaving(Menu m)
            {
                Box(m.dark,0,-.024f,0,13.51f,.054f,11.133f);
                for(int i=-6;i<=6;i++)
                for(int j=-5;j<=5;j++)
                {
                    string tint=(i+j)%2==0 ? Chalk:m.light;
                    if(m.kind==Kitchen.Ice)tint=(i+j)%2==0 ? LimeIce:Chalk;
                    if(m.kind==Kitchen.Mango)tint=(i+j)%2==0 ? Sand:Ivory;
                    TileRect(tint,i,.007f,j,.985f,.985f);
                    if(i>-6 && j>-5)TileRect(m.main,i-.5f,.011f,j-.5f,.159f,.159f,45);
                }
                foreach(var s in Sides)
                {
                    TileRect(m.dark,6.132f*s,.013f,0,.162f,10.106f);
                    TileRect(m.dark,0,.013f,4.986f*s,12.379f,.162f);
                    TileRect(m.accent,5.97f*s,.015f,0,.084f,9.66f);
                    TileRect(m.accent,0,.015f,4.847f*s,12.028f,.084f);
                    TileRect(m.dark,0,.014f,5.648f*s,4.253f,.596f);
                    TileRect(m.dark,6.802f*s,.014f,0,.598f,3.826f);
                    for(int i=-2;i<=2;i++)
                    {
                        TileRect(m.light,.626f*i,.017f,5.656f*s,.168f,.168f,45);
                        TileRect(m.light,6.808f*s,.017f,.626f*i,.168f,.168f,45);
                    }
                }
                for(int i=0;i<4;i++)TileRect(m.main,0,.015f,0,3.16f,3.16f,22.5f*i);
                for(int i=0;i<16;i++)
                {
                    float a=i*Mathf.PI/8;
                    float x=Mathf.Cos(a)*1.493f,z=Mathf.Sin(a)*1.493f;
                    TileRect(i%2==0?m.light:m.accent,x,.017f,z,.181f,.181f,45);
                }
                TileRect(m.dark,0,.018f,0,1.73f,1.73f,45);
                TileRect(m.light,0,.021f,0,1.413f,1.413f,45);
                TileRect(m.accent,0,.023f,0,.763f,.763f,45);
            }

            void ShopFront(Menu m)
            {
                foreach(var d in Sides)
                {
                    float x=4.605f*d;
                    Box(m.dark,x,1.986f,-5.849f,3.774f,2.023f,.178f);
                    Box(m.light,x,1.986f,-5.957f,3.635f,1.864f,.073f);
                    Box(m.main,x,1.986f,-6.021f,3.519f,1.753f,.083f);
                    foreach(var k in Sides)
                    {
                        // Pairs of tall, fluted pilasters frame the graphic panels.
                        Box(m.light,x+1.792f*k,1.927f,-6.073f,.143f,2.048f,.231f);
                        Box(m.dark,x+1.79f*k,1.925f,-6.214f,.07f,1.51f,.091f);
                        for(int j=0;j<3;j++)
                            Panel(j==1?m.accent:m.light,x+1.258f*k,1.579f+.413f*j,-6.076f,
                                j==1 ? .261f:.135f,j==1 ? .261f:.135f,45);
                    }
                    Emblem(m,V(x,1.965f,-6.079f),Vector3.right,Vector3.back,.873f);
                    Box(m.dark,x,.928f,-5.928f,3.943f,.18f,.562f);
                    Box(m.light,x,.975f,-6.141f,4.016f,.071f,.235f);
                    // An alternating fabric valance, with scallops at the ice shop.
                    for(int j=-3;j<=3;j++)
                    {
                        float u=x+j*.561f;
                        string stripe=j%2==0 ? m.main:m.light;
                        if(m.kind==Kitchen.Ice && j%2!=0)stripe=Petal;
                        Box(stripe,u,3.475f,-6.55f,.563f,.108f,1.813f,false,-20);
                        Box(stripe,u,3.095f,-7.383f,.557f,.251f,.103f);
                        if(m.kind==Kitchen.Ice) Gem(stripe,u,2.977f,-7.393f,.548f,.237f,.133f);
                        else Box(j%2==0?m.accent:m.dark,u,2.964f,-7.389f,.557f,.065f,.111f);
                    }
                    if(m.kind==Kitchen.Chilli)
                    {
                        Lantern(d*6.245f,2.436f,-7.062f,.299f);
                        Lantern(d*2.991f,2.423f,-7.062f,.311f);
                    }
                    else
                    {
                        foreach(var k in Sides)
                        {
                            float u=x+k*1.628f;
                            Tube(m.dark,u,2.882f,-7.055f,.049f,.654f);
                            Tube(m.accent,u,2.589f,-7.055f,.286f,.097f);
                            Gem("FFF4AB",u,2.412f,-7.055f,.418f,.413f,.42f);
                        }
                    }
                    Box(m.dark,x,4.217f,-5.975f,4.261f,.219f,.371f);
                }
                // All paint, ornaments and sign brackets stay above the door or
                // behind the line of the jambs. The gun lane remains unobstructed.
                Box(m.dark,0,3.609f,-6.075f,5.431f,1.404f,.502f);
                Box(m.light,0,3.609f,-6.342f,5.278f,1.263f,.107f);
                Box(m.main,0,3.609f,-6.413f,5.198f,1.19f,.067f);
                Box(m.dark,0,3.609f,-6.466f,4.844f,1.084f,.062f);
                Label(m.name,0,3.589f,-6.513f,4.347f,.771f,Chalk);
                foreach(var d in Sides)
                for(int i=-1;i<=1;i++)
                    Gem(Gold,d*2.512f,3.611f+i*.322f,-6.471f,.122f,.122f,.119f);
            }

            void ShopInterior(Menu m)
            {
                foreach(var d in Sides)
                {
                    float x=5.56f*d;
                    const float z=-3.17f;
                    Solid("Service counter",x,.595f,z,1.45f,1.19f,2.8f);
                    Box(m.dark,x,.511f,z,1.369f,1.022f,2.76f);
                    Box(m.main,x,.595f,z,1.418f,.718f,2.785f);
                    Box(m.light,x,1.103f,z,1.45f,.174f,2.8f);
                    Box(m.accent,x,.947f,z,1.431f,.075f,2.805f);
                    for(int i=0;i<6;i++)
                        Box(m.dark,x-.717f*d,.596f,z-.968f+.387f*i,.028f,.461f,.102f);
                    Box(m.light,x,.556f,z+1.41f,.339f,.339f,.037f,false,0,0,45);
                    Box(m.accent,x,.556f,z+1.439f,.211f,.211f,.032f,false,0,0,45);

                    // Reserved imported props: left countertop and both rear ledges.
                    float u=4.42f*d;
                    Box(m.dark,u,.549f,5.29f,3.263f,1.094f,.364f);
                    Box(m.main,u,.573f,5.092f,3.126f,.764f,.078f);
                    Box(m.light,u,1.118f,5.23f,3.34f,.144f,.49f);
                    Box(m.dark,u,2.553f,5.356f,3.505f,.981f,.146f);
                    Box(m.accent,u,2.554f,5.273f,3.399f,.853f,.047f);
                    Box(m.main,u,2.553f,5.235f,3.315f,.768f,.047f);
                    Label(d<0 ? m.name:m.item,u,2.546f,5.19f,2.967f,d<0 ? .5f:.343f,Chalk);
                    Box(Cedar,u,3.138f,5.193f,3.704f,.137f,.484f);
                    Blossoms(u,3.305f,5.157f,2.916f,.208f);

                    // Recessed cabinet behind each counter with accent-colour jars.
                    Box(m.dark,u,2.078f,-5.352f,3.48f,2.21f,.167f);
                    for(int j=0;j<3;j++)
                    {
                        float shelf=1.256f+j*.628f;
                        Box(Teak,u,shelf,-5.254f,3.392f,.096f,.352f);
                        for(int i=0;i<8;i++)
                        {
                            float v=u+(i-3.5f)*.394f;
                            string tint=i%3==0 ? m.accent : (i+j)%2==1 ? m.main:m.light;
                            Box(tint,v,shelf+.239f,-5.209f,.247f,.381f,.185f);
                            Box(Gold,v,shelf+.451f,-5.209f,.215f,.056f,.167f);
                            Box(m.dark,v,shelf+.246f,-5.108f,.112f,.086f,.029f);
                        }
                    }
                    foreach(float line in new[]{-2.67f,2.67f})Pendant(d*3.789f,4.058f,line);
                }

                // The right-hand station distinguishes the trade at close range.
                if(m.kind==Kitchen.Chilli)
                {
                    Box(Cocoa,5.56f,1.298f,-3.18f,1.062f,.215f,2.23f);
                    Box(Hibiscus,5.56f,1.372f,-3.18f,1.121f,.062f,2.27f);
                    foreach(var d in Sides)
                    {
                        float z=-3.18f+.527f*d;
                        Tube(d<0?Crimson:Deep,5.56f,1.629f,z,.804f,.429f);
                        Tube(Ivory,5.56f,1.843f,z,.872f,.103f);
                        Tube(d<0?Coral:Orange,5.56f,1.907f,z,.751f,.029f);
                        for(int j=0;j<5;j++)
                            Gem(j%2==0?Lime:Red,5.53f+R(-.21f,.21f),1.956f,z+R(-.196f,.196f),
                                .138f,.104f,.105f);
                        Beam(Teak,V(5.499f,1.967f,z),V(5.941f,2.44f,z+.226f),.065f,.065f);
                    }
                }
                else if(m.kind==Kitchen.Ice)
                {
                    Box(Lagoon,5.56f,1.358f,-3.168f,1.117f,.321f,2.333f);
                    foreach(var k in Sides)
                    {
                        float z=-3.176f+k*.56f;
                        Box(Ice,5.56f,1.561f,z,1.1f,.099f,.986f);
                        Box(Chalk,5.56f,1.621f,z,.927f,.049f,.841f);
                        Box(k>0?Petal:LimeIce,5.56f,1.666f,z,.831f,.043f,.769f);
                        Box(Spruce,5.214f,1.728f,z,.068f,.086f,.421f);
                    }
                    Tube(Spruce,5.952f,2.06f,-3.166f,.076f,1.251f);
                    Box(Raspberry,5.59f,2.642f,-3.166f,.882f,.223f,2.311f);
                    for(int i=-2;i<=2;i++)
                        Box(Chalk,5.59f,2.661f,-3.166f+.439f*i,.92f,.214f,.198f);
                }
                else
                {
                    Tray(5.56f,1.195f,-3.91f,Gold);
                    Tray(5.56f,1.195f,-3.089f,Lime);
                    Tray(5.56f,1.195f,-2.261f,Blush);
                }
            }

            void SpiceRoof(Menu m)
            {
                // Low terracotta ridge with upturned end caps and two lantern rows.
                foreach(var d in Sides)
                {
                    float z=d*3;
                    Box(Burgundy,0,4.814f,z,14.322f,.143f,6.174f,false,d*9.38f);
                    for(int i=-20;i<=20;i++)
                        Box(i%3==0?Coral:Clay,.351f*i,4.916f,z,.156f,.113f,6.161f,false,d*9.38f);
                    Box(Crimson,0,4.353f,d*5.998f,14.767f,.217f,.28f);
                    Box(Gold,0,4.253f,d*6.118f,14.865f,.087f,.146f);
                    Box(Hibiscus,d*6.987f,4.62f,0,.349f,.852f,11.951f);
                    Box(Gold,d*6.988f,5.063f,0,.385f,.108f,12.108f);
                    foreach(var k in Sides)
                    {
                        Beam(Crimson,V(d*6.788f,4.633f,k*5.261f),V(d*7.301f,5.474f,k*6.568f),.321f,.377f);
                        Gem(Gold,d*7.306f,5.486f,k*6.567f,.303f,.351f,.303f);
                        Lantern(d*6.437f,3.468f,k*5.994f,.279f);
                    }
                }
                Box(Red,0,5.376f,0,14.057f,.297f,.387f);
                Box(Gold,0,5.534f,0,14.328f,.075f,.411f);
            }

            void IceRoof(Menu m)
            {
                // Pastel streamline parapet with repeated sugar-white fins.
                foreach(var d in Sides)
                {
                    Box(Sea,0,4.443f,d*5.708f,14.34f,.346f,.577f);
                    Box(Chalk,d*6.666f,4.84f,0,.957f,1.097f,11.263f);
                    Box(Sea,d*6.677f,5.415f,0,1.121f,.146f,11.524f);
                    for(int j=0;j<4;j++)
                    {
                        float x=d*(2.805f+j*.901f);
                        float height=1.731f-j*.233f;
                        Box(j%2==0?Ice:LimeIce,x,4.269f+height*.5f,-5.383f,.906f,height,.872f);
                        Gem(Chalk,x,4.246f+height,-5.383f,.91f,.68f,.873f);
                        Box(Chalk,x,4.322f+height*.5f,-5.88f,.212f,height,.142f);
                    }
                    for(int i=0;i<3;i++)
                        Box(i==1?Raspberry:Chalk,d*4.629f,4.228f+i*.175f,-6.061f,
                            4.653f-i*.466f,.092f,.19f);
                    Tube(Spruce,d*6.64f,5.706f,-5.376f,.081f,.87f);
                    Gem(Raspberry,d*6.64f,6.246f,-5.376f,.572f,.753f,.572f);
                }
            }

            void JuiceRoof(Menu m)
            {
                // Stepped purple frieze and radial orange slices above the awnings.
                foreach(var d in Sides)
                {
                    Box(Aubergine,0,4.449f,d*5.664f,14.382f,.347f,.883f);
                    Box(Violet,d*6.74f,4.498f,0,.687f,.483f,11.782f);
                    for(int i=0;i<3;i++)
                    {
                        Box(i==1?Lilac:Violet,d*4.64f,4.747f+i*.286f,-5.62f,4.31f-i*.706f,.293f,1.047f);
                        Box(i==1?Citrus:Orange,d*4.64f,4.792f+i*.286f,-6.174f,4.129f-i*.739f,.112f,.113f);
                    }
                    Tube(Ivory,d*4.659f,5.25f,-6.286f,1.665f,.157f,90);
                    Tube(Citrus,d*4.659f,5.25f,-6.379f,1.519f,.089f,90);
                    Tube(Melon,d*4.659f,5.25f,-6.441f,1.294f,.091f,90);
                    for(int i=0;i<4;i++)
                        Panel(Citrus,d*4.659f,5.25f,-6.501f,.059f,1.341f,i*45);
                    Tube(Violet,d*6.613f,4.901f,-5.838f,.388f,1.101f);
                    Gem(Butter,d*6.613f,5.557f,-5.838f,.631f,.631f,.631f);
                }
            }

            // Enamel graphics are cut as coloured polygons, so they stay crisp
            // at both the far end of a lane and a few centimetres from the wall.
            void Emblem(Menu m,Vector3 center,Vector3 right,Vector3 normal,float radius)
            {
                Vector3 At(float x,float y,float depth) =>
                    center+(right*x+Vector3.up*y)*radius+normal*depth;

                void Oval(string color,float x,float y,float rx,float ry,float tilt,float depth)
                {
                    float a=tilt*Mathf.Deg2Rad;
                    Vector3 Rim(int j)
                    {
                        float b=j*Mathf.PI/12;
                        float u=Mathf.Cos(b)*rx,v=Mathf.Sin(b)*ry;
                        return At(x+u*Mathf.Cos(a)-v*Mathf.Sin(a),y+u*Mathf.Sin(a)+v*Mathf.Cos(a),depth);
                    }
                    var anchor=pivot+turn*At(x,y,depth);
                    var surface=Bucket(color);
                    for(int j=0;j<24;j++)
                        surface.Triangle(anchor,pivot+turn*Rim(j),pivot+turn*Rim(j+1),turn*normal);
                }

                void Stroke(string color,float x,float y,float x2,float y2,float size,float depth)
                {
                    var a=At(x,y,depth);
                    var b=At(x2,y2,depth);
                    var width=Vector3.Cross(normal,b-a).normalized*(size*radius*.5f);
                    Face(color,a-width,b-width,b+width,a+width,normal);
                }

                Oval(m.dark,0,0,1,1,0,.004f);
                Oval(m.light,0,0,.925f,.925f,0,.009f);
                if(m.kind==Kitchen.Chilli)
                {
                    // A hooked red chilli with a calyx, stalk and specular stripe.
                    Vector3 Pod(float t,float halfWidth)
                    {
                        float x=-.747f+1.037f*t+.474f*Mathf.Sin(Mathf.PI*t)*t;
                        float y=-.478f+.877f*t*t;
                        float w=.009f+.276f*Mathf.Sin(t*2.466f);
                        float direction=Mathf.Atan2(1.754f*t,
                            1.037f+.474f*(Mathf.Sin(Mathf.PI*t)+Mathf.PI*t*Mathf.Cos(Mathf.PI*t)));
                        return At(x-Mathf.Sin(direction)*w*halfWidth,
                            y+Mathf.Cos(direction)*w*halfWidth,.018f);
                    }
                    for(int i=0;i<14;i++)
                    {
                        float t=i/14f,next=(i+1)/14f;
                        Face(Crimson,Pod(t,-1),Pod(t,-.369f),Pod(next,-.369f),Pod(next,-1),normal);
                        Face(Hibiscus,Pod(t,-.369f),Pod(t,1),Pod(next,1),Pod(next,-.369f),normal);
                    }
                    Oval(Leaf,.309f,.392f,.239f,.129f,9,.029f);
                    Oval(Pine,.415f,.344f,.176f,.086f,-36,.039f);
                    Stroke(Pine,.299f,.368f,.451f,.647f,.084f,.046f);
                    Stroke(Pine,.429f,.636f,.599f,.579f,.082f,.047f);
                    Oval(Blush,.184f,.048f,.049f,.171f,-21,.058f);
                }
                else if(m.kind==Kitchen.Ice)
                {
                    Stroke(Spruce,.142f,.124f,.571f,.643f,.047f,.018f);
                    Oval(Spruce,.598f,.676f,.066f,.112f,-37,.026f);
                    Oval(Ice,0,.034f,.547f,.416f,0,.032f);
                    Oval(Mint,-.245f,.152f,.301f,.257f,-15,.039f);
                    Oval(Petal,.121f,.191f,.303f,.232f,-25,.046f);
                    Oval(Raspberry,-.002f,.511f,.168f,.164f,0,.053f);
                    Oval(Chalk,-.041f,.558f,.049f,.042f,0,.059f);
                    for(int j=0;j<5;j++)
                        Stroke(j%2==0?Raspberry:Orange,-.38f+.174f*j,.066f,
                            -.287f+.174f*j,.109f,.046f,.059f);
                    for(int i=0;i<12;i++)
                    {
                        Vector3 Lip(float u,float w) =>
                            At(Mathf.Cos(u*Mathf.PI)*.629f*w,
                               -.045f-Mathf.Sin(u*Mathf.PI)*.465f*w,.064f);
                        float t=i/12f,next=(i+1)/12f;
                        Face(i%2==0?Lagoon:Sea,Lip(t,1),Lip(next,1),Lip(next,.001f),Lip(t,.001f),normal);
                    }
                    Stroke(Spruce,-.65f,-.042f,.65f,-.042f,.084f,.072f);
                    Stroke(Spruce,-.359f,-.568f,.359f,-.568f,.107f,.078f);
                }
                else
                {
                    Oval(Melon,0,-.084f,.471f,.673f,-33,.019f);
                    Oval(Orange,-.043f,-.054f,.419f,.645f,-34,.026f);
                    Oval(Gold,-.073f,.049f,.394f,.522f,-34,.034f);
                    Oval(Chalk,-.256f,.178f,.055f,.213f,-39,.041f);
                    Stroke(Cedar,.197f,.392f,.209f,.665f,.063f,.048f);
                    Oval(Pine,.398f,.522f,.288f,.103f,-18,.056f);
                    Oval(Leaf,-.061f,.571f,.344f,.117f,21,.062f);
                }
            }
        }
    }
}
