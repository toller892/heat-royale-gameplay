using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void Slab(float x,float y,float w,float h,Color color,float slant=.19f)
        {
            var save=GUI.matrix;
            var tilt=Matrix4x4.identity;tilt.m01=-slant;tilt.m03=slant*(y+h*.5f);
            GUI.matrix*=tilt;Tile(x,y,w,h,color);GUI.matrix=save;
        }
        void SplashWord(float mid,float y,string word,int px,Color fill,Color edge)
        {
            label.font=score;label.fontSize=px;
            float width=label.CalcSize(new GUIContent(word)).x+16;
            float h=px*1.27f;
            var old=GUI.matrix;
            var tilt=Matrix4x4.identity;tilt.m01=-.123f;tilt.m03=(y+h*.5f)*.123f;
            GUI.matrix*=tilt;
            float depth=px*.036f;
            for(int j=0;j<8;j++)
            {
                float a=Mathf.PI*j/4;
                Text(mid-width*.5f+Mathf.Sin(a)*depth,y+depth+Mathf.Cos(a)*depth,width,h,word,px,ink,true);
            }
            Text(mid-width*.5f,y+depth,width,h,word,px,edge,true);
            Text(mid-width*.5f,y-depth*.24f,width,h,word,px,fill,true);
            GUI.matrix=old;
        }
        const float SurfDuration=1.10f;
        bool InSurf=>phase==Phase.Title&&lobbyTime<SurfDuration;
        Material surfPaint;
        RenderTexture surfTarget;
        void ReleaseSurf()
        {
            if(!surfTarget)return;
            RenderTexture.ReleaseTemporary(surfTarget);surfTarget=null;
        }
        void SkipSurf()
        {
            lobbyTime=SurfDuration;ReleaseSurf();
            fx.StopFestival();MenuPose(Frame);
        }
        void WelcomeOverlay()
        {
            // The wipe covers both the real lobby camera and IMGUI. Repaint
            // alone keeps the controls underneath it from receiving a click.
            if(Event.current.type!=EventType.Repaint)return;
            if(lobbyTime>.29f)
            {
                var old=GUI.matrix;
                GUI.matrix*=Matrix4x4.Translate(new Vector3(-73*(1-Sweep(.31f,.66f,lobbyTime)),0,0));
                Lobby();
                GUI.matrix=old;
            }
            if(surfTarget&&(surfTarget.width!=Screen.width||surfTarget.height!=Screen.height))ReleaseSurf();
            if(!surfTarget)surfTarget=RenderTexture.GetTemporary(Screen.width,Screen.height,0,RenderTextureFormat.ARGB32);
            surfPaint.SetFloat("_Aspect",(float)Screen.width/Screen.height);
            surfPaint.SetFloat("_Age",lobbyTime);
            RenderTexture was=RenderTexture.active;
            Graphics.Blit(Texture2D.whiteTexture,surfTarget,surfPaint);
            RenderTexture.active=was;
            GUI.DrawTexture(new Rect(0,0,W,H),surfTarget);
        }
        void PreviewCaption()
        {
            float mid=.5f*W;
            Tile(mid-208,H-49,416,36,Op(ink,.96f),14);
            Text(mid-208,H-50,416,36,T("PREVIEW     "+(previewPart+1)+" / 3      P   NEXT      ESC   EXIT",
                "效果预览    "+(previewPart+1)+" / 3      P   下一幕      Esc   退出"),16,snow);
        }
        void StreetOverlay()
        {
            if(previewSequence)PreviewCaption();
            if(!streetActive||streetTime>1.55f||InScope)return;
            float t=streetTime;
            float show=OutCubic(t/.27f),exit=Sweep(1.02f,1.48f,t);
            float w=show*(1-exit);
            float mid=.5f*W-95*(1-show)+130*exit;
            float y=H*.152f;
            var tint=GUI.color;
            GUI.color=Op(Color.white,w*(1-zoom));
            var matrix=GUI.matrix;
            Around(mid,y+55,-4);
            float z=.63f+show*.37f+.052f*Mathf.Sin(Sweep(.14f,.39f,t)*Mathf.PI);
            GUIUtility.ScaleAroundPivot(new Vector2(z,z),new Vector2(mid,y+57));
            Slab(mid-142,y+24,284,54,Op(ink,.94f));
            Slab(mid-159,y+31,17,40,aqua);
            Slab(mid+142,y+31,17,40,gold);
            for(int j=0;j<3;j++)
            {
                float a=8+j*13+exit*52;
                Slab(mid-169-a,y+34+j*4,7,35-j*8,j==0?gold:aqua);
                Slab(mid+162+a,y+34+j*4,7,35-j*8,j==0?aqua:gold);
            }
            SplashWord(mid,y-24,"GO!",104,gold,Art.Tint("E84917"));
            Slab(mid-104,y+86,208,25,ink);
            Text(mid-104,y+85,208,25,(shoal18?"SEMPORNA   /   ":island16?"LANGKAWI   /   ":melaka13?"MELAKA   /   ":"KOPI 88     /     ")+castNames[castIndex],17,aqua,true);
            GUI.matrix=matrix;GUI.color=tint;
        }
        void ResultOverlay()
        {
            if(!onStage)
            {
                DrawTags();
                return;
            }
            float t=showTime;
            if(t<.085f)return;
            float x=Mathf.Max(54,W*.255f-233),y=H*.5f-286;
            var accent=won?aqua:Art.Tint("FF7967");
            var edge=won?Art.Tint("EA7013"):Art.Tint("A33160");
            var save=GUI.color;
            float reveal=OutCubic((t-.09f)/.27f);
            float dx=x-160*(1-reveal);
            GUI.color=Op(Color.white,reveal);
            Slab(dx,y+10,137,40,won?gold:coral);
            Text(dx,y+8,137,40,"#"+finishRank+"    /    16",25,ink,true);
            Slab(dx+144,y+10,8,40,accent);
            Slab(dx+159,y+10,4,40,accent);
            Text(dx+183,y+7,312,46,(shoal18?"SEMPORNA   /   ":island16?"LANGKAWI   /   ":melaka13?"MELAKA   /   ":"KOPI 88    /    ")+castNames[castIndex],21,snow,true,TextAnchor.MiddleLeft);
            float impact=Mathf.Sin(Sweep(.15f,.47f,t)*Mathf.PI);
            int px=Mathf.RoundToInt((won?119:139)*(1+.055f*impact));
            var state=GUI.matrix;
            Around(dx+224,y+151,-4);
            SplashWord(dx+225,y+(won?59:47),won?"VICTORY":"DEFEAT",px,won?gold:snow,edge);
            GUI.matrix=state;
            string cause=won?(previewSequence||left<=1?T("Last one standing","最后的幸存者"):T("Lowest heat at the buzzer","时间到，体温最低")):
                previewSequence?T("Overheated","体温过高"):hero.alive?T("Another runner stayed cooler","时间到，对手体温更低"):lastCause;
            string result=won?T("CHAMPION","胜利"):T("ROUND LOST","失败");
            Text(dx,y+229,510,45,result+"    /    "+cause,22,accent,false,TextAnchor.MiddleLeft);
            float rise=OutCubic((t-.32f)/.38f);
            GUI.color=Op(Color.white,rise);
            float top=y+312+(1-rise)*22;
            Tile(x,top,458,2,Op(pale,.33f));
            Tile(x,top,93,3,accent);
            int kills=previewSequence?(won?7:3):hero.eliminations;
            int chain=previewSequence?(won?3:2):biggest;
            float elapsed=previewSequence?(won?103.5f:74.2f):clock;
            float finalTemp=previewSequence?(won?62.3f:100):hero.heat;
            string[] values={kills.ToString(),chain.ToString(),elapsed.ToString("0.0")+"s",finalTemp.ToString("0.0")+"°C"};
            string[] labels={T("KOs","淘汰"),T("STREAK","连淘"),T("SURVIVED","生存时间"),T("HEAT","最终体温")};
            float[] at={x,x+86,x+187,x+331};
            for(int j=0;j<4;j++)
            {
                float lift=16*(1-OutCubic((t-.29f-.062f*j)/.32f));
                Text(at[j],top+19+lift,140,32,labels[j],17,pale,false,TextAnchor.MiddleLeft);
                Text(at[j],top+44+lift,140,60,values[j],37,j==3?accent:snow,true,TextAnchor.MiddleLeft);
            }
            Tile(x,top+115,458,1.4f,Op(pale,.33f));
            GUI.color=save;
            if(previewSequence)PreviewCaption();
            if(t<.56f)return;
            float btn=y+486;
            bool again=Button(x,btn,257,60,previewSequence?T("PLAY    ENTER","开始对战    Enter"):T("PLAY AGAIN    ENTER","再来一局    Enter"),true);
            bool lobby=Button(x+274,btn,184,60,T("LOBBY    ESC","返回大厅    Esc"));
            if(again)LaunchRound();
            else if(lobby)Title();
        }
    }
}
