using UnityEngine;
using static UnityEngine.Mathf;
using static HeatRoyale.Digits11;

namespace HeatRoyale
{
    public sealed partial class HeroModel
    {
        // Use the in-play magazine, leave the ammo ledger alone. The magazine
        // must clear both walls of the well before it can start to spin.
        void Cell11(Vector3 spine,float handScale,float unit,float width)
        {
            var seat=V(-.052f,-.123f,.222f);
            var seatRotation=Quaternion.Euler(-4,0,-7);
            float guide=Gate(.201f,.309f,.717f,.819f);
            float turn=Gate(.266f,.41f,.65f,.74f);
            float flight=Flight11(.401f,.631f);
            float rotate=Ramp(.395f,.64f);
            float tap=Beat11(.536f);
            bool toss=studyId is 22 or 47 or 72;
            float spin=studyId==22?720:studyId==72?-360:360;
            var rise=toss?.236f*flight:0;
            var mark=firstPerson?V(-.272f*width,.031f,.795f):spine+V(-.254f,.071f,.329f);
            var home=gun.localPosition+gun.localRotation*((seat+V(-.06f,-.265f,.031f)*guide)*gun.localScale.x);
            if(studyId==1||studyId==65)mark+=V(-.055f*tap,.103f*tap,0)*unit;
            if(studyId==75)mark.y-=.13f*tap*unit;
            var center=Vector3.Lerp(home,mark,turn);
            var angle=Quaternion.Slerp(gun.localRotation*seatRotation,Quaternion.Euler(-19,studyId==38?68*tap:15,13-37*tap),turn);
            var movement=toss?Quaternion.Euler(0,0,spin*rotate):Quaternion.Euler(0,75*Sin(15*studyTime)*turn,0);
            var hand=Quaternion.Euler(-17-17*turn,43,113+27*turn);
            var palm=center+angle*(V(-.033f,-.069f,-.016f)*unit);
            var reach=Gate(.062f,.19f,.814f,.932f)*Holding10;
            var grab=Gate(.132f,.223f,.78f,.862f)*(toss?1-Gate(.36f,.443f,.579f,.657f):1);
            Restage11(palm,hand,Blend(Digits11.Spread,Hook,grab),Seat11.Pin,reach,handScale);
            center+=(Touch11(Seat11.Pin,hand,handScale)-palm)*turn;
            center.y+=unit*rise;
            fresh.localPosition=Quaternion.Inverse(gun.localRotation)*(center-gun.localPosition)/gun.localScale.x;
            fresh.localRotation=Quaternion.Inverse(gun.localRotation)*angle*movement;
            Contact11=fresh.position;
        }
    }
}
