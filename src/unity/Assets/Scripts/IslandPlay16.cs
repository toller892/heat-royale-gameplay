using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        Transform islandWorld16;
        RenderTexture islandPlan16;
        bool island16;
        static readonly Vector3[] islandBenches16={
            RV(-51,14,-45),RV(51,14,-45),RV(-51,14,-18),RV(51,14,-18),
            RV(-51,14,26),RV(51,14,26),RV(-51,14,59),RV(51,14,59),
            RV(11,0,18),RV(-11,0,18),RV(10,0,-43),RV(-10,0,-43),RV(0,0,-11)
        };
        internal static bool BenchNear16(Vector3 p){
            foreach(var b in islandBenches16)if((b-p).sqrMagnitude<9)return true;
            return false;
        }
        void BuildSupply16(){
            foreach(int sign in new[]{-1,1}){
                foreach(float z in new float[]{-42,-4,21,34,57}){
                    var c=Crate(sign*60,z,sign*12);c.root.position+=Vector3.up*14;
                }
                Crate(9*sign,55,-8*sign);Crate(12*sign,-18,14*sign);
            }
        }
        void ArrangeIsland16(){
            var taken=new List<Vector3>(islandBenches16);
            var pool=new List<Vector3>();
            foreach(var p in IslandRoute16.Lanes)
                if(IslandRoute16.SafePad(p)&&!BenchNear16(p)&&MelakaRoute13.Free(p,.60f))pool.Add(p);
            bool Far(Vector3 p,float m){
                foreach(var q in taken)if((p-q).sqrMagnitude<m*m)return false;
                return true;
            }
            Vector3 Place(Vector3 aim,bool gun=false){
                Vector3 result=default;float score=float.MaxValue;
                foreach(var p in pool){
                    float d=(p-aim).sqrMagnitude;
                    float e=gun?Mathf.Abs(d-18):d;
                    if(e>=score||!Far(p,3.2f))continue;
                    if(gun&&(d>100||!IslandRoute16.Clear(aim,p)))continue;
                    score=e;result=p;
                }
                if(score==float.MaxValue)throw new System.InvalidOperationException("Unreachable island supply near "+aim);
                taken.Add(result);return result;
            }
            var fixedLoot=new HashSet<Loot>();
            weaponPads[0].pos=IslandRoute16.Start+RV(5.5f,0,4.5f);
            taken.Add(weaponPads[0].pos);fixedLoot.Add(weaponPads[0]);
            Vector3[] seeds={RV(-56,14,15),RV(56,14,14),RV(56,14,-18),
                RV(-60,14,49),RV(60,14,49),RV(-58,14,-56),RV(58,14,-56),
                RV(-10,0,50),RV(10,0,50),RV(12,0,-52),RV(-12,0,-52),
                RV(-10,0,12),RV(10,0,22),RV(-8,0,-22),RV(8,0,-14)};
            for(int i=0;i<seeds.Length;i++){
                var p=IslandRoute16.Starts[i]=Place(seeds[i]);
                weaponPads[i+1].pos=IslandRoute16.Guns[i]=Place(p,true);
                fixedLoot.Add(weaponPads[i+1]);
            }
            int gunIndex=16;
            foreach(int sign in new[]{-1,1}){
                foreach(var target in new[]{IslandRoute16.Arc(25*sign),RV(58*sign,14,-28),
                    RV(49*sign,14,-9),RV(57*sign,14,45),RV(11*sign,0,29)}){
                    var l=weaponPads[gunIndex++];l.pos=Place(target);fixedLoot.Add(l);
                }
            }
            for(int i=pool.Count-1;i>0;i--){
                int j=deals.Next(i+1);var temp=pool[i];pool[i]=pool[j];pool[j]=temp;
            }
            int k=0;
            foreach(var l in items){
                if(fixedLoot.Contains(l))continue;
                while(k<pool.Count&&!Far(pool[k],4.75f))k++;
                if(k==pool.Count)throw new System.InvalidOperationException("Island loot capacity");
                l.pos=pool[k++];taken.Add(l.pos);
            }
            pads09.Clear();
        }
        void IndexIsland16(){
            foreach(var p in IslandRoute16.Lanes){
                if(!IslandRoute16.SafePad(p)||BenchNear16(p)||Climate.Inside(p)||
                    Physics.CheckCapsule(p+Vector3.up*.95f,p+Vector3.up*26,.85f,Arena))continue;
                bool empty=true;
                foreach(var l in items)if((l.pos-p).sqrMagnitude<6){empty=false;break;}
                if(empty)pads09.Add(p);
            }
        }
        string Final16(int i)=>i==0?"BRIDGE":i==1?"WEST CAB":i==2?"EAST CAB":"FALLS";
        string Region16(float x,float z){
            if(IslandRoute16.MistPool(hero.Pos))return T("WATERFALL","瀑布水潭");
            if(Mathf.Abs(x)<45&&Mathf.Abs(z-IslandRoute16.Arc(x).z)<5&&hero.Pos.y>13)return "SKY BRIDGE";
            if(Mathf.Abs(z+29)<7&&hero.Pos.y>10)return Mathf.Abs(x)<42?"SKY CAB":x<0?"WEST STATION":"EAST STATION";
            return Mathf.Abs(x)<44?z>21?"SEVEN WELLS":"RAINFOREST":z>32?"SUMMIT CAFE":x<0?"WEST RIDGE":"EAGLE POINT";
        }
        void CabinMarks16(float x,float y,float k){
            float u=Mathf.Max(1.5f,k);
            for(int i=0;i<2;i++){
                Vector3 p=Car16(i);float a=x+p.x*k,b=y-p.z*k;
                Tile(a-2.8f*u,b-2.2f*u,5.6f*u,4.4f*u,ink,u);
                Tile(a-2.4f*u,b-1.8f*u,4.8f*u,3.6f*u,i==0?coral:gold,.7f*u);
                Tile(a-1.8f*u,b-1.2f*u,3.6f*u,1.6f*u,snow,.3f*u);
            }
        }
        void IslandSeal16(float x,float y,float a){
            void Draw(float dx,float dy,float w,float h,Color c,float r=0)=>Tile(x+dx,y+dy,w,h,Op(c,a),r);
            Draw(-2,2,82,82,ink,41);Draw(0,0,78,78,aqua,39);Draw(4,4,70,70,navy,35);
            Draw(35,14,6,50,gold,2);
            for(int i=-27;i<=27;i++){
                Draw(37+i,43+i*i*.011f,4,4,snow,1);
                if(i%2==0)Draw(37+i,15+Mathf.Abs(i)*1.3f,3,2,gold,1);
            }
        }
        void FlyIsland16(float t){
            // The westbound cabin arrives as the shot reaches the platform.
            MoveCable16(Mathf.Lerp(25.4f,35.5f,t),false);
            var dest=shoulderHome;
            float near=fps?Sweep(.83f,1,t):0;
            var eye=FlightCurve(t,
                RV(23,63,-161),RV(-54,-52,365),RV(-7,33,-48),RV(-146,-49,186),
                RV(-38,23,-32),RV(-96,-19,56),RV(-54,21,-18),RV(-47,-36,18),dest);
            eye+=(hero.Eye-dest)*near;
            var frame=FlightCurve(t,
                RV(36,-14,63),RV(-78,55,5),RV(16,13,60),RV(-2,101,-4),
                RV(7,43,64),RV(-14,50,11),RV(6,51,67),RV(-32,0,0),RV(-pitch,yaw,67));
            world.transform.SetPositionAndRotation(eye,Quaternion.Euler(frame.x,frame.y,-2.4f*Mathf.Sin(t*Mathf.PI*2)));
            world.fieldOfView=frame.z+5*near;lens.aerial=1-Sweep(.74f,.994f,t);ShowHorizon(0);
        }
    }
}
