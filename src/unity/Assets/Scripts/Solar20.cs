using System.IO;
using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        const float StarDuration20=10f,SunGrace20=3f,BurnRate20=4f;
        float starAge20=-1,starPitch20,starYaw20;
        Actor sunOwner20;
        bool LocalSunShield23=>starAge20>=0&&starAge20<SunGrace20&&sunOwner20==hero;
        bool sunLift20;
        Vector3 sunDir20;
        Light sunKey20;
        Color priorColor20,priorAmbient20;
        float priorPower20;
        int exposed20;
        static readonly int SolarAxis20=Shader.PropertyToID("_KopiStar20");
        static readonly int SolarTime20=Shader.PropertyToID("_KopiTime20");

        void SolarSplash20(Round08 r,Actor main,Vector3 point)
        {
            foreach(var target in team){
                if(!target.alive||target==main||target==r.owner)continue;
                Vector3 chest=Chest(target);
                if((chest-point).sqrMagnitude<=5.76f&&CanReach(point,chest))
                    Deposit(r.owner,target,5,91,r.style,chest-point,false,r.scale);
            }
        }
        void SummonSun20(Actor owner=null)
        {
            owner??=hero;
            owner.trigger=Mathf.Max(owner.trigger,.16f);
            StartSun20(owner,0,owner==hero?yaw:owner.yaw,owner==hero?pitch:owner.pitch);
        }
        void StartSun20(Actor owner,float age,float heading,float tilt)
        {
            sunOwner20=owner;
            starYaw20=Mathf.DeltaAngle(0,heading);starPitch20=tilt;
            starAge20=age;exposed20=0;
            sunDir20=Quaternion.Euler(-42,starYaw20,0)*Vector3.forward;
            // A remote summon changes the sky, never another player's aim.
            sunLift20=owner==hero&&hero.alive&&age<2.48f&&!Climate.Inside(hero.Pos);
            if(owner==hero)ClearSight();
            PlaySun20(age);
        }
        void WriteSun23(BinaryWriter w)
        {
            if(starAge20<0){w.Write((byte)0);return;}
            w.Write((byte)(sunOwner20.id+1));
            w.Write(starAge20);w.Write(starYaw20);w.Write(starPitch20);
        }
        void ReadSun23(BinaryReader r)
        {
            // A cast can survive the caster's elimination or AI takeover.
            // The stable wire slot and frozen heading stay valid in both cases.
            int slot=r.ReadByte()-1;
            if(slot<0){if(starAge20>=0)ResetSun20();return;}
            if(slot>=4)throw new InvalidDataException("Solar caster");
            float age=Number23(r,StarDuration20),heading=Number23(r,180),tilt=Number23(r,90);
            if(age<0||age>=StarDuration20)throw new InvalidDataException("Solar time");
            var owner=ByWire23(slot);
            if(sunOwner20!=owner||starAge20<0||age<starAge20)
                StartSun20(owner,age,heading,tilt);
            else starAge20=age;
        }
        void TickGuestSun23(float dt,bool fire)
        {
            // Only snapshots advance the guest's exposure. The host applies heat.
            if(!sunLift20)return;
            if(starAge20>=2.48f||!hero.alive||fire||aiming||examining!=0||
                Mathf.Abs(Mathf.DeltaAngle(yaw,starYaw20))>3||Mathf.Abs(starPitch20-pitch)>2)
                sunLift20=false;
        }
        void TickSun20(float dt,bool fire)
        {
            if(starAge20<0)return;
            TickGuestSun23(dt,fire);
            if(Guest23)return;
            float from=starAge20;
            starAge20=Mathf.Min(StarDuration20,from+dt);
            if(Mathf.Abs(starAge20-3)<.00005f)starAge20=3;
            if(starAge20>9.9999f)starAge20=10;
            exposed20=0;
            foreach(var a in team)
            {
                if(!a.alive||Climate.Inside(a.Pos))continue;
                // Split a frame crossing the immunity boundary. The environmental
                // dose is independent of firearm multipliers, invulnerability
                // from a warm-up, distance, weather, aim, and choice of weapon.
                float seconds=starAge20-(a==sunOwner20?Mathf.Max(SunGrace20,from):from);
                if(seconds<=0)continue;
                if(a!=sunOwner20)exposed20++;
                a.heat+=seconds*BurnRate20;
                if(a==hero&&practice){
                    rangeHeat=a.heat=Mathf.Min(99.9f,a.heat);
                    continue;
                }
                if(a.heat>=99.999f){
                    if(a==hero)lastCause=SkillName12(91);
                    Pop(a,a==sunOwner20?null:sunOwner20,0);
                }
            }
            if(starAge20>=StarDuration20)ResetSun20();
        }
        void LiftSun20()
        {
            if(!sunLift20||phase!=Phase.Fight||starAge20<0||starAge20>=2.48f)return;
            float t=starAge20;
            float w=Mathf.SmoothStep(0,1,t/.7f)*(1-Mathf.SmoothStep(0,1,(t-1.55f)/.93f));
            var view=world.transform;
            view.rotation=Quaternion.Slerp(view.rotation,Quaternion.Euler(-33f,starYaw20,-1.6f*Mathf.Sin(t*2.6f)),w);
            world.fieldOfView+=w*4;
        }
        void RestoreSky20()
        {
            if(!sunKey20)return;
            // Apollo is composited on top of the star in LateUpdate.
            RestoreApolloLight21();
            sunKey20.color=priorColor20;sunKey20.intensity=priorPower20;
            RenderSettings.ambientLight=priorAmbient20;
            sunKey20=null;
        }
        void RenderSun20()
        {
            RestoreSky20();
            fx.trails.sunlight20=team;fx.trails.exposure20=armoryOpen?-1:starAge20;
            fx.trails.protectedSun20=starAge20<SunGrace20?sunOwner20:null;
            fx.trails.hideLocal20=fps;
            if(starAge20<0||armoryOpen||(phase!=Phase.Fight&&phase!=Phase.Paused)){
                Shader.SetGlobalVector(SolarAxis20,Vector4.zero);return;
            }
            float t=starAge20;
            Shader.SetGlobalVector(SolarAxis20,new Vector4(sunDir20.x,sunDir20.y,sunDir20.z,1));
            Shader.SetGlobalFloat(SolarTime20,t);
            sunKey20=RenderSettings.sun;
            if(!sunKey20)return;
            priorColor20=sunKey20.color;priorPower20=sunKey20.intensity;
            priorAmbient20=RenderSettings.ambientLight;
            float eclipse=Mathf.SmoothStep(0,1,t/.35f)*(1-Mathf.SmoothStep(0,1,(t-.42f)/.26f));
            float fire=Mathf.SmoothStep(0,1,(t-.44f)/.41f)*(1-Mathf.SmoothStep(0,1,(t-9.38f)/.62f));
            float flash=Mathf.Exp(-Mathf.Pow(5.7f*(t-.8f),2));
            sunKey20.color=Color.Lerp(priorColor20,new Color(1,.55f,.27f),fire*.78f);
            sunKey20.intensity=priorPower20*(1-.77f*eclipse+.34f*fire+.79f*flash);
            RenderSettings.ambientLight=Color.Lerp(priorAmbient20,new Color(.56f,.28f,.29f),fire*.45f)*(1-.5f*eclipse);
        }
        void ResetSun20()
        {
            RestoreSky20();Shader.SetGlobalVector(SolarAxis20,Vector4.zero);
            starAge20=-1;sunLift20=false;sunOwner20=null;exposed20=0;
            if(starBus20)starBus20.Stop();
            if(anthem231)anthem231.Stop();
        }
        void DisposeSun20()
        {
            ResetSun20();
            if(starBus20){Destroy(starBus20.clip);Destroy(starBus20.gameObject);}
            if(anthem231)Destroy(anthem231.gameObject);
            fx?.DisposeHelio20();
        }
        void SolarHud20()
        {
            if(starAge20<0||!hero.alive||examining!=0)return;
            bool inside=Climate.Inside(hero.Pos),shield=LocalSunShield23;
            float x=W*.5f-162,y=practice?22:85;
            var c=shield?gold:inside?aqua:Art.Tint("FF8547");
            string info=shield?T("IMMUNE  ","免疫  ")+(Mathf.Ceil((SunGrace20-starAge20)*10)*.1f).ToString("0.0")+"s":
               inside?T("IN COVER","室内安全"):T("BURN  +4°C/s","灼烧  +4°C/s");
            Tile(x,y,324,48,Op(ink,.93f),10);
            Text(x+5,y,107,41,T("STARFALL","恒星降临"),17,gold,true);
            Text(x+105,y,73,41,(Mathf.Ceil((10-starAge20)*10)*.1f).ToString("0.0")+"s",18,snow,true);
            Tile(x+182,y+11,1,19,Op(pale,.4f));
            Text(x+184,y,138,41,info,16,c,true);
            Tile(x+10,y+39,304,3,navy,1);Tile(x+10,y+39,304*(1-starAge20/10),3,c,1);
            if(!shield&&!inside&&starAge20<5.2f){
                Tile(x+68,y+51,188,28,Op(ink,.88f),8);
                Text(x+68,y+51,188,28,T("GET INDOORS","进入室内避暑"),15,c,true);
            }
        }
    }
}
