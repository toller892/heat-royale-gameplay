using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // A dive base converted from a four-legged offshore rig. The upper deck is
    // exactly +5 m above all four landings. Keep the centre clear for drops.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class Rig18
    {
        const string Sea="008F9F", Navy="143446", Beam="29485C", Steel="73909B", White="FFF1CA",
            Orange="EF5626", Gold="FFB51E", Deck="527986", Mint="46ECCE", Grey="BFCFD2", Glass="116883";
        static readonly int[] Sides={-1,1};
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static Transform lift,lowArm,highArm;
        internal static bool OnLift(Transform t)=>lift&&(t.IsChildOf(lift)||t==lowerGate.transform||
            t==upperGate.transform||t.IsChildOf(lowArm)||t.IsChildOf(highArm));
        static BoxCollider lowerGate,upperGate;
        static TextMesh clock;
        const float LiftX=3.8f,LiftZ=-9f;
        static readonly Vector3 LiftFoot=V(LiftX,0,LiftZ);

        internal static void Build(Transform parent)
        {
            var rig=new Builder(Art.Group(parent,"Semporna • Tidewatch 18"));
            rig.Fixed();rig.Shuttle();
            Tick(0,null);
        }

        static void Lock(Transform arm,BoxCollider collider,float close)
        {
            // Pivot a lightweight boom clear of the door when docked.
            arm.localRotation=Quaternion.Euler(0,0,87*(1-close));
            collider.enabled=close>.21f;
        }
        internal static void Tick(float seconds,Actor hero)
        {
            if(!lift||!lift.gameObject.activeInHierarchy)return;
            float t=Repeat(seconds,14);
            float low=SmoothStep(0,1,InverseLerp(3.41f,3.85f,t))*(1-SmoothStep(0,1,InverseLerp(13.98f,14,t)));
            float high=1-SmoothStep(0,1,InverseLerp(7,7.4f,t))+SmoothStep(0,1,InverseLerp(10.41f,10.85f,t));
            float h=5*(SmoothStep(0,1,InverseLerp(4,7,t))-SmoothStep(0,1,InverseLerp(11,14,t)));
            var next=LiftFoot+Vector3.up*h;
            Vector3 old=lift.position;
            if(hero!=null&&hero.alive&&hero.body.enabled)
            {
                var d=hero.Pos-old;
                // Riders inherit the lift's frame displacement, not its speed
                // after walking out. Keep a jumper's relative vertical motion.
                if(Abs(d.x)<1.88f && Abs(d.z)<2.02f && d.y>-.18f && d.y<1.37f){
                    if(low>.16f && high>.16f){
                        d.z=Clamp(d.z,-1.59f,1.59f);
                        d.x=Clamp(d.x,-1.51f,1.51f);
                    }
                    d.y=Max(d.y,.006f);
                    if((hero.Pos-next-d).sqrMagnitude>1e-8f)hero.body.transform.position=next+d;
                }
            }
            lift.position=next;
            Lock(lowArm,lowerGate,low);
            Lock(highArm,upperGate,high);
            if(clock){
                int wait=CeilToInt(t<4?4-t:14-t);
                string display=t<3.5f?"BOARD   "+wait+"S":t<7?"LIFT   UP":"WAIT   "+wait+"S";
                if(clock.text!=display){clock.text=display; clock.color=Art.Tint(t<3.5f?Mint:White);}
            }
            if((next-old).sqrMagnitude>0||low>0&&low<1||high>0&&high<1)Physics.SyncTransforms();
        }

        // Emit the structural steel in one vertex-painted batch, with separate
        // simple collision shapes so small brackets never catch a capsule.
        sealed class Builder
        {
            readonly Transform root;
            readonly List<Vector3> pos=new List<Vector3>(),normal=new List<Vector3>();
            readonly List<Color32> tint=new List<Color32>();
            readonly List<int> ix=new List<int>();
            readonly Dictionary<string,Color> palette=new Dictionary<string,Color>();
            readonly Font font;
            readonly Material ink;
            Transform batch;
            Quaternion turn=Quaternion.identity;
            static readonly Vector3 up=Vector3.up;
            internal Builder(Transform parent){
                batch=root=parent;
                font=Resources.Load<Font>("Score");
                var shader=Resources.Load<Shader>("StreetText");
                if(font&&shader){
                    font.RequestCharactersInTexture("ABCDEFGHIJKLMNOPQRSTUVWXYZ 0123456789-.",88,FontStyle.Normal);
                    ink=new Material(shader){mainTexture=font.material.mainTexture};
                }
            }
            void Finish(string name)
            {
                var m=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
                m.SetVertices(pos);m.SetNormals(normal);m.SetColors(tint);m.SetTriangles(ix,0);
                m.UploadMeshData(true);
                var obj=Art.Group(batch,name).gameObject;
                obj.AddComponent<MeshFilter>().sharedMesh=m;
                var r=obj.AddComponent<MeshRenderer>();r.sharedMaterial=Art.VertexPaint;
                var props=new MaterialPropertyBlock();
                props.SetFloat("_Span17",batch==root?1:3);
                r.SetPropertyBlock(props);
                pos.Clear();normal.Clear();tint.Clear();ix.Clear();
            }
            Color32 Paint(string s,bool plate=false)
            {
                if(!palette.TryGetValue(s,out var c))palette[s]=c=Art.Tint(s);
                c.a=plate?.62f:1;return c;
            }
            void Quad(Color32 c,Vector3 a,Vector3 b,Vector3 d,Vector3 e)
            {
                int i=pos.Count;var n=Vector3.Cross(b-a,d-a).normalized;
                pos.Add(a);pos.Add(b);pos.Add(d);pos.Add(e);
                for(int k=0;k<4;k++){normal.Add(n);tint.Add(c);}
                ix.Add(i);ix.Add(i+1);ix.Add(i+2);
                ix.Add(i);ix.Add(i+2);ix.Add(i+3);
            }
            void Faces(Color32 c,Vector3 p,Vector3 a,Vector3 b,Vector3 d)
            {
                Quad(c,p+d-a-b,p+d+a-b,p+d+a+b,p+d-a+b);
                Quad(c,p-d+a-b,p-d-a-b,p-d-a+b,p-d+a+b);
            }
            BoxCollider Solid(Vector3 p,Vector3 s,Quaternion q)
            {
                var tr=Art.Group(batch,"Rig steel",turn*p);
                tr.localRotation=turn*q;
                var col=tr.gameObject.AddComponent<BoxCollider>();col.size=s;return col;
            }
            void Plate(string s,Vector3 p,Vector3 size,Quaternion q,bool solid=false,bool grit=false)
            {
                if(solid)Solid(p,size,q);
                p=turn*p;q=turn*q;
                var x=q*Vector3.right*size.x*.5f;var y=q*up*size.y*.5f;var z=q*Vector3.forward*size.z*.5f;
                Color32 c=Paint(s,grit);
                Faces(c,p,x,y,z);Faces(c,p,z,x,y);Faces(c,p,y,z,x);
            }
            void Box(string s,float x,float y,float z,float w,float h,float d,bool solid=false,bool grit=false)
                =>Plate(s,V(x,y,z),V(w,h,d),Quaternion.identity,solid,grit);
            void Rod(string s,Vector3 a,Vector3 b,float width,float h=0,bool solid=false)
            {
                var dir=b-a;
                var q=Quaternion.LookRotation(dir,Abs(dir.normalized.y)>.99f?Vector3.forward:up);
                Plate(s,(a+b)*.5f,V(width,h>0?h:width,dir.magnitude),q,solid);
            }
            void Tube(string s,float x,float y,float z,float radius,float h,int parts=12)
            {
                var p=turn*V(x,y,z);var c=Paint(s);
                Vector3 A(int i){float a=i*PI*2/parts;return p+V(Sin(a)*radius,0,Cos(a)*radius);}
                var dy=up*h*.5f;
                for(int i=0;i<parts;i++){
                    var a=A(i);var b=A(i+1);
                    Quad(c,a-dy,b-dy,b+dy,a+dy);
                    if(i%2==0){
                        var d=A(i+2);
                        Quad(c,p+dy,a+dy,b+dy,d+dy);
                        Quad(c,p-dy,d-dy,b-dy,a-dy);
                    }
                }
            }
            TextMesh Label(string text,string color,float x,float y,float z,float w,float h,float yaw=0)
            {
                if(!ink)return null;
                var tr=Art.Group(batch,text,turn*V(x,y,z));
                var t=tr.gameObject.AddComponent<TextMesh>();
                t.font=font;t.characterSize=.1f;t.fontSize=88;
                t.anchor=TextAnchor.MiddleCenter;t.alignment=TextAlignment.Center;
                t.color=Art.Tint(color);t.text=text;
                var r=tr.GetComponent<MeshRenderer>();r.sharedMaterial=ink;
                r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                var sz=r.localBounds.size;
                tr.localScale=V(w/Max(.02f,sz.x),h/Max(.02f,sz.y),1);
                tr.localRotation=turn*Quaternion.Euler(0,yaw,0);
                return t;
            }
            void Rail(Vector3 a,Vector3 b,int sections,bool block=true)
            {
                for(int k=0;k<=sections;k++){
                    var t=Vector3.Lerp(a,b,k/(float)sections);
                    Box(Beam,t.x,t.y+.54f,t.z,.114f,1.08f,.114f);
                    Box(Gold,t.x,t.y+.12f,t.z,.147f,.21f,.147f);
                }
                Rod(Gold,a+up*1.07f,b+up*1.07f,.106f);
                Rod(Steel,a+up*.54f,b+up*.54f,.079f);
                Rod(Beam,a+up*.066f,b+up*.066f,.115f,.132f);
                if(block)Rod(Navy,a+up*.52f,b+up*.52f,.115f,.016f,false);
                if(block)Solid((a+b)*.5f+up*.53f,V(.11f,1.07f,(b-a).magnitude),Quaternion.LookRotation(b-a));
            }
            void Arrow(float x,float y,float z,float scale=1)
            {
                foreach(int i in Sides)Rod(White,V(x+i*.6f*scale,y,z-.28f*scale),V(x,y,z+.25f*scale),.18f*scale,.011f);
            }
            void Deckwork()
            {
                Box(Deck,0,-.29f,0,28,.58f,28,true,true);
                for(int k=0;k<4;k++){
                    turn=Quaternion.Euler(0,k*90,0);
                    Box(Navy,0,-.46f,-14,28,.36f,.18f);
                    Box(Orange,0,-.16f,-14,28,.26f,.134f);
                    for(int j=-3;j<=3;j++){
                        float x=j*4;
                        Rod(Beam,V(x,-.62f,-14),V(x,-1.47f,-10),.36f,.33f);
                        Box(Steel,x,-.29f,-14.101f,.36f,.58f,.06f);
                    }
                    for(int i=0;i<7;i++){
                        float along=2+2*i;
                        Box(Beam,0,.002f,-along,27.7f,.003f,.027f);
                    }
                    Tube(Beam,-11.8f,-2.26f,-11.8f,1.07f,3.5f);
                    Tube(Orange,-11.8f,-1.16f,-11.8f,1.104f,.8f);
                    Tube(Gold,-11.8f,-.79f,-11.8f,1.14f,.12f);
                    for(int j=0;j<6;j++){
                        var a=V(-11.8f+4*j,-.6f,-11.81f);var b=a+Vector3.right*4;
                        Rod(Beam,a,b-up*1.3f,.21f);Rod(Beam,a-up*1.3f,b,.21f);
                    }
                    foreach(int s in Sides){
                        Rail(V(s*3.2f,0,-13.89f),V(s*13.88f,0,-13.89f),6);
                        Box(Gold,s*2.06f,.008f,-8.35f,.091f,.01f,11.12f);
                        for(int j=0;j<5;j++)Box(White,s*1.88f,.009f,-12.68f+2.05f*j,.065f,.009f,.74f);
                        Box(Beam,s*3.32f,.71f,-13.65f,.44f,1.42f,.44f,true);
                        Box(Mint,s*3.32f,1.43f,-13.65f,.4f,.16f,.4f);
                        Box(Gold,s*3.32f,1.54f,-13.65f,.51f,.062f,.51f);
                    }
                    Arrow(0,.016f,-11.25f);Arrow(0,.016f,-10.43f);
                }
                turn=Quaternion.identity;
            }
            void Upper()
            {
                Box(Sea,0,4.76f,0,14,.48f,14,true,true);
                for(int k=0;k<4;k++){
                    turn=Quaternion.Euler(0,k*90,0);
                    Box(Navy,0,4.42f,-6.91f,14,.44f,.23f);
                    Box(Gold,0,4.88f,-7.01f,14,.164f,.097f);
                    for(int j=-4;j<=4;j++){
                        Box(Steel,1.5f*j,4.37f,-6.89f,.17f,.36f,.48f);
                        Box(Beam,1.5f*j,4.422f,-3.5f,.16f,.2f,6.7f);
                    }
                    Tube(Beam,-5.65f,2.28f,-5.65f,.51f,4.56f);
                    Tube(Sea,-5.65f,1.66f,-5.65f,.537f,2.2f);
                    Solid(V(-5.65f,2.2f,-5.65f),V(1.03f,4.4f,1.03f),Quaternion.identity);
                    foreach(float h in new[]{.33f,2.8f,3.93f})Tube(h<3?Gold:Steel,-5.65f,h,-5.65f,.595f,.21f);
                    Rod(Beam,V(-5.65f,2.65f,-5.65f),V(-3.53f,4.41f,-5.65f),.31f);
                    Rod(Beam,V(-5.65f,2.65f,-5.65f),V(-5.65f,4.41f,-3.53f),.31f);
                    Box(Navy,0,3.84f,-6.91f,6.5f,.96f,.23f);
                    Box(Orange,0,3.355f,-6.91f,6.5f,.095f,.236f);
                    Label("DIVE  RIG   18",White,0,3.86f,-7.043f,4.11f,.593f);
                    foreach(int s in Sides){
                        for(int j=0;j<2;j++)Plate(Gold,V(s*(2.38f+j*.29f),3.87f,-7.05f),V(.139f,.525f,.03f),Quaternion.Euler(0,0,-23));
                        Box(Steel,s*3.8f,4.106f,-6.59f,.84f,.156f,.38f);
                        Box(White,s*3.8f,4.013f,-6.59f,.72f,.062f,.31f);
                    }
                    for(int j=0;j<7;j++)Box(White,j*1.91f-5.73f,5.012f,-6.55f,1.16f,.016f,.1f);
                    Box(Navy,-6.5f,5.065f,-6.5f,.26f,.13f,.26f);
                    Box(Mint,-6.5f,5.194f,-6.5f,.17f,.123f,.17f);
                }
                turn=Quaternion.identity;
                // The H and segmented landing rings are geometry, so they remain
                // visible in the tactical map and under a low grazing sun.
                for(int j=0;j<64;j++){
                    Vector3 C(int k,float r)=>V(Sin(k*PI/32)*r,5.017f,Cos(k*PI/32)*r);
                    Rod(White,C(j,4.65f),C(j+1,4.65f),.206f,.018f);
                    if(j%4!=3)Rod(Gold,C(j,5.08f),C(j+1,5.08f),.112f,.015f);
                }
                Box(White,0,5.015f,0,3.62f,.015f,.82f);
                foreach(int j in Sides)Box(White,j*1.85f,5.016f,0,.76f,.019f,5.1f);
                foreach(int j in Sides){
                    // Low service barricades screen one approach apiece; walk
                    // straight from either stair landing through the clear lane.
                    Box(Navy,j*5.98f,5.527f,j*1.87f,1.06f,1.054f,2.47f,true);
                    Box(Gold,j*5.98f,6.063f,j*1.87f,1.12f,.103f,2.5f);
                    Box(Orange,j*5.98f,5.62f,j*1.87f,1.12f,.49f,2.04f);
                }
            }
            void Stairs()
            {
                foreach(float angle in new[]{0f,180f}){
                    turn=Quaternion.Euler(0,angle,0);
                    var slope=Quaternion.Euler(-Atan(.5f)*Rad2Deg,0,0);
                    Solid(V(-9,2.5f,0)-slope*up*.082f,V(4,.164f,Sqrt(125)),slope);
                    Box(Deck,-9,4.866f,6.08f,4,.268f,2.16f,true,true);
                    for(int i=0;i<25;i++){
                        float y=(i+.5f)*.2f,z=-5+(i+.5f)*.4f;
                        Box(Beam,-9,y-.098f,z,3.996f,.196f,.415f);
                        Box(i%5==4?Gold:Grey,-9,y-.009f,z-.17f,3.975f,.032f,.062f);
                    }
                    for(int j=0;j<2;j++)Arrow(-9,.019f,-6.35f-.77f*j,1.14f);
                    foreach(int side in Sides){
                        float x=-9+side*1.92f;
                        Rod(Sea,V(x,-.08f,-5),V(x,4.92f,5),.174f,.335f);
                        for(int i=0;i<=5;i++)Box(Beam,x,i+.55f,-5+2*i,.122f,1.1f,.122f);
                        Rod(Gold,V(x,1.1f,-5),V(x,6.1f,5),.123f);
                        Rod(Steel,V(x,.59f,-5),V(x,5.59f,5),.078f);
                        Solid(V(x,3,0),V(.12f,1.01f,Sqrt(125)),slope);
                    }
                    Rail(V(-10.92f,5,5),V(-10.92f,5,7.08f),1);
                    Rail(V(-10.92f,5,7.08f),V(-7,5,7.08f),2);
                    Box(Sea,-10.6f,2.47f,6.7f,.37f,4.94f,.37f,true);
                    Rod(Beam,V(-10.6f,3.12f,6.7f),V(-8.5f,4.79f,6.7f),.21f);
                }
                turn=Quaternion.identity;
            }
            void Hoist()
            {
                // A working derrick profile, with the suspended hook outside
                // the drop cylinder. A counterweight balances the long jib.
                const float x=-8.8f,z=10.7f;
                Box(Beam,x,1.55f,z,4.85f,3.1f,4.4f,true);
                Box(Orange,x,1.6f,z,4.89f,2.39f,4.43f);
                for(int j=0;j<9;j++)Box(Navy,x,1+j*.134f,z-2.239f,3.44f,.064f,.088f);
                Box(Gold,x,3.087f,z,5,.24f,4.65f);
                for(int i=0;i<5;i++){
                    float h=3.26f+i*2.13f;
                    foreach(int side in Sides){
                        float u=x+side*1.21f,w=z+side*1.21f;
                        foreach(int sign in Sides)Box(Gold,u,h+1.06f,z+sign*1.21f,.231f,2.19f,.231f);
                        Rod(i%2==0?Gold:Orange,V(u,h,z-1.21f),V(u,h+2.13f,z+1.21f),.149f);
                        Rod(i%2==0?Orange:Gold,V(x-1.21f,h,w),V(x+1.21f,h+2.13f,w),.164f);
                    }
                    Box(Gold,x,h,z,2.74f,.137f,2.74f);
                }
                Tube(Beam,x,14,z,1.74f,.48f,16);
                Box(Gold,x,14.42f,z,4,.53f,3.39f);
                Box(Orange,x-3.63f,14.93f,z,2.19f,2.07f,2.71f);
                Box(Gold,x+1.83f,15.51f,z-1.27f,2.21f,2.06f,1.95f);
                Box(Glass,x+1.83f,15.78f,z-1.27f,2.26f,1.25f,2.04f);
                Box(Orange,x+1.83f,16.57f,z-1.27f,2.43f,.21f,2.22f);
                Label("18",White,x-3.63f,14.95f,z-1.374f,1.18f,1.225f);
                foreach(int s in Sides){
                    float d=z+s*.73f;
                    Rod(Gold,V(x,14.57f,d),V(x,19.06f,d),.21f);
                    Rod(Beam,V(x,19,d),V(x-4,15.8f,d),.091f);
                    Rod(Beam,V(x,19,d),V(x+13,15.46f,d),.087f);
                    Rod(Gold,V(x-4,14.63f,d),V(x+15,14.63f,d),.18f);
                    Rod(Gold,V(x-4,15.48f,d),V(x+15,15.48f,d),.17f);
                    for(int i=-4;i<15;i++){
                        Rod(Gold,V(x+i,14.63f,d),V(x+i+1,15.48f,d),.12f);
                        Rod(Gold,V(x+i,14.63f,d),V(x+i,15.48f,d),.101f);
                    }
                    Rod(Navy,V(4.78f+s*.28f,14.62f,z),V(4.78f+s*.14f,8.03f,z),.075f);
                }
                Box(Orange,x,19.1f,z,.51f,.33f,1.87f);
                Tube(White,x,19.41f,z,.17f,.32f);
                Box(Orange,4.78f,14.51f,z,1.27f,.53f,1.87f);
                Box(Gold,4.78f,7.86f,z,.96f,.85f,.62f);
                Rod(Beam,V(4.78f,7.62f,z),V(4.61f,6.91f,z),.147f);
                Rod(Beam,V(4.61f,6.91f,z),V(5.1f,6.8f,z),.147f);
                Rod(Beam,V(5.1f,6.8f,z),V(5.26f,7.15f,z),.147f);
            }
            void Diveshop()
            {
                // Open front with offset side exits and a service counter.
                Box(Sea,8.39f,1.55f,12.94f,7.9f,3.1f,.18f,true);
                foreach(int sign in Sides){
                    float x=8.39f+sign*3.8f;
                    Box(Sea,x,1.55f,11.97f,.22f,3.1f,2,true);
                    Box(White,x,1.55f,8.35f,.21f,3.1f,.27f,true);
                    Box(Sea,x-sign*.88f,.633f,8.35f,1.76f,1.26f,.224f,true);
                    Box(Gold,x-sign*.88f,1.26f,8.35f,1.9f,.097f,.31f);
                }
                Box(White,8.39f,3.17f,10.65f,8.65f,.21f,5.72f,true);
                Box(Orange,8.39f,3.34f,10.65f,8.75f,.22f,5.81f);
                for(int j=0;j<19;j++)Box(Gold,4.37f+j*.44f,3.47f,10.65f,.039f,.06f,5.81f);
                Box(Navy,8.39f,2.8f,8.012f,5.31f,.85f,.17f);
                Label("DIVE SHOP",White,8.39f,2.81f,7.9f,3.93f,.6f);
                Box(Beam,8.39f,.595f,12.34f,7.2f,1.19f,.835f,true);
                Box(Steel,8.39f,1.14f,12.34f,7.29f,.17f,1);
                for(int j=0;j<10;j++){
                    float x=5.45f+j*.64f;
                    Tube(j%2==1?Gold:Mint,x,1.8f,12.33f,.195f,1.14f);
                    Tube(Beam,x,2.38f,12.33f,.18f,.12f);
                    Tube(Grey,x,2.52f,12.33f,.065f,.17f);
                    Tube(Navy,x,1.74f,12.33f,.209f,.29f);
                }
                foreach(int sign in Sides){
                    float x=sign*5.38f,z=sign*4.53f;
                    Box(Orange,x,.728f,z,2.78f,1.45f,1.28f,true);
                    for(int j=0;j<7;j++)Box(Beam,x-1.14f+j*.38f,.728f,z,.099f,1.395f,1.34f);
                    Box(Gold,x,1.455f,z,2.84f,.118f,1.36f);
                    Box(Navy,x,.102f,z,2.84f,.205f,1.36f);
                }
                for(int i=0;i<3;i++){
                    float z=-8.693f-i*1.3f;
                    Tube(Sea,-4.65f,1.06f,z,.602f,2.12f);
                    Tube(White,-4.65f,1.24f,z,.623f,.48f);
                    Tube(Orange,-4.65f,1.78f,z,.64f,.22f);
                    Tube(Navy,-4.65f,2.175f,z,.29f,.18f);
                }
                Solid(V(-4.65f,1.061f,-9.99f),V(1.21f,2.12f,3.9f),Quaternion.identity);
                Tube(Beam,11.51f,4,-11.69f,.45f,8);
                Solid(V(11.51f,4,-11.69f),V(.85f,8,.85f),Quaternion.identity);
                for(int i=0;i<4;i++)Tube(i%2==0?Orange:White,11.51f,2.52f+1.33f*i,-11.69f,.477f,1.346f);
                Tube(Navy,11.51f,8.19f,-11.69f,1.05f,.42f);
                Tube(Gold,11.51f,8.77f,-11.69f,.65f,.81f);
                Tube(White,11.51f,8.91f,-11.69f,.676f,.3f);
                Tube(Orange,11.51f,9.29f,-11.69f,.91f,.22f);
            }
            internal void Fixed(){
                Deckwork();Upper();Stairs();Hoist();Diveshop();
                foreach(int s in Sides){
                    float x=LiftX+s*1.912f;
                    Box(Beam,x,3.14f,-9,.135f,6.28f,.14f);
                    Solid(V(x,3,-9),V(.126f,6,3.92f),Quaternion.identity);
                    foreach(float z in new[]{-10.9f,-7.1f}){
                        Box(Gold,x,3.487f,z,.191f,6.975f,.191f);
                        Box(Beam,x,3.07f,z,.227f,.24f,.227f);
                    }
                    for(int j=0;j<7;j++)Rod(j%2==0?Orange:Gold,V(x,.85f*j,-10.9f),V(x,.85f*(j+1),-7.1f),.107f);
                }
                Box(Navy,LiftX,6.862f,-10.9f,4.1f,.83f,.214f);
                Box(Gold,LiftX,6.394f,-10.9f,4.1f,.118f,.214f);
                Label("LIFT",White,LiftX,6.89f,-11.02f,1.71f,.61f);
                Box(Navy,LiftX,3.28f,-10.9f,3.9f,.75f,.213f);
                clock=Label("BOARD   14S",Mint,LiftX,3.28f,-11.02f,2.95f,.512f);
                Box(Beam,LiftX,2.247f,-7.112f,3.72f,4.49f,.16f,true);
                for(int j=0;j<8;j++)Box(Sea,LiftX,.251f+j*.555f,-7.22f,3.68f,.133f,.144f);
                Finish("Hydrographic service station");
            }
            Transform Barrier(float y,float z,out BoxCollider gate){
                var p=Art.Group(root,"Hoist • lock",V(LiftX-1.8f,y+.94f,z));
                gate=Art.Group(root,"Rig steel",V(LiftX,y+.5f,z)).gameObject.AddComponent<BoxCollider>();
                gate.size=V(3.69f,1.04f,.13f);
                Art.Box(p,"Boom",V(1.797f,0,0),V(3.584f,.173f,.103f),Gold);
                for(int j=0;j<7;j++)Art.Box(p,"Chevron",V(.21f+j*.498f,0,0),V(.22f,.175f,.109f),Navy);
                Art.Batch(p);
                return p;
            }
            internal void Shuttle(){
                lift=Art.Group(root,"Dive rig • tender lift",LiftFoot);
                batch=lift;
                Box(Beam,0,-.105f,0,3.69f,.21f,3.984f,true);
                Box(Gold,0,.009f,0,3.682f,.016f,3.952f);
                Box(Deck,0,.021f,0,3.31f,.02f,3.69f);
                for(int i=-1;i<2;i++)Arrow(0,.035f,i*.88f);
                Finish("Tender • moving deck");
                lowArm=Barrier(0,-10.973f,out lowerGate);
                highArm=Barrier(5,-7.023f,out upperGate);
            }
        }
    }
}
