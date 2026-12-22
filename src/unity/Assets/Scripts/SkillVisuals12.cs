using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Cast poses are snapshots. Only the feather shield follows its wearer.
        struct SkillPose12
        {
            public int id;
            public Actor owner;
            public Vector3 from,to,forward;
            public float start,life;
        }
        readonly List<SkillPose12> skillCast12=new List<SkillPose12>(6);
        MythicInspectionFX skillArt12;

        void SkillVisual12(Actor owner,int id,Vector3 from,Vector3 to,Vector3 forward,float duration)
        {
            if(duration<=0||id<85||id>89)return;
            var pose=new SkillPose12{owner=owner,id=id,from=from,to=to,forward=forward,start=clock,life=id==85?duration/.72f:duration};
            skillCast12.Add(pose);
            if(EmitFX23&&poseCount23<newPoses23.Length)newPoses23[poseCount23++]=pose;
        }

        void DrawSkill12()
        {
            if(skillCast12.Count==0||!world)return;
            if(phase!=Phase.Fight&&phase!=Phase.Paused){skillCast12.Clear();return;}
            skillArt12??=new MythicInspectionFX();
            skillArt12.Clear();
            for(int j=skillCast12.Count-1;j>=0;j--)
            {
                var cast=skillCast12[j];
                float now=clock+(Guest23?Clamp(Time.realtimeSinceStartup-lastSnapshot23,0,.04f):0);
                float age=(now-cast.start)/cast.life;
                bool guard=cast.id==89;
                if(age<0||age>=1||(guard&&!cast.owner.alive)){skillCast12.RemoveAt(j);continue;}
                skillArt12.Skill12(cast.id,cast.from,guard?cast.owner.Pos:cast.to,
                    guard?(cast.owner==hero?world.transform.forward:Facing(cast.owner)):cast.forward,age,world,fps&&cast.owner==hero);
            }
            skillArt12.RenderSkills12(world);
        }
    }

    // Share the authored dragon, whale, drums and quills with inspection, but
    // submit a separate depth-tested mesh to the world camera in metre units.
    internal sealed partial class MythicInspectionFX
    {
        internal void RenderSkills12(Camera cam)
        {
            if(vertices.Count==0)return;
            if(!mesh)
            {
                mesh=new Mesh{name="Mythic skills",indexFormat=IndexFormat.UInt32};
                mesh.MarkDynamic();
                material=new Material(Resources.Load<Shader>("Tracer")){renderQueue=3013};
            }
            mesh.Clear(false);
            mesh.SetVertices(vertices);mesh.SetColors(colors);mesh.SetTriangles(indices,0,true);
            var pass=new RenderParams(material){camera=cam,layer=0,shadowCastingMode=ShadowCastingMode.Off,
                receiveShadows=false,worldBounds=mesh.bounds};
            Graphics.RenderMesh(pass,mesh,0,Matrix4x4.identity);
        }

        void Transform12(int start,Vector3 anchor,Quaternion rotation,float scale=1)
        {
            var m=Matrix4x4.TRS(anchor,rotation,Vector3.one*scale);
            for(int i=start;i<vertices.Count;i++)vertices[i]=m.MultiplyPoint3x4(vertices[i]);
        }
        internal void Skill12(int id,Vector3 from,Vector3 to,Vector3 forward,float k,Camera cam,bool first)
        {
            if(vertices.Count>45000)return;
            int start=vertices.Count;
            var flat=new Vector3(forward.x,0,forward.z);
            var rot=flat.sqrMagnitude>.0001f?Quaternion.LookRotation(flat):Quaternion.identity;
            t=k;alpha=S(1,id==86?.89f:.78f,k);
            switch(id)
            {
                case 85:DragonRush12(Quaternion.Inverse(rot)*(from-to),k);break;
                case 86:MoonGarden12(k);break;
                case 87:Thunderclap12(k);break;
                case 88:TideBreak12(k);break;
                case 89:
                    if(first)
                    {
                        // Keep the rim of the moving ward at the edge of the
                        // view at every FOV, even at six-fold magnification.
                        float h=Tan(cam.fieldOfView*Deg2Rad*.5f);
                        Ward12(k,cam.aspect,true);
                        Transform12(start,cam.transform.position+cam.transform.forward,cam.transform.rotation,h);
                        return;
                    }
                    Ward12(k,1,false);break;
            }
            Transform12(start,to,rot);
        }

        static Vector3 Radial12(float a)=>P(Cos(a),0,Sin(a));
        void GroundRing12(Vector3 at,float radius,float stroke,int tint,float opacity=1)
        {
            int n=vertices.Count;
            Ring(Vector3.zero,radius,stroke,tint,opacity);
            Transform12(n,at,Quaternion.Euler(90,0,0));
        }

        void DragonRush12(Vector3 start,float k)
        {
            const int vermilion=0xFF361A;
            float advance=Clamp01(k/.72f);
            var lead=Mix(start,Vector3.zero,advance);
            float bloom=S(.716f,.94f,k);
            float size=S(0,.19f,k)*(1-bloom)*Min(1,advance*start.magnitude*.30f);
            for(int i=0;i<3;i++)
            {
                var prev=lead;
                for(int j=0;j<=24;j++)
                {
                    float u=j/24f;
                    float a=i*Tau/3-10*k+u*4.8f;
                    float r=(1.58f-u*.97f)*(1-.4f*u)*size;
                    var p=Mix(lead,start,.82f*u)+P(r*Cos(a),r*.59f*Sin(a))+P(0,.26f*size);
                    if(j>0)Ray(prev,p,.067f*(1-u)*size,i==0?vermilion:Gold,.85f);
                    prev=p;
                }
            }
            if(size>.003f)
            {
                int n=vertices.Count;
                t=.573f+.075f*advance;
                Dragon(P(.5f,-.14f,.57f));
                var point=lead+P(.97f-1.84f*advance,.32f+.68f*Sin(advance*PI));
                Transform12(n,point,Quaternion.Euler(0,47,-9+18*advance),size);
            }
            if(bloom<=0)return;
            Glow(Vector3.zero,3.32f*bloom,vermilion,.86f);
            Glow(Vector3.zero,1.38f*bloom,Sun);
            Ring(Vector3.zero,1.96f*bloom,.063f*(1-k),Milk);
            for(int j=0;j<21;j++)
            {
                float a=j*Tau/21+1.13f;
                float r=1.69f+.71f*Abs(Cos(j*19));
                var p=R(a)*bloom*r;
                Tri(p-R(a)*.66f,p-R(a+.25f)*.78f,p,vermilion,Sun);
                if(j%3==0)Star(p,.18f*bloom,Sun,a);
            }
        }

        void Etch12(Vector3 p,Vector3 q)
        {
            var axis=Vector3.Cross(Vector3.up,q-p).normalized;
            SeaBand(p-axis*.078f,p+axis*.078f,q-axis*.078f,q+axis*.078f,Sky,Sky,.54f);
            SeaBand(p-axis*.026f,p+axis*.026f,q-axis*.026f,q+axis*.026f,Milk,Sky,.95f);
        }
        void MoonGarden12(float k)
        {
            const int blue=0x3472EF;
            float r=4.5f*S(0,.096f,k);
            if(r<.01f)return;
            var pad=P(0,.061f);
            Oval(pad,P(r,0),P(0,0,r),blue,Sky,.14f,1.72f,64);
            GroundRing12(pad,r,.065f,blue);
            GroundRing12(pad,r-.026f,.029f,Milk);
            GroundRing12(pad,r*.79f,.02f,Sky);
            GroundRing12(pad,r*Repeat(k*3,1),.038f,Sky,1-Repeat(k*3,1));
            for(int i=0;i<6;i++)
            {
                float a=i*Tau/6;
                var axis=Radial12(a)*r;
                Etch12(pad,pad+axis*.94f);
                for(int side=-1;side<=1;side+=2)
                    Etch12(pad+axis*.46f,pad+axis*.46f+Radial12(a+side*.75f)*r*.31f);
            }
            for(int i=0;i<30;i++)
            {
                float a=i*Tau/30;
                var d=Radial12(a);
                var baseAt=pad+d*(r-.16f);
                float h=(i%5==0?1.03f:.24f+.1f*Sin(i*15.7f))*(.89f+.16f*Cos(k*15+i))*S(.04f,.15f,k);
                var tip=baseAt+P(0,h)+d*h*.19f;
                var offset=Radial12(a+PI*.5f)*(.07f+h*.12f);
                Tri(baseAt-offset,baseAt+d*.16f,tip,blue,Milk,.9f);
                Tri(baseAt+offset,baseAt+d*.16f,tip,0x19C9FB,Sky,.84f);
                float step=Repeat(k*2.36f+i*.618f,1);
                var p=pad+d*(r*(.48f+.45f*Sin(i*3.7f)))+P(.13f*Cos(i+8*k),step*1.94f);
                Jewel(p,P(0,.09f*Sin(step*PI)),.037f*Sin(step*PI),Milk,Sky);
            }
            var moon=P(0,2.44f+.16f*Sin(k*13),1.52f);
            float z=S(.025f,.14f,k)*S(.99f,.84f,k);
            Glow(moon,z*1.45f,blue,.71f);
            for(int i=0;i<32;i++)
            {
                float a=i/32f,b=(i+1)/32f;
                var p=moon+R(.42f+4.26f*a)*(.69f*z);
                var q=moon+R(.42f+4.26f*b)*(.69f*z);
                var u=p+P(.29f,-.32f)*Sin(a*PI)*z;
                var v=q+P(.29f,-.32f)*Sin(b*PI)*z;
                SeaBand(p,q,u,v,Milk,0x48D5FF,1);
            }
            Star(moon+R(.42f)*.69f*z,.18f*z,Milk,k*5);
        }

        void Thunderclap12(float k)
        {
            const int violet=0x9343FF;
            float hit=S(0,.19f,k);
            float arc=S(.83f,.32f,k);
            if(MelakaRoute13.Active){
                float wet=MelakaRoute13.Rain;
                if(wet>.15f&&k<.78f){
                    for(int i=0;i<6;i++){
                        var tip=R(i*PI/3+.19f*Floor(10*k))*(2.2f+wet)*hit;
                        Thunder(P(0,1.25f,0),tip,.063f*arc*wet);
                        Glow(tip,.49f*arc,Sky,.86f*wet);
                    }
                    GroundRing12(Vector3.zero,hit*(1.3f+2.8f*k),.055f,Sky,wet*arc);
                }
            }
            Glow(Vector3.zero,1.54f*hit,violet,.92f*arc);
            for(int j=-1;j<=1;j++)
            {
                var prev=Vector3.zero;
                for(int i=1;i<=18;i++)
                {
                    float u=i/18f;
                    var p=P(j*1.68f*u+.39f*Sin(i*87+j*7+Floor(8*k)),u*7.8f,.17f*Cos(48*i));
                    if(i%5==2)Thunder(p,p+P(.87f*Sin(i*57+j),-.69f),.035f*arc);
                    Ray(prev,p,(j==0?.115f:.042f)*arc,j==0?violet:Sky,.94f);
                    prev=p;
                }
            }
            float spread=1-Pow(1-k,3);
            for(int i=0;i<3;i++)
            {
                float a=(i*2+1)*PI/3+k*1.35f;
                var p=R(a)*1.28f*spread;
                Kettle(p,.255f*hit,Sin(a)*.55f,a+k*5,1-k);
                if(k<.71f)Thunder(p,p-R(a)*1.12f*spread,.034f*arc);
                Ring(Vector3.zero,spread*1.28f,.039f,violet,.72f,a+.22f,1.65f);
                Ring(Vector3.zero,spread*1.34f,.018f,Milk,1,a+.22f,1.65f);
            }
            Star(Vector3.zero,.72f*arc,Sun,k);
            Scatter(Vector3.zero,k,Sun,18,2.61f,.86f);
        }

        void TideBreak12(float k)
        {
            float r=6*(1-Pow(1-k,1.7f));
            float height=Sin(k*PI);
            var pad=P(0,.08f);
            GroundRing12(pad,r,.082f,Foam);
            GroundRing12(pad,r*.86f,.042f,Sky);
            for(int j=0;j<72;j++)
            {
                float a=j*Tau/72,b=(j+1)*Tau/72;
                Vector3 Crest(float h)=>Radial12(h)*(r+.18f*height)+P(0,(.85f+.18f*Cos(7*h+8*k)+.15f*Sin(13*h))*height);
                var p=Crest(a);var q=Crest(b);
                SeaBand(pad+Radial12(a)*r,pad+Radial12(b)*r,p,q,Lagoon,Tide,.64f);
                SeaBand(p,q,p+P(0,.12f*height),q+P(0,.12f*height),Sky,Milk,.91f);
                if(j%2==0)Bubble(p+P(.22f*Sin(j),(.25f+.49f*Abs(Sin(j*13)))*height),.093f*height);
            }
            // The whale leaps across the far crest instead of across the lens.
            if(k<.11f)return;
            int n=vertices.Count;
            t=.519f+.255f*InverseLerp(.11f,.99f,k);
            Whale(P(0,.75f));
            Transform12(n,P(0,.17f,Max(3.55f,r-.37f)),Quaternion.identity,1.21f);
        }

        void Ward12(float k,float span,bool first)
        {
            float open=S(0,.09f,k)*S(1,.91f,k);
            if(!first)
            {
                GroundRing12(P(0,.08f),1.11f*open,.039f,Tide,.9f);
                GroundRing12(P(0,.14f),1.18f*open,.015f,Sun,.86f);
            }
            for(int side=-1;side<=1;side+=2)
            {
                int count=first?5:8;
                for(int j=0;j<count;j++)
                {
                    float u=j/(count-1f),swirl=k*14+u*4;
                    float pulse=.5f+.5f*Sin(swirl);
                    Vector3 root,axis;
                    if(first)
                    {
                        // Keep the outer edge in frame and the crosshair clear.
                        root=P(side*(span+.15f),-.71f+.29f*u);
                        axis=P(-side*(.51f-.17f*u),.087f+.91f*u)*open;
                        alpha=.47f+.24f*pulse;
                    }
                    else
                    {
                        root=P(side*.31f,.53f,-.11f);
                        axis=P(side*(1.21f-.83f*u*u),-.26f+1.94f*u,.48f*Sin(swirl*.59f))*open;
                        alpha=.73f+.16f*pulse;
                    }
                    Quill(root,axis,open*(first?.066f:.128f),side*open*(.18f+.14f*pulse),
                        open*Pow(pulse,9)*.63f,Sin(swirl)*.21f);
                }
            }
        }
    }
}
