using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class ShotFX
    {
        void EnergyPath(ArsenalFX.Burst b,float age)
        {
            int id=b.id,g=b.rank;
            bool optic=Arsenal.IsScope(id),fan=id>=11&&id<=20||id==82;
            bool guide=id>=61&&id<=70;
            float fade=(1-age*age)*(b.own?1:.61f);
            float k=(b.own?1:.62f)*(b.secondary?.65f:1);
            Color core=ArsenalFX.Swatch(id);
            Color grade=g<2?Color.Lerp(core,Color.white,.69f):Arsenal.Tint(g);
            if(g==6)grade=id==86?Art.Tint("CBFFFF"):id==89?Art.Tint("34EEEC"):Art.Tint("CAA5FF");
            Color glint=Color.Lerp(core,Color.white,.84f);
            float w=k*(guide?4:optic?8:fan?5.3f:7.7f)*(1-.5f*age);
            float travel=optic?.29f:guide?.7f:fan?.61f:.51f;
            float tip=Mathf.Clamp01(age/travel+.03f);
            float tail=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.32f,1,age));
            var a=b.start;var e=b.end;
            if(Z(a)<.18f&&Z(e)<.18f)return;
            if(Z(a)<.18f)
            {
                // A scoped first-person muzzle can sit behind the eye. Move
                // to the first visible point without painting across the HUD.
                a=Vector3.Lerp(a,e,Mathf.InverseLerp(Z(a),Z(e),.43f));
            }
            if(Z(e)<.18f)e=Vector3.Lerp(e,a,Mathf.InverseLerp(Z(e),Z(a),.43f));
            Vector3 prev=Along(a,e,tail);
            bool kit=guide||id==33||id==37||id==38;
            bool chord=id==2||id==14||id==19||id==35||id==85;
            bool electric=id==87||id==83||id==32;
            int cuts=electric?14:chord?19:kit?13:8;
            float phase=b.age*18;
            var dir=Vector3.Cross(forward,e-a).normalized;
            if(dir.sqrMagnitude<.5f)dir=right;
            for(int j=1;j<=cuts;j++)
            {
                float f=Mathf.Lerp(tail,1,(float)j/cuts);
                var q=Along(a,e,f);
                var px=pixel*Z(q);
                float radius=px*Mathf.Sin(f*Mathf.PI);
                if(j<cuts&&electric)q+=Rad(j*2.39996f+phase)*radius*(id==87?18:7)*k;
                if(j<cuts&&chord)q+=dir*(radius*(id==14?28:10)*Mathf.Sin(f*14+phase)*k);
                float v=fade*(kit&&j%3==0?.16f:1);
                if(f>tip+.1f&&!optic)v*=.31f;
                if(b.own&&!b.secondary)Stroke(prev,q,w*1.4f,w*1.35f,C(core*.18f,v*.62f));
                Stroke(prev,q,w*2.4f,w*2.13f,C(core,v*.32f));
                Stroke(prev,q,w,w*.93f,C(core,v));
                Stroke(prev,q,w*.43f,w*.42f,C(glint,v));
                if(g>=2)
                {
                    float radiusPx=k*(g+2.3f);
                    var offset=Rad(phase+f*(optic?6:13))*radiusPx;
                    Stroke(prev+offset*(pixel*Z(prev)),q+offset*px,2*k,1.4f*k,C(grade,v));
                    if(j%3==0&&g>=3)
                        Spark09(q-offset*px,grade,4.35f*k,v,phase);
                    if(!b.secondary&&g>=4&&j%4==0)
                        Ring(q,w*1.42f+3*k,1.62f,C(grade,v*.93f),j+phase,4.47f);
                }
                prev=q;
            }
            if(!b.secondary&&(id==13||id==14||id==15||id==82||id==17))
            {
                float r=(8+age*114)*k;
                var p=Vector3.Lerp(a,e,Mathf.SmoothStep(.1f,1,age));
                if(id==15)
                {
                    var x=right*(r*pixel*Z(p));var y=up*(r*pixel*Z(p)*.7f);
                    Stroke(p-x-y,p+x-y,4,4,C(core,fade));Stroke(p-x+y,p+x+y,4,4,C(core,fade));
                    Stroke(p-x-y,p-x+y,4,4,C(core,fade));Stroke(p+x-y,p+x+y,4,4,C(core,fade));
                }
                else for(int i=0;i<3;i++)
                {
                    float angle=i*2.0944f+phase*.48f;
                    Ring(p,r,6*k,C(core,fade),angle,1.8f);
                    Ring(p,r-2,1.9f*k,C(grade,fade),angle,1.45f);
                }
            }
            if(tip<1)
            {
                var q=Along(a,e,tip);
                Body09(id,g,b.own,q,b.age,Mathf.Min(b.secondary?.65f:1,(1-tip)*6.5f));
            }
        }
    }
}
