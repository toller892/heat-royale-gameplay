using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        const int AirSlots23=Waves+Arsenal.Total-Arsenal.Count;
        // Deal the weapon catalogue and the randomly chosen sites once. A
        // fishing gun can relocate a cache later, so snapshots also encode
        // the positions that have changed since this initial deal.
        Vector3[] sites23;

        static Vector3 Site23(BinaryReader r)
        {
            var p=Vec23(r);
            if(!(p.sqrMagnitude<=512f*512f))throw new InvalidDataException("Site");
            return p;
        }

        void WriteSites23(BinaryWriter w)
        {
            sites23=new Vector3[items.Count];
            w.Write((ushort)items.Count);
            for(int i=0;i<items.Count;i++)
            {
                var l=items[i];
                Vec23(w,sites23[i]=l.pos);
                w.Write((byte)(l.gun?l.id:0));
                if(l.gun)w.Write((byte)l.rank);
            }
            w.Write((byte)drops.points.Count);
            foreach(var point in drops.points)Vec23(w,point.pos);
        }

        void ReadSites23(BinaryReader r)
        {
            try
            {
                if(r.ReadUInt16()!=items.Count)throw new InvalidDataException("Cache count");
                sites23=new Vector3[items.Count];
                for(int i=0;i<items.Count;i++)
                {
                    var l=items[i];
                    l.root.position=l.pos=sites23[i]=Site23(r);
                    int id=r.ReadByte();
                    if(!l.gun){if(id!=0)throw new InvalidDataException("Drink");continue;}
                    int rank=r.ReadByte();
                    if(id<1||id>Arsenal.Count||rank<1||rank>4)throw new InvalidDataException("Weapon cache");
                    l.Stock(id,rank);
                }
                int n=r.ReadByte();
                if(n>drops.Capacity23)throw new InvalidDataException("Ammo count");
                drops.Hide();
                for(int i=0;i<n;i++)drops.AppendSite23(Site23(r));
            }
            catch(EndOfStreamException e){throw new InvalidDataException("Incomplete sites",e);}
        }

        void WriteWorld23(BinaryWriter w)
        {
            for(int i=0;i<items.Count;i++)
            {
                var l=items[i];
                bool moved=l.pos!=sites23[i];
                w.Write((byte)((l.gun?l.rank:0)|(l.available?8:0)|(moved?16:0)));
                if(moved)Vec23(w,l.pos);
                if(!l.available)w.Write(l.refresh);
            }
            foreach(var point in drops.points)w.Write(point.available);
            w.Write((byte)dispatched);
            w.Write((byte)lastMythic);
            w.Write((byte)crates.Count);
            foreach(var d in crates)
            {
                if(!d.Live){w.Write((byte)0);continue;}
                w.Write((byte)((d.mythic>0?d.mythic:d.cores)|(d.grounded?128:0)));
                Vec23(w,d.pos);
                w.Write(d.time);
            }
            w.Write((ushort)covers.Count);
            foreach(var c in covers)w.Write(c.life);
        }

        void ReadWorld23(BinaryReader r)
        {
            try
            {
                if(sites23==null||sites23.Length!=items.Count)throw new InvalidDataException("Missing sites");
                for(int i=0;i<items.Count;i++)
                {
                    var l=items[i];
                    int flags=r.ReadByte(),rank=flags&7;
                    if(flags>=32||(l.gun?rank<1||rank>4:rank!=0))throw new InvalidDataException("Cache state");
                    var pos=(flags&16)!=0?Site23(r):sites23[i];
                    if(l.pos!=pos)l.root.position=l.pos=pos;
                    bool on=(flags&8)!=0;
                    if(l.gun&&l.rank!=rank)l.Stock(l.id,rank);
                    if(l.available!=on){l.available=on;l.root.gameObject.SetActive(on);}
                    l.refresh=on?0:r.ReadSingle();
                    if(!(l.refresh>=0&&l.refresh<=3600))throw new InvalidDataException("Respawn");
                }
                foreach(var point in drops.points)
                {
                    int value=r.ReadByte();
                    if(value>1)throw new InvalidDataException("Ammo state");
                    point.SetAvailable23(value==1,clock);
                }
                ReadCrates23(r);
                if(r.ReadUInt16()!=covers.Count)throw new InvalidDataException("Cover count");
                foreach(var c in covers)
                {
                    var life=r.ReadSingle();
                    if(!(life>=0&&life<=c.full))throw new InvalidDataException("Cover life");
                    if(life==0&&c.life>0)
                    {
                        // Reuse the destruction path to disable collision in
                        // both physics scenes and spawn debris exactly once.
                        HitCover(c,c.center,Vector3.up,c.full,null);
                    }
                    else if(life>0&&c.life<=0)
                    {
                        c.root.gameObject.SetActive(true);
                        foreach(var proxy in c.proxies)proxy.enabled=true;
                        foreach(var crack in c.scars)if(crack)crack.gameObject.SetActive(false);
                    }
                    c.life=life;
                }
            }
            catch(EndOfStreamException e){throw new InvalidDataException("Incomplete world",e);}
        }

        void ReadCrates23(BinaryReader r)
        {
            int wave=r.ReadByte(),last=r.ReadByte(),n=r.ReadByte();
            if(wave>Waves||wave<dispatched||(last!=0&&!Arsenal.IsMythic(last))||
               n<AirSlots23||n>AirSlots23+16)throw new InvalidDataException("Deliveries");
            if(wave!=dispatched)
            {
                dispatched=wave;lastMythic=last;dispatchBanner=clock+3;
                nextDrop=wave<Waves?FirstDrop+Cadence*wave:float.PositiveInfinity;
                fx.DropCue(last!=0,false);
            }
            // The pool can contain spare loose cores from a previous match.
            while(crates.Count<n)crates.Add(CreateDelivery(true));
            for(int i=0;i<crates.Count;i++)
            {
                var d=crates[i];
                int flags=i<n?r.ReadByte():0;
                if(flags==0)
                {
                    if(d.Live){d.cores=d.mythic=0;d.root.gameObject.SetActive(false);}
                    continue;
                }
                int value=flags&127;
                bool landed=(flags&128)!=0,myth=i>=Waves&&i<AirSlots23;
                if((myth?!Arsenal.IsMythic(value):value<1||value>Waves)||(d.loose&&!landed))
                    throw new InvalidDataException("Crate contents");
                var pos=Site23(r);
                float sent=r.ReadSingle();
                if(!(sent>=0&&sent<=3600))throw new InvalidDataException("Dispatch time");
                if(!d.Live||d.time!=sent||(myth?d.mythic:d.cores)!=value)
                {
                    if(myth)SendMyth(d,pos,value);
                    else Deploy(d,pos,value);
                    d.time=sent;
                    if(melaka13&&(i==Waves||i==Waves+2))ferryBox13[(i-Waves)/2]=d;
                }
                if(d.pos!=pos)d.root.position=d.pos=pos;
                if(landed&&!d.grounded)LandCrate(d);
            }
        }

        // Client presentation only. Never run cooldown or collection logic
        // locally, even if a snapshot is late during a contested pickup.
        void StepWorld23(float dt)
        {
            foreach(var l in items)if(l.available)l.Update(clock);
            foreach(var p in drops.points)if(p.available)p.Update(clock);
            foreach(var mark in forgeMarks)mark.localRotation=Quaternion.Euler(0,clock*72f,0);
            UpdateDeliveries();
            if(hero.alive)WorkshopFocus();
        }

        bool Claim23(Actor a)
        {
            if(!inBattle23||Guest23||a==null||!a.alive||!Human23(a))return false;
            foreach(var d in crates)if(d.mythic!=0&&ClaimMythic(d,a))return true;
            return false;
        }
    }
}
