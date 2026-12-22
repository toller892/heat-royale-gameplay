using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Pattern builders only capture the cast snapshot. Effects requiring
        // live tracking explicitly test visibility again on every beat.
        void PlayLegend20(Round08 r,Vector3 at,Vector3 eye,Vector3 aim,Vector3 forward,Vector3 side,Actor lockOn,Cover cover)
        {
            const LegendHit20 heat=LegendHit20.Heat,push=LegendHit20.Push,pull=LegendHit20.Pull,
                markFoe=LegendHit20.Mark,lift=LegendHit20.Launch,slow=LegendHit20.Slow,
                trip=LegendHit20.Trip,ram=LegendHit20.Ram;
            int id=r.id;
            Color tint=r.color;
            var d=r.direction;
            var muzzle=r.muzzle;
            var up=Vector3.up;
            void Buff(float seconds)
            {
                legendBuff20=id;legendAura20=seconds;
                StepLegends20(0);
            }
            void Cool(float amount){AlterHeat(hero,-amount);ice=Mathf.Max(ice,.54f);}
            void Glow(Vector3 p,float radius)
            {
                LegendSeal20(r,p,radius);
                ArsenalFX.Impact(p,id,5,true,up);
                fx.HitSound(id,5,p,false);
            }
            void Arc(Vector3 a,Vector3 b)
            {
                ArsenalFX.Shot(a,b,id,5,true);
                Beam(a,b,Op(gold,.85f),5,.15f);
            }
            Vector3 Offset(Vector3 origin,Vector3 delta)
            {
                if(Physics.Linecast(origin,origin+delta,out var h,Arena))
                    return h.point+h.normal*.09f;
                return origin+delta;
            }
            bool InReach20(Actor t,Vector3 p,float size)
                =>t!=hero&&t.alive&&(Chest(t)-p).sqrMagnitude<=size*size&&CanReach(p,Chest(t));
            void Beat(int count,float gap,System.Action<int> emit)
            {
                emit(0);
                for(int i=1;i<count;i++){int n=i;Later(gap*n,()=>emit(n));}
            }
            void Blast(Vector3 p,float size,float amount,LegendHit20 mode=heat,bool unique=false)
            {
                Glow(p,size);
                foreach(var t in team)
                {
                    if(!InReach20(t,p,size)||(unique&&r.Seen(t)))continue;
                    if(unique)r.Record(t);
                    LegendHitTarget20(r,t,p,amount,mode);
                }
            }
            void Lock(float damage,LegendHit20 mode=heat)
            {
                if(!lockOn.alive||!CanReach(eye,Chest(lockOn)))return;
                Arc(muzzle,Chest(lockOn));LegendHitTarget20(r,lockOn,eye,damage,mode);
            }
            void Chain(int count,float amount,float reach)
            {
                var origin=eye;
                Beat(count,.17f,i=>{
                    Actor next=i==0?lockOn:null;
                    if(i>0)
                    {
                        float closest=reach;
                        foreach(var t in team)
                        {
                            if(r.Seen(t)||!InReach20(t,origin,closest))continue;
                            next=t;closest=(Chest(t)-origin).magnitude;
                        }
                    }
                    if(next==null||!next.alive||!CanReach(origin,Chest(next)))return;
                    r.Record(next);
                    Arc(i==0?muzzle:origin,Chest(next));
                    var p=Chest(next);
                    LegendHitTarget20(r,next,origin,amount,i==0?heat:markFoe);
                    origin=p;
                });
            }
            void Line(Vector3 a,Vector3 b,float width,float amount,LegendHit20 mode=heat,bool unique=false)
            {
                b=Offset(a,b-a);
                Arc(a,b);
                foreach(var t in team)
                {
                    if(t==hero||!t.alive||(unique&&r.Seen(t))||ToSegment(Chest(t),a,b)>width||!CanReach(a,Chest(t)))continue;
                    if(unique)r.Record(t);
                    LegendHitTarget20(r,t,a,amount,mode);
                }
            }
            void RayStrike(float distance,float width,float amount,LegendHit20 mode=heat)
                =>Line(muzzle,muzzle+(aim-muzzle).normalized*distance,width,amount,mode);
            void Fan(float radius,float halfAngle,float amount,LegendHit20 mode=heat)
            {
                for(int i=-4;i<=4;i++)
                {
                    var p=Offset(at,Quaternion.AngleAxis(i*halfAngle/4,up)*forward*radius);
                    Beam(muzzle,p,tint,4,.2f);Hoop(p,.23f,gold,.21f);
                }
                foreach(var t in team)
                    if(InReach20(t,at,radius)&&Vector3.Angle(Horizontal(Chest(t)-at),forward)<=halfAngle)
                        LegendHitTarget20(r,t,at,amount,mode);
            }
            void Tripwire(float size,float amount,LegendHit20 mode,bool across=false)
            {
                bool fired=false;
                var start=Offset(aim,-side*size);var end=Offset(aim,side*size);
                var ground=Street(aim);
                During(3.8f,(age,dt)=>{
                    if(fired)return;
                    if(across)Beam(start,end,tint,4);
                    else Hoop(ground,size,Op(tint,.69f+.26f*Mathf.Cos(10*age)));
                    foreach(var t in team)
                    {
                        if(r.Seen(t)||!InReach20(t,aim,size+.05f)||(across&&ToSegment(Chest(t),start,end)>.91f))continue;
                        if(id==68)Blast(aim,size+1,amount,mode);
                        else {Glow(aim,size);LegendHitTarget20(r,t,aim,amount,mode);}
                        if(!across){fired=true;break;}
                        if(!r.Seen(t))r.Record(t);
                    }
                });
            }
            void Breach()
            {
                if(cover!=null&&cover.life>0)HitCover(cover,aim,d,cover.life,hero);
            }
            void Fuse(float seconds,float size,System.Action boom)
            {
                var p=Street(aim);
                During(seconds,(age,dt)=>Hoop(p,size*(1-age/seconds),tint,.05f,4));
                Later(seconds,boom);
            }
            if(Arsenal.IsThrow(id))Glow(aim,.9f);
            else if(Arsenal.IsDevice(id)&&id!=62&&id!=65&&id!=66)Arc(muzzle,aim);
            switch(id)
            {
                case 1:
                    for(int i=-1;i<=1;i+=2)
                    {
                        var p=Offset(muzzle,side*(.57f*i));
                        Line(p,p+(aim-p).normalized*35,.63f,9);
                    }
                    break;
                case 2: Lock(11,LegendHit20.Drag);break;
                case 3: Arc(muzzle,aim);RevealDevices(aim,6,4,hero);Blast(aim,6,8,markFoe);break;
                case 4: Buff(3);hero.Slide(forward,3);Fan(6,55,10,ram);break;
                case 5: Arc(muzzle,aim);Beat(2,.5f,i=>Blast(aim,3,9,i==1?push:heat));break;
                case 6: Buff(4);Lock(10,markFoe);break;
                case 7: Beat(3,.19f,i=>Fan(12,24,6,i==2?ram:heat));break;
                case 8: Chain(3,13,7);break;
                case 9: Arc(muzzle,aim);Tripwire(2.5f,16,trip);break;
                case 10: Arc(muzzle,aim);Blast(aim,3,12);Disrupt(aim,5,3,hero);Breach();break;
                case 11: Fan(10,64,13,push);break;
                case 12: RayStrike(13,1.26f,16,lift);break;
                case 13: Deflect20(at,6);Blast(at,6,15,push);break;
                case 14: Arc(muzzle,aim);Beat(2,.37f,i=>Blast(aim,4.2f,8,pull));break;
                case 15: Fan(7,40,17,ram);BreakWave(at,7,hero,forward);break;
                case 16: Beat(3,.15f,i=>Blast(Offset(aim,side*((i-1)*2.4f)),2.6f,7));break;
                case 17: Blast(at,5,12,lift);hero.KickUp(2.7f);break;
                case 18: Blast(at,5.4f,13,push);hero.KickUp(1.85f);hero.Slide(-forward,2.75f);break;
                case 19: Lock(5,trip);Later(.57f,()=>Lock(16));break;
                case 20: Beat(2,.38f,i=>Blast(Chest(hero),5,9));break;
                case 21: Lock(10);Later(.16f,()=>Lock(10));break;
                case 22: hero.cooldown=0;hero.Slide(forward,4);RayStrike(9,1,9,ram);break;
                case 23: Ghost(hero.Pos,tint,1.35f);hero.Slide(side,3.2f);RayStrike(18,.72f,12);break;
                case 24: Beat(4,.15f,i=>RayStrike(24,.82f,5));break;
                case 25: hero.KickUp(2.45f);hero.Slide(forward,3);Buff(1.4f);break;
                case 26: Smoke(hero.Pos,2,1.45f,tint);Buff(3);break;
                case 27: Arc(muzzle,aim);Beat(3,.34f,i=>Blast(aim,4.5f-i,6,i<2?pull:heat));break;
                case 28: Lock(13,lift);Footprints(lockOn,tint,4,true,true);break;
                case 29: Fan(10,52,13,push);hero.Slide(-forward,2.26f);break;
                case 30: hero.Resupply();supplyFlash=1;Buff(2);break;
                case 31: Beat(2,.68f,i=>RayStrike(95,.89f,11));break;
                case 32: Lock(16,LegendHit20.Drop);break;
                case 33: Fan(55,52,6,markFoe);break;
                case 34: Arc(muzzle,aim);Blast(aim,3,13,slow);break;
                case 35: Lock(8);Later(.3f,()=>Lock(8));Cool(5);break;
                case 36: Arc(muzzle,aim);Beat(2,.7f,i=>Blast(aim,4,7,markFoe));break;
                case 37:
                    Beat(3,.48f,i=>Line(Offset(aim,-side*5),Offset(aim,side*5),1,6));break;
                case 38: Arc(muzzle,aim);Blast(aim,4,12);Disrupt(aim,6,4,hero);break;
                case 39: hero.KickUp(2.6f);Buff(2);Blast(at,5,11);break;
                case 40:
                    Lock(5,markFoe);
                    Later(1,()=>{var p=lockOn.alive?Chest(lockOn):aim;if(CanReach(eye,p))Blast(p,3,17);});break;
                case 41:
                {
                    var p=muzzle;var ray=(aim-muzzle).normalized;float left=45;
                    for(int i=0;i<3;i++)
                    {
                        bool hit=Physics.Raycast(p,ray,out var h,left,Arena,QueryTriggerInteraction.Ignore);
                        var stop=hit?h.point+h.normal*.06f:p+ray*left;
                        Line(p,stop,.88f,18,heat,true);
                        if(!hit)break;
                        left-=h.distance;if(left<.1f)break;
                        ray=Vector3.Reflect(ray,h.normal);p=stop;Glow(p,.71f);
                    }
                    break;
                }
                case 42:
                    for(int i=-2;i<=2;i++)
                        Line(muzzle,muzzle+Quaternion.AngleAxis(i*13,up)*(aim-muzzle).normalized*23,.96f,17,heat,true);
                    break;
                case 43: RayStrike(24,1.05f,12);Later(.53f,()=>Blast(Chest(hero),4.7f,9,ram));break;
                case 44: Fan(13,51,14);hero.Slide(-side,3);break;
                case 45: Arc(muzzle,aim);Beat(3,.52f,i=>Blast(aim,3,6,i==0?trip:heat));break;
                case 46: Beat(3,.24f,i=>Blast(Offset(at,forward*(4+i*4)),2.28f,9,lift));break;
                case 47: RayStrike(24,1.95f,14,ram);break;
                case 48: Arc(muzzle,aim);Blast(aim,3,12);Smoke(Street(aim),2.4f,2,tint);break;
                case 49: for(int i=-1;i<=1;i+=2)Blast(Offset(aim,side*(i*1.6f)),3,9,push);break;
                case 50: Blast(at,4.4f,9,push);Later(.33f,()=>RayStrike(24,1.07f,12));break;
                case 51: Blast(aim,2.6f,10);Later(.46f,()=>Blast(aim,5,9));break;
                case 52: Line(at,aim,1.81f,13,slow);break;
                case 53:
                    for(int i=0;i<5;i++)Blast(Offset(aim,Quaternion.AngleAxis(72*i,up)*forward*2.3f),2.72f,18,heat,true);
                    break;
                case 54: Fuse(.65f,4,()=>{Blast(aim,4,17);BlastCover(aim,4,hero);});break;
                case 55: Line(at,aim,1.7f,15,ram);break;
                case 56: Smoke(Street(aim),3,1.6f,tint);Fuse(1.6f,3,()=>Blast(aim,3,21));break;
                case 57: Beat(2,.5f,i=>Blast(Offset(aim,side*(i*3.2f-1.6f)),2.96f,10));break;
                case 58: Beat(3,.35f,i=>Blast(aim,i==2?2.25f:4.55f,i==2?14:3,i==2?heat:pull));break;
                case 59: Beat(3,.18f,i=>Blast(aim,3,7));break;
                case 60: Tripwire(2.9f,16,lift);break;
                case 61: Tripwire(3.6f,14,trip,true);break;
                case 62: hero.KickUp(3);Blast(at,5,11,push);break;
                case 63: Beat(3,.73f,i=>{RevealDevices(aim,8,3,hero);Blast(aim,8,3,markFoe);});break;
                case 64: Tripwire(2.4f,14,LegendHit20.Bind);break;
                case 65: Chain(4,10,5.5f);break;
                case 66: guard12=Mathf.Max(guard12,2);Buff(2);break;
                case 67: Beat(3,.35f,i=>Blast(aim,2.4f+1.4f*i,5,markFoe));break;
                case 68: Ghost(Street(aim),tint,3.8f);Tripwire(2.5f,19,push);break;
                case 69: Beat(2,.87f,i=>Blast(aim,3,9,lift));break;
                case 70: Fuse(1,4.2f,()=>Blast(aim,4.2f,20,push));break;
                case 71: Cool(12);CoolZone(Street(at),2.7f,aqua);break;
                case 72: Buff(3);CoolZone(Street(at),3,tint,true);break;
                case 73: Cool(6);hero.Slide(forward,3.4f);Blast(at,3.2f,8);break;
                case 74: Lock(18,markFoe);break;
                case 75: RayStrike(30,1.17f,15);Breach();break;
                case 76: Cool(7);Blast(at,5.2f,9,push);break;
                case 77: Cool(8);Arc(muzzle,aim);Blast(aim,4,8,slow);CoolZone(Street(aim),3,aqua);break;
                case 78: Cool(8);Ghost(hero.Pos,tint,2);hero.Slide(-forward,3.45f);break;
                case 79:
                    int nearby=0;
                    foreach(var t in team)if(InReach20(t,at,7)){nearby++;Ping(t.Pos,tint,1);}
                    Cool(6+2*Mathf.Min(nearby,4));LegendSeal20(r,at,7);break;
                case 80: if(Climate.Inside(at))Fan(11,46,16);else RayStrike(50,.95f,19);break;
                case 81: Lock(8);for(int i=1;i<=3;i++)Later(.46f*i,()=>Lock(4));break;
                case 82: Fan(10,54,8,lift);Later(.35f,()=>Fan(10,54,9,push));break;
                case 83: RayStrike(98,.74f,13);Blast(aim,3.2f,9);break;
                case 84: Blast(aim,3.35f,13);Later(.38f,()=>Blast(aim,5,8,push));break;
            }
        }
    }
}
