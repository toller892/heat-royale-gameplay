using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Input is edge-triggered. Release never clears the latch. Binding it to
        // the weapon keeps auto-selection from inheriting another gun's aim.
        int sightGun,sightWeapon;
        bool aiming;
        float raiseTime;
        Vector3 focusVector;
        static readonly Vector3 ShoulderOffset=new Vector3(.76f,.36f,-3.85f);
        bool CanSight => phase==Phase.Fight && hero.alive && hero.armed && (hero.IsGun||hero.WeaponId(hero.weapon)==53||hero.WeaponId(hero.weapon)==57)
            && !hero.Reloading && hero.sip<=0 && hero.dash<=0 && !quickLob;
        static float Optics(int id)
        {
            switch(id)
            {
                case 86:case 31:return 6;
                case 32:return 3;
                case 34:case 37:return 5;
                case 35:return 2.5f;
                case 36:return 3.5f;
                case 39:return 2;
                case 40:return 7;
                default:return 4;
            }
        }
        bool ScopeEquipped=>Arsenal.IsScope(sightWeapon);
        float ScopePower=>Optics(sightWeapon);
        float Magnifier => ScopeEquipped?zoom:0;
        bool InScope => Magnifier>=.52f;
        float AimScale => ScopeEquipped ? 1/(1+(ScopePower-1)*zoom) : Mathf.Lerp(1,1.06f/1.84f,zoom);
        void ClickSight()
        {
            EndExam();if(!CanSight)return;
            opening=false;
            if(aiming)LowerSight();
            else
            {
                if(sightGun!=hero.weapon||sightWeapon!=hero.WeaponId(hero.weapon))
                {
                    ClearSight();
                    sightGun=hero.weapon;sightWeapon=hero.WeaponId(sightGun);
                    // One point in camera space, never a reference to a target.
                    // It follows player input, not the enemy, after this frame.
                    if(ScopeEquipped)
                    {
                        focusVector=Quaternion.Inverse(clearView)*(camTarget-hero.Eye);
                        if(focusVector.z<.1f)focusVector=Vector3.forward;
                    }
                }
                aiming=true;
            }
            fx.SightClick(hero.Eye,aiming);
        }
        float ShoulderSpace(Vector3 eye,Vector3 offset)
        {
            float d=offset.magnitude;
            if(Physics.SphereCast(eye,.19f,offset/d,out var wall,d,Arena))
                return Mathf.Clamp01(Mathf.Max(.01f,wall.distance-.06f)/d);
            return 1;
        }
        void LowerSight()
        {
            // Invert the shoulder projection at the *new* depth on exit. A shot
            // after panning from a distant rooftop to a close prop stays on line.
            if(aiming && !fps && Magnifier>=.999f)
            {
                Vector3 d=camTarget-hero.Eye;
                float h=new Vector2(d.x,d.z).magnitude;
                if(h>1.05f && Mathf.Abs(pitch)<75)
                {
                    var rest=Quaternion.Euler(-pitch-kick,yaw+kickYaw,kickRoll);
                    var offset=ShoulderOffset*ShoulderSpace(hero.Eye,rest*ShoulderOffset);
                    float depth=Mathf.Sqrt(h*h-offset.x*offset.x);
                    float newYaw=Mathf.Atan2(d.x,d.z)-Mathf.Asin(offset.x/h);
                    float newPitch=Mathf.Atan2(d.y,depth)-Mathf.Asin(offset.y/Mathf.Sqrt(depth*depth+d.y*d.y));
                    yaw+=Mathf.DeltaAngle(yaw,newYaw*Mathf.Rad2Deg-kickYaw);
                    pitch=Mathf.Clamp(newPitch*Mathf.Rad2Deg-kick,-78,77);
                    focusVector=Quaternion.Inverse(Quaternion.Euler(-pitch-kick,yaw+kickYaw,kickRoll))*d;
                }
            }
            if(sightWeapon==31&&charge>0)
            {
                if(hero.Grade(sightGun)>=4)chargeExpiry=clock+1;
                else charge=0;
            }
            aiming=false;
        }
        void ClearSight()
        {
            if(aiming)LowerSight();
            sightGun=sightWeapon=0;raiseTime=zoom=0;
            lens.scope=0;
            hero.model.aim01=arms.aim01=0;
        }
        void ChangeCamera()
        {
            EndExam();ClearSight();fps=!fps;RefreshView();
        }
        void AdvanceSight(float dt)
        {
            if(sightGun==0)return;
            if(hero.weapon!=sightGun||!hero.alive||hero.WeaponId(sightGun)!=sightWeapon){ClearSight();return;}
            if(aiming && !CanSight)LowerSight();
            float seconds=aiming?(ScopeEquipped?.205f:.135f):.122f;
            raiseTime=Mathf.MoveTowards(raiseTime,aiming?1:0,dt/seconds);
            zoom=Mathf.SmoothStep(0,1,raiseTime);
            if(!aiming && raiseTime<=0)ClearSight();
        }
        float ScopeFov(float degrees,float blend)
        {
            return 2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(degrees*.5f*Mathf.Deg2Rad)/(1+(ScopePower-1)*blend));
        }
        void PositionSight(float dt)
        {
            bool near=fps && phase!=Phase.Over;
            float optic=Magnifier;
            var q=Quaternion.Euler(-pitch-kick,yaw+kickYaw,kickRoll);
            Vector3 eye=ViewEye(dt,near);
            if(!near)eye.y-=hero.cameraLift;
            float normal=near?72:67;
            float fov=optic>0?ScopeFov(normal,optic):normal-zoom*21;
            hands.fieldOfView=58-zoom*2;
            world.fieldOfView=phase==Phase.Over?67:fov+hero.dash*6;
            hands.enabled=near&&!InScope;
            lens.scope=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.39f,.86f,optic));
            var at=eye;
            if(!near)
            {
                Vector3 off=q*ShoulderOffset;
                off*=ShoulderSpace(eye,off);
                at+=off;
                bool show=hero.alive && off.magnitude*(1-optic)>.86f && !InScope;
                if(hero.model.Root.gameObject.activeSelf!=show)hero.model.Root.gameObject.SetActive(show);
            }
            if(!near)ExamShoulder(eye,ref at,ref q);
            if(optic>0)
            {
                // The lens physically approaches the eye. No sideways peek past
                // solid cover, and no moving footstep or landing offset at 4x.
                at=Vector3.Lerp(at,hero.Eye,optic);
                var rayToFocus=hero.Eye+q*focusVector-at;
                if(Vector3.Dot(rayToFocus,q*Vector3.forward)>.05f)
                    q=Quaternion.LookRotation(rayToFocus,q*Vector3.up);
            }
            world.transform.SetPositionAndRotation(at,q);
        }
    }

    public sealed partial class Juice
    {
        public void SightClick(Vector3 position,bool up)
            =>Foley(up?10:12,position,.22f,false,up?1.75f:1.19f);
    }
}

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void ScopeHud()
        {
            float mid=.5f*W,my=.5f*H;
            float gap=Mathf.Min(mid-108,.475f*H+50);
            float l=mid-gap,r=mid+gap;
            float distance=Vector3.Distance(hero.Eye,camTarget);
            Color muted=Op(pale,.76f);
            int q=hero.Grade(sightGun);
            var level=Arsenal.Level(sightWeapon,q);
            string gunTitle=NameOf(sightWeapon);
            Text(l-89,my-94,178,34,gunTitle,gunTitle.Length>=13?14:18,Arsenal.Tint(q),!Zh);
            Text(l-88,my-66,176,56,ScopePower.ToString("0.#")+"X",45,snow,true);
            Tile(l-35,my+4,70,2,Op(pale,.37f));
            Text(l-83,my+10,166,47,distance>level.reach?level.reach.ToString("0.#")+"+ M":distance.ToString("0.0")+" M",28,distance>level.reach?coral:aqua,true);
            Text(l-84,my+53,168,28,T("RANGE","目标距离"),15,muted);
            Text(r-89,my-94,178,34,T("CHARGE","弹匣"),17,gold);
            Text(r-89,my-66,178,56,hero.Loaded+" / "+(practice?"∞":hero.Spare.ToString()),36,hero.Loaded==0?coral:snow,!practice);
            float width=100f/level.mag;
            for(int i=0;i<level.mag;i++)Tile(r-49+width*i,my+3,width-2,7,i<hero.Loaded?gold:Op(pale,.23f),2);
            Tile(r-49,my+19,97,3,Op(pale,.24f));
            Tile(r-49,my+19,97*Mathf.Clamp01(1-hero.trigger/level.interval),3,aqua);
            Text(r-88,my+30,176,37,hero.Loaded==0?T("EMPTY","空弹匣"):hero.trigger>0?T("CYCLING","蓄能中"):T("READY","就绪"),17,hero.Loaded==0?coral:aqua);
            // Always show heat and round information without covering the lens.
            int remaining=Mathf.CeilToInt(Duration-clock);
            Text(32,23,225,40,practice?T("RANGE","试枪场"):left+" / 16     "+(remaining/60).ToString("00")+":"+(remaining%60).ToString("00"),24,snow,true,TextAnchor.MiddleLeft);
            Text(W-295,24,262,36,T("RMB   /   EXIT SCOPE","右键    退出瞄准镜"),17,pale,false,TextAnchor.MiddleRight);
            Text(32,H-81,190,45,hero.heat.ToString("0.0")+"°C",31,hero.heat>=80?coral:aqua,true,TextAnchor.MiddleLeft);
            Tile(32,H-35,145,5,Op(pale,.32f),2);
            Tile(32,H-35,145*hero.heat/100,5,hero.heat>=80?coral:aqua,2);
            Text(W-280,H-72,244,43,practice?T("B   /   NEXT COVER","B    切换破坏练习"):Climate.Outside(hero.Pos)?T("LEAVE THE HEAT","快回安全区"):T("F   /   ICED LIME  ","F    冰青柠  ")+" × "+hero.drinks,17,!practice&&Climate.Outside(hero.Pos)?coral:pale,false,TextAnchor.MiddleRight);
            if(coverAim!=null)
            {
                string name=coverAim.kind==CoverKind.Pane?T("GLASS","玻璃"):coverAim.kind==CoverKind.Produce?T("FRUIT STAND","水果摊"):T("CRATE","木箱");
                Text(l-95,my+92,190,26,name,16,gold);
                Tile(l-41,my+122,82,4,Op(pale,.36f),2);
                Tile(l-41,my+122,82*coverAim.life/coverAim.full,4,gold,2);
            }
            DrawTags();DrawImpact(mid,my);
            if(mark>0)Crosshair(mid,my);else AbilityHud(mid,my);
        }
        void Crosshair(float mid,float my)
        {
            AbilityHud(mid,my);
            if(hero.armed)
            {
                float spread=mark>0?12:Mathf.Lerp(7,4,zoom);
                for(int j=0;j<4;j++)
                {
                    var old=GUI.matrix;Around(mid,my,j*90+(mark>0?45:0));
                    Tile(mid-2.5f,my-spread-10,5,11,ink,2);
                    Tile(mid-1.3f,my-spread-9,2.6f,9,mark>0?ImpactColor:zoom>.95f?aqua:snow,1);
                    GUI.matrix=old;
                }
            }
            if(!InScope){Tile(mid-3,my-3,6,6,ink,3);Tile(mid-2,my-2,4,4,snow,2);}
        }
    }
}
