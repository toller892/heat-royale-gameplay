using UnityEngine;
namespace HeatRoyale
{
    // Every receiver has a movement, a recurring physical motif, a countercolour,
    // accents per pattern, direction of travel and rhythm. Motifs describe the
    // route traced by the model's own animated ornament, not a random seed.
    internal enum Motif10
    {
        Rails, Reel, Lantern, Wing, Notes, Prowl, Drum, Tickets, Tile, Drill,
        Fan, Skewer, Shock, Twist, Press, Pop, Steam, Confetti, Bite, Disc,
        Sprint, Step, Dive, Spiral, Bubble, Bounce, Bell, Iris, Fracture, Pair,
        Radar, Petal, Clock, Bank, Loop, Moon, Fall, Tram, Kite, Fish, Solar,
        Orb, Veil, Jelly, Thread, Spring, Pulse, Frost, Siren, Chili, Thorn,
        Dragon, Arrow, Thunder, Whale, Peacock, Keris, Orrery, Laurel
    }
    internal readonly struct InspectProfile
    {
        internal readonly string title;
        internal readonly int move,accent;
        internal readonly Motif10 motif;
        internal readonly Color trim;
        internal readonly float spin,beat;
        internal InspectProfile(string label,int gesture,Motif10 motif10,int count,float direction,float beats,int rgb)
        {
            title=label;move=gesture;motif=motif10;accent=count;spin=direction;beat=beats;
            trim=(Color)new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
        }
    }
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class InspectCatalog
    {
        static readonly InspectProfile[] scores={
            default,
            // Market avenue
            new("双塔同频",0,Motif10.Rails,2,1,4,0x9FFFFB),
            new("卷丝回收",4,Motif10.Reel,6,-1,3,0xFFF6C6),
            new("夜灯巡街",6,Motif10.Lantern,3,1,3,0xFFB72C),
            new("扬帆迎风",0,Motif10.Wing,4,-1,2,0xE0FFFF),
            new("铜管游行",8,Motif10.Notes,5,1,5,0xFFDB47),
            new("夜瞳苏醒",3,Motif10.Prowl,3,-1,2,0xBD64FC),
            new("三叠鼓点",1,Motif10.Drum,3,1,3,0xFFCC4A),
            new("取号出单",6,Motif10.Tickets,4,1,4,0xFFF2BE),
            new("三色拼花",4,Motif10.Tile,3,-1,3,0x28F1AE),
            new("钻尖点火",1,Motif10.Drill,7,1,6,0xABE6FF),
            // Close range
            new("芭蕉展扇",7,Motif10.Fan,7,1,2,0xF6FF74),
            new("五串炙火",1,Motif10.Skewer,5,-1,5,0xFF5741),
            new("椰壳共鸣",1,Motif10.Shock,3,-1,2,0xFFDEA7),
            new("奶茶对流",4,Motif10.Twist,2,1,4,0xFFF9E9),
            new("翻面压纹",6,Motif10.Press,4,-1,3,0xFF8446),
            new("爆谷三连",2,Motif10.Pop,9,1,3,0xFFF6C4),
            new("开笼腾云",7,Motif10.Steam,4,1,2,0xE4FFFF),
            new("花火齐鸣",8,Motif10.Confetti,14,-1,4,0xFF796F),
            new("醒狮衔珠",1,Motif10.Bite,2,1,3,0xFFDD34),
            new("抛饼回旋",2,Motif10.Disc,3,-1,4,0xFFF3D7),
            // Rapid
            new("交筷翻花",2,Motif10.Bite,4,-1,6,0xFAF1AB),
            new("电机提速",8,Motif10.Sprint,3,1,5,0xFFED55),
            new("霓虹滑步",2,Motif10.Step,6,-1,6,0x5EEDFF),
            new("落针四拍",6,Motif10.Disc,4,1,4,0xFF85D1),
            new("燕子俯冲",4,Motif10.Dive,2,-1,3,0xF0F9FF),
            new("猫步无声",3,Motif10.Prowl,4,1,4,0xF8BBFF),
            new("卷心螺旋",2,Motif10.Spiral,7,-1,5,0xFFFD9E),
            new("开瓶升泡",7,Motif10.Bubble,9,1,3,0xFF87D6),
            new("凌空抽击",4,Motif10.Bounce,3,1,2,0xD6FF90),
            new("速递签收",6,Motif10.Tickets,3,-1,3,0x68D7FF),
            // Precision
            new("双钟报时",3,Motif10.Bell,2,1,2,0xFFFCDB),
            new("复眼振翅",3,Motif10.Wing,6,1,6,0xA6FF80),
            new("快门定格",6,Motif10.Iris,6,-1,2,0xFFE6F7),
            new("糖晶结窗",3,Motif10.Fracture,6,-1,4,0xE3FCFF),
            new("鸳鸯分杯",4,Motif10.Pair,2,1,2,0xFFE1A1),
            new("点亮灯芯",3,Motif10.Lantern,1,-1,3,0xFFD449),
            new("巡圈校准",6,Motif10.Radar,8,1,3,0xF4FF72),
            new("收听夜市",3,Motif10.Pulse,7,1,5,0x6DFAF4),
            new("浮伞开花",8,Motif10.Petal,7,1,3,0xFFF1E9),
            new("灵猫上弦",6,Motif10.Clock,12,-1,6,0x89E6E1),
            // Deflection
            new("花砖折返",4,Motif10.Bank,4,-1,4,0xFFDE67),
            new("九层虹彩",8,Motif10.Tile,9,1,3,0x8EFFFF),
            new("藤环归位",4,Motif10.Loop,2,1,3,0xF6E6BC),
            new("梳月成弧",2,Motif10.Moon,5,-1,3,0xF7F7F1),
            new("焦糖垂瀑",7,Motif10.Fall,5,-1,4,0xFFC962),
            new("三跳回球",4,Motif10.Bounce,1,-1,3,0xFFFFDB),
            new("电车入站",0,Motif10.Tram,3,1,2,0xFFE397),
            new("收线放鸢",6,Motif10.Kite,4,1,2,0xFF73B8),
            new("双鲤绕灯",4,Motif10.Fish,2,-1,3,0xFC9144),
            new("星陀空转",2,Motif10.Spiral,5,1,6,0xFF6CC3),
            // Throwables
            new("食日焰环",5,Motif10.Solar,8,-1,3,0xFFF080),
            new("蜂蜜挂珠",5,Motif10.Fall,7,1,3,0xFFEC90),
            new("紫瓣绽放",5,Motif10.Petal,5,-1,5,0xFF81DD),
            new("烤粒迸裂",5,Motif10.Skewer,6,1,4,0xFFCF56),
            new("西瓜滚珠",5,Motif10.Orb,5,1,2,0xFF6C65),
            new("红雾翻涌",5,Motif10.Veil,5,-1,2,0xFFAA51),
            new("双黄绕心",5,Motif10.Pair,2,-1,3,0xFFDF41),
            new("面线翻飞",5,Motif10.Twist,4,-1,5,0xFFF9BE),
            new("跳糖散花",5,Motif10.Pop,12,-1,5,0x56FFF8),
            new("水母上浮",5,Motif10.Jelly,5,1,2,0x87EFFF),
            // Machines
            new("娘惹穿针",6,Motif10.Thread,5,1,4,0xAFF6FD),
            new("麻薯回弹",1,Motif10.Spring,4,-1,3,0xFFEFFF),
            new("八哥应答",6,Motif10.Notes,3,-1,2,0xF4F7A7),
            new("糖浆缠绕",4,Motif10.Reel,4,1,2,0xFFEE87),
            new("包子发车",6,Motif10.Tram,2,-1,3,0xFFEEE7),
            new("竹骨开伞",7,Motif10.Fan,8,-1,3,0xF3E296),
            new("旋灯扫街",2,Motif10.Radar,6,-1,4,0x63FFF5),
            new("纸影分身",8,Motif10.Lantern,2,1,2,0xFFEA82),
            new("冰沙喷涌",7,Motif10.Pop,7,1,2,0xFCA2E6),
            new("锅盖泄压",1,Motif10.Steam,3,-1,4,0xFFFAD7),
            // Thermal
            new("冷热交替",7,Motif10.Frost,3,-1,3,0xFF5E40),
            new("赤道通行",8,Motif10.Sprint,5,-1,3,0xFFCE51),
            new("跳塞飞沫",2,Motif10.Bubble,6,-1,5,0xF8FFBB),
            new("琥珀显影",3,Motif10.Iris,8,1,3,0xFFFFB8),
            new("吐司出炉",1,Motif10.Press,2,1,2,0xFFCC81),
            new("微风起叶",2,Motif10.Wing,4,1,4,0x90FFFD),
            new("雨幕调频",7,Motif10.Pulse,9,-1,3,0x7CFCFF),
            new("熔点警报",1,Motif10.Siren,2,1,6,0xFFE66B),
            new("青柠结算",6,Motif10.Step,4,1,4,0xFFF785),
            new("日影移针",3,Motif10.Clock,8,1,3,0xCEFFFF),
            new("辣椒升压",0,Motif10.Chili,5,1,4,0xFFCA31),
            new("风扇解锁",7,Motif10.Drill,6,-1,3,0xBBFAFF),
            new("日冕充能",3,Motif10.Solar,12,1,4,0x83EFFF),
            new("榴莲燃芯",5,Motif10.Thorn,9,-1,3,0xFAFE91),
            new("赤龙出海",8,Motif10.Dragon,7,1,5,0xFFCC28),
            new("霜弦望月",3,Motif10.Arrow,6,-1,3,0xEBFDFF),
            new("九霄雷阵",1,Motif10.Thunder,4,1,6,0xF3FF5E),
            new("星海鲸歌",4,Motif10.Whale,7,-1,3,0x73C6FF),
            new("金羽开屏",8,Motif10.Peacock,7,1,7,0x25F7D4),
            new("一刃分潮",9,Motif10.Keris,5,-1,4,0xFFD477),
            new("指尖天仪",10,Motif10.Orrery,8,1,3,0xFFCD57),
            new("掌中神罚",11,Motif10.Laurel,6,-1,4,0x74EEFF)
        };
        internal static InspectProfile Get(int id)=>scores[id];
        static readonly float[] standard={0,2.15f,2.7f,3.3f,4.1f,5};
        static readonly float[] miracles={11.6f,11.2f,11,12,12.5f,11.4f,12.2f,11.8f};
        internal static float TimeFor(int id,int rank)=>Arsenal.IsMythic(id)?miracles[id-85]:standard[rank];
    }
}
