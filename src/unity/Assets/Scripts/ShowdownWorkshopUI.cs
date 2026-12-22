using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        string Price(int q)
        {
            return q==4?T("1 CORE","1 核心"):q+T(" PARTS"," 零件");
        }
        void WorkshopBearing(Vector3 dest,float x,float y,string caption,Color tint)
        {
            var diff=dest-hero.Pos;
            Ribbon232(x,y,221,34);
            var before=GUI.matrix;
            Around(x+19,y+16,Mathf.Atan2(diff.x,diff.z)*Mathf.Rad2Deg-yaw);GUI.color=tint;
            GUI.DrawTexture(new Rect(x+10,y+7,18,18),playerArrow);
            GUI.color=Color.white;GUI.matrix=before;
            SkillLabel12(x+35,y,125,32,caption,15,tint);
            Text(x+161,y,48,32,Mathf.CeilToInt(diff.magnitude)+" m",16,snow,true,TextAnchor.MiddleRight);
        }
        void WorkshopHud()
        {
            int w=hero.weapon,q=hero.Grade(w);
            float y=FieldSupplyTop232;
            // Hide the empty materials strip at spawn. A salvage pick-up or
            // any equipped weapon brings it back, including the last core.
            if(q>0||hero.parts>0||hero.cores>0)
            {
                Ribbon232(22,y,261,33);
                if(q>0)Text(31,y,78,31,Quality(q),14,Arsenal.Tint(q),true);
                else Mark22(15,71,y+15,19,pale);
                Symbol232(Instrument232.Parts,121,y+15,18,aqua);
                Text(134,y,72,31,T("PARTS ","零件 ")+hero.parts,14,aqua,true,TextAnchor.MiddleLeft);
                Symbol232(Instrument232.Core,209,y+15,17,gold);
                Text(221,y,55,31,T("CORE ","核心 ")+hero.cores,14,gold,true,TextAnchor.MiddleLeft);
            }
            if(!practice)
            {
                Ribbon232(W-282,194,75,32);
                Text(W-282,194,75,30,T("TAB  MAP","Tab 全图"),13,snow);
                float dBest=float.PositiveInfinity;int nearest=0;
                for(int i=0;i<DistrictBenches.Length;i++)
                {
                    float d=(hero.Pos-DistrictBenches[i]).sqrMagnitude;
                    if(Climate.Outside(DistrictBenches[i]))d+=500;
                    if(d<dBest){nearest=i;dBest=d;}
                }
                WorkshopBearing(DistrictBenches[nearest],22,150,T("MOD STATION","改装台"),aqua);
                Delivery core=null,myth=null;float gap=float.MaxValue,other=float.MaxValue;
                foreach(var d in crates)
                {
                    if(!d.Live)continue;
                    float dist=(d.pos-hero.Pos).sqrMagnitude+(Climate.Outside(d.pos)?40000:0);
                    if(d.mythic>0)
                    {
                        if(dist<other){other=dist;myth=d;}
                    }
                    else if(dist<gap){gap=dist;core=d;}
                }
                float row=187;
                if(myth!=null)
                {
                    bool aboard=melaka13&&(myth==ferryBox13[0]||myth==ferryBox13[1]);
                    string signal=shoal18&&(myth.pos-Semporna18.Prize).sqrMagnitude<.02f?T("RIG HELIPAD","平台顶层"):island16&&(myth.pos-IslandRoute16.Prize).sqrMagnitude<.02f?T("ON SKY BRIDGE","桥面神话箱"):aboard?(myth==ferryBox13[0]?T("EAST FERRY","东侧游船 · 神话箱"):T("WEST FERRY","西侧游船 · 神话箱")):
                        myth.grounded?NameOf(myth.mythic):T("MYTHIC INBOUND","神话箱降落中");
                    WorkshopBearing(myth.pos,22,row,signal,Arsenal.Tint(6));
                    row+=37;
                }
                if(core!=null)
                {
                    WorkshopBearing(core.pos,22,row,core.loose?T("CORE","遗落核心"):core.grounded?T("GOLD CRATE","传奇空投"):T("GOLD INBOUND","金箱降落中"),gold);
                    row+=37;
                }
                if(dispatched<Waves)
                {
                    bool pair=dispatched==1||dispatched==3||dispatched==5||dispatched%2==0;
                    Ribbon232(22,row,221,34);
                    Text(23,row,219,31,(pair?T("MYTHIC + GOLD    ","神话 + 传奇     "):T("GOLD DROP    ","传奇空投     "))+Mathf.CeilToInt(Mathf.Max(0,nextDrop-clock))+" s",15,pair?Arsenal.Tint(6):gold);
                }
                if(clock<dispatchBanner&&starAge20<0&&oracleAge21<0)
                {
                    float h1=clock<10?121:89;
                    Tile(W*.5f-201,h1,402,36,Op(ink,.94f),10);
                    Text(W*.5f-201,h1,402,36,lastMythic>0?T("MYTHIC    /    ","神话空投    ·    ")+NameOf(lastMythic):T("GOLD DROP   /   LEGENDARY CORE","传奇核心空投  ·  追踪金色光柱"),18,lastMythic>0?Arsenal.Tint(6):gold,true);
                }
                if(bench<0&&nearby==null&&hero.armed&&examining==0)
                {
                    Ribbon232(22,y-30,261,28);
                    Text(24,y-29,256,25,T("Y   INSPECT     /     HOLD X   SALVAGE","Y   检视武器     ·     按住 X   拆解"),14,snow);
                }
            }
            if(nearMyth!=null)
            {
                int item=nearMyth.mythic,slot=MythSlot(hero,item);
                float top=H-262-(hero.heat>=80?27:0);
                Panel(W*.5f-215,top,430,76,13);
                Thumb(item,new Rect(W*.5f-205,top+6,119,61));
                Text(W*.5f-78,top+6,281,32,Quality(6)+"    /    "+NameOf(item),18,Arsenal.Tint(6),true);
                Text(W*.5f-78,top+37,281,30,hero.Owns(slot)?T("E   REPLACE   ","E   替换   ")+NameOf(hero.WeaponId(slot)):T("E   OPEN AND EQUIP","E    开箱装备"),16,snow);
                return;
            }
            if(practice&&trialDrop!=null&&trialDrop.Live)
                WorkshopBearing(trialDrop.pos,23,298,T("MYTHIC CRATE","粉色神话箱"),Arsenal.Tint(6));
            if(bench<0&&nearby==null&&scrapElapsed<=0)return;
            if(bench>=0&&announceUntil>clock&&upgradeSlot==0&&scrapElapsed<=0)
            {
                Tile(W*.5f-215,H-304,430,34,Op(ink,.91f),9);
                Text(W*.5f-215,H-304,430,34,note,16,gold);
            }
            float x=W*.5f-215,h=H-262-(hero.heat>=80?27:0);
            string head,detail;
            Color tone;
            float progress=0;
            if(scrapElapsed>0)
            {
                head=T("SALVAGE    ","正在拆解    ")+NameOf(scrapId);
                detail=T("RELEASE X TO CANCEL","松开 X 取消");
                tone=gold;progress=scrapElapsed/SalvageSeconds;
            }
            else if(bench>=0)
            {
                head=T("MOD STATION","改装台");
                tone=q>=5?Arsenal.Tint(q):aqua;
                if(q==0)detail=T("FIND A WEAPON FIRST","先捡一把武器");
                else if(q==6)detail=T("MYTHIC   /   AIRDROP ONLY","神话   ·   仅空投获取，无法改装");
                else if(q==5)detail=T("LEGENDARY  /  MAX GRADE","传奇   ·   已达到最高品质");
                else
                {
                    head=NameOf(hero.WeaponId(w))+"    "+Quality(q)+"  >  "+Quality(q+1);
                    tone=Arsenal.Tint(q+1);
                    if(upgradeSlot!=0)
                    {
                        detail=T("UPGRADING    ","正在改装    ")+(WorkSeconds-upgradeElapsed).ToString("0.0")+" s";
                        progress=upgradeElapsed/WorkSeconds;
                    }
                    else if(CanAfford(q))detail=T("E   UPGRADE    /    ","E    改装    ·    ")+Price(q)+"    /    2 s";
                    else detail=T("NEED  ","需要 ")+Price(q)+(q==4?T("   /   FIND GOLDEN DROP","   ·   寻找金色空投"):T("   /   HOLD X TO SALVAGE","   ·   按住 X 拆解武器"));
                }
            }
            else
            {
                var l=nearby;
                int same=hero.FindWeapon(l.id);
                bool full=same==0&&hero.FreeSlot(l.id)==0;
                head=Quality(l.rank)+"    "+NameOf(l.id);
                tone=Arsenal.Tint(l.rank);
                string grab=full?T("E   SWAP + SALVAGE","E 替换并回收旧武器"):same==0?T("WALK TO PICK UP","靠近拾取"):T("DUPLICATE","同款");
                detail=grab+T("    /    HOLD X   +","    ·    按住 X 拆解地面武器 +")+Arsenal.Salvage(l.rank);
            }
            Panel(x,h,430,76,13);
            Text(x+5,h+4,420,33,head,19,tone,true);
            Text(x+5,h+35,420,30,detail,15,snow);
            Tile(x+14,h+67,402,4,Op(tone,.26f),2);
            Tile(x+14,h+67,402*Mathf.Clamp01(progress),4,tone,2);
        }
    }
}
