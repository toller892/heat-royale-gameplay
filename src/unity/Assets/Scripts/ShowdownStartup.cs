using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // A cold launch is its own state. Returning from a match, practice or
        // the results preview never touches the startup timeline.
        enum Ident { Orbit, Tide, Advisory, Story }
        bool includeStory236;
        Ident slate;
        float slateTime;
        bool chimeFired;
        Material openingArt;
        Texture2D orbitMark,tideMark;
        CameraClearFlags oldClear;
        int oldMask;
        DepthTextureMode oldDepth;
        const float OrbitSeconds=2.10f, TideSeconds=2.80f, HealthSeconds=5.60f;
        float SlateLength=>slate==Ident.Orbit?OrbitSeconds:slate==Ident.Tide?TideSeconds:slate==Ident.Advisory?HealthSeconds:StoryLength236;
        static readonly string[] HealthLines={
            "抵制不良游戏，拒绝盗版游戏。","注意自我保护，谨防受骗上当。",
            "适度游戏益脑，沉迷游戏伤身。","合理安排时间，享受健康生活。"
        };
        static readonly string[] HealthEnglish={
            "Choose games wisely. Avoid pirated copies.","Protect your information. Watch out for scams.",
            "Play in moderation. Take regular breaks.","Make time for life away from the screen."
        };
        void StartIdents(bool includeStory=true)
        {
            includeStory236=includeStory;
            if(!openingArt)
            {
                openingArt=new Material(Resources.Load<Shader>("StudioMarks"));
                orbitMark=Resources.Load<Texture2D>("FeedMobOrbit");
                tideMark=Resources.Load<Texture2D>("SummerTide");
            }
            oldClear=world.clearFlags;oldMask=world.cullingMask;oldDepth=world.depthTextureMode;
            world.clearFlags=CameraClearFlags.SolidColor;
            world.depthTextureMode=DepthTextureMode.None;
            world.cullingMask=0;
            phase=Phase.Startup;
            lens.startup=openingArt;
            if(!checking)Cursor.visible=false;
            ShowIdent(Ident.Orbit);
        }
        void ShowIdent(Ident next)
        {
            slate=next;slateTime=0;chimeFired=false;
            fx.StopFestival();
            if(slate==Ident.Advisory&&includeStory236)PrepareStory236();
            if(slate==Ident.Story){StartStory236();return;}
            openingArt.SetTexture("_Emblem",slate==Ident.Orbit?orbitMark:tideMark);
            UpdateMark();
        }
        void UpdateMark()
        {
            openingArt.SetVector("_Slide",new Vector4((int)slate,slateTime,SlateLength,0));
        }
        void AdvanceIdent(float dt,bool advance=false)
        {
            if(phase!=Phase.Startup)return;
            bool story=slate==Ident.Story;
            if(story)TickStory236(dt);
            else slateTime+=dt;
            bool notice=slate==Ident.Advisory;
            if(slateTime>=SlateLength-.00001f || (advance&&(story||slateTime>=(notice?.55f:.17f))))
            {
                if(!story&&!notice){ShowIdent(slate==Ident.Orbit?Ident.Tide:Ident.Advisory);return;}
                if(notice&&includeStory236){ShowIdent(Ident.Story);return;}
                lens.startup=null;
                if(story)StopStory236();
                world.clearFlags=oldClear;world.cullingMask=oldMask;world.depthTextureMode=oldDepth;
                phase=Phase.Title;Release();
                // Come up directly on the selected character, no city camera.
                Welcome();
                return;
            }
            if(story)return;
            if(!notice&&!chimeFired&&slateTime>=.075f)
            {
                fx.PlayFestival(slate==Ident.Orbit?5:6);chimeFired=true;
            }
            UpdateMark();
        }
        void DrawHealthAdvisory()
        {
            if(slate==Ident.Story){DrawStory236();return;}
            if(slate!=Ident.Advisory)return;
            var saved=GUI.color;
            float visibility=Sweep(0,.36f,slateTime)*(1-Sweep(HealthSeconds-.36f,HealthSeconds,slateTime));
            float cx=W*.5f,cy=H*.5f;
            bool chinese=Zh&&han;
            string[] lines=chinese?HealthLines:HealthEnglish;
            GUI.color=Op(Color.white,visibility);
            // A small clock above the heading turns once through the reading period.
            float top=cy-192f;
            Tile(cx-23,top-23,46,46,gold,23);
            Tile(cx-20,top-20,40,40,ink,20);
            Tile(cx-1.6f,top-13,3.2f,15,snow,1.5f);
            var old=GUI.matrix;
            Around(cx,top,114+360*slateTime/HealthSeconds);
            Tile(cx-1.5f,top-11,3,12,gold,1.4f);
            GUI.matrix=old;
            Tile(cx-3,top-3,6,6,snow,3);
            Text(cx-350,cy-153,700,60,chinese?"健康游戏忠告":"HEALTHY GAMING",chinese?38:46,gold,true);
            float rail=chinese?153:177;
            Tile(cx-rail-70,cy-124,70,2,Op(gold,.5f));
            Tile(cx+rail,cy-124,70,2,Op(gold,.5f));
            for(int i=0;i<lines.Length;i++)
                Text(cx-460,cy-61+57*i,920,51,lines[i],chinese?28:24,snow);
            GUI.color=Op(Color.white,visibility*Sweep(.6f,.97f,slateTime));
            Text(cx-300,cy+208,600,36,chinese?"按空格继续":"SPACE TO CONTINUE",chinese?17:19,pale,!chinese);
            GUI.color=saved;
        }
        void DisposeIdents()
        {
            StopStory236();
            if(openingArt)Destroy(openingArt);
            if(surfPaint)Destroy(surfPaint);
            ReleaseSurf();
        }
    }
}
