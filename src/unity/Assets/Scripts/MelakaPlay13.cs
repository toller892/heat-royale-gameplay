using UnityEngine;
using System.Collections.Generic;
using System.Collections;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void ArrangeMelaka13()
        {
            var grid=MelakaRoute13.Lanes;
            var taken=new List<Vector3>(180);
            taken.AddRange(harborBenches13);
            taken.Add(RV(0,0,-27));taken.Add(RV(0,0,17));
            bool Room(Vector3 p,float distance){
                for(int i=0;i<taken.Count;i++)if((taken[i]-p).sqrMagnitude<distance*distance)return false;
                return true;
            }
            Vector3 Site(Vector3 target,bool starter=false){
                Vector3 found=default;float best=float.MaxValue;
                foreach(var p in grid){
                    if(Mathf.Abs(p.z)<6||p.y>0||Mathf.Abs(p.x)<3&&p.z<-14&&p.z>-30)continue;
                    float sq=(p-target).sqrMagnitude;
                    float cost=starter?Mathf.Abs(sq-20)+(p.sqrMagnitude*.00022f):sq;
                    if(cost>=best||!Room(p,3.25f)||!MelakaRoute13.Free(p,.58f))continue;
                    if(starter&&(sq>100||!MelakaRoute13.Straight(target,p)))continue;
                    found=p;best=cost;
                }
                if(best==float.MaxValue)throw new System.InvalidOperationException("No free site near "+target);
                taken.Add(found);return found;
            }
            weaponPads[0].pos=RV(0,0,-20);taken.Add(weaponPads[0].pos);
            Vector3[] seeds={StreetPoint(-15,-27),StreetPoint(15,-27),StreetPoint(0,22),
                StreetPoint(-54,-12),StreetPoint(54,-12),StreetPoint(53,12),StreetPoint(-53,12),
                StreetPoint(-28,-57),StreetPoint(28,-57),StreetPoint(-60,-60),StreetPoint(60,-60),
                StreetPoint(-54,54),StreetPoint(54,54),StreetPoint(-28,63),StreetPoint(28,63)};
            for(int i=0;i<seeds.Length;i++){
                var start=MelakaRoute13.spawn[i]=Site(seeds[i]);
                weaponPads[i+1].pos=MelakaRoute13.guns[i]=Site(start,true);
            }
            var fixedPads=new HashSet<Loot>();
            for(int j=0;j<=15;j++)fixedPads.Add(weaponPads[j]);
            int nextGun=16;
            void Pin(Vector3 p,bool gun=true){
                if(!MelakaRoute13.Free(p,.42f)||!Room(p,1.85f))return;
                if(!Physics.Raycast(p+Vector3.up*.34f,Vector3.down,.61f,1))return;
                Loot target=gun?weaponPads[nextGun++]:items.Find(o=>!o.gun&&!fixedPads.Contains(o));
                target.pos=p;fixedPads.Add(target);taken.Add(p);
            }
            foreach(int s in new[]{-1,1}){
                Pin(RV(s*6.5f,3.6f,-15));Pin(RV(s*9,7.2f,-15));
                Pin(RV(s*21,7.2f,-15));Pin(RV(s*13,0,-15));
                Pin(RV(s*6.6f,3.6f,-18),false);Pin(RV(s*13,7.2f,-12),false);
                Pin(RV(s*26,0,-13));Pin(RV(s*25,0,10));Pin(RV(s*7,0,-8),false);
            }
            Pin(RV(4,6,58));Pin(RV(-4,6,55),false);Pin(RV(10,0,32));Pin(RV(-26,0,42));
            Pin(RV(-26,0,57),false);Pin(RV(-16,0,16));Pin(RV(18,0,19));Pin(RV(29,0,19));
            Pin(RV(-32,0,20),false);Pin(RV(30,0,45));Pin(RV(30,0,60));
            var pool=new List<Vector3>(grid);
            for(int i=pool.Count-1;i>0;i--){
                int j=deals.Next(i+1);var p=pool[i];pool[i]=pool[j];pool[j]=p;
            }
            int cur=0;
            foreach(var l in items){
                if(fixedPads.Contains(l))continue;
                for(;;){
                    if(cur>=pool.Count)throw new System.InvalidOperationException("Insufficient Melaka loot sites");
                    var p=pool[cur++];
                    if(Mathf.Abs(p.z)<6||p.y>0&&p.y<6||!Room(p,5.2f)||!MelakaRoute13.Free(p,.63f))continue;
                    l.pos=p;taken.Add(p);break;
                }
            }
        }
        void BoatMarkers13(float x,float y,float k)
        {
            float u=Mathf.Max(1.65f,k);
            for(int n=0;n<2;n++){
                float cx=x+FerryPoint13(n).x*k;
                Tile(cx-4*u,y-2*u,8*u,4*u,ink,1.45f*u);
                Tile(cx-3.7f*u,y-1.7f*u,7.4f*u,3.4f*u,snow,1.3f*u);
                for(int a=-1;a<=1;a+=2)
                    Tile(cx+(2.55f*a-.82f)*u,y-1.38f*u,1.64f*u,2.76f*u,n==0?coral:Art.Tint("1875AC"),.57f*u);
            }
        }
        string HarborArea13(float x,float z)
        {
            if(Mathf.Abs(z)<5.5f)return Mathf.Abs(x)<3.5f?"CENTRAL BRIDGE":"MELAKA RIVER";
            if(Mathf.Abs(x)>39)return z>0?"SPICE QUAY":"SOUTH ARCADE";
            if(z<0)return Mathf.Abs(x)<6||z<-22?"JONKER WALK":"SHOPHOUSES";
            if(z>=41)return x< -12?"A FAMOSA":"ST PAUL'S HILL";
            return x< -5&&z>25?"STADTHUYS":"DUTCH SQUARE";
        }
        string HarborFinal13(int i)=>i==0?"RED SQUARE":i==1?"WEST QUAY":i==2?"EAST QUAY":"JONKER";
        void ClockSeal13(float x,float y,float a)
        {
            void Mark(float u,float v,float w,float h,Color c,float r=0)=>Tile(x+u,y+v,w,h,Op(c,a),r);
            Mark(-2,2,82,82,ink,41);Mark(0,0,78,78,gold,39);Mark(4,4,70,70,ink,35);
            Mark(9,9,60,60,Art.Tint("AC3026"),30);
            Mark(29,28,20,33,snow);Mark(26,25,26,4,gold);Mark(23,58,32,4,gold);
            Mark(38,10,2,10,snow);
            for(int j=0;j<9;j++)Mark(38-j,16+j,2+2*j,1.5f,snow);
            Mark(31,31,16,16,coral,8);Mark(33,33,12,12,snow,6);
            Mark(38,34,2,6,ink);Mark(38,38,5,2,ink);Mark(35,49,8,9,coral,4);
        }
        void FlyMelaka13(float t)
        {
            var eye=FlightCurve(t,
                RV(28,21,-12),RV(-43,-6,6),RV(10,16.2f,-10),RV(-46,-8,-20),
                RV(0,12,-26.8f),RV(-3,-34,-39),RV(0,4.1f,-31.6f),RV(0,-25,4),shoulderHome);
            float near=fps?Sweep(.77f,1,t):0;
            eye+=near*(hero.Eye-shoulderHome);
            var frame=FlightCurve(t,
                RV(21,-40,56),RV(-3,36,-3),RV(18,-20,55),RV(-4,76,8),
                RV(14,0,60),RV(5,8,31),RV(8,0,67),RV(-79,0,8),RV(-pitch,yaw,67));
            // Glance down to the striped ferry when the guide mentions it.
            float pier=Sweep(.265f,.513f,t)*(1-Sweep(.54f,.726f,t));
            frame.x+=14*pier;frame.y+=19*pier;
            world.transform.SetPositionAndRotation(eye,Quaternion.Euler(frame.x,frame.y,-1.5f*Mathf.Sin(t*Mathf.PI*2)));
            world.fieldOfView=frame.z+5*near;lens.aerial=1-Sweep(.75f,.995f,t);ShowHorizon(0);
        }

        IEnumerator Album13()
        {
            studioPose=true;hands.enabled=false;hero.model.Root.gameObject.SetActive(false);
            IEnumerator Scene13(string file,Vector3 p,Vector3 aim,float sec,float field=62,int sky=0){
                clock=sec;weather.At(sec,p,false,sky,sec);LightMelaka13(sec);TickRiver13(0);
                world.transform.SetPositionAndRotation(p,Quaternion.LookRotation(aim-p));world.fieldOfView=field;
                yield return Photo("map-"+file);
            }
            yield return Scene13("square",RV(3,4,6),RV(-3,5,25),15,59);
            yield return Scene13("river",RV(-24,8,-5),RV(-1,4,10),49,62);
            yield return Scene13("hill",RV(-7,11,60),RV(0,2,12),54);
            yield return Scene13("lanterns",RV(0,2,-30),RV(0,4,-11),150,64);
            yield return Scene13("night",RV(21,10,-6),RV(-2,4,12),157,60);
            yield return Scene13("storm",RV(3,3,-5),RV(-6,5,20),170,63,3);
            studioPose=false;
        }
    }
}
