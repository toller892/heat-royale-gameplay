using UnityEngine;
using UnityEngine.Rendering;
namespace HeatRoyale
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed class Climate
    {
        // Each contraction contains its destination. Interpolating the centre
        // by the same fraction as the radius keeps every safe edge monotonic.
        static readonly Vector3 origin=new Vector3(0,0,5);
        static readonly Vector3[] melakaCircles={new Vector3(0,0,17),new Vector3(-27,0,12),new Vector3(27,0,-12),new Vector3(0,0,-27)};
        static readonly Vector3[] finals={
            origin,new Vector3(-22,0,.5f),new Vector3(22,0,.5f),new Vector3(0,0,-18.5f)
        };
        public static Vector3 Center {get;private set;}=origin;
        public int district {get;private set;}
        public int nextSky {get;private set;}
        internal int ForecastIndex {get;private set;}
        public float nextRadius {get;private set;}
        public Vector3 nextCenter => AtRadius(nextRadius);
        public bool closing {get;private set;}
        public const float StartRadius=103f, FirstClose=70f, FinalCircle=284f;
        static readonly float[] start={FirstClose,150f,220f,264f};
        static readonly float[] end={110f,190f,250f,FinalCircle};
        static readonly float[] rings={StartRadius,62f,38f,21f,11f};
        Vector3 AtRadius(float r) => Vector3.Lerp(origin,Semporna18.Active?Semporna18.Ends[district]:IslandRoute16.Active?IslandRoute16.Ends[district]:MelakaRoute13.Active?melakaCircles[district]:finals[district],
            Mathf.InverseLerp(StartRadius,rings[rings.Length-1],r));

        // Two seasonal fronts of 150 seconds each, always with the same
        // budgets irrespective of where the final circle lands.
        // Each forecast visits each slot once. Only slot 3 can bring rain
        // before halftime, and only slot 6 after it. Other showers become wind.
        static readonly int[] earlySky={0,1,2,3,0,1,1,2};
        static readonly int[] lateSky ={0,1,2,1,0,1,3,2};
        static readonly int[] seconds={22,17,22,17,19,15,18,20};
        static readonly int[][] forecasts={
            new[]{0,1,2,3,4,5,6,7},
            new[]{0,1,3,2,4,6,7,5},
            new[]{0,1,2,4,3,5,7,6},
            new[]{0,3,1,2,6,4,5,7}
        };
        int[] sequence=forecasts[0], late=forecasts[2];
        public void SetPlan(int destination,int forecast)
        {
            district=destination;
            ForecastIndex=forecast;
            sequence=forecasts[forecast];
            late=forecasts[(forecast+2)%forecasts.Length];
        }
        public static float Radius {get;private set;}=StartRadius;
        public int sky;
        public float next, boundary;
        public float rain, sun, gust;
        readonly Transform wall, drops;
        readonly MeshRenderer dropRender;
        public Climate(Transform world)
        {
            wall=Curtain(world);drops=Shower(world);dropRender=drops.GetComponent<MeshRenderer>();
        }
        static Transform MeshObject(Transform parent,string name,Mesh mesh,string shader)
        {
            var t=Art.Group(parent,name);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=t.gameObject.AddComponent<MeshRenderer>();r.shadowCastingMode=ShadowCastingMode.Off;
            r.sharedMaterial=new Material(Resources.Load<Shader>(shader));return t;
        }
        static Transform Curtain(Transform parent)
        {
            const int n=148;
            var v=new Vector3[2*n+2];var tex=new Vector2[v.Length];var ix=new int[6*n];
            for(int i=0;i<=n;i++)
            {
                float a=2*Mathf.PI*i/n;
                v[2*i]=new Vector3(Mathf.Cos(a),-.12f,Mathf.Sin(a));
                v[2*i+1]=v[2*i]+Vector3.up*14;
                tex[i*2]=new Vector2((float)i/n,0);tex[i*2+1]=new Vector2((float)i/n,1);
                if(i<n){int x=6*i,y=2*i;ix[x]=ix[x+3]=y;ix[x+1]=y+1;ix[x+2]=ix[x+4]=y+3;ix[x+5]=y+2;}
            }
            var t=MeshObject(parent,"Hot zone",new Mesh{vertices=v,uv=tex,triangles=ix},"HeatWall");
            t.position=Center;return t;
        }
        static Transform Shower(Transform parent)
        {
            const int count=3700;
            var p=new Vector3[count*3];var uv=new Vector2[p.Length];var ix=new int[p.Length];
            var gen=new System.Random(48);
            for(int i=0;i<count;i++)
            {
                float x=(float)gen.NextDouble()*38-19,z=(float)gen.NextDouble()*38-19,y=(float)gen.NextDouble()*12;
                int b=3*i;
                p[b]=p[b+1]=p[b+2]=new Vector3(x,y,z);
                uv[b]=new Vector2(-1,0);uv[b+1]=new Vector2(1,0);uv[b+2]=new Vector2(0,1);
            }
            for(int i=0;i<p.Length;i++)ix[i]=i;
            var m=new Mesh{vertices=p,uv=uv,triangles=ix};m.bounds=new Bounds(Vector3.up*6,Vector3.one*48);
            return MeshObject(parent,"Monsoon",m,"Rain");
        }
        public static bool Outside(Vector3 p){p.y=0;return (p-Center).sqrMagnitude>Radius*Radius;}
        public static bool Inside(Vector3 p)
        {
            float x=Mathf.Abs(p.x),z=p.z;
            if(Semporna18.Active)return ShoalRoute18.Covered(p);
            if(IslandRoute16.Active)return IslandRoute16.Covered(p);
            if(MelakaRoute13.Active)return p.y<7.04f&&x>5&&x<16&&z>=-22&&z<=-10||
                p.y<7&&p.x>3&&p.x<17&&z>=25&&z<=38||
                x>43&&x<61&&Mathf.Abs(z)>23&&Mathf.Abs(z)<31&&p.y<4.2f;
            return (x<8 && z>=0 && z<=13) || (Mathf.Abs(x-27.5f)<5.6f&&Mathf.Abs(z-.5f)<6.8f)
               || (x<6.8f&&Mathf.Abs(z+22.5f)<5.6f)
               || (x<10&&Mathf.Abs(z-58)<5) || (x<11&&Mathf.Abs(z+52)<6)
               || (Mathf.Abs(p.x+52)<8&&Mathf.Abs(z)<7)
               || (Mathf.Abs(p.x-61)<5&&Mathf.Abs(z)<9);
        }
        public void At(float time,Vector3 pos,bool playing,int previewSky=-1,float previewTime=0,float step=-1)
        {
            int slot=0;
            bool second=time>=150f;
            var front=second?late:sequence;
            var conditions=second?lateSky:earlySky;
            next=(second?150f:0f)+seconds[front[0]];
            while(slot+1<front.Length && time>=next)next+=seconds[front[++slot]];
            int current=conditions[front[slot]];
            sky=previewSky>=0?previewSky:current;
            // The HUD counts down to a change, including across adjacent wind slots.
            while(slot+1<front.Length && conditions[front[slot+1]]==current)
                next+=seconds[front[++slot]];
            nextSky=slot+1<front.Length ? conditions[front[slot+1]]
                : second ? -1 : lateSky[late[0]];
            float lerp=playing?Mathf.Min(1,(step>=0?step:Time.deltaTime)*2.4f):1;
            rain=Mathf.Lerp(rain,sky==3?1:0,lerp);sun=Mathf.Lerp(sun,sky==2?1:0,lerp);gust=Mathf.Lerp(gust,sky==1?1:0,lerp);
            int phase=0;
            while(phase<end.Length && time>=end[phase])phase++;
            closing=phase<end.Length && time>=start[phase];
            boundary=phase==end.Length?300:closing?end[phase]:start[phase];
            nextRadius=rings[Mathf.Min(phase+1,end.Length)];
            Radius=closing?Mathf.Lerp(rings[phase],nextRadius,Mathf.InverseLerp(start[phase],end[phase],time)):rings[phase];
            Center=AtRadius(Radius);
            wall.position=Center;
            Shader.SetGlobalVector("_KopiSky",new Vector4(sun,rain,gust,previewSky>=0?previewTime:time));
            wall.localScale=new Vector3(Radius,IslandRoute16.Active?2.2f:1,Radius);wall.gameObject.SetActive(playing && time>=FirstClose-6);
            dropRender.enabled=rain>.02f;
            drops.position=new Vector3(Mathf.Floor(pos.x/7)*7,IslandRoute16.Active?pos.y:0,Mathf.Floor(pos.z/7)*7);
        }
        public float Rate(Vector3 p)
        {
            // Balance sunlight separately from the two existing cooling phases.
            // A roof gives steady relief, but never cancels a closing ring.
            float street=sky==2?.56f:sky==3?-1.4f:sky==1?-.33f:.17f;
            float shop=sky==1?-.7f:-.44f;
            if(Semporna18.Active&&Semporna18.Submerged(p)&&!Outside(p))return -2.25f;
            if(IslandRoute16.Active&&IslandRoute16.MistPool(p)&&!Outside(p))return -3.5f;
            return (Inside(p)?shop:street)+(Outside(p)?4.5f:0);
        }
    }
}
