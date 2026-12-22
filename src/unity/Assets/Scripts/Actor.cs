using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Actor
    {
        public readonly int id;
        internal string netName23;
        public string name=>netName23??(id==0?"YOU":Roster.Names[model.Look]);
        internal int MatchSlot=>id==0?0:id+2;
        public readonly CharacterController body;
        public HeroModel model;
        public RivalBrain brain;
        public Vector3 Pos=>body.transform.position;
        public Vector3 Eye=>Pos+Vector3.up*1.58f;
        public bool alive, armed;
        public int drinks, eliminations, weapon, weapons;
        public float bombCD;
        public bool Overdrive => heat>=90 && alive;
        public float PowerScale => Overdrive ? 1.35f : heat>=80 && alive ? 1.2f : 1f;
        public float SpeedScale => (Overdrive ? 1.10f : 1f)*weaponMove;
        public bool Owns(int w) => (weapons & (1<<w))!=0;
        public float heat, shot, sip, dash, cooldown, hit, pace, yaw, pitch, trigger;
        float speedY;
        public Vector3 dashDirection;
        public Actor(int index,Transform parent)
        {
            id=index;
            var t=Art.Group(parent,id==0?"YOU":Roster.Names[MatchSlot]);
            t.gameObject.layer=8;
            body=t.gameObject.AddComponent<CharacterController>();
            body.height=1.8f; body.center=Vector3.up*.9f; body.radius=.32f;
            body.skinWidth=.023f; body.stepOffset=.26f; body.slopeLimit=52;
            body.minMoveDistance=0;
            model=new HeroModel(t,MatchSlot,false);
            Art.Layer(model.Root,10);
        }
        public void Spawn(Vector3 at)
        {
            body.enabled=false;
            body.transform.position=at+Vector3.up*.04f;
            body.transform.rotation=Quaternion.identity;
            model.Root.gameObject.SetActive(true);
            body.enabled=true;
            alive=true; armed=false; heat=36.5f;
            drinks=eliminations=weapons=weapon=0; bombCD=0; model.Equip(0);
            shot=sip=dash=cooldown=hit=pace=trigger=speedY=yaw=pitch=0;
            ResetMotion();ClearAmmo();model.Drive(this);
            if(id>0) brain=new RivalBrain(id);
        }
        public void Animate(float time,float dt)
        {
            model.Drive(this);model.Equip(weapon);
            model.Pose(time,dt,pace,armed,shot,sip,dash,pitch,heat);
        }
    }

    public sealed class Loot
    {
        public Vector3 pos;
        public bool gun,available;
        public int weapon,id,rank;
        public readonly int initial;
        public Transform root,display;
        Transform model;
        MeshRenderer hoop;
        public float refresh;
        public Loot(Transform parent,Vector3 at,int weapon)
        {
            pos=at;gun=weapon!=0;this.weapon=initial=weapon;
            root=Art.Group(parent,gun?"Weapon cache":"Iced lime",at);
            var pad=Art.Group(root,"Pad");
            for(int i=0;i<20;i++)
            {
                float a=i*Mathf.PI/10;
                float size=i%5==0?.14f:.054f;
                Art.Box(pad,"Inlay",new Vector3(.55f*Mathf.Sin(a),.031f,.55f*Mathf.Cos(a)),
                    new Vector3(.146f,.027f,size),gun?"FFFFFF":"16DAD3",false,new Vector3(0,a*Mathf.Rad2Deg,0));
            }
            Art.Batch(pad);
            hoop=pad.GetComponentInChildren<MeshRenderer>();
            foreach(var r in pad.GetComponentsInChildren<MeshRenderer>())if(r.enabled)hoop=r;
            display=Art.Group(root,"Hover");
            if(!gun)Cup(display);
            Art.Layer(root,10);
            Reset();
        }
        public void Stock(int number,int quality)
        {
            if(id==number&&rank==quality&&model)return;
            id=number;rank=quality;weapon=Arsenal.Style(id);
            if(model){model.gameObject.SetActive(false);Object.Destroy(model.gameObject);}
            hoop.sharedMaterial=Art.Paint(Arsenal.ColorCode(rank));
            model=ArsenalArt.Spawn(display,id,rank);
            model.localScale*=weapon==4?1.34f:.85f;
            model.localPosition=weapon==4?Vector3.zero:new Vector3(-.22f,.02f,0);
            model.localRotation=Quaternion.Euler(0,90,10);
            Art.Layer(model,10);
        }
        public static void Cup(Transform t)
        {
            Art.Cylinder(t,"Lime soda",Vector3.zero,new Vector3(.32f,.51f,.32f),"05C0BE");
            Art.Cylinder(t,"Cold brew",new Vector3(0,-.06f,0),new Vector3(.323f,.22f,.323f),"07738F");
            Art.Cylinder(t,"Ice",new Vector3(0,.26f,0),new Vector3(.36f,.05f,.36f),"FAFADA");
            Art.Cylinder(t,"Straw",new Vector3(.045f,.41f,0),new Vector3(.038f,.39f,.038f),"FC452C",false,new Vector3(0,0,-14));
            for(int i=0;i<3;i++) Art.Box(t,"Chill",new Vector3(0,-.06f,-.165f),new Vector3(.14f,.023f,.012f),"FFFACA",false,new Vector3(0,0,60*i));
            Vector3 lime=new Vector3(-.13f,.24f,-.08f);
            Art.Cylinder(t,"Rind",lime,new Vector3(.214f,.034f,.214f),"57A62C",false,Vector3.right*90);
            Art.Cylinder(t,"Citrus",lime-Vector3.forward*.012f,new Vector3(.17f,.036f,.17f),"E3F550",false,Vector3.right*90);
            Art.Batch(t);
        }
        public void Reset(){available=true; refresh=0; root.gameObject.SetActive(true); Update(0);}
        public void Update(float time)
        {
            if(!available)
            {
                if(time>=refresh)
                {
                    if(gun)Stock(id,Mathf.Min(rank+1,4));
                    Reset();
                }
                return;
            }
            display.localPosition=Vector3.up*((gun?.95f:.76f)+.065f*Mathf.Sin(time*3.7f+pos.x));
            display.localRotation=Quaternion.Euler(0,Mathf.Sin(time*1.85f+pos.z)*29f,gun?-12:-5);
        }
        public void Take(float elapsed){available=false;refresh=elapsed+(gun?68f:23f);root.gameObject.SetActive(false);}
    }
}
