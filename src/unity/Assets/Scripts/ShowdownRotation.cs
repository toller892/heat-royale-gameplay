using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Slots are the authored, reachable pickup pads. Shuffle whole loot
        // objects, so the gun, its ring and its actual pickup always agree.
        readonly System.Random deals=new System.Random();
        Vector3[] originalPads;
        int lastDistrict=-1, lastForecast=-1, rotationOverride=-1;

        int NewPlan(int previous)
        {
            if(previous<0)return deals.Next(4);
            return (previous+1+deals.Next(3))%4;
        }

        void PrepareRotation(bool training=false,bool liveDraw=false)
        {
            if(originalPads==null)
            {
                originalPads=new Vector3[items.Count];
                for(int i=0;i<items.Count;i++)originalPads[i]=items[i].pos;
            }
            for(int i=0;i<items.Count;i++)items[i].pos=originalPads[i];

            // Legacy reproducible trials use the reference route. The explicit
            // override exercises the very same shuffler with a repeatable seed.
            if(training||(checking && !liveDraw && rotationOverride<0))weather.SetPlan(0,0);
            else
            {
                bool pinned=rotationOverride>=0;
                int district=pinned?rotationOverride:NewPlan(lastDistrict);
                int forecast=pinned?rotationOverride:NewPlan(lastForecast);
                if(!pinned){lastDistrict=district;lastForecast=forecast;}
                weather.SetPlan(district,forecast);
                DealLoot(pinned?new System.Random(8031+district):deals);
            }
            if(shoal18)ArrangeShoal18();else if(island16)ArrangeIsland16();else if(melaka13)ArrangeMelaka13();
            foreach(var item in items)item.root.position=item.pos;
        }

        void DealLoot(System.Random rng)
        {
            void Swap(int a,int b)
            {
                Vector3 pos=items[a].pos;
                items[a].pos=items[b].pos;
                items[b].pos=pos;
            }
            // The first pad, the three local opening weapons and the lime
            // on the stair landing stay put. Gun pads keep the same coverage
            // while ResetWorkshop shuffles the full 84-entry weapon bag.
            for(int start=4;start<=12;start+=4)
                for(int j=start+3;j>start;j--)Swap(j,rng.Next(start,j+1));

            // First exchange at least one outdoor drink with a weapon in
            // the same lane. Then mix weapon types among those new pads.
            // Keep both upstairs guns on opposite sides of the landing.
            const int west=16,east=17,upperRight=18,backShop=19,north=20,upperLeft=21,frontShop=22;
            const int eastLime=26,westLime=27,northLime=28;
            if(rng.Next(2)==1)Swap(upperRight,upperLeft);
            int swap=rng.Next(1,8);
            if((swap&1)!=0)Swap(west,westLime);
            if((swap&2)!=0)Swap(east,eastLime);
            if((swap&4)!=0)Swap(north,northLime);
            int[] reserves={west,east,backShop,north,frontShop};
            for(int j=reserves.Length-1;j>0;j--)Swap(reserves[j],reserves[rng.Next(j+1)]);
        }

        void CheckRotations()
        {
            int saved=rotationOverride;
            for(int n=0;n<4;n++)
            {
                rotationOverride=n;
                Begin();
                int[] actual=new int[4];
                bool nested=true,forecast=true;
                Vector3 previous=Climate.Center;
                float oldRadius=Climate.Radius;
                for(int t=0;t<Duration;t++)
                {
                    int ahead=weather.nextSky;
                    bool change=weather.next==t;
                    weather.At(t,hero.Pos,false);
                    actual[weather.sky]++;
                    forecast&=(!change||weather.sky==ahead)&&weather.next>t;
                    nested&=Vector3.Distance(previous,Climate.Center)+Climate.Radius<=oldRadius+.001f &&
                            Vector3.Distance(weather.nextCenter,Climate.Center)+weather.nextRadius<=Climate.Radius+.001f;
                    previous=Climate.Center;
                    oldRadius=Climate.Radius;
                }
                Expect(forecast&&actual[0]==82&&actual[1]==99&&actual[2]==84&&actual[3]==35,
                    "forecast and weather budgets "+n);
                Expect(nested&&Climate.Radius==11&&weather.district==n&&
                    !Climate.Outside(RivalRoute.LaneNear(Climate.Center,3)), "nested rings and reachable final "+n+" "+Climate.Center);
                Vector3 fromGallery=RivalRoute.LaneNear(Climate.Center+Vector3.up*3.6f,4f);
                Expect(!Climate.Outside(fromGallery)&&(n==0?fromGallery.y>3:fromGallery.y==0),
                    "safe floor choice from gallery "+n+" "+fromGallery);
                bool valid=true,movedDrink=false,movedGun=false;
                int upstairs=0;
                for(int i=0;i<items.Count;i++)
                {
                    Loot item=items[i];
                    valid&=item.available&&item.pos==item.root.position;
                    for(int j=0;j<i;j++)valid&=item.pos!=items[j].pos;
                    if(item.gun&&item.pos.y>3)upstairs++;
                    if(item.pos!=originalPads[i])
                    {
                        movedGun|=item.gun;
                        movedDrink|=!item.gun;
                    }
                }
                Expect(valid&&movedGun&&movedDrink&&upstairs==2&&items[0].pos==originalPads[0]&&
                    items[23].pos==originalPads[23]&&drops.points.Count==34,"opening, gallery, shuffled goods and ammo "+n);
            }
            rotationOverride=-1;
            bool independent=true;
            for(int i=0;i<12;i++)
            {
                int prevZone=lastDistrict,prevWeather=lastForecast;
                PrepareRotation(false,true);
                independent&=prevZone!=lastDistrict && prevWeather!=lastForecast && weather.district==lastDistrict;
                PrepareRotation(true);
                independent&=weather.district==0;
            }
            Expect(independent,"live draw alternates regions and weather independently through range visits");
            rotationOverride=saved;
            Begin();
        }
    }
}
