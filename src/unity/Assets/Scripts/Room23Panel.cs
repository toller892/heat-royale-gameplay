using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        readonly Color deck23=Art.Tint("142942"),sea23=Art.Tint("214361"),ember23=Art.Tint("FF9660");
        const float BoardW23=1080,BoardH23=656;
        void Left23(float x,float y,float w,float h,string s,int size,Color color,bool bold=false)
            =>Text(x,y,w,h,s,size,color,bold,TextAnchor.MiddleLeft);

        // User-supplied names can span multiple scripts. Never allow them to
        // draw over the status badge or invite controls on the same row.
        void Name23(float x,float y,float w,float h,string s,int size,Color color)
        {
            var clip=label.clipping;
            label.clipping=TextClipping.Clip;
            Left23(x,y,w,h,s??"",size,color);
            label.clipping=clip;
        }
        void Face23(float x,float y,float width,int castId)
        {
            int i=Clamp(castId,0,CastCount-1);
            Tile(x,y,width,width,Color.Lerp(castTones[i],snow,.19f),9);
            GUI.DrawTexture(new Rect(x,y,width,width),portraits[i],ScaleMode.ScaleAndCrop,true,0,Color.white,0,9);
        }
        bool Key23(float x,float y,float w,float h,string s,bool primary=false,bool enabled=true,int size=16)
        {
            var hit=new Rect(x,y,w,h);
            bool hover=enabled&&GUI.enabled&&hit.Contains(Event.current.mousePosition);
            if(enabled&&primary)Melt22(x,y,w,h,10,h>40?13:6,true,true,hover);
            else
            {
                Tile(x,y+2,w,h,Op(ink,.8f),10);
                Tile(x,y,w,h,!enabled?Op(sea23,.62f):hover?Art.Tint("316589"):sea23,10);
            }
            Text(x,y-1,w,h,s,size,enabled?(primary?claret22:snow):Op(pale,.7f),true);
            return enabled&&GUI.Button(hit,GUIContent.none,GUIStyle.none);
        }
        void Field23(Rect r,string id,ref string value,int limit,string placeholder)
        {
            if(edit23==null)
            {
                edit23=new GUIStyle(GUIStyle.none){
                    alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,richText=false,
                    padding=new RectOffset(12,12,0,0),wordWrap=false,fontSize=18,font=han?han:body
                };
                edit23.normal.textColor=edit23.focused.textColor=edit23.hover.textColor=snow;
            }
            bool hot=field23==id;
            Tile(r.x-1,r.y-1,r.width+2,r.height+2,hot?aqua:sea23,9);
            Tile(r.x,r.y,r.width,r.height,ink,8);
            var old=GUI.skin.settings.cursorColor;GUI.skin.settings.cursorColor=gold;
            GUI.SetNextControlName(id);
            value=GUI.TextField(r,value??"",limit,edit23);
            GUI.skin.settings.cursorColor=old;
            if(!hot&&string.IsNullOrEmpty(value))
                Left23(r.x+13,r.y,r.width-26,r.height,placeholder,16,Op(pale,.7f));
        }
        string MyAddress23=>lan23.LocalIP+(lan23.Port==Lan23.DefaultPort?"":":"+lan23.Port);
        void Flash23(string msg)
        {
            hint23=msg;hintUntil23=Time.unscaledTime+2.5f;
        }
        void DrawRoom23()
        {
            if(lan23==null)return;
            if(draftName23==null)draftName23=lan23.Name;
            if(resetFocus23){GUIUtility.keyboardControl=0;resetFocus23=false;}
            bool host=lan23.IsHost,joined=lan23.InRoom;
            var invitation=lan23.Invitation;
            float x=(W-BoardW23)*.5f,y=(H-BoardH23)*.5f;
            Tile(0,0,W,H,Op(ink,.72f));
            Tile(x-2,y-2,BoardW23+4,BoardH23+4,Op(toffee22,.5f),23);
            Tile(x,y,BoardW23,BoardH23,ink,22);
            Tile(x+27,y+81,1026,1,Op(pale,.22f));
            Tile(x+27,y+598,1026,1,Op(pale,.22f));
            var e=Event.current;
            var oldEnabled=GUI.enabled;
            bool modal=invitation!=null||lan23.Connecting;
            if(modal)GUI.enabled=false;
            if(!modal&&e.type==EventType.MouseDown&&field23!="")
            {
                // Commit edits before acting on clicks outside an input box.
                Rect nameBox=NickBox23(x+26,y+99);
                Rect ipBox=AddressBox23(x+534,y+99);
                if((field23==NickField23&&!nameBox.Contains(e.mousePosition))||
                   (field23==IpField23&&!ipBox.Contains(e.mousePosition)))
                {BlurRoomField23();GUIUtility.keyboardControl=0;resetFocus23=false;}
            }
            Mark22(3,x+53,y+42,45,gold);
            Left23(x+90,y+12,260,54,T("LAN PARTY","局域网联机"),Zh?30:36,snow,true);
            if(!joined||host)
            {
                string address=MyAddress23;
                bool hasIP=!string.IsNullOrEmpty(lan23.LocalIP)&&lan23.LocalIP!="127.0.0.1";
                if(hasIP){
                    Left23(x+465,y+21,215,40,"IP    "+address,16,aqua);
                    if(Key23(x+675,y+24,87,34,T("COPY","复制"),false,true,15))
                    {GUIUtility.systemCopyBuffer=address;Flash23(T("Address copied","已复制本机地址"));}
                }
            }
            if(Key23(x+782,y+22,101,38,Zh?"ENGLISH":"中文",false,true,16))Zh=!Zh;
            string back=joined?(host?T("CLOSE ROOM","解散房间"):T("LEAVE ROOM","退出房间")):T("BACK","返回大厅");
            if(Key23(x+894,y+22,159,38,back+"    ESC",false,true,15))
            {
                GUI.enabled=oldEnabled;BackRoom23();return;
            }
            RoomSetup23(x+26,y+99,joined,host);
            if(lan23==null||inBattle23){GUI.enabled=oldEnabled;return;}
            if(joined)RoomRoster23(x+534,y+99,host);
            else RoomSearch23(x+534,y+99);
            if(!modal)
            {
                string active=GUI.GetNameOfFocusedControl();
                if(active==NickField23||active==IpField23)field23=active;
            }
            Notice23(x+27,y+608);
            GUI.enabled=oldEnabled;
            if(modal)RoomPrompt23(invitation);
        }

        Rect NickBox23(float x,float y)=>new Rect(x+244,y+306,222,43);
        Rect AddressBox23(float x,float y)=>new Rect(x+21,y+408,326,47);
        void RoomSetup23(float x,float y,bool joined,bool host)
        {
            bool edit=!joined||host;
            int map=joined?lan23.Map:mapChoice13, level=joined?lan23.Difficulty:Challenge.Level;
            Tile(x,y,486,480,deck23,15);
            if(map==4)
            {
                for(int j=0;j<4;j++)Postcard221(j,new Rect(x+122*j,y,120,131),8);
            }
            else Postcard221(map,new Rect(x,y,486,131),14);
            GUI.DrawTexture(new Rect(x,y,383,131),shade,ScaleMode.StretchToFill,true,0,Color.white,0,14);
            Left23(x+23,y+15,272,29,Landmark221(map),17,gold,true);
            Left23(x+22,y+42,340,64,DestinationName221(map,true),Zh?36:45,snow,true);
            if(edit){Tile(x+416,y+87,51,28,Op(ink,.82f),8);Text(x+416,y+87,51,28,"TAB",14,snow,true);}
            for(int j=0;j<5;j++)
            {
                bool chosen=j==map;
                var box=new Rect(x+18+j*100,y+144,j==4?50:92,60);
                bool hot=edit&&box.Contains(Event.current.mousePosition);
                Tile(box.x,box.y,box.width,box.height,chosen?gold:hot?sea23:ink,9);
                if(j==4)Mark22(7,box.center.x,box.center.y,28,chosen?ink:snow);
                else{
                    Postcard221(j,new Rect(box.x+3,box.y+3,86,33),6);
                    Text(box.x,box.y+35,92,25,DestinationName221(j),14,chosen?ink:snow,true);
                }
                if(chosen)Chosen221(box.xMax-8,box.y+7);
                if(edit&&GUI.Button(box,GUIContent.none,GUIStyle.none))ChangeMap23(j,level);
            }
            for(int i=0;i<3;i++)
            {
                bool selected=i==level;
                float u=x+18+153*i,v=y+218;
                var hit=new Rect(u,v,144,38);
                var color=ModeColor(i);
                Tile(u,v,144,38,selected?color:edit&&hit.Contains(Event.current.mousePosition)?sea23:ink,9);
                for(int f=0;f<=i;f++)Mark22(0,u+31+15*(f-i*.5f),v+19,18,selected?ink:color);
                Text(u+56,v,82,38,ModeName(i),16,selected?ink:snow,true);
                if(edit&&GUI.Button(hit,GUIContent.none,GUIStyle.none))ChangeMap23(map,i);
            }
            Tile(x+18,y+270,450,1,Op(pale,.2f));
            int castId=Clamp(lan23.Cast,0,CastCount-1);
            Face23(x+18,y+286,68,castId);
            Text(x+90,y+282,136,33,castNames[castId],22,snow,true);
            if(PageArrow(x+99,y+323,-1))ChangeLanCast23(-1);
            Text(x+136,y+321,45,29,"A / D",13,pale,true);
            if(PageArrow(x+185,y+323,1))ChangeLanCast23(1);
            Left23(x+244,y+277,221,28,T("YOUR NAME","昵称"),14,pale,true);
            Field23(NickBox23(x,y),NickField23,ref draftName23,12,T("Nickname","昵称"));
            bool start=!joined||!host||lan23.CanStart;
            string action=!joined?T("CREATE ROOM","创建房间"):!host?
                (Ready23?T("UNREADY","取消准备"):T("READY UP","准备")):
                (start?T("START MATCH","开始对局"):lan23.Count<2?
                    T("WAITING FOR PLAYERS","等待玩家加入"):T("WAITING FOR READY","等待其他玩家准备"));
            if(Key23(x+19,y+376,448,55,action,true,start,24)){MainRoomAction23();return;}
            if(start)
            {
                Tile(x+392,y+390,59,25,Op(claret22,.14f),6);
                Text(x+392,y+390,59,25,"ENTER",14,claret22,true);
            }
            string caption=joined?T($"{lan23.Count} players  +  {16-lan23.Count} bots   /   5 min",$"{lan23.Count} 名真人  +  {16-lan23.Count} 名 AI   /   5 分钟")
                :T("2–4 players   /   Bots fill all 16 slots","2–4 人联机   /   AI 自动补齐 16 人");
            Text(x+10,y+441,466,34,caption,15,pale);
        }
    }
}
