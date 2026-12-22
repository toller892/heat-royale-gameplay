using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    // Mount each casting in the source model's bind space. A rigid bone weight
    // lets metal rotate at a hinge without bending the housing itself. These
    // pieces share the original skinned draw, shadow pass and heat response.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal static class RivalMechanics
    {
        static readonly Mesh[] fitted=new Mesh[Roster.Names.Length];
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset()=>System.Array.Clear(fitted,0,fitted.Length);

        internal static void Fit(Transform root,Transform[] bones,int slot)
        {
            if(slot!=5 && slot!=6 && slot!=8 && slot!=14 && slot!=17)return;
            var mesh=root.Find("Runner").GetComponent<SkinnedMeshRenderer>().sharedMesh;
            if(fitted[slot]==mesh)return;
            var kit=new Kit(mesh);
            switch(slot)
            {
                case 5:kit.Pepper();break;
                case 6:kit.Toast();break;
                case 8:kit.Sago();break;
                case 14:kit.Papaya();break;
                case 17:kit.Mint();break;
            }
            kit.Seal(mesh);
            fitted[slot]=mesh;
        }

        sealed class Kit
        {
            const int Ink=0x182239, Steel=0x394B68, Alloy=0x92AAC0, Ivory=0xFFF1D8,
                Cool=0x5DE9F3, Lamp=0x1000000, Ice=0x9CFFFF|Lamp;
            readonly List<Vector3> p=new List<Vector3>(),n=new List<Vector3>(),rest=new List<Vector3>();
            readonly List<Vector2> uv=new List<Vector2>();
            readonly List<Vector2> ao=new List<Vector2>();
            readonly List<Color32> paint=new List<Color32>();
            readonly List<BoneWeight> weights=new List<BoneWeight>();
            readonly List<int> triangles=new List<int>();
            public Kit(Mesh mesh)
            {
                mesh.GetVertices(p);mesh.GetNormals(n);mesh.GetColors(paint);
                mesh.GetUVs(0,uv);mesh.GetUVs(1,rest);mesh.GetUVs(2,ao);
                weights.AddRange(mesh.boneWeights);
                mesh.GetTriangles(triangles,0);
            }
            public void Seal(Mesh mesh)
            {
                mesh.SetVertices(p);mesh.SetNormals(n);mesh.SetColors(paint);
                mesh.SetUVs(0,uv);mesh.SetUVs(1,rest);
                if(ao.Count>0)mesh.SetUVs(2,ao);
                mesh.boneWeights=weights.ToArray();
                mesh.SetTriangles(triangles,0);
            }
            void Tri(int a,int b,int c)
            {
                triangles.Add(a);triangles.Add(b);triangles.Add(c);
            }
            void Add(int joint,int color,Vector3 point,Vector3 normal)
            {
                var v=point*.001f;
                p.Add(v);rest.Add(v);n.Add(normal);
                if(ao.Count>0)ao.Add(Vector2.zero);
                uv.Add(new Vector2(Mathf.Abs(normal.x)>.71f?v.z:v.x,Mathf.Abs(normal.y)>.74f?v.z:v.y));
                paint.Add(new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,
                    (byte)((color&Lamp)!=0?191:128)));
                weights.Add(new BoneWeight{boneIndex0=joint,weight0=1});
            }

            // Closed, tapered elliptical shell. Duplicate each cap perimeter
            // so a bevel catches a highlight without shading across the face.
            static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
            void Shell(int bone,int c,Vector3 a,Vector3 b,float w,float h,
                float taper=1,float bevel=5,int count=12)
            {
                Vector3 delta=b-a,axis=delta.normalized;
                Vector3 u=Vector3.Cross(Mathf.Abs(axis.y)>.86f ? Vector3.forward : Vector3.up,axis).normalized;
                Vector3 v=Vector3.Cross(axis,u);
                float length=delta.magnitude;
                float r=Mathf.Min(bevel,length*.42f,Mathf.Min(w,h)*Mathf.Min(1,taper)*.44f);
                int first=p.Count;
                for(int j=0;j<count;j++)
                {
                    float theta=Mathf.PI*2*j/count;
                    float x=Mathf.Cos(theta),y=Mathf.Sin(theta);
                    Vector3 radial=u*(x*w)+v*(y*h);
                    Vector3 outward=(u*(x/w)+v*(y/h)).normalized;
                    Vector3 side=(outward-axis*((taper-1)*Vector3.Dot(outward,radial)/length)).normalized;
                    Vector3 inset=r*(u*x+v*y);
                    Add(bone,c,a+radial-inset,-axis);
                    Add(bone,c,a+radial-inset,(side-axis*1.55f).normalized);
                    Add(bone,c,a+radial+axis*r,side);
                    Add(bone,c,b+radial*taper-axis*r,side);
                    Add(bone,c,b+radial*taper-inset,(side+axis*1.55f).normalized);
                    Add(bone,c,b+radial*taper-inset,axis);
                    int here=first+j*6,next=first+(j+1)%count*6;
                    for(int k=1;k<4;k++)
                    {
                        Tri(here+k,next+k,here+k+1);
                        Tri(here+k+1,next+k,next+k+1);
                    }
                    if(j>0&&j<count-1){Tri(first,next,here);Tri(first+5,here+5,next+5);}
                }
            }
            void Port(int bone,int c,float x,float y,float z,float end,float r,float h,
                float taper=1,float bevel=5,int sides=12)
                => Shell(bone,c,V(x,y,z),V(x,y,end),r,h,taper,bevel,sides);
            void Strut(int bone,int c,float x,float low,float high,float z,float rx,float rz,
                float taper=1,float bevel=5,int sides=12)
                => Shell(bone,c,V(x,low,z),V(x,high,z),rx,rz,taper,bevel,sides);
            void Hub(int bone,int c,int side,float inner,float outer,float y,float z,float radius,int sides=12)
                => Shell(bone,c,V(inner*side,y,z),V(outer*side,y,z),radius,radius,.97f,5,sides);

            public void Sago()
            {
                const int red=0xFA4A35, porcelain=0xF1E5D4;
                // Omit only the two rigid brow bars. MechActing articulates
                // their replacements independently around the curved dome.
                int keep=0;
                for(int i=0;i<triangles.Count;i+=3)
                {
                    int j=triangles[i];
                    if(weights[j].boneIndex0==0 && paint[j].r==24 && p[j].y>1.757f)continue;
                    for(int k=0;k<3;k++)triangles[keep++]=triangles[i+k];
                }
                triangles.RemoveRange(keep,triangles.Count-keep);
                // The canister is parented to the pelvis on this model.
                // A telescopic spindle stays inside the neck as the head turns.
                Strut(63,Ink,0,1460,1590,-31,85,84,.79f);
                Strut(63,red,0,1491,1527,-31,103,104,1.03f);
                // A pressure dial on the rounded front cover.
                Port(63,Steel,0,1260,46,170,90,90,.95f,10,16);
                Port(63,red,0,1260,163,181,76,76,.98f,6,16);
                Port(63,Ink,0,1260,178,185,59,59,1,3,16);
                Shell(63,Ice,V(-5,1254,186),V(32,1286,186),6,6,.76f,2,8);
                Port(63,Ivory,0,1260,182,197,14,14);
                Port(63,Steel,0,1140,-133,-230,124,125,.94f,14,16);
                Port(63,red,0,1140,-222,-248,103,103,1,8,16);
                Port(63,porcelain,0,1140,-246,-261,77,77,.95f,5,16);
                Port(63,Ink,0,1140,-258,-268,39,39,1,3,10);
                Port(63,Ice,0,1140,-267,-270,25,25);
                for(int s=-1;s<=1;s+=2)
                {
                    int t=s<0?57:62, f=t-2;
                    Hub(0,Steel,s,137,177,1676,-38,62);
                    Hub(0,red,s,174,191,1676,-38,46);
                    Hub(0,Ivory,s,190,194,1676,-38,24);
                    int arm=s<0?24:48;
                    Shell(arm,Steel,V(s*217,1455,-65),V(s*461,1455,-73),34,34,.84f,6);
                    Hub(arm,Steel,s,184,265,1455,-65,65,16);
                    Shell(arm,porcelain,V(s*242,1455,-65),V(s*350,1455,-70),63,63,.76f,10);
                    Shell(arm,red,V(s*332,1455,-70),V(s*360,1455,-70),52,52,.93f,6);
                    // Turn the exposed rods into pneumatic rams. The dark
                    // lower bearing still swivels freely above the greave.
                    float x=114*s;
                    Strut(t,Steel,x,532,902,-35,34,34,1.34f);
                    Strut(t,Alloy,x,564,737,-35,39,39);
                    Strut(t,porcelain,x,695,866,-34,51,52,1.15f,12);
                    Strut(t,red,x,701,725,-34,54,54);
                    Hub(t,Ink,s,61,162,542,-36,55);
                    Hub(t,red,s,158,174,542,-36,41);
                    Hub(t,Ivory,s,171,181,542,-36,23);
                    Strut(f,Ink,x,6,41,3,73,118,.99f,10,16);
                    Port(f,porcelain,x,69,-43,107,72,53,.86f,20,16);
                    Strut(f,red,x,92,123,-38,64,65,.94f);
                }
            }

            public void Toast()
            {
                const int honey=0xFFB153, copper=0xC54425;
                // The inner camera carriage used to push a white triangle
                // through the front of the chest each time the head tilted.
                for(int j=0;j<p.Count;j++)
                {
                    Vector3 v=p[j];
                    if(weights[j].boneIndex0!=0 || paint[j].r!=250 || v.y>=1.55f)continue;
                    v.z-=.6f*(1.55f-v.y);
                    p[j]=rest[j]=v;
                }
                // One long-focus lens and two directional aerials.
                Port(0,Steel,0,1621,20,76,57,57,.9f,7,16);
                Port(0,honey,0,1621,68,81,45,45,1,4,16);
                Port(0,Ink,0,1621,80,86,36,36,1,2,16);
                // The diaphragm, iris and corneal highlight move inside this rim.
                // Anchor the large power shell to a telescoping core.
                // Hip socket stays with the pelvis during a torso twist.
                Strut(63,Steel,0,899,1058,-25,138,114,.91f,17,12);
                Strut(52,Ink,0,951,1326,-18,93,96,1,11,12);
                Strut(52,copper,0,1062,1120,-18,116,112,.94f,9,12);
                Strut(52,honey,0,1074,1093,-18,120,116,1,4,12);
                Port(50,Ink,0,1290,-124,-188,117,125,.85f,10,10);
                Port(50,Steel,0,1286,-171,-210,58,62,.91f,8,10);
                Port(50,copper,0,1286,-205,-218,39,39,.96f,4,10);
                Port(50,Ivory,0,1286,-216,-221,24,24,1,2,10);
                for(int s=-1;s<=1;s+=2)
                {
                    int t=s<0?57:62, f=t-2;
                    float x=s*114;
                    Shell(50,copper,V(63*s,1151,-116),V(95*s,1398,-167),49,53,1.05f,12);
                    Shell(50,honey,V(66*s,1172,-119),V(92*s,1369,-163),52,57,1.06f,9);
                    Hub(t,Ink,s,60,160,969,-36,85);
                    Hub(t,honey,s,158,183,969,-36,70);
                    Hub(t,copper,s,179,190,969,-36,41,8);
                    // Offset the link to trace the original reversed hock.
                    Shell(t,Steel,V(x,955,-31),V(x,639,138),38,44,.91f);
                    Shell(t,honey,V(x,894,-9),V(x,750,76),57,61,.93f,11,10);
                    Hub(t,Ink,s,64,169,653,148,67);
                    Hub(t,copper,s,167,178,653,148,53);
                    Hub(t,Ivory,s,177,184,653,148,32,8);
                    Shell(t,Steel,V(x,645,140),V(x,542,-36),44,46,1.02f,9,10);
                    Shell(t-1,Ink,V(x,542,-36),V(x,576,40),48,48,.96f,7,10);
                    Shell(t-1,Steel,V(x,582,37),V(x,112,-73),38,42,.94f);
                    Shell(t-1,Ivory,V(x,459,-3),V(x,239,-47),54,55,.87f,11,8);
                    Shell(t-1,copper,V(x,263,-42),V(x,237,-48),52,53,.95f,5,8);
                    Strut(f,Ink,x,7,31,-42,80,126,1,9,10);
                    Strut(f,honey,x,40,104,-64,66,77,.86f,13,10);
                }
            }

            public void Papaya()
            {
                const int orange=0xF66635, auburn=0xA4361B, jade=0x40F0E2;
                // The scanner travels down an unlit track. Leave its housing
                // intact but extinguish the baked-in line behind the moving lens.
                for(int i=0;i<paint.Count;i++)
                    if(weights[i].boneIndex0==0 && paint[i].a==191)
                        paint[i]=new Color32(10,21,39,128);
                for(int s=-1;s<=1;s+=2)
                {
                    Hub(0,Ink,s,85,111,1772,-28,58,8);
                    Hub(0,orange,s,104,124,1772,-28,48,8);
                    Hub(0,jade,s,123,128,1772,-28,25,8);
                    Strut(0,Steel,s*59,1704,1811,39,8,9,1,3,8);
                    // Swept intake ports on the orange radiator. Both endpoints
                    // follow the triangular panel instead of the lumbar joint.
                    Shell(1,auburn,V(34*s,1517,62),V(138*s,1651,66),17,24,.96f,6,8);
                    Shell(1,Ink,V(41*s,1524,79),V(133*s,1644,81),11,11,1,4,8);
                    Shell(1,jade,V(93*s,1592,89),V(127*s,1636,91),6,6,1,2,8);
                    Shell(1,Steel,V(74*s,1370,-138),V(119*s,1570,-205),51,52,1.17f,8,8);
                    Shell(1,orange,V(80*s,1392,-146),V(114*s,1544,-197),57,60,1.18f,10,8);
                    int t=s<0?57:62;
                    float x=114*s;
                    Hub(t,Steel,s,37,166,963,-37,73,10);
                    Hub(t,orange,s,163,188,963,-37,52,10);
                    Hub(t,jade,s,185,192,963,-37,25,10);
                    Shell(t,Ink,V(x,542,-36),V(x,939,-36),35,39,1.29f,6,8);
                    Shell(t,orange,V(x,707,-36),V(x,905,-36),52,61,1.32f,12,8);
                    Strut(t,auburn,x,724,745,-36,57,67,1.04f,4,8);
                    Strut(t,jade,x+32*s,566,728,-26,15,15,1,3,8);
                    Hub(t,Steel,s,56,166,542,-36,58,10);
                    Hub(t,orange,s,162,179,542,-36,45,10);
                    Hub(t,Ink,s,174,185,542,-36,28,8);
                    Port(t,orange,x,550,-37,27,49,46,.85f,9,8);
                }
                Strut(63,Ink,0,924,1055,-37,93,81,1.12f,12,10);
                Strut(50,Steel,0,1026,1390,-33,105,115,.88f,15,10);
                Strut(50,orange,0,1047,1123,-36,134,124,.93f,8,8);
                Strut(50,Alloy,0,1203,1226,-33,102,113,1,4,10);
                Strut(50,auburn,0,1286,1354,-33,111,111,1.11f,6,8);
                Port(1,Ink,0,1591,57,105,54,54,.97f,8,6);
                Port(1,jade,0,1591,104,113,37,37,.92f,4,6);
                Port(1,Steel,0,1591,110,117,20,20,1,2,6);
            }

            public void Mint()
            {
                const int mint=0x42DCCA, marine=0x087C84;
                // Curved ear shells echo the round shoulder sockets. The
                // visor sits clear of the shell and follows the original eye spacing.
                Port(0,marine,0,1683,42,101,105,73,.98f,12,20);
                Port(0,Ink,0,1683,96,108,98,64,.97f,5,20);
                for(int s=-1;s<=1;s+=2)
                {
                    Hub(0,Ivory,s,78,116,1716,-13,68,16);
                    Hub(0,marine,s,109,129,1716,-13,52,16);
                    Hub(0,mint,s,126,137,1716,-13,34,16);
                    // Eyes and mouth share the articulated display in MechActing.
                    Shell(50,marine,V(68*s,1286,-145),V(78*s,1531,-167),66,67,.96f,20);
                    Shell(50,Ivory,V(67*s,1310,-158),V(77*s,1516,-176),61,63,.93f,16);
                    Shell(50,Ink,V(69*s,1274,-148),V(69*s,1305,-151),50,49,1.02f,5);
                    int t=s<0?57:62;
                    float x=s*114;
                    // Rounded thigh cowls with a floating white knee cup.
                    Strut(t,marine,x,546,1010,-36,38,39,1.26f);
                    Strut(t,Ivory,x,617,836,-36,46,46,1.15f,8,16);
                    Strut(t,mint,x,752,988,-36,59,62,1.28f,16,16);
                    Strut(t,Ink,x,752,796,-36,61,65,1.04f,9,16);
                    Hub(t,Ink,s,49,165,542,-36,57,16);
                    Hub(t,mint,s,164,183,542,-36,48,16);
                    Hub(t,Ivory,s,180,188,542,-36,25,16);
                    Port(t,Ivory,x,545,-45,33,54,57,.89f,18,16);
                }
                Port(50,Ink,0,1121,99,128,42,55,1,6);
                Port(50,mint,0,1121,126,136,29,36,.95f,4);
                Port(50,Ice,0,1121,133,138,17,24);
                // Split power cell spans the undercarriage above the hip axes.
                Strut(63,Steel,0,933,1067,-42,122,96,1.14f,19,16);
                Strut(63,Ivory,0,970,1002,-42,146,111,.99f,9,16);
            }

            public void Pepper()
            {
                const int scarlet=0xF43541, wine=0x901A3A, violet=0x421E42;
                // Seat the arm pistons within the jacket during two-hand poses.
                for(int j=0;j<p.Count;j++)
                {
                    int joint=weights[j].boneIndex0;
                    if((joint!=24 && joint!=48) || paint[j].r!=244)continue;
                    Vector3 v=p[j];
                    float k=Mathf.Lerp(.78f,1f,Mathf.InverseLerp(.33f,.41f,Mathf.Abs(v.x)));
                    v.y=1.455f+(v.y-1.455f)*k;
                    v.z=-.065f+(v.z+.065f)*k;
                    p[j]=rest[j]=v;
                }
                Strut(52,Ink,0,978,1218,-20,117,99,1.03f,8);
                Strut(52,violet,0,1062,1142,-20,142,120,1.07f,9);
                Strut(52,Cool,0,1093,1112,-20,150,126,1.01f,4);
                Port(63,Ink,0,1005,68,119,68,51,.94f,8,8);
                Port(63,scarlet,0,1005,117,127,50,36,.89f,4,8);
                Port(63,Ice,0,1005,124,130,29,9,.96f,2,8);
                // A compact fan pack with two lateral scoops, kept below
                // the collar so the helmet can turn and the stock can recoil.
                Port(50,Ink,0,1323,-163,-216,133,126,.93f,14,16);
                Port(50,wine,0,1323,-209,-237,108,108,1,7,16);
                Port(50,Steel,0,1323,-232,-245,82,82,.93f,6,16);
                Port(50,Cool,0,1323,-239,-249,42,42,1,3,8);
                for(int s=-1;s<=1;s+=2)
                {
                    int t=s<0?57:62;
                    float x=114*s;
                    Hub(0,violet,s,118,140,1660,-7,43);
                    Hub(0,scarlet,s,138,147,1660,-7,33);
                    Hub(0,Cool,s,146,149,1660,-7,19);
                    Shell(50,scarlet,V(103*s,1182,-131),V(129*s,1435,-160),45,58,.91f,12,10);
                    Hub(t,Ink,s,136,212,968,-23,85,12);
                    Hub(t,scarlet,s,205,225,968,-23,70,12);
                    Hub(t,wine,s,222,233,968,-23,43,12);
                    Hub(t,Cool,s,230,238,968,-23,27,12);
                    // Tie the fork to the actual rig pivot. The pivot and
                    // front kneecap share a joint as the shin swings away.
                    Shell(t,Ink,V(x,540,-36),V(x+7*s,739,-28),39,43,1.13f);
                    Hub(t,Ink,s,57,173,542,-36,63);
                    Hub(t,wine,s,170,184,542,-36,46);
                    Hub(t,Cool,s,182,189,542,-36,26);
                    Port(t,scarlet,x,549,-23,50,56,58,.82f,12,8);
                }
            }
        }
    }
}
