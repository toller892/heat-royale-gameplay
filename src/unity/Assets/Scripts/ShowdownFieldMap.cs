using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        RenderTexture districtPlan;
        bool qaMap;
        void BakeDistrictPlan()
        {
            // Render the playable geometry once, excluding pickups and actors.
            var cam=Art.Group(transform,"District survey",Vector3.up*86).gameObject.AddComponent<Camera>();
            cam.enabled=false;cam.orthographic=true;
            cam.transform.rotation=Quaternion.Euler(90,0,0);
            cam.cullingMask=(shoal18||melaka13)?1|(1<<4):1;
            cam.nearClipPlane=.1f;cam.farClipPlane=100;
            cam.allowHDR=false;cam.orthographicSize=72;cam.aspect=1;
            cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=navy;
            districtPlan=new RenderTexture(1024,1024,24,RenderTextureFormat.ARGB32);
            districtPlan.Create();cam.targetTexture=districtPlan;
            cam.Render();cam.targetTexture=null;Destroy(cam.gameObject);
        }
        void DistrictMap()
        {
            Tile(0,0,W,H,Op(ink,.79f));
            float x=W*.5f-513,y=H*.5f-324;
            Panel(x,y,1026,648,18);
            float l=x+20,t=y+20,sz=608,k=sz/144f;
            float cx=l+sz/2,cy=t+sz/2;
            GUI.color=new Color(.51f,.65f,.72f,1);
            GUI.DrawTexture(new Rect(l,t,sz,sz),districtPlan);
            GUI.color=Color.white;
            Tile(l,t,sz,sz,Op(ink,.36f));
            Vector2 At(Vector3 p)=>new Vector2(cx+p.x*k,cy-p.z*k);
            void Pin(Vector3 p,float r,Color tone,bool diamond=false)
            {
                var a=At(p);var before=GUI.matrix;
                if(diamond)Around(a.x,a.y,45);
                Tile(a.x-r-2,a.y-r-2,2*r+4,2*r+4,ink,diamond?1:r+2);
                Tile(a.x-r,a.y-r,2*r,2*r,tone,diamond?1:r);
                GUI.matrix=before;
            }
            void Circle(Vector3 p,float radius,Texture2D ring,Color tint)
            {
                var center=At(p);float r=radius*k*96f/93;
                float u=Mathf.Max(l,center.x-r),v=Mathf.Max(t,center.y-r);
                float w=Mathf.Min(l+sz,center.x+r)-u,h=Mathf.Min(t+sz,center.y+r)-v;
                if(w<=0||h<=0)return;
                GUI.color=tint;
                GUI.DrawTextureWithTexCoords(new Rect(u,v,w,h),ring,
                    new Rect((u-center.x+r)/(2*r),(center.y+r-v-h)/(2*r),w/(2*r),h/(2*r)));
                GUI.color=Color.white;
            }
            if(shoal18)TideMap18(cx,cy,k);else if(island16)CabinMarks16(cx,cy,k);else if(melaka13)BoatMarkers13(cx,cy,k);
            if(clock>=Climate.FirstClose)Circle(Climate.Center,Climate.Radius,azimuth,gold);
            if(clock<Climate.FinalCircle)Circle(weather.nextCenter,weather.nextRadius,destinationRing,Op(snow,.88f));
            foreach(var pad in weaponPads)
                if(pad.available)Pin(pad.pos,pad.rank>=4?5:3.5f,Arsenal.Tint(pad.rank));
            foreach(var p in drops.points)if(p.available)
            {
                var a=At(p.pos);Tile(a.x-5,a.y-4,10,8,ink,1);
                Tile(a.x-4,a.y-2.5f,8,5,gold,1);
                Tile(a.x-.75f,a.y-2.5f,1.5f,5,ink);
            }
            foreach(var p in DistrictBenches)
            {
                Pin(p,6,aqua,true);
                var a=At(p);
                Tile(a.x-2,a.y-2,4,4,ink,1);
            }
            void Region(float u,float v,string name)
            {
                float w=name.Length*7.8f+20;
                Tile(cx+k*u-w/2,cy-k*v-11,w,22,Op(ink,.91f),5);
                Text(cx+k*u-w/2,cy-k*v-11,w,22,name,14,snow,true);
            }
            if(shoal18){Region(-48,26,"MABUL");Region(0,8,"DIVE RIG");Region(47,25,"KAPALAI");Region(0,-49,"MATAKING");Region(0,50,"NORTH WALK");}else if(island16){Region(-53,-37,"WEST CAB");Region(53,-37,"EAST CAB");Region(0,16,"SKY BRIDGE");Region(0,35,"FALLS");Region(53,37,"CAFE");Region(0,-52,"JUNGLE");}else if(melaka13){
                Region(4,61,"ST PAUL");Region(-26,47,"A FAMOSA");Region(0,21,"DUTCH SQUARE");
                Region(-46,8,"RIVER QUAY");Region(0,-32,"JONKER");Region(40,-16,"SHOPHOUSES");
            }else{
            Region(0,64,"TWIN GATE");Region(-53,-7,"ORCHID PARK");
            Region(52,-10,"SPARK CIRCUIT");Region(0,-61,"SOUTH LINE");Region(0,15,"KOPI 88");}
            foreach(var d in crates)if(d.Live)MarkCrate(d,At(d.pos),10);
            CombatPings(cx,cy-1.5f*k,k);
            var me=At(hero.Pos);
            Pin(hero.Pos,12,ink);
            var matrix=GUI.matrix;Around(me.x,me.y,yaw);
            GUI.DrawTexture(new Rect(me.x-10,me.y-10,20,20),playerArrow);GUI.matrix=matrix;
            Text(l+8,t+5,27,26,"N",18,snow,true);
            float a1=x+654;
            Text(a1,t,350,40,shoal18?T("SEMPORNA","仙本那地图"):island16?T("LANGKAWI","兰卡威地图"):T("DISTRICT MAP","街区地图"),27,snow,true,TextAnchor.MiddleLeft);
            Text(a1,t+45,350,26,shoal18?TideText18()+T("   /   E   HELIPAD","   /   顶层甲板按 E 开箱"):island16?T("SKY BRIDGE   /   E   OPEN MYTHIC","桥心神话空投按 E 开箱   ·   水雾降温"):melaka13?T("LIVE   /   BOARD FERRY FOR MYTHIC   ·   E","战斗继续中   ·   登上游船按 E 领神话武器"):T("LIVE   /   RELEASE TAB TO RETURN","战斗继续中   ·   松开 Tab 返回"),16,gold,false,TextAnchor.MiddleLeft);
            Tile(a1,t+86,348,1,Op(pale,.3f));
            for(int i=0;i<4;i++)
            {
                float top=t+106+i*36;
                float left=a1+11;
                if(i==0)
                {
                    var prev=GUI.matrix;Around(left,top+12,45);
                    Tile(left-6,top+6,12,12,aqua,1);Tile(left-2,top+10,4,4,ink);GUI.matrix=prev;
                }
                if(i==1){Tile(left-8,top+4,16,16,gold,8);Tile(left-5,top+11,10,2,ink);Tile(left-1,top+7,2,10,ink);}
                if(i==2){Tile(left-7,top+7,14,10,gold,1);Tile(left-1,top+7,2,10,ink);}
                if(i==3)GUI.DrawTexture(new Rect(left-9,top+3,18,18),destinationRing);
                Text(a1+34,top,320,24,i==0?T("MOD STATION    /    E","改装台    ·    E 升级 2 秒"):i==1?T("CORE    /    DROP OR KO","传奇核心    ·    空投或淘汰携带者"):i==2?T("AMMUNITION CASE","弹药箱    ·    靠近补充备弹"):T("NEXT SAFE ZONE","下一安全区"),16,snow,false,TextAnchor.MiddleLeft);
            }
            Tile(a1,t+261,348,1,Op(pale,.3f));
            Text(a1,t+272,350,37,T("WEAPONS ON THE STREET","地面武器品质"),17,pale,false,TextAnchor.MiddleLeft);
            for(int i=1;i<=4;i++)
            {
                float u=a1+(i-1)*88;
                Tile(u,t+320,10,10,Arsenal.Tint(i),5);
                Text(u+16,t+308,70,33,Quality(i),Zh?16:12,Arsenal.Tint(i),true,TextAnchor.MiddleLeft);
            }
            var saved=GUI.matrix;
            Around(a1+10,t+355,45);Tile(a1+3,t+348,14,14,Arsenal.Tint(6),1);Tile(a1+7,t+352,6,6,snow);GUI.matrix=saved;
            Text(a1+33,t+342,320,26,T("MYTHIC CRATE   /   E TO CLAIM","神话箱    ·    靠近按 E 装备"),16,Arsenal.Tint(6),true,TextAnchor.MiddleLeft);
            Description(a1,t+378,348,55,T("Hold X to salvage. Use 1, 2 and 3 parts in order. A core unlocks legendary.","按住 X 拆解武器。前三次改装依次消耗 1、2、3 个零件，史诗升传奇需要 1 个核心。"),16,pale);
            Tile(a1,t+437,348,1,Op(pale,.3f));
            int w=hero.weapon;
            if(w==0)
            {
                Text(a1,t+454,348,43,T("FIND A WEAPON","靠近彩色光圈拾取武器"),18,gold,false,TextAnchor.MiddleLeft);
                Description(a1,t+510,348,90,T("Carry three weapons and one throwable. At capacity press E to swap.","可携带 3 件主武器和 1 件投掷物。满槽后，靠近新武器按 E 替换并回收旧武器。"),16,pale);
            }
            else
            {
                int id=hero.WeaponId(w),rank=hero.Grade(w);
                var tone=Arsenal.Tint(rank);
                Thumb(id,new Rect(a1,t+453,117,60));
                Text(a1+119,t+451,227,35,NameOf(id),20,snow,true);
                Text(a1+119,t+483,227,29,Quality(rank)+"   /   "+Arsenal.Get(id).id,15,tone,true);
                Description(a1,t+526,348,80,Zh?Arsenal.Level(id,1).perk:EnglishMechanic(id,1),16,snow);
            }
        }
    }
}
