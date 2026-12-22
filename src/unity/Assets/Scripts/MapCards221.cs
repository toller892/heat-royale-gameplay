using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // One set of offline in-game photographs is shared by both sizes.
        // No camera, random draw or level switch is needed to browse the maps.
        readonly Texture2D[] destination221=new Texture2D[4];
        const int Shuffle221=4;
        int hoverMap221=-1, largeMap221=-1;
        float hoverSince221, holdUntil221, shownAt221;
        void InitDestinations221()
        {
            for(int i=0;i<destination221.Length;i++)
                destination221[i]=Resources.Load<Texture2D>("Destination221_"+i);
        }
        void ResetDestination221()
        {
            hoverMap221=largeMap221=-1;
            hoverSince221=holdUntil221=shownAt221=-1;
        }
        string DestinationName221(int i,bool full=false) =>
            i==0?T(full?"TWIN TOWERS":"TOWERS","双子塔"):i==1?T("MELAKA","马六甲"):
            i==2?T("LANGKAWI","兰卡威"):i==3?T("SEMPORNA","仙本那"):T("RANDOM","随机");
        string Landmark221(int i) =>
            i==0?T("KUALA LUMPUR","吉隆坡"):i==1?T("DUTCH SQUARE","红屋广场"):
            i==2?T("SKY BRIDGE","天空之桥"):i==3?T("TIDAL KEYS","潮汐水城"):T("4 MAPS","四张地图");
        void ShowDestination221(int index)
        {
            if(largeMap221==index)return;
            largeMap221=index;
            shownAt221=lobbyTime;
        }
        void SelectDestination221(int i)
        {
            mapChoice13=i;
            ShowDestination221(i);
            holdUntil221=lobbyTime+1.26f;
            fx.Sound(0,hero.Eye,false);
        }
        void TrackDestination221(int underPointer)
        {
            if(underPointer!=hoverMap221){
                hoverMap221=underPointer;
                hoverSince221=lobbyTime;
                if(underPointer>=0)holdUntil221=-1;
            }
            if(underPointer<0){
                if(lobbyTime>=holdUntil221)ShowDestination221(-1);
            }else if(lobbyTime-hoverSince221>.12f&&lobbyTime>=holdUntil221)
                ShowDestination221(underPointer);
        }
        void Postcard221(int i,Rect box,float radius)
        {
            if(destination221[i])
                GUI.DrawTexture(box,destination221[i],ScaleMode.ScaleAndCrop,true,0,Color.white,0,radius);
            else Mark22(2,box.center.x,box.center.y,box.height*.64f,snow);
        }
        void Chosen221(float cx,float cy)
        {
            Tile(cx-10,cy-10,20,20,claret22,10);
            Tile(cx-8.4f,cy-8.4f,16.8f,16.8f,gold,8.4f);
            var save=GUI.matrix;
            Around(cx,cy,-45);
            Tile(cx-4.7f,cy-3.2f,2.5f,6.4f,claret22,1);
            Tile(cx-4.7f,cy+.8f,10.3f,2.5f,claret22,1);
            GUI.matrix=save;
        }
        bool DrawDestination221(float x,float y)
        {
            int n=largeMap221;
            if(n<0)return false;
            float v=y+1+7*(1-Sweep(0,.15f,lobbyTime-shownAt221));
            Melt22(x,v,445,157,13,11,false,true);
            if(n==Shuffle221){
                for(int j=0;j<4;j++)
                    Postcard221(j,new Rect(x+161+140*(j%2),v+5+74*(j/2),138,72),7);
                Mark22(7,x+79,v+43,50,gold);
            }else{
                Postcard221(n,new Rect(x+161,v+5,279,147),9);
                var save=GUI.matrix;
                GUI.matrix*=Matrix4x4.TRS(new Vector3(x+50,v+11,0),Quaternion.identity,new Vector3(.74f,.74f,1));
                if(n==0)TowersSeal(0,0,1);else if(n==1)ClockSeal13(0,0,1);
                else if(n==2)IslandSeal16(0,0,1);else Seal18(0,0,1);
                GUI.matrix=save;
            }
            EmberText22(x+3,v+71,153,33,DestinationName221(n,true),Zh?24:23,snow);
            Text(x+3,v+104,153,23,Landmark221(n),16,toffee22,true);
            Tile(x+60,v+130,40,18,Op(gold,.17f),5);
            Text(x+60,v+129,40,18,"TAB",13,gold,true);
            return true;
        }

        static Rect DestinationRect221(float x,float y,int n)
            =>new Rect(x+n*100,y+177,n==Shuffle221?45:94,81);
        void MapPicker13(float x,float y)
        {
            bool paint=Event.current.type==EventType.Repaint;
            int hot=-1;
            if(paint){
                if(!checking&&!InSurf){
                    for(int j=0;j<=Shuffle221;j++)
                        if(DestinationRect221(x,y,j).Contains(Event.current.mousePosition))hot=j;
                    TrackDestination221(hot);
                }
                else if(checking)hot=hoverMap221;
                EmberTitle22(x,y);
            }
            for(int j=0;j<=Shuffle221;j++){
                var box=DestinationRect221(x,y,j);
                if(paint){
                    bool on=mapChoice13==j,over=hot==j;
                    float u=box.x,v=box.y-(on?3:over?2:0);
                    Melt22(u,v,box.width,box.height,10,on?13:9,on,on,over);
                    if(j==Shuffle221)Mark22(7,box.center.x,v+40,32,on?claret22:snow);
                    else{
                        Postcard221(j,new Rect(u+3,v+3,88,53),7);
                        EmberText22(u,v+55,94,24,DestinationName221(j),Zh?16:15,on?claret22:snow);
                    }
                    if(on)Chosen221(u+box.width-10,v+10);
                }
                // Hit boxes stay put during hover lifts and melting animation.
                if(GUI.Button(box,GUIContent.none,GUIStyle.none))SelectDestination221(j);
            }
        }
    }
}
