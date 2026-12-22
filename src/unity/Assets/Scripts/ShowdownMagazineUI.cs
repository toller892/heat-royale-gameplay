using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void MagazinePanel()
        {
            float x=22,y=H-101;
            Plate232(x,y,261,73);
            string title=GunName(hero.weapon);
            Color quality=Color.Lerp(Arsenal.Tint(hero.Grade(hero.weapon)),snow,.14f);
            if(hero.IsMelee)
            {
                var b=blades19[hero.id];
                int chain=clock>b.chainEnd?0:b.chain;
                Text(x+15,y+3,115,31,title,19,aqua,!Zh,TextAnchor.MiddleLeft);
                for(int j=0;j<3;j++)Tile(x+134+j*38,y+15,32,8,j<chain?j==2?gold:aqua:Art.Tint("35506A"),3);
                string lunge=hero.cooldown>0?T("RMB  ","突斩 ")+hero.cooldown.ToString("0.0")+"s":T("RMB  LUNGE","右键 突斩");
                Text(x+15,y+30,231,29,T("LMB  COMBO        ","左键 连斩        ")+lunge,15,snow,false,TextAnchor.MiddleLeft);
                Tile(x+15,y+59,230,3,Op(pale,.18f),1);
                Tile(x+15,y+59,230*Mathf.Clamp01(1-hero.trigger/Mathf.Max(.48f,b.recovery)),3,gold,1);
                return;
            }
            if(!hero.IsGun)
            {
                bool throwing=hero.weapon==4;
                Text(x+16,y+5,230,29,title,19,throwing?quality:snow,!Zh,TextAnchor.MiddleLeft);
                KeyHint232(x+16,y+36,48,throwing?"LMB":"WASD",pale);
                Text(x+72,y+35,63,22,throwing?T("THROW","投掷"):T("MOVE","移动"),14,snow);
                KeyHint232(x+143,y+36,49,throwing?"Q":"SPACE",gold);
                Text(x+192,y+35,59,22,throwing?T("QUICK","快投"):T("JUMP","跳跃"),14,snow);
                return;
            }
            int cap=hero.Size(hero.weapon),n=hero.Loaded;
            bool dry=n==0&&hero.Spare==0;
            Color col=dry?coral:hero.Reloading?aqua:n<=cap*.3f?gold:snow;
            Text(x+14,y+5,135,29,title,Zh?19:title.Length>14?15:18,quality,!Zh,TextAnchor.MiddleLeft);
            Text(x+150,y,40,38,n.ToString("00"),30,col,true,TextAnchor.MiddleRight);
            Text(x+195,y+4,12,33,"/",17,Op(pale,.7f),true);
            Text(x+212,y+4,37,33,practice?"∞":hero.Spare.ToString("00"),20,supplyFlash>0?aqua:pale,!practice,TextAnchor.MiddleLeft);
            if(hero.Reloading)
            {
                Rail232(x+14,y+40,125,12,hero.ReloadProgress,aqua);
                Text(x+142,y+32,104,29,T("RELOAD  ","换弹中  ")+hero.reload.ToString("0.0")+" s",14,aqua,true,TextAnchor.MiddleRight);
            }
            else
            {
                float cell=135f/cap;
                float bar=Mathf.Min(11,cell*.70f);
                // Every lit notch is one round, including large SMG magazines.
                Tile(x+14,y+39,135,15,Op(ink,.7f),3);
                for(int i=0;i<cap;i++)
                    Tile(x+14+i*cell+(cell-bar)*.5f,y+40,bar,13,i<n?col:Op(pale,.24f),Mathf.Min(2,bar*.3f));
                if(dry||hero.Spare==0)
                    Text(x+153,y+33,93,27,dry?T("NO AMMO","无弹药"):T("LAST MAG","最后一匣"),15,dry?coral:gold,true,TextAnchor.MiddleRight);
                else
                {
                    KeyHint232(x+158,y+36,22,"R",n==cap?pale:gold);
                    Text(x+184,y+33,63,27,T("RELOAD","换弹"),14,n==cap?pale:gold,true);
                }
            }
        }

        void SupplyGuide()
        {
            if(practice)return;
            if(!hero.IsGun||hero.Spare!=0){LimeGuide(false);return;}
            float best=float.MaxValue;
            AmmoDrops.Drop near=null;
            foreach(var box in drops.points)
            {
                if(!box.available)continue;
                float d=Vector3.Distance(box.pos,hero.Pos)+2*Mathf.Abs(box.pos.y-hero.Pos.y);
                if(d<best){near=box;best=d;}
            }
            LimeGuide(near!=null);
            if(near==null)return;
            var delta=near.pos-hero.Pos;
            float turn=Mathf.DeltaAngle(yaw,Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg);
            float x=W-199,y=shoal18?264:231;
            Ribbon232(x,y,173,34);
            Text(x+27,y,143,31,T("AMMO","补给箱")+"  "+Mathf.CeilToInt(delta.magnitude)+" m"+
                (island16?(delta.y>2?"  +":delta.y< -2?"  -":""):delta.y>2?"  2F":delta.y< -2?"  1F":""),15,gold);
            var old=GUI.matrix;Around(x+19,y+16,turn);GUI.color=gold;
            GUI.DrawTexture(new Rect(x+10,y+7,18,18),playerArrow);
            GUI.color=Color.white;GUI.matrix=old;
        }
        void SupplyRadar(float x,float y,float scale)
        {
            foreach(var box in drops.points)
            {
                if(!box.available)continue;
                float u=x+box.pos.x*scale,v=y-(box.pos.z-1.5f)*scale;
                bool low=hero.IsGun&&hero.Spare==0;
                float size=low?9:6;
                Tile(u-size*.5f-1,v-size*.5f-1,size+2,size+2,ink,2);
                Tile(u-size*.5f,v-size*.5f,size,size,gold,1.4f);
                Tile(u-.7f,v-size*.5f+1,1.4f,size-2,ink);
            }
        }
    }
}
