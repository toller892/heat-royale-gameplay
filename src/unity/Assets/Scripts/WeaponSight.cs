using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void AbilityHud(float x,float y)
        {
            if(!hero.armed||!hero.alive||Event.current.type!=EventType.Repaint)return;
            int id=hero.WeaponId(hero.weapon),q=hero.Grade(hero.weapon);
            if(id<=0)return;
            var s=Traits(hero);var c=Arsenal.Tint(q);
            bool epic=q>=4;
            string caption=s.signEnd>clock?s.sign:"";
            if(id==6)
            {
                if(s.focus>=.4f&&epic&&coverAim!=null)caption=T("BREAKABLE","可击破");
            }
            if(id==2&&s.nextUse>clock)caption=T("REEL ","牵引 ")+(s.nextUse-clock).ToString("0.0")+" s";
            if(id==4&&s.sail>=1)caption=T("SAIL","满帆");
            if(id==10&&epic&&coverAim!=null)
            {
                int n=Mathf.CeilToInt(coverAim.life/(9*hero.PowerScale*(s.cover==coverAim?Mathf.Min(2,1+s.wallCount*.5f):1)));
                caption=T("DRILL  × ","钻击  × ")+n;
            }
            if(id==12&&epic)for(int k=-1;k<=1;k+=2)Tile(x-4,y+40*k,8,2,c);
            if(id==19&&Mathf.Abs(Vector3.Distance(hero.Eye,camTarget)-(q==5&&aiming?8:5))<.75f)
                Tile(x-8,y+19,16,2,gold);
            if((id==21||id==23)&&epic)
            {
                int side=id==21?(clock-s.last>.5f||s.shots%2==0?1:-1):s.side;
                Tile(x+side*27-2,y-7,4,14,c,2);
            }
            if(id==27&&epic)
            {
                float rad=Mathf.Max(4,22-(s.shots/6)*7);
                Tile(x+Mathf.Cos(s.shots*Mathf.PI/3)*rad-2,y+Mathf.Sin(s.shots*Mathf.PI/3)*rad-2,4,4,c,2);
            }
            if(id==29&&epic&&clock-s.attacked<1&&s.attacker!=null)
                caption=Vector3.Distance(hero.Pos,s.attacker.Pos).ToString("0.0")+" m";
            if(id==31||id==75)
            {
                float progress=charge/(id==31?.8f:.5f);
                if(charge>0)
                {
                    Tile(x-54,y+26,108,7,ink,3);Tile(x-53,y+27,106*progress,5,progress>=.999f?gold:aqua,2);
                    caption=progress>=.999f?T("RELEASE","松开射击"):T("CHARGING","蓄力");
                }
                else if(hero.trigger<=0&&!hero.Reloading)caption=T("HOLD TO CHARGE","按住左键蓄力");
                if(id==75&&epic&&hero.heat>=98)caption=T("HEAT LIMIT","高温警告");
            }
            if(id==37&&epic&&InScope&&!practice)
                caption=T("CLOSE  ","圈线  ")+Mathf.Max(0,weather.boundary-clock).ToString("0")+" s";
            if(id==38&&InScope)
            {
                foreach(var other in team)
                {
                    if(other==hero||Traits(other).shotUntil<=clock)continue;
                    var delta=Traits(other).shotAt-hero.Pos;
                    var old=GUI.matrix;
                    Around(x,y,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg-yaw);
                    Tile(x-2,y-.38f*H,4,epic&&delta.sqrMagnitude<484?22:11,coral,2);
                    GUI.matrix=old;
                }
            }
            if(id==48&&heldTrigger&&clock-s.last<.6f)caption=T("GUIDING","引导中");
            if((id==8||id==40)&&epic&&s.markEnd>clock)
                caption=(s.markEnd-clock).ToString("0.0")+" s";
            if(id==71)caption=T("COLD  ","冷气  ")+s.chill+" / 3"+(s.chill==3?T("   R   VENT","   R  释冷"):"");
            if(id==72&&s.ticket)caption=T("SHADE","遮阳")+(epic?"   "+(weather.Rate(hero.Pos)*2).ToString("+0.0;-0.0;0.0")+"°C":"");
            if(id==76&&clock-s.last>=1&&s.nextUse<=clock)caption=T("COOLING","散热就绪");
            if(id==77&&epic&&weather.nextSky>=0&&weather.next-clock<=3)caption=WeatherLabel(weather.nextSky);
            if(id==78&&epic&&hero.Overdrive&&!Physics.Raycast(hero.Pos+Vector3.up*.38f-Horizontal(Sightline(hero)),Vector3.down,1,Arena))
                caption=T("LEDGE","后方悬空");
            if(id==80&&epic)caption=Climate.Inside(hero.Pos+Horizontal(Sightline(hero)))?T("FAN","三针"):T("LINE","直射");
            if((id==83&&!aiming||id==20)&&s.alias>clock)
            {
                var delta=s.wallA-hero.Pos;
                var old=GUI.matrix;Around(x,y,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg-yaw);
                Tile(x-2,y-107,4,15,c,2);GUI.matrix=old;
            }
            if(!string.IsNullOrEmpty(caption))
            {
                // Keep scope hints clear of the sight line and head hitbox.
                float labelY=InScope?y+.29f*H:y+71;
                Tile(x-85,labelY,170,25,Op(ink,.82f),8);
                Text(x-85,labelY-1,170,26,caption,14,c);
            }
        }
        void PreviewAbility()
        {
            lens.prowl=lens.glare=lens.dew=0;
            if(!hero.alive||!hero.armed||hero.Reloading)return;
            int id=hero.WeaponId(hero.weapon),q=hero.Grade(hero.weapon);
            if(id<=0)return;
            bool epic=q>=4;
            Vector3 p=hero.Eye,d=Sightline(hero);
            var s=Traits(hero);
            if(id==6)
            {
                lens.prowl=Mathf.SmoothStep(0,1,(s.focus-.34f)/.15f);
                lens.glare=Mathf.Clamp01((s.glare-clock)*2);
            }
            if(id==36&&epic)lens.dew=zoom;
            float limit=Arsenal.Level(id,q).reach;
            float reach=Mathf.Min(limit,Vector3.Distance(p,camTarget));
            var edge=p+d*reach;
            var color=Arsenal.Tint(q);
            var across=Vector3.Cross(Vector3.up,d).normalized;
            if(id==2&&reeling)Beam((fps?arms:hero.model).Muzzle,edge,color,2);
            if(id==2&&epic&&aiming&&reach<limit-.1f)Hoop(edge,.24f,coral);
            if(id==9)
            {
                if(s.wallCount>=1)Hoop(s.wallA,.18f,color);
                if(s.wallCount==2)
                {
                    Beam(s.wallA,s.wallB,color);
                    if(epic){Beam(s.wallB,edge,color);Beam(edge,s.wallA,color);}
                }
            }
            if(id==13&&epic)Hoop(Street(edge+d),.46f,color);
            if(id==15&&epic)
                foreach(var cover in covers)
                    if(cover.life>0&&(cover.center-p).sqrMagnitude<limit*limit&&
                      Vector3.Dot(cover.center-p,d)>0&&Mathf.Abs(Vector3.Dot(cover.center-p,across))<2.6f)
                        Hoop(cover.center,.76f,gold);
            if(id==17&&epic)Hoop(Street(hero.Pos+Vector3.up*.32f+Horizontal(d)*limit),.44f,color);
            if(id==25&&epic&&hero.velocity.y<-.1f)Hoop(Street(hero.Pos),.38f,color);
            if(id==32&&InScope)
                foreach(var t in team)
                {
                    if(t==hero||!t.alive||t.grounded||!CanReach(p,t.Eye))continue;
                    float v=t.velocity.y;
                    var point=t.Pos+Horizontal(t.velocity)*(v+Mathf.Sqrt(v*v+46*Mathf.Max(0,t.Pos.y-Street(t.Pos).y)))/23f;
                    Hoop(Street(point),.53f,color);
                    if(epic&&v>0)Hoop(t.Pos+Vector3.up*v*v/46+Horizontal(t.velocity)*v/23,.32f,color);
                }
            if(id==37&&InScope&&!practice)
                Hoop(weather.nextCenter+Vector3.up*.18f,weather.nextRadius,gold);
            if((id==41||id==47&&epic)&&aiming)
            {
                var source=p;var incoming=d;
                BarrelPath19(hero,LaunchTip19(hero),ref source,ref incoming,limit);
                if(Trace(new Ray(source,incoming),hero,limit,out var h,out var target)&&target==null&&
                    !coverByCollider.ContainsKey(h.collider))
                {
                    var start=h.point+h.normal*.07f;
                    var reflect=id==41?Vector3.Reflect(incoming,h.normal):
                        Horizontal(Vector3.ProjectOnPlane(incoming,h.normal)).normalized;
                    float length=limit-h.distance;
                    if(Trace(new Ray(start,reflect),hero,length,out var stop,out _))length=stop.distance;
                    Beam(start,start+reflect*length,color,2);
                    if(epic)Hoop(start+reflect*length,.21f,color);
                }
            }
            if(id==44&&aiming&&epic&&Mathf.Abs(Vector3.Dot(hero.velocity,across))>.3f)
            {
                var source=p;var incoming=d;
                float distance=BarrelPath19(hero,LaunchTip19(hero),ref source,ref incoming,limit);
                Hoop(source+incoming*(distance*.5f)+across*Mathf.Sign(Vector3.Dot(hero.velocity,across))*
                    Mathf.Min(2.05f,distance*.2f),.21f,color);
            }
            if(id==45&&epic&&aiming&&d.y>.12f)Hoop(Street(edge-Vector3.up*.12f),1.5f,color);
            if(id==69&&epic)
            {
                Vector3 pad=Street(edge-d*.15f);
                float ceiling=Physics.Raycast(pad,Vector3.up,out var h2,4,Arena)?h2.distance:4;
                Beam(pad,pad+Vector3.up*ceiling,color,2);
            }
            if(id==74&&aiming)
            {
                foreach(var t in team)
                    if(t!=hero&&t.alive&&t.heat>=80&&CanReach(p,t.Eye)&&!Obscured(p,t.Eye))
                    {
                        var c=epic&&t.Overdrive?coral:gold;
                        Hoop(t.Pos+Vector3.up*.1f,.48f,c);Hoop(t.Eye+Vector3.up*.37f,.22f,c);
                    }
            }
            if(id==82&&epic&&aiming)
            {
                for(int i=-1;i<=1;i+=2)
                {
                    Vector3 a=Street(p);
                    var dir=Quaternion.AngleAxis(24*i,Vector3.up)*d;
                    float max=Physics.Raycast(p,dir,out var sweep,limit,Arena)?sweep.distance:limit;
                    Beam(a,Street(p+dir*max),color);
                }
            }
            if(Arsenal.IsThrow(id)&&hero.bombCD<=0&&hero.sip<=0&&d.sqrMagnitude>.5f)
            {
                LobPlan19(hero,d,limit,out var release,out var goal,out float flight);
                Vector3 prev=release;
                int cuts=Mathf.Clamp(Mathf.CeilToInt(flight*24),9,32);
                for(int k=1;k<=cuts;k++)
                {
                    var at=LobPoint19(release,goal,flight,k/(float)cuts);
                    var delta=at-prev;
                    bool hit=Trace(new Ray(prev,delta.normalized),hero,delta.magnitude+.02f,out var info,out _);
                    if(hit)at=info.point-delta.normalized*.085f;
                    Beam(prev,Vector3.Lerp(prev,at,.64f),Color.Lerp(color,snow,.42f),2);
                    prev=at;
                    if(hit)break;
                }
                // This marks the first landing, not a predicted post-bounce blast.
                var land=Street(prev);
                Hoop(land,.32f,color,.04f,3);
                if(epic)
                {
                    float radius=id switch {51=>4,54=>3.9f,56=>3.2f,59=>3,84=>4.9f,_=>0};
                    if(radius>0)Hoop(land,radius,color);
                }
            }
        }
    }
}
