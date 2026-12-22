using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Same 80/90 cut-offs as the actual weapon and movement modifiers.
        void HeatGauge(float x)
        {
            bool surge=hero.Overdrive,boost=hero.heat>=80;
            Color tone=surge?coral:boost?Art.Tint("FF9128"):hero.heat>=60?gold:aqua;
            float y=H-165;
            if(boost)
            {
                float pulse=.5f+.5f*Mathf.Sin(clock*9);
                Tile(x-204,y-32,408,51,ink,14);
                Tile(x-201,y-29,402,36,Color.Lerp(tone,gold,surge?.19f*pulse:.4f),11);
                var previous=GUI.matrix;
                for(int k=0;k<3;k++){
                    float u=x-180+k*8;
                    Around(u,y-14,22);
                    Tile(u-2,y-21,4,14,Op(ink,.47f+.26f*k),1);
                    GUI.matrix=previous;
                }
                Text(x-148,y-30,134,31,surge?T("OVERDRIVE","高温暴走"):T("HEAT UP","狂热"),19,ink,true,TextAnchor.MiddleLeft);
                string caption=surge?T("ATK +35%     SPEED +10%","攻击 +35%     移速 +10%"):T("ATK +20%     /     90°C NEXT","攻击 +20%     /     90°C 暴走");
                Text(x-41,y-29,222,30,caption,16,ink,true,TextAnchor.MiddleRight);
            }
            FieldArt232(x-204,y-1,408,62,0,0,768,136,Color.white);
            float rate=practice?0:weather.Rate(hero.Pos);
            bool soothed=drink22>.16f||cool22>.12f||rate<0;
            int symbol=soothed?22:boost?0:hero.heat>=60?23:1;
            Color accent=soothed?aqua:symbol==1?gold:tone;
            FieldArt232(x-194,y+8,40,40,896,0,128,128,Op(accent,.8f));
            Mark22(symbol,x-174,y+28,25+(boost?1.35f*Mathf.Sin(clock*6):0),accent);
            Text(x-151,y-1,91,57,(Mathf.Floor(hero.heat*10)*.1f).ToString("0.0")+"°C",30,tone,true);

            float start=x-52;
            const float width=239;
            Rail232(start,y+13,width,14,hero.heat*.01f,Color.Lerp(tone,aqua,cool22));
            // Orange warning at 80, red overdrive at 90, hard limit at 100.
            for(int i=8;i<=10;i++)
            {
                float mark=start+width*i*.1f-(i==10?2:0);
                Tile(mark-1,y+9,2,19,i==8?gold:i==9?coral:snow,1);
            }
            Text(start,y+30,150,21,HeatCaption(rate),14,rate<0?aqua:pale,false,TextAnchor.MiddleLeft);
            Text(x+99,y+30,88,21,boost?"100°C":"80°   /   90°",15,boost?snow:pale,true,TextAnchor.MiddleRight);
        }

        // The player can tell which floor to search without exposing enemies.
        Loot NearestLime()
        {
            Loot near=null;float best=float.MaxValue;
            foreach(var drink in items)
            {
                if(drink.gun||!drink.available)continue;
                float distance=(drink.pos-hero.Pos).sqrMagnitude;
                if(distance<best){best=distance;near=drink;}
            }
            return near;
        }

        void LimeGuide(bool belowAmmo)
        {
            if(practice || hero.heat<80 || hero.drinks!=0)return;
            var near=NearestLime();
            if(near==null)return;
            var d=near.pos-hero.Pos;
            float turn=Mathf.DeltaAngle(yaw,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg);
            float x=W-199,y=(shoal18?264:231)+(belowAmmo?37:0);
            bool unsafePad=Climate.Outside(near.pos);
            Color light=unsafePad?coral:aqua;
            string floor=island16?(d.y>2?" +":d.y< -2?" -":""):d.y>2?" 2F":d.y< -2?" 1F":"";
            string name=unsafePad?T("LIME (OUT)","圈外冷饮"):T("ICED LIME","冰青柠");
            Ribbon232(x,y,173,34);
            Text(x+26,y,143,31,name+"  "+Mathf.CeilToInt(d.magnitude)+" m"+floor,14,light);
            var old=GUI.matrix;Around(x+19,y+16,turn);GUI.color=light;
            GUI.DrawTexture(new Rect(x+10,y+7,18,18),playerArrow);
            GUI.color=Color.white;GUI.matrix=old;
        }
    }
}
