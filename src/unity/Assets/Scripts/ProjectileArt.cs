using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        // An authored form for every projectile type. Its outline, negative
        // space and internal markings survive at common rank and in shadow.
        internal bool study;
        enum Form09 { Rail, Coil, Lantern, Sail, Notes, Claw, Drum, Ticket, Tile, Drill,
            Leaf, Skewer, Dragon, Vortex, Slab, Popcorn, Steam, Firework, Fang, Disc,
            Stick, Bolt, Arrow, Wing, Roll, Bubble, Ball, Parcel, Chime, Shard,
            Aperture, Flower, Cog, Ring, Moon, Drop, Kite, Koi, Star, Pepper, Sun, Glacier, Thunder, Whale, Feather }
        static Form09 FlightForm(int id)
        {
            switch(id)
            {
                case 1:case 72:return Form09.Rail;
                case 2:case 58:case 61:return Form09.Coil;
                case 3:case 36:case 68:return Form09.Lantern;
                case 4:case 66:return Form09.Sail;
                case 5:case 38:case 63:return Form09.Notes;
                case 6:case 26:return Form09.Claw;
                case 7:case 13:case 70:return Form09.Drum;
                case 8:case 79:return Form09.Ticket;
                case 9:case 41:case 64:return Form09.Tile;
                case 10:return Form09.Drill;
                case 11:case 76:return Form09.Leaf;
                case 12:case 54:return Form09.Skewer;
                case 14:case 67:return Form09.Vortex;
                case 15:case 42:case 75:return Form09.Slab;
                case 16:case 57:case 62:return Form09.Popcorn;
                case 17:case 82:return Form09.Steam;
                case 18:case 53:case 59:return Form09.Firework;
                case 19:return Form09.Fang;
                case 20:case 24:return Form09.Disc;
                case 21:return Form09.Stick;
                case 22:case 78:return Form09.Bolt;
                case 23:case 37:case 80:return Form09.Arrow;
                case 25:case 32:return Form09.Wing;
                case 27:return Form09.Roll;
                case 28:case 60:case 73:return Form09.Bubble;
                case 29:case 46:case 55:return Form09.Ball;
                case 30:case 47:case 65:return Form09.Parcel;
                case 31:case 35:return Form09.Chime;
                case 34:case 69:case 71:case 74:return Form09.Shard;
                case 33:return Form09.Aperture;
                case 39:return Form09.Flower;
                case 40:return Form09.Cog;
                case 43:case 51:return Form09.Ring;
                case 44:return Form09.Moon;
                case 45:case 52:case 56:case 77:return Form09.Drop;
                case 48:return Form09.Kite;
                case 49:return Form09.Koi;
                case 50:case 84:return Form09.Star;
                case 81:return Form09.Pepper;
                case 92:return Form09.Arrow;
                case 91:case 83:return Form09.Sun;
                case 85:return Form09.Dragon;
                case 86:return Form09.Glacier;
                case 87:return Form09.Thunder;
                case 88:return Form09.Whale;
                case 89:return Form09.Feather;
                default:return Form09.Rail;
            }
        }
        void Spark09(Vector3 p,Color c,float size,float alpha,float theta)
        {
            var v=Rad(theta)*size*pixel*Z(p);
            var h=Vector3.Cross(v,forward)*.55f;
            Quad(p-v,p+h,p-h,p+v,C(c,alpha),C(Color.white,alpha));
        }
        void Body09(int id,int grade,bool local,Vector3 p,float age,float scale)
        {
            float z=Z(p);
            if(z<.27f||z>(local?206:58))return;
            float span=pixel*z;
            if(Mathf.Abs(Vector3.Dot(p-eye,up))>span*448||Mathf.Abs(Vector3.Dot(p-eye,right))>span*970)return;
            var form=FlightForm(id);
            float size=scale*(local?1:.64f)*(11.7f+id%4+grade*.63f)*Mathf.Clamp(1.15f-z*.017f,.43f,1.1f);
            if(local)size*=study?(id==89?1.42f:1.94f):(id==89?1.03f:1.22f);
            float alpha=Mathf.Clamp01(scale*1.5f)*(local?1:.86f);
            if(size<1)return;
            float phase=age*(id%2==0?-1:1)*(3+id%6);
            float yaw=.28f*Mathf.Sin(phase+id);
            if(form==Form09.Drill||form==Form09.Cog||form==Form09.Star||form==Form09.Flower||
               form==Form09.Tile||form==Form09.Vortex||form==Form09.Roll||form==Form09.Leaf)yaw=phase;
            var dx=Rad(yaw)*span*size;
            var dy=Rad(yaw+1.5707963f)*span*size;
            Vector3 At(float x,float y)=>p+dx*x+dy*y;
            var tint=ArsenalFX.Swatch(id);
            var trim=grade>1?Arsenal.Tint(grade):Color.Lerp(tint,Color.white,.74f);
            if(grade==6)trim=id==85?Art.Tint("FFD829"):id==86?Art.Tint("CCFFFF"):id==87?Art.Tint("FFF65A"):id==88?Art.Tint("50C4FF"):Art.Tint("20EDE6");
            var paint=C(tint,alpha);
            var edge=C(tint*.35f,alpha);
            var shine=C(Color.Lerp(tint,Color.white,.62f),alpha);
            var light=C(Color.white,alpha);
            var accent=C(trim,alpha);
            void Line(float x,float y,float u,float v,float w,Color c)=>Stroke(At(x,y),At(u,v),size*w,size*w,c);
            void Tri(float a,float b,float x,float y,float u,float v,Color c,Color e)
                =>Quad(At(a,b),At(a,b),At(x,y),At(u,v),c,e);
            void Box(float a,float b,float x,float y,Color c,Color e)
                =>Quad(At(a,b),At(x,b),At(a,y),At(x,y),c,e);
            void Bead(float x,float y,float r,Color c)=>Ring(At(x,y),size*r,size*r,c);
            void Rotor(int n,float wing,float extent)
            {
                for(int i=0;i<n;i++)
                {
                    float a=phase+i*6.2831853f/n;
                    var axis=Rad(a)*size*span;
                    var side=Vector3.Cross(forward,axis)*wing;
                    var tip=p+axis*extent;
                    Quad(p,p+side,tip,tip,edge,paint);
                    Quad(p,p-side,tip,tip,accent,light);
                }
            }
            if(local&&scale>.7f)
            {
                Ring(p,size*.72f,size*1.41f,C(edge,alpha*.23f));
                if(grade==6)Ring(p,size*1.14f,size*.46f,C(paint,alpha*.23f));
            }
            if(grade>=4&&local)Ring(p,size*1.31f,1.45f,C(trim,alpha*.76f),phase*1.6f,3.33f);
            switch(form)
            {
                case Form09.Dragon:
                    for(int i=-1;i<=1;i+=2)
                    {
                        Tri(i*.94f,1.05f,i*.72f,-.52f,i*.29f,.17f,accent,paint);
                        Tri(i*1.31f,.34f,i*.38f,-.62f,i*.62f,.14f,light,paint);
                    }
                    Bead(0,-.25f,.62f,paint);Tri(0,1.35f,-.6f,-.16f,.6f,-.16f,light,paint);
                    Bead(0,-.28f,.4f,accent);Tri(-.1f,.58f,-.39f,-.26f,.38f,-.26f,light,accent);
                    break;
                case Form09.Glacier:
                    Rotor(6,.17f,1.39f);
                    Tri(0,1.62f,-.47f,-.27f,.47f,-.27f,light,paint);
                    Tri(0,-1.62f,-.47f,-.27f,.47f,-.27f,accent,edge);
                    Line(0,-1.48f,0,1.32f,.12f,light);break;
                case Form09.Thunder:
                    Ring(p,size*1.03f,size*.22f,paint,phase,4.5f);
                    Ring(p,size*.94f,size*.12f,accent,-phase,3.8f);
                    Tri(.58f,1.35f,-.83f,-.15f,.04f,-.11f,light,paint);
                    Tri(-.6f,-1.28f,.83f,.21f,-.25f,.21f,accent,light);
                    break;
                case Form09.Whale:
                    Tri(-.61f,0,-1.34f,.72f,-1.12f,-.64f,paint,accent);
                    Tri(-.84f,.1f,.15f,.59f,.28f,-.58f,shine,paint);
                    Tri(-.36f,.94f,-.36f,.19f,.38f,.37f,accent,edge);
                    Bead(.32f,.04f,.74f,paint);
                    Ring(At(.33f,0),size*.69f,size*.24f,light,3.56f,2.31f);
                    Bead(.56f,.19f,.16f,edge);Bead(.59f,.23f,.06f,light);
                    Bead(.49f,1.08f,.15f,shine);Bead(.13f,1.24f,.11f,paint);
                    break;
                case Form09.Feather:
                    for(int j=0;j<3;j++)
                    {
                        float y=.22f-.38f*j,x=.82f-.12f*j;
                        Line(0,y-.49f,x,y,.12f,paint);Line(0,y-.49f,-x,y,.12f,paint);
                    }
                    Line(0,-1.33f,0,.66f,.12f,accent);
                    Bead(0,.44f,.82f,paint);Bead(0,.37f,.61f,C(new Color(.12f,.85f,.81f),alpha));
                    Bead(0,.26f,.38f,C(new Color(.14f,.15f,.53f),alpha));Bead(-.11f,.39f,.13f,light);
                    break;
                case Form09.Lantern:
                    Bead(0,0,.81f,edge);Bead(0,0,.72f,paint);Bead(0,0,.48f,accent);
                    Box(-.46f,.58f,.46f,.83f,edge,shine);Box(-.39f,-.75f,.39f,-.55f,edge,shine);
                    Line(0,-.65f,0,-1.19f,.15f,accent);Line(-.28f,-.36f,-.28f,.4f,.15f,light);break;
                case Form09.Disc:case Form09.Drum:case Form09.Aperture:
                    Bead(0,0,1,paint);Bead(0,0,.82f,edge);Ring(p,size*.72f,size*.12f,shine,phase,3.8f);
                    if(form==Form09.Aperture)Rotor(6,.37f,.82f);
                    if(form==Form09.Drum){Line(-.7f,.59f,.65f,-.38f,.17f,accent);Line(.7f,.59f,-.65f,-.38f,.17f,shine);}
                    Bead(0,0,.36f,accent);Bead(0,0,.15f,light);break;
                case Form09.Shard:case Form09.Kite:case Form09.Tile:
                    Tri(0,1.17f,-.66f,0,.66f,0,light,paint);
                    Tri(0,-1.17f,-.66f,0,.66f,0,accent,edge);
                    Tri(.63f,0,0,-1.17f,0,1.17f,edge,shine);
                    if(form==Form09.Kite)Line(0,-.94f,-.47f,-1.48f,.15f,accent);
                    if(form==Form09.Tile)Bead(0,0,.28f,accent);break;
                case Form09.Flower:case Form09.Cog:case Form09.Star:case Form09.Leaf:case Form09.Firework:
                    Rotor(form==Form09.Leaf?4:form==Form09.Star?5:form==Form09.Cog?8:7,form==Form09.Flower?.51f:.24f,1.24f);
                    if(form==Form09.Cog)Ring(p,size*.9f,size*.36f,paint);
                    Bead(0,0,.38f,accent);Bead(0,0,.2f,light);break;
                case Form09.Drill:case Form09.Vortex:case Form09.Roll:
                    for(int j=0;j<3;j++)Ring(p,(.47f+j*.24f)*size,.23f*size,j==2?paint:j==1?accent:shine,phase*2+j*2,4.9f);
                    if(form==Form09.Drill)Rotor(3,.35f,1.18f);
                    Bead(0,0,.22f,light);break;
                case Form09.Moon:case Form09.Ring:case Form09.Coil:
                    Ring(p,size,size*.36f,edge,phase,form==Form09.Moon?4.1f:6.28f);
                    Ring(p,size*.93f,size*.21f,paint,phase,form==Form09.Moon?4.1f:6.28f);
                    Ring(p,size*.77f,size*.095f,light,phase+.23f,3.3f);
                    Spark09(p+Rad(phase)*span*size,trim,size*.45f,alpha,phase);
                    if(form==Form09.Coil)Ring(p,size*.52f,2,accent,-phase,4);break;
                case Form09.Claw:case Form09.Stick:case Form09.Fang:
                    for(int j=-1;j<=1;j++)
                    {
                        if(j==0&&form!=Form09.Claw)continue;
                        float y=form==Form09.Fang?-.07f*j:.38f*j;
                        Tri(y,1.12f,.48f*j-.24f,-.81f,.48f*j+.24f,-.81f,light,paint);
                        Line(.48f*j,-.7f,y,.88f,.11f,accent);
                    }
                    break;
                case Form09.Bolt:
                    Tri(.38f,1.24f,-.75f,-.11f,.03f,-.09f,light,paint);
                    Tri(-.39f,-1.24f,.73f,.24f,-.18f,.21f,accent,light);
                    break;
                case Form09.Wing:case Form09.Sail:case Form09.Arrow:
                    for(int j=-1;j<=1;j+=2)
                    {
                        Tri(j*1.26f,form==Form09.Wing?.65f:-.39f,0,.89f,0,-.48f,accent,paint);
                        Tri(j*.83f,-.19f,0,.57f,0,-.84f,shine,edge);
                    }
                    Line(0,-.55f,0,.78f,.14f,light);break;
                case Form09.Koi:
                    Tri(-.48f,0,-1.13f,.62f,-1.13f,-.62f,paint,accent);Tri(-.74f,0,.33f,.52f,.33f,-.52f,shine,paint);
                    Bead(.33f,0,.54f,paint);Bead(.52f,.14f,.13f,light);break;
                case Form09.Ticket:case Form09.Parcel:case Form09.Slab:
                    Box(-.91f,-.66f,.91f,.66f,edge,paint);
                    Box(-.77f,-.53f,.77f,.53f,paint,shine);
                    Line(-.8f,0,.8f,0,.18f,accent);
                    if(form==Form09.Parcel)Line(0,-.59f,0,.59f,.24f,light);
                    if(form==Form09.Ticket)Line(.53f,-.59f,.53f,.59f,.18f,edge);break;
                case Form09.Rail:case Form09.Sun:case Form09.Chime:
                    if(id==91){
                        Rotor(9,.52f,1.34f);Ring(p,size*1.65f,2.15f,light,-phase,4.2f);
                        Bead(0,0,.64f,accent);
                    }
                    Ring(p,size,1.8f,accent,phase,5.2f);
                    Spark09(p,tint,size*1.24f,alpha,phase);Spark09(p,trim,size*1.24f,alpha,phase+1.57f);
                    Bead(0,0,.29f,light);break;
                case Form09.Notes:
                    Bead(-.49f,-.52f,.39f,paint);Bead(.59f,-.24f,.35f,accent);
                    Line(-.27f,-.53f,-.27f,.65f,.18f,shine);Line(.81f,-.23f,.81f,.94f,.18f,paint);
                    Line(-.27f,.65f,.81f,.94f,.21f,light);break;
                case Form09.Bubble:case Form09.Ball:
                    Bead(0,0,.81f,C(paint,form==Form09.Ball?alpha:.29f*alpha));
                    Ring(p,.91f*size,.21f*size,paint);Ring(p,.84f*size,.12f*size,light,1.51f,1.16f);
                    Bead(-.27f,.29f,.19f,shine);
                    if(form==Form09.Bubble){Bead(.78f,.83f,.23f,accent);Bead(-.67f,-.74f,.16f,shine);}
                    else Ring(p,.49f*size,.11f*size,accent,phase,3.18f);break;
                case Form09.Skewer:
                    Line(-.32f,-1.16f,.32f,1.16f,.17f,light);
                    for(int i=-1;i<=1;i++)Bead(i*.16f,i*.59f,.32f,i==0?paint:accent);break;
                case Form09.Steam:case Form09.Popcorn:
                    Bead(.42f,-.24f,.56f,paint);Bead(-.43f,-.36f,.55f,accent);
                    Bead(0,.37f,.62f,shine);Bead(-.17f,.48f,.28f,light);break;
                case Form09.Pepper:
                    Bead(.21f,.27f,.59f,paint);Tri(-.74f,-1,.79f,.15f,-.38f,.26f,accent,paint);
                    Line(.19f,.65f,.56f,1.13f,.21f,C(Color.green,alpha));Line(-.15f,.41f,-.27f,-.26f,.15f,shine);break;
                default:
                    Tri(0,1.16f,-.65f,-.22f,.65f,-.22f,accent,paint);
                    Bead(0,-.22f,.68f,paint);Bead(-.16f,-.11f,.31f,light);break;
            }
        }
    }
}
