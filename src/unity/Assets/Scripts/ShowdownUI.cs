using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        Font score, body,han;
        Texture2D shade,fade;
        GUIStyle label;
        float W,H,scale;
        bool Zh;
        readonly Color navy=Art.Tint("12253F"),ink=Art.Tint("0A1931"),gold=Art.Tint("FFD041"),
            aqua=Art.Tint("60F2E4"),snow=Art.Tint("FFFAE4"),coral=Art.Tint("FF5030"),pale=Art.Tint("A9CCD8");
        void InitUI()
        {
            field232=Resources.Load<Texture2D>("FieldHUD232");
            marks22=Resources.Load<Texture2D>("LobbyGlyphs22");InitMelt22();InitDestinations221();InitIcons();InitArmory();
            InitPortraits();
            score=Resources.Load<Font>("Score");
            body=Resources.Load<Font>("Body");
            han=Font.CreateDynamicFontFromOSFont(new[]{"PingFang SC","Hiragino Sans GB","Microsoft YaHei","Arial Unicode MS","Arial"},28);
            Zh=han && han.HasCharacter('热');
            shade=Gradient(false);fade=Gradient(true);
        }
        Texture2D Gradient(bool vertical)
        {
            var t=new Texture2D(vertical?1:128,vertical?128:1,TextureFormat.RGBA32,false);
            for(int i=0;i<128;i++)
            {
                float k=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(12,127,i));
                Color col=ink;col.a=k*.95f;
                t.SetPixel(vertical?0:i,vertical?i:0,col);
            }
            t.wrapMode=TextureWrapMode.Clamp; t.Apply(); return t;
        }
        string T(string a,string b)=>Zh?b:a;
        static Color Op(Color c,float alpha){c.a=alpha;return c;}
        void Tile(float x,float y,float w,float h,Color color,float radius=0)
        {
            if(w<=.01f||h<=.01f)return;
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
        }
        void Panel(float x,float y,float w,float h,float r=13)
        {
            Tile(x,y+3,w,h,Op(ink,.51f),r);
            Tile(x,y,w,h,Op(navy,.96f),r);
        }
        void Text(float x,float y,float w,float h,string text,int px,Color color,bool heavy=false,TextAnchor a=TextAnchor.MiddleCenter)
        {
            label.font=heavy?score:body;
            if(han)foreach(char c in text)if(c>0x2fff){label.font=han;break;}
            label.alignment=a; label.fontSize=px;label.normal.textColor=color;
            GUI.Label(new Rect(x,y,w,h),text,label);
        }
        bool Button(float x,float y,float w,float h,string title,bool primary=false)
        {
            Rect area=new Rect(x,y,w,h);
            bool hover=area.Contains(Event.current.mousePosition);
            Color fill=primary?(hover?snow:gold):(hover?Art.Tint("285375"):navy);
            Tile(x,y+5,w,h,primary?Art.Tint("D65716"):Op(ink,.74f),13);
            Tile(x,y,w,h,fill,13);
            Text(x,y-1,w,h,title,primary&&w>=240?26:16,primary?ink:snow,primary && !Zh);
            return GUI.Button(area,GUIContent.none,GUIStyle.none);
        }
        void Brand(float x,float y,string title,int px,Color c)
        {
            if(Event.current.type!=EventType.Repaint)return;
            float h=px*1.24f;
            var matrix=GUI.matrix;
            var shear=Matrix4x4.identity;shear.m01=-.115f;shear.m03=(y+h*.5f)*.115f;
            GUI.matrix*=shear;
            for(int j=0;j<8;j++)
            {
                float a=Mathf.PI*j/4;
                Text(x+Mathf.Sin(a)*5,y+Mathf.Cos(a)*5+4,506,h,title,px,ink,true,TextAnchor.MiddleLeft);
            }
            Text(x,y+6,506,h,title,px,title=="HEAT"?Art.Tint("B3281F"):Art.Tint("27728A"),true,TextAnchor.MiddleLeft);
            Text(x,y,506,h,title,px,c,true,TextAnchor.MiddleLeft);
            GUI.matrix=matrix;
        }
        void OnGUI()
        {
            if(hero==null||studioPose||bakingMaps221)return;
            if(checking&&lan23!=null&&(Event.current.isKey||Event.current.isMouse||Event.current.type==EventType.ScrollWheel))return;
            if(label==null)label=new GUIStyle(GUIStyle.none){clipping=TextClipping.Overflow,wordWrap=false,richText=false};
            scale=Mathf.Min(Screen.width/1180f,Screen.height/740f);
            if(scale<=0)return;
            W=Screen.width/scale; H=Screen.height/scale;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            if(checking && RunRosterButtonTest()) { GUI.matrix=Matrix4x4.identity; return; }
            if(inBattle23&&!loaded23){DrawMatch23();GUI.matrix=Matrix4x4.identity;return;}
            if(lan23!=null&&!inBattle23)DrawRoom23();
            else if(armoryOpen)ArmoryPanel();
            else if(phase==Phase.Startup){if(Event.current.type==EventType.Repaint)DrawHealthAdvisory();}
            else if(phase==Phase.Title){if(InSurf)WelcomeOverlay();else Lobby();}
            else if(phase==Phase.Fight){if(Event.current.type==EventType.Repaint){if(flying)TravelCard();else{if(!previewSequence&&(!inBattle23||hero.alive&&!finished23)){
                    DrawPanorama20();ApolloScreen21();Overlay();
                    if(!inBattle23||countdown23==0)SkillHUD12();
                    SolarHud20();ApolloHud21();
                }StreetOverlay();if(!practice&&!previewSequence&&(qaMap||Input.GetKey(KeyCode.Tab)))DistrictMap();}}}
            else if(phase==Phase.Over)ResultOverlay();
            else Dialog();
            if(inBattle23)DrawMatch23();
            GUI.matrix=Matrix4x4.identity;
        }
        readonly string[] moodsEN={"IDLE","FOCUS","HEAT","HIT","CHEER","HELLO","WIN","LOSS"};
        readonly string[] moodsCN={"待机","专注","高温","受击","庆祝","招呼","胜利","失落"};
        static void Around(float x,float y,float degrees)
        {
            Vector3 p=new Vector3(x,y,0);
            GUI.matrix=GUI.matrix*Matrix4x4.Translate(p)*Matrix4x4.Rotate(Quaternion.Euler(0,0,degrees))*Matrix4x4.Translate(-p);
        }
        string HeatCaption(float rate)
        {
            if(practice)return T("BODY HEAT","体温");
            bool outside=Climate.Outside(hero.Pos);
            bool shop=Climate.Inside(hero.Pos);
            if(shoal18&&!outside&&Semporna18.Submerged(hero.Pos))return T("LAGOON","海水降温")+"  "+rate.ToString("0.##")+"°C/s";
            if(island16&&!outside&&IslandRoute16.MistPool(hero.Pos))return hero.heat<=36.501f?T("COOL","体温稳定"):T("MIST","水雾")+"  "+rate.ToString("0.##")+"°C/s";
            if(rate<0&&hero.heat<=36.501f)return shop?T("SHELTERED",island16?"阴凉处":"店内避暑"):T("COOL","体温稳定");
            string place=outside?T("ZONE","圈外"):shop?T("SHADE",island16?"遮阴":"店内"):T("AIR","天气");
            return place+"  "+(rate>0?"+":"")+rate.ToString("0.##")+"°C/s";
        }

        void Overlay()
        {
            float mid=W*.5f;
            if(examining!=0){ExamOverlay();return;}
            if(InScope){ScopeHud();return;}
            if(practice&&studyShots){InspectionHud();return;}
            if(practice)RangeHud();
            else
            {
                MatchInstruments232(mid);
                Radar(); Forecast();
                if(clock<10&&starAge20<0&&oracleAge21<0&&(!streetActive||streetTime>1.4f))
                {
                    Tile(mid-95,84,190,30,Op(ink,.82f),12);
                    Text(mid-95,83,190,30,T("WARMUP   ","热身    ")+Mathf.CeilToInt(10-clock)+"s",16,aqua);
                }
            }
            foreach(var a in team)
            {
                if(a==hero||!a.alive||(hero.Pos-a.Pos).sqrMagnitude>580)continue;
                Vector3 top=a.Pos+Vector3.up*2.19f;
                var pos=world.WorldToScreenPoint(top);
                if(pos.z<1.1f||Physics.Linecast(world.transform.position,a.Eye,Arena))continue;
                float x=pos.x/scale,y=H-pos.y/scale-(practice?47:0);
                // Keep distant nameplates off the rotated first-person weapon.
                if(fps&&hero.Reloading&&x>mid+38&&y>H*.30f)continue;
                float half=49+5*Mathf.Max(0,a.name.Length-4);
                if(x<half||x>W-half||y<108||y>H-134||(x>W-250&&y<250)||(x<293&&y<186))continue;
                Tile(x-half,y-22,half*2,29,Op(ink,.91f),7);
                Text(x-half+3,y-22,half*2-6,23,a.name+"   "+(int)a.heat+"°",15,snow,true);
                Tile(x-40,y,80,4,Art.Tint("415677"),2);
                Tile(x-40,y,80*a.heat/100,4,a.heat>=80?coral:gold,2);
            }
            DrawTags();
            float my=H*.5f;
            Crosshair(mid,my);
            DrawImpact(mid,my);
            DrawCoverMeter(mid,my);
            GUI.DrawTexture(new Rect(0,H-130,W,130),fade);
            if(!practice)CameraKeys();
            GearIcons(fps?mid-141:W-585,H-96,66,false);
            if(!fps)mid=W-230;
            HeatGauge(mid);
            MagazinePanel();
            SupplyGuide();
            WorkshopHud();
            Actions232();
            string tip="";
            if(announceUntil>clock)tip=note;
            else if(!practice&&Climate.Outside(hero.Pos))
            {
                var toCenter=hero.Pos-Climate.Center;toCenter.y=0;
                int meters=Mathf.CeilToInt(toCenter.magnitude-Climate.Radius);
                tip=T("SAFE ZONE","回到安全区")+"    "+meters+" m";
            }
            else if(island16&&IslandRoute16.MistPool(hero.Pos)&&!Climate.Outside(hero.Pos))tip=T("WATERFALL   /   COOLING","瀑布水雾   ·   正在降温");
            else if(hero.heat>=80 && !practice)
            {
                if(hero.drinks>0)tip=T("F    /    COOL DOWN","按 F 喝冷饮降温");
                else if(!Climate.Inside(hero.Pos))tip=island16?T("COOL OFF BY THE FALLS","到瀑布降温，或捡冰青柠"):T("TAKE COVER IN A SHOP","进店避暑，或捡冰青柠");
            }
            else if(shoal18&&hero.Pos.y<-.8f)tip=T("SPACE   /   CLIMB ONTO A PIER","靠近栈道按空格跃回岸上");
            else if(shoal18&&hero.armed&&clock<16&&!HasMythic(hero))tip=T("MYTHIC   /   RIG HELIPAD   ·   E","沿中央栈道登上平台顶层，按 E 开神话箱");
            else if(island16&&hero.armed&&clock<15&&hero.Pos.z> -22&&hero.Pos.y>13&&!HasMythic(hero))tip=T("MYTHIC   /   CROSS THE BRIDGE   ·   E","沿桥面到中央，按 E 开神话箱");
            else if(!hero.armed&&Guest23)tip=T("WASD   /   MOVE TO A WEAPON RING","靠近彩色光圈拾取武器，空格跳跃");
            else if(!hero.armed)tip=T("W  /  GRAB THE BLASTER","按 W 前进捡枪，空格跳跃");
            if(hero.Reloading||upgradeSlot!=0||scrapElapsed>0||bench>=0||nearMyth!=null||nearby!=null)tip="";
            float tipOffset=hero.heat>=80?33:0;
            if(tip.Length>0)
            {
                Ribbon232(mid-204,H-210-tipOffset,408,38);
                Text(mid-193,H-211-tipOffset,386,36,tip,tip.Length>36?13:tip.Length>25?14:17,hot?gold:snow);
            }
        }
        void Dialog()
        {
            Tile(0,0,W,H,Op(ink,.54f));
            float l=W*.5f-275,y=H*.5f-217;
            Panel(l,y,550,433,28);
            Text(l,y+15,550,40,shoal18?"TIDAL KEYS   /   SEMPORNA":island16?"SKY BRIDGE   /   LANGKAWI":melaka13?"JONKER WALK   /   MELAKA":"KOPI 88    /    KUALA LUMPUR",19,aqua,true);
            Text(l,y+45,550,92,"TIME OUT",75,gold,true);
            Text(l,y+145,550,38,T("WASD  MOVE   /   CTRL  WALK   /   SPACE  JUMP   /   SHIFT  DASH","WASD  移动    /    Ctrl  慢走    /    空格  跳跃    /    Shift  冲刺"),16,snow);
            Text(l,y+189,550,38,T("F   DRINK       /       V   CAMERA       /       L   MOUSE LOCK","F  冷饮       /       V  视角       /       L  锁定鼠标"),18,snow);
            Text(l,y+232,550,35,hero.IsMelee?T("LMB  COMBO     RMB  LUNGE    C  TIDE CUT    Q  THROW","左键 连斩    右键 突斩    C 回澜斩    Q 快投"):hero.weapon==4?T("LMB  THROW      Q  QUICK THROW      1–4  GEAR","左键 投掷     Q 快投     1–4 换武器"):T("LMB  FIRE    RMB  TOGGLE AIM    R  RELOAD    1–4  GEAR    Q  THROW","左键射击    右键切换瞄准    R 换弹    1–4 换武器    Q 快投"),16,gold);
            Text(l,y+265,550,26,T("HOLD X   SALVAGE      E   SWAP  /  UPGRADE AT STATIONS","按住 X 拆解    ·    E 替换武器或在青色改装台升级"),16,aqua);
            Text(l,y+289,550,21,T("M   MUTE     N   MUSIC     R   RESTART     ESC   RESUME","M  静音     N  音乐     R  重玩     Esc  继续"),14,pale);
            Text(l,y+390,550,22,"STARFALL   /   The Summoning   ·   Scott Buckley   /   CC BY 4.0",14,pale);
            if(Button(l+53,y+318,268,59,T("RESUME","继续游戏"),true))
                Pause();
            if(Button(l+341,y+318,158,59,T("LOBBY    B","返回大厅    B")))Title();
        }
    }
}
