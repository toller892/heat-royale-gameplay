using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        sealed class Trait
        {
            internal int wield,shots,streak,retort,sailHits,beats,turns,side,carry,chill,number,wallCount;
            internal float last=-10,attacked=-10,drank=-10,drankAmount,lastDash=-10,firstTurn=-10;
            internal float quiet,loud,swift,root,wet,weatherSafe,floatEnd,updraft,steady,extra,upLock,nextUse,keepAim,ledger;
            internal float counter,sail,sailHold,markEnd,focus,glare,comboUntil,ticketReady,frozen,umbrella,alias;
            internal float signEnd,shotUntil,forcast;
            internal bool inside,red,hot,sprint,inAir,airStep,ticket,wind,parasol,brew,heldDash,alternate,changed;
            internal string sign;
            internal Actor attacker,lastHit,second,lastTarget;
            internal Vector3 dashFrom,dashTo,shotAt,facing,wallA,wallB,wallC;
            internal Cover cover;
            internal Collider wall;
        }
        readonly Trait[] traits=new Trait[16];
        Trait Traits(Actor a)=>traits[a.id]??(traits[a.id]=new Trait());
        void Hint(Actor a,string en,string cn,float seconds=1.25f)
        {
            if(a!=hero)return;
            var s=Traits(a);s.sign=T(en,cn);s.signEnd=clock+seconds;
        }
        void AlterHeat(Actor a,float amount)
        {
            if(!a.alive)return;
            a.heat=Mathf.Clamp(a.heat+amount,36.5f,100);
            if(practice&&a==hero)rangeHeat=a.heat;
        }
        float WeaponWeather(Actor a,float rate)
            =>rate>0&&Traits(a).weatherSafe>clock&&!Climate.Outside(a.Pos)?0:rate;
        int WeaponFootstep(Actor a,int foot)
        {
            var s=Traits(a);
            if(s.quiet>clock)return 0;
            if(s.loud>clock&&foot!=0)fx.Step(a.Pos,a!=hero,foot,1);
            return foot;
        }
        void WeaponSupply(Actor a)
        {
            var s=Traits(a);
            if(s.wield==30&&a.Grade(a.weapon)>=5&&s.extra>clock)s.swift=clock+1.5f;
        }
        void WeaponReload(Actor a,bool manual)
        {
            var s=Traits(a);s.carry=s.streak=s.shots=0;s.alternate=false;
            if(!manual||a.WeaponId(a.weapon)!=71||s.chill<3)return;
            s.chill=0;AlterHeat(a,-3);
            Hint(a,"VENT   −3°C","释冷   −3°C");
            if(a.Grade(a.weapon)==5)CoolZone(Street(a.Pos+Vector3.up*.2f),2,aqua);
        }
        void CoolZone(Vector3 p,float size,Color tint,bool shade=false)
        {
            During(2,(age,dt)=>{
                Hoop(p,size,tint);
                Hoop(p+Vector3.up*(shade?2.2f:.3f),size*.86f,Op(tint,.65f));
                foreach(var actor in team)
                {
                    if(!actor.alive||(actor.Pos-p).sqrMagnitude>size*size)continue;
                    if(shade)Traits(actor).weatherSafe=clock+.06f;
                    else AlterHeat(actor,-dt);
                }
            });
        }
        void WeaponMotion(Actor a,ref Vector3 move,ref bool dash,float dt)
        {
            var s=Traits(a);
            int id=a.WeaponId(a.weapon),rank=a.Grade(a.weapon);
            var fwd=Horizontal(Facing(a)).normalized;
            bool local=a==hero,raised=local?aiming:Human23(a)&&controls23[a.id].ads;
            if(s.wield!=id)
            {
                s.wield=id;s.streak=s.shots=s.beats=s.turns=s.side=s.carry=s.wallCount=s.sailHits=0;
                s.cover=null;s.wall=null;s.sail=s.focus=s.keepAim=s.comboUntil=s.steady=s.extra=0;
                s.lastTarget=s.lastHit=s.second=null;s.last=-10;s.alternate=false;
                s.inside=Climate.Inside(a.Pos);
                s.markEnd=s.signEnd=0;s.chill=0;s.wet=0;s.ticket=s.brew=s.wind=false;
                s.number=0;
                if(local)reeling=false;
            }
            a.weaponMove=s.swift>clock?id==52?1.2f:1.12f:1;
            if(s.root>clock)
            {
                if(!a.grounded||a.jumped)s.root=0;
                else {move=Vector3.zero;dash=false;}
            }
            if(s.frozen>clock)a.weaponMove*=.28f;
            if(s.updraft>clock)a.Glide(-.32f);
            if(s.floatEnd>clock&&raised)a.Glide(0);
            if(a.sip>.93f&&clock-s.drank>.2f)
            {
                s.drank=clock;s.drankAmount=Mathf.Min(26,Mathf.Max(0,s.counter-36.5f));
            }
            s.counter=a.heat;
            bool now=a.dash>0;
            if(now&&!s.sprint){s.lastDash=clock;s.dashFrom=a.Pos;s.heldDash=true;}
            if(!now&&s.sprint)
            {
                s.dashTo=a.Pos;
                if(id==22&&Vector3.Dot(fwd,a.dashDirection)>.5f)
                {s.steady=clock+.8f;s.streak=0;if(rank>=4)s.shots=0;}
            }
            s.sprint=now;
            int turn=(int)Mathf.Sign(Vector3.Dot(move,Vector3.Cross(Vector3.up,fwd)));
            if(Mathf.Abs(Vector3.Dot(move,Vector3.Cross(Vector3.up,fwd)))>.26f)
            {
                if(turn!=s.side&&s.side!=0)
                {
                    s.firstTurn=clock;s.changed=true;
                    if(rank==5&&((id==23&&s.turns>=2)||(id==44&&s.extra>clock)))
                    {Ghost(a.Pos,Op(aqua,.42f),.5f);s.turns=0;s.extra=0;}
                }
                s.side=turn;
            }
            if(id==4)
            {
                if(Vector3.Dot(fwd,a.velocity)>3.3f&&Mathf.Abs(a.yawRate)<86)s.sail+=dt;
                else if(s.sailHits>=3&&rank==5){s.sailHold=clock+1.5f;s.sailHits=0;}
                else if(s.sailHold<=clock)s.sail=0;
                if(s.sail>=1&&rank>=4)
                    foreach(var b in fruitPool)if(b.owner!=null&&b.owner!=a&&Vector3.Dot(b.previous-a.Eye,fwd)>0)
                        Hoop(b.previous,.34f,gold);
            }
            if(id==6&&local)
            {
                if(Climate.Inside(camTarget))s.focus+=dt;
                else s.focus=0;
            }
            if((id==11||id==16)&&s.extra>clock&&raised)move=move.normalized;
            if(id==18&&s.airStep&&dash&&!a.grounded)
            {a.Slide(move==Vector3.zero?fwd:move,1);s.airStep=false;dash=false;}
            if(id==22&&s.extra>clock&&dash&&Vector3.Dot(fwd,move)<-.2f)
            {a.Slide(-fwd,2);s.extra=0;dash=false;}
            if(id==25&&a.landed&&rank==5&&s.streak>=3)s.extra=clock+.4f;
            if(id==25&&s.extra>clock&&a.jumped){a.Steer(move);s.extra=0;}
            if(id==39)
            {
                if(a.velocity.y>0)s.parasol=true;
                if(a.velocity.y<=0&&s.parasol)
                {
                    if(raised&&!a.grounded){s.umbrella=clock+.45f;s.airStep=rank>=4;}
                    s.parasol=false;
                }
                if(s.umbrella>clock)
                {
                    Hoop(a.Eye+Vector3.up*.43f,.88f,Art.Tint("F58077"));
                    a.Glide(-.45f);
                    if(move.sqrMagnitude>.04f&&s.airStep){a.Steer(move);s.airStep=false;}
                }
            }
            if(id==72&&!s.hot&&a.heat>=80&&s.ticketReady<=clock)s.ticket=true;
            if(id==77)
            {
                if(weather.rain>.1f&&!Climate.Inside(a.Pos))s.wet+=dt;
                else {if(s.wet>=2)s.brew=true;s.wet=0;}
            }
            if(id==78&&a.Overdrive&&!s.red)s.wind=true;
            if(id==80&&s.inside!=Climate.Inside(a.Pos))
            {s.inside=!s.inside;s.comboUntil=clock+1;}
            s.red=a.Overdrive;s.hot=a.heat>=80;
            if(a.landed)s.airStep=false;
        }
        void Prime(Round08 r)
        {
            Actor a=r.owner;
            var s=Traits(a);
            int id=r.id;
            float pause=clock-s.last;
            bool mute=false;
            s.swift=s.quiet=0;
            if(id==2&&r.Local&&s.nextUse<=clock)reeling=true;
            if(id==4&&s.sail>=1&&r.Local)kickStrength=0;
            if(id==14&&s.extra>clock){r.boost=true;s.extra=0;}
            if(id==17&&s.extra>clock){r.boost=true;s.extra=0;}
            if(id>=21&&id<=30)
            {
                if(pause>(id==26?1:id==21?.5f:id==27&&s.keepAim>clock?.5f:.34f))
                {s.shots=0;s.streak=0;s.alternate=false;s.beats=0;}
                float dx=0,dy=0;
                switch(id)
                {
                    case 21:
                        bool right=(s.shots&1)==0;
                        // Both rigs must emit from the same physical port
                        // when the player switches view between shots.
                        a.model.SelectPort19(right);
                        if(r.Local)arms.SelectPort19(right);
                        r.muzzle=LaunchTip19(a);
                        if(!right&&clock>=s.steady)dy=1.5f;
                        if(r.Local)kickStrength*=!right&&clock>=s.steady?1.25f:0;
                        break;
                    case 22:
                        if(s.steady>clock){if(r.Local)kickStrength=0;}
                        else dy=Mathf.Min(1.8f,s.shots*.37f);
                        break;
                    case 23:dx=s.side==0?1.1f:s.side*1.1f;break;
                    case 24:
                        if(s.shots%4==0&&s.shots>0)
                        {
                            s.alternate=pause>=.195f||r.Gold&&s.beats>=2;
                            s.beats=s.alternate&&pause>=.195f?s.beats+1:0;
                        }
                        if(!s.alternate)dx=Mathf.Sin(s.shots*2.2f)*1.2f;
                        else if(r.Local)kickStrength=0;
                        if(r.Epic&&s.shots%4==3)fx.Sound(14,a.Eye,!r.Local);
                        break;
                    case 25:
                        dx=Mathf.Sin(s.shots*2.3f)*Mathf.Clamp(1.58f+a.velocity.y*.21f,0,1.58f);
                        if(r.Local&&a.velocity.y<0)kickStrength*=Mathf.Abs(dx)*.3f;
                        break;
                    case 26:
                        if(r.ads&&a.pace<.69f&&s.shots<5)
                        {mute=r.Local||(a.Pos-hero.Pos).sqrMagnitude>36;r.boost=true;}
                        break;
                    case 27:
                        float angle=s.shots*Mathf.PI/3;
                        float diameter=Mathf.Max(.08f,1.92f-(s.shots/6)*.72f);
                        dx=Mathf.Cos(angle)*diameter;dy=Mathf.Sin(angle)*diameter;
                        break;
                    case 29:
                        dx=Mathf.Sin(2.56f*s.shots)*1.5f;
                        if(s.retort>0&&s.attacker!=null&&clock-s.attacked<=1&&
                            Vector3.Dot(r.direction,(s.attacker.Eye-a.Eye).normalized)>.73f)
                        {dx*=.5f;s.retort--;r.boost=true;}
                        break;
                }
                // Retain each weapon's rhythm. A settled first shot and
                // a tighter ADS pattern remain useful across long boardwalks.
                if(r.Player23)
                {
                    float spread=s.shots==0?0:r.ads?.24f:.67f;
                    dx*=spread;dy*=spread;
                }
                r.direction=Quaternion.LookRotation(r.direction)*Quaternion.Euler(-dy,dx,0)*Vector3.forward;
            }
            if(id==31)
            {
                r.boost=r.Local?charge>=.799f:r.guest?controls23[a.id].charge>=.799f:s.shots++%2!=0;
                if(!r.boost)r.heat*=.5f;
                if(!r.Player23&&r.boost)a.trigger+=.8f;
            }
            if(id==38&&s.extra>clock){s.extra=0;mute=r.boost=true;}
            if(id==39)s.umbrella=0;
            if(id==72&&s.ticket)
            {
                s.ticket=false;s.ticketReady=clock+8;s.weatherSafe=clock+1;
                if(r.Gold)CoolZone(Street(a.Pos+Vector3.up*.2f),2,r.color,true);
            }
            if(id==73&&s.heldDash){s.heldDash=false;r.boost=true;}
            if(id==75&&(r.Local?charge>=.499f:r.guest?controls23[a.id].charge>=.499f:a.heat<98&&s.shots++%2==0))
            {
                r.boost=true;AlterHeat(a,1);
                if(a.heat>=100){Pop(a,null);return;}
            }
            if(id==76&&pause>=1&&s.nextUse<=clock)
            {
                s.nextUse=clock+4;
                AlterHeat(a,-1);
                Beam(Chest(a),Chest(a)-r.direction*2,r.color,11,.32f);
                if(r.Epic&&r.Local)
                {
                    float best=32*32;
                    Vector3 shade=default;
                    foreach(var item in items)
                    {
                        float gap=(a.Pos-item.pos).sqrMagnitude;
                        if(gap>=best||!Climate.Inside(item.pos))continue;
                        best=gap;shade=item.pos;
                    }
                    if(best<32*32)
                    {
                        Vector3 path=Horizontal(shade-a.Pos).normalized;
                        Beam(a.Pos+Vector3.up*.09f,a.Pos+Vector3.up*.09f+path*3,r.color,6,1.2f);
                        Ping(shade,r.color,2);
                    }
                }
                if(r.Gold)foreach(var t in team)
                {
                    if(!t.alive||t==a)continue;
                    Vector3 d=t.Pos-a.Pos;
                    if(d.sqrMagnitude>4||Vector3.Dot(d.normalized,r.direction)>-.52f||!CanReach(a.Eye,t.Eye))continue;
                    AlterHeat(t,-1);t.Slide(d,1);
                }
            }
            if(id==77&&s.brew){r.boost=true;s.brew=false;}
            if(id==80)
            {
                r.boost=s.inside;
                if(!r.ads&&s.alternate){r.boost=!s.inside;s.alternate=false;}
            }
            Cue23(Effect23.Fire,r,a.Eye,default,mute?1:0);
            if(!mute)fx.FireSound(r.id,r.grade,a.Eye,!r.Local);
            s.last=clock;s.facing=r.direction;
            if(!mute){s.shotAt=a.Eye;s.shotUntil=clock+1;}
        }
        void ReelBack()
        {
            reeling=false;
            var s=Traits(hero);
            if(s.nextUse>clock||hero.WeaponId(hero.weapon)!=2)return;
            int q=hero.Grade(hero.weapon);
            var d=Sightline(hero);
            var end=hero.Eye+d*Arsenal.Level(2,q).reach;
            if(Physics.Linecast(hero.Eye,end,out var wall,Arena))end=wall.point;
            foreach(var box in drops.points)
            {
                if(!box.available||ToSegment(box.pos+Vector3.up*.68f,hero.Eye,end)>1.05f)continue;
                int n=hero.Resupply();
                if(n<=0)return;
                box.Take(clock);s.nextUse=clock+8;
                Beam(box.pos+Vector3.up*.6f,hero.Eye,gold,5,.32f);fx.Sound(18,hero.Eye,false);
                Hint(hero,"AMMO +"+n,"备弹 +"+n);
                return;
            }
            if(q<5)return;
            foreach(var l in items)
            {
                if(!l.gun||!l.available||ToSegment(l.pos+Vector3.up*.94f,hero.Eye,end)>.98f)continue;
                if(!CanReach(l.pos+Vector3.up*.87f,Chest(hero)))continue;
                Beam(l.pos+Vector3.up*.86f,hero.Eye,gold,5,.32f);
                l.pos=Street(hero.Pos+Vector3.up*.2f);l.root.position=l.pos;
                s.nextUse=clock+8;return;
            }
        }
    }
}
