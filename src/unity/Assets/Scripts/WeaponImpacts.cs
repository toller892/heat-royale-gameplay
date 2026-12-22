using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void OnContact(Round08 r,Actor t,Actor prior,bool precise)
        {
            var a=r.owner;
            var s=Traits(a);var target=Traits(t);
            bool same=s.lastHit==t;
            if(a.WeaponId(a.weapon)==r.id)
            {
                s.streak=same?s.streak+1:1;s.lastHit=t;
            }
            switch(r.id)
            {
                case 1:
                    if(r.Epic&&prior==t)Hint(a,t.heat.ToString("0.0")+"°C",t.heat.ToString("0.0")+"°C",2);
                    if(r.Gold&&prior!=null&&prior!=t)
                    {
                        Vector3 p=Chest(prior),q=Chest(t);
                        During(3,(age,dt)=>{
                            Beam(p,q,r.color);
                            foreach(var enemy in team)
                                if(enemy!=a&&enemy.alive&&ToSegment(Chest(enemy),p,q)<.36f)
                                {if(r.Local)Ping(enemy.Pos,r.color,.45f);Beacon(enemy,r.color,.16f);}
                        });
                    }
                    break;
                case 3:
                    Beacon(t,r.color,1.5f);
                    if(s.lastTarget!=null&&t!=s.lastTarget)
                    {
                        var p=s.lastTarget.Pos+Vector3.up*.17f;
                        Hoop(p,.23f,r.color,1.5f);
                        if(r.Epic)Beam(p,p+s.lastTarget.velocity.normalized*.66f,r.color,4,1.5f);
                        if(r.Gold&&s.second!=null&&s.second!=t&&s.comboUntil>clock)
                        {
                            RevealDevices(s.second.Pos,5,3,a);RevealDevices(p,5,3,a);RevealDevices(t.Pos,5,3,a);
                        }
                        s.second=s.lastTarget;
                    }
                    if(s.lastTarget==null||clock>=s.comboUntil)s.comboUntil=clock+4;
                    s.lastTarget=t;break;
                case 4: if(r.Gold&&s.sail>=1)s.sailHits++;break;
                case 6: if(r.Gold&&s.focus>=.4f)s.glare=clock+2;break;
                case 7:
                    if(r.count==3&&r.first==t&&prior==t)
                    {
                        t.Slide(r.direction,.5f);
                        var behind=t.Pos+Horizontal(r.direction).normalized*.81f;
                        bool blocked=!CanReach(Chest(t),behind+Vector3.up);
                        if(r.Epic)
                        {
                            bool floor=Physics.Raycast(behind+Vector3.up*.3f,Vector3.down,1,Arena);
                            Hint(a,blocked?"WALL":floor?"CLEAR":"LEDGE",blocked?"墙面":floor?"可站立":"悬空");
                        }
                        if(r.Gold&&blocked)RevealDevices(t.Pos,4,2,a);
                    }
                    break;
                case 8:
                    if(s.lastTarget!=t||s.markEnd<=clock){s.lastTarget=t;s.markEnd=clock+3;}
                    else if(s.markEnd-clock<=2)
                    {
                        s.markEnd=0;fx.Sound(19,t.Eye,true);Beacon(t,r.color,1);
                        if(r.Gold)
                        {
                            float d=25;
                            foreach(var other in team)
                            {
                                if(!other.alive||other==a||other==t)continue;
                                float dd=(other.Pos-t.Pos).sqrMagnitude;
                                if(dd>=d||!CanReach(t.Eye,other.Eye))continue;
                                s.markEnd=clock+3;s.lastTarget=other;d=dd;
                            }
                            if(s.markEnd>clock)Beacon(s.lastTarget,r.color,.5f);
                        }
                    }
                    break;
                case 11:if(r.Gold&&r.count>=2)s.extra=clock+1;break;
                case 12:
                    if(r.Gold&&!t.grounded&&target.upLock<=clock){t.Descent(-1);target.upLock=clock+3;}
                    break;
                case 16:
                    if(r.Epic)Hint(a,"POP  × "+r.count,"连中  × "+r.count,.45f);
                    if(r.Gold&&Population(r.mask)>=3)s.extra=clock+2;
                    break;
                case 21:if(r.Gold&&same&&s.shots%2==1)s.steady=clock+1;break;
                case 22:if(r.Gold&&s.steady>clock&&s.streak>=4)s.extra=clock+2;break;
                case 23:if(r.Gold&&s.changed&&clock-s.firstTurn<.32f){s.turns++;s.changed=false;}break;
                case 26:
                    if(r.Gold&&s.shots==4&&r.boost&&Vector3.Dot(Facing(t),r.direction)>.35f)s.quiet=clock+1.5f;
                    break;
                case 27:if(r.Gold&&s.shots>=17&&s.carry<2&&clock>=s.keepAim){s.keepAim=clock+.5f;s.carry++;}break;
                case 28:if(s.streak%3==0)Footprints(t,r.color,2,r.Epic,r.Gold);break;
                case 29:
                    if(r.Gold&&r.boost&&s.attacker==t&&s.nextUse<=clock)
                    {a.cooldown=Mathf.Max(0,a.cooldown-.8f);s.nextUse=clock+4;}
                    break;
                case 30:
                    if(a.pace>.52f&&++s.number>=3)
                    {
                        s.number=0;
                        float best=float.PositiveInfinity;
                        foreach(var box in drops.points)
                        {
                            float dd=(a.Pos-box.pos).sqrMagnitude;
                            if(!box.available||dd>=best)continue;
                            s.wallA=box.pos;best=dd;
                        }
                        if(best<float.PositiveInfinity)
                        {
                            s.extra=clock+2;if(r.Local)Ping(s.wallA,gold);
                            BeaconPoint(s.wallA,gold,2);
                            if(r.Epic)
                            {
                                string height=(s.wallA.y-a.Pos.y).ToString("+0.0;-0.0;0.0")+" m";
                                Hint(a,"AMMO   "+height,"弹药箱   "+height,2);
                            }
                        }
                    }
                    break;
                case 31:if(r.Gold&&r.boost)BeaconPoint(a.Eye,r.color,2);break;
                case 32:
                    if(!t.grounded)
                    {
                        t.Descent(-1);
                        if(r.Gold)Footprints(t,r.color,2.25f);
                    }
                    break;
                case 35:
                    if(r.Local&&r.Epic&&prior==null)kickStrength=0;
                    if(r.Gold&&prior!=null&&prior!=t)s.quiet=clock+2;
                    break;
                case 36:
                    Beacon(t,r.color,2);
                    if(r.Gold&&weather.rain>.1f&&!Climate.Inside(t.Pos))
                        foreach(var other in team)
                            if(other!=a&&other!=t&&other.alive&&(other.Pos-t.Pos).sqrMagnitude<4&&CanReach(t.Eye,other.Eye))Beacon(other,r.color,1);
                    break;
                case 37:
                    if(Climate.Outside(t.Pos))
                    {
                        fx.Sound(19,t.Eye,true);
                        Beam(t.Eye,t.Eye+Horizontal(Climate.Center-t.Pos).normalized*2,r.color,4,1);
                        bool entered=false;
                        if(r.Gold&&r.Local)During(4,(age,dt)=>{
                            if(!entered&&t.alive&&!Climate.Outside(t.Pos)){entered=true;Ping(t.Pos,r.color);}
                        });
                    }
                    break;
                case 38:
                    if(target.shotUntil>clock&&r.Gold)s.extra=clock+2;
                    target.shotUntil=0;break;
                case 39: if(r.Gold&&!a.grounded)a.Slide(a.velocity,1.5f);break;
                case 40:
                    if(r.Epic){s.lastTarget=t;s.markEnd=clock+1.2f;}
                    Later(1.2f,()=>{
                        if(!t.alive)return;
                        bool calm=!t.Overdrive;
                        fx.Sound(14,t.Eye,true);
                        Deposit(a,t,r.heat*.4f,r.id,r.style,default,precise,r.scale);
                        if(r.Gold&&calm&&t.Overdrive&&clock>=s.nextUse){a.cooldown=0;s.nextUse=clock+6;}
                    });
                    break;
                case 44:if(r.Gold&&r.boost)s.extra=clock+1;break;
                case 49:
                    if(r.Gold&&t==prior)
                    {
                        bool seen=false;
                        During(3,(age,dt)=>{
                            if(!seen&&target.lastDash>clock-age&&t.dash==0){seen=true;BeaconPoint(t.Pos,r.color,1.3f);}
                        });
                    }
                    break;
                case 71:
                    s.chill=Mathf.Min(3,s.chill+1);
                    if(s.chill==3&&r.Epic&&r.Local)
                    {
                        float best=float.MaxValue;
                        foreach(var l in items)
                        {
                            float d=(l.pos-a.Pos).sqrMagnitude;
                            if(!l.available||l.gun||d>=best)continue;
                            s.wallB=l.pos;best=d;
                        }
                        if(best<float.MaxValue)Ping(s.wallB,aqua);
                    }
                    break;
                case 73:
                    if(r.boost)
                    {
                        AlterHeat(a,-1);
                        if(r.Epic)Hint(a,"DASH  "+a.cooldown.ToString("0.0")+" s","冲刺  "+a.cooldown.ToString("0.0")+" 秒");
                        if(r.Gold)
                        {
                            var p=s.dashFrom;var q=a.Pos;
                            During(2,(age,dt)=>{
                                Beam(p+Vector3.up*.13f,q+Vector3.up*.13f,r.color);
                                if(ToSegment(a.Pos,p,q)<.56f&&Vector3.Dot(a.velocity,q-p)<0)s.quiet=clock+.15f;
                            });
                        }
                    }
                    break;
                case 74:if(r.Gold&&t.Overdrive&&target.lastDash>0&&r.Local)Ping(target.dashTo,r.color);break;
                case 78:
                    if(a.Overdrive)
                    {
                        a.Slide(-r.direction,.5f);
                        if(r.Gold&&s.wind&&clock>=s.nextUse){Ghost(a.Pos,r.color,1);s.nextUse=clock+8;s.wind=false;}
                    }
                    break;
                case 79:
                    bool drank=clock-target.drank<=4;
                    if(r.Gold&&s.ledger>clock&&r.Local)
                        foreach(var l in items)
                            if(l.available&&!l.gun&&(l.pos-t.Pos).sqrMagnitude<64)Ping(l.pos,r.color,3);
                    if(drank)s.ledger=clock+2;
                    string n=r.Epic&&drank?"  −"+target.drankAmount.ToString("0")+"°C":"";
                    Hint(a,drank?"LIME"+n:"NO LIME",drank?"已饮用"+n:"未饮用",2);
                    break;
                case 80:
                    if(r.Gold&&s.comboUntil>clock&&s.nextUse<=clock){s.alternate=true;s.nextUse=clock+4;}
                    break;
                case 81:
                    if(r.Epic&&s.streak>=3)
                    {
                        string left=Mathf.Max(0,90-t.heat).ToString("0.0")+"°C";
                        Hint(a,"OVERDRIVE  "+left,"距暴走  "+left);
                    }
                    if(r.Gold&&s.streak==5)Footprints(t,r.color,2);
                    break;
                case 83:if(r.Gold&&precise){s.alias=clock+2;s.wallA=t.Pos;}break;
            }
        }
        void BeaconPoint(Vector3 p,Color c,float duration)
        {
            During(duration,(age,dt)=>{
                Beam(p,p+Vector3.up*.42f,c,4);Hoop(p+Vector3.up*.26f,.19f+.06f*Mathf.Sin(age*12),c);
            });
        }
        static int Population(int mask)
        {
            int count=0;while(mask!=0){mask&=mask-1;count++;}return count;
        }
        void Snapshot(Round08 r,Vector3 p,Vector3 d,bool repeat)
        {
            if(!r.Local)return;
            int n=0;float cosine=Mathf.Cos(.62f*world.fieldOfView*Mathf.Deg2Rad);
            foreach(var a in team)
            {
                Vector3 to=a.Eye-p;
                if(!a.alive||a==r.owner||to.magnitude>r.range||Vector3.Dot(d,to.normalized)<cosine||
                    !CanReach(p,a.Eye)||Obscured(p,a.Eye))continue;
                Ping(a.Pos,r.color,2,r.Epic);n++;
                if(practice)BeaconPoint(a.Eye,r.color,2);
            }
            if(repeat&&n>=2&&r.Gold)Later(1,()=>Snapshot(r,p,d,false));
        }
        void RefundShell(Round08 r,Vector3 end)
        {
            var p=Street(Vector3.Lerp(r.owner.Eye,end,.24f));
            bool used=false;
            During(4,(age,dt)=>{
                if(used||!r.owner.alive)return;
                Hoop(p,.27f,r.color);
                if((p-r.owner.Pos).sqrMagnitude<1.21f){used=true;AlterHeat(r.owner,-1);}
            });
        }
        void CoverRound(Round08 r,Cover c,RaycastHit h,Vector3 direction,float damage)
        {
            var s=Traits(r.owner);
            if(r.id==34&&c.kind==CoverKind.Pane)
            {
                Vector3 right=c.root.right*c.box.size.x*.5f;
                During(.6f,(age,dt)=>{
                    if(c.life<=0)return;
                    var p=c.center-Vector3.up*c.box.size.y*.5f+h.normal*.025f;
                    fx.trails.Signal(p-right,p+right,Op(aqua,r.Epic&&r.Local?.24f:.95f),c.box.size.y,.032f,0,true);
                });
                Later(.6f,()=>{
                    if(c.life<=0)return;
                    HitCover(c,h.point,direction,c.full,r.owner);
                    if(!r.Gold)return;
                    bool triggered=false;
                    During(5,(age,dt)=>{
                        if(triggered)return;
                        foreach(var other in team)
                            if(other.alive&&other!=r.owner&&ToSegment(Chest(other),c.center-right,c.center+right)<.83f)
                            {triggered=true;Footprints(other,aqua,2);break;}
                    });
                });
                return;
            }
            if(r.id==10)
            {
                s.wallCount=s.cover==c?Mathf.Min(3,s.wallCount+1):1;s.cover=c;
                damage*=.5f+.5f*s.wallCount;
            }
            HitCover(c,h.point,direction,(r.id==83?24:damage)*r.scale,r.owner);
            if(r.id==10&&r.Gold&&c.life==0)Disrupt(c.center,3,.74f,r.owner);
        }
        void WallRound(Round08 r,RaycastHit h)
        {
            if(r.id!=5&&r.id!=9)return;
            var s=Traits(r.owner);
            Vector3 at=h.point+h.normal*.084f;
            if(s.wall!=h.collider){s.wall=h.collider;s.wallCount=0;}
            s.wallCount++;
            if(r.id==5)
            {
                fx.Sound(1,at,true);
                if(r.Epic&&r.Local)Ping(at,r.color);
                if(r.Gold&&s.wallCount>=3&&s.nextUse<=clock)
                {
                    s.wallCount=0;s.nextUse=clock+5;
                    Later(.6f,()=>{fx.Sound(1,at,true);fx.Sound(1,at,true,.24f);fx.Sound(1,at,true,.48f);});
                }
                return;
            }
            if(s.wallCount==1){s.wallA=at;return;}
            if((s.wallA-at).magnitude>5){s.wallA=at;s.wallCount=1;return;}
            if(s.wallCount==2){s.wallB=at;return;}
            s.wallCount=0;
            var p=s.wallA;var q=s.wallB;
            if((q-at).magnitude>5)return;
            bool tripped=false;
            During(6,(age,dt)=>{
                if(tripped)return;
                Beam(p,q,r.color);Beam(q,at,r.color);Beam(at,p,r.color);
                foreach(var t in team)
                {
                    if(t==r.owner||!t.alive)continue;
                    Vector3 loc=Chest(t);
                    if(ToSegment(loc,p,q)>1.13f&&ToSegment(loc,q,at)>1.13f&&ToSegment(loc,at,p)>1.13f)continue;
                    tripped=true;fx.Sound(19,at,true);
                    if(r.Local)Ping(t.Pos,r.color);
                    if(r.Gold)Beam(at,at+t.velocity.normalized*1.28f,r.color,6,2);
                    break;
                }
            });
        }
    }
}
