using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        Texture2D azimuth, playerArrow, destinationRing;
        static readonly string[] shoalNames232={"RIG","MABUL","KAPALAI","NORTH"};
        static readonly string[] areaNames={"KOPI 88","CHILLI CLUB","MINT ICE","MANGO POP"};
        readonly Color[] trim={Art.Tint("4BF2DD"),Art.Tint("FF7950"),Art.Tint("56EBD8"),Art.Tint("FFD14E"),Art.Tint("98EC48")};
        void InitIcons()
        {
            azimuth=new Texture2D(192,192,TextureFormat.RGBA32,true);
            destinationRing=new Texture2D(192,192,TextureFormat.RGBA32,true);
            azimuth.wrapMode=destinationRing.wrapMode=TextureWrapMode.Clamp;
            playerArrow=new Texture2D(32,32,TextureFormat.RGBA32,false);
            for(int i=0;i<192;i++)for(int j=0;j<192;j++)
            {
                float dist=Vector2.Distance(new Vector2(i,j),new Vector2(95.5f,95.5f));
                float stroke=Mathf.Clamp01(2.9f-Mathf.Abs(dist-93));
                azimuth.SetPixel(i,j,new Color(1,1,1,stroke));
                float dash=Mathf.Sin(18*Mathf.Atan2(j-95.5f,i-95.5f));
                destinationRing.SetPixel(i,j,new Color(1,1,1,stroke*Mathf.Clamp01(2+dash*5)));
                if(i<32&&j<32)
                {
                    float d=Mathf.Abs(i-15.5f);
                    playerArrow.SetPixel(i,j,d<(31-j)*.47f&&j>8-d*.55f?Color.white:Color.clear);
                }
            }
            azimuth.Apply();destinationRing.Apply();playerArrow.Apply();
        }
        void GearIcons(float x,float y,float w,bool lobby)
        {
            for(int gun=1;gun<=4;gun++)
            {
                bool got=lobby||hero.Owns(gun),active=lobby?gun==previewGun:hero.weapon==gun;
                float u=x+(gun-1)*(w+6),v=y-(active?5:0);
                int id=lobby?PreviewId(gun):hero.WeaponId(gun);
                int q=lobby?PreviewRank(gun):hero.Grade(gun);
                var color=Arsenal.Tint(q);
                if(lobby){
                    var box=new Rect(u,v,w,w);
                    bool hot=box.Contains(Event.current.mousePosition);
                    Melt22(u,v,w,w,10,active?20:14,false,active,hot);
                    Tile(u+3,v+3,w-6,w-6,Color.Lerp(ink,color,active?.27f:.11f),8);
                }else{
                    if(active)FieldArt232(u,v,w,w,896,136,128,128,color);
                    float cut=active?2:0;
                    FieldArt232(u+cut,v+cut,w-2*cut,w-2*cut,768,0,128,128,
                        active?Color.Lerp(Color.white,color,.18f):got?Color.white:Op(Color.white,.78f));
                    if(got)Tile(u+6,v+6,w-12,w-13,Op(color,active?.18f:.055f),7);
                }
                GUI.color=got?Color.white:new Color(.69f,.78f,.84f,.37f);
                if(got)Thumb(id,new Rect(u+1,v+w*.25f,w-2,w*.51f));
                else Text(u,v,w,w,gun==4?"Q":"–",18,pale,true);
                GUI.color=Color.white;
                if(got)Tile(u+7,v+w-(lobby?5:9),w-14,3,color,1);
                if(lobby)
                {
                    if(GUI.Button(new Rect(u,v,w,w),GUIContent.none,GUIStyle.none))PreviewGun(gun);
                }
                else
                {
                    Tile(u+4,v+4,16,16,active?color:ink,4);
                    Text(u+4,v+3,16,16,gun.ToString(),14,active?ink:snow,true);
                    if(got && gun<4 && !Arsenal.IsMelee(id))
                    {
                        int n=hero.Rounds(gun);
                        Tile(u+w-26,v+w-22,22,16,Op(ink,.95f),4);
                        Text(u+w-26,v+w-23,22,16,n.ToString(),14,n==0?coral:snow,true);
                    }
                    if(gun==4 && hero.bombCD>0)
                    {
                        Tile(u,v,w,w,Op(ink,.76f),12);
                        Text(u,v,w,w,hero.bombCD.ToString("0.0"),19,snow,true);
                    }
                }
            }
        }
        partial void DistrictSignals(float x,float y,float scale);
        partial void CombatPings(float x,float y,float scale);
        static Vector2 DistrictPin(Vector3 position,float x,float y,float scale) =>
            new Vector2(x+position.x*scale,y-(position.z-1.5f)*scale);
        void Radar()
        {
            float x=W-112,y=104,k=1.01f;
            FieldArt232(x-88,y-84,178,172,768,0,128,128,Color.white);
            Tile(x-81,y-77,164,155,Art.Tint("22404E"),10);
            if(shoal18||island16||melaka13){
                GUI.color=new Color(.66f,.79f,.88f,1);
                GUI.DrawTexture(new Rect(x-72*k,y-70.5f*k,144*k,144*k),districtPlan);
                GUI.color=Color.white;if(shoal18)TideMap18(x,y+1.5f*k,k);else if(island16)CabinMarks16(x,y+1.5f*k,k);else BoatMarkers13(x,y+1.5f*k,k);
            }
            else{
            var road=Art.Tint("587682");
            var grass=Art.Tint("296561");
            Tile(x-71,y-69,142,142,grass,8);
            for(int s=-1;s<=1;s+=2)
            {
                Tile(x-71,y-1+s*37,142,6,road,1);
                Tile(x-3+s*39,y-69,6,142,road,1);
                Tile(x-3+s*18,y-69,6,142,road,1);
                Tile(x-69,y-1+s*21,138,5,road,1);
                Tile(x-69,y-2+s*12,138,4,road,1);
                Tile(x+s*26-5,y+49,10,7,Op(snow,.18f),1);
            }
            Tile(x-70,y+54,140,1.4f,Op(snow,.52f),1);
            Tile(x-70,y+56.5f,140,1.4f,Op(snow,.52f),1);
            void Spot(float u,float v,float a,float b,Color c)
            {
                float cx=x+u*k,cy=y-(v-1.5f)*k;
                Tile(cx-a*.5f-1,cy-b*.5f-1,a+2,b+2,ink,3);
                Tile(cx-a*.5f,cy-b*.5f,a,b,Op(c,.66f),2);
                Tile(cx-a*.5f+1,cy-b*.5f+1,a-2,1.5f,Op(snow,.6f),.6f);
            }
            Spot(0,6.5f,16,13,gold);Spot(-27.5f,.5f,11,14,coral);Spot(27.5f,.5f,11,14,aqua);
            Spot(0,-22.5f,14,11,Art.Tint("ED88D1"));
            Spot(0,58,20,10,Art.Tint("73BEED"));Spot(0,-52,22,12,Art.Tint("FF9854"));
            Spot(-52,0,16,14,Art.Tint("F188B6"));Spot(61,0,10,18,Art.Tint("FF6865"));
            for(int s=-1;s<=1;s+=2)Tile(x+5.5f*s-4.5f,y-48,9,9,Op(pale,.63f),4);
            }
            // Nearby pickups share space with the live street overlay.
            // Distant stations and contested objectives remain legible.
            foreach(var item in items)
            {
                if(!item.available || !item.gun || (item.pos-hero.Pos).sqrMagnitude>27*27)continue;
                var p=DistrictPin(item.pos,x,y,k);
                Tile(p.x-1.5f,p.y-1.5f,3,3,Arsenal.Tint(item.rank),1);
            }
            if(hero.IsGun&&hero.Spare==0)SupplyRadar(x,y,k);
            else foreach(var box in drops.points)
            {
                if(!box.available||(box.pos-hero.Pos).sqrMagnitude>17*17)continue;
                var p=DistrictPin(box.pos,x,y,k);
                Tile(p.x-2,p.y-2,4,4,gold,1);
            }
            // The safe area moves as it shrinks. Clip its depiction to the
            // radar instead of drawing the western/eastern arc over the HUD.
            void Ring(Vector3 center,float radius,Texture2D ring,Color tint)
            {
                float u=x+center.x*k,v=y-(center.z-1.5f)*k;
                float r=radius*k*(96f/93f);
                float l=Mathf.Max(x-79,u-r),t=Mathf.Max(y-75,v-r);
                float w=Mathf.Min(x+81,u+r)-l,h=Mathf.Min(y+76,v+r)-t;
                if(w<=0||h<=0)return;
                GUI.color=tint;
                GUI.DrawTextureWithTexCoords(new Rect(l,t,w,h),ring,
                    new Rect((l-u+r)/(2*r),(v+r-t-h)/(2*r),w/(2*r),h/(2*r)));
                GUI.color=Color.white;
            }
            if(clock>=Climate.FirstClose)Ring(Climate.Center,Climate.Radius,azimuth,gold);
            if(clock<Climate.FinalCircle)Ring(weather.nextCenter,weather.nextRadius,destinationRing,Op(snow,.77f));
            foreach(var bench in DistrictBenches)
            {
                var p=DistrictPin(bench,x,y,k);
                bool safe=!Climate.Outside(bench);
                var before=GUI.matrix;
                Around(p.x,p.y,45);
                Tile(p.x-3.8f,p.y-3.8f,7.6f,7.6f,ink,1);
                Tile(p.x-2.7f,p.y-2.7f,5.4f,5.4f,Op(aqua,safe?1:.35f),1);
                Tile(p.x-1,p.y-1,2,2,ink);
                GUI.matrix=before;
            }
            CombatPings(x,y,k);
            DistrictSignals(x,y,k);
            Tile(x-85,y-81,20,20,Op(ink,.94f),9);
            Text(x-85,y-82,20,20,"N",13,snow,true);
            foreach(var a in team)
            {
                if(a==hero||!a.alive||a.shot<.07f||(hero.Pos-a.Pos).sqrMagnitude>660)continue;
                Tile(x+a.Pos.x*k-4,y-(a.Pos.z-1.5f)*k-4,8,8,coral,4);
            }
            float ax=x+hero.Pos.x*k,ay=y-(hero.Pos.z-1.5f)*k;
            Tile(ax-7,ay-7,14,14,ink,7);
            var prev=GUI.matrix;Around(ax,ay,yaw);
            GUI.DrawTexture(new Rect(ax-7,ay-7,14,14),playerArrow);GUI.matrix=prev;
            float px=hero.Pos.x,pz=hero.Pos.z;
            string site=shoal18?Area18(px,pz):island16?Region16(px,pz):melaka13?HarborArea13(px,pz):Mathf.Abs(px)>37 && Mathf.Abs(pz)>34 ? (pz<0?"SOUTH YARD":"NORTH YARD") :
                pz>33?"TWIN GATE":pz< -30?"SOUTH LINE":px>36?"SPARK CIRCUIT":px< -36?"ORCHID PARK":
                !Climate.Inside(hero.Pos)?"JALAN KOPI":hero.Pos.x < -20?"CHILLI CLUB":hero.Pos.x>20?"MINT ICE":hero.Pos.z<-14?"MANGO POP":"KOPI 88  /  "+(hero.Pos.y>3?"2F":hero.Pos.y>.3f?"STAIRS":"1F");
            Ribbon232(x-88,y+90,178,32);
            Text(x-86,y+90,173,30,site,17,snow,true);
            if(shoal18){Ribbon232(x-88,y+125,178,32);Text(x-90,y+125,180,29,TideText18(),15,Mathf.Abs(Mathf.Repeat(clock,86)-34)<4?gold:aqua,true);}
        }
        string WeatherLabel(int value) => value==0?T("CLEAR","晴天"):value==1?T("BREEZE","凉风"):
            value==2?T("HEATWAVE","暴晒"):T("MONSOON","季风雨");

        void Forecast()
        {
            bool danger=Climate.Outside(hero.Pos);
            bool more=weather.nextSky>=0;
            Color current=weather.sky==2?gold:weather.sky==0?snow:aqua;
            if(weather.sky==1||weather.sky==3)
                Symbol232(weather.sky==1?Instrument232.Wind:Instrument232.Rain,44,89,21,current);
            else Mark22(weather.sky==2?23:1,44,89,20,gold);
            Text(57,72,65,33,WeatherLabel(weather.sky),14,current,true,TextAnchor.MiddleLeft);
            if(more)
            {
                Mark22(21,124,89,14,pale);
                Text(136,72,65,33,WeatherLabel(weather.nextSky),14,weather.nextSky==2?gold:snow,true,TextAnchor.MiddleLeft);
                Text(198,71,33,33,Mathf.CeilToInt(weather.next-clock)+"s",17,snow,true,TextAnchor.MiddleRight);
            }
            else Text(119,72,112,33,T("TO END","持续至结束"),14,pale,false,TextAnchor.MiddleRight);

            // Pre-announce the destination from spawn. The dashed ring is
            // the next stop, the solid gold ring is the live damage boundary.
            bool final=clock>=Climate.FinalCircle;
            var accent=danger?snow:weather.closing||final?gold:snow;
            if(danger)Tile(28,107,210,30,Op(coral,.84f),6);
            GUI.color=accent;
            GUI.DrawTexture(new Rect(35,113,18,18),final?azimuth:destinationRing);
            GUI.color=Color.white;
            Text(57,105,98,33,danger?T("RETURN","回到圈内"):shoal18?shoalNames232[weather.district]:island16?Final16(weather.district):melaka13?HarborFinal13(weather.district):areaNames[weather.district],
                15,snow,false,TextAnchor.MiddleLeft);
            string phaseLabel=final?T("FINAL","决赛圈"):
                (weather.closing?T("SHRINK ","收圈  "):T("RING  ","缩圈  "))+Mathf.CeilToInt(weather.boundary-clock)+"s";
            Text(150,105,81,33,phaseLabel,14,accent,false,TextAnchor.MiddleRight);
            if(danger)
            {
                var vec=Climate.Center-hero.Pos;
                float angle=Mathf.Atan2(vec.x,vec.z)*Mathf.Rad2Deg-yaw;
                var original=GUI.matrix;Around(W*.5f,H*.5f,angle);
                // Back the arrow with ink so the return direction stays visible on bright heat.
                Tile(W*.5f-20,H*.5f-149,40,40,Op(ink,.90f),20);
                GUI.color=gold;GUI.DrawTexture(new Rect(W*.5f-14,H*.5f-143,28,28),playerArrow);GUI.color=Color.white;GUI.matrix=original;
            }
        }
        void CameraKeys()
        {
            float y=H-27;
            Mark22(fps?12:13,42,y+10,17,pale);
            Text(54,y-1,29,21,fps?"1P":"3P",14,snow,true);
            KeyHint232(87,y,23,"V",pale);
            Text(119,y-1,59,21,autoLock?"LOCK":"FREE",14,snow,true);
            KeyHint232(179,y,23,"L",pale);
            KeyHint232(220,y,41,"ESC",pale);
        }
    }
}
