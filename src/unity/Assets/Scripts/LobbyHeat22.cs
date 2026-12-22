using UnityEngine;
using static UnityEngine.Mathf;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        Texture2D marks22;
        float ignite22=-4,turntable22;
        string hover22;
        static readonly int TitleID22=Shader.PropertyToID("_Lobby22");
        static readonly int FeetID22=Shader.PropertyToID("_Hearth22");

        void HeatLobbyFrame22(){
            bool visible=phase==Phase.Title&&!armoryOpen&&!previewSequence&&!studioPose;
            if(!visible){Shader.SetGlobalVector(TitleID22,Vector4.zero);return;}
            var feet=world.WorldToViewportPoint(hero.Pos+Vector3.up*.01f);
            float glint=Exp(-3.3f*Max(0,lobbyTime-ignite22));
            Shader.SetGlobalVector(TitleID22,new Vector4(1,lobbyTime,inspect,glint));
            Shader.SetGlobalVector(FeetID22,new Vector4(feet.x,feet.y,feet.z,
                .68f/Max(.25f,feet.z*2*Tan(world.fieldOfView*.5f*Deg2Rad))));
        }
        // Solid original silhouettes in a 24-tile alpha atlas. All labels
        // remain accessible without having to decode a key legend.
        void Mark22(int index,float x,float y,float size,Color color)
        {
            if(Event.current.type!=EventType.Repaint||!marks22)return;
            Color old=GUI.color;
            GUI.color=color;
            GUI.DrawTextureWithTexCoords(new Rect(x-size*.5f,y-size*.5f,size,size),marks22,
                new Rect((index%8)*.125f,(2-index/8)/3f,.125f,1/3f));
            GUI.color=old;
        }
        bool Over22(Rect r,string hint)
        {
            if(checking||!r.Contains(Event.current.mousePosition))return false;
            hover22=hint;return true;
        }
        void Hint22()
        {
            if(string.IsNullOrEmpty(hover22)||Event.current.type!=EventType.Repaint)return;
            var at=Event.current.mousePosition;
            float w=Clamp(hover22.Length*(Zh?14:8.85f)+38,110,520);
            float x=Clamp(at.x-w*.48f,12,W-w-12),y=at.y<72?at.y+31:at.y-52;
            Tile(x,y+3,w,36,Op(ink,.49f),9);
            Melt22(x,y,w,36,9,4);
            Text(x,y-1,w,36,hover22,15,snow,false);
        }
        bool Icon22(float x,float y,float size,int mark,string hint,bool on=false,bool muted=false)
        {
            var r=new Rect(x,y,size,size);
            bool hot=Over22(r,hint);
            Melt22(x,y,size,size,11,size>48?13:9,on,on,hot);
            float mid=x+size*.5f,top=y+size*.5f;
            Mark22(mark,mid,top,size*(hot?.72f:.65f),on?claret22:muted?toffee22:hot?gold:snow);
            if(muted&&Event.current.type==EventType.Repaint){
                var old=GUI.matrix;Around(mid,top,-48);
                Tile(mid-size*.34f,top-2,size*.68f,5,ink,2);
                Tile(mid-size*.34f,top-1,size*.68f,2.6f,coral,2);
                GUI.matrix=old;
            }
            return GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void Lobby()
        {
            hover22=null;
            float l=Max(62,(W-1170)*.28f+56), y=H*.5f-334;
            MapPicker13(l,y);
            DifficultyButtons(l,y+271);
            CastChoices(l,y+316);

            var play=new Rect(l,y+446,306,60);
            bool glow=Over22(play,T("Play   ·   Enter","开始游戏    Enter"));
            Melt22(l,y+446,306,60,14,18,true,true,glow);
            Mark22(6,l+51,y+476,36,claret22);
            ActionLabel22(l+(Zh?83:99),y+449,true);
            Tile(l+226,y+463,62,26,Op(claret22,.12f),6);
            Text(l+226,y+462,62,26,"ENTER",15,claret22,true);
            bool start=GUI.Button(play,GUIContent.none,GUIStyle.none);
            if(Icon22(l+318,y+446,58,fps?12:13,fps?T("First person   ·   V","第一人称   ·   V 切换"):T("Third person   ·   V","第三人称   ·   V 切换")))fps=!fps;
            bool range=Icon22(l+387,y+446,58,14,T("Practice range   ·   T","试枪场   ·   T"));
            if(LanEntry23(l,y+521)){OpenRoom23();return;}
            if(actingReel){
                Melt22(l,y+575,445,58,10,16);
                Mark22(17,l+33,y+600,32,gold);
                Text(l+59,y+582,160,33,castNames[castIndex],24,gold,true,TextAnchor.MiddleLeft);
                Text(l+212,y+580,208,32,(Zh?moodsCN:moodsEN)[mood],16,snow,false,TextAnchor.MiddleRight);
                Tile(l+15,y+616,415,5,Op(pale,.26f),2);
                Tile(l+15,y+616,415*actingTime/14,5,gold,2);
            }else{
                GearIcons(l,y+580,50,true);
                var armory=new Rect(l+232,y+576,213,51);
                bool hot=Over22(armory,T("Open the armory   ·   U","打开武器库   ·   U"));
                Melt22(armory.x,armory.y,213,51,11,22,false,false,hot);
                Mark22(15,l+266,y+601,34,gold);
                ActionLabel22(l+(Zh?304:298),y+574,false);
                Mark22(21,l+417,y+601,22,toffee22);
                if(GUI.Button(armory,GUIContent.none,GUIStyle.none))OpenArmory();
            }
            float dock=W-249;
            bool mute=AudioListener.volume<=.5f;
            if(Icon22(dock,26,46,8,lobbyMusic?T("Music on   ·   N","音乐开   ·   N"):T("Music off   ·   N","音乐关   ·   N"),false,!lobbyMusic))SwitchMusic();
            if(Icon22(dock+57,26,46,9,mute?T("Muted   ·   M","静音   ·   M"):T("Sound on   ·   M","声音开   ·   M"),false,mute))MuteAudio();
            if(Icon22(dock+114,26,46,10,Zh?"English":"中文"))Zh=!Zh;
            bool preview=!actingReel&&Icon22(dock+171,26,46,11,T("Intro and results   ·   P","入场与胜负预览   ·   P"));
            float c=W-76,h=H*.5f+24;
            if(Icon22(c,h-114,43,17,actingReel?T("End preview   ·   C","退出预览   ·   C"):T("Face preview   ·   C","表情预览   ·   C"),actingReel))ToggleActing();
            if(Icon22(c,h-60,43,16,T("Expression   ·   E","切换表情   ·   E"),!actingReel&&mood!=0))NextMood();
            if(Icon22(c,h+7,43,18,T("Rotate   ·   drag","旋转角色   ·   按住拖动")))turntable22+=90;
            if(Icon22(c,h+61,43,19,T("Zoom   ·   scroll","切换远近   ·   滚轮缩放"),inspectTarget>.5f))
                inspectTarget=inspectTarget>.5f?0:1;
            Hint22();
            if(preview)OpenPreview();else if(start)LaunchRound();else if(range)Range();
        }
    }
}
