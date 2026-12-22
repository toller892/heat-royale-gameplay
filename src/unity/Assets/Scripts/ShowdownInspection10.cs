using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        int examining,examGrade,examSlot;
        float examSeconds,examDuration;
        float ExamU=>examining==0?0:Mathf.Clamp01(examSeconds/examDuration);
        readonly MythicInspectionFX mythShow=new MythicInspectionFX();
        readonly HeldMotifs10 ornaments=new HeldMotifs10();
        InspectionAudio10 foley10;
        bool ExamKey()=>Input.GetKeyDown(KeyCode.Y)||Input.GetKeyDown(KeyCode.I);
        void ToggleExam()
        {
            if(examining!=0){EndExam();return;}
            if(!hero.armed){Tell("FIND A WEAPON FIRST","先拾取一把武器");return;}
            if(!CanExamine||hero.shot>.01f||charge>0||reeling||(hero.IsMelee&&hero.trigger>0))return;
            ClearSight();opening=false;
            examSeconds=0;examSlot=hero.weapon;
            examining=hero.WeaponId(examSlot);examGrade=hero.Grade(examSlot);
            examDuration=InspectCatalog.TimeFor(examining,examGrade);
            if(foley10==null)foley10=new InspectionAudio10(world.transform);
            foley10.Begin(examining,examGrade);
        }
        bool CanExamine=>phase==Phase.Fight&&!flying&&!previewSequence&&!armoryOpen&&
            hero.alive&&hero.armed&&!hero.Reloading&&hero.sip<=0&&hero.dash<=0&&
            !quickLob&&scrapElapsed<=0&&upgradeSlot==0;
        void EndExam()
        {
            if(examining==0)return;
            examining=examGrade=examSlot=0;examSeconds=0;
            hero.model.InspectPose10(0,0,0);arms.InspectPose10(0,0,0);
            mythShow.Clear();foley10?.Stop();
            lens.inspectTint=Color.clear;
            if(practice){lens.focus=0;lens.focusBlend=1;}
        }
        void StepExam(float dt,bool fire,bool sprint)
        {
            if(examining==0)return;
            if(fire||sprint||aiming||!CanExamine||hero.weapon!=examSlot||
               hero.WeaponId(examSlot)!=examining||hero.Grade(examSlot)!=examGrade)
            {EndExam();return;}
            // J slows down ballistic studies, never the inspection soundtrack.
            examSeconds+=checking||inBattle23&&!Guest23?(studyShots&&practice?dt*5:dt):Mathf.Min(.15f,Time.unscaledDeltaTime);
            if(examSeconds>=examDuration){EndExam();return;}
            float u=ExamU;
            foley10.Tick(u);
            if(practice)
            {
                lens.focus=fps?.15f:1.94f;
                var tone=Color.Lerp(ArsenalFX.Swatch(examining),InspectCatalog.Get(examining).trim,.35f);
                tone.a=(fps?1:.6f)*(.21f+examGrade*.072f)*Mathf.SmoothStep(0,1,Mathf.Min(u,1-u)*7);
                lens.inspectTint=tone;
                lens.focusBlend=(fps?1:.32f)*Mathf.SmoothStep(0,1,Mathf.Min(.98f,Mathf.Min(u,1-u)*6));
            }
            arms.InspectPose10(examining,examGrade,u);
            hero.model.InspectPose10(examining,examGrade,u);
        }
        void ExamShoulder(Vector3 eye,ref Vector3 at,ref Quaternion angle)
        {
            if(examining==0)return;
            float mix=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min(examSeconds,examDuration-examSeconds)/Mathf.Min(.84f,examDuration*.22f)));
            var heading=Quaternion.Euler(0,yaw,0);
            // Move around the left shoulder instead of cutting through the head.
            var from=at-eye;
            var local=Quaternion.Inverse(heading)*from;
            bool side=examining is 5 or 7 or 13 or 20 or 24 or 33 or 38 or 63 or 74 or 77 or 78 or 87;
            float orbit=side?69:153;
            orbit+=Mathf.Sin((ExamU-.25f)*Mathf.PI*2)*(side?7:9);
            float bearing=Mathf.LerpAngle(Mathf.Atan2(-local.x,-local.z)*Mathf.Rad2Deg,orbit,mix);
            float radius=Mathf.Lerp(new Vector2(local.x,local.z).magnitude,(side?1.46f:1.71f)+.074f*Mathf.Cos(ExamU*12),mix);
            var offset=heading*Quaternion.Euler(0,bearing,0)*new Vector3(0,Mathf.Lerp(local.y,.24f,mix),-radius);
            float space=ShoulderSpace(eye,offset);
            at=eye+offset*space;
            Vector3 focus=hero.Pos+heading*new Vector3(0,1.34f,.32f);
            var to=Vector3.Lerp(eye+heading*Vector3.forward*1.1f,focus,mix);
            if((to-at).sqrMagnitude<.0001f)return;
            angle=Quaternion.Slerp(angle,Quaternion.LookRotation(to-at),Mathf.Min(1,mix*4));
            world.fieldOfView=Mathf.Lerp(world.fieldOfView,49,mix*space);
            if(hero.model.Root.gameObject.activeSelf!=(offset.magnitude*space>.52f))
                hero.model.Root.gameObject.SetActive(offset.magnitude*space>.52f);
        }
        void DrawCarried10()
        {
            if(armoryOpen||flying||previewSequence)return;
            if(phase==Phase.Title&&previewGun>0&&!actingReel)
            {
                if(PreviewRank(previewGun)>=5)ornaments.Draw(PreviewId(previewGun),PreviewRank(previewGun),Time.unscaledTime,-1,0,world,hero.model.InspectionItem10,false);
                return;
            }
            if(phase!=Phase.Fight||!hero.alive)return;
            if(hero.armed&&!InScope)
            {
                int id=hero.WeaponId(hero.weapon),rank=hero.Grade(hero.weapon);
                var item=(fps?arms:hero.model).InspectionItem10;
                var cam=fps?hands:world;
                if(item&&item.gameObject.activeInHierarchy&&item.name==Arsenal.Level(id,rank).sku)
                {
                    if(examining==id&&rank==6)mythShow.Draw(id,ExamU,cam,item,fps,(fps?arms:hero.model).Contact11);
                    if(rank>=5||examining==id)ornaments.Draw(id,rank,clock,examining==id?ExamU:-1,zoom,cam,item,fps,false,(fps?arms:hero.model).Contact11);
                }
            }
            // Real opponent models, close enough for the unique ornament to read.
            foreach(var a in team)
            {
                if(a==hero||!a.alive||!a.armed||a.Grade(a.weapon)<5||(a.Pos-hero.Pos).sqrMagnitude>400)continue;
                int id=a.WeaponId(a.weapon),q=a.Grade(a.weapon);
                var item=a.model.InspectionItem10;
                if(item&&item.gameObject.activeInHierarchy&&item.name==Arsenal.Level(id,q).sku)
                    ornaments.Draw(id,q,clock,-1,0,world,item,false,true);
            }
        }
        void ExamOverlay()
        {
            int id=examining;
            var c=Arsenal.Tint(examGrade);
            if(!practice)
            {
                Radar();WorkshopHud();
                Panel(23,20,248,49);
                Text(25,20,243,49,T("HEAT   ","体温    ")+hero.heat.ToString("0.0")+"°C    /    "+left+" "+T("LEFT","人"),18,hero.heat>=80?coral:snow,true);
                DrawImpact(W*.5f,H*.5f);
            }
            float x=W*.5f-235,y=H-96;
            Panel(x,y,470,68,12);
            Tile(x,y+13,4,41,c,2);
            Text(x+17,y+5,270,30,NameOf(id)+"   /   "+Quality(examGrade),18,c,true,TextAnchor.MiddleLeft);
            Text(x+17,y+32,260,26,Zh?InspectCatalog.Get(id).title:id==92?"PALM OF APOLLO":Arsenal.Get(id).id+"     /     INSPECT",15,snow,false,TextAnchor.MiddleLeft);
            Text(x+279,y+7,173,25,T("Y   END INSPECTION","Y   结束检视"),15,snow,false,TextAnchor.MiddleRight);
            Text(x+279,y+33,173,21,examSeconds.ToString("0.0")+"   /   "+examDuration.ToString("0.#")+" s",15,pale,false,TextAnchor.MiddleRight);
            Tile(x+14,y+60,442,3,Op(c,.22f),1);Tile(x+14,y+60,442*ExamU,3,c,1);
        }
    }
}
