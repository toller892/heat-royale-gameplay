using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void TowersSeal(float x,float y,float alpha)
        {
            void Seal(float px,float py,float w,float h,Color tone,float radius=0)
                =>Tile(px,py,w,h,Op(tone,tone.a*alpha),radius);
            Seal(x-2,y+2,82,82,Op(ink,.78f),41);
            Seal(x,y,78,78,gold,39);
            Seal(x+4,y+4,70,70,ink,35);
            Seal(x+10,y+10,58,58,Art.Tint("145164"),29);
            Seal(x+31,y+14,24,24,gold,12);
            Seal(x+26,y+44,26,4,aqua);
            for(int n=0;n<2;n++)
            {
                float c=x+28+22*n;
                Seal(c-1,y+11,2,17,snow);
                Seal(c-3,y+21,6,11,snow);
                Seal(c-5,y+27,10,30,snow);
                Seal(c-7,y+34,14,25,snow);
                Seal(c-8,y+52,16,8,snow);
                for(int k=0;k<6;k++)Seal(c-7,y+36+4*k,14,1.5f,Art.Tint("287189"));
            }
            Seal(x+15,y+59,48,3,aqua,2);
        }
        void TravelCard()
        {
            var was=GUI.color;
            GuideCaption18();float t=flightAge;
            float fadeIn=Sweep(.035f,.39f,t),fadeOut=Sweep(4.9f,5.45f,t);
            float visible=fadeIn*(1-fadeOut);
            if(visible<.001f)return;
            GUI.color=Op(Color.white,visible);
            float x=Mathf.Max(46,.045f*W)-58*(1-OutCubic(t/.52f))-24*fadeOut;
            float y=H-Mathf.Max(162,H*.205f);
            if(shoal18)Seal18(x,y+17,visible);else if(island16)IslandSeal16(x,y+17,visible);else if(melaka13)ClockSeal13(x,y+17,visible);else TowersSeal(x,y+17,visible);
            x+=103;
            Slab(x+1,y-2,39,5,Op(gold,visible));
            Slab(x+45,y-2,8,5,Op(gold,visible));Slab(x+57,y-2,5,5,Op(aqua,visible));
            string title=shoal18?T("SEMPORNA","仙本那"):island16?T("LANGKAWI","兰卡威"):melaka13?T("MELAKA","马六甲"):T("TWIN TOWERS","双子塔");
            var old=GUI.matrix;
            var skew=Matrix4x4.identity;skew.m01=-.09f;skew.m03=(y+48)*.09f;
            GUI.matrix*=skew;
            int size=Zh?62:66;
            Text(x+2,y+11,550,77,title,size,Op(ink,.85f),true,TextAnchor.MiddleLeft);
            Text(x,y+7,550,77,title,size,snow,true,TextAnchor.MiddleLeft);
            if(Zh)Text(x+1.3f,y+7,550,77,title,size,snow,true,TextAnchor.MiddleLeft);
            GUI.matrix=old;
            float sub=Sweep(.19f,.55f,t);
            GUI.color=Op(Color.white,sub*visible);
            float row=y+86+11*(1-sub);
            string place=shoal18?T("TIDAL KEYS   /   SABAH, MALAYSIA","潮汐水城    /    SABAH, MALAYSIA"):island16?T("SKY BRIDGE    /    KEDAH, MALAYSIA","天空之桥    /    KEDAH, MALAYSIA"):melaka13?T("DUTCH SQUARE    /    MALAYSIA","红屋广场    /    MELAKA"):T("KUALA LUMPUR    /    MALAYSIA","吉隆坡    /    KUALA LUMPUR");
            Text(x+1,row+2,525,32,place,20,Op(ink,.93f),true,TextAnchor.MiddleLeft);
            Text(x,row,525,32,place,20,aqua,true,TextAnchor.MiddleLeft);
            string skip=T("SPACE    SKIP","空格    跳过");
            const float wide=126;
            Tile(W-45-wide,H-81,wide,34,Op(ink,.77f*visible*sub),8);
            Text(W-45-wide,H-82,wide,34,skip,16,snow,!Zh);
            GUI.color=was;
        }
    }
}
