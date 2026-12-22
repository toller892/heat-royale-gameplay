using UnityEngine;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        // Dimensions are in the UBC mesh's bind axes. Follow the animated
        // skull, including head tilt, stride, flinches and each outfit's scale.
        Vector3 SkullOffset=>new Vector3(0,.095f,look==1?.009f:.013f);
        internal Vector3 SkullCenter=>bones[0].TransformPoint(Quaternion.Inverse(rest[0])*SkullOffset);

        internal bool SkullHit(Ray ray,out float distance)
        {
            var head=bones[0];
            Vector3 invRadii=new Vector3(1/.086f,1/.113f,1/.102f);
            var p=Vector3.Scale(rest[0]*head.InverseTransformPoint(ray.origin)-SkullOffset,invRadii);
            var d=Vector3.Scale(rest[0]*head.InverseTransformVector(ray.direction),invRadii);
            float a=d.sqrMagnitude;
            float t=-Vector3.Dot(p,d)/a;
            float rem=1-(p+t*d).sqrMagnitude;
            distance=rem>0?t-Mathf.Sqrt(rem/a):0;
            return distance>0;
        }
    }

    public sealed partial class Showdown
    {
        // A capsule is intentionally generous for ordinary body hits. Use
        // the real animated head for precision and let it peek over the capsule.
        bool PrecisionHit(Ray ray,float limit,ref Actor target,ref Vector3 end,Actor shooter=null)
        {
            float nearest=limit;
            Actor head=null;
            foreach(var runner in team)
            {
                if(runner==(shooter??hero)||!runner.alive||(target!=null&&runner!=target))continue;
                var to=runner.Eye-ray.origin;
                float t=Vector3.Dot(to,ray.direction);
                if(t<0||t>nearest+.85f||(to-ray.direction*t).sqrMagnitude>1)continue;
                if(!runner.model.ImpactRig.SkullHit(ray,out float depth)||depth>=nearest)continue;
                if(Physics.Linecast(ray.origin,ray.GetPoint(depth),Arena))continue;
                nearest=depth;head=runner;
            }
            if(head==null)return false;
            target=head;end=ray.GetPoint(nearest);
            return true;
        }

        enum Cue { Body, Precision, KO }
        Cue impactCue;
        Color ImpactColor=>impactCue==Cue.KO?coral:impactCue==Cue.Precision?aqua:gold;
        float cueAt,slowLeft,slowSpan,shake,shakeAge;
        Quaternion clearView;
        struct Bearing {internal float yaw,until;}
        readonly Bearing[] incoming=new Bearing[4];
        Texture2D damageArc;

        void ResetImpacts()
        {
            cueAt=-1;mark=slowLeft=shake=shakeAge=hitYaw=0;
            impactCue=Cue.Body;
            System.Array.Clear(incoming,0,incoming.Length);
        }

        void ConfirmImpact(Cue cue)
        {
            // One burst can hit several targets. Keep the strongest cue.
            if(clock-cueAt<.066f&&(int)cue<=(int)impactCue)return;
            cueAt=clock;impactCue=cue;
            mark=cue==Cue.KO?.255f:cue==Cue.Precision?.195f:.14f;
            fx.Confirm((int)cue,hero.Eye);
        }

        void KnockoutImpact(Actor victim,Actor by)
        {
            bool ours=by==hero&&victim!=hero;
            bool final=victim==hero||left<=1;
            if(ours)ConfirmImpact(Cue.KO);
            if(!ours&&!final)return;
            PunchCamera(final?.87f:.44f);
            if(slowLeft<=0||final)slowSpan=slowLeft=final?.285f:.15f;
        }

        // Simulation-only easing. Never change global time, UI input,
        // audio pitch or mouse sensitivity. Pausing freezes the envelope.
        float ImpactTime(float dt)
        {
            if(slowLeft<=0||(phase!=Phase.Fight&&phase!=Phase.Over))return dt;
            float f=1-slowLeft/slowSpan;
            slowLeft=Mathf.Max(0,slowLeft-dt);
            return dt*Mathf.SmoothStep(.36f,1,f);
        }

        void BlastImpact(Vector3 center)
        {
            float proximity=1-Vector3.Distance(center,hero.Eye)/12f;
            if(proximity>0)PunchCamera(.92f*proximity*proximity);
        }
        void PunchCamera(float magnitude)
        {
            shake=Mathf.Min(1f,shake*Mathf.Exp(-shakeAge*18)+magnitude);
            shakeAge=0;
        }

        // CameraPose already computed the unshaken line of fire.
        void ApplyImpactShake()
        {
            clearView=world.transform.rotation;
            if(shake>0&&!InScope)ShakeView();
        }
        void ShakeView()
        {
            float t=shakeAge;
            float a=shake*Mathf.Exp(-t*17)*(fps?.66f:1)*(1-.6f*zoom);
            world.transform.rotation=clearView*Quaternion.Euler(
                -a*Mathf.Cos(t*68),.66f*a*Mathf.Sin(t*85),.77f*a*Mathf.Cos(t*45));
        }
        void TickImpacts(float dt)
        {
            if(shake<=0)return;
            shakeAge+=dt;
            if(shakeAge>.25f)shake=0;
            if(phase==Phase.Over)ShakeView();
        }

        void IncomingImpact(Actor source,Vector3 impulse,float power)
        {
            PunchCamera(Mathf.Lerp(.15f,.48f,Mathf.Clamp01(power/25)));
            // Blast impulses point out from the actual detonation, which
            // need not coincide with the shooter's current position.
            var d=impulse.sqrMagnitude>.0001f?-impulse:source==null?Vector3.zero:source.Pos-hero.Pos;
            if(d.x*d.x+d.z*d.z<.0001f)return;
            hitYaw=Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg;
            int slot=0;
            for(int i=0;i<incoming.Length;i++)
            {
                if(incoming[i].until>clock&&Mathf.Abs(Mathf.DeltaAngle(incoming[i].yaw,hitYaw))<29)
                {slot=i;break;}
                if(incoming[i].until<incoming[slot].until)slot=i;
            }
            incoming[slot]=new Bearing {yaw=hitYaw,until=clock+.68f};
        }

        // Two-times supersampled crescent. Red rim, warm ivory highlight,
        // dark keyline and a small radial point remain visible against sky.
        Texture2D DamageArc()
        {
            const int w=304,h=104;
            var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
            var pixels=new Color32[w*h];
            for(int j=0;j<h;j++)for(int i=0;i<w;i++)
            {
                float x=(i-w*.5f)*.5f,y=128-(h-j)*.5f;
                float r=Mathf.Sqrt(x*x+y*y);
                float taper=Mathf.Clamp01(1-Mathf.Abs(Mathf.Atan2(x,y))/.683f);
                if(taper<=0)continue;
                float outer=112+8*Mathf.Clamp01(1-Mathf.Abs(x)/8);
                float inner=112-10*taper;
                float edge=Mathf.Min(outer-r,r-inner);
                Color c=edge<0?ink:edge<1.7f&&r<112?snow:coral;
                c.a=Mathf.Clamp01(edge+1.4f)*Mathf.Clamp01(taper*5);
                pixels[j*w+i]=c;
            }
            tex.wrapMode=TextureWrapMode.Clamp;tex.SetPixels32(pixels);tex.Apply(false,true);
            return tex;
        }
        void DrawImpact(float cx,float cy)
        {
            if(Event.current.type!=EventType.Repaint)return;
            var matrix=GUI.matrix;var tint=GUI.color;
            foreach(var bearing in incoming)
            {
                float remaining=bearing.until-clock;
                if(remaining<=0)continue;
                if(!damageArc)damageArc=DamageArc();
                Around(cx,cy,bearing.yaw-yaw);
                GUI.color=Op(Color.white,Mathf.SmoothStep(0,1,remaining/.45f));
                GUI.DrawTexture(new Rect(cx-76,cy-128,152,52),damageArc);
                GUI.matrix=matrix;
            }
            GUI.color=tint;
        }
    }
}
