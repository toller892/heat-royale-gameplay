using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    // Fixed visitor routes are usable at both tides. The sand spit, boat
    // landings and moving lift never become mandatory links in a bot's path.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class ShoalRoute18
    {
        internal static readonly List<Vector3> Lanes=new List<Vector3>();
        static readonly List<Vector3> shelter=new List<Vector3>();
        static readonly Vector3[] storeys={
            new Vector3(-38,3.6f,-11),new Vector3(-38,3.6f,11),
            new Vector3(46,3.6f,-30),new Vector3(46,3.6f,30)
        };
        static readonly Vector3[] seaSteps={
            new Vector3(0,0,-18),new Vector3(0,0,43.5f),new Vector3(-20,0,-3.5f),
            new Vector3(22,0,-3.5f),new Vector3(34,0,-46),new Vector3(58,0,-46),
            new Vector3(34,0,46),new Vector3(58,0,46),new Vector3(-22,0,43.5f)
        };
        const int MaxNodes=4096,Width=73,Rows=51;
        static readonly List<int>[] neighbors=new List<int>[MaxNodes];
        static readonly List<int>[] cells=new List<int>[Width*Rows];
        static readonly Vector3[] at=new Vector3[MaxNodes];
        static readonly bool[] live=new bool[MaxNodes];
        static readonly int[] queue=new int[MaxNodes],parent=new int[MaxNodes];
        static int count;

        static bool Lift(float x,float z)=>Abs(x-3.8f)<2.43f&&Abs(z+9)<2.49f;

        // A clear roof is insufficient for a valid landing. Test only named
        // deck elevations and passages, then verify the floor with physics.
        static bool Ground(float x,float z)
        {
            float a=Abs(x),b=Abs(z);
            if(x>=-65.48f&&x<=-30&&b<45.48f)return true;
            if(a<13.46f&&b<13.46f&&!Lift(x,z))return true;
            if(b<2.96f&&x>=-30&&x<34)return true;
            if(Abs(z-40)<2.96f&&x>=-30&&x<34)return true;
            if(a<2.96f&&z>=-17.53f&&z<40)return true;
            if(x<30.99f||x>68.44f||b>45.48f)return false;
            if(Abs(x-34)<2.99f||Abs(x-58)<2.99f)return true;
            if(x>35.9f&&x<56.1f&&b<42.5f)return true;
            return x>=60&&Abs(b-21)<4.47f;
        }
        static bool OnFloor(Vector3 p)
        {
            float x=p.x,y=p.y,z=p.z,a=Abs(x),b=Abs(z);
            if(y<-.46f||y>5.46f)return false;
            if(y<.46f&&Ground(x,z))return true;
            if(a<11&&b<7.3f){
                if(y>4.54f&&((a<6.62f&&b<6.62f)||(a<10.6f&&b<6.65f&&b>=5.13f&&x*z<0)))return true;
                return Abs(a-9)<1.52f&&b<=5.24f&&Abs(y-(2.5f-Sign(x)*z*.5f))<.46f;
            }
            foreach(var floor in storeys){
                float u=x-floor.x,v=z-floor.z;
                if(Abs(u)>5.05f||Abs(v)>5.4f)continue;
                if(Abs(y-3.6f)<.46f&&Abs(u)<4.55f&&(v> -3.23f||u>=1.86f))return true;
                if(Abs(v+4.6f)<.91f&&u<=1.92f&&Abs(y-.5625f*(u+4.8f))<.46f)return true;
            }
            return false;
        }

        internal static bool Covered(Vector3 p)
        {
            var x=p.x;
            var z=Abs(p.z);
            if(Abs(x)<6.84f&&z<6.84f&&p.y<4.34f)return true;
            if(x< -30&&p.y<7f){
                float side=Min(Abs(x+58),Abs(x+38));
                return side<5.83f&&Min(Abs(z-11),Abs(z-31))<5.88f;
            }
            if(Abs(x-46)<6.93f&&Min(Abs(z-10),Abs(z-30))<6.19f&&p.y<7f)return true;
            return Abs(x-65.25f)<3.92f&&Abs(z-21)<4.18f&&p.y<3.11f;
        }
        internal static bool SafePad(Vector3 p)
        {
            float x=p.x,z=p.z;
            if((p-Semporna18.Start).sqrMagnitude<13||Lift(x,z)||!OnFloor(p))return false;
            if(Abs(x)<4.4f&&Abs(z)<4.4f&&p.y>4)return false;
            if(Abs(Abs(x)-9)<2.36f&&Abs(z)<6.58f)return false;
            foreach(var floor in storeys){
                var q=p-floor;
                if(q.x> -5.7f&&q.x<3.8f&&Abs(q.z+4.6f)<1.64f)return false;
            }
            return p.y==0||p.y==3.6f||p.y==5;
        }
        internal static bool Clear(Vector3 p,Vector3 q)
        {
            if(!OnFloor(p)||!OnFloor(q))return false;
            var delta=q-p;
            float length=delta.magnitude;
            if(length<.038f)return true;
            if(Abs(delta.y)>.535f*length+.08f)return false;
            var dir=delta/length;
            // Don't take a diagonal through open sea or cut a stair corner
            // just because the chest-height ray between endpoints is clear.
            for(float step=.52f;step<length;step+=.55f)
                if(!OnFloor(p+dir*step))return false;
            return !Physics.CapsuleCast(p+Vector3.up*.608f,p+Vector3.up*1.426f,
                .357f,dir,length,1,QueryTriggerInteraction.Ignore);
        }
        static int Cell(Vector3 p)=>Clamp(RoundToInt(p.x*.5f)+36,1,Width-2)
            +Clamp(RoundToInt(p.z*.5f)+25,1,Rows-2)*Width;

        static void Sample(Vector3 p)
        {
            if(!OnFloor(p)||!MelakaRoute13.Free(p,.406f))return;
            if(!Physics.Raycast(p+Vector3.up*.17f,Vector3.down,out var hit,.37f,1,QueryTriggerInteraction.Ignore)
                ||hit.normal.y<.81f)return;
            int id=count++;
            at[id]=p;
            if(neighbors[id]==null)neighbors[id]=new List<int>(8);
            neighbors[id].Clear();
            int cell=Cell(p);
            // Include neighbors across cell borders; separated floors occupy
            // the same XZ bin but can meet only along a supported ramp.
            for(int k=-2;k<=2;k++)for(int j=-2;j<=2;j++){
                int bin=cell+k*Width+j;
                if(bin<0||bin>=cells.Length||cells[bin]==null)continue;
                foreach(int other in cells[bin]){
                    var d=p-at[other];
                    if(d.sqrMagnitude>8.12f||!Clear(p,at[other]))continue;
                    neighbors[id].Add(other);neighbors[other].Add(id);
                }
            }
            if(cells[cell]==null)cells[cell]=new List<int>(3);
            cells[cell].Add(id);
        }

        internal static void Bake()
        {
            count=0;Lanes.Clear();shelter.Clear();
            foreach(var c in cells)c?.Clear();
            System.Array.Clear(live,0,live.Length);
            for(int z=-44;z<=44;z+=2)for(int x=-64;x<=68;x+=2)
                if(Ground(x,z))Sample(new Vector3(x,0,z));
            // Helipad and both stair landings. Keep a point just outside the
            // inner guardrail so path smoothing doesn't catch the rail tip.
            for(int x=-6;x<=6;x+=2)for(int z=-6;z<=6;z+=2)
                Sample(new Vector3(x,5,z));
            for(int sign=-1;sign<=1;sign+=2){
                Sample(new Vector3(9*sign,0,6.35f*sign));
                for(int j=0;j<=8;j++)
                    Sample(new Vector3(9*sign,.625f*j,(5-1.25f*j)*sign));
                Sample(new Vector3(9*sign,5,-6.05f*sign));
                Sample(new Vector3(7.3f*sign,5,-6.05f*sign));
            }
            foreach(var p in storeys){
                Sample(new Vector3(p.x-6,0,p.z-4.6f));
                for(int j=0;j<=4;j++)
                    Sample(new Vector3(p.x-4.8f+1.6f*j,.9f*j,p.z-4.6f));
                Sample(p+new Vector3(3,0,-4.6f));
                Sample(p+new Vector3(3,0,-2.95f));
                for(int j=-2;j<=2;j++)for(int k=-1;k<=2;k++)
                    Sample(p+new Vector3(j*1.5f,0,k*1.65f));
            }

            int first=-1;
            for(int i=0;i<count;i++)if((at[i]-Semporna18.Start).sqrMagnitude<.01f){first=i;break;}
            if(first<0)throw new System.InvalidOperationException("West beach arrival blocked");
            queue[0]=first;live[first]=true;
            int head=0,end=1,deck=0,upper=0;
            while(head<end){
                int id=queue[head++];
                var p=at[id];
                Lanes.Add(p);
                if(Covered(p))shelter.Add(p);
                if(p.y==5)deck++;
                if(p.y==3.6f)upper++;
                foreach(int j in neighbors[id])if(!live[j]){live[j]=true;queue[end++]=j;}
            }
            Debug.Log("SHOAL routes="+end+"/"+count+" helipad="+deck+" villa upstairs="+upper+" shelter="+shelter.Count);
        }

        static int Nearest(Vector3 p,bool visible=false)
        {
            int atCell=Cell(p),best=-1;
            float distance=float.MaxValue;
            for(int j=-2;j<=2;j++)for(int k=-2;k<=2;k++){
                int bin=atCell+j*Width+k;
                if(bin<0||bin>=cells.Length||cells[bin]==null)continue;
                foreach(int id in cells[bin]){
                    if(!live[id])continue;
                    float d=(at[id]-p).sqrMagnitude;
                    if(d>=distance||visible&&!Clear(p,at[id]))continue;
                    distance=d;best=id;
                }
            }
            if(best>=0)return best;
            // If forced into the water, aim at the nearest reachable edge.
            for(int i=0;i<count;i++){
                if(!live[i])continue;
                float d=(at[i]-p).sqrMagnitude;
                if(d<distance){best=i;distance=d;}
            }
            return best;
        }
        internal static bool Connected(Vector3 p)
        {
            if(!OnFloor(p))return false;
            int best=Nearest(p);
            return best>=0&&(at[best]-p).sqrMagnitude<8.75f&&Abs(at[best].y-p.y)<1.28f;
        }
        internal static Vector3 Lane(Vector3 goal,float margin=0)
        {
            float min=float.MaxValue,r=Max(4,Climate.Radius-margin);
            var result=Vector3.zero;
            foreach(var p in Lanes){
                if(RivalRoute.Flat(p-Climate.Center).sqrMagnitude>r*r)continue;
                float cost=(goal-p).sqrMagnitude;
                if(cost<min){result=p;min=cost;}
            }
            if(min<float.MaxValue)return result;
            var i=Nearest(Climate.Center);
            return i>=0?at[i]:Semporna18.Start;
        }
        internal static Vector3? Roof(Vector3 p)
        {
            float distance=float.MaxValue;
            Vector3? best=null;
            foreach(var q in shelter){
                float d=(p-q).sqrMagnitude;
                if(d<distance&&!Climate.Outside(q)){best=q;distance=d;}
            }
            return best;
        }

        // Below a deck the nearest point on the XZ graph may be overhead.
        // Approach the submerged toe of a ladder before turning to ascend it.
        static Vector3 Rejoin(Vector3 p)
        {
            Vector3 here=RivalRoute.Flat(p);
            var best=new Vector3(Clamp(here.x,-64,-32),0,Clamp(here.z,-44,44));
            float score=(best-here).sqrMagnitude;
            foreach(var edge in seaSteps){
                var outwards=Vector3.forward*Sign(edge.z);
                float depth=Vector3.Dot(here-edge,outwards);
                float reach=Abs(here.x-edge.x);
                if(reach<1.54f&&depth>=0&&depth<5.71f&&p.y> -depth*.47f-.58f)
                    return edge-2*outwards;
                var toe=edge+5.93f*outwards;
                float d=(toe-here).sqrMagnitude;
                if(d<score){
                    score=d;
                    best=d<.59f?edge-2*outwards:toe;
                }
            }
            return best;
        }

        internal static Vector3 Next(Vector3 p,Vector3 q)
        {
            if(p.y<-.155f)return Rejoin(p);
            if(Clear(p,q))return q;
            int src=Nearest(p,true),dst=Nearest(q,true);
            if(src<0||dst<0)return p;
            if(src==dst||!OnFloor(p))return at[src];
            int head=0,end=1;
            System.Array.Clear(parent,0,count);
            parent[dst]=dst+1;queue[0]=dst;
            while(head<end&&parent[src]==0){
                int id=queue[head++];
                foreach(int j in neighbors[id])if(parent[j]==0){
                    parent[j]=id+1;queue[end++]=j;
                }
            }
            int lead=src;
            for(int i=0;i<6&&lead!=dst;i++){
                int j=parent[lead]-1;
                if(j<0||!Clear(p,at[j]))break;
                lead=j;
            }
            return at[lead];
        }
    }
}
