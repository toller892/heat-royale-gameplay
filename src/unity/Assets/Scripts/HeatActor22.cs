using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        float still22,stamp22,wipe22,stroke22;
        int held22;
        internal float BrowWipe22=>wipe22;

        // An idle beat is confined to the non-firing arm. It is addressed in
        // simulation time and never edits the receiver, sight, camera or capsule.
        void WipeBrow22(float now,float dt,float celsius,bool show=false)
        {
            int item=owner!=null&&owner.armed?propId[weapon]:0;
            bool reset=show||owner==null||owner.id!=0||!owner.alive||!Root.gameObject.activeInHierarchy||
                item!=held22||now<stamp22||now-stamp22>.35f||celsius<60||!owner.grounded||
                owner.hit>0||owner.shot>0||owner.sip>0||owner.dash>0||owner.trigger>0||
                owner.Reloading||quickLob>0||owner.bombCD>.1f||aim01>.001f||studyId!=0||
                owner.armed&&(weapon==4||Keris19||owner.weapon!=weapon);
            stamp22=now;held22=item;
            if(reset){still22=wipe22=0;return;}
            bool idle=owner.velocity.sqrMagnitude<.09f&&Abs(owner.yawRate)<14&&
                Abs(owner.pitch)<22&&owner.wallFold<.12f;
            if(!idle){
                still22=0;
                wipe22=MoveTowards(wipe22,0,dt*9);
                if(wipe22<=0)return;
            }
            else still22+=dt;
            if(idle)stroke22=Repeat(still22,12.8f+.19f*Look)-2.91f;
            float u=stroke22;
            if(idle)wipe22=Smooth(0,.43f,u)*(1-Smooth(.812f,1.31f,u));
            if(wipe22<=0)return;
            float brush=Smooth(.349f,.89f,u),arc=Sin(PI*brush);
            var fingers=Digits11.Blend(Digits11.Cup,Digits11.Hook,.59f+.19f*arc);
            if(firstPerson)
            {
                // Roll the wrist up from the left and skim the top edge of
                // the lens. Keep the centre unobstructed even at narrow FOV.
                float f=Tan(.5f*handLens.fieldOfView*Deg2Rad);
                float x=-.378f+.241f*wipe22-.119f*brush;
                var p=V(x*Clamp(handLens.aspect/1.58f,.84f,1.24f),.187f*f-.014f*arc,.389f-.049f*arc);
                var rotation=Quaternion.Euler(-24+9*brush,64-17*brush,75+14*brush);
                leftHand.Act11(p,variant==1?.74f:.68f,rotation,fingers,wipe22);
            }
            else runner.Brow22(brush,arc,fingers,wipe22);
        }
    }

    internal sealed partial class CastRig
    {
        Quaternion[] browPose22;
        internal void Brow22(float brush,float arc,Digits11 shape,float weight)
        {
            // Blend from the regular IK result, including the clavicle and
            // upper arm. The hand follows the actor's own head socket.
            var head=bones[0];
            head.rotation=Quaternion.Slerp(head.rotation,root.rotation*
                Quaternion.Euler(9+6*arc,-8-6*brush,3*arc)*rest[0],weight*.68f);
            var brow=root.InverseTransformPoint(head.position);
            Vector3 local=brow+new Vector3(-.091f-.124f*brush,.10f+.012f*arc,
                .158f+.032f*(1-arc)+(identity>=3?.044f:0));
            browPose22??=new Quaternion[24];
            for(int k=0;k<24;k++)browPose22[k]=bones[k+2].localRotation;
            ActLeft11(local,Quaternion.Euler(-12+15*brush,92-11*brush,84+12*arc),shape,1);
            for(int k=0;k<24;k++){
                var b=bones[k+2];
                b.localRotation=Quaternion.Slerp(browPose22[k],b.localRotation,weight);
            }
        }
    }

    public sealed partial class ShotFX
    {
        const int WakeSteps22=11;
        struct Wake22{internal Vector3 center,lateral;internal float born,speed;}
        readonly Wake22[] wake22=new Wake22[16*WakeSteps22];
        readonly int[] wakeSize22=new int[16];

        // Keep a short history of actual world positions. Turns leave a
        // curved trace. An abrupt relocation or a respawn starts a fresh one.
        void TraceWake22(int id,Vector3 p,Vector3 velocity)
        {
            int first=id*WakeSteps22,count=wakeSize22[id];
            if(count>0){
                float dt=warmTime-wake22[first].born;
                if(dt<.019f)return;
                if(dt>.095f||(wake22[first].center-p).sqrMagnitude>1.69f)count=0;
            }
            var sideways=Vector3.Cross(Vector3.up,velocity);
            float speed=sideways.magnitude;
            if(speed<.38f)return;
            int limit=Min(count,WakeSteps22-1);
            for(int j=limit;j>0;j--)wake22[first+j]=wake22[first+j-1];
            wake22[first]=new Wake22{center=p,lateral=sideways/speed,born=warmTime,speed=speed};
            wakeSize22[id]=limit+1;
        }

        void DrawWake22(int id)
        {
            int first=id*WakeSteps22;
            for(int side=-1;side<=1;side+=2)
            {
                Vector3 previous=default;
                float previousWidth=0;
                for(int k=0;k<wakeSize22[id];k++){
                    var sample=wake22[first+k];
                    float t=Clamp01((warmTime-sample.born)/.24f);
                    float depth=Z(sample.center);
                    if(t>=1||depth<=.66f||depth>23)break;
                    float flow=Sin(sample.born*14+id+side*1.3f);
                    float alpha=InverseLerp(.9f,2,depth)*InverseLerp(23,16,depth)*
                        InverseLerp(.9f,5.4f,sample.speed)*(1-t)*(1-t);
                    var p=sample.center+sample.lateral*(side*(.264f+.114f*t+.018f*flow))+
                        Vector3.up*(-.426f+.098f*flow+.23f*t*t);
                    float width=Clamp(.042f/(depth*pixel),1,11)*(1-t);
                    if(k>0){
                        Stroke(previous,p,previousWidth*2.5f,width*2.5f,C(glow[1],alpha*.27f));
                        Stroke(previous,p,previousWidth,width,C(glow[1],alpha*.93f));
                        Stroke(previous,p,previousWidth*.46f,width*.46f,C(fire[3],alpha));
                    }
                    previous=p;previousWidth=width;
                }
            }
        }
    }
}
