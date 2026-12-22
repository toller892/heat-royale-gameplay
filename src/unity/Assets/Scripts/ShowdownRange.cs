using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        bool practice,studyShots;
        // Affect only the exercise clock. Camera input, interface, audio and
        // normal matches keep their real-time response.
        float DrillStep(float dt)=>practice&&studyShots?dt*.2f:dt;
        void RangeSlow(bool active)
        {
            studyShots=practice&&active;
            fx.trails.study=studyShots;
            if(oracleBus21)oracleBus21.pitch=studyShots?.2f:1;
        }
        void InspectionHud()
        {
            int id=hero.WeaponId(hero.weapon);
            Color color=Arsenal.Tint(hero.Grade(hero.weapon));
            Panel(24,24,316,73,12);
            Tile(24,36,5,49,color,2);
            if(id!=0)Thumb(id,new Rect(35,30,114,58));
            Text(156,29,171,35,NameOf(id),Zh?20:17,snow,true,TextAnchor.MiddleLeft);
            Text(156,60,171,24,id==0?"":Arsenal.Get(id).id+"   /   "+Quality(hero.Grade(hero.weapon)),15,color,true,TextAnchor.MiddleLeft);
            Panel(W-282,24,258,73,12);
            Text(W-272,30,238,30,T("0.2×   /   J   NORMAL SPEED","0.2×   ·   J 恢复原速"),18,aqua,true);
            Text(W-272,59,238,28,T("U    ARMORY      V    CAMERA","U   武器库       V   切换视角"),15,snow);
            if(hero.Reloading)Text(W*.5f-80,H-102,160,34,T("RELOADING","换弹中"),17,snow,true);
            else if(hero.shot<=.01f)Crosshair(W*.5f,H*.5f);
            if(nearMyth!=null)WorkshopHud();
        }
        // Keep the practice arena's zone and inventory fixed, including during rain.
        static readonly int[] RangeSkies={0,3,2};
        int rangeSky;
        void CycleRangeWeather() => rangeSky=(rangeSky+1)%RangeSkies.Length;
        // Same weapons, cameras, heat, collision and respreading explosions as the market.
        // This drill just isolates 3 targets and resets them after an elimination.
        float resetTargets,rangeHeat;
        void CycleRangeHeat()
        {
            rangeHeat=hero.heat<80?84:hero.heat<90?94:hero.heat<97?99:36.5f;
            hero.heat=rangeHeat;
            hero.drinks=rangeHeat>=80?1:0;
            hero.sip=0;announceUntil=0;
            fx.Sound(0,hero.Eye,false);
        }
        void Range()
        {
            rangeSky=0;Begin(true);rangeHeat=36.5f;coverDrill=-1;
            drops.Hide();practice=true;opening=false;resetTargets=0;
            pitch=fps?-2.4f:-3.36f;yaw=fps?0:-5.31f;
            for(int w=1;w<=4;w++)ArmSlot(hero,w,80+w,1,true);
            hero.parts=6;hero.cores=1;
            foreach(var l in items){l.available=false;l.root.gameObject.SetActive(false);}
            foreach(var a in team)if(a!=hero)
            {
                a.alive=false;a.body.enabled=false;a.model.Root.gameObject.SetActive(false);
            }
            Targets();
            arms.Equip(1);
            CameraPose(.016f);
        }
        void Targets()
        {
            ClearFalls();
            for(int i=1;i<=3;i++)
            {
                var a=team[i];
                a.Spawn(new Vector3(i==1?0:i==2?-2.6f:2.6f,0,i==1?-2.8f:-2.15f));
                a.body.transform.rotation=Quaternion.Euler(0,180,0);
                a.yaw=180;a.heat=i==1?72:74;
                a.Animate(clock,.016f);
            }
            left=4;resetTargets=0;Physics.SyncTransforms();
        }
        // Align both help strips with the field instruments. Keep grouped
        // shortcuts on the same row, leaving the targets and reticle clear.
        void RangeHud()
        {
            void Hint(float x,float y,string key,string title,Color accent)
            {
                KeyHint232(x,y+5,45,key,accent);
                Text(x+54,y,195,30,title,15,snow,!Zh,TextAnchor.MiddleLeft);
            }
            FieldArt232(22,20,253,103,0,288,448,224,Color.white);
            Mark22(14,52,48,29,aqua);
            Text(75,25,90,45,T("RANGE","试枪场"),21,snow,true,TextAnchor.MiddleLeft);
            Tile(159,35,1,26,Op(pale,.34f));
            Text(164,24,99,46,hero.eliminations+"  KO",22,gold,true);
            Tile(37,73,222,1,Op(pale,.24f));
            Hint(37,80,"G",T("WEATHER","切换天气"),aqua);
            Text(158,80,101,30,WeatherLabel(RangeSkies[rangeSky]),16,rangeSky==2?gold:aqua,true,TextAnchor.MiddleRight);

            bool mythic=hero.Grade(hero.weapon)==6;
            FieldArt232(22,127,253,115,0,288,448,224,Color.white);
            Hint(37,137,"U",T("ARMORY","武器库"),gold);
            Text(172,137,86,30,Arsenal.Total.ToString(),18,gold,true,TextAnchor.MiddleRight);
            Hint(37,169,"[    ]",T("SWITCH WEAPON","上一款 / 下一款"),pale);
            if(mythic)Text(37,200,220,30,T("MYTHIC  /  FIXED GRADE","神话   /   固定品质"),15,Arsenal.Tint(6),true);
            else Hint(37,200,",    .",T("SWITCH GRADE","切换品质"),pale);
            Ribbon232(22,247,253,42);
            Hint(37,252,"J",T("SLOW MOTION","弹道慢放"),aqua);
            Text(203,252,56,30,"0.2×",17,aqua,true,TextAnchor.MiddleRight);

            float right=W-299;
            FieldArt232(right,20,277,213,0,288,448,224,Color.white);
            float l=right+14,r=right+145;
            Hint(l,30,"1 – 4",T("GEAR","换武器"),gold);
            Hint(r,30,"V",T("CAMERA","切视角"),gold);
            if(hero.IsMelee)Hint(l,61,"LMB",T("SLASH   /   HOLD FOR 3","挥刀   /   按住三连斩"),pale);
            else if(hero.weapon==4){
                Hint(l,61,"LMB",T("THROW","投掷"),pale);
                Hint(r,61,"Q",T("QUICK","快投"),pale);
            }else{
                Hint(l,61,"SPACE",T("JUMP","跳跃"),pale);
                Hint(r,61,"R",T("RELOAD","换弹"),pale);
            }
            Hint(l,92,"H",T("HEAT","调体温"),pale);
            Hint(r,92,"F",T("ICED LIME","喝冷饮"),pale);
            Hint(l,123,"B",T("BREAKABLE COVER","切换破坏练习"),pale);
            if(hero.IsMelee){
                Hint(l,154,"RMB",T("LUNGE","突斩"),gold);
                Hint(r,154,"C",T("TIDE CUT","回澜斩"),gold);
            }else if(hero.weapon==4)Text(l,154,246,30,T("THROW   /   ARC PREVIEW","投掷    /    抛物线预判"),15,gold,true);
            else Hint(l,154,"RMB",T("AIM  /  SNIPER 2–7×","切换瞄准   /   狙击 2–7 倍"),gold);
            Tile(l,187,247,1,Op(pale,.22f));
            Hint(l,191,"T",T("RESET","重置"),pale);
            Hint(r,191,"ESC",T("LOBBY","返回大厅"),pale);
            Ribbon232(right,237,277,40);
            Hint(l,241,"Y",T("INSPECT WEAPON","检视武器"),Arsenal.Tint(hero.Grade(hero.weapon)));
        }
    }
}
