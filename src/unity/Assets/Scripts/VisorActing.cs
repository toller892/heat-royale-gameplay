using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    // Pose the actual lamp and lens geometry in the plane of the original
    // recessed bezel. Values in the optical recipes are in millimetres.
    internal sealed class VisorActing : MonoBehaviour
    {
        internal enum Detail { Lid,Iris,Spark,Brow,Reflection,Dial }
        internal struct Patch
        {
            public Detail kind;
            public int side,first,end;
            public float x,y,d,rx,ry;
            public Vector2[] profile;
        }
        struct Eye
        {
            public float x,y,width,height,rise,arch,irisX,irisY,dilate,glint;
        }

        int slot;
        RivalVisor.Design design;
        MeshFilter lens;
        Mesh live;
        FaceBeat last;
        Vector3[] points;
        Color32[] dye;
        Color32 lamp,accent,current;

        internal static VisorActing Create(Transform root,Transform[] bones,int slot)
        {
            var node=bones[0].Find("Optical face");
            if(!node)return null;
            var acting=node.gameObject.AddComponent<VisorActing>();
            acting.slot=slot;
            acting.design=RivalVisor.Original(slot);
            acting.lens=node.GetComponent<MeshFilter>();
            acting.Apply(default);
            return acting;
        }

        // An off-camera fighter may be posed immediately before activation.
        void OnEnable()
        {
            if(design!=null)Apply(last);
        }

        void OnDestroy()
        {
            if(live)Destroy(live);
        }

        internal void Apply(in FaceBeat f)
        {
            last=f;
            if(!isActiveAndEnabled)return;
            // Reserve a private copy only for performers actually put on stage.
            // Lobby, podium and opponent instances may all be visible in one frame.
            if(!live)
            {
                live=Instantiate(design.source);
                live.MarkDynamic();
                points=(Vector3[])design.rest.Clone();
                lens.sharedMesh=live;
                dye=live.colors32;
                foreach(var patch in design.patches)
                {
                    if(patch.kind==Detail.Lid)lamp=current=dye[patch.first];
                    else if(patch.kind==Detail.Iris)accent=dye[patch.first];
                }
            }
            Illuminate(f);
            Eye left=Pose(-1,f),right=Pose(1,f);
            foreach(var patch in design.patches)
            {
                if(patch.profile==null)Hardware(patch,f);
                else if(slot==13)Scanner(patch,f);
                else Wind(patch,patch.side<0?left:right);
            }
            live.SetVertices(points,0,points.Length,MeshUpdateFlags.DontRecalculateBounds);
        }

        // Tiny lamps are read from across the square. Keep the iris dark,
        // then shift the luminous band slightly with the physical response.
        void Illuminate(FaceBeat f)
        {
            float contrast=slot==13?.92f:slot==15?.73f:slot==5?.68f:.36f;
            var celebratory=slot==9?new Color32(255,158,226,191):
                            slot==7||slot==10||slot==12?new Color32(255,214,102,191):
                            new Color32(89,251,182,191);
            Color32 Tint(Color32 baseColor)
            {
                var color=Color32.Lerp(baseColor,celebratory,contrast*f.joy);
                color=Color32.Lerp(color,new Color32(92,147,211,191),contrast*f.sad);
                return Color32.Lerp(color,new Color32(255,114,61,191),contrast*Mathf.Max(f.warm,f.hurt));
            }
            var glow=Tint(lamp);
            if(glow.r==current.r&&glow.g==current.g&&glow.b==current.b)return;
            current=glow;
            foreach(var p in design.patches)
            {
                if(p.kind!=Detail.Lid && !(slot==13&&p.kind==Detail.Iris))continue;
                var color=p.kind==Detail.Lid?glow:Tint(accent);
                int end=p.first+2*p.profile.Length;
                for(int i=p.first;i<end;i++)dye[i]=color;
            }
            live.SetColors(dye,0,dye.Length,MeshUpdateFlags.DontRecalculateBounds);
        }

        // Positive rise runs towards the temple. The upper lid travels
        // farther than the lower one. The pupil moves in the socket before
        // the whole light follows, and is clipped as the lids approach.
        Eye Pose(int side,in FaceBeat f)
        {
            float tilt=side*f.slant, gaze=f.gazeX*side;
            float down=f.sad+.45f*f.warm;
            float effort=f.focus+.55f*f.hurt;
            float laugh=Mathf.Max(f.smile,f.joy);
            float shut=Mathf.Clamp01(f.blink);
            float lid=Mathf.Clamp01(f.squint+.23f*f.warm+.28f*f.sad);
            var e=new Eye{dilate=1,glint=1};
            switch(slot)
            {
                case 5: // Pepper. Wide illuminated capsules become racing chevrons.
                    e.width=18.4f+3*f.joy-1.9f*down;
                    e.height=19.1f+4.8f*f.bright-14*lid-10*effort-8*f.joy-4*tilt;
                    e.rise=1+8*effort+5*tilt-7*down;
                    e.arch=10*f.joy-3*f.sad;
                    e.x=8*gaze;
                    e.y=3*f.gazeY+3*f.lift-4*down+3*tilt;
                    e.irisX=5*gaze; e.irisY=4*f.gazeY;
                    e.dilate=1+.14f*f.bright-.33f*f.focus;
                    break;
                case 7: // Basil. Narrow cat-like pupils and a guarded side-eye.
                    e.width=25-3*lid+f.bright;
                    e.height=8.4f+1.6f*f.bright-5.1f*lid-3.9f*effort-1.9f*tilt;
                    e.rise=6+3.6f*effort-9.7f*down-3.5f*laugh+2*tilt;
                    e.arch=-1.2f+6*laugh-3*down;
                    e.x=2.2f*gaze;
                    e.y=1.7f*f.gazeY+1.2f*f.lift-2.5f*down-1.4f*tilt;
                    e.irisX=13*gaze-2;e.irisY=1.6f*f.gazeY;
                    e.dilate=1-.48f*f.focus+.24f*f.bright;
                    break;
                case 9: // Lychee. A lifted butterfly wing, then one playful wink.
                    float wink=side>0?Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,.84f,f.slant)):0;
                    e.width=28+1.6f*laugh;
                    e.height=9.5f+3.1f*f.bright-6*lid-3.7f*effort-3.5f*f.joy;
                    e.rise=4+2.6f*effort-5*down-1.9f*laugh;
                    e.arch=1+5.8f*laugh+4*wink-3*f.sad;
                    e.x=1.7f*gaze;
                    e.y=2*f.lift+2*f.gazeY-3*f.sad+1.5f*laugh;
                    e.irisX=13*gaze;e.irisY=2.9f*f.gazeY;
                    e.dilate=1+.18f*f.bright-.25f*effort;
                    shut=Mathf.Max(shut,wink);
                    break;
                case 10: // Mochi. Half-lidded amber eyes and a two-beat chuckle.
                    e.width=24+3*laugh-3.5f*effort;
                    e.height=7.9f+2*f.bright-6.6f*lid-3*effort-4.2f*laugh;
                    e.rise=1+3.9f*effort-3.1f*down-2*tilt;
                    e.arch=.4f+9.4f*laugh+1.6f*f.open-3.7f*down;
                    e.y=-1.4f+1.5f*tilt+2.8f*f.lift+3*f.open-3.5f*down;
                    e.irisX=12*gaze;e.irisY=2.6f*f.gazeY;
                    e.glint=1-.9f*laugh;
                    e.dilate=1-.52f*laugh;
                    break;
                case 12: // Pandan. A blade of light beneath a hinged golden brow.
                    e.width=23.8f-2*f.focus;
                    e.height=7.7f+2.1f*f.lift-4.8f*lid-4.2f*effort-2.9f*f.joy;
                    e.rise=5.8f+3.3f*effort-6.8f*down-3.1f*laugh;
                    e.arch=-1.8f+7.6f*laugh;
                    e.y=-.3f+2.7f*f.gazeY+2.2f*f.lift-2.5f*down+1.4f*tilt;
                    e.irisX=10*gaze;e.irisY=2.6f*f.gazeY;
                    e.dilate=1-.36f*f.focus;
                    break;
                case 15: // Coco. A magnifier racks focus while the dial rotates.
                    float scale=1+.18f*f.bright-.22f*effort-.11f*f.warm;
                    e.width=17.5f*scale;
                    e.height=16.6f*scale-9.6f*lid-5.2f*f.joy;
                    e.rise=-2.5f*f.slant+3*effort-5*down;
                    e.arch=9.3f*f.joy-4.2f*down;
                    e.x=7.4f*gaze;
                    e.y=5*f.gazeY-5*f.sad+2.7f*f.lift-1.5f*f.warm;
                    e.irisX=2.4f*gaze;e.irisY=2*f.gazeY;
                    e.dilate=.97f+.23f*f.bright-.34f*effort;
                    break;
            }
            e.arch+=shut*(slot==9?0:-3);
            e.y-=shut*(slot==5?5.4f:1.9f);
            e.height=Mathf.Lerp(Mathf.Max(2.6f,e.height),slot==9?2.2f:1.6f,shut);
            e.dilate=Mathf.Clamp(e.dilate,.28f,1.27f);
            return e;
        }

        void Wind(in Patch p,in Eye e)
        {
            bool rim=p.kind==Detail.Lid;
            bool glint=p.kind==Detail.Spark;
            float arc=e.arch, slope=e.rise;
            float u0=0,v0=0,rx=e.width,ry=e.height;
            if(!rim)
            {
                float aperture=Mathf.SmoothStep(0,1,Mathf.InverseLerp(slot==10?3.9f:2.35f,5.75f,e.height));
                float scale=e.dilate*aperture*(glint?e.glint:1);
                rx=p.rx*scale;ry=p.ry*scale;
                // A slanted, compressed eye must still read as a continuous
                // halo. Reserve a thin band even in Pepper's aiming squint.
                if(slot==5||slot==15)ry=Mathf.Min(ry,e.height*(glint?.32f:.68f));
                u0=e.irisX+(glint?p.side*p.rx*.62f*scale:0);
                v0=e.irisY+(glint?ry*.82f:0);
            }
            int i=p.first;
            for(int k=0;k<p.profile.Length;k++)
            {
                var q=p.profile[k];
                float u=u0+rx*q.x;
                float nu=u/e.width;
                float x=p.side*(p.x+e.x+u);
                float y=p.y+e.y+slope*nu+arc*(.38f-nu*nu);
                float w=ry*q.y;
                float hi=v0+w,lo=v0-w;
                if(!rim)
                {
                    float edge=Mathf.Max(0,1-nu*nu);
                    float limit=Mathf.Max(0,e.height*edge*(slot==5||slot==15?.82f:1)-.27f);
                    hi=Mathf.Clamp(hi,-limit,limit);lo=Mathf.Clamp(lo,-limit,limit);
                }
                Point(i,x,y+hi,p.d);
                Point(i+1,x,y+lo,p.d);
                i+=2;
            }
        }

        // The scanner is a single continuous line across the V of the hood.
        // A focused reading contracts to the centre. A cheer sends a pulse
        // across the display and a loss makes both ends sag.
        void Scanner(in Patch p,in FaceBeat f)
        {
            bool beam=p.kind!=Detail.Lid;
            float track=54*f.gazeX+5*(1-f.focus)*Mathf.Sin(1.17f*f.age);
            float rx=p.rx*(1-(beam?.38f:.52f)*f.focus-.22f*f.sad);
            float ry=p.ry*Mathf.Max(.34f,1-.54f*f.squint-.34f*f.hurt-.19f*f.warm);
            float shut=1-.92f*f.blink;
            int i=p.first;
            for(int k=0;k<p.profile.Length;k++)
            {
                var q=p.profile[k];
                float x=rx*q.x+(beam?track:0);
                float h=ry*q.y*shut;
                float y=p.y+1.5f*f.gazeY-2*f.warm;
                y+=f.joy*(3.8f*Mathf.Cos(.095f*x-9*f.age));
                y+=(f.focus*3.2f-f.sad*5)*Mathf.Abs(x)/80;
                Point(i,x,y+h,p.d);
                Point(i+1,x,y-h,p.d);
                i+=2;
            }
        }

        void Point(int i,float x,float y,float depth)
        {
            points[i]=new Vector3(x,design.y+y,design.z+depth-design.sweep*Mathf.Abs(x))*.001f;
        }

        void Hardware(in Patch p,in FaceBeat f)
        {
            float angle=.72f*f.bright-.82f*f.focus-.51f*f.sad+.43f*f.joy-.29f*f.slant;
            float sin=Mathf.Sin(angle),cos=Mathf.Cos(angle);
            float life=f.lift+f.joy-.47f*f.warm;
            for(int i=p.first;i<p.end;i++)
            {
                var v=design.rest[i]*1000;
                float x=v.x,y=v.y-design.y,z=v.z-design.z+Mathf.Abs(x)*design.sweep;
                if(p.kind==Detail.Dial)
                {
                    float u=x-62;
                    x=62+u*cos-y*sin;
                    y=y*cos+u*sin;
                }
                else if(p.kind==Detail.Brow)
                {
                    float outer=Mathf.Clamp01(Mathf.Abs(x)/87);
                    y+=outer*(6*life+4*f.focus-8*f.sad+3*p.side*f.slant)
                        +(1-outer)*(4*life-3*f.focus+3.1f*f.sad);
                }
                else
                {
                    x+=(slot==15?5.7f:3.1f)*f.gazeX;
                    y+=1.6f*f.gazeY+2.8f*f.joy-2*f.sad+1.5f*f.open;
                }
                Point(i,x,y,z);
            }
        }
    }
}
