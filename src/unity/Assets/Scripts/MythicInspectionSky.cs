using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal sealed partial class MythicInspectionFX
    {
        // The dragon strikes the released pearl, then follows its own
        // head-first dive down the length of the receiver.
        void Dragon(Vector3 p)
        {
            const int Ruby=0xAA1028,Red=0xFF312A,Honey=0xFFF099;
            float lift=S(.42f,.535f,t);
            float bite=S(.538f,.562f,t);
            var ball=Mix(grip,p+P(-.98f,.024f,-.32f),lift)+P(0,.35f*Sin(lift*PI));
            if(t>=.33f&&t<.563f)
            {
                float size=S(.33f,.433f,t)*(1-bite);
                Glow(ball,.49f*size,Red,.94f);
                Glow(ball,.31f*size,Gold,.99f);
                Disc(ball,.133f*size,Sun);Disc(ball,.109f*size,Milk);
                for(int i=0;i<3;i++)
                {
                    float a=i*Tau/3+t*19;
                    Ring(ball,.214f*size,.008f*size,Sun,1,a,1.36f);
                    Star(ball+R(a)*.214f*size,.078f*size,Milk,a);
                }
            }
            if(t<.42f||t>.845f)return;
            float emergence=S(.421f,.531f,t),dive=S(.662f,.779f,t);
            float k=emergence*(1.34f+.22f*S(.565f,.619f,t))*(1-dive);
            float run=InverseLerp(.43f,.56f,t),snatch=S(.50f,.56f,t);
            float recoil=Sin(S(.56f,.687f,t)*PI);
            Vector3 Joint(float u)
            {
                float z=t-u*.097f;
                float v=S(.66f,.763f,z);
                float s=S(.421f,.529f,z);
                float trail=u*(3.21f-.576f*recoil);
                float a=u*10.8f+t*30.1f;
                var c=p+P(1.55f-1.99f*snatch+.37f*recoil+trail,
                   .036f+.186f*recoil+.374f*Sin(a)*S(0,.237f,u)+.49f*Sin(PI*run)-.45f*u,
                   .73f-1.18f*snatch+.61f*Cos(a)*u-.25f*recoil);
                c=Mix(Socket(.21f),c,s);
                return Mix(c,Socket(.96f),v)+P(-.45f*Sin(v*PI),.13f*Sin(v*PI));
            }
            var head=Joint(0);
            float roll=.047f+.35f*Sin(t*22f)-.26f*snatch+.39f*bite+.55f*dive;
            var axis=R(roll)*k;var high=R(roll+PI*.5f)*k;
            Vector3 H(float x,float y,float z=0)=>head+x*axis+y*high+P(0,0,z*k);
            Glow(head,.82f*k,Red,.75f);
            for(int i=57;i>=0;i--)
            {
                float u=i/58f,v=(i+1)/58f;
                var a=Joint(u);var b=Joint(v);
                var da=Joint(u+.007f)-Joint(u-.007f);
                var db=Joint(v+.007f)-Joint(v-.007f);
                float Width(float f)=>.241f*(1-.96f*f)*S(.41f,.508f,t-f*.097f)*S(.772f,.659f,t-f*.097f);
                float r=Width(u),r2=Width(v);
                if(r<.001f)continue;
                Lathe(a,b,da,db,r,r2,Honey,Ruby,Red,Sun);
                if(i%2==0)
                {
                    var n=Normal(da);
                    Tri(a+n*r*.79f,b+n*r*.71f,Joint(v+.036f)+n*r*(1.65f+.43f*Cos(i)),Gold,Milk);
                    var center=a-P(0,0,r);
                    Tri(center-n*r*.29f,center+n*r*.73f,center+da.normalized*r*.72f,Red,Sun);
                    Line(center-n*r*.29f,center+da.normalized*r*.72f,.012f*k,.004f*k,Sun);
                }
            }
            // Flaming mane and branching antlers flex with the recoil.
            for(int i=0;i<9;i++)
            {
                float y=i*.063f-.226f;
                var plume=H(.57f+.105f*Cos(i+t*41),y*1.41f+.074f,.075f);
                Tri(H(.005f,y+.103f),H(-.045f,y-.061f),plume,Ruby,Gold);
                Tri(H(.03f,y+.056f),H(.06f,y-.027f),plume,Gold,Honey);
            }
            for(int i=0;i<2;i++)
            {
                var a=H(.047f+i*.168f,.125f);var b=a+high*(.219f-.033f*i)+axis*.17f;
                Line(a,b,.043f*k,.031f*k,Gold);
                Line(b,b+axis*.263f+high*.079f,.033f*k,0,Milk);
                Line(b-axis*.06f-high*.062f,b+high*.105f,.032f*k,.003f*k,Sun);
            }
            Oval(head,axis*.289f,high*.241f,0xFF7744,Red);
            float open=S(.452f,.539f,t)*S(.566f,.539f,t);
            var chin=H(-.362f,-.148f-.145f*open);
            Tri(H(-.404f,-.042f),H(.074f,-.037f),chin,0x631938,Ink);
            Line(chin,H(-.03f,-.14f),.048f*k,.094f*k,Ruby);
            Line(chin,H(-.037f,-.114f),.017f*k,.021f*k,Gold);
            Tri(H(-.375f,-.055f),H(-.31f,-.077f),H(-.278f,-.135f-.066f*open),Milk,Sun);
            Line(H(-.105f,-.041f),H(-.377f,-.011f),.083f*k,.066f*k,Gold);
            Disc(H(-.366f,.007f),.071f*k,Sun);
            Disc(H(-.388f,.022f),.022f*k,Ruby);
            Tri(H(-.114f,-.052f),H(.306f,.137f),H(.077f,-.097f),Milk,Gold);
            Disc(H(-.095f,.052f),.089f*k,Ruby);
            Disc(H(-.106f,.044f),.071f*k,Sun);
            Disc(H(-.12f,.045f),.051f*k,Ink);
            Disc(H(-.133f,.059f),.02f*k,Milk);
            Tri(H(-.22f,.097f),H(-.155f,.043f),H(.155f,.213f),Gold,Milk);
            for(int side=-1;side<=1;side+=2)
            {
                var prev=H(-.353f,-.059f);
                for(int j=1;j<=23;j++)
                {
                    float u=j/23f;
                    var q=H(-.35f+u*.81f,side*u*(.345f+.115f*Sin(u*8+31*t))-.11f,-u*.21f);
                    Line(prev,q,.013f*k,.011f*k,Sun);
                    prev=q;
                }
            }
            Scatter(ball,InverseLerp(.554f,.713f,t),Gold,32,3.48f,.42f);
            Scatter(Socket(.951f),InverseLerp(.744f,.838f,t),Red,18,1.49f,.71f);
        }

        // Draw to the pinched fingers. A solid crescent shears into
        // twenty-four individually tumbling wedges as the arrow crosses it.
        void Moon(Vector3 p)
        {
            const int Blue=0x254ED9,Ice=0x89FCFF,Glacier=0x469DF7;
            if(t<.206f||t>.853f)return;
            float draw=S(.26f,.51f,t),fly=InverseLerp(.515f,.543f,t);
            float size=S(.212f,.411f,t),implode=S(.643f,.822f,t);
            var target=p+P(.868f,.17f,.09f);
            float rot=5*t;
            var glow=S(.55f,.54f,t);
            Glow(target,1.28f*size,Blue,.53f*glow);
            for(int j=0;j<2;j++)
            {
                float a=rot+j*PI;
                Ring(target,.915f*size,.007f*size,Ice,.77f*glow,a,PI*.81f);
                if(t>=.55f)continue;
                for(int i=0;i<5;i++)
                {
                    float h=a+i*.58f;
                    Jewel(target+R(h)*.916f*size,R(h+.36f)*size*(i==2?.157f:.078f),.041f*size,Ice,Blue);
                }
            }
            for(int i=0;i<24;i++)
            {
                float u=i/24f,v=(i+1)/24f;
                float h=1.21f+3.86318f*u,g=1.21f+3.86318f*v;
                float burst=1-Pow(1-InverseLerp(.539f+.009f*Abs(u-.56f),.71f,t),3);
                var center=Mix(target+R(h)*(.72f*size),Socket(1-u,.21f,7*u),implode);
                center+=P(Cos(h)*(.56f+1.145f*Abs(Sin(i*14))),Sin(h)*1.4f,.84f*Cos(i*22))*burst*(1-implode);
                var a=R(burst*11*Cos(i*37))*(size*(1-.42f*burst)*(1-implode));
                var b=Normal(a)*a.magnitude;
                Vector3 C(float x,float y)=>center+a*x+b*y;
                var exterior=C(.72f*(Cos(g)-Cos(h)),.72f*(Sin(g)-Sin(h)));
                var inside=center+a*.45f*Sin(u*PI);
                var q=exterior+a*.45f*Sin(v*PI);
                var edge=Mix(center,inside,.43f);
                var mid=Mix(exterior,q,.43f);
                Tri(center,exterior,mid,Milk,Ice);Tri(edge,mid,center,Ice,Milk);
                Tri(edge,mid,q,Ice,Blue);Tri(inside,q,edge,Blue,Ice);
                Line(center,exterior,.011f*size,.011f*size,Milk);
                if(i%3==1)Star(edge,.063f*size*(1-implode),Milk,rot);
            }
            Scatter(target,InverseLerp(.537f,.748f,t),Sky,35,3.6f,1.8f);
            if(t>.585f)return;
            var point=Mix(grip,target,fly);
            var line=(target-grip).normalized;var up=Normal(line);
            float k=S(.244f,.345f,t)*S(.585f,.535f,t);
            var cross=Mix(grip,target,.36f+.17f*draw);
            for(int j=-1;j<=1;j+=2)
            {
                var outer=cross+(-line*.31f+up*.77f*j)*k;
                var joint=cross+(-line*.121f+up*.638f*j)*k;
                var limb=cross+(line*.047f+up*.349f*j)*k;
                Ray(cross,limb,.025f*k,Blue);Ray(limb,joint,.025f*k,Ice);
                Ray(joint,outer,.017f*k,Glacier);
                Ray(outer,Mix(point,cross,fly),.008f*k,Sky);
                Jewel(joint,up*.229f*k,.083f*k,Ice,Blue);
                Star(outer,.133f*k,Sky,rot);
            }
            var tip=Mix(Mix(cross,target,.077f),target,fly);
            Ray(point,tip,.031f*k,Glacier);
            for(int j=-1;j<=1;j+=2)
            {
                Tri(tip-line*.34f*k+up*(.145f*k*j),tip-line*.218f*k,tip,j<0?Blue:Sky,Milk);
                Tri(point+line*(.082f*k),point+line*(.269f*k),point+up*.119f*j*k,Sky,Glacier);
            }
            Glow(tip,.291f*k,Sky,.7f);Star(tip,.172f*k,Milk,t*14);
        }

        void Thunder(Vector3 a,Vector3 b,float width)
        {
            var side=Normal(b-a);
            var prev=a;
            for(int i=1;i<=13;i++)
            {
                float u=i/13f;
                var next=Mix(a,b,u)+side*Sin(PI*u)*(.092f*Sin(324*i+23*Floor(t*117))+.055f*Cos(79*i));
                Line(prev,next,1.39f*width,1.39f*width,0x381768,.59f);
                Ray(prev,next,width,0xB767FF);
                if(i%5==3)Ray(next,next+side*.092f+(b-a)*.093f,width*.52f,0xFFEC5E,.91f);
                prev=next;
            }
        }
        // An actual two-headed drum on an oblique axis. The sliding rim
        // lights mark a complete turn as each drum leaves the striker.
        void Kettle(Vector3 center,float r,float yaw,float a,float energy)
        {
            const int Indigo=0x5628BA,Lilac=0xC298FF,Plum=0x251044;
            var axis=P(Cos(yaw),0,-Sin(yaw))*r;var up=P(0,1,0)*r;
            var back=center+P(Sin(yaw),0,Cos(yaw))*(.94f*r);
            Vector3 FaceAt(float h)=>axis*Cos(h)+up*Sin(h);
            Oval(back,axis,up,Plum,Indigo);
            for(int j=0;j<18;j++)
            {
                float h=a+j*Tau/18;
                var spoke=FaceAt(h);var next=FaceAt(h+Tau/18f);
                var from=center+spoke;var to=back+spoke;
                Tri(from,to,back+next,Plum,Indigo);
                Tri(from,center+next,back+next,Indigo,Plum);
                Line(to,back+next,.05f*r,.05f*r,Gold);
                Line(from,back+next,.026f*r,.018f*r,j%2==1?Sun:Lilac);
            }
            Oval(center,axis*1.05f,up*1.05f,Gold,Sun);
            Oval(center,axis*.947f,up*.947f,Indigo,Plum);
            for(int j=0;j<12;j++)
                Disc(center+FaceAt(a+j*Tau/12)*.861f,.041f*r,Sun,1,7);
            for(int i=0;i<3;i++)
            {
                float h=a+i*Tau/3;
                var point=center+FaceAt(h)*.441f;
                Oval(point,axis*.245f,up*.245f,i==1?Sky:Milk,Lilac);
                Tri(point+FaceAt(h)*.243f,point-FaceAt(h)*.09f,center+FaceAt(h+1.46f)*.62f,Milk,Lilac);
            }
            Glow(center,1.8f*r,Sky,energy*.77f);
            Star(center,energy*.92f*r,Milk,a);
        }
        void Drums(Vector3 p)
        {
            if(t<.216f||t>.846f)return;
            float strike=S(.542f,.566f,t),collapse=S(.673f,.818f,t);
            float flash=S(.625f,.566f,t)*strike;
            var focus=Mix(p+P(0,-.03f,-.37f),hub,collapse);
            float orbit=InverseLerp(.566f,.79f,t);
            for(int i=0;i<4;i++)
            {
                float hit=i==0?.255f:i==1?.39f:i==2?.505f:.565f;
                float charge=S(hit-.032f,hit,t);
                if(charge<=0)continue;
                float beat=InverseLerp(hit,hit+.084f,t);
                float amp=1-beat,loft=1-(1-beat)*(1-beat);
                float h=i*PI*.5f+.758f-1.93f*orbit*orbit;
                float depth=.329f*Sin(i*3.2f+44*t);
                float spread=1.49f+.43f*strike;
                var anchor=focus+P(Cos(h)*spread,Sin(h)*.749f,depth)*(1-collapse);
                var pos=Mix(grip,anchor,loft)+P(0,.158f,-.181f)*Sin(beat*PI);
                float k=charge*(1-collapse);
                // Bring the contact just in front of the opaque, raised
                // drumhead while keeping it on the exact fingertip pixel.
                var pin=Mix(grip,eyeLocal,.085f);
                float pulse=S(hit-.022f,hit,t)*S(hit+.113f,hit+.021f,t);
                if(pulse>.005f)
                {
                    Ring(pin,.123f+.696f*loft,.015f,Sun,amp*charge);
                    Glow(pin,.712f,0xAD46FF,pulse*.93f);
                    Star(pin,.291f*pulse,Milk,17*t);
                    Thunder(pin,anchor,.036f*pulse);
                    // An overhead bolt anticipates the newly launched drum.
                    var sky=anchor+P(i%2==0?.69f:-.78f,1.59f,.23f);
                    Thunder(sky,anchor,.022f*pulse);
                    Glow(anchor,.652f,0xA447FF,.82f*pulse);
                }
                if(strike<1&&loft>.36f)
                {
                    // Electricity hangs for the beat between taps and bridges
                    // into the entire network when the final drum is struck.
                    var coil=Socket(.39f+.075f*i,.179f,PI*.5f);
                    Thunder(coil,pos,.011f*k*(1-strike));
                }
                if(strike>.01f)Thunder(pos,focus,.025f*strike*k);
                float yaw=.58f*Cos(h)+.281f*Sin(34*t+i);
                Kettle(pos,k*(.285f+.149f*amp+.08f*strike),yaw,16*t+i*1.45f,amp);
            }
            if(strike<=.001f)return;
            float s=strike*(1-collapse);
            float scale=s*(.53f+.29f*flash+.039f*Sin(89*t));
            for(int i=-1;i<=1;i++)
            {
                var a=focus+P(1.92f*i+.19f*Sin(i*46+t*41),2.94f,.32f);
                var target=Socket(.51f+i*.42f,.176f,PI*.5f);
                Thunder(a,focus,.025f*s+.047f*s*flash);
                Thunder(focus,target,.019f*s+.015f*s*flash);
                Glow(target,.39f*s,0xA646FF,.81f);
            }
            for(int j=0;j<3;j++)
            {
                float v=Repeat(t*7+j*.333f,1);
                var a=j*1.01f+15*t;
                Ring(focus,(1+v*3.24f)*scale,.021f*s,j==1?Sky:0xB767FF,1-v,a,4.13f);
            }
            Glow(focus,1.76f*s,0xA05AFF,.86f);
            Disc(focus,scale,0x1F0D56);Ring(focus,scale,.021f*s,0xB767FF);
            Ring(focus,scale*.84f,.012f*s,Gold);
            Vector3 B(float x,float y)=>focus+P(x,y)*scale;
            Tri(B(.44f,1.05f),B(-.65f,-.16f),B(-.05f,-.06f),Sun,Milk);
            Tri(B(-.65f,-.16f),B(-.05f,-.06f),B(.61f,.136f),Milk,Sun);
            Tri(B(-.45f,-1.03f),B(.61f,.136f),B(.017f,.18f),Gold,Milk);
            Star(B(.44f,1.05f),.147f*s,Milk);Star(B(-.45f,-1.03f),.151f*s,Milk);
            Scatter(focus,InverseLerp(.565f,.693f,t),0xCD87FF,29,3.87f,.221f);
        }
    }
}
