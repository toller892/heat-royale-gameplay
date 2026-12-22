using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static HeatRoyale.Motif10;

namespace HeatRoyale
{
    // This small mesh lives in the weapon's coordinate system. No gameplay
    // projectile, impact marker or collision body is attached to the player.
    internal sealed partial class HeldMotifs10
    {
        readonly List<Mesh> slices=new List<Mesh>();
        readonly List<Vector3> pos=new List<Vector3>(4096);
        readonly List<Color32> colors=new List<Color32>(4096);
        readonly List<int> triangles=new List<int>(8192);
        Material material;
        int frame=-1,slot;
        internal int rendered10, sigil10;
        internal float observed10;
        const float Tau=2*PI;
        Vector3 X,Y,Z;
        Color ink,tip;
        float intensity;
        internal void Dispose()
        {
            foreach(var m in slices)if(m)Object.Destroy(m);
            if(material)Object.Destroy(material);
            slices.Clear();
        }
        void Vertex(Vector3 p,Color c,float a)
        {
            pos.Add(p);c.a=Clamp01(a*intensity);colors.Add(c);
        }
        void Strip(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color col,float alpha,float fade=1)
        {
            int i=pos.Count;
            Vertex(a,col,alpha);Vertex(b,col,alpha);Vertex(c,col,alpha*fade);Vertex(d,col,alpha*fade);
            triangles.Add(i);triangles.Add(i+1);triangles.Add(i+2);
            triangles.Add(i+2);triangles.Add(i+1);triangles.Add(i+3);
        }
        void Ray(Vector3 a,Vector3 b,float w,Color tint,float alpha=1)
        {
            var axis=Vector3.Cross(b-a,Z).normalized*w;
            Strip(a-axis*2.35f,a+axis*2.35f,b-axis*2.35f,b+axis*2.35f,tint,alpha*.23f);
            Strip(a-axis,a+axis,b-axis,b+axis,tint,alpha);
            axis*=.33f;
            Strip(a-axis,a+axis,b-axis,b+axis,Color.white,alpha*.84f);
        }
        Vector3 V(float x,float y)=>x*X+y*Y;
        Vector3 D(float a)=>V(Cos(a),Sin(a));
        void Halo(Vector3 p,float radius,float w,Color col,float alpha=1,float arc=Tau,float angle=0,int cuts=19)
        {
            var u=D(angle);
            for(int j=1;j<=cuts;j++)
            {
                var v=D(angle+arc*j/cuts);
                Strip(p+u*(radius-w),p+u*(radius+w),p+v*(radius-w),p+v*(radius+w),col,alpha);
                u=v;
            }
        }
        void Star(Vector3 p,float size,float a,Color col,float alpha=1)
        {
            var u=D(a)*size;var v=D(a+PI*.5f)*size;
            Strip(p-u,p+v*.29f,p-v*.29f,p+u,col,alpha);
            Strip(p-v,p-u*.26f,p+u*.26f,p+v,col,alpha);
            Strip(p-v*.45f,p-u*.16f,p+u*.16f,p+v*.45f,Color.white,alpha);
        }
        void Present(Camera cam,Transform item)
        {
            if(pos.Count==0)return;
            if(!material)material=new Material(Resources.Load<Shader>("Tracer")){renderQueue=3020};
            if(frame!=Time.frameCount){frame=Time.frameCount;slot=0;}
            if(slot==slices.Count)
            {
                var m=new Mesh{name="Held ornament"};m.MarkDynamic();slices.Add(m);
            }
            Mesh mesh=slices[slot++];mesh.Clear(false);
            mesh.SetVertices(pos);mesh.SetColors(colors);mesh.SetTriangles(triangles,0,true);
            var pass=new RenderParams(material){camera=cam,layer=item.gameObject.layer,
                shadowCastingMode=ShadowCastingMode.Off,receiveShadows=false};
            Graphics.RenderMesh(pass,mesh,0,item.localToWorldMatrix);
        }
        static float Ease(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        internal void Draw(int id,int rank,float time,float inspect,float ads,Camera cam,Transform item,bool pov,bool distant=false,Vector3? contact=null)
        {
            if(!item||!item.gameObject.activeInHierarchy||!cam||!cam.enabled)return;
            var form=ArsenalArt.Shape(id,rank);var box=form.mesh.bounds;
            var prof=InspectCatalog.Get(id);
            bool tossing=Arsenal.IsThrow(id),review=inspect>=0,myth=rank==6;
            if(!review&&rank<5)return;
            var origin=item.TransformPoint(box.center);
            var view=cam.transform.InverseTransformPoint(origin);
            if(view.z<.08f||Abs(view.x)>view.z*2.4f||Abs(view.y)>view.z*1.6f)return;
            var axis=Quaternion.Inverse(item.rotation)*cam.transform.rotation;
            X=axis*Vector3.right;Y=axis*Vector3.up;Z=axis*Vector3.forward;
            pos.Clear();colors.Clear();triangles.Clear();
            float s=item.lossyScale.z;
            float reveal=review?Ease(.06f,.24f,inspect)*Ease(.975f,.81f,inspect):0;
            bool stage=review&&reveal>.001f;
            float cycle=review?inspect*prof.beat:time*(.3f+.059f*prof.beat);
            float a=Tau*cycle*prof.spin;
            ink=ArsenalFX.Swatch(id);tip=prof.trim;
            float circ=tossing?Max(box.extents.x,box.extents.y):Clamp(box.extents.x,.085f,.25f);
            float begin=tossing?box.min.z:Lerp(box.min.z,form.tip.z,.17f);
            float finish=tossing?box.max.z:Lerp(box.min.z,form.tip.z,.89f);
            var axisCenter=new Vector3(0,tossing?box.center.y:.032f,(begin+finish)*.5f);
            float localShow=stage?reveal:0;
            intensity=(distant?.68f:1)*(1-.83f*ads);
            if(prof.motif==Motif10.Laurel)
                HaloFeathers21(a,cycle,reveal,distant);
            else if(prof.motif==Orrery)
                SolarDial20(a,cycle,reveal,distant);
            else if(prof.motif==Keris)
                TideInlay19(a,cycle,reveal,distant);
            else if(rank>=5)
            {
                // A tiny moving three-dimensional charm below the sight line.
                // Only sample the living middle of its clip, never the dissolve.
                float partialClip=.44f+.175f*Sin(a*.44f);
                // The tiny projector is fastened to the top rail, outboard of
                // the reticle. The tether distinguishes it from the hit decal.
                var stud=tossing?box.center+Y*circ*.72f:
                    new Vector3(-circ*.66f,box.max.y*.74f,Lerp(begin,finish,.27f));
                float size=(myth?.215f:.174f)*(1-.96f*ads)*(1-localShow);
                // A separate local path for each line of weapons. For example,
                // the koi swim in an eight while the lanterns bob on their wick.
                float wave=Sin(a*.68f);
                var motion=prof.motif switch{
                    Motif10.Fish=>V(.088f*wave,.047f*Sin(a*1.36f)),
                    Motif10.Dragon=>V(.068f*Sin(a),.034f*Sin(a*2))+Vector3.forward*.12f*Cos(a),
                    Motif10.Thunder=>V(.012f*Cos(a*4),.018f*Max(0,Sin(a*3))),
                    Motif10.Whale=>V(.095f*wave,.065f*(1-wave*wave)),
                    Motif10.Peacock=>V(.041f*Sin(a*.42f),.064f*Abs(Cos(a*.7f))),
                    Motif10.Arrow=>V(.098f*Sin(a*.48f),.026f*Cos(a*.48f)),
                    Motif10.Lantern=>V(.032f*Cos(a*.52f),.056f*Sin(a*.52f)),
                    Motif10.Bounce or Motif10.Spring=>V(.086f*wave,.078f*Abs(Sin(3*a))),
                    Motif10.Drum or Motif10.Bell=>V(.024f*wave,.048f*Pow(Abs(Cos(a)),6)),
                    Motif10.Solar or Motif10.Disc or Motif10.Clock=>D(a*.6f)*.037f,
                    Motif10.Wing or Motif10.Kite=>V(.077f*wave,.044f*Cos(2*a)),
                    _=>V(.026f*Sin(a*.78f),.02f*Cos(a*.7f))+Vector3.forward*(.026f+.007f*prof.accent)*wave
                };
                Vector3 at=stud+motion*(1-ads)+Y*(.83f*size)-Z*.047f;
                if(size>.018f)
                {
                    Star(stud,.024f,a,tip,.98f);
                    Ray(stud,at,.0022f,tip,.67f);
                    if(myth&&!distant&&ads<.65f)
                    {
                        for(int i=0;i<6;i++)
                        {
                            float t=i/6f;
                            if(id==87)
                            {
                                var lightning=Vector3.Lerp(stud,at,t);
                                var bolt=Vector3.Lerp(stud,at,t+1/6f);
                                float seed=Floor(cycle*14);
                                Ray(lightning+X*(.033f*Sin(seed+i*13)*Sin(t*PI)),bolt+X*(.033f*Sin(seed+(i+1)*13)*Sin((t+1/6f)*PI)),.005f,tip,.98f);
                            }
                            if(id==89)
                            {
                                float b=(t-.41667f)*(1.45f+.7f*Cos(a*.78f));
                                var feather=at+V(Sin(b),Cos(b))*size*.52f;
                                Ray(at,feather,.0021f,tip,.45f);
                                Halo(feather,.014f,.006f,tip,.84f,Tau,0,11);
                            }
                        }
                    }
                    var cone=X*size*.296f;
                    Strip(stud,stud,at-cone,at+cone,ink,.41f,.02f);
                    ArsenalArt.Project(id,partialClip,cam,item.TransformPoint(at),size*s,
                        cam.transform.rotation*Quaternion.Euler(8*Cos(a),21*Sin(a*.45f),4*Cos(a)),item.gameObject.layer);
                }
                if(!distant||view.z<11)
                    RailFX(id,prof,axisCenter,circ,begin,finish,a,cycle,1-localShow*.79f);
            }
            if(stage&&!myth&&contact.HasValue)
            {
                // Stay on the piece handled by the player. Never draw a second
                // floating copy of its badge high above the character.
                var point=item.InverseTransformPoint(contact.Value);
                float power=Ease(.134f,.27f,inspect)*Ease(.877f,.737f,inspect);
                float radius=(tossing?circ*1.24f:.142f)*(pov?1:1.04f);
                intensity=power*(.36f+rank*.119f);
                if(power>.001f)
                {
                    Constellation(prof,point,radius,a,cycle,rank);
                    if(rank>=3)
                    {
                        float beat=Ease(.308f,.47f,inspect)*Ease(.748f,.63f,inspect);
                        intensity*=beat;
                        if(beat>.001f)HandSpark11(id,point,radius,inspect,prof,rank);
                    }
                }
            }
            if(!distant){rendered10=pos.Count;sigil10=id;observed10=a;}
            Present(cam,item);
        }
        void RailFX(int id,InspectProfile p,Vector3 pivot,float r,float start,float end,float a,float cycle,float strength)
        {
            float old=intensity;
            intensity*=strength;
            float length=end-start;
            int n=Min(p.accent,9);
            Vector3 Point(float f,float angle,float rr)=>new Vector3(0,pivot.y,start+length*f)+
                new Vector3(Cos(angle),Sin(angle),0)*rr;
            int strands=id==85?2:id==88?3:p.motif==Twist||p.motif==Rails||p.motif==Fish?2:1;
            for(int k=0;k<strands;k++)
            {
                var last=Vector3.zero;
                for(int j=0;j<=23;j++)
                {
                    float f=j/23f;float offset=k*Tau/strands;
                    float phase=offset+f*Tau*(p.move==2?2:1)+a;
                    float z=Repeat(f+cycle*.54f,1);
                    float w=Sin(PI*f);
                    if(p.motif==Rails||p.motif==Arrow||p.motif==Sprint)phase=offset+2.26f+.08f*Sin(a);
                    if(p.motif==Thunder)phase=2.08f+.45f*Sin(j*31.45f+Floor(cycle*15)*1.77f);
                    if(p.motif==Fish)phase=offset+a*.41f+Sin(f*Tau+a);
                    var pt=Point(f,phase,r+.028f+.023f*Sin(phase+f*4));
                    if(j>0)Ray(last,pt,(.0023f+.0038f*z)*(id>=85?1.39f:1),k==1?tip:ink,w*(.33f+.63f*z*z));
                    last=pt;
                }
            }
            for(int i=0;i<n;i++)
            {
                float f=Repeat(i/(float)n+cycle*.42f,1);
                float ang=a*.5f+i*2.4f;
                var pt=Point(f,1.98f+.68f*Sin(ang),r+.062f);
                float opacity=Sin(PI*f);
                float u=.023f+.018f*opacity;
                var col=i%2==0?tip:ink;
                switch(p.motif)
                {
                    case Bubble:case Whale:case Orb:case Jelly:case Fall:
                        pt+=Y*(f*.072f);
                        Halo(pt,u*.68f,.0036f,col,opacity,Tau,0,11);Star(pt+V(-u*.36f,u*.41f),u*.33f,a,Color.white,opacity);break;
                    case Dragon:case Chili:case Steam:case Veil:
                        pt+=Y*(f*.088f);
                        Strip(pt-X*u*.63f,pt-Y*u,pt+Y*(1.8f*u)+X*u*.46f,pt+X*u*.52f,col,opacity,.43f);
                        Star(pt,u*.7f,0,tip,opacity);break;
                    case Arrow:case Frost:case Fracture:
                        for(int j=0;j<3;j++)Ray(pt-D(ang+PI*j/3)*u,pt+D(ang+PI*j/3)*u,.0026f,tip,opacity);break;
                    case Peacock:
                        pt+=V(.01f,.045f*Sin(f*PI));
                        Ray(pt-Y*.05f,pt,.0039f,tip,opacity);Halo(pt,u*.62f,u*.32f,ink,opacity,Tau,0,12);
                        Halo(pt,u*.38f,u*.23f,tip,opacity,Tau,0,10);break;
                    case Notes:case Tickets:case Tile:case Confetti:case Step:case Press:
                        var h=D(ang)*u*.4f;var v=D(ang+1.57f)*u*.66f;
                        Strip(pt-h-v,pt+h-v,pt-h+v,pt+h+v,col,opacity);break;
                    default: Star(pt,u,ang,col,opacity);break;
                }
            }
            intensity=old;
        }
        void HandSpark11(int id,Vector3 center,float scale,float t,InspectProfile profile,int grade)
        {
            int n=grade==5?profile.accent+6:grade;
            float u=InverseLerp(.301f,.752f,t);
            var motif=profile.motif;
            // Each trail has a head, an articulated tail and a different route.
            // Draw in the frame of the handled piece, including the throwables.
            for(int i=0;i<n;i++)
            {
                float q=i/(float)n;
                float phase=Repeat(u*1.29f+q,1);
                var col=(i&1)==0?tip:ink;
                float k=Sin(phase*PI);
                float theta=q*Tau+profile.spin*phase*2.1f;
                Vector3 curve(float f)
                {
                    float h=theta+f*profile.spin;
                    if(motif is Fish or Pair or Wing or Prowl or Dive)
                        return center+V(2.3f*Sin(h),1.27f*Sin(h*2))*scale+Z*(.069f*Cos(h));
                    if(motif is Bubble or Notes or Steam or Lantern or Fall or Jelly or Veil)
                        return center+V(1.54f*Sin(h*4.1f),.58f+2.15f*f)*scale+Z*(.076f*Cos(h));
                    if(motif is Tickets or Tile or Press or Rails or Sprint or Tram or Disc)
                        return center+V((2*f-1)*2.8f,1.18f*Cos(i*13)+.56f*Sin(PI*f))*scale;
                    return center+D(h)*(scale*(1.13f+1.41f*f))+Z*(.081f*Sin(h));
                }
                Vector3 head=curve(phase);
                if(motif is Fish or Pair)
                {
                    var dir=(head-curve(phase-.057f)).normalized;
                    var side=Vector3.Cross(dir,Z).normalized;
                    var tail=head-dir*(scale*.34f);
                    var span=side*(scale*k*.103f);
                    Strip(head+span,head-span,head+dir*scale*.18f,head+dir*scale*.18f,col,k);
                    Strip(head+span,head-span,tail,tail,col,k);
                    Strip(tail,tail,tail+span-dir*scale*.13f,tail-span-dir*scale*.13f,tip,k,.42f);
                }
                else if(motif is Bubble or Jelly or Steam)
                    Halo(head,scale*.118f*k,scale*.012f,col,k);
                else if(motif==Lantern)
                {
                    var width=X*(scale*k*.092f);
                    var d=Y*(scale*k*.15f);
                    Strip(head-d-width,head-d+width,head+d-width,head+d+width,col,k,.7f);
                    Ray(head-width,head+width,.003f,Color.white,k);
                }
                else if(motif==Notes||motif==Disc)
                {
                    Halo(head,scale*.082f*k,scale*.03f,col,k);
                    Ray(head+X*(scale*.07f),head+V(.07f,.26f)*scale,.0025f,col,k);
                }
                else Star(head,scale*(.047f+.111f*k),theta,col,k);
                if(grade==5&&motif!=Lantern)
                {
                    var last=head;
                    for(int j=1;j<=5;j++)
                    {
                        var pt=curve(phase-j*.017f);
                        Ray(pt,last,scale*(6-j)*.0029f,col,(6-j)*.094f*k);last=pt;
                    }
                }
            }
        }
        void Constellation(InspectProfile p,Vector3 c,float r,float a,float cycle,int grade)
        {
            // Each form has a different trajectory around its animated subject.
            int count=p.accent;
            float power=.41f+.11f*grade;
            float q=.5f+.5f*Sin(a);
            var m=p.motif;
            for(int i=0;i<count;i++)
            {
                float u=i/(float)count,b=Tau*u+a,w=Repeat(cycle+u,1),travel=2*w-1;
                float pulse=Sin(w*PI);
                var d=D(b);var tint=i%2==0?tip:ink;
                var z=c+d*(1.12f*r);
                var radial=D(Tau*u+PI*.5f+a*.08f);
                float side=i%2==0?1:-1;
                float width=r*.016f;
                switch(m)
                {
                    case Rails:case Sprint:case Tram:case Skewer:
                        z=c+V(side*(1.04f+.11f*Sin(i*3)),travel*1.36f)*r;
                        Ray(z,z-Y*(r*.58f),width*1.5f,tint,pulse);
                        Star(z,.12f*r,b,tip,pulse);break;
                    case Fan:case Wing:case Petal:case Dive:
                        float turn=(u-.5f+.5f/count)*(m==Petal?Tau:2.53f)+(.5f-q)*.37f;
                        var vane=D(PI*.5f+turn);
                        z=c+vane*r*(1.09f+q*.23f);
                        Ray(c+vane*.79f*r,z,width*.8f,tint);
                        var axis=D(turn)*.071f*r;
                        Strip(z-axis,z+axis,z+vane*r*.31f,z+vane*r*.31f,tint,.94f,.34f);break;
                    case Prowl:case Bite:case Step:
                        z=c+V(side*(1.56f-q*.65f),.88f*(u-.23f))*r;
                        Ray(z+V(.17f*side,.21f)*r,z,width*1.6f,tint);
                        Ray(z,z+V(.03f*side,-.24f)*r,width,tint);break;
                    case Steam:case Veil:case Pulse:case Jelly:case Thread:
                        for(int j=0;j<=11;j++)
                        {
                            float f=j/11f;
                            var pt=c+V(side*(1+.26f*u+.11f*Sin(a+6*f+i)),(2*f-1)*.78f)*r;
                            if(j>0)Ray(z,pt,width,tint,Sin(f*PI)*.79f);z=pt;
                        }
                        break;
                    case Bubble:case Orb:case Fall:case Pop:case Lantern:case Chili:
                        z=c+V(side*(.87f+.34f*Sin(a*.5f+i)),(m==Fall?-1:1)*travel*1.23f)*r;
                        if(m==Bubble||m==Orb)Halo(z,r*(.058f+.097f*w),width,tint,pulse,Tau,0,11);
                        else Star(z,r*(.15f+.044f*q),b,tint,pulse);
                        if(m==Lantern)Ray(z,z-Y*r*.29f,width,tip,pulse);break;
                    case Notes:case Bell:
                        z=c+V(side*1.14f,travel*1.01f)*r;
                        if(m==Notes)
                        {
                            Halo(z,r*.072f,r*.068f,tint,pulse,Tau,0,9);
                            Ray(z+X*.104f*r,z+V(.104f,.31f)*r,width*1.6f,tint,pulse);
                        }
                        else Halo(c+X*.44f*side*r,(.52f+w*.63f)*r,width*2,tip,pulse,1.56f,PI*(i-.25f));
                        break;
                    case Shock:case Drum:case Siren:case Disc:case Solar:
                        Halo(c,(.79f+w*.68f)*r,width*1.12f,tint,pulse,.76f+3f/count,b,12);
                        if(m==Solar)Ray(z,z+d*r*(.21f+.15f*q),width,tip);break;
                    case Clock:case Radar:case Iris:case Frost:case Fracture:case Thorn:
                        z=c+radial*(1.13f*r);
                        var arm=radial*(.28f*r);
                        Ray(z-arm*.5f,z+arm*.5f,width*1.42f,tint);
                        if(m==Fracture||m==Frost)
                            for(int j=0;j<3;j++)Ray(z+D(j*PI/3)*.14f*r,z-D(j*PI/3)*.14f*r,width,tip);
                        else if(i==0)Ray(c+d*.71f*r,c+d*1.36f*r,width*2,tip);break;
                    case Kite:case Tile:case Tickets:case Confetti:case Press:
                        float angle=m==Tile?PI*.25f:b;
                        var x=D(angle)*r*.093f;var y=D(angle+PI*.5f)*r*(m==Tile?.093f:.141f);
                        z=c+radial*r*(1.09f+.21f*Sin(a+i));
                        Strip(z-y-x,z-y+x,z+y-x,z+y+x,tint,.94f,.52f);
                        if(m==Kite)Ray(c,z,width*.44f,tint,.54f);break;
                    case Reel:case Twist:case Drill:case Loop:case Moon:case Spiral:case Pair:case Fish:
                        z=c+d*r*(.97f+.19f*Sin(2*b));
                        Halo(c,(1.05f+.13f*Sin(a+i))*r,width*1.68f,tint,.93f,2.61f/count,b);
                        if(m==Fish||m==Pair)
                        {
                            var v=D(b+PI*.5f);var tail=z-v*r*.32f;
                            Strip(z-d*.105f*r,z+d*.105f*r,tail,tail,tint,1);
                            Strip(tail,tail,tail-v*r*.14f+d*.13f*r,tail-v*r*.14f-d*.13f*r,tip,1);
                        }
                        else Star(z,r*.098f,b,tip);break;
                    case Bounce:case Spring:case Bank:
                        z=c+V(2.05f*travel,.79f+Abs(Sin(w*PI*3))*.52f)*r;
                        Halo(z,.087f*r,.078f*r,tint,pulse,Tau,0,12);
                        Ray(z,z-X*(r*.35f),width*.88f,tint,pulse);break;
                    default:Star(z,r*.107f,b,tint);break;
                }
            }
        }
    }
}
