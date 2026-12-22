using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        static readonly int CrownID21=Shader.PropertyToID("_OracleSky21");
        Material oracleMaterial21;
        Light oracleLight21;
        Color priorTint21,priorFill21;
        float priorLux21;
        void RestoreApolloLight21()
        {
            if(!oracleLight21)return;
            oracleLight21.color=priorTint21;oracleLight21.intensity=priorLux21;
            RenderSettings.ambientLight=priorFill21;oracleLight21=null;
        }
        void RelightApollo21()
        {
            float t=oracleAge21;
            Vector3 dir=(Ascendant21-world.transform.position).normalized;
            Shader.SetGlobalVector(CrownID21,new Vector4(dir.x,dir.y,dir.z,t));
            oracleLight21=RenderSettings.sun;
            if(!oracleLight21)return;
            priorTint21=oracleLight21.color;priorLux21=oracleLight21.intensity;
            priorFill21=RenderSettings.ambientLight;
            float eclipse=Mathf.SmoothStep(0,1,t/.59f)*(1-Mathf.SmoothStep(0,1,(t-19.55f)/1.55f));
            t-=oracleIndex21*Gap21;
            float pulse=Mathf.Exp(-Mathf.Pow((t-2.41f)*6,2))+.87f*Mathf.Exp(-Mathf.Pow((t-3.86f)*4,2));
            oracleLight21.color=Color.Lerp(priorTint21,new Color(1,.57f,.19f),.47f*eclipse+.52f*pulse);
            oracleLight21.intensity=priorLux21*(1-.4f*eclipse+.82f*pulse);
            RenderSettings.ambientLight=Color.Lerp(priorFill21,new Color(.215f,.17f,.3f),.73f*eclipse);
        }
        void ApolloScreen21()
        {
            float t=oracleAge21-oracleIndex21*Gap21;
            if(t<=0||t>=5.3f)return;
            // The whole lobby sees the apparition, each launch and impact.
            // Reserve the long border animation for the caster and danger zone.
            if(inBattle23&&oracleOwner21!=hero&&oracleMark21!=hero&&
                (hero.Pos-oracleSite21).sqrMagnitude>12*12&&
                Mathf.Abs(t-ThrowAt21)>.28f&&Mathf.Abs(t-LandAt21)>.35f)return;
            if(!oracleMaterial21){
                var shader=Resources.Load<Shader>("OracleBorder21");
                if(!shader||!shader.isSupported)return;
                oracleMaterial21=new Material(shader);
            }
            oracleMaterial21.SetVector("_Cast",new Vector4(t,W/H,oracleIndex21,0));
            var old=GUI.matrix;GUI.matrix=Matrix4x4.identity;
            Graphics.DrawTexture(new Rect(0,0,Screen.width,Screen.height),Texture2D.whiteTexture,oracleMaterial21);
            GUI.matrix=old;
        }
        // A new wind-up starts before the previous fire has gone out. Warn
        // for the last damaging patch still underfoot, never the visual fade.
        float PreviousFire23(Actor a)
        {
            if(oracleAge21<0||!a.alive||a==oracleOwner21)return 0;
            for(int i=oracleIndex21-1;i>=0;i--){
                float leftTime=i*Gap21+BurnEnd21-oracleAge21;
                if(leftTime<=0)break;
                var z=strikes21[i];
                if(z.landed&&InPyre21(a,z))return leftTime;
            }
            return 0;
        }
        void ApolloHud21()
        {
            float t=oracleAge21-oracleIndex21*Gap21;
            if(t<0||t>=BurnEnd21||!hero.alive||examining!=0)return;
            bool falling=t>=ThrowAt21,burn=t>=LandAt21;
            float x=W*.5f-146,y=practice?17:starAge20>=0?168:83;
            Color accent=burn?Art.Tint("FF9151"):gold;
            string title=burn?T("SUNFIRE","地面灼烧"):falling?T("INCOMING","火球降临"):T("APOLLO","阿波罗");
            string state=burn?(Mathf.Ceil((BurnEnd21-t)*10-.001f)*.1f).ToString("0.0")+" s":
                falling?T("IMPACT  ","落地  ")+(Mathf.Ceil((LandAt21-t)*10-.001f)*.1f).ToString("0.0")+" s":
                oracleMark21!=null&&oracleMark21.alive?oracleMark21.name:T("LAST MARK","上次落点");
            if(inBattle23&&oracleOwner21!=hero){
                bool danger=falling?InPyre21(hero,strikes21[oracleIndex21]):oracleMark21==hero;
                if(danger){
                    accent=Art.Tint("FF805B");
                    title=burn?T("MOVE","离开火场"):T("DODGE","快躲避");
                    if(!falling)state=T("LOCKED ON YOU","你已被锁定");
                }
                else if(!falling)state=oracleOwner21.name;
            }
            float fill=burn?(BurnEnd21-t)/5:falling?(LandAt21-t)/(LandAt21-ThrowAt21):1-t/ThrowAt21;
            title+="  "+(oracleIndex21+1)+"/5";
            Tile(x,y,292,44,Op(ink,.92f),10);
            Text(x+9,y,117,38,title,17,accent,true);
            Tile(x+130,y+11,1,16,Op(pale,.43f));
            if(inBattle23)Name23(x+140,y,143,38,state,16,snow);
            else Text(x+135,y,152,38,state,17,snow,true);
            Tile(x+11,y+36,270,3,navy,1);
            Tile(x+11,y+36,270*Mathf.Clamp01(fill),3,accent,1);
            if(inBattle23&&oracleOwner21!=hero){
                float leftTime=PreviousFire23(hero);
                if(leftTime>0&&!(burn&&InPyre21(hero,strikes21[oracleIndex21]))){
                    Tile(x+33,y+48,226,29,Op(ink,.94f),8);
                    string time=(Mathf.Ceil(leftTime*10)*.1f).ToString("0.0")+"s";
                    Text(x+33,y+48,226,29,T("LEAVE FIRE   ","离开火场   ")+time,16,Art.Tint("FF9665"),true);
                }
            }
            if(oracleOwner21!=hero||falling||oracleMark21==null||!oracleMark21.alive||!CanReach(world.transform.position,Chest(oracleMark21)))return;
            Vector3 p=world.WorldToViewportPoint(Chest(oracleMark21));
            if(p.z<.1f||p.x<.09f||p.x>.91f||p.y<.2f||p.y>.82f)return;
            float l=p.x*W,b=(1-p.y)*H,r=31+20*(1-Mathf.SmoothStep(0,1,t*3));
            for(int i=0;i<4;i++){
                float a=(i%2==0?-1:1),s=(i<2?-1:1);
                Tile(l+a*r-(a>0?12:0),b+s*r-1,12,2,accent,1);
                Tile(l+a*r-1,b+s*r-(s>0?12:0),2,12,accent,1);
            }
        }
    }
}
