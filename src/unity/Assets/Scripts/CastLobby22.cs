using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    internal sealed partial class CastRig
    {
        static readonly int LobbyPoseID22=Shader.PropertyToID("_Lobby22");
        float idleHeat22,inhale22,sweep22,fan22,brow22,gestureTime22;
        internal float LooseArm22=>Max(sweep22,fan22);
        internal void WaitInSun22(bool show,int preview)
        {
            idleHeat22=inhale22=sweep22=fan22=brow22=gestureTime22=0;
            if(!show||preview!=0)return;
            var stage=Shader.GetGlobalVector(LobbyPoseID22);
            if(stage.x<.5f||stage.z>=.45f)return;
            idleHeat22=1-FaceEase(.015f,.45f,stage.z);
            // Pace and movements follow the runner's personality. Small
            // offsets also prevent a cast change from repeating a gesture.
            float beat=gestureTime22=Repeat(stage.y+(identity==1?0:.153f*identity),
                identity==1?8.8f:8.41f+.27f*(identity%5));
            float rate=3.62f+.115f*(identity%6);
            inhale22=(.5f-.5f*Cos(stage.y*rate+.37f*Sin(stage.y*1.71f)+.72f*identity))*idleHeat22;
            sweep22=idleHeat22*FaceEase(1.13f,1.90f,beat)*(1-FaceEase(2.55f,3.27f,beat));
            brow22=FaceEase(1.82f,2.64f,beat);
            fan22=idleHeat22*FaceEase(4.01f,4.58f,beat)*(1-FaceEase(5.94f,6.62f,beat));
        }
        void LiftChest22()
        {
            if(idleHeat22<=0)return;
            var spine=bones[50];
            spine.position+=root.up*(.013f*inhale22-.004f*idleHeat22);
            spine.rotation=root.rotation*Quaternion.Euler(1.56f*idleHeat22-3.48f*inhale22,
                 -3.7f*fan22+2.35f*sweep22,1.32f*fan22)*Quaternion.Inverse(root.rotation)*spine.rotation;
        }
        internal void CoolBrow22()
        {
            float weight=LooseArm22;
            if(weight<.0001f)return;
            float fan=fan22>0?1:0;
            float pulse=.5f+.5f*Cos((gestureTime22-4.56f)*(10.15f+.31f*(identity%5)));
            var head=bones[0];
            var headMotion=Quaternion.Euler(10*sweep22-4.2f*fan22,3*sweep22+6.4f*fan22,
                -6.6f*sweep22+4.8f*fan22);
            head.rotation=root.rotation*headMotion*Quaternion.Inverse(root.rotation)*head.rotation;
            var at=root.InverseTransformPoint(head.position);
            float space=identity<3?0:.052f;
            float arch=Sin(PI*brow22);
            // Withdraw sideways under the barrel first, then pivot around the
            // elbow. Route the inverted path under the fore-end on the return.
            Vector3 elbow=at+new Vector3(-.39f,-.236f,.135f);
            Vector3 wipe=at+new Vector3(-.082f-.154f*brow22,.108f+.016f*arch,.146f+space-.019f*arch);
            var wave=at+new Vector3(-.297f+.076f*pulse,-.13f+.029f*pulse,.175f+space+.045f*pulse);
            var seat=Vector3.Lerp(elbow,Vector3.Lerp(wipe,wave,fan),FaceEase(.24f,1,weight));
            var pose=Quaternion.Slerp(Quaternion.Euler(-18+21*brow22,95-17*brow22,88+12*arch),
                Quaternion.Euler(-51-23*pulse,48+23*pulse,41-47*pulse),fan);
            var digits=Digits11.Blend(Digits11.Cup,Digits11.Hook,.58f+.17f*arch);
            digits=Digits11.Blend(digits,Digits11.Spread,fan*(.58f+.26f*pulse));
            browPose22??=new Quaternion[24];
            for(int k=0;k<24;k++)browPose22[k]=bones[k+2].localRotation;
            ActLeft11(seat,pose,digits,1);
            float amount=FaceEase(0,.65f,weight);
            for(int k=0;k<24;k++){
                var b=bones[k+2];
                b.localRotation=Quaternion.Slerp(browPose22[k],b.localRotation,amount);
            }
        }
    }
}
