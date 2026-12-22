using UnityEngine;
using System.Collections.Generic;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        sealed class Delivery
        {
            internal Transform root,crate,parachute;
            internal Vector3 pos;
            internal bool grounded,loose;
            internal int mythic;
            internal Transform prize;
            internal bool Live=>cores>0||mythic!=0;
            internal int cores;
            internal float time;
        }
        readonly List<Delivery> crates=new List<Delivery>();
        int dispatched;
        float nextDrop,dispatchBanner;
        Vector3 priorDrop;
        Material lightColumn,mythBeam;
        const int Waves=10;
        const float FirstDrop=6f,Cadence=26f,FallTime=3.75f;
        readonly int[] mythDeck={85,86,87,88,89};
        readonly List<Vector3> pads09=new List<Vector3>();
        int lastMythic;
        Delivery nearMyth,trialDrop;
        void BuildBench(Vector3 p)
        {
            var station=Art.Group(workshops,"Mod station",p);
            var t=Art.Group(station,"Turquoise tool chest");
            // Stacked roller cabinet, brass corner guards, checkered light bar.
            const string sea="099A9C",dark="112A46",mint="51FFDA",ivory="FFF1C5";
            void Slab(float y,float x,float z,float h,string paint)
            {Art.Box(t,"Case",new Vector3(0,y,0),new Vector3(x,h,z),paint);}
            Slab(.073f,1.23f,.76f,.146f,dark);Slab(.43f,1.16f,.7f,.64f,sea);
            Slab(.75f,1.35f,.84f,.115f,dark);Slab(.82f,1.33f,.82f,.04f,mint);
            Slab(.86f,1.12f,.71f,.058f,dark);
            for(int j=-1;j<=1;j+=2)
            {
                for(int i=0;i<3;i++)
                {
                    var pos=new Vector3(0,.24f+i*.172f,j*.362f);
                    Art.Box(t,"Drawer",pos,new Vector3(.84f,.135f,.025f),i==2?"F3A332":dark);
                    Art.Box(t,"Brass",pos+Vector3.forward*(j*.02f),new Vector3(.41f,.029f,.034f),ivory);
                }
                for(int h=-1;h<=1;h+=2)
                    Art.Box(t,"Corner",new Vector3(h*.531f,.41f,j*.327f),new Vector3(.101f,.569f,.109f),ivory);
                for(int i=0;i<4;i++)
                    Art.Box(t,"Vent",new Vector3(j*.586f,.291f+i*.09f,0),new Vector3(.025f,.046f,.38f),dark);
                Art.Cylinder(t,"Focusing coil",new Vector3(.51f*j,.957f,0),new Vector3(.105f,.125f,.105f),mint);
            }
            Art.Cylinder(t,"Projector",new Vector3(0,.914f,0),new Vector3(.59f,.052f,.59f),sea);
            Art.Cylinder(t,"Lens",new Vector3(0,.943f,0),new Vector3(.423f,.031f,.423f),mint);
            Art.Batch(t);
            var sign=Art.Group(station,"Upgrade",Vector3.up*1.404f);
            forgeMarks.Add(sign);
            Art.Box(sign,"Diamond",Vector3.zero,new Vector3(.441f,.441f,.095f),dark,false,new Vector3(0,0,45));
            for(int side=-1;side<=1;side+=2)
                for(int i=0;i<2;i++)
                    Art.Box(sign,"Arrow",new Vector3(.083f*side,.044f-i*.123f,0),new Vector3(.23f,.065f,.113f),mint,false,new Vector3(0,0,-36*side));
            Art.Batch(sign);
        }
        void InitDeliveries()
        {
            lightColumn=new Material(Resources.Load<Shader>("DropBeacon"));
            mythBeam=new Material(lightColumn);
            mythBeam.SetColor("_Signal",new Color(1f,.14f,.56f));
            for(int i=0;i<Waves;i++)crates.Add(CreateDelivery(false));
            for(int i=0;i<Arsenal.Total-Arsenal.Count;i++)crates.Add(CreateDelivery(false,true));
        }
        Delivery CreateDelivery(bool loose,bool myth=false)
        {
            var d=new Delivery{loose=loose,root=Art.Group(transform,loose?"Recovered core":"Solar drop")};
            d.crate=Art.Group(d.root,"Sun chest");
            var c=d.crate;
            string edge=myth?"FF529C":"FFD339",skin=myth?"6537C0":"F6871B",shine=myth?"FFDCFF":"FFFCA2";
            if(loose)
            {
                Art.Box(c,"Prism",Vector3.zero,Vector3.one*.42f,"FF9911",false,new Vector3(35,45,0));
                for(int j=-1;j<=1;j+=2)
                    Art.Box(c,"Light",Vector3.forward*.217f*j,new Vector3(.243f,.243f,.06f),"FFFFB0",false,new Vector3(0,0,45));
            }
            else
            {
                Art.Box(c,"Cargo",Vector3.up*.49f,new Vector3(1.24f,.906f,.89f),skin);
                Art.Box(c,"Rim",Vector3.up*.65f,new Vector3(1.28f,.115f,.94f),"36243C");
                Art.Box(c,"Lid",Vector3.up*.88f,new Vector3(1.33f,.223f,1),edge);
                Art.Box(c,"Seam",Vector3.up*.741f,new Vector3(1.31f,.066f,.98f),shine);
                for(int i=-1;i<=1;i+=2)
                {
                    Art.Box(c,"Harness",new Vector3(.44f*i,.534f,0),new Vector3(.135f,.98f,1.03f),"28243B");
                    Art.Box(c,"Lock",new Vector3(0,.52f,.496f*i),new Vector3(.39f,.39f,.08f),"752A39",false,new Vector3(0,0,45));
                    Art.Box(c,"Gem",new Vector3(0,.52f,.539f*i),new Vector3(.256f,.256f,.05f),myth?"FF90CB":"FFF586",false,new Vector3(0,0,45));
                }
                var chute=d.parachute=Art.Group(d.root,"Marigold canopy");
                for(int i=0;i<10;i++)
                {
                    float a=Mathf.PI*i*.2f;
                    var spoke=new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));
                    Art.Ball(chute,"Silk",spoke*1.06f+Vector3.up*4.18f,new Vector3(1.072f,.97f,1.92f),i%2==0?(myth?"9926E4":"FF5727"):(myth?"FF6799":"FFCD29"),false,new Vector3(25,i*36,0));
                    Art.Cylinder(chute,"Rigging",spoke*1.071f+Vector3.up*2.29f,new Vector3(.017f,3.34f,.017f),"FFF0AA",false,new Vector3(24,i*36,0));
                }
                Art.Ball(chute,"Crown",Vector3.up*4.57f,new Vector3(2.2f,.66f,2.2f),"FFF5BF");
                Art.Batch(chute);
            }
            if(myth)
            {
                for(int j=-1;j<=1;j+=2)for(int i=-1;i<=1;i+=2)
                {
                    Art.Box(c,"Wing",new Vector3(i*.535f,.61f,j*.515f),new Vector3(.1f,.61f,.065f),edge,false,new Vector3(0,0,-18*i));
                    Art.Box(c,"Star",new Vector3(i*.26f,.48f,j*.524f),new Vector3(.098f,.098f,.06f),shine,false,new Vector3(0,0,45));
                }
            }
            Art.Batch(c);
            var beam=Art.Cylinder(d.root,"Solar signal",Vector3.up*(loose?2.9f:18f),new Vector3(loose?.46f:1.63f,loose?5.8f:36f,loose?.46f:1.63f),"FFE34B");
            var renderer=beam.GetComponent<MeshRenderer>();renderer.sharedMaterial=myth?mythBeam:lightColumn;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            Art.Layer(d.root,10);
            d.root.gameObject.SetActive(false);
            return d;
        }
        void ResetDeliveries()
        {
            dispatched=lastMythic=0;nextDrop=FirstDrop;dispatchBanner=0;
            nearMyth=trialDrop=null;priorDrop=Vector3.down*100;
            for(int i=mythDeck.Length-1;i>0;i--)
            {
                int j=deals.Next(i+1);
                (mythDeck[i],mythDeck[j])=(mythDeck[j],mythDeck[i]);
            }
            foreach(var d in crates){d.cores=d.mythic=0;d.root.gameObject.SetActive(false);}
            foreach(var bot in team)if(bot.brain!=null)bot.brain.SupplyObjective=null;
        }
        void Deploy(Delivery d,Vector3 p,int count)
        {
            d.time=clock;d.pos=p;d.cores=count;d.grounded=d.loose;
            d.root.position=p;
            if(d.parachute)d.parachute.gameObject.SetActive(true);
            d.crate.localPosition=Vector3.up*(d.loose?.88f:24);
            if(d.parachute)d.parachute.localPosition=d.crate.localPosition;
            d.root.gameObject.SetActive(true);
        }
        void DropCores(Actor a)
        {
            if(a==hero)StopUpgrade();
            if(practice||a.cores==0)return;
            var point=a.Pos;
            if(Physics.Raycast(point+Vector3.up*.25f,Vector3.down,out var hit,14,Arena))point=hit.point;
            var loose=crates.Find(c=>c.loose&&c.cores==0);
            if(loose==null){loose=CreateDelivery(true);crates.Add(loose);}
            Deploy(loose,point,a.cores);a.cores=0;
        }
        // Reuse the route graph, clear the rigging and exclude busy pickup pads.
        void IndexLandings()
        {
            pads09.Clear();Physics.SyncTransforms();
            if(shoal18){IndexShoal18();return;}
            if(island16){IndexIsland16();return;}
            if(!melaka13)foreach(var p in DistrictDrops)pads09.Add(p);
            for(int x=-54;x<=54;x+=6)
            for(int z=-54;z<=54;z+=6)
            {
                var p=new Vector3(x,0,z);
                if((melaka13?Mathf.Abs(z)<8:Climate.Inside(p))||Physics.CheckCapsule(p+Vector3.up*.9f,p+Vector3.up*26,.85f,Arena)||
                    !Physics.Raycast(p+Vector3.up*.14f,Vector3.down,.25f,Arena)||
                    !RivalRoute.DistrictRoute(p))continue;
                bool clear=true;
                foreach(var b in DistrictBenches)if((p-b).sqrMagnitude<13){clear=false;break;}
                if(clear)foreach(var l in items)if((p-l.pos).sqrMagnitude<5){clear=false;break;}
                if(clear)pads09.Add(p);
            }
        }
        Vector3 Landing(bool special)
        {
            if(pads09.Count==0)IndexLandings();
            Vector3 selected=default;
            float best=float.NegativeInfinity;
            foreach(var p in pads09)
            {
                if(Climate.Outside(p))continue;
                // Keep Dutch Square clear until its announced mythic drop.
                if(melaka13&&dispatched<4&&(p-new Vector3(0,0,17)).sqrMagnitude<36)continue;
                bool occupied=false;
                foreach(var d in crates)
                    if(d.Live&&(d.pos-p).sqrMagnitude<36){occupied=true;break;}
                if(occupied)continue;
                var dir=p-hero.Pos;
                float distance=dir.magnitude;
                float desired=special?(dispatched==0?13:19):(dispatched%2==0?38:21);
                float score=deals.Next(9)-Mathf.Abs(distance-desired);
                if(special&&dispatched==0)
                {
                    score+=10*Vector3.Dot(dir.normalized,hero.body.transform.forward);
                    if(Physics.Linecast(hero.Eye,p+Vector3.up*1.1f,Arena))score-=14;
                }
                if(RivalRoute.Flat(p-weather.nextCenter).magnitude>weather.nextRadius-1)score-=115;
                if((p-priorDrop).sqrMagnitude<120)score-=20;
                foreach(var box in drops.points)if((box.pos-p).sqrMagnitude<5){score-=32;break;}
                if(score>best){best=score;selected=p;}
            }
            if(float.IsNegativeInfinity(best))
            {
                // Extremely crowded endgame. Pick the closest valid landing to the centre.
                foreach(var p in pads09)
                {
                    float score=-(p-Climate.Center).sqrMagnitude;
                    if(score>best){best=score;selected=p;}
                }
            }
            priorDrop=selected;
            return selected;
        }
        void SendMyth(Delivery d,Vector3 p,int id)
        {
            Deploy(d,p,0);d.mythic=id;
            if(!d.prize)d.prize=ArsenalArt.Spawn(d.root,id,6);
            else ArsenalArt.Assign(d.prize,id,6);
            d.prize.gameObject.SetActive(false);
            d.prize.localScale=Vector3.one*.71f;
        }
        void Dispatch()
        {
            if(dispatched>=Waves)return;
            lastMythic=0;
            // The extra second-wave drop leaves all five existing shipments intact.
            if(dispatched==5){
                lastMythic=Arsenal.Oracle;
                SendMyth(crates[Waves+mythDeck.Length+2],Landing(true),lastMythic);
            }
            else if(dispatched==3){
                lastMythic=Arsenal.Solar;
                SendMyth(crates[Waves+mythDeck.Length+1],Landing(true),lastMythic);
            }
            else if(dispatched==1){
                lastMythic=Arsenal.Keris;
                SendMyth(crates[Waves+mythDeck.Length],Landing(true),lastMythic);
            }
            else if((dispatched&1)==0)
            {
                int index=dispatched/2;
                lastMythic=mythDeck[index];
                var cargo=crates[Waves+index];
                if(shoal18&&index==0){priorDrop=Semporna18.Prize;SendMyth(cargo,priorDrop,lastMythic);}
                else if(island16&&index==0){priorDrop=IslandRoute16.Prize;SendMyth(cargo,priorDrop,lastMythic);}
                else if(melaka13&&(index==0||index==2))
                {
                    int dock=index/2;
                    ferryBox13[dock]=cargo;
                    priorDrop=FerryPoint13(dock);
                    SendMyth(cargo,priorDrop,lastMythic);
                }
                else if(melaka13&&index==1)
                {
                    priorDrop=new Vector3(0,0,17);
                    SendMyth(cargo,priorDrop,lastMythic);
                }
                else SendMyth(cargo,Landing(true),lastMythic);
            }
            Deploy(crates[dispatched],Landing(false),1);
            dispatchBanner=clock+3;dispatched++;
            nextDrop=dispatched<Waves?FirstDrop+Cadence*dispatched:float.PositiveInfinity;
            fx.DropCue(lastMythic>0,false);
        }
        void PracticeCrate(int id)
        {
            // Practice still uses a real crate. Nothing carries into a match.
            Range();
            trialDrop=crates[Waves];
            SendMyth(trialDrop,new Vector3(-1.11f,0,-9.83f),id);
            trialDrop.time=clock-FallTime+1.4f;
            fx.DropCue(true,false);
            Tell("MYTHIC CRATE   /   E TO OPEN","粉色神话箱降落后按 E 开箱");
        }
        int MythSlot(Actor a,int id)
        {
            int held=a.FindWeapon(id);
            if(held!=0)return held;
            int slot=a.FreeSlot(id);
            if(slot!=0)return slot;
            if((a==hero||Human23(a))&&(a.IsGun||a.IsMelee))return a.weapon;
            int lowest=1;
            for(int s=2;s<=3;s++)if(a.Grade(s)<a.Grade(lowest))lowest=s;
            return lowest;
        }
        bool ClaimMythic(Delivery d,Actor a)
        {
            if(!d.grounded||!a.alive||d.mythic==0||!OnDeliveryDeck13(d,a)||(a.Pos-d.pos).sqrMagnitude>2.35f*2.35f||
                Physics.Linecast(a.Pos+Vector3.up*.88f,d.pos+Vector3.up*.76f,Arena))return false;
            int id=d.mythic,w=MythSlot(a,id);
            if(a==hero){StopUpgrade();ClearSight();quickLob=false;nearMyth=null;scrapElapsed=0;}
            if(a.Owns(w)&&a.WeaponId(w)!=id)a.parts+=Arsenal.Salvage(a.Grade(w));
            ArmSlot(a,w,id,6,true);a.Select(w);
            d.mythic=0;d.root.gameObject.SetActive(false);
            if(a==hero)
            {
                fx.DropCue(true,true);
                ArsenalFX.Awaken(d.pos+Vector3.up*1.38f,id,6);
                Tell("MYTHIC   /   "+NameOf(id),"神话已装备   ·   "+NameOf(id));
            }
            else Tell(a.name+"    /    "+NameOf(id),a.name+" 夺得神话武器 "+NameOf(id));
            return true;
        }
        void LandCrate(Delivery d)
        {
            d.grounded=true;
            d.crate.localPosition=Vector3.zero;
            d.parachute.gameObject.SetActive(false);
            if(d.mythic!=0)d.prize.gameObject.SetActive(true);
            fx.Sound(18,d.pos,true);
        }
        void UpdateDeliveries()
        {
            nearMyth=null;
            if(practice&&trialDrop==null)return;
            bool guest=Guest23;
            if(!guest&&!practice&&clock>=nextDrop)Dispatch();
            foreach(var d in crates)
            {
                if(!d.Live)continue;
                float age=clock-d.time;
                if(!d.grounded)
                {
                    float h=24*Mathf.Max(0,1-age/FallTime);
                    d.parachute.localPosition=d.crate.localPosition=Vector3.up*h;
                    d.parachute.localRotation=Quaternion.Euler(0,age*38,Mathf.Sin(age*3)*3);
                    if(h>.001f||guest)continue;
                    LandCrate(d);
                }
                if(d.mythic!=0)
                {
                    d.prize.localPosition=Vector3.up*(1.57f+.09f*Mathf.Sin(age*3.5f));
                    d.prize.localRotation=Quaternion.Euler(-8,age*50,0);
                    if(hero.alive&&InReach(d.pos,2.35f)&&OnDeliveryDeck13(d,hero)){nearMyth=d;continue;}
                    if(!guest&&!practice&&age>=FallTime+Challenge.Grace)
                        foreach(var a in team)
                        {
                            if(a==hero||Human23(a)||!a.alive||HasMythic(a))continue;
                            if(ClaimMythic(d,a))break;
                        }
                    continue;
                }
                if(d.loose)
                {
                    d.crate.localPosition=Vector3.up*(.83f+.12f*Mathf.Sin(age*3.6f));
                    d.crate.localRotation=Quaternion.Euler(0,clock*80,0);
                }
                if(guest)continue;
                foreach(var a in team)
                {
                    if(!a.alive||(a!=hero&&!Human23(a)&&a.cores>0)||(a.Pos-d.pos).sqrMagnitude>2.68f||
                        Physics.Linecast(a.Pos+Vector3.up*.88f,d.pos+Vector3.up*.76f,Arena))continue;
                    a.cores+=d.cores;
                    if(a==hero)
                    {
                        fx.DropCue(false,true);
                        Tell("CORE   +"+d.cores+"   /   UPGRADE EPIC GEAR","传奇核心 +"+d.cores+"   ·   可将史诗升为传奇");
                    }
                    else if((hero.Pos-d.pos).sqrMagnitude<625)Tell(a.name+" HAS THE CORE",a.name+" 拿到核心，淘汰对手可夺回");
                    d.cores=0;d.root.gameObject.SetActive(false);
                    break;
                }
            }
            if(practice||guest)return;
            foreach(var a in team)
            {
                if(!a.alive||a==hero||Human23(a))continue;
                a.brain.SupplyObjective=null;
                float best=float.MaxValue;
                foreach(var d in crates)
                {
                    if(!d.Live||Climate.Outside(d.pos)||(d.mythic>0?HasMythic(a):a.cores>0))continue;
                    var target=d.pos;
                    if(melaka13&&(d==ferryBox13[0]||d==ferryBox13[1]))
                    {
                        // The route graph only traverses bridges. Contest the
                        // nearest pier briefly, never chase a boat into water.
                        if(clock-d.time>FallTime+9f)continue;
                        target.x=Mathf.Sign(target.x)*(Mathf.Abs(target.x)<14?10:18);
                        target.z=a.Pos.z<0?-6:6;
                    }
                    float dist=(target-a.Pos).sqrMagnitude*(d.mythic>0?.53f:1);
                    if(dist<best){best=dist;a.brain.SupplyObjective=target;}
                }
            }
        }
        static bool HasMythic(Actor a)=>a.Grade(1)==6||a.Grade(2)==6||a.Grade(3)==6;
        void MarkCrate(Delivery d,Vector2 p,float radius)
        {
            if(d.mythic>0)
            {
                var prev=GUI.matrix;Around(p.x,p.y,45);
                float a=radius*.87f;
                Tile(p.x-a-1,p.y-a-1,2*a+2,2*a+2,ink,2);
                Tile(p.x-a,p.y-a,2*a,2*a,Arsenal.Tint(6),2);
                Tile(p.x-a*.38f,p.y-a*.38f,a*.76f,a*.76f,snow,1);
                GUI.matrix=prev;
                return;
            }
            Tile(p.x-radius,p.y-radius,radius*2,radius*2,ink,radius);
            Tile(p.x-radius+1.5f,p.y-radius+1.5f,radius*2-3,radius*2-3,gold,radius);
            Tile(p.x-1,p.y-radius*.49f,2,radius*.98f,ink);
            Tile(p.x-radius*.49f,p.y-1,radius*.98f,2,ink);
        }
        partial void DistrictSignals(float x,float y,float scale)
        {
            foreach(var d in crates)
                if(d.Live)MarkCrate(d,DistrictPin(d.pos,x,y,scale),6.5f+.62f*Mathf.Sin(clock*6));
        }
    }
}
