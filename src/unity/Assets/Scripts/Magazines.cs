using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Actor
    {
        // Legacy slots only for the original training course.
        public static int Capacity(int w)=>w<1||w>3?0:Arsenal.Level(80+w,1).mag;
        public static float LoadTime(int w)=>w<1||w>3?0:Arsenal.Level(80+w,1).reload;
        readonly int[] mag=new int[5],reserve=new int[5],ids=new int[5],grades=new int[5];
        public int WeaponId(int w)=>ids[w];
        public int Grade(int w)=>grades[w];
        public int Size(int w)=>ids[w]==0?0:Arsenal.Level(ids[w],grades[w]).mag;
        public float Seconds(int w)=>ids[w]==0?0:Arsenal.Level(ids[w],grades[w]).reload;
        public int Loaded=>mag[weapon];
        public int Spare=>reserve[weapon];
        public bool IsMelee=>Arsenal.IsMelee(ids[weapon]);
        public bool IsGun=>weapon>=1&&weapon<=3&&!IsMelee;
        public bool HasRounds(int w)=>Owns(w)&&(w==4||Arsenal.IsMelee(ids[w])||mag[w]+reserve[w]>0);
        public int Rounds(int w)=>mag[w];
        public int parts,cores;
        public float reload;
        public bool Reloading=>reload>0;
        public float ReloadProgress=>reload>0?1-reload/Seconds(weapon):0;
        public bool NeedAmmo
        {
            get
            {
                for(int i=1;i<=3;i++)if(Owns(i)&&!Arsenal.IsMelee(ids[i])&&mag[i]+reserve[i]<=Size(i))return true;
                return false;
            }
        }
        public bool HasOption=>HasRounds(1)||HasRounds(2)||HasRounds(3)||Owns(4);
        public void Get(int w)
        {
            if(w>=1&&w<=4&&!Owns(w))Give(w,80+w,1);
        }
        public int FindWeapon(int number)
        {
            for(int w=1;w<=4;w++)if(ids[w]==number)return w;
            return 0;
        }
        public int FreeSlot(int number)
        {
            if(Arsenal.IsThrow(number))return Owns(4)?0:4;
            int best=Arsenal.Style(number);
            if(!Owns(best))return best;
            for(int i=1;i<=3;i++)if(!Owns(i))return i;
            return 0;
        }
        public void Give(int w,int number,int rank,bool refill=false)
        {
            if(w<1||w>4||number<1||number>Arsenal.Total||(Arsenal.IsMythic(number)?rank!=6:rank<1||rank>5)||
                (w==4)!=Arsenal.IsThrow(number))throw new System.ArgumentOutOfRangeException(nameof(number));
            bool keep=!refill&&ids[w]==number;
            ids[w]=number;grades[w]=rank;
            weapons|=1<<w;armed=true;
            if(!keep)
            {
                mag[w]=reserve[w]=Size(w);
                if(w==4)bombCD=0;
            }
            if(weapon==w){reload=0;shot=0;}
            if(weapon==0||!HasRounds(weapon))Select(w);
            model.SetArsenal(w,number,rank);
        }
        public void RemoveGun(int w)
        {
            if(!Owns(w))return;
            weapons&=~(1<<w);
            ids[w]=grades[w]=mag[w]=reserve[w]=0;
            if(w==4)bombCD=0;
            if(w==weapon)
            {
                reload=shot=0;weapon=0;
                for(int i=1;i<=4;i++)if(HasRounds(i)){Select(i);break;}
                if(weapon==0)for(int i=1;i<=4;i++)if(Owns(i)){Select(i);break;}
                model.Equip(weapon);
            }
            armed=weapons!=0;
        }
        public void Select(int w)
        {
            if(w<1||w>4||w==weapon||!Owns(w))return;
            reload=0;weapon=w;shot=0;
        }
        public bool StartLoad()
        {
            if(!alive||!IsGun||Reloading||sip>0||Spare<=0||Loaded>=Size(weapon))return false;
            reload=Seconds(weapon);return true;
        }
        public bool LoadTick(float dt,bool range)
        {
            if(!Reloading)return false;
            reload=Mathf.Max(0,reload-dt);
            if(Reloading)return false;
            int count=Mathf.Min(Spare,Size(weapon)-Loaded);
            mag[weapon]+=count;
            if(!range)reserve[weapon]-=count;
            return count>0;
        }
        public bool UseRound()
        {
            if(!IsGun||Reloading||Loaded<=0)return false;
            mag[weapon]--;return true;
        }
        public int Resupply()
        {
            int total=0;
            for(int i=1;i<=3;i++)
            {
                if(!Owns(i)||Arsenal.IsMelee(ids[i]))continue;
                int cap=Size(i);
                int amount=Mathf.Min(cap,3*cap-reserve[i]);
                reserve[i]+=amount;total+=amount;
            }
            return total;
        }
        void ClearAmmo()
        {
            reload=parts=cores=0;
            foreach(var array in new[]{mag,reserve,ids,grades})System.Array.Clear(array,0,array.Length);
        }
    }
}
