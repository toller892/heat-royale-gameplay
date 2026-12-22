using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        enum CoverKind { Crate, Produce, Pane }
        sealed class Cover
        {
            internal Transform root;
            internal BoxCollider box;
            internal CoverKind kind;
            internal float life,full;
            internal Vector3 center;
            internal Transform stock;
            internal readonly List<BoxCollider> proxies=new List<BoxCollider>(2);
            internal readonly Transform[] scars=new Transform[2];
        }
        readonly List<Cover> covers=new List<Cover>(28);
        readonly Dictionary<Collider,Cover> coverByCollider=new Dictionary<Collider,Cover>();
        readonly Cover[] queuedBreaks=new Cover[64];
        readonly Vector3[] queuedPoints=new Vector3[64];
        readonly Cover[] examples=new Cover[3];
        Cover coverAim;
        int coverDrill=-1;
        Material windowMaterial;
        Mesh crateMesh;

        Cover RegisterCover(Transform root,CoverKind kind,float hp)
        {
            var stone=new Cover{root=root,kind=kind,life=hp,full=hp};
            foreach(var c in root.GetComponentsInChildren<BoxCollider>())
            {
                if(!stone.box)stone.box=c;
                coverByCollider[c]=stone;
            }
            stone.center=stone.box.transform.TransformPoint(stone.box.center);
            covers.Add(stone);
            return stone;
        }
        void BuildCover(Transform[] stands)
        {
            foreach(var table in stands)
            {
                Art.Batch(table);
                var stand=RegisterCover(table,CoverKind.Produce,20);
                stand.stock=table.Find("Produce");
                if(stand.center.x>0)examples[1]=stand;
            }
            // Individually batched slatted shipping crates. A single shared
            // mesh for the whole market; no invisible collider survives a hit.
            foreach(int side in new[]{-1,1})
            {
                examples[0]=Crate(side*7.35f,-5.12f,side*9);
                Crate(side*12.8f,3.8f,-side*14);
                Crate(side*6.6f,16.8f,side*7);
                Crate(side*17.8f,-14.4f,-side*7);
                Crate(side*24.8f,10.3f,side*17);
                Crate(side*12.2f,-23.8f,side*19);
            }
            windowMaterial=new Material(Resources.Load<Shader>("SugarGlass"));
            foreach(int side in new[]{-1,1})
            {
                // The central front/back arches stay open for the stair route.
                foreach(float x in new[]{-5f,5f})Glaze(new Vector3(x,5.417f,6.5f+6.5f*side),3.257f,0);
                foreach(float z in new[]{2.4f,6.5f,10.6f})
                {
                    var pane=Glaze(new Vector3(side*8,5.417f,z),2.79f,90);
                    if(z==6.5f && side>0)examples[2]=pane;
                }
            }
            Debug.Log("MARKET COVER "+covers.Count+" breakables");
        }
        Cover Glaze(Vector3 pos,float width,float yaw)
        {
            var root=Art.Group(decor,"Gallery glass",pos);
            root.localRotation=Quaternion.Euler(0,yaw,0);
            root.gameObject.layer=GlassLayer;
            var collider=root.gameObject.AddComponent<BoxCollider>();
            collider.size=new Vector3(width,2.09f,.04f);
            var face=GameObject.CreatePrimitive(PrimitiveType.Quad);
            DestroyImmediate(face.GetComponent<Collider>());
            face.transform.SetParent(root,false);face.transform.localScale=new Vector3(width,2.09f,1);
            face.layer=GlassLayer;
            var r=face.GetComponent<MeshRenderer>();
            r.shadowCastingMode=ShadowCastingMode.Off;r.sharedMaterial=windowMaterial;
            return RegisterCover(root,CoverKind.Pane,6);
        }
        Cover Crate(float x,float z,float yawAngle)
        {
            var root=Art.Group(decor,"Market crate",new Vector3(x,.735f,z));
            root.localEulerAngles=new Vector3(0,yawAngle,0);
            var col=root.gameObject.AddComponent<BoxCollider>();col.size=new Vector3(1.52f,1.47f,1.52f);
            if(crateMesh==null)
            {
                var group=Art.Group(root,"Cut timber");
                void Board(Vector3 at,Vector3 size,string color,float angle=0) =>
                    Art.Box(group,"Slat",at,size,color,false,new Vector3(0,0,angle));
                Board(Vector3.zero,new Vector3(1.36f,1.40f,1.36f),"663336");
                for(int k=0;k<4;k++)
                {
                    var side=Art.Group(group,"Crate face");
                    side.localEulerAngles=Vector3.up*(90*k);
                    var parent=group;group=side;
                    for(int j=0;j<5;j++)
                    {
                        Board(new Vector3(0,(j-2)*.247f,-.686f),new Vector3(1.39f,.233f,.057f),j%2==0?"CA6D32":"E48940");
                        Board(new Vector3(.19f*(j%3-1),.247f*(j-2)+.053f,-.718f),new Vector3(.46f+.08f*j,.016f,.009f),"B95F34");
                    }
                    foreach(int sign in new[]{-1,1})
                    {
                        Board(new Vector3(.637f*sign,0,-.698f),new Vector3(.154f,1.47f,.095f),"FFC05B");
                        Board(new Vector3(0,sign*.65f,-.716f),new Vector3(1.50f,.155f,.084f),"FCAF48");
                        foreach(int y in new[]{-1,1})
                        {
                            Board(new Vector3(.638f*sign,y*.647f,-.763f),new Vector3(.205f,.167f,.027f),"844037");
                            Board(new Vector3(.638f*sign,y*.648f,-.782f),new Vector3(.062f,.062f,.02f),"FFE392",45);
                        }
                    }
                    Board(new Vector3(0,0,-.735f),new Vector3(1.62f,.158f,.065f),"FFBD5D",k%2==0?45:-45);
                    Board(new Vector3(0,0,-.773f),new Vector3(.507f,.507f,.049f),"773333",45);
                    Board(new Vector3(0,0,-.803f),new Vector3(.44f,.44f,.023f),"FFDF61",45);
                    Board(new Vector3(.008f,.077f,-.824f),new Vector3(.11f,.238f,.021f),"98282A",-16);
                    Board(new Vector3(-.019f,-.123f,-.824f),new Vector3(.086f,.086f,.02f),"98282A",45);
                    group=parent;
                }
                for(int j=-2;j<=2;j++)Board(new Vector3(.275f*j,.706f,0),new Vector3(.264f,.048f,1.393f),j%2==0?"E39442":"FFB14D");
                Art.Batch(group);
                crateMesh=group.GetChild(group.childCount-1).GetComponent<MeshFilter>().sharedMesh;
                group.gameObject.SetActive(false);
                Destroy(group.gameObject);
            }
            root.gameObject.AddComponent<MeshFilter>().sharedMesh=crateMesh;
            root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Art.VertexPaint;
            return RegisterCover(root,CoverKind.Crate,24);
        }

        void ResetCover()
        {
            foreach(var c in covers)
            {
                c.life=c.full;
                c.root.gameObject.SetActive(true);
                foreach(var p in c.proxies)p.enabled=true;
                foreach(var crack in c.scars)if(crack)crack.gameObject.SetActive(false);
            }
            coverAim=null;coverDrill=-1;ClearShards();
        }
        // Leave dark splinters that survive until this piece of cover breaks.
        void Scar(Cover cover,Vector3 hit,Vector3 incoming)
        {
            int i=cover.life>cover.full*.5f?0:1;
            var scar=cover.scars[i];
            if(!scar)
            {
                scar=cover.scars[i]=Art.Group(cover.root,"Split");
                for(int k=0;k<6;k++)
                {
                    float spin=k*60+17+i*29;
                    var axis=Quaternion.Euler(0,0,spin);
                    var length=.125f+.04f*((k+2*i)%3);
                    Art.Box(scar,"Grain",axis*Vector3.up*(length*.46f),new Vector3(.033f,length,.015f),"472839",false,Vector3.forward*spin);
                    Art.Box(scar,"Chip",axis*new Vector3(.02f,length+.03f,0),new Vector3(.018f,.088f,.015f),"6D321C",false,Vector3.forward*(spin-34));
                }
                Art.Batch(scar);
            }
            Vector3 normal=-incoming;
            if(Physics.Raycast(hit-incoming*.36f,incoming,out var mark,.58f,Arena) &&
               coverByCollider.TryGetValue(mark.collider,out var found)&&found==cover)normal=mark.normal;
            scar.SetPositionAndRotation(hit+normal*.078f,Quaternion.LookRotation(normal));
            scar.gameObject.SetActive(true);
        }

        void HitCover(Cover c,Vector3 point,Vector3 direction,float power,Actor owner)
        {
            if(c.life<=0)return;
            c.life=Mathf.Max(0,c.life-power);
            if(c.life>0)
            {
                Scar(c,point,direction);
                if(owner==hero)coverAim=c;
                return;
            }
            PrepareFalls();
            c.root.gameObject.SetActive(false);
            foreach(var p in c.proxies)p.enabled=false;
            if(coverAim==c)coverAim=null;
            BreakApart(c,point,direction);
            fx.BreakSound(point,c.kind==CoverKind.Pane,c.kind==CoverKind.Produce);
            if(owner==hero && practice)
                Tell("COVER DOWN     /     B    NEXT","掩体已破坏     ·     B  下一项");
        }
        // Check visibility for the entire wave before taking away any cover.
        void BreakWave(Vector3 origin,float radius,Actor source,Vector3 cone)
        {
            int n=0;
            bool fan=cone!=Vector3.zero;
            foreach(var c in covers)
            {
                if(c.life<=0||(c.center-origin).sqrMagnitude>(radius+2)*(radius+2))continue;
                var target=c.box.ClosestPoint(origin);
                var diff=target-origin;
                if(diff.sqrMagnitude>radius*radius)continue;
                if(fan && Vector3.Dot(diff.normalized,cone)<.91f && Vector3.Dot((c.center-origin).normalized,cone)<.91f)continue;
                if(Physics.Linecast(origin,target,out var hit,Arena) &&
                    (!coverByCollider.TryGetValue(hit.collider,out var obstacle)||obstacle!=c))continue;
                queuedPoints[n]=target;queuedBreaks[n++]=c;
            }
            for(int k=0;k<n;k++)
            {
                var point=queuedPoints[k];
                Vector3 d=point-origin;
                float strength=fan?16*source.PowerScale:Mathf.Lerp(34,8,Mathf.InverseLerp(radius*.48f,radius,d.magnitude));
                HitCover(queuedBreaks[k],point,d.sqrMagnitude>.0001f?d.normalized:Vector3.up,strength,source);
            }
        }
        void FanCover(Ray ray,Actor owner)=>BreakWave(ray.origin,12f,owner,ray.direction);
        void BlastCover(Vector3 at,float radius,Actor who)=>BreakWave(at,radius,who,Vector3.zero);

        void DrawCoverMeter(float x,float y)
        {
            if(coverAim==null||!hero.armed||coverAim.life<=0)return;
            var c=coverAim;
            float d=(hero.Eye-c.center).magnitude;
            if(d>32)return;
            string label=c.kind==CoverKind.Crate?T("CRATE","木箱"):c.kind==CoverKind.Pane?T("GLASS","玻璃"):T("FRUIT STAND","水果摊");
            Tile(x-69,y+28,138,35,Op(ink,.84f),10);
            Text(x-68,y+27,136,24,label,14,snow);
            Tile(x-55,y+52,110,5,Art.Tint("425677"),2);
            Tile(x-55,y+52,110*c.life/c.full,5,c.kind==CoverKind.Pane?aqua:gold,2);
        }
        void CoverPractice()
        {
            int drill=(coverDrill+1)%examples.Length;
            Range();coverDrill=drill;
            var target=examples[drill];
            Vector3 pos=drill==0?new Vector3(6.7f,0,-10.8f):drill==1?new Vector3(4.6f,0,-7.75f):new Vector3(3.61f,3.6f,6.5f);
            hero.Spawn(pos);
            for(int i=1;i<=4;i++)ArmSlot(hero,i,80+i,1,true);
            var diff=target.center-hero.Eye;
            float distance=new Vector2(diff.x,diff.z).magnitude;
            yaw=Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg-(fps?0:Mathf.Asin(.76f/distance)*Mathf.Rad2Deg);
            pitch=Mathf.Atan2(diff.y-(fps?0:.36f),distance)*Mathf.Rad2Deg;
            hero.yaw=yaw;hero.pitch=pitch;stairY=hero.Eye.y;
            hero.body.transform.rotation=Quaternion.Euler(0,yaw,0);
            Physics.SyncTransforms();
            hero.Animate(0,Frame);arms.Drive(hero);arms.Equip(hero.weapon);
            RefreshView();CameraPose(Frame);
            Tell("FIRE   /   BREAK THE COVER","按住左键打碎掩体");
        }
    }
}
