using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HeatRoyale
{
    // Independent displays in the original head-local mounts. One small,
    // transient mesh per active performer. No mesh or material in the shared
    // character library carries any of another actor's expression state.
    internal sealed class MechActing : MonoBehaviour
    {
        int slot;
        Mesh display;
        FaceBeat pose;
        readonly List<Vector3> points=new List<Vector3>(352);
        readonly List<Color32> paint=new List<Color32>(352);
        readonly List<int> faces=new List<int>(1008);
        bool building;

        internal static MechActing Create(Transform root,Transform[] bones,int slot)
        {
            var node=Art.Group(root,Roster.Names[slot]+" / expression");
            node.SetParent(bones[0],true);
            node.gameObject.layer=root.gameObject.layer;
            node.gameObject.AddComponent<MeshFilter>();
            var renderer=node.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=root.Find("Runner").GetComponent<SkinnedMeshRenderer>().sharedMaterial;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            var acting=node.gameObject.AddComponent<MechActing>();
            acting.slot=slot;
            acting.Apply(default);
            return acting;
        }

        void OnEnable(){if(slot!=0)Apply(pose);}
        void OnDestroy(){if(display)Destroy(display);}

        internal void Apply(in FaceBeat f)
        {
            pose=f;
            if(!isActiveAndEnabled)return;
            points.Clear();paint.Clear();
            building=!display;
            switch(slot)
            {
                case 6: Toast(f);break;
                case 8: Sago(f);break;
                case 14: Papaya(f);break;
                case 16: Ginger(f);break;
                case 17: Mint(f);break;
                default:return;
            }
            if(building)
            {
                display=new Mesh {name=gameObject.name};
                display.MarkDynamic();
                display.SetVertices(points);
                display.SetColors(paint);
                display.SetTriangles(faces,0,false);
                var normals=new Vector3[points.Count];
                for(int i=0;i<normals.Length;i++)normals[i]=Vector3.forward;
                display.SetNormals(normals);
                display.bounds=new Bounds(new Vector3(0,1.70f,.12f),new Vector3(.39f,.46f,.31f));
                GetComponent<MeshFilter>().sharedMesh=display;
                faces.Clear();
            }
            else
            {
                display.SetVertices(points,0,points.Count,MeshUpdateFlags.DontRecalculateBounds);
                display.SetColors(paint,0,paint.Count,MeshUpdateFlags.DontRecalculateBounds);
            }
        }

        static Color32 Led(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,191);
        static Color32 Mix(int a,int b,float t)=>Color32.Lerp(Led(a),Led(b),t);
        static Color32 Signal(in FaceBeat f,int baseColor,int happy)
        {
            var c=Mix(baseColor,happy,Mathf.Max(f.joy,f.smile*.7f));
            c=Color32.Lerp(c,Led(0xFF8438),Mathf.Clamp01(.78f*f.warm+f.hurt));
            return Color32.Lerp(c,Led(0x5777B5),f.sad*.72f);
        }
        void Vertex(float x,float y,float z,Color32 c)
        {
            // The outer edges of Sago's glass wrap round the convex sockets.
            if(slot==8 && z>=160)
            {
                float u=Mathf.Abs(x)-90, v=y-1678;
                // Each quad spans both lids, so keep its middle section
                // clear of the black dome even at the widest aperture.
                z+=4f-.011f*u*u-.0036f*v*v;
            }
            points.Add(new Vector3(x,y,z)*.001f);paint.Add(c);
        }
        void Connect()
        {
            if(!building)return;
            int j=points.Count-4;
            faces.Add(j);faces.Add(j+2);faces.Add(j+1);
            faces.Add(j+1);faces.Add(j+2);faces.Add(j+3);
        }

        // Top and bottom edges follow the same curved centre line. The
        // half-height can approach zero without reversing the lid surfaces.
        void Band(Color32 color,float x,float y,float z,float rx,float ry,
                  float cant=0,float arch=0,float flat=0,float sweep=0,int count=12)
        {
            for(int i=0;i<=count;i++)
            {
                float u=2f*i/count-1f;
                float t=1-u*u;
                float h=ry*(flat+(1-flat)*Mathf.Sqrt(t));
                float cy=y+cant*u+arch*(t-.5f),cz=z+sweep*u;
                Vertex(x+rx*u,cy-h,cz,color);
                Vertex(x+rx*u,cy+h,cz,color);
                if(i>0)Connect();
            }
        }

        // Toast's camera racks focus. Six rotating leaves travel radially
        // around the optical axis, even when the image sensor looks down.
        void Toast(in FaceBeat f)
        {
            float iris=Mathf.Clamp(21+9*f.bright+6*f.joy-10*f.focus-13*f.squint-5*f.sad-4*f.warm,11,30);
            iris*=1-.94f*Mathf.Max(f.blink,.89f*f.hurt);
            float angle=(iris-13)*.033f;
            float pupil=iris*.48f;
            float dx=iris*.43f*f.gazeX,dy=iris*.42f*f.gazeY;
            var light=Signal(f,0x17BFDB,0x68F2BE);
            Band(light,0,1621,86.6f,31,31,count:22);
            Band(Led(0x9DFFFF),dx,1621+dy,87,iris*.64f,iris*.64f);
            Band(Led(0x0B203F),dx,1621+dy,87.4f,pupil,pupil);
            Band(Led(0xFFFFFF),dx-pupil*.68f,1621+dy+pupil*.72f,88,pupil*.46f,pupil*.46f,count:8);
            for(int i=0;i<6;i++)
            {
                var blade=Led((i&1)==0?0x0D1730:0x142542);
                for(int k=0;k<=4;k++)
                {
                    float a=angle+(i+k*.25f)*(Mathf.PI/3f);
                    Vertex(iris*Mathf.Cos(a),1621+iris*Mathf.Sin(a),88.6f,blade);
                    Vertex(33*Mathf.Cos(a+.34f),1621+33*Mathf.Sin(a+.34f),88.6f,blade);
                    if(k>0)Connect();
                }
            }
        }

        // Model the separate, raised brow bars as folded strips on Sago's
        // porcelain dome. Inner and outer hinges move by different amounts.
        void Brow(int s,float inner,float outer,float arch)
        {
            for(int edge=0;edge<3;edge++)
            for(int i=0;i<=8;i++)
            {
                float u=i/8f,x=25+78*u;
                float y=Mathf.Lerp(inner,outer,u)+4*u*(1-u)*arch;
                float h=(10-4*u)*(i==0||i==8?.76f:1);
                float z=119-.54f*(y-1770)-.00395f*x*x-.076f*Mathf.Max(x-81,0);
                var dark=Led(0x111D34);var rim=Led(0x26324B);
                if(edge==0){
                    Vertex(s*x,y-h,z+6,dark);Vertex(s*x,y+h,z,rim);
                }else if(edge==1){
                    Vertex(s*x,y-h,z+6,dark);Vertex(s*x,y-h,z-15,dark);
                }else{
                    Vertex(s*x,y+h,z,rim);Vertex(s*x,y+h,z-17,dark);
                }
                if(i>0)Connect();
            }
        }
        void Sago(in FaceBeat f)
        {
            var c=Signal(f,0x1597B5,0x3FFDCE);
            for(int s=-1;s<=1;s+=2)
            {
                float raised=Mathf.Clamp01(f.lift+.44f*s*f.gazeX+.52f*s*f.slant);
                float pinch=Mathf.Clamp01(f.focus+.46f*f.hurt+.39f*f.squint);
                Brow(s,1769+17*raised+8*f.sad-22*pinch-7*f.warm,
                    1766+6*raised-10*f.sad+8*pinch-6*f.warm,4+6*f.joy);
                float aperture=Mathf.Clamp01(.89f+.19f*f.bright-.49f*pinch-.34f*f.warm-.43f*f.sad-.61f*f.joy);
                float v=(1-f.blink)*(1-.62f*f.hurt)*aperture;
                float x=s*90+13*f.gazeX,y=1676+11*f.gazeY+8*f.lift-9*f.warm-9*f.sad;
                float cant=s*(8*pinch-7*f.sad);
                float arc=18*f.joy+6*f.smile-6*f.sad;
                Band(c,x,y,161,27,2+33*v,cant,arc);
                Band(Led(0x9EFFFF),x,y,162,20,1+25*v,cant*.7f,arc*.66f);
                float pupil=v*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.5f,.83f,f.joy)));
                Band(Led(0x103254),x+3*f.gazeX,y+3*v*f.gazeY+arc*.17f,163,12*pupil,18*pupil*v);
                Band(Led(0xFFFFFF),x-6*v,y+10*v+arc*.17f,164,6*pupil,7*pupil*v,count:8);
            }
        }

        // Papaya's slit works like a vertical range finder. The central sensor
        // chases height, then the two indexing marks close on the target.
        void Papaya(in FaceBeat f)
        {
            float scan=f.gazeY*26+12*f.joy-17*f.warm-22*f.sad+2*f.breath;
            float y=1773+Mathf.Clamp(scan,-30,30);
            float x=5*f.gazeX;
            float ready=Mathf.Clamp01(1-f.focus-.74f*f.squint-.48f*f.warm-.49f*f.sad);
            float visible=(1-f.blink)*(1-.83f*f.hurt);
            float h=visible*Mathf.Min(47-Mathf.Abs(y-1773),10+16*ready+13*f.bright);
            float w=19+4*f.focus-4*f.sad;
            var c=Signal(f,0x1AB3B7,0x9BEE4A);
            Band(c,x,y,53,w,1+h,.5f*f.slant,0,.64f);
            Band(Led(0xB0FFFF),x,y,54,w*.69f,1+h*.61f,0,0,.53f);
            Band(Led(0x122A45),x,y,55,w*.49f,h*.28f,0,0,.72f,count:6);
            for(int s=-1;s<=1;s+=2)
            {
                float marker=Mathf.Clamp(y+s*(h+7+6*ready),1715,1831);
                Band(c,0,marker,54,12*visible,2.4f,0,s*(3+6*f.joy),.94f,count:6);
                Band(c,s*59,1756+scan*.74f,49,5,2+visible*(8+14*f.joy+9*f.bright),0,0,.87f,count:4);
            }
        }

        // Ginger's eyes sit inside the two slots below the helmet brim. Twist
        // the outer and inner ends of each light independently for a challenge.
        void Ginger(in FaceBeat f)
        {
            var c=Signal(f,0x17B7EC,0xFDC64B);
            for(int s=-1;s<=1;s+=2)
            {
                float edge=s*f.slant;
                float slant=10+9*f.focus-18*f.sad+4*edge-9*f.joy;
                float arc=9*f.joy-6*f.sad;
                float opening=Mathf.Clamp(1-.76f*f.squint-.36f*f.focus-.36f*f.warm-.4f*edge+.36f*f.bright-.44f*f.sad,.17f,1.38f);
                float h=12*opening*(1-f.blink)*(1-.71f*f.hurt);
                // The original helmet is not centred on the head joint.
                // The open slits run from x=-86 to -26 and +74 to +134 mm.
                float x=24+80*s+3*f.gazeX;
                float z=s>0?181:187;
                float y=1633+9*f.gazeY+10*edge+4*f.lift-10*f.sad-7*f.warm;
                Band(c,x,y,z,25,2+h,s*slant,arc,.26f,-5*s);
                Band(Led(0xBBFFFF),x,y,z+1.5f,19,1+h*.59f,.76f*s*slant,.61f*arc,.15f,-3.8f*s);
            }
        }

        // Mint draws small smiles on the dark screen. As the lower lid lifts,
        // each oval becomes a crest, with a slight lag in the trailing corner.
        void Mint(in FaceBeat f)
        {
            float gleam=Mathf.Max(f.smile,f.joy);
            float joy=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,.94f,gleam));
            var light=Signal(f,0x64F6EF,0xD9FFBB);
            for(int s=-1;s<=1;s+=2)
            {
                float chin=s*f.slant;
                float eye=Mathf.Clamp01(joy+.13f*chin);
                float open=Mathf.Clamp01(.83f+.2f*f.bright-.66f*eye-.42f*f.focus-.32f*f.sad-.28f*f.warm-.52f*f.squint);
                float h=(1-f.blink)*(1-.69f*f.hurt)*(2+21*open);
                float rx=13+7*eye+4*f.focus;
                float x=42*s+12*f.gazeX;
                float y=1688+8*f.gazeY+3*chin+4*gleam-8*f.warm-6*f.sad;
                float angle=s*(f.focus*9-f.sad*9-3*f.warm);
                float bow=15*eye+4*gleam-5*f.sad;
                Band(Led(0x0A7276),x,y,109,rx+4,h+4,angle,bow);
                Band(light,x,y,110,rx,h+1.8f,angle,bow);
                Band(Mix(0x195165,0xF45D64,gleam),s*62,1663+7*gleam,109,10,.4f+2.6f*gleam,s*2,count:8);
            }
            float bend=-2-8*gleam+6*f.sad+4*f.warm+3*f.hurt+2*f.focus;
            float part=2+8*f.open+3*f.joy;
            Band(light,0,1657+4*gleam,110,12+10*gleam-5*f.warm,part,2*f.slant,bend,.28f);
        }
    }
}
