using System.IO;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Only the host runs the workshop rules. All positions, the target and
        // the price are evaluated from its own world, never from a client.
        void GuestHolding23(Actor a,bool heldX)=>shops23[a.id].holdingX=heldX;
        void StopGuestUpgrade23(Actor a)=>StopUpgrade23(a,shops23[a.id]);
        void GuestWorkshop23(Actor a,float dt,bool pressedE,bool heldE,bool pressedX,bool interrupt)
        {
            if(!Human23(a)||!a.alive)return;
            var s=shops23[a.id];
            FindWorkshop23(a,s);
            HoldSalvage23(a,s,pressedX,dt,interrupt);
            // E is edge-triggered. Holding it cannot repeatedly spend parts
            // or pick up the next item after an interaction.
            if(pressedE&&!s.latched&&s.held<=0)
            {
                if(Claim23(a))
                {
                    StopUpgrade23(a,s);
                    ShopFeedback23(a,ShopEvent23.Mythic,a.WeaponId(a.weapon));
                    return;
                }
                if(s.station>=0)BeginUpgrade23(a,s);
                else SwapWeapon23(a,s);
            }
            AdvanceUpgrade23(a,s,dt,interrupt||a.jumped);
        }

        // The same outcomes are presented in the local language regardless of
        // which computer hosted the game. Never transmit user-supplied HUD text.
        enum ShopEvent23:byte {None,Drink,Pickup,Better,Owned,Swap,Salvaged,Unarmed,Maximum,NeedCore,NeedParts,Started,Canceled,Upgraded,Mythic}
        void ShopFeedback23(Actor a,ShopEvent23 cue,int id=0,int value=0,int grade=0)
        {
            if(a==hero){PresentShop23(cue,id,value,grade);return;}
            var s=shops23[a.id];
            s.cue=cue;s.item=(byte)id;s.value=(byte)value;s.grade=(byte)grade;
            unchecked{s.revision++;}
        }
        void PresentShop23(ShopEvent23 cue,int id,int value,int grade)
        {
            switch(cue)
            {
                case ShopEvent23.Drink:
                    // A guest's equipped weapon and drink count already cue
                    // pickup sound when ReadActor23 applies the inventory.
                    if(!Guest23)fx.Sound(0,hero.Eye,false);
                    Tell("ICED LIME  +1     /     F  TO DRINK","冰青柠 +1     ·     F 喝饮料");break;
                case ShopEvent23.Pickup:case ShopEvent23.Better:
                    if(!Guest23||cue==ShopEvent23.Better||hero.weapon!=value)fx.Sound(0,hero.Eye,false);
                    string gun=NameOf(id);
                    string hint=hero.weapon==value?T("READY","已装备"):T("PRESS ","按 ")+value;
                    if(cue==ShopEvent23.Better)hint=T("UPGRADED","同款升阶");
                    Tell(gun+"    /    "+hint,Quality(grade)+"  ·  "+gun+"    "+hint);break;
                case ShopEvent23.Owned:
                    Tell("ALREADY OWNED","已持有同款，可按住 X 拆解地面武器");break;
                case ShopEvent23.Swap:
                    if(!Guest23)fx.Sound(0,hero.Eye,false);
                    Tell(NameOf(id)+"   +"+value+" PARTS",NameOf(id)+" 已装备  ·  旧武器回收 +"+value);break;
                case ShopEvent23.Salvaged:
                    fx.Sound(14,hero.Eye,false);
                    Tell("SALVAGED   +"+value+" PARTS","已拆解 "+NameOf(id)+"   ·   零件 +"+value);break;
                case ShopEvent23.Unarmed:Tell("EQUIP A WEAPON","先捡一把武器");break;
                case ShopEvent23.Maximum:Tell("MAX GRADE","已达到最高品质");break;
                case ShopEvent23.NeedCore:Tell("GET A CORE FROM A DROP","去金色空投争夺传奇核心");break;
                case ShopEvent23.NeedParts:Tell("HOLD X TO SALVAGE","按住 X 拆解多余武器获取零件");break;
                case ShopEvent23.Started:
                    ClearSight();fx.Sound(13,hero.Eye,false);break;
                case ShopEvent23.Canceled:Tell("CANCELED  /  NO COST","改装中断，材料已保留");break;
                case ShopEvent23.Upgraded:
                    ArsenalFX.Awaken(hero.Pos+Vector3.up*1.12f,id,grade);
                    fx.Sound(18,hero.Eye,false);fx.Sound(grade==5?21:0,hero.Eye,false,.12f);
                    Tell("UPGRADE   /   "+Quality(grade),NameOf(id)+"   ·   "+Quality(grade)+(grade==5?"觉醒":"改装完成"));break;
                case ShopEvent23.Mythic:
                    ClearSight();fx.DropCue(true,true);
                    ArsenalFX.Awaken(hero.Pos+Vector3.up*1.38f,id,6);
                    Tell("MYTHIC   /   "+NameOf(id),"神话已装备   ·   "+NameOf(id));break;
            }
        }
        // Three fixed records of nine bytes, in host seat order. No clocks,
        // target references, inventory or authority flow back to the host.
        void WriteShop23(BinaryWriter w)
        {
            for(int seat=1;seat<4;seat++)
            {
                var s=shops23[seat];
                w.Write((byte)s.slot);w.Write((byte)(255*Mathf.Clamp01(s.progress/WorkSeconds)));
                w.Write((byte)s.salvageId);w.Write((byte)(255*Mathf.Clamp01(s.held/SalvageSeconds)));
                w.Write(s.revision);w.Write((byte)s.cue);w.Write(s.item);w.Write(s.value);w.Write(s.grade);
            }
        }
        void ReadShop23(BinaryReader r)
        {
            for(int seat=1;seat<4;seat++)
            {
                int slot=r.ReadByte(),progress=r.ReadByte(),id=r.ReadByte(),held=r.ReadByte();
                byte revision=r.ReadByte();
                var cue=(ShopEvent23)r.ReadByte();
                byte item=r.ReadByte(),value=r.ReadByte(),grade=r.ReadByte();
                bool gun=cue==ShopEvent23.Pickup||cue==ShopEvent23.Better;
                if(slot>4||id>Arsenal.Total||held>0&&id==0||item>Arsenal.Total||grade>6||cue>ShopEvent23.Mythic||
                    gun&&(value<1||value>4||grade<1||grade>4||item<1||item>Arsenal.Count)||
                    cue==ShopEvent23.Upgraded&&(grade<2||grade>5||item<1||item>Arsenal.Count)||
                    cue==ShopEvent23.Mythic&&item<=Arsenal.Count)throw new InvalidDataException("Workshop");
                if(seat!=WireId23(0))continue;
                var s=LocalShop23;
                s.slot=slot;s.progress=progress*(WorkSeconds/255f);
                s.salvageId=id;s.held=held*(SalvageSeconds/255f);
                if(s.revision==revision)continue;
                s.revision=revision;s.cue=cue;s.item=item;s.value=value;s.grade=grade;
            }
        }
        void GuestFocus23(float dt)
        {
            var s=LocalShop23;
            if(!hero.alive){s.cue=ShopEvent23.None;s.slot=0;s.held=0;s.station=-1;s.target=null;return;}
            if(s.cue==ShopEvent23.None)return;
            PresentShop23(s.cue,s.item,s.value,s.grade);
            s.cue=ShopEvent23.None;
        }
    }
}
