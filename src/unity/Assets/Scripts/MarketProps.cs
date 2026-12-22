using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    // The complete CC0 source list and hashes are kept in QuaterniusSources.json.
    // All placements use the same material as the city, with a per-vertex market palette.
    public sealed class MarketProps
    {
        readonly Dictionary<string,Mesh> library=new Dictionary<string,Mesh>();
        readonly HashSet<string> used=new HashSet<string>();
        int count;
        static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        public static void Build(Transform city,Transform[] stands)
        {
            var p=new MarketProps();p.Load();p.Dress(city,stands);
            Debug.Log("MARKET MODELS "+p.used.Count+" unique meshes, "+p.count+" placements");
        }
        static Color32 Paint(string key,Color32 c,Vector3 p)
        {
            int rgb=c.r*65536+c.g*256+c.b;
            Color Tint(string h)=>Art.Tint(h);
            Color shade;
            switch(rgb)
            {
                case 0xCCCCCC:
                    if(key.StartsWith("Chair"))shade=p.y>.37f?Tint(key=="Chair"?"15ABA1":"F25B39"):Tint("833E2C");
                    else if(key=="Stool")shade=Tint(p.y>.77f?"FAB52D":"0A515B");
                    else if(key=="Table"||key=="CoffeeTable")shade=Tint(p.y>.21f?"F2AD57":"92472A");
                    else if(key=="Plant")shade=Tint(p.y>.31f?"42BC63":"FC6446");
                    else if(key=="Lamp")shade=Tint(p.y>.65f?"FFD457":"097382");
                    else if(key=="Vase")shade=Tint("63E6CF");
                    else shade=Tint(p.z>.185f?(p.y>.55f?"FFC732":"28AAA6"):"8F4535");
                    break;
                case 0x75522C: shade=Tint("FBB256");break;
                case 0x220705: shade=Tint("F53822");break;
                case 0x75160E: shade=Tint("FF402B");break;
                case 0x75280C: shade=Tint("FF7622");break;
                case 0x875912: shade=Tint("FFCF35");break;
                case 0x757575: shade=Tint("FFF2D8");break;
                case 0x16270F: shade=Tint("60BC43");break;
                case 0x0E1709: shade=Tint("118966");break;
                case 0x3B5B26: shade=Tint("87D032");break;
                case 0x263D13: shade=Tint("2DA549");break;
                case 0x080F07: shade=Tint("1D7948");break;
                case 0x27120F: shade=Tint("935132");break;
                case 0x401D18: shade=Tint("9C6347");break;
                case 0x28120C: shade=Tint("713623");break;
                case 0x291B0C: shade=Tint("913F1C");break;
                case 0x191919: shade=Tint("284362");break;
                case 0x812A4F: shade=Tint("FF6693");break;
                case 0x003F40: shade=Tint("FF6656");break;
                default: shade=((Color)c).gamma*1.17f; break;
            }
            shade*=Mathf.Lerp(.76f,1.04f,Mathf.SmoothStep(0,1,p.y*2.3f));shade.a=1;
            return shade;
        }
        void Load()
        {
            var raw=Resources.Load<TextAsset>("Pantry");
            using(var r=new BinaryReader(new MemoryStream(raw.bytes)))
            {
                int num=r.ReadInt32();
                for(int k=0;k<num;k++)
                {
                    string key=r.ReadString();int n=r.ReadInt32(),ix=r.ReadInt32();
                    var points=new Vector3[n];var normals=new Vector3[n];var cols=new Color32[n];
                    var ids=new int[ix];
                    for(int i=0;i<n;i++){
                        points[i]=P(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                        normals[i]=P(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                        cols[i]=Paint(key,new Color32(r.ReadByte(),r.ReadByte(),r.ReadByte(),255),points[i]);
                    }
                    for(int i=0;i<ix;i++)ids[i]=r.ReadInt32();
                    var m=new Mesh{name=key,vertices=points,normals=normals,colors32=cols,triangles=ids};
                    library.Add(key,m);
                }
            }
            Resources.UnloadAsset(raw);
        }
        Transform Add(Transform root,string key,float x,float y,float z,float size,float angle=0)
        {
            used.Add(key);count++;
            var t=Art.Group(root,key,P(x,y,z)); t.localScale=Vector3.one*size;
            t.localEulerAngles=P(0,angle,0);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=library[key];
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.VertexPaint;
            return t;
        }
        void Dress(Transform root,Transform[] stands)
        {
            foreach(int s in new[]{-1,1})
            {
                float cx=s*5;
                var stock=Art.Group(stands[s<0?0:1],"Produce");
                for(int row=0;row<2;row++)
                for(int i=0;i<6;i++)
                {
                    string[] fruit=s<0?new[]{"Pepper_Red","Pepper_Green","Tomato"}:new[]{"Orange","Lettuce_Whole","Eggplant"};
                    var t=Add(stock,fruit[i%3],cx-1.15f+i*.46f,1.06f,-1.36f+row*.49f,(s<0?.45f:.41f)+row*.07f,27*i+16*row);
                    if(i%3==0 && row==1)Add(stock,s<0?"Tomato":"Orange",t.localPosition.x+.22f,1.39f,-1.14f,.36f);
                }
                for(int i=0;i<7;i++)
                {
                    float z=-27+i*9;
                    Add(root,"PalmTree_"+(1+i%3),s*(37.6f+i%3),-.12f,z,7.7f+1.25f*(i%4),i*37);
                    Add(root,"Plant_4",s*35.85f,.04f,z,2.28f,i*73);
                    Add(root,"Rock_Moss_2",s*35.96f,0,z+.51f,.94f,31*i);
                    Add(root,"Grass_Short",s*35.38f,0,z-.45f,.7f,11*i);
                }
                for(int i=0;i<4;i++){
                    float x=s*(8.3f+i*7.41f);
                    Add(root,"PalmTree_"+(1+i%3),x,-.26f,34f,8+i*.77f,i*56);
                    Add(root,"PalmTree_"+(1+(i+1)%3),x,-.26f,-31.4f,7.45f+i*.77f,i*73);
                    Add(root,"Plant_1",x,0,-29.86f,1.87f,11*i);
                }
                for(int i=0;i<4;i++)
                {
                    Add(root,"Flowers",s*(35.44f-.13f*i),.02f,-9.9f+i*.35f,.75f,i*64);
                    Add(root,"Flowers",s*(35.44f-.13f*i),.02f,10.3f+i*.35f,.79f,i*37);
                }
            }
            Add(root,"FryingPan",6.39f,1.19f,2.91f,.88f,16);
            Add(root,"Egg_Fried",6.42f,1.267f,2.99f,.33f);
            Add(root,"KetchupBottle",6.98f,1.19f,2.61f,.56f);
            Add(root,"Jar_Large",6.93f,1.19f,3.17f,.4f);
            Display(root,-8,25.6f,0); Display(root,8,25.6f,1);
            Display(root,-24,23,2);Display(root,24,23,3);
            Shop(root,-27.5f,.5f,-90,0);Shop(root,27.5f,.5f,90,1);Shop(root,0,-22.5f,180,2);
        }
        void Display(Transform root,float x,float z,int stall)
        {
            string[][] menus={
                new[]{"DoubleCheeseburger","Soda","Fries","KetchupBottle","MustardBottle","ChickenLeg"},
                new[]{"Donut1","Donut3","Cupcake","Croissant","Pancakes_Stack","Waffle"},
                new[]{"Sushi_Roll1","SoySauce","Sashimi_Salmon","Fish","Soda","CookingPot_Soup"},
                new[]{"Pumpkin","Coconut_Half","Broccoli","Coconut","Banana","Bread"}
            };
            for(int j=0;j<6;j++)
            {
                float u=x+(j%3-1)*.85f,v=z+(j/3-.5f)*.76f;
                Add(root,"Plate",u,1.08f,v,.75f);
                Add(root,menus[stall][j],u,1.148f,v,.61f,12*j);
            }
        }
        void Shop(Transform root,float x,float z,float angle,int site)
        {
            var store=Art.Group(root,"Pantry",P(x,0,z));store.localEulerAngles=P(0,angle,0);
            string[][] stands={
                new[]{"KetchupBottle","CookingPot_Soup","Pepper_Red","Pepper_Green","MustardBottle"},
                new[]{"IceCream_Cone","IceCream_Cone2","Popsicle_Multiple","Cupcake","Soda"},
                new[]{"Coconut","Orange","Banana","Pumpkin","Coconut_Half"}
            };
            var choices=stands[site];
            for(int row=0;row<2;row++)
            for(int i=0;i<4;i++)
            {
                string key=choices[(row*2+i)%5];
                float u=-5.88f+row*.63f,v=-4.16f+i*.67f;
                Add(store,key,u,1.19f,v,.59f,23*i);
                if(key.StartsWith("IceCream_"))Art.Ball(store,"Gelato",P(u,1.79f,v),Vector3.one*.48f,row==0?"FF7393":"62DFB1");
            }
            for(int s=-1;s<=1;s+=2)for(int j=0;j<7;j++)
            {
                string key=choices[(j+2+s)%5];
                Add(store,key,s*4.42f+.44f*(j-3),1.19f,5.23f,.42f,17*j);
            }
            if(site==0)
            {
                Add(store,"Pepper_Red",0,4.72f,-5.58f,3.35f,35);
                Add(store,"Pepper_Green",1.25f,4.72f,-5.28f,1.63f,123);
            }
            else if(site==1)
            {
                Add(store,"IceCream_Cone",0,4.72f,-5.5f,2.46f,0);
                Art.Ball(store,"Strawberry",P(0,7.13f,-5.5f),Vector3.one*1.97f,"FF86AF");
                Art.Ball(store,"Mint",P(.15f,7.97f,-5.45f),Vector3.one*1.49f,"6EFBD9");
                Art.Ball(store,"Cherry",P(.22f,8.77f,-5.43f),Vector3.one*.49f,"F5283E");
                for(int i=0;i<14;i++)Art.Box(store,"Sprinkle",P(.992f*Mathf.Cos(i*.98f),7.12f+.165f*Mathf.Sin(i*4),-5.5f+.992f*Mathf.Sin(i*.98f)),P(.081f,.27f,.084f),i%2==0?"FFF59C":"C32168",false,P(12,i*22,49));
            }
            else
            {
                var mango=Add(store,"Orange",-.2f,4.72f,-5.48f,2.8f); mango.localScale=P(2.47f,3.13f,2.34f);
                Art.Ball(store,"Mango leaf",P(.62f,7.77f,-5.58f),P(1.82f,.37f,.86f),"3DCD74",false,P(4,11,24));
                Add(store,"Coconut_Half",1.13f,4.72f,-5.9f,1.42f,180);
            }
            Furnish(store,site);
        }
        void Furnish(Transform room,int site)
        {
            var corner=Art.Group(room,"Tea corner",P(5.25f,0,3.41f));
            Add(corner,site==0?"Table":"CoffeeTable",0,0,0,1.28f,site==0?0:90);
            float top=site==0?.712f:.361f;
            Add(corner,"Vase",.23f,top,0,.39f);
            Add(corner,"Flowers",.23f,top+.3f,0,.35f);
            Add(corner,"Soda",-.24f,top,.1f,.29f);
            Add(corner,"Chair",-.91f,0,0,1.14f,90);
            Add(corner,"ChairCushioned",.91f,0,0,1.14f,-90);
            Add(corner,"Stool",0,0,-.94f,.69f);
            Add(corner,"Lamp",.98f,0,.93f,1.73f);
            Add(corner,"Plant",-.96f,0,.91f,.85f);
            Add(corner,"BookCaseBooks",1.04f,0,-.88f,1.8f);
            var bc=corner.gameObject.AddComponent<BoxCollider>();bc.center=P(0,.47f,0);bc.size=P(2.14f,.94f,2.14f);
        }
    }
}
