using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        bool armoryOpen;
        int catalogId=1,catalogRank=1,viewId,viewRank;
        Texture2D weaponAtlas,mythAtlas;
        Camera showcaseCam;
        RenderTexture showcaseFrame;
        Transform showroom,sample;
        float inspectYaw;
        readonly int[] presets={0,1,19,31,60},previewGrades={0,2,3,4,5};
        static readonly string[] EnglishTiers={"COMMON","ADVANCED","ELITE","EPIC","LEGENDARY","MYTHIC"};
        static readonly string[] Categories={"ASSAULT","CLOSE","RAPID","PRECISION","BANK","THROW","DEVICES","THERMAL","CLASSICS"};
        string Quality(int q)=>Zh?Arsenal.Quality(q):EnglishTiers[q-1];
        int PreviewId(int gun)=>presets[gun];
        int PreviewRank(int gun)=>previewGrades[gun];
        void InitArmory()
        {
            var src=Resources.Load<TextAsset>("ArsenalAtlas");
            weaponAtlas=new Texture2D(2,2,TextureFormat.RGBA32,true);
            ImageConversion.LoadImage(weaponAtlas,src.bytes,true);
            weaponAtlas.wrapMode=TextureWrapMode.Clamp;weaponAtlas.filterMode=FilterMode.Trilinear;
            Resources.UnloadAsset(src);
            src=Resources.Load<TextAsset>("MythicThumbs");
            mythAtlas=new Texture2D(2,2,TextureFormat.RGBA32,true);
            ImageConversion.LoadImage(mythAtlas,src.bytes,true);
            mythAtlas.wrapMode=TextureWrapMode.Clamp;mythAtlas.filterMode=FilterMode.Trilinear;
            Resources.UnloadAsset(src);
        }
        void Thumb(int id,Rect area)
        {
            if(id<1)return;
            if(id==92){ArsenalArt.OracleIcon21(area);return;}
            if(id==91){ArsenalArt.HelioIcon20(area);return;}
            if(Arsenal.IsMelee(id)){ArsenalArt.BladeIcon19(area);return;}
            if(Arsenal.IsMythic(id))
            {
                GUI.DrawTextureWithTexCoords(area,mythAtlas,new Rect((id-85)*.2f,0,.2f,1));return;
            }
            int i=id-1;
            GUI.DrawTextureWithTexCoords(area,weaponAtlas,new Rect((i%12)/12f,(6-i/12)/7f,1f/12,1f/7));
        }
        void DisposeArmory()
        {
            if(weaponAtlas)Destroy(weaponAtlas);
            if(mythAtlas)Destroy(mythAtlas);
            if(mythBeam)Destroy(mythBeam);
            if(lightColumn)Destroy(lightColumn);
            if(showcaseFrame){showcaseFrame.Release();Destroy(showcaseFrame);}
        }
        void OpenArmory()
        {
            EndExam();
            StopSkillSound12();
            PauseSun20(true);PauseApollo21(true);
            if(practice&&hero.armed)
            {
                catalogId=hero.WeaponId(hero.weapon);catalogRank=hero.Grade(hero.weapon);
                ClearSight();StopUpgrade();
            }
            if(!showroom)
            {
                showroom=Art.Group(transform,"Armory • turntable",Vector3.down*42);
                showroom.gameObject.layer=12;
                showcaseCam=Art.Group(showroom,"Product camera",Vector3.back*4).gameObject.AddComponent<Camera>();
                showcaseCam.cullingMask=1<<12;showcaseCam.orthographic=true;
                showcaseCam.nearClipPlane=.05f;showcaseCam.farClipPlane=8;
                showcaseCam.clearFlags=CameraClearFlags.SolidColor;showcaseCam.backgroundColor=Color.clear;
                showcaseCam.allowHDR=false;showcaseCam.depth=-20;
                showcaseFrame=new RenderTexture(1120,400,24,RenderTextureFormat.ARGB32){antiAliasing=4};
                showcaseFrame.Create();showcaseCam.targetTexture=showcaseFrame;
                showcaseCam.aspect=2.8f;
                sample=ArsenalArt.Spawn(showroom,catalogId,catalogRank);
            }
            showroom.gameObject.SetActive(true);
            Release();spinning=false;armoryOpen=true;inspectYaw=0;Turntable();
        }
        void Turntable()
        {
            if(viewId!=catalogId||viewRank!=catalogRank)
            {
                viewId=catalogId;viewRank=catalogRank;
                ArsenalArt.Assign(sample,viewId,viewRank);inspectYaw=0;
            }
            var bounds=ArsenalArt.Shape(viewId,viewRank).mesh.bounds;
            sample.localRotation=Quaternion.Euler(-9,106+inspectYaw+Mathf.Sin(Time.unscaledTime*.94f)*10,-3);
            sample.localPosition=-(sample.localRotation*bounds.center);
            var e=bounds.extents;
            showcaseCam.orthographicSize=Mathf.Max(e.y+.19f*e.z,e.z/2.48f,e.x)*1.12f;
        }
        void CloseArmory()
        {
            armoryOpen=false;PauseSun20(false);PauseApollo21(false);showroom.gameObject.SetActive(false);
            if(practice)SetMouse();
        }
        void Browse(int id)
        {
            catalogId=id;
            if(Arsenal.IsMythic(id))catalogRank=6;
            else if(catalogRank>5)catalogRank=1;
        }
        void TryGun()
        {
            CloseArmory();
            if(Arsenal.IsMythic(catalogId)){PracticeCrate(catalogId);return;}
            int w=Arsenal.Style(catalogId);
            presets[w]=catalogId;previewGrades[w]=catalogRank;previewGun=w;
            if(!practice)Range();
            EquipTestGun(catalogId,catalogRank);
        }
        void EquipTestGun(int id,int rank)
        {
            EndExam();
            if(Arsenal.IsMythic(id))return;
            ClearSight();quickLob=false;upgradeSlot=0;
            int w=Arsenal.Style(id);
            ArmSlot(hero,w,id,rank,true);hero.Select(w);
            hero.trigger=hero.shot=hero.bombCD=0;
            hero.Animate(clock,Frame);arms.Drive(hero);arms.Equip(w);
            hero.parts=6;hero.cores=1;
            Tell(NameOf(id)+"   /   "+Quality(rank),Quality(rank)+"   ·   "+NameOf(id));
        }
        void ArmoryInput(bool enter)
        {
            if(Input.GetKeyDown(KeyCode.Escape)||Input.GetKeyDown(KeyCode.U)){CloseArmory();return;}
            if(enter){TryGun();return;}
            int d=Input.GetKeyDown(KeyCode.LeftArrow)?-1:Input.GetKeyDown(KeyCode.RightArrow)?1:0;
            Browse((catalogId-1+d+Arsenal.Total)%Arsenal.Total+1);
            if(catalogRank!=6)
            {
                if(Input.GetKeyDown(KeyCode.UpArrow))catalogRank=Mathf.Min(5,catalogRank+1);
                if(Input.GetKeyDown(KeyCode.DownArrow))catalogRank=Mathf.Max(1,catalogRank-1);
                for(int i=1;i<=5;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0+i)))catalogRank=i;
            }
            if(Input.GetMouseButton(0)&&Input.mousePosition.x>Screen.width*.51f)
                inspectYaw+=Input.GetAxisRaw("Mouse X")*3.7f;
            Turntable();
        }
        void StepRangeWeapon()
        {
            int d=Input.GetKeyDown(KeyCode.LeftBracket)?-1:Input.GetKeyDown(KeyCode.RightBracket)?1:0;
            int change=Input.GetKeyDown(KeyCode.Comma)?-1:Input.GetKeyDown(KeyCode.Period)?1:0;
            if((d|change)==0)return;
            int id=hero.armed?hero.WeaponId(hero.weapon):catalogId;
            int q=hero.armed?hero.Grade(hero.weapon):catalogRank;
            if(Arsenal.IsMythic(id))
            {
                if(d==0){Tell("MYTHIC   /   FIXED GRADE","神话武器只有一个品质");return;}
                id=d>0?84:1;q=1;
            }
            catalogId=(id-1+d+84)%84+1;catalogRank=(q-1+change+5)%5+1;
            EquipTestGun(catalogId,catalogRank);
        }
        void Description(float x,float y,float w,float h,string copy,int size,Color tint)
        {
            bool wrap=label.wordWrap;
            label.wordWrap=true;
            label.font=Zh?han:body;label.fontSize=size;
            var content=new GUIContent(copy);
            while(size>12&&label.CalcHeight(content,w)>h)label.fontSize=--size;
            Text(x,y,w,h,copy,size,tint,false,TextAnchor.UpperLeft);
            label.wordWrap=wrap;
        }
        void ArmoryPanel()
        {
            float x=W*.5f-562,y=H*.5f-341;
            Tile(0,0,W,H,Op(ink,.955f));
            GUI.DrawTexture(new Rect(0,0,W,H),shade);
            bool special=Arsenal.IsMythic(catalogId);
            int page=special?9:(catalogId-1)/10;
            var pink=Arsenal.Tint(6);
            var gun=Arsenal.Get(catalogId);
            bool blade=Arsenal.IsMelee(catalogId), lob=Arsenal.IsThrow(catalogId);
            var kind=blade?T("MELEE","近战"):lob?T("THROW","投掷"):
                Arsenal.IsDevice(catalogId)?T("DEVICE","机关"):Arsenal.IsScope(catalogId)?T("SCOPE","精确"):
                Arsenal.Style(catalogId)==2?T("CLOSE","近身"):T("RANGED","远程");
            var tier=Arsenal.Level(catalogId,catalogRank);
            var color=Arsenal.Tint(catalogRank);
            Tile(x,y+3,7,41,gold,2);
            Text(x+20,y-4,230,52,T("ARMORY","武器库"),34,snow,true,TextAnchor.MiddleLeft);
            Text(x+198,y,560,48,T("84 WEAPONS    +    8 MYTHICS     /     RANGE","84 款常规武器    +    8 款神话武器     /     试枪场"),17,pale,false,TextAnchor.MiddleLeft);
            Text(x+747,y-1,220,43,T("IN HAND   Y    /    ","按 Y 检视   /   ")+InspectCatalog.TimeFor(catalogId,catalogRank).ToString("0.##")+" s",16,color,true);
            if(Button(x+983,y,141,39,T("BACK   ESC","返回   ESC")))CloseArmory();
            for(int i=0;i<10;i++)
            {
                float a=x+i*112.8f;
                var r=new Rect(a,y+62,108,42);
                bool selected=page==i,over=r.Contains(Event.current.mousePosition);
                Tile(a,r.y,r.width,r.height,selected?(i==9?pink:aqua):over?Art.Tint("295274"):navy,8);
                Text(a,r.y-1,r.width,r.height,i==9?Quality(6):Zh?Arsenal.Category(i):Categories[i],16,selected?ink:i==9?pink:snow,true);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){Browse(i==9?85:1+i*10);fx.Sound(0,hero.Eye,false);}
            }
            for(int i=0;i<10;i++)
            {
                int id=special?85+i:page*10+i+1;
                if(id>(special?Arsenal.Total:Arsenal.Count))break;
                var def=Arsenal.Get(id);
                float a=x+(i%2)*270,b=y+124+(i/2)*99;
                var r=new Rect(a,b,260,89);
                bool selected=id==catalogId,over=r.Contains(Event.current.mousePosition);
                Tile(a,b,260,89,selected?gold:over?pale:Art.Tint("25455E"),11);
                Tile(a+2,b+2,256,85,selected?Art.Tint("32475B"):over?Art.Tint("244363"):navy,9);
                Thumb(id,new Rect(a+5,b+14,119,61));
                Text(a+128,b+11,127,26,def.id,14,selected?gold:pale,true,TextAnchor.MiddleLeft);
                Text(a+128,b+36,127,33,NameOf(id),Zh?18:def.en.Length>13?12:14,snow,!Zh,TextAnchor.MiddleLeft);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){Browse(id);fx.Sound(0,hero.Eye,false);}
            }
            if(special)
            {
                Tile(x,y+517,530,100,navy,11);
                Tile(x,y+527,5,25,pink,2);
                Text(x+12,y+520,504,34,T("PINK DROP   /   E TO EQUIP    ·    C FOR SKILL","粉色空投专属     ·     E 装备     /     C 施放技能"),17,pink,true,TextAnchor.MiddleLeft);
                Text(x+12,y+551,506,28,T("0:32 KERIS     /     1:24 SOLAR HEART     /     2:16 ORACLE","0:32  潮汐之刃    /    1:24  日冕之心    /    2:16  神谕之矛"),15,gold,true);
                Text(x+12,y+578,506,28,T("SHUFFLED","随机投放")+"     0:06   /   0:58   /   1:50   /   2:42   /   3:34",15,pale,true);
            }
            if(page==8)
            {
                Tile(x,y+325,530,279,navy,10);
                Text(x+24,y+348,486,40,T("KOPI 88  /  THE ORIGINAL FOUR","KOPI 88   /   初代四款"),22,gold);
                Description(x+40,y+408,455,158,T("The original four return alongside 80 new weapons. Every weapon can reach legendary in a match. Hold X to salvage. Press E at a mint station to upgrade. The last step needs a core from a golden drop.","初代四款与 80 款新武器同场。每款都能在局内升至传奇。按住 X 拆解不需要的武器，靠近青色改装台按 E 升级。最后一档需要金色空投中的传奇核心。"),18,pale);
            }
            Text(x,y+626,534,44,special?T("LEFT / RIGHT    Weapon        DRAG    Rotate","左右方向键切换武器     ·     拖动旋转"):T("LEFT / RIGHT   Weapon       1–5   Grade       DRAG   Rotate","左右方向键切换武器    ·    1–5 选品质    ·    拖动旋转"),16,pale,false,TextAnchor.MiddleLeft);
            float q=x+552;
            Panel(q,y+124,572,488,16);
            Tile(q+15,y+137,542,235,Color.Lerp(ink,color,.12f),10);
            for(int i=1;i<14;i++)Tile(q+15+i*38.7f,y+137,1,235,Op(color,.051f));
            for(int i=1;i<6;i++)Tile(q+15,y+137+i*39,542,1,Op(color,.051f));
            Text(q+32,y+143,365,40,NameOf(catalogId),24,snow,true,TextAnchor.MiddleLeft);
            Text(q+369,y+145,169,34,Zh?kind+"  /  "+gun.role:kind+"   /   "+gun.id,16,color,true,TextAnchor.MiddleRight);
            if(showcaseFrame)GUI.DrawTexture(new Rect(q+27,y+182,518,185),showcaseFrame);
            if(special)
            {
                SkillArmory12(q+15,y+385,catalogId);
            }
            else for(int i=1;i<=5;i++)
            {
                float a=q+15+(i-1)*109.6f;
                var r=new Rect(a,y+385,103,38);
                bool active=catalogRank==i;
                var c=Arsenal.Tint(i);
                Tile(a,r.y,103,r.height,active?c:ink,7);
                Text(a,r.y,103,38,Quality(i),Zh?16:14,active?ink:c,true);
                if(GUI.Button(r,GUIContent.none,GUIStyle.none)){catalogRank=i;fx.Sound(0,hero.Eye,false);}
            }
            string stats=T("HEAT ","升温 ")+tier.heat+"°C     /     "+T("REACH ","射程 ")+tier.reach+" m     /     "+
                (tier.mag>0?T("MAG ","弹匣 ")+tier.mag+"     /     "+T("RELOAD ","换弹 ")+tier.reload+" s":T("COOLDOWN ","冷却 ")+tier.interval+" s");
            if(blade)stats=T("MELEE     /     2.8 m     /     3 HITS     /     NO AMMO","近战     /     刃距 2.8 m     /     三连斩     /     无需弹药");
            if(lob)stats=T("THROW   /   ","投掷   /   ")+tier.heat+"°C     /     "+T("RANGE ","投距 ")+tier.reach+" m     /     "+T("COOLDOWN ","冷却 ")+tier.interval+" s";
            Text(q+20,y+428,538,39,stats,16,snow);
            Tile(q+20,y+470,531,1,Op(pale,.25f));
            if(catalogRank==5)SkillArmory12(q+15,y+489,catalogId);
            else Description(q+24,y+484,523,55,Zh?gun.levels[0].perk:EnglishMechanic(catalogId,1),16,snow);
            string bonus=special?(Zh?"应对    "+gun.counter:"Press E at the practice crate. Your loadout resets on match start."):catalogRank==1?(Zh?"应对    "+gun.counter:T("Use parts to upgrade at a mint station. A core unlocks legendary.","")):
                Zh?"新增    "+tier.perk:EnglishMechanic(catalogId,catalogRank);
            Description(q+24,y+542,523,62,bonus,16,color);
            if(Button(q,y+628,572,48,special?T("CALL PRACTICE DROP      ENTER","呼叫试枪空投      ENTER"):T("TRY IN RANGE      ENTER","进入试枪场      ENTER"),true))TryGun();
        }
        string EnglishMechanic(int id,int rank)
        {
            switch(id)
            {
                case 92:return "Sun spears gain 6°C beyond 20 m. Aim at an exposed rival and press C. Leave the golden circle when the fireball breaks free.";
                case 91:return "Solar rounds splash 5°C onto other rivals within 2.4 m. Head indoors to escape the star. The caster is shielded for the first 3 s.";
                case 85:return "A twisting fireball bursts in a 2.6 m radius. Direct hits inflict two additional heat pulses.";
                case 86:return "A slowing ice arrow penetrates up to three rivals with diminishing impact. Right-click for a 6x scope.";
                case 87:return "Lightning arcs to up to three more exposed rivals within 8 m per jump. Each jump is weaker.";
                case 88:return "Lob a gravity core. It pulls rivals within 5 m for 0.85 s before bursting.";
                case 90:return "Left-click for a 3-hit combo (18 / 20 / 30°C). Right-click spends your dash on a lunging cut.";
                case 89:return "Fan seven feathers at 6°C each, capped at 30°C per rival. Aim for a tighter pattern.";
            }
            if(rank==2)return Arsenal.IsThrow(id)?"Faster recovery between throws.":"Faster reloads across all magazines.";
            if(rank==3)return "Maximum range extended by 6%.";
            if(rank>=4)return rank==4?"Epic trait unlocked. Previous upgrades carry over.":"Legendary trait and signature effect unlocked.";
            return Categories[(id-1)/10]+"     /     "+Arsenal.Get(id).en+"     /     "+Arsenal.Level(id,rank).interval+(Arsenal.IsThrow(id)?" s per throw":Arsenal.IsDevice(id)?" s per use":" s per shot");
        }
    }
}
