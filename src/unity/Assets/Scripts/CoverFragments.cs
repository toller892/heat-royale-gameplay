using UnityEngine;
using UnityEngine.SceneManagement;

namespace HeatRoyale
{
    public sealed partial class Juice
    {
        AudioClip glassCrash;
        public void BreakSound(Vector3 at,bool glass,bool produce)
        {
            if(!glass)
            {
                Foley(2+(variant++&1),at,.74f,true,.72f);
                Foley(produce?15:3,at,produce?.52f:.39f,true,1.48f);
                return;
            }
            if(!glassCrash)
            {
                const int hz=44100;
                var data=new float[hz*2/3];
                var rng=new System.Random(161);
                for(int j=0;j<25;j++)
                {
                    float start=j<5?0:(float)rng.NextDouble()*.28f;
                    float tone=940+(float)rng.NextDouble()*4750;
                    for(int k=(int)(start*hz);k<data.Length;k++)
                    {
                        float t=k/(float)hz-start;
                        data[k]+=(.21f*Mathf.Sin(t*tone*6.283185f)+.075f*((float)rng.NextDouble()*2-1))*
                            Mathf.Exp(-t*(19+j%4*8))*(1-.024f*j);
                    }
                }
                glassCrash=AudioClip.Create("Shop window",data.Length,1,hz,false);
                glassCrash.SetData(data,0);
            }
            Foley(10,at,.42f,true,1.55f);
            var a=sounds[soundIndex++%sounds.Length];
            a.Stop();a.transform.position=at;a.clip=glassCrash;a.spatialBlend=1;a.volume=.48f;a.pitch=1;a.Play();
        }
    }

    public sealed partial class Showdown
    {
        // One local physics scene owns both the falling character and the
        // props it knocks apart. Debris cannot redirect bullets or pin a player.
        sealed class Shard
        {
            internal Rigidbody body;
            internal Transform visual;
            internal MeshFilter filter;
            internal MeshRenderer renderer;
            internal BoxCollider shape;
            internal Vector3 scale;
            internal float remaining;

            internal bool AvailableIn(Scene scene) =>
                body && shape && visual && filter && renderer && body.gameObject.scene==scene;
        }
        readonly Shard[] fragments=new Shard[96];
        int shardCount;
        Mesh slat,triangle;
        Material shardPaint;
        readonly System.Random fractureRandom=new System.Random(310);
        float Scatter(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)fractureRandom.NextDouble());

