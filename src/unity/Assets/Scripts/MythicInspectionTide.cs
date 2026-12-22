using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal sealed partial class MythicInspectionFX
    {
        const int Deep=0x0D337B,Tide=0x04DACA,Lagoon=0x1178DF,Foam=0xADFFF9;
        void Bubble(Vector3 p,float r)
        {
            Disc(p,r,Tide,.3f);
            Ring(p,r,.047f*r,Foam,.86f);
            Ring(p,r*.878f,.074f*r,Lagoon,.85f,-1.34f,1.11f);
            Ring(p,r*.803f,.035f*r,Milk,.9f,1.94f,.92f);
            Oval(p+P(-.36f,.51f)*r,P(.191f,.097f)*r,P(-.09f,.135f)*r,Milk,Foam);
            Disc(p+P(.56f,-.42f)*r,.088f*r,Milk,1,8);
        }
        // Join neighboring cross-sections with matching vertex colours,
        // so the foam crest can fold without a seam down every quad.
        void SeaBand(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int low,int high,float opacity)
        {
            int n=vertices.Count;
            var rear=Shade(low,opacity);var front=Shade(high,opacity);
            Vertex(a,rear);Vertex(b,rear);Vertex(c,front);Vertex(d,front);
            Face(n,n+1,n+2);Face(n+2,n+1,n+3);
        }
        void Swell(Vector3 pool,float height)
        {
            var baseLine=pool;var rim=pool;var bend=pool;var spray=pool;
            // A shallow saucer with a lit back rim, darker trough and
            // forward-curling foam. Back half is submitted first.
            Oval(pool,P(1.74f*height,0),P(0,.23f,.98f)*height,Lagoon,Deep,.58f);
            float plunge=S(.646f,.715f,t)*S(.804f,.714f,t);
            for(int i=0;i<=120;i++)
            {
                float a=i*Tau/120f;
                float r=1.72f+.096f*Sin(6*a+40*t);
                var d=P(r*Cos(a),.228f*Sin(a),r*.57f*Sin(a));
                var foot=pool+d*height;
                float surge=.317f+.172f*Sin(a*4+39*t)+.067f*Sin(a*9+21*t);
                surge*=1+.73f*plunge;
                var current=foot+P(-.044f*Cos(a),surge*.676f,-.03f*Sin(a))*height;
                var lip=foot+P(.142f*Cos(a),surge,.103f*Sin(a))*height;
                var fringe=lip+P(.027f*Cos(a),.035f+.02f*Sin(31*a-71*t),.017f*Sin(a))*height;
                if(i>0)
                {
                    SeaBand(baseLine,foot,bend,current,Deep,Lagoon,.83f);
                    SeaBand(bend,current,rim,lip,Lagoon,Tide,.89f);
                    SeaBand(rim,lip,spray,fringe,Tide,Foam,.93f);
                    Line(fringe,spray,.009f*height,.008f*height,Milk);
                    if(Cos(17*a+34*t)>.32f)
                        Line(Mix(current,lip,.45f),Mix(bend,rim,.45f),.006f*height,.004f*height,Foam);
                    if(i%3==1)
                    {
                        float v=Repeat(t*6+.714f*i,1);
                        var drop=fringe+P(.101f*v*Cos(a),.518f*v*(1-v),.151f*v*Sin(a))*height;
                        Disc(drop,.029f*height*Sin(v*PI),Foam,.87f,7);
                    }
                }
                rim=lip;baseLine=foot;bend=current;spray=fringe;
            }
            // Breaking crests at the point where the fluke breaches, then
            // at the opposite side as the whale dives in nose first.
            for(int j=0;j<12;j++)
            {
                float start=(j<6?.531f:.687f)+(j%3)*.006f;
                float u=InverseLerp(start,start+.094f,t);
                if(u<=0||u>=1)continue;
                var splash=pool+P(j<6?.94f:-1.11f,0,-.13f);
                var d=P((j%2==1?1:-1)*(.611f+.222f*(j%3)),.537f+.163f*(j%3),.22f*Cos(17*j));
                Vector3 Drop(float v)=>splash+P(v*d.x,4*v*(1-v)*d.y,d.z*v);
                var prev=Drop(0);
                for(int i=1;i<=9;i++)
                {
                    float v=i*u/9;
                    var q=Drop(v);
                    float w=.062f*(1-u)*(1-.069f*i);
                    Line(prev,q,w,w,Tide,.79f);
                    Line(prev,q,w*.42f,w*.32f,Foam,.9f);
                    prev=q;
                }
                Disc(prev,.049f*(1-u),Milk,.81f,9);
            }
        }
        void Whale(Vector3 p)
        {
            if(t<.246f||t>.863f)return;
            // The water globe rises from the palm, bulges, then tears open.
            float lift=S(.455f,.536f,t);
            float rise=S(.264f,.452f,t),release=S(.534f,.584f,t),settle=S(.695f,.826f,t);
            var pool=Mix(p+P(.03f,-.746f,0),Socket(.74f),settle);
            var bubble=Mix(grip,p+P(.68f,-.17f,-.17f),lift)+P(0,.287f*Sin(lift*PI));
            if(release<1)
            {
                float r=(.203f+.492f*lift)*rise;
                float saved=alpha;alpha*=1-release;
                Glow(bubble,r*1.68f,Tide,.45f);
                Bubble(bubble,r*(1+.4f*release));
                for(int j=0;j<8;j++)
                {
                    float h=j*2.4f+12*t;
                    var star=bubble+P(Cos(h)*.46f,Sin(h)*.61f,-.06f)*r;
                    Star(star,.077f*r,Milk,h);
                }
                alpha=saved;
            }
            float sea=S(.458f,.566f,t)*(1-settle);
            if(sea<=0)return;
            Swell(pool,sea);
            for(int ring=0;ring<3;ring++)
            {
                float v=Repeat(t*5+ring*.333f,1),r=(1.24f+1.27f*v)*sea;
                Ring(pool,r,.013f*sea,ring==1?Tide:Sky,1-v*v,0,Tau,.179f);
            }
            for(int i=0;i<40;i++)
            {
                float u=InverseLerp((i%2==0?.54f:.683f)+.002f*(i%10),i%2==0?.704f:.858f,t);
                if(u<=0||u>=1)continue;
                var launch=pool+P(i%2==0?.73f:-.931f,0);
                var q=launch+P(u*2.17f*Sin(i*38),u*(1-u)*(2.87f+3.14f*Abs(Sin(i*21))),u*Cos(i*11));
                float r=(.02f+.065f*Abs(Cos(i*47)))*Sin(PI*u);
                Bubble(q,r);
            }
            if(t<.519f||t>.769f)return;
            float jump=InverseLerp(.528f,.754f,t);
            float crest=4*jump*(1-jump);
            float k=S(.519f,.576f,t)*S(.766f,.684f,t)*(1.36f+.084f*crest);
            var center=pool+P(1.016f-2.38f*jump,.114f+.84f*crest,.18f-.684f*crest);
            float tilt=-.824f+1.65f*jump;
            var dir=R(tilt)*k;var up=Normal(dir)*k;
            Vector3 W(float x,float y,float z=0)=>center+x*dir+y*up+P(0,0,z*k);
            float tail=.204f*Sin(38*t+1.33f)-.084f*S(.618f,.655f,t);
            Vector3 Spine(float u)=>W(-.475f+1.56f*u,.031f-u*.094f+tail*u*u*u,u*u*.226f);
            float Radius(float u)=>k*(.324f+.069f*Sin(u*5.46f)-u*.228f)*Sqrt(Clamp01(1-Pow(1-u,15)));
            for(int j=39;j>=0;j--)
            {
                float u=j/40f,v=(j+1)/40f;
                var a=Spine(u);var b=Spine(v);
                var da=Spine(u+.003f)-Spine(u-.003f);
                var db=Spine(v+.003f)-Spine(v-.003f);
                Lathe(a,b,da,db,Radius(u),Radius(v),Foam,Deep,Lagoon,Tide);
                if(j%4==1)
                {
                    var gem=a+Normal(da)*Radius(u)*(.45f+.23f*Sin(j))-P(0,0,Radius(u)*.8f);
                    Star(gem,k*(j%3==1?.036f:.019f),Milk,j+t*8);
                }
            }
            var end=Spine(1);
            // Backward swept flukes fold and turn independently of the body.
            for(int side=-1;side<=1;side+=2)
            {
                var point=end+dir*.394f+up*(side*.286f+.38f*tail)+P(0,0,side*.185f*k);
                var hinge=end+dir*.117f+up*(side*.207f+.293f*tail);
                Tri(end,hinge,point,Tide,Foam);
                Tri(end,end+dir*.209f,point,Lagoon,Tide);
                Line(hinge,point,.011f*k,.003f*k,Milk);
            }
            Tri(W(.141f,.213f),W(.388f,.141f),W(.433f,.392f),Tide,Sky);
            for(int i=0;i<6;i++)
            {
                float u=.059f+.029f*i;
                var rib=Spine(u)-P(0,0,Radius(u)*.495f);
                var a=rib-up*(Radius(u)*.828f/Max(.001f,k));
                var b=rib-up*(Radius(u)/Max(.001f,k))+dir*.044f;
                Line(a,b,.006f*k,.004f*k,Lagoon,.68f);
            }
            var eye=W(-.259f,.023f,-.299f);
            float wink=1-.76f*S(.011f,0,Abs(t-.692f));
            Oval(eye,dir*.079f,up*(.079f*wink),Foam,Tide);
            Oval(eye,dir*.067f,up*(.067f*wink),Deep,0x071842);
            Disc(eye-.019f*dir+.017f*up*wink,.021f*k*wink,Milk);
            Disc(eye+.027f*dir-.019f*up*wink,.012f*k*wink,Sky);
            var fin=W(.443f,-.427f+.086f*Cos(t*36),-.59f);
            Tri(W(.061f,-.036f,-.277f),W(.301f,-.029f,-.231f),fin,Lagoon,Tide);
            Tri(W(.1f,-.23f,-.21f),W(.061f,-.036f,-.277f),fin,Deep,Lagoon);
            Line(W(.101f,-.228f,-.21f),fin,.013f*k,0,Foam);
            for(int j=0;j<11;j++)
            {
                float u=Repeat(t*5+j*.087f,1);
                float side=j%2==0?1:-1;
                var q=W(-.079f+side*(.294f+.071f*Sin(j))*u,.32f+.293f*4*u*(1-u));
                Bubble(q,k*(.019f+.024f*Abs(Sin(j*23)))*Sin(PI*u));
            }
        }
        // Curved shafts, shifting ocelli and separate outer/inner feather
        // ranks. Outer quills sweep toward the viewer in a travelling wave.
        void Quill(Vector3 root,Vector3 axis,float width,float curl,float glint,float turn)
        {
            const int Sea=0x0DECB3,Pine=0x006568,Blue=0x1763EB,Purple=0x311362;
            if(width<.001f)return;
            float size=axis.magnitude;
            var normal=Normal(axis);
            var side=(normal*Cos(turn)+P(0,0,Sin(turn)))*width;
            var mid=root;var left=root;var right=root;
            for(int j=1;j<=9;j++)
            {
                float u=j/9f;
                var center=root+axis*u+normal*(curl*u*(1-u));
                var w=side*(.079f+.949f*S(0,.947f,u));
                Tri(left,center-w,center,Pine,Blue);Tri(left,mid,center,Sea,Blue);
                Tri(right,center+w,center,Sea,Pine);Tri(right,mid,center,Pine,Sea);
                Line(mid,center,.006f*size,.007f*size,Sun);
                if(j%2==0)
                {
                    Line(mid,center+w,.004f*size,.003f*size,Milk,.65f);
                    Line(mid,center-w,.004f*size,.003f*size,Sea);
                }
                Line(left,center-w,.004f*size,.003f*size,Sun);
                Line(right,center+w,.004f*size,.003f*size,Gold);
                left=center-w;right=center+w;mid=center;
            }
            var end=mid+axis*.236f;
            Tri(left,right,end,Sea,Gold);
            Oval(mid,side*1.09f,axis*.181f,Gold,Sun);
            Oval(mid,side*.96f,axis*.162f,Sea,Pine);
            Oval(mid+axis*.021f,side*.763f,axis*.12f,Blue,Sky);
            Oval(mid+axis*.036f,side*.537f,axis*.087f,Blue,Purple);
            Disc(mid+axis*.063f-side*.177f,.015f*size,Milk,1,8);
            if(glint>.008f)
            {
                Glow(mid,.211f*size,Milk,.81f*glint);
                Star(end,glint*.108f*size,Milk,13*t);
            }
        }
        void Peacock(Vector3 p)
        {
            if(t<.255f||t>.866f)return;
            float cast=S(.427f,.496f,t);
            float open=S(.469f,.549f,t),returning=S(.672f,.802f,t);
            float k=S(.439f,.528f,t)*(1-returning);
            var perch=Mix(grip,p+P(0,-.879f,-.17f),cast);
            perch=Mix(perch,Socket(.696f,.133f,PI*.5f),returning);
            float spread=open*(1-returning);
            if(open<.95f&&cast>.001f)
            {
                float w=S(.427f,.455f,t)*(1-open);
                var d=R(1.11f+cast*Tau*1.069f)*(.65f+.32f*cast);
                Quill(perch,d*w,.136f*w,.28f*w,.74f*cast,Sin(27*t)*.47f);
            }
            if(k<.001f)return;
            for(int j=0;j<2;j++)
            {
                float v=Repeat(j*.5f+t*2.9f,1);
                float start=PI*.5f-spread*1.468f;
                Ring(perch,(1.853f+.142f*v)*k,.006f,Sun,1-v,start,2.936f*spread);
            }
            for(int row=0;row<2;row++)
            {
                int count=row==0?9:5;
                for(int i=-count;i<=count;i++)
                {
                    float g=i/(float)count;
                    float v=Pow(spread,1+.64f*Abs(g));
                    float wave=Sin(37*t+4*g);
                    float a=PI*.5f+g*v*(row==0?1.466f:1.539f)+.029f*wave;
                    float len=k*(row==0?1.607f:1.047f)*(1+.048f*g*g+.033f*wave);
                    float curl=(g*.266f+wave*.173f)*k;
                    float z=k*((row==0?.279f:-.123f)-.784f*g*g+.173f*Cos(42*t+3*g));
                    var root=perch+P(g*.026f,0,0);
                    var axis=R(a)*len+P(0,0,z);
                    float w=len*v*(row==0?.092f:.147f);
                    float glint=S(.033f,0,Abs(t-(.501f+Abs(g)*.107f)));
                    float turn=Sin(t*27+g*7)*.592f;
                    Quill(root,axis,w,curl,glint,turn);
                }
            }
            var head=perch+P(.084f+.069f*Cos(22*t),.811f,-.172f)*k;
            Vector3 Neck(float u)=>Mix(perch,head,u)+P(-.166f*Sin(u*Tau),0)*k;
            for(int i=1;i<=24;i++)
            {
                float u=i/24f;
                var a=Neck(u-1/24f);var b=Neck(u);float w=k*(.084f+.157f*(1-u)*(1-u));
                Line(a,b,w*1.12f,w*1.12f,Sun);
                Line(a,b,w,w,0x311362);
                Line(a,b,w*.79f,w*.79f,0x1763EB);
                Line(a-P(w*.56f,0),b-P(w*.56f,0),w*.17f,w*.15f,Sky);
            }
            for(int j=-1;j<=1;j++)
            {
                var b=head+R(1.279f+.51f*j)*(.393f*k);
                Line(head,b,.007f*k,.007f*k,Sun);
                Disc(b,.051f*k,Sun);Disc(b,.036f*k,0x311362);
            }
            Disc(head,.181f*k,Sun);Disc(head,.166f*k,0x1763EB);
            Tri(head+P(-.339f,-.071f)*k,head+P(-.115f,.04f)*k,head+P(-.11f,-.074f)*k,Sun,Gold);
            Tri(head-P(.154f,.02f)*k,head+P(.154f,.108f)*k,head-P(.04f,.105f)*k,Milk,Sky);
            var eye=head-P(.047f,.002f)*k;
            Disc(eye,.051f*k,Ink);Disc(eye+P(-.009f,.012f)*k,.018f*k,Milk);
            Glow(perch,.376f*k,Gold,.72f);Star(perch,.218f*k,Milk,t*14);
            // Falling gold vanes detach from the fan along different
            // paths and fold flat as they dock on the receiver's inlay.
            for(int i=0;i<9;i++)
            {
                float v=InverseLerp(.654f+i*.006f,.816f+i*.004f,t);
                if(v<=0||v>=1)continue;
                float h=i*.32f+.289f;
                var start=p+P(0,-.77f)+R(h)*1.65f;
                var q=Mix(start,Socket(.16f+i*.087f,.213f,PI*.5f),v)+P(Sin(v*Tau+i)*.51f,0,-.45f)*Sin(v*PI);
                var d=R(h+v*Tau);
                Quill(q,d*.406f,.074f*Sin(v*PI),.21f,.66f,.713f*Sin(v*13));
            }
        }
    }
}
