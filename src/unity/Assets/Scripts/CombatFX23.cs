using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        // Sample the presentation path after barrel correction and deflections.
        // A terminal sample survives until the next snapshot, even for a shot
        // that began and hit between two consecutive network frames.
        internal bool SampleFlight23(int token,out Vector3 point,out bool flying)
        {
            var t=wakes[token&127];
            if(t!=null&&t.stamp==token&&t.count>0)
            {
                flying=t.flying;
                point=t.Back(0);
                return true;
            }
            point=default;flying=false;return false;
        }
    }

    public sealed partial class Showdown
    {
        // Only the host resolves hits, ammo and heat. Guests consume compact
        // presentation events in order, regardless of later inventory swaps.
        enum Effect23 : byte { Fire,Line,Impact,Surface,Blast,Swing,Cut,Damage }
        struct Event23
        {
            internal Effect23 kind;
            internal byte player,weapon,grade,detail;
            internal Vector3 from,to;
        }
        const int maxEvents23=192;
        readonly Event23[] events23=new Event23[maxEvents23];
        int eventsPending23;
        bool EmitFX23=>inBattle23&&!Guest23;

        void Cue23(Effect23 kind,Round08 r,Vector3 from,Vector3 to=default,int detail=0)
        {
            if(!EmitFX23||eventsPending23>=maxEvents23)return;
            // Retain capacity for actual hits and reports during a volley.
            if(kind==Effect23.Line&&detail!=0&&eventsPending23>=maxEvents23-32)return;
            events23[eventsPending23++]=new Event23{kind=kind,player=(byte)r.owner.id,
                weapon=(byte)r.id,grade=(byte)r.grade,from=from,to=to,detail=(byte)detail};
        }
        void DamageFX23(Actor a,Actor target,int id,float delta,float power,Vector3 impulse,bool precise)
        {
            if(!EmitFX23||eventsPending23>=maxEvents23||a==null||id<=0||id>Arsenal.Total)return;
            events23[eventsPending23++]=new Event23{kind=Effect23.Damage,player=(byte)a.id,
                weapon=(byte)id,grade=(byte)(Arsenal.IsMythic(id)?6:1),from=impulse,to=new Vector3(delta,power,0),
                detail=(byte)(target.id|(precise?16:0)|(target.alive?0:32))};
        }
        void Line23(Round08 r,Vector3 start,Vector3 end,bool secondary=false)
        {
            Cue23(Effect23.Line,r,start,end,secondary?1:0);
            ArsenalFX.Shot(start,end,r.id,r.grade,r.Local,secondary);
        }
        void Impact23(Round08 r,Vector3 p,Vector3 normal,bool sound=true)
        {
            Cue23(Effect23.Impact,r,p,normal.normalized,sound?1:0);
            ArsenalFX.Impact(p,r.id,r.grade,r.Local,normal);
            if(sound)fx.HitSound(r.id,r.grade,p,!r.Local);
        }
        struct Flight23
        {
            internal int stamp,owner,id,grade,trail;
            internal Vector3 origin,point,goal;
            internal float age,stale;
            internal Transform prop;
        }
        readonly Flight23[] shots23=new Flight23[128];
        int BeginFlight23(Round08 r,Vector3 start,bool head=true)
        {
            int ticket=fx.trails.BeginFlight(r.id,r.grade,r.Local,start,head);
            if(EmitFX23)shots23[ticket&127]=new Flight23{stamp=ticket,owner=r.owner.id,id=r.id,grade=r.grade,origin=start};
            return ticket;
        }
        void WriteFX23(BinaryWriter w)
        {
            w.Write((byte)eventsPending23);
            for(int i=0;i<eventsPending23;i++)
            {
                ref var e=ref events23[i];
                w.Write((byte)e.kind);w.Write(e.player);w.Write(e.weapon);w.Write(e.grade);w.Write(e.detail);
                Vec23(w,e.from);Vec23(w,e.to);
            }
            eventsPending23=0;
            for(int i=0;i<shots23.Length;i++)
            {
                ref var b=ref shots23[i];
                if(b.stamp==0)continue;
                if(!fx.trails.SampleFlight23(b.stamp,out var point,out var flying)){b=default;continue;}
                w.Write((byte)i);w.Write(b.stamp);w.Write((byte)b.owner);w.Write((byte)b.id);w.Write((byte)b.grade);
                w.Write(flying);Vec23(w,b.origin);Vec23(w,point);
                if(!flying)b=default;
            }
            w.Write(byte.MaxValue);
            WriteMachines23(w);
        }
        static void CheckFX23(int player,int id,int grade)
        {
            if(player>=16||id<1||id>Arsenal.Total||grade<1||grade>6||Arsenal.IsMythic(id)!=(grade==6))
                throw new InvalidDataException("Invalid combat effect.");
        }
        void ReadFX23(BinaryReader r)
        {
            int count=r.ReadByte();
            if(count>maxEvents23)throw new InvalidDataException("Combat queue overflow.");
            for(int i=0;i<count;i++)
            {
                var k=(Effect23)r.ReadByte();
                int owner=r.ReadByte(),id=r.ReadByte(),grade=r.ReadByte(),arg=r.ReadByte();
                CheckFX23(owner,id,grade);
                var from=Vec23(r);var to=Vec23(r);
                if((byte)k>(byte)Effect23.Damage||k==Effect23.Surface&&arg>(int)Finish.Glass||
                    (k==Effect23.Swing||k==Effect23.Cut)&&(!Arsenal.IsMelee(id)||arg>3)||
                    k==Effect23.Damage&&(arg>63||to.x<0||to.y<0))
                    throw new InvalidDataException("Invalid combat event.");
                PlayFX23(k,ByWire23(owner),id,grade,arg,from,to);
            }
            int last=-1;
            while(true)
            {
                int slot=r.ReadByte();
                if(slot==byte.MaxValue)break;
                int stamp=r.ReadInt32(),owner=r.ReadByte(),id=r.ReadByte(),grade=r.ReadByte();
                CheckFX23(owner,id,grade);
                if(slot<=last||slot>=shots23.Length||stamp<=0||(stamp&127)!=slot)
                    throw new InvalidDataException("Invalid projectile slot.");
                last=slot;
                bool flying=r.ReadBoolean();var start=Vec23(r);var point=Vec23(r);
                ref var b=ref shots23[slot];
                if(b.stamp!=stamp)
                {
                    if(b.stamp!=0)EndFlight23(ref b,b.point);
                    var a=ByWire23(owner);
                    bool cast=Arsenal.IsThrow(id);
                    var origin=cast?start:VisibleMuzzle23(a,id,start,point);
                    b=new Flight23{stamp=stamp,owner=owner,id=id,grade=grade,origin=origin,point=origin,
                        trail=fx.trails.BeginFlight(id,grade,a==hero,origin,!cast)};
                    if(cast&&flying)
                    {
                        b.prop=ArsenalArt.Spawn(transform,id,grade);
                        Art.Layer(b.prop,10);b.prop.localScale*=.82f;b.prop.position=start;
                    }
                }
                b.goal=point;b.stale=0;
                if(!flying)EndFlight23(ref b,point);
            }
            ReadMachines23(r);
        }
        // Only the guest's own *first* segment may start from their view model.
        // Ricochets, chain lightning and impact crests retain the host positions.
        Vector3 VisibleMuzzle23(Actor a,int id,Vector3 p,Vector3 end)
        {
            if(a!=hero||!a.alive||!a.armed||a.WeaponId(a.weapon)!=id||(p-a.Eye).sqrMagnitude>3)return p;
            Vector3 tip=LaunchTip19(a),axis=end-a.Eye;
            if((tip-a.Eye).sqrMagnitude>3||Vector3.Dot(end-tip,axis)<=0||!CanReach(a.Eye,tip))return p;
            return tip;
        }
        void PlayFX23(Effect23 k,Actor a,int id,int grade,int arg,Vector3 p,Vector3 q)
        {
            bool local=a==hero;
            switch(k)
            {
                case Effect23.Fire:
                    if(arg==2){fx.FireSound(id,grade,p,true);break;}
                    a.shot=1;
                    if(Arsenal.IsThrow(id))
                    {
                        if(a.weapon!=4){a.model.QuickLob();if(local)arms.QuickLob();}
                    }
                    else if(local)BeginKick(Arsenal.Style(id));
                    if(arg==0)fx.FireSound(id,grade,p,!local);
                    break;
                case Effect23.Line:
                    if(arg==2)
                    {
                        Beam(p,q,ArsenalFX.Swatch(id),4,.17f);
                        if(id==43||id==48)fx.trails.Flying(id,grade,local,q);
                    }
                    else ArsenalFX.Shot(VisibleMuzzle23(a,id,p,q),q,id,grade,local,arg!=0);
                    break;
                case Effect23.Surface:
                    var finish=(Finish)arg;
                    if(finish!=Finish.None)fx.trails.Surface(p+q,p,Arsenal.Style(id),local,finish,q);
                    ArsenalFX.Impact(p,id,grade,local,q);
                    fx.HitSound(id,grade,p,!local);
                    if(local||(p-hero.Pos).sqrMagnitude<225)fx.Contact(p,finish,local);
                    break;
                case Effect23.Blast:
                    BlastImpact(p);fx.blasts.Detonate(p,true);fx.Sound(12,p,true);
                    break;
                case Effect23.Impact:
                    ArsenalFX.Impact(p,id,grade,local,q);
                    if(Arsenal.IsMelee(id)){if(arg!=0)BladeSound19(a,4,p);}
                    else if(arg!=0)fx.HitSound(id,grade,p,!local);
                    break;
                case Effect23.Swing:
                    a.model.Swing19(arg);BladeSound19(a,arg,p);
                    if(local)
                    {
                        arms.Swing19(arg);
                        ref var b=ref blades19[a.id];
                        b.chain=arg==3?0:arg+1;b.recovery=arg==3?.8f:arg==2?.72f:.48f;
                        b.chainEnd=clock+b.recovery+.54f;
                    }
                    break;
                case Effect23.Cut:
                    fx.trails.Cut19(p,q.normalized,arg,arg==3?4.6f:Arsenal.Level(id,grade).reach);
                    break;
                case Effect23.Damage:
                    Actor victim=ByWire23(arg&15);
                    bool precise=(arg&16)!=0,ko=(arg&32)!=0;
                    if(victim==hero)IncomingImpact(a,p,q.y);
                    if(!ko&&victim.alive)Flinch(victim,a,q.y,p);
                    if(local&&victim!=hero)
                    {
                        ConfirmImpact(ko?Cue.KO:precise?Cue.Precision:Cue.Body);
                        HitTag(victim,q.x,Arsenal.Style(id),ko,precise);
                    }
                    break;
            }
        }
        void EndFlight23(ref Flight23 b,Vector3 end)
        {
            fx.trails.EndFlight(b.trail,end);
            if(b.prop)Destroy(b.prop.gameObject);
            b=default;
        }
        void TickFX23(float dt)
        {
            if(!Guest23)return;
            SettleKick(dt);mark-=dt;TickMachines23();
            float u=1-Mathf.Exp(-dt*52);
            for(int i=0;i<shots23.Length;i++)
            {
                ref var b=ref shots23[i];
                if(b.stamp==0)continue;
                b.stale+=dt;b.age+=dt;
                if(b.stale>.38f){EndFlight23(ref b,b.point);continue;}
                b.point=Vector3.Lerp(b.point,b.goal,u);
                fx.trails.AdvanceFlight(b.trail,b.point,b.origin,1);
                if(b.prop)b.prop.SetPositionAndRotation(b.point,Quaternion.Euler(570*b.age,720*b.age,320*b.age));
            }
        }
        // Separate display list. Guests must never run the host's device
        // collision, cooldown or damage code, even for their own equipment.
        readonly Machine[] models23=new Machine[32];
        void WriteMachines23(BinaryWriter w)
        {
            foreach(var m in machines)
            {
                if(m.spent)continue;
                w.Write((byte)m.r.id);w.Write((byte)m.r.grade);
                Vec23(w,m.p);Vec23(w,m.front);w.Write(m.began);
                w.Write(m.paused>clock);w.Write(m.r.ads);
            }
            w.Write((byte)0);
        }
        void TrimMachines23(int first)
        {
            for(int i=first;i<models23.Length;i++)
            {
                if(models23[i]==null)continue;
                Destroy(models23[i].root.gameObject);
                models23[i]=null;
            }
        }
        void ReadMachines23(BinaryReader r)
        {
            int i=0;
            while(true)
            {
                int id=r.ReadByte();
                if(id==0)break;
                int rank=r.ReadByte();
                if(i>=models23.Length||!Arsenal.IsDevice(id)||rank<1||rank>5)
                    throw new InvalidDataException("Invalid deployable.");
                Vector3 p=Vec23(r),d=Horizontal(Vec23(r)).normalized;
                float since=Number23(r);
                if(d.sqrMagnitude<.5f)throw new InvalidDataException("Invalid device direction.");
                var m=models23[i];
                if(m==null||m.r.id!=id||m.r.grade!=rank)
                {
                    if(m!=null)Destroy(m.root.gameObject);
                    m=models23[i]=new Machine{r=new Round08{id=id,grade=rank,color=ArsenalFX.Swatch(id)}};
                    MachineModel23(m);
                }
                m.p=p;m.front=d;m.began=since;m.paused=r.ReadBoolean()?clock+1:0;m.r.ads=r.ReadBoolean();
                m.root.SetPositionAndRotation(p,Quaternion.LookRotation(d));
                i++;
            }
            TrimMachines23(i);
        }
        void TickMachines23()
        {
            foreach(var m in models23)
            {
                if(m==null)break;
                if(m.paused>clock){Hoop(m.p,.53f,snow);continue;}
                var color=m.r.color;
                var side=m.right;
                switch(m.r.id)
                {
                    case 61:
                        var beam=m.p+Vector3.up*.89f;
                        Beam(beam-side,beam+side,color,5);break;
                    case 65:break;
                    case 66:
                        fx.trails.Signal(m.p-side*1.13f,m.p+side*1.13f,Op(color,.48f),2.17f,.035f,0,true);
                        var top=m.p+Vector3.up*2.17f;
                        Beam(top-side*1.13f,top+side*1.13f,color,4);break;
                    case 67:
                        float turn=(clock-m.began)*120*(m.r.Epic&&m.r.ads?-1:1);
                        Beam(m.p,m.p+Quaternion.Euler(0,turn,0)*m.front*3,color,6);break;
                    case 68:Ghost(m.p,Op(color,.68f),.034f);break;
                    case 69:
                        if((clock-m.began)%1.5f<.36f&&clock-m.began>=1.5f)
                            Beam(m.p,m.p+Vector3.up*4,color,15);
                        break;
                    default:Hoop(m.p,m.r.id==63?4:m.r.id==70?3:m.r.id==62?.83f:2,color);break;
                }
            }
        }
        void ClearFX23()
        {
            TrimMachines23(0);eventsPending23=0;
            for(int i=0;i<shots23.Length;i++)
            {
                ref var b=ref shots23[i];
                if(b.trail!=0)EndFlight23(ref b,b.point);
                else b=default;
            }
        }
    }
}
