using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Top-down atlas coordinates match Tools/FieldHUD232.py. Faces are
        // pre-rendered, including their fine bevels, so each is one GUI draw.
        Texture2D field232;
        float FieldSupplyTop232=>H-137;
        void FieldArt232(float x,float y,float w,float h,float u,float v,float sw,float sh,Color tint)
        {
            if(w<=0||h<=0)return;
            var previous=GUI.color;
            GUI.color=tint;
            GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),field232,
                new Rect(u/1024f,1-(v+sh)/512f,sw/1024f,sh/512f));
            GUI.color=previous;
        }
        enum Instrument232 { Drink, Sprint, Parts, Core, Wind, Rain, Rush, Ammo }
        void Symbol232(Instrument232 glyph,float x,float y,float size,Color tint)
            =>FieldArt232(x-size*.5f,y-size*.5f,size,size,448+(int)glyph*64,432,64,64,tint);
        void Ribbon232(float x,float y,float w,float h)
            =>FieldArt232(x,y,w,h,448,360,512,64,Color.white);
        void Plate232(float x,float y,float w,float h)
            =>FieldArt232(x,y,w,h,0,136,512,148,Color.white);
        void KeyHint232(float x,float y,float width,string key,Color color)
        {
            Tile(x,y,width,21,Op(color,.34f),4);
            Tile(x+1,y+1,width-2,18,ink,3);
            Text(x,y-1,width,21,key,14,color,true);
        }

        // The fill is clipped in texture space. Its graduations stay anchored
        // to the same temperatures as the two overdrive thresholds.
        void Rail232(float x,float y,float width,float height,float fill,Color accent)
        {
            fill=Mathf.Clamp01(fill);
            FieldArt232(x,y,width,height,448,288,512,36,Color.white);
            FieldArt232(x,y,width*fill,height,448,324,512*fill,36,accent);
        }

        void MatchInstruments232(float mid)
        {
            FieldArt232(22,20,222,126,0,288,448,224,Color.white);
            Face23(34,29,36,hero.model.Look);
            Text(77,23,34,46,left.ToString(),30,snow,true,TextAnchor.MiddleRight);
            Text(116,27,34,42,"/ 16",18,pale,true,TextAnchor.MiddleLeft);
            Tile(155,34,1,26,Op(pale,.32f));
            Mark22(12,175,47,22,gold);
            Text(187,24,45,45,hero.eliminations+" KO",18,gold,true);
            Tile(34,72,197,1,Op(pale,.24f));
            Tile(34,105,197,1,Op(pale,.18f));

            int secs=Mathf.Max(0,Mathf.CeilToInt(Duration-clock));
            FieldArt232(mid-73,20,146,57,512,136,384,148,Color.white);
            ChallengeBadge(mid-146,32);
            Color color=secs<=15?coral:secs<=60?gold:snow;
            Mark22(5,mid-45,47,23,color);
            Text(mid-28,18,88,56,(secs/60).ToString("00")+":"+(secs%60).ToString("00"),33,color,true);
            Tile(mid-53,69,106,2,Op(pale,.22f),1);
            Tile(mid-53,69,106*Mathf.Clamp01((Duration-clock)/Duration),2,secs>60?aqua:color,1);
        }

        void Actions232()
        {
            float x=W-281,y=H-101;
            Plate232(x,y,259,73);
            bool ready=hero.drinks>0;
            Color ice=ready?aqua:pale,run=hero.cooldown>0?pale:gold;
            Symbol232(Instrument232.Drink,x+29,y+34,36,ice);
            KeyHint232(x+52,y+12,23,"F",ice);
            Text(x+80,y+7,43,30,"× "+hero.drinks,20,ice,true,TextAnchor.MiddleLeft);
            Text(x+51,y+35,71,23,T("ICED LIME","冰青柠"),14,snow,false,TextAnchor.MiddleLeft);
            Tile(x+121,y+13,1,41,Op(pale,.27f));
            Symbol232(Instrument232.Sprint,x+151,y+34,35,run);
            KeyHint232(x+177,y+12,54,"SHIFT",run);
            Text(x+175,y+35,58,23,hero.cooldown>0?hero.cooldown.ToString("0.0")+" s":T("DASH","冲刺"),15,
                hero.cooldown>0?run:snow,hero.cooldown>0);
        }
    }
}
