using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    // A walkable grid sampled from this district's actual collision geometry. Bridges
    // are the only navigation links across the channel, even at low tide.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class MelakaRoute13
    {
        internal static bool Active;
        internal static float Rain;
        const int N=69, Count=N*N;
        static readonly int[] steps={1,-1,N,-N};
        static readonly Vector3[] nodes=new Vector3[Count];
        static readonly int[] links=new int[Count],back=new int[Count],queue=new int[Count];
        internal static readonly List<Vector3> Lanes=new List<Vector3>(Count);
        static readonly bool[] open=new bool[Count];
        static readonly List<Vector3> shelter=new List<Vector3>();
        internal static readonly Vector3[] spawn=new Vector3[15],guns=new Vector3[15];
        static Vector3 Height(float x,float z)
        {
            float h=0;
            if(z>=52&&x>=-12&&x<=20)h=6;
            if(z>=40&&z<52&&(Mathf.Abs(x+4)<=2||Mathf.Abs(x-14)<=2))h=.5f*(z-40);
            return new Vector3(x,h,z);
        }
        internal static bool OnLand(Vector3 p)
            =>Mathf.Abs(p.z)>=5.1f||Mathf.Abs(p.x)<3.05f||Mathf.Abs(Mathf.Abs(p.x)-27)<2;
        internal static bool Free(Vector3 p,float radius=.49f)
            =>!Physics.CheckCapsule(p+Vector3.up*(radius+.16f),p+Vector3.up*(1.86f-radius),radius,1,QueryTriggerInteraction.Ignore);
        internal static bool Straight(Vector3 p,Vector3 q)
        {
            var d=q-p;float length=d.magnitude;
            if(length<.08f)return true;
            if(Mathf.Min(p.z,q.z)<5&&Mathf.Max(p.z,q.z)>-5)
            {
                float step=1/Mathf.Max(1,length);
                for(float f=0;f<1;f+=step)if(!OnLand(p+f*d))return false;
            }
            return !Physics.CapsuleCast(p+Vector3.up*.58f,p+Vector3.up*1.39f,.342f,d/length,length,1,QueryTriggerInteraction.Ignore);
        }
        internal static void Bake()
        {
            Lanes.Clear();shelter.Clear();
            System.Array.Clear(links,0,Count);
            for(int i=0;i<Count;i++)
            {
                var p=nodes[i]=Height((i%N-34)*2,(i/N-34)*2);
                open[i]=OnLand(p)&&Free(p,.405f)&&Physics.Raycast(p+Vector3.up*.43f,Vector3.down,.82f,1);
                if(!open[i])continue;
                for(int k=1;k<=3;k+=2){
                    int j=i+steps[k];
                    if(j<0||!open[j]||Mathf.Abs(nodes[j].y-p.y)>1.2f||(nodes[j]-p).sqrMagnitude>6||!Straight(p,nodes[j]))continue;
                    links[i]|=1<<k;links[j]|=1<<(k-1);
                }
            }
            var start=Nearest(new Vector3(0,0,-26));
            if(start<0)throw new System.InvalidOperationException("No navigable street");
            System.Array.Clear(open,0,Count);
            int head=0,end=1;queue[0]=start;open[start]=true;
            while(head<end){
                int i=queue[head++];
                Lanes.Add(nodes[i]);if(Climate.Inside(nodes[i]))shelter.Add(nodes[i]);
                for(int k=0;k<4;k++)if((links[i]&(1<<k))!=0){
                    int j=i+steps[k];if(!open[j]){open[j]=true;queue[end++]=j;}
                }
            }
            Debug.Log("MELAKA routes="+Lanes.Count+" indoors="+shelter.Count);
        }
        static int Nearest(Vector3 p)
        {
            int x=Mathf.Clamp(Mathf.RoundToInt(p.x*.5f)+34,0,N-1);
            int z=Mathf.Clamp(Mathf.RoundToInt(p.z*.5f)+34,0,N-1);
            int best=-1;float score=1e9f;
            for(int r=0;r<N;r++){
                for(int u=Mathf.Max(x-r,0);u<=Mathf.Min(x+r,N-1);u++)
                for(int v=Mathf.Max(z-r,0);v<=Mathf.Min(z+r,N-1);v++){
                    if(r!=0&&Mathf.Abs(u-x)<r&&Mathf.Abs(v-z)<r)continue;
                    int i=v*N+u;if(!open[i])continue;
                    float cost=(nodes[i]-p).sqrMagnitude;
                    if(cost>=score)continue;
                    best=i;score=cost;
                }
                if(score<(r+1)*(r+1)*2.25f)break;
            }
            return best;
        }
        internal static bool Connected(Vector3 p){int i=Nearest(p);return i>=0&&(nodes[i]-p).sqrMagnitude<10;}
        internal static Vector3 Lane(Vector3 p,float margin=0)
        {
            float d=1e9f;Vector3 v=Vector3.zero;
            float r=Mathf.Max(4,Climate.Radius-margin);
            foreach(var n in Lanes){
                if(RivalRoute.Flat(n-Climate.Center).sqrMagnitude>r*r)continue;
                float t=(n-p).sqrMagnitude;if(t<d){v=n;d=t;}
            }
            return v;
        }
        internal static Vector3? Roof(Vector3 p)
        {
            float d=1e9f;Vector3? v=null;
            foreach(var n in shelter){
                if(Climate.Outside(n))continue;
                float t=(n-p).sqrMagnitude;if(t<d){v=n;d=t;}
            }
            return v;
        }
        // Reverse breadth-first search with a short straight-line lookahead.
        internal static Vector3 Next(Vector3 p,Vector3 q)
        {
            if(Mathf.Abs(q.y-p.y)<1&&Straight(p,q))return q;
            int dst=Nearest(q),src=Nearest(p);
            if(src<0||dst<0)return p;
            if(src==dst)return nodes[dst];
            int head=0,end=1;queue[0]=dst;
            System.Array.Clear(back,0,Count);
            back[dst]=dst+1;
            while(head<end&&back[src]==0){
                int i=queue[head++];
                for(int k=0;k<4;k++)if((links[i]&(1<<k))!=0){
                    int j=i+steps[k];if(back[j]==0){back[j]=i+1;queue[end++]=j;}
                }
            }
            int best=src;
            for(int n=0;n<6&&best!=dst;n++){
                int n2=back[best]-1;
                if(n2<0||!Straight(p,nodes[n2]))break;
                best=n2;
            }
            return nodes[best];
        }
    }
}