        void MakeDebrisMeshes()
        {
            var sample=GameObject.CreatePrimitive(PrimitiveType.Cube);
            slat=sample.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(sample);
            var a=new Vector3(-.50f,-.48f,-.49f);
            var b=new Vector3(.50f,-.28f,-.49f);
            var c=new Vector3(-.16f,.50f,-.49f);
            var f=Vector3.forward*.98f;
            var v=new[]{a,c,b, a+f,b+f,c+f, a,b,b+f, a,b+f,a+f, b,c,c+f, b,c+f,b+f, c,a,a+f, c,a+f,c+f};
            var indices=new int[v.Length];var colors=new Color32[v.Length];
            for(int j=0;j<v.Length;j++)
            {
                indices[j]=j;colors[j]=j<6?Art.Tint(j%3==1?"FFFFFF":"79E3F8"):Art.Tint("2792BA");
            }
            var uv=new Vector2[v.Length];
            for(int i=0;i<v.Length;i++)uv[i]=i%3==0?Vector2.zero:i%3==1?Vector2.right:Vector2.up;
            triangle=new Mesh{name="Sugar glass shard",vertices=v,triangles=indices,colors32=colors,uv=uv};
            shardPaint=new Material(Resources.Load<Shader>("ShavedIce"));
            triangle.RecalculateNormals();triangle.RecalculateBounds();
        }
        Shard GetShard()
        {
            if(shardCount==fragments.Length)
            {
                int oldest=0;
                for(int i=1;i<shardCount;i++)if(fragments[i].remaining<fragments[oldest].remaining)oldest=i;
                Recycle(oldest);
            }
            var piece=fragments[shardCount];
            // The managed wrapper can outlive its Unity components.
            if(piece==null || !piece.AvailableIn(fallScene))
            {
                if(piece!=null && piece.body)Destroy(piece.body.gameObject);
                var go=new GameObject("Market debris");
                SceneManager.MoveGameObjectToScene(go,fallScene);
                var t=Art.Group(go.transform,"Fragment");
                piece=new Shard{body=go.AddComponent<Rigidbody>(),shape=go.AddComponent<BoxCollider>(),
                    filter=t.gameObject.AddComponent<MeshFilter>(),renderer=t.gameObject.AddComponent<MeshRenderer>(),visual=t};
                piece.body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
                piece.body.maxDepenetrationVelocity=2.8f;
                piece.body.maxAngularVelocity=16;
                piece.body.angularDamping=.38f;
                piece.renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
                fragments[shardCount]=piece;
            }
            return piece;
        }
        void Toss(Mesh mesh,Material mat,Vector3 at,Quaternion rot,Vector3 scale,Vector3 velocity,float mass)
        {
            var sh=GetShard();
            var body=sh.body;
            body.gameObject.SetActive(false);
            sh.filter.sharedMesh=mesh;
            sh.renderer.sharedMaterial=mat;
            sh.renderer.shadowCastingMode=mesh==triangle?UnityEngine.Rendering.ShadowCastingMode.Off:UnityEngine.Rendering.ShadowCastingMode.On;
            sh.scale=sh.visual.localScale=scale;
            sh.visual.localPosition=-Vector3.Scale(mesh.bounds.center,scale);
            sh.shape.size=Vector3.Max(Vector3.one*.027f,Vector3.Scale(mesh.bounds.size,scale)*.86f);
            body.transform.SetPositionAndRotation(at,rot);body.mass=mass;
            body.gameObject.SetActive(true);
            body.position=at;body.rotation=rot;
            body.linearVelocity=velocity;
            body.angularVelocity=new Vector3(Scatter(-10,10),Scatter(-8,8),Scatter(-9,9));
            body.WakeUp();
            sh.remaining=Scatter(1.60f,2.48f);
            // Publish the slot only after all physics and visual state is ready.
            shardCount++;
        }
        void Recycle(int index)
        {
            var s=fragments[index];
            int last=--shardCount;
            fragments[index]=fragments[last];
            fragments[last]=null;
            if(s==null || !s.body)return;
            s.body.gameObject.SetActive(false);
            fragments[last]=s;
        }
        void ClearShards(){while(shardCount>0)Recycle(shardCount-1);}
        void ReleaseShards()
        {
            ClearShards();
            // Inactive objects also belong to the physics scene being unloaded.
            System.Array.Clear(fragments,0,fragments.Length);
        }
        void AgeShards(float dt)
        {
            for(int i=shardCount-1;i>=0;i--)
            {
                var s=fragments[i];
                if(s==null || !s.body){Recycle(i);continue;}
                s.remaining-=dt;
                if(s.remaining<=0){Recycle(i);continue;}
                if(s.remaining<.48f)
                {
                    if(!s.visual || !s.filter || !s.filter.sharedMesh){Recycle(i);continue;}
                    float shrink=Mathf.SmoothStep(0,1,s.remaining/.48f);
                    s.visual.localScale=s.scale*shrink;
                    s.visual.localPosition=-Vector3.Scale(s.filter.sharedMesh.bounds.center,s.visual.localScale);
                }
            }
        }
        void BreakApart(Cover c,Vector3 point,Vector3 forward)
        {
            if(!slat)MakeDebrisMeshes();
            var t=c.box.transform;
            Vector3 size=c.box.size;
            var q=t.rotation;
            Vector3 Velocity(Vector3 pos,float gain)
            {
                var outward=(pos-c.center).normalized;
                return (forward*Scatter(1.2f,3.8f)+outward*Scatter(1.3f,3.7f)+Vector3.up*Scatter(1.5f,4.1f)
                      +(pos-point).normalized*1.25f)*gain;
            }
            if(c.kind==CoverKind.Pane)
            {
                for(int i=0;i<6;i++)for(int j=0;j<4;j++)
                {
                    var at=c.center+q*new Vector3((i-2.5f)*size.x/6,(j-1.5f)*size.y/4,0);
                    var r=q*Quaternion.Euler(Scatter(-9,9),Scatter(-12,12),Scatter(-14,14)+180*((i+j)%2));
                    Toss(triangle,shardPaint,at,r,new Vector3(Scatter(.21f,.45f),Scatter(.31f,.50f),.036f),Velocity(at,1.1f),.05f);
                }
                return;
            }
            if(c.stock)
            {
                // Carry the actual Quaternius mesh from each display slot into
                // physics, preserving its skin colours, scale and orientation.
                foreach(Transform item in c.stock)
                {
                    var mesh=item.GetComponent<MeshFilter>().sharedMesh;
                    Vector3 pos=item.TransformPoint(mesh.bounds.center);
                    Toss(mesh,Art.VertexPaint,pos,item.rotation,item.lossyScale,Velocity(pos,1.24f),.19f);
                }
            }
            for(int k=0;k<14;k++)
            {
                int sign=(k&1)==0?1:-1;
                float width=size.x*.42f;
                var pos=c.center+q*new Vector3(sign*width*.56f,(k/4-1.5f)*size.y*.24f,
                    k%4<2?size.z*.42f:-size.z*.42f);
                string paint=k%4==2?"FFB84E":c.stock&&k%4==0?"129E93":k%3==0?"92442A":"DC7838";
                Toss(slat,Art.Paint(paint),pos,q*Quaternion.Euler(5,0,Scatter(-6,6)),
                    new Vector3(width*Scatter(.55f,1),size.y*.165f,.069f),Velocity(pos,1),.37f);
            }
        }
    }
}
