using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        const float DockX16=42.65f, Wait16=6.5f, Leg16=17.5f;
        const string CableDark16="123445", CableIvory16="FFF0CA", CableGold16="FFC53D", CableRed16="E33C29";
        readonly Transform[] cabins16=new Transform[2];
        readonly Transform[,] gates16=new Transform[2,2], barriers16=new Transform[2,2];
        readonly TextMesh[,] timetable16=new TextMesh[2,2];
        int boardFrame16=-1;
        Material signInk16;
        Font signFont16;
        static float Track16(int i)=>i==0?-26.1f:-31.9f;
        static float CableDeck16(float x){
            float edge=Clamp01(Abs(x)/39);
            return 14.10f-1.83f*(1-edge*edge);
        }
        static Vector3 CablePoint16(int i,float t){
            float q=Repeat(t+i*Leg16,Leg16*2);
            float a=Clamp01((q%Leg16-Wait16)/(Leg16-Wait16));
            float x=(q<Leg16?-1:1)*DockX16*(1-2*SmoothStep(0,1,a));
            return RV(x,CableDeck16(x),Track16(i));
        }
        Vector3 Car16(int i)=>cabins16[i].position;

        // A partial stroke before departure is the visual cue to clear the sill.
        // The platform guard and the moving car door never share a collider.
        static void Raise16(Transform gate,float fraction){
            var p=gate.localPosition;
            p.y=.47f-(1-fraction)*1.045f;
            if(gate.localPosition.y==p.y)return;
            gate.localPosition=p;
            gate.GetComponent<BoxCollider>().enabled=fraction>.23f;
        }
        void MoveCable16(float t,bool transport){
            int leg=FloorToInt(t/Leg16);
            float phaseTime=t-leg*Leg16;
            float close=SmoothStep(0,1,InverseLerp(Wait16-.60f,Wait16-.12f,phaseTime));
            if(leg>0)close=Max(close,1-SmoothStep(0,1,phaseTime/.42f));
            int seconds=CeilToInt((phaseTime<Wait16-.6f?Wait16-.6f:Leg16)-phaseTime);
            int display=leg*100+seconds+(phaseTime<Wait16-.6f?0:20);
            for(int i=0;i<2;i++){
                Vector3 old=Car16(i),next=CablePoint16(i,t);
                int side=(leg+i)%2;
                for(int k=0;k<2;k++){
                    float f=k==side?close:1;
                    Raise16(gates16[i,k],f);
                    Raise16(barriers16[i,k],f);
                    if(boardFrame16!=display&&timetable16[i,k]){
                        bool boarding=k==side&&phaseTime<Wait16-.60f;
                        int left=boarding?seconds:CeilToInt(Leg16-phaseTime+(side==k?Leg16:0));
                        var sign=timetable16[i,k];
                        sign.text=(boarding?"BOARD ":"WAIT   ")+left.ToString("00")+"S";
                        sign.color=Art.Tint(boarding?"74FFD1":"FFCF65");
                    }
                }
                cabins16[i].position=next;
                if(!transport)continue;
                foreach(var a in team){
                    if(!a.alive||!a.body.enabled)continue;
                    Vector3 local=a.Pos-old;
                    if(Abs(local.z)>1.94f||local.y<-.35f||local.y>1.08f)continue;
                    // Riders keep their local offset through acceleration and jumps.
                    // No parenting of the camera or movement velocity: locomotion
                    // still receives the player's own displacement only.
                    if(Abs(local.x)<2.20f){
                        if(close>.12f||Abs(next.x)<DockX16-.001f)
                            local.x=Clamp(local.x,-1.78f,1.78f);
                        // If a jumper cleared a station barrier and landed in
                        // the recessed bay, lift them onto the incoming floor.
                        if(local.y<-.06f)local.y=.025f;
                        local.z=Clamp(local.z,-1.52f,1.52f);
                        var target=next+local;
                        if((target-a.Pos).sqrMagnitude>.00000001f)a.body.transform.position=target;
                    }else if(close>.12f&&Abs(next.x)>42.57f&&Abs(a.Pos.x)>44.8f&&Abs(a.Pos.x)<45.58f){
                        // An actor standing astride the sill stays on the platform.
                        a.body.transform.position=RV(Sign(a.Pos.x)*45.58f,Max(14.04f,a.Pos.y),a.Pos.z);
                    }
                }
            }
            Shader.SetGlobalVector("_Cabins235",new Vector4(Car16(0).x,Car16(0).y,Car16(1).x,Car16(1).y));
            boardFrame16=display;
            Physics.SyncTransforms();
        }
        void TickCable16(float dt){
            MoveCable16(clock,true);
            int leg=FloorToInt(clock/Leg16);
            if(leg>lastBell16&&phase==Phase.Fight&&!checking)
                foreach(var chime in chimes16)chime.Play();
            lastBell16=leg;
        }
        void ResetCable16(){
            if(!cabins16[0])return;
            StopIsland16();
            lastBell16=0;MoveCable16(0,false);
        }
        TextMesh MarkCable16(Transform parent,string text,Vector3 p,float rotate,float width,float height,string color){
            if(!signInk16)return null;
            var tr=Art.Group(parent,text,p);
            var label=tr.gameObject.AddComponent<TextMesh>();
            label.font=signFont16;label.characterSize=.1f;label.fontSize=88;
            label.anchor=TextAnchor.MiddleCenter;label.alignment=TextAlignment.Center;
            label.color=Art.Tint(color);label.text=text;
            var mr=tr.GetComponent<MeshRenderer>();
            mr.sharedMaterial=signInk16;
            mr.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            var sz=mr.localBounds.size;
            tr.localScale=RV(width/Max(.02f,sz.x),height/Max(.02f,sz.y),1);
            tr.localEulerAngles=RV(0,rotate,0);
            return label;
        }
        void BuildCable16(){
            signFont16=Resources.Load<Font>("Score");
            var inkShader=Resources.Load<Shader>("StreetText");
            if(signFont16&&inkShader){
                signFont16.RequestCharactersInTexture("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789 -.",88,FontStyle.Normal);
                signInk16=new Material(inkShader){mainTexture=signFont16.material.mainTexture};
            }
            var root=Art.Group(decor,"Skyline • Machinchang crossing");
            var fixed16=Art.Group(root,"Catenary and stations");
            for(int i=0;i<2;i++){
                for(int j=0;j<36;j++){
                    float x=-DockX16+2*DockX16*j/36,x1=x+2*DockX16/36;
                    Vector3 p=RV(x,CableDeck16(x)+4.46f,Track16(i)),q=RV(x1,CableDeck16(x1)+4.46f,Track16(i));
                    float angle=Atan2(q.y-p.y,q.x-p.x)*Rad2Deg;
                    Art.Box(fixed16,"Haul rope",(p+q)*.5f,RV((q-p).magnitude+.015f,.08f,.08f),CableDark16,false,RV(0,0,angle));
                    if(j%8==5)Art.Ball(fixed16,"Line marker",p,Vector3.one*.26f,"FA6C33");
                }
                cabins16[i]=CabinArt16(root,i);
            }
            for(int k=0;k<2;k++)Station16(fixed16,root,k);
            Art.Batch(fixed16);
            SkyBridge16.Finish17(fixed16,2);
            MakeIslandAudio16(root);
            ResetCable16();
        }
        static Transform Guard16(Transform root,Vector3 p,bool dock){
            var g=Art.Group(root,dock?"Platform gate":"Safety bar",p);
            float width=dock?4.34f:3.64f;
            g.gameObject.AddComponent<BoxCollider>().size=RV(.115f,.94f,width);
            if(dock){
                Art.Box(g,"Stop",Vector3.zero,RV(.11f,.94f,width),CableDark16);
                for(int j=-4;j<=4;j++)
                    Art.Box(g,"Hazard chevron",RV(0,0,j*.43f),RV(.13f,.73f,.22f),CableGold16,false,RV(25,0,0));
            } else {
                Art.Box(g,"Safety belt",Vector3.zero,RV(.08f,.82f,width),"193E4F");
                Art.Box(g,"Cab stripe",RV(0,.05f,0),RV(.108f,.13f,width),CableIvory16);
            }
            Art.Box(g,"Gate rail",RV(0,.43f,0),RV(.138f,.105f,width),CableGold16);
            Art.Batch(g);return g;
        }
        Transform CabinArt16(Transform root,int i){
            var car=Art.Group(root,i==0?"Kite • 01":"Sunbird • 02");
            string paint=i==0?CableRed16:"FFAE20",trim=i==0?"B7162A":"D76216";
            const string ink=CableDark16,snow=CableIvory16;
            Art.Box(car,"Keel",RV(0,-.245f,0),RV(3.96f,.24f,3.63f),ink);
            Art.Box(car,"Rubber deck",RV(0,-.085f,0),RV(4.4f,.17f,3.87f),"295968",true);
            for(int j=-6;j<=6;j++)
                Art.Box(car,"Groove",RV(0,.004f,.27f*j),RV(4.29f,.008f,.012f),ink);
            Art.Box(car,"Head lining",RV(0,2.54f,0),RV(4.39f,.16f,3.93f),ink,true);
            Art.Box(car,"Enamel roof",RV(0,2.68f,0),RV(4.43f,.13f,3.98f),paint);
            Art.Box(car,"Roof crown",RV(0,2.80f,0),RV(4.11f,.17f,3.62f),trim);
            for(int k=0;k<2;k++){
                int s=2*k-1;
                gates16[i,k]=Guard16(car,RV(2.15f*s,.47f,0),false);
                Art.Box(car,"Sill",RV(s*2.086f,.014f,0),RV(.15f,.02f,3.65f),CableGold16);
                var panel=Art.Group(car,"Open panoramic window",RV(0,0,s*1.875f));
                panel.localEulerAngles=RV(0,s<0?0:180,0);
                Art.Box(panel,"Kick panel",RV(0,.40f,0),RV(4.12f,1.04f,.144f),paint,true);
                Art.Box(panel,"Lower rim",RV(0,.035f,-.08f),RV(4.18f,.19f,.09f),trim);
                Art.Box(panel,"Waistband",RV(0,.715f,0),RV(4.18f,.082f,.169f),snow);
                Art.Box(panel,"Ledge",RV(0,.95f,0),RV(4.27f,.11f,.215f),ink);
                Art.Box(panel,"Rail",RV(0,.928f,.164f),RV(4.11f,.047f,.057f),CableGold16);
                Art.Box(panel,"Visor",RV(0,2.39f,0),RV(4.4f,.16f,.16f),ink);
                Art.Box(panel,"Map light",RV(0,2.445f,.49f),RV(1.67f,.04f,.18f),snow);
                MarkCable16(panel,"LANGKAWI",RV(0,.42f,-.076f),0,1.97f,.45f,i==0?snow:ink);
                for(int h=-1;h<=1;h+=2){
                    float x=h*1.99f;
                    Art.Box(panel,"Rail shoe",RV(x*.83f,.913f,.127f),RV(.078f,.079f,.135f),"A5B7B2");
                    if(h==1)Art.Box(panel,"Drip edge",RV(0,2.314f,-.082f),RV(4.26f,.026f,.083f),"94ACB0");
                    for(int vent=0;vent<4;vent++)
                        Art.Box(panel,"Intake",RV(x*.575f,.325f+.058f*vent,-.077f),RV(.217f,.026f,.018f),trim);
                    Art.Box(panel,"Window frame",RV(x,1.24f,0),RV(.18f,2.51f,.19f),ink,true);
                    Art.Box(panel,"Shoulder trim",RV(x,1.65f,-.102f),RV(.086f,1.53f,.029f),paint);
                    Art.Box(panel,"Sash",RV(x*.92f,1.36f,0),RV(.106f,.95f,.16f),ink,false,RV(0,0,h*-12));
                    Art.Box(panel,"Stripe",RV(x*.73f,.435f,-.08f),RV(.126f,.36f,.027f),snow,false,RV(0,0,h*24));
                    Art.Ball(panel,"Reflector",RV(x*.89f,.43f,-.083f),RV(.145f,.145f,.055f),snow);
                }
                Art.Box(car,"Hanger",RV(.52f*s,3.47f,0),RV(.178f,1.661f,.16f),ink,false,RV(0,0,s*22));
                Art.Box(car,"Suspension shoe",RV(.81f*s,2.92f,0),RV(.72f,.16f,.94f),"417582");
                Art.Cylinder(car,"Sheave",RV(s*.57f,4.49f,0),RV(.41f,.34f,.41f),ink,false,RV(90,0,0));
                Art.Cylinder(car,"Hub",RV(s*.57f,4.49f,0),RV(.195f,.358f,.195f),CableGold16,false,RV(90,0,0));
            }
            Art.Box(car,"Grip",RV(0,4.245f,0),RV(1.73f,.22f,.265f),ink);
            Art.Batch(car);
            SkyBridge16.Finish17(car,3);
            return car;
        }
        void Station16(Transform fixedRoot,Transform root,int k){
            int s=k*2-1;
            var st=Art.Group(fixedRoot,k==0?"West terminal":"Lookout terminal",RV(0,14,-29));
            const string ink=CableDark16, gold=CableGold16, cream=CableIvory16, blue="148D87";
            void B(string name,float x,float y,float z,float w,float h,float d,string color,bool solid=false)
                =>Art.Box(st,name,RV(s*x,y,z),RV(w,h,d),color,solid);
            B("Approach",47.39f,-.076f,0,5.11f,.24f,13.32f,"CC8963",true);
            B("Buffer",42.29f,-1.35f,0,5.14f,2.63f,12.82f,"366070",true);
            // The hillside meets the front of the buffer at local y=-2.14.
            // Expose the foundation on the downhill face, clear of both tracks.
            // Only the original buffer participates in collision.
            B("Retaining sill",39.73f,-2.276f,0,.38f,.66f,12.91f,"5C6970");
            B("Apron girder",39.672f,-.954f,0,.25f,.26f,12.96f,ink);
            for(int bent=-1;bent<=1;bent++){
                float pier=bent*5.61f;
                B("Concrete footing",39.72f,-2.31f,pier,.76f,1.27f,1.28f,"879494");
                B("Bearing pad",39.68f,-1.675f,pier,.68f,.14f,1.04f,ink);
                B("Pier",39.65f,-1.094f,pier,.51f,1.06f,.68f,"90A3A1");
                B("Crown",39.66f,-.601f,pier,.57f,.21f,.92f,gold);
                // Flared knee braces carry the deck beam onto each pier.
                for(int h=-1;h<=1;h+=2){
                    if(Abs(bent+h)>1)continue;
                    Art.Box(st,"Knee brace",RV(s*39.56f,-1.31f,pier+h*.79f),
                        RV(.218f,.204f,1.58f),"92AFAE",false,RV(-h*29,0,0));
                }
            }
            // The abutment returns follow the 1:2 bank into the terrace.
            for(int h=-1;h<=1;h+=2){
                Art.Box(st,"Wing footing",RV(s*41.68f,-1.14f,h*6.415f),
                    RV(4.49f,.58f,.28f),"788582",false,RV(0,0,s*26.565f));
                B("Corner return",39.937f,-1.204f,h*6.42f,.46f,1.978f,.265f,ink);
            }
            B("Dock beam",39.69f,-1.06f,0,.16f,.47f,12.94f,ink);
            B("Dock stripe",39.69f,-.28f,0,.16f,.18f,12.94f,cream);
            for(int k2=-5;k2<=5;k2++)B("Buffer rib",39.7f,-.63f,k2*1.12f,.22f,.67f,.22f,blue);
            B("Warning",45.35f,.054f,0,.24f,.018f,12.70f,gold);
            B("Canopy",46.63f,5.83f,0,6.44f,.22f,13.81f,ink);
            B("Roof",46.63f,5.995f,0,6.54f,.17f,13.91f,blue);
            for(int j=-6;j<=6;j++)B("Rib",46.63f,6.12f,j,6.48f,.102f,.086f,"54BDA6");
            for(int h=-1;h<=1;h+=2){
                B("Roof edge",46.62f,5.57f,h*6.73f,6.41f,.35f,.26f,gold);
                B("Name board",46.62f,4.84f,h*6.73f,6.41f,1.12f,.20f,ink);
                MarkCable16(st,"LANGKAWI",RV(46.62f*s,4.84f,h*6.85f),h<0?0:180,4.74f,.89f,cream);
            }
            foreach(float z in new[]{-5.64f,0f,5.64f}){
                B("Anchor plate",45.54f,.091f,z,.82f,.092f,.82f,ink);
                B("Base collar",45.54f,.842f,z,.67f,.066f,.67f,"8DA4A8");
                B("Bearing",45.54f,5.61f,z,.74f,.21f,.74f,blue);
                B("Support",45.54f,2.87f,z,.42f,5.79f,.42f,ink,true);
                B("Plinth",45.54f,.46f,z,.63f,.86f,.63f,blue);
                B("Beacon",45.54f,1.02f,z,.49f,.17f,.49f,gold);
                B("Side barrier",42.63f,.52f,z,5.38f,1.19f,.28f,blue,true);
                B("Top cap",42.63f,1.17f,z,5.38f,.118f,.315f,cream);
            }
            for(int i=0;i<2;i++){
                float z=Track16(i)+29;
                barriers16[i,k]=Guard16(root,RV(45.085f*s,14,Track16(i)),true);
                // Gate origins are on the landing plane, not at world y=0.
                barriers16[i,k].SetParent(st,true);
                B("Drive",45.97f,4.51f,z,3.22f,.88f,1.26f,blue);
                B("Inlet",44.36f,4.58f,z,.13f,.55f,.89f,ink);
                B("Boarding sign",45.7f,3.22f,z,.28f,1.11f,5.45f,ink);
                B("Trim",45.7f,2.643f,z,.31f,.09f,5.46f,i==0?CableRed16:gold);
                MarkCable16(st,(s<0?"EAST":"WEST")+"  0"+(i+1),RV(s*45.85f,3.22f,z-s*1.36f),-s*90,2.02f,.61f,cream);
                timetable16[i,k]=MarkCable16(st,"BOARD 06S",RV(s*45.85f,3.22f,z+s*1.10f),-s*90,2.41f,.60f,cream);
                for(int j=0;j<3;j++)for(int h=-1;h<=1;h+=2)
                    Art.Box(st,"Entry",RV((46.40f+j*1.13f)*s,.060f,z+.39f*h),RV(.19f,.019f,1.023f),cream,false,RV(0,s*h*32,0));
                for(int h=-1;h<=1;h+=2)
                    B("Queue",47.84f,.060f,z+h*1.38f,3.86f,.017f,.104f,i==0?CableRed16:gold);
            }
        }
    }
}
