using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Inventory and salvage exist for exactly one match.
        readonly List<Loot> weaponPads=new List<Loot>();
        readonly List<Transform> forgeMarks=new List<Transform>();
        Transform workshops;
        // Offline, the host and each human guest have independent hold timers.
        // Existing HUD and practice checks always reference the local view.
        sealed class ShopState23
        {
            public Loot target,salvaging;
            public int station=-1,slot,id,rank,origin,salvageId,salvageSlot;
            public float progress,held;
            public bool latched,holdingX;
            public ShopEvent23 cue;
            public byte revision,item,value,grade;
        }
        readonly ShopState23[] shops23={new ShopState23(),new ShopState23(),new ShopState23(),new ShopState23()};
        ShopState23 LocalShop23=>shops23[0];
        Loot nearby{get=>LocalShop23.target;set=>LocalShop23.target=value;}
        int bench=>LocalShop23.station;
        int upgradeSlot{get=>LocalShop23.slot;set=>LocalShop23.slot=value;}
        int scrapId=>LocalShop23.salvageId;
        float upgradeElapsed=>LocalShop23.progress;
        float scrapElapsed{get=>LocalShop23.held;set=>LocalShop23.held=value;}
        const float WorkSeconds=2,SalvageSeconds=.65f;

        void InitWorkshop()
        {
            foreach(var l in items)if(l.gun)weaponPads.Add(l);
            workshops=Art.Group(transform,"Street workshops");
            foreach(var p in DistrictBenches)BuildBench(p);
            Art.Layer(workshops,10);
            InitDeliveries();
        }
        void HideWorkshop()
        {
            workshops.gameObject.SetActive(false);
            ResetDeliveries();
            armoryOpen=false;
            if(showroom)showroom.gameObject.SetActive(false);
        }
        void ResetWorkshop(bool training,bool range)
        {
            for(int i=0;i<shops23.Length;i++)shops23[i]=new ShopState23();
            ResetDeliveries();
            workshops.gameObject.SetActive(true);
            // Keep a full set of 84, shuffled without replacement. Starter runs
            // always have firearms, and the opening pickup always fires directly.
            var rng=training?new System.Random(903):deals;
            var bag=new List<int>(Arsenal.Count);
            for(int i=1;i<=Arsenal.Count;i++)bag.Add(i);
            for(int i=0;i<weaponPads.Count;i++)
            {
                int n;
                if(training)
                {
                    if(i<23)weaponPads[i].Stock(80+weaponPads[i].initial,1);
                    else if(!range&&weaponPads[i].id==0)weaponPads[i].Stock(i-22,1);
                    continue;
                }
                else
                {
                    bool starter=i<16||i>=23&&i<35;
                    int k;
                    do{k=rng.Next(bag.Count);n=bag[k];}
                    while(starter&&(Arsenal.IsThrow(n)||n>=61&&n<=70)||i==0&&Arsenal.Style(n)!=1);
                    bag.RemoveAt(k);
                }
                int draw=rng.Next(100);
                int rank=training||i==0?1:draw<44?1:draw<77?2:draw<94?3:4;
                if(!training&&(!island16||Mathf.Abs(weaponPads[i].pos.x)<40)&&weaponPads[i].pos.y>3)rank=Mathf.Max(3,rank);
                // Training starts with classic loadouts, in regular matches all pads are live.
                weaponPads[i].Stock(n,rank);
            }
        }
        void ArmSlot(Actor a,int slot,int id,int rank,bool fill=false)
        {
            if(a==hero&&slot==a.weapon)ClearSight();
            a.Give(slot,id,rank,fill);
            if(a==hero)arms.SetArsenal(slot,id,rank);
        }
        bool InReach(Vector3 p,float radius)=>InReach23(hero,p,radius);
        bool InReach23(Actor a,Vector3 p,float radius)
        {
            return (a.Pos-p).sqrMagnitude<=radius*radius&&
                !Physics.Linecast(a.Pos+Vector3.up*.9f,p+Vector3.up*.81f,Arena);
        }
        void CollectGear(Actor a)
        {
            bool human=a==hero||Human23(a);
            var shop=human?shops23[a.id]:null;
            foreach(var l in items)
            {
                if(!l.available||(!l.gun&&a.drinks>=2)||(a.Pos-l.pos).sqrMagnitude>1.96f)continue;
                if(!human&&l.gun&&clock<16&&a.armed)continue;
                if(Physics.Linecast(a.Pos+Vector3.up*.78f,l.pos+Vector3.up*.72f,Arena))continue;
                if(!l.gun)
                {
                    a.drinks++;l.Take(clock);
                    if(human)ShopFeedback23(a,ShopEvent23.Drink);
                    continue;
                }
                if(l.id<=0)continue;
                if(human&&(a==hero?!checking&&(!inBattle23||!paused23)&&Input.GetKey(KeyCode.X):shop.holdingX))continue;
                int slot=a.FindWeapon(l.id);
                bool better=slot!=0;
                if(better&&l.rank<=a.Grade(slot))continue;
                if(!better)slot=a.FreeSlot(l.id);
                if(slot==0)continue;
                if(human&&shop.slot!=0)StopUpgrade23(a,shop);
                ArmSlot(a,slot,l.id,l.rank);
                l.Take(clock);
                if(human)ShopFeedback23(a,better?ShopEvent23.Better:ShopEvent23.Pickup,l.id,slot,l.rank);
            }
        }
        void WorkshopFocus()=>FindWorkshop23(hero,LocalShop23);
        void FindWorkshop23(Actor a,ShopState23 shop)
        {
            shop.station=-1;shop.target=null;
            for(int i=0;i<DistrictBenches.Length;i++)
                if(InReach23(a,DistrictBenches[i],2.65f)){shop.station=i;break;}
            if(practice)return;
            float best=2.25f*2.25f;
            foreach(var l in weaponPads)
            {
                if(!l.available)continue;
                float d=(l.pos-a.Pos).sqrMagnitude;
                if(d<best&&InReach23(a,l.pos,2.25f)){best=d;shop.target=l;}
            }
        }
        void SwapNearby()=>SwapWeapon23(hero,LocalShop23);
        void SwapWeapon23(Actor a,ShopState23 shop)
        {
            var l=shop.target;
            if(l==null||!l.available||!InReach23(a,l.pos,2.25f))return;
            int same=a.FindWeapon(l.id);
            if(same!=0&&l.rank<=a.Grade(same)){ShopFeedback23(a,ShopEvent23.Owned);return;}
            int w=same>0?same:a.FreeSlot(l.id);
            if(w==0)w=l.weapon==4?4:(a.IsGun||a.IsMelee)?a.weapon:1;
            int refund=same==0&&a.Owns(w)?Arsenal.Salvage(a.Grade(w)):0;
            a.parts+=refund;
            ArmSlot(a,w,l.id,l.rank);
            a.Select(w);if(a==hero)quickLob=false;
            l.Take(clock);shop.target=null;
            ShopFeedback23(a,ShopEvent23.Swap,l.id,refund);
        }
        void HoldSalvage(bool held,float dt)=>HoldSalvage23(hero,LocalShop23,held,dt);
        void HoldSalvage23(Actor a,ShopState23 shop,bool held,float dt,bool interrupt=false)
        {
            if(!held){shop.latched=false;shop.held=0;shop.salvaging=null;return;}
            if(interrupt){shop.latched=true;shop.held=0;shop.salvaging=null;return;}
            if(shop.latched||shop.slot>0)return;
            int w=a.weapon;
            if(shop.held==0)
            {
                if(shop.target==null&&!a.armed)return;
                shop.salvaging=shop.target;
                shop.salvageId=shop.target!=null?shop.target.id:a.WeaponId(w);shop.salvageSlot=w;
            }
            // Losing sight of an item must never dismantle the held gun.
            var l=shop.salvaging;
            if(l!=shop.target||l!=null&&(!l.available||l.id!=shop.salvageId)||
                l==null&&(w!=shop.salvageSlot||a.WeaponId(w)!=shop.salvageId))
            {shop.latched=true;shop.held=0;return;}
            shop.held+=dt;
            if(shop.held<SalvageSeconds)return;
            int value=Arsenal.Salvage(l!=null?l.rank:a.Grade(w));
            if(l!=null){l.Take(clock);shop.target=null;}
            else
            {
                if(a==hero){ClearSight();quickLob=false;}
                a.RemoveGun(w);
            }
            a.parts+=value;
            shop.held=0;shop.latched=true;shop.salvaging=null;
            ShopFeedback23(a,ShopEvent23.Salvaged,shop.salvageId,value);
        }
        bool CanAfford(int q)=>CanAfford23(hero,q);
        static bool CanAfford23(Actor a,int q)=>q==4?a.cores>0:q>=1&&q<=3&&a.parts>=q;
        void StartUpgrade()=>BeginUpgrade23(hero,LocalShop23);
        void BeginUpgrade23(Actor a,ShopState23 shop)
        {
            if(shop.station<0||shop.slot>0||!a.alive||shop.held>0)return;
            int w=a.weapon;
            if(w==0){ShopFeedback23(a,ShopEvent23.Unarmed);return;}
            int q=a.Grade(w);
            if(q>=5){ShopFeedback23(a,ShopEvent23.Maximum);return;}
            if(!CanAfford23(a,q))
            {
                ShopFeedback23(a,q==4?ShopEvent23.NeedCore:ShopEvent23.NeedParts);
                return;
            }
            if(a.Reloading||a.sip>0||a.dash>0||a==hero&&quickLob)return;
            if(a==hero)ClearSight();
            shop.slot=w;shop.id=a.WeaponId(w);shop.rank=q;
            shop.progress=0;shop.origin=shop.station;
            ShopFeedback23(a,ShopEvent23.Started);
        }
        void StopUpgrade()=>StopUpgrade23(hero,LocalShop23);
        void StopUpgrade23(Actor a,ShopState23 shop)
        {
            if(shop.slot==0)return;
            shop.slot=0;shop.progress=0;
            ShopFeedback23(a,ShopEvent23.Canceled);
        }
        void WorkOnGun(float dt,bool interrupt)=>AdvanceUpgrade23(hero,LocalShop23,dt,interrupt);
        void AdvanceUpgrade23(Actor a,ShopState23 shop,float dt,bool interrupt)
        {
            int w=shop.slot;
            if(w==0)return;
            if(interrupt||!a.alive||shop.station!=shop.origin||a.weapon!=w||a.WeaponId(w)!=shop.id||
                a.Grade(w)!=shop.rank||!CanAfford23(a,shop.rank)||a.Reloading||a.sip>0||a==hero&&(quickLob||aiming))
            {StopUpgrade23(a,shop);return;}
            shop.progress+=dt;
            if(shop.progress<WorkSeconds-.0001f)return;
            if(shop.rank==4)a.cores--;else a.parts-=shop.rank;
            ArmSlot(a,w,shop.id,shop.rank+1);
            shop.slot=0;shop.progress=0;
            ShopFeedback23(a,ShopEvent23.Upgraded,shop.id,0,shop.rank+1);
        }
        void StepWorkshop(float dt,bool fire,bool dash)
        {
            foreach(var mark in forgeMarks)mark.localRotation=Quaternion.Euler(0,clock*72f,0);
            UpdateDeliveries();
            WorkshopFocus();
            bool paused=inBattle23&&paused23;
            if(!checking)
            {
                HoldSalvage23(hero,LocalShop23,!paused&&Input.GetKey(KeyCode.X),dt,fire||dash);
                if(!paused&&(inBattle23?use23:Input.GetKeyDown(KeyCode.E))&&!LocalShop23.latched&&scrapElapsed<=0)
                {
                    if(nearMyth!=null)ClaimMythic(nearMyth,hero);else if(bench>=0)StartUpgrade();else SwapNearby();
                }
            }
            WorkOnGun(dt,paused||fire||dash||hero.jumped);
        }
    }
}
