using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    // The span and the forest can share x/z. Only the two abutments join
    // their graphs. A roof or a moving cabin is never a navigation sample.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class IslandRoute16
    {
        internal static bool Active;
        internal static readonly Vector3 Start=new Vector3(-55,14,-19), Prize=new Vector3(0,14,8);
        internal static readonly Vector3[] Ends={new Vector3(0,0,8),new Vector3(-49,0,-11),new Vector3(49,0,-11),new Vector3(0,0,27)};
        internal static readonly Vector3[] Starts=new Vector3[15], Guns=new Vector3[15];
        internal static readonly List<Vector3> Lanes=new List<Vector3>();
        const int N=69, Base=N*N, Total=Base+45;
        static readonly List<int>[] edges=new List<int>[Total];
        static readonly Vector3[] point=new Vector3[Total];
        static readonly bool[] live=new bool[Total];
        static readonly int[] queue=new int[Total],prev=new int[Total];
        static readonly List<Vector3> roofs=new List<Vector3>();
        internal static Vector3 Floor(float x,float z)=>new Vector3(x,Mathf.Clamp((Mathf.Abs(x)-16)*.5f,0,14),z);
        internal static Vector3 Arc(float x)=>new Vector3(x,14,8-18*x*x/1936);
        internal static bool MistPool(Vector3 p)=>p.y<2.6f && p.x*p.x+(p.z-29)*(p.z-29)<36;
        internal static bool Covered(Vector3 p){
            float x=Mathf.Abs(p.x);
            return (Mathf.Abs(p.x+57)<4.5f&&Mathf.Abs(p.z-10)<6&&p.y<18.5f)||(Mathf.Abs(x-59)<6.8f&&Mathf.Abs(p.z+29)<7.8f&&p.y<19)||
                   (Mathf.Abs(x-57)<7.75f&&Mathf.Abs(p.z-46)<5.85f&&p.y<19)||
                   (x<42&&Mathf.Abs(p.z-Arc(p.x).z)<3.95f&&p.y<11.6f);
        }
        internal static bool SafePad(Vector3 p){
            float x=Mathf.Abs(p.x);
            if(p.y<1&&(p.z<19?Mathf.Abs(p.x-4.5f*Mathf.Sin(.12f*p.z))<2.4f:p.z<37&&x<9))return false;
            return (x<=14||x>=46||p.y==14) && !(x>38&&x<52&&Mathf.Abs(p.z+29)<8)
                && (p-Prize).sqrMagnitude>20 && (p-Start).sqrMagnitude>12 && Mathf.Abs(p.z)<65&&x<66;
        }
        static bool Free(Vector3 p)=>MelakaRoute13.Free(p,.40f)&&Physics.Raycast(p+Vector3.up*.38f,Vector3.down,.74f,1);
        internal static bool Clear(Vector3 p,Vector3 q){
            Vector3 d=q-p;float l=d.magnitude;
            if(l<.07f)return true;
            if(Mathf.Abs(d.y)>l*.52f)return false;
            // Look ahead over the curved deck without cutting onto thin air.
            for(float s=1;s<l;s+=1.5f){
                Vector3 a=p+d*(s/l);
                if(Mathf.Abs(a.y-Floor(a.x,a.z).y)<.75f)continue;
                if(Mathf.Abs(a.y-14)>.6f||Mathf.Abs(a.z-Arc(a.x).z)>3.1f)return false;
            }
            return !Physics.CapsuleCast(p+Vector3.up*.61f,p+Vector3.up*1.41f,.335f,d/l,l,1,QueryTriggerInteraction.Ignore);
        }
        static void Join(int a,int b){
            if(live[a]&&live[b]&&Clear(point[a],point[b])){edges[a].Add(b);edges[b].Add(a);}
        }
        static int Index(int x,int z)=>34+x/2+(34+z/2)*N;
        internal static void Bake(){
            Lanes.Clear();roofs.Clear();
            for(int i=0;i<Total;i++){
                if(edges[i]==null)edges[i]=new List<int>(5);else edges[i].Clear();
                var p=point[i]=i<Base?Floor((i%N-34)*2,(i/N-34)*2):Arc((i-Base-22)*2);
                live[i]=Free(p)&&!(i<Base&&Mathf.Abs(p.x)<44&&Mathf.Abs(p.z+29)<7&&Mathf.Abs(p.x)>36);
                if(i<Base){if(i%N>0)Join(i,i-1);if(i>=N)Join(i,i-N);}
                else if(i>Base)Join(i,i-1);
            }
            for(int s=-1;s<=1;s+=2)Join(Base+22+s*22,Index(46*s,-10));
            int root=Nearest(Start);
            if(root<0)throw new System.InvalidOperationException("No western terminus");
            System.Array.Clear(live,0,Total);
            int head=0,end=1,span=0;queue[0]=root;live[root]=true;
            while(head<end){
                int i=queue[head++];var p=point[i];Lanes.Add(p);if(i>=Base)span++;
                if(Covered(p)||MistPool(p))roofs.Add(p);
                foreach(int j in edges[i])if(!live[j]){live[j]=true;queue[end++]=j;}
            }
            Debug.Log("ISLAND routes="+Lanes.Count+" span="+span+" shelter="+roofs.Count);
        }
        static int Nearest(Vector3 p){
            int best=-1;float cost=float.MaxValue;
            for(int i=0;i<Total;i++){
                if(!live[i])continue;float q=(point[i]-p).sqrMagnitude;
                if(q>=cost)continue;best=i;cost=q;
            }
            return best;
        }
        internal static bool Connected(Vector3 p){int i=Nearest(p);return i>=0&&(point[i]-p).sqrMagnitude<10;}
        internal static Vector3? Roof(Vector3 p){
            float best=float.MaxValue;Vector3? result=null;
            foreach(var q in roofs)if(!Climate.Outside(q)&&(p-q).sqrMagnitude<best){best=(p-q).sqrMagnitude;result=q;}
            return result;
        }
        internal static Vector3 Lane(Vector3 p,float margin){
            float best=float.MaxValue,r=Mathf.Max(4,Climate.Radius-margin);Vector3 result=Prize;
            foreach(var q in Lanes){
                if(RivalRoute.Flat(q-Climate.Center).sqrMagnitude>r*r)continue;
                float score=(p-q).sqrMagnitude;
                if(score>=best)continue;best=score;result=q;
            }
            return result;
        }
        internal static Vector3 Next(Vector3 p,Vector3 q){
            if(Clear(p,q))return q;
            int src=Nearest(p),dst=Nearest(q);
            if(src<0||dst<0)return p;
            System.Array.Clear(prev,0,Total);
            prev[dst]=dst+1;int head=0,end=1;queue[0]=dst;
            while(head<end&&prev[src]==0){
                int i=queue[head++];
                foreach(int j in edges[i])if(prev[j]==0){prev[j]=i+1;queue[end++]=j;}
            }
            int lead=src;
            for(int i=0;i<6&&lead!=dst;i++){
                int j=prev[lead]-1;
                if(j<0||!Clear(p,point[j]))break;lead=j;
            }
            return point[lead];
        }
    }
}
