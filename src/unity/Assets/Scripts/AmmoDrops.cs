using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    // One supply per neighbourhood. The controller decides who can collect
    // it and how much ammo to grant. No pickup colliders or input handling.
    internal sealed class AmmoDrops
    {
        const int Scenery=1<<0;
        const float Respawn=30f;
        const int Black=0x131C31, Blue=0x0A4C87, Azure=0x19B5EA,
            Yellow=0xFFBE08, Lemon=0xFFDF35, White=0xFFF8D4, Copper=0xEE6119;

        static Vector3 P(float x,float z,float floor=0)=>new Vector3(x,floor,z);

        // Independent alternatives for the starter plaza, gallery, four shop
        // interiors, then each half of the central streets and outer circuit.
        readonly Vector3[][] sites={
            new[]{P(-2.55f,-4.55f),P(2.55f,-4.55f),P(-2.8f,-4.95f),P(2.8f,-4.95f)},
            new[]{P(4.25f,7.5f,3.6f),P(-4.25f,7.5f,3.6f),P(-3.9f,6.45f,3.6f),P(3.9f,6.45f,3.6f)},
            new[]{P(-4.2f,6.7f),P(3.8f,1.82f),P(-3.7f,5.25f),P(3.05f,7.65f)},
            new[]{P(-25.1f,.25f),P(-27.45f,.56f),P(-29.65f,.4f),P(-30.6f,1.1f)},
            new[]{P(25.1f,.25f),P(27.45f,.56f),P(29.65f,.4f),P(30.6f,1.1f)},
            new[]{P(0,-20.1f),P(0,-23.65f),P(-.84f,-21.6f),P(.84f,-21.6f)},

            new[]{P(-9.8f,3.1f),P(-9.35f,6.3f),P(-10.15f,10.4f),P(-11.1f,.5f)},
            new[]{P(9.8f,3.1f),P(9.35f,6.3f),P(10.15f,10.4f),P(11.1f,.5f)},
            new[]{P(-21.25f,-7.85f),P(-18.4f,-12.8f),P(-23.6f,-10.6f),P(-20.2f,-3.8f)},
            new[]{P(21.25f,-7.85f),P(18.4f,-12.8f),P(23.6f,-10.6f),P(20.2f,-3.8f)},
            new[]{P(-17.5f,17.5f),P(-20,21.9f),P(-14.5f,24.9f),P(-23.7f,16.7f)},
            new[]{P(17.5f,17.5f),P(20,21.9f),P(14.5f,24.9f),P(23.7f,16.7f)},
            new[]{P(-10.2f,-15.4f),P(-9.6f,-19f),P(-16.3f,-22.4f),P(-12.5f,-25.9f)},
            new[]{P(10.2f,-15.4f),P(9.6f,-19f),P(16.3f,-22.4f),P(12.5f,-25.9f)},

            // Two alternatives on each approach to the four landmarks.
            new[]{P(0,54),P(-8,52),P(8,52)},new[]{P(0,-44),P(-8,-43),P(8,-43)},
            new[]{P(-52,-5),P(-52,5),P(-62,-5)},new[]{P(52,-6),P(52,6),P(62,2)},
            new[]{P(-17,40),P(-21,39)},new[]{P(17,40),P(21,39)},
            new[]{P(-17,-40),P(-21,-39)},new[]{P(17,-40),P(21,-39)},
            new[]{P(-42,34),P(-46,36)},new[]{P(42,34),P(46,36)},
            new[]{P(-42,-34),P(-46,-36)},new[]{P(42,-34),P(46,-36)},
            new[]{P(-41,-15),P(-45,-17)},new[]{P(41,-15),P(45,-17)},
            new[]{P(-41,15),P(-45,17)},new[]{P(41,15),P(45,17)},
            new[]{P(-49,59),P(-51,64)},new[]{P(49,59),P(51,64)},
            new[]{P(-49,-59),P(-51,-64)},new[]{P(49,-59),P(51,-64)}
        };

        readonly System.Random random=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-heatQA")>=0
            ||System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-materials")>=0
            ?new System.Random(5164):new System.Random();
        readonly Drop[] pool;
        public readonly List<Drop> points=new List<Drop>(34);

        public AmmoDrops(Transform parent)
        {
            var rack=Art.Group(parent,"Ammunition");
            pool=new Drop[sites.Length];
            for(int i=0;i<pool.Length;i++)pool[i]=new Drop(rack,i);
        }

        public void Reset(List<Loot> items)
        {
            Hide();
            Physics.SyncTransforms();
            if(Semporna18.Active||IslandRoute16.Active||MelakaRoute13.Active)
            {
                var lane=Semporna18.Active?ShoalRoute18.Lanes:IslandRoute16.Active?IslandRoute16.Lanes:MelakaRoute13.Lanes;
                var sites13=new List<Vector3>(lane);
                for(int j=0;j<lane.Count&&points.Count<pool.Length;j++){
                    int ix=random.Next(j,lane.Count);
                    Vector3 site=sites13[ix];sites13[ix]=sites13[j];
                    if(Semporna18.Active?(!ShoalRoute18.SafePad(site)||Showdown.Bench18(site)):IslandRoute16.Active?(!IslandRoute16.SafePad(site)||Showdown.BenchNear16(site)):Showdown.BenchNear13(site))continue;
                    if(!Semporna18.Active&&!IslandRoute16.Active&&Mathf.Abs(site.z)<6||!ClearSite(site,items)||(site-new Vector3(0,0,-27)).sqrMagnitude<10)continue;
                    var box=pool[points.Count];box.Place(site);points.Add(box);
                }
                return;
            }
            for(int i=0;i<sites.Length;i++)
            {
                var choices=sites[i];
                for(int j=choices.Length-1;j>0;j--)
                {
                    int pick=random.Next(j+1);
                    Vector3 swap=choices[j];choices[j]=choices[pick];choices[pick]=swap;
                }
                // Keep the previous match's position as a last resort.
                int last=choices.Length-1;
                for(int j=0;j<last;j++)
                {
                    if(choices[j]!=pool[i].pos)continue;
                    Vector3 swap=choices[j];choices[j]=choices[last];choices[last]=swap;
                    break;
                }
                foreach(var p in choices)
                {
                    if(!ClearSite(p,items))continue;
                    pool[i].Place(p);
                    points.Add(pool[i]);
                    break;
                }
            }
        }

        bool ClearSite(Vector3 p,List<Loot> items)
        {
            if(Mathf.Abs(p.x)<2.6f && p.z>1.85f && p.z<10.45f)return false;
            if((p-P(0,-11)).sqrMagnitude<9f)return false;
            foreach(var spawn in RivalBrain.Spawns)
                if((p-spawn).sqrMagnitude<9f)return false;
            // Keep the 1.4 m loot radius and 1.29 m resupply radius separate.
            foreach(var item in items)
                if((p-item.pos).sqrMagnitude<2.72f*2.72f)return false;
            foreach(var other in points)
                if((p-other.pos).sqrMagnitude<5.1f*5.1f)return false;

            // Check the entire pickup footprint and the height of a standing
            // player. The centre and all four corners must sit on this storey.
            if(Physics.CheckBox(p+Vector3.up*.96f,new Vector3(.78f,.91f,.78f),
                Quaternion.identity,Scenery,QueryTriggerInteraction.Ignore))return false;
            for(int corner=0;corner<5;corner++)
            {
                Vector3 q=p;
                if(corner<4)
                {
                    q.x+=(corner&1)==0?-.53f:.53f;
                    q.z+=(corner&2)==0?-.53f:.53f;
                }
                if(!Physics.Raycast(q+Vector3.up*.3f,Vector3.down,out var floor,
                        .38f,Scenery,QueryTriggerInteraction.Ignore)
                    || floor.normal.y<.98f || Mathf.Abs(floor.point.y-p.y)>.04f)return false;
            }
            return true;
        }

        internal int Capacity23=>pool.Length;
        internal void AppendSite23(Vector3 site)
        {
            var point=pool[points.Count];
            point.Place(site);
            points.Add(point);
        }
        public void Hide()
        {
            foreach(var point in points)point.Hide();
            points.Clear();
        }

        public void Tick(float time)
        {
            foreach(var point in points)point.Update(time);
        }

        internal sealed class Drop
        {
            public Vector3 pos {get;private set;}
            public bool available {get;private set;}
            readonly Transform root,caseMesh,ring;
            readonly float phase;
            float ready;

            internal Drop(Transform parent,int slot)
            {
                root=Art.Group(parent,"Ammo "+(slot+1));
                root.gameObject.SetActive(false);
                ring=HeroSculpt.Part(root,"Supply marker",DrawMarker,true);
                caseMesh=HeroSculpt.Part(root,"Ammo case",DrawCase);
                phase=slot*2.39996f;
                Art.Layer(root,10);
            }

            internal void Place(Vector3 site)
            {
                pos=site;
                root.position=site;
                ready=-1;
                available=true;
                root.gameObject.SetActive(true);
                Update(0);
            }
            internal void Hide()
            {
                available=false;
                root.gameObject.SetActive(false);
            }
            public void Take(float time)
            {
                if(!available)return;
                ready=time+Respawn;
                Hide();
            }
            internal void SetAvailable23(bool on,float time)
            {
                if(on==available)return;
                if(!on){Take(time);return;}
                ready=time;
                Update(time);
            }
            internal void Update(float time)
            {
                if(!available)
                {
                    if(time<ready)return;
                    available=true;
                    root.gameObject.SetActive(true);
                }
                float u=time*2.95f+phase;
                float appear=Mathf.SmoothStep(.48f,1f,(time-ready)/.24f);
                caseMesh.localPosition=Vector3.up*(.695f+.053f*Mathf.Sin(u));
                caseMesh.localRotation=Quaternion.Euler(0,15+time*41+phase*50,2*Mathf.Sin(u*.57f));
                caseMesh.localScale=Vector3.one*appear;
                ring.localRotation=Quaternion.Euler(0,-time*23,0);
                ring.localScale=Vector3.one*(1+.041f*Mathf.Sin(u));
            }
        }

        // Both meshes are shared across every pickup via HeroSculpt's cache.
        static void DrawMarker(HeroSculpt b)
        {
            for(int i=0;i<24;i++)
            {
                float angle=i*15;
                var q=Quaternion.Euler(0,angle,0);
                bool tick=i%6==0;
                Vector3 p=q*new Vector3(0,.047f,.533f);
                b.Box(Black,p,new Vector3(.132f,.012f,tick?.141f:.081f),0,q.eulerAngles);
                b.Box(tick?Azure:Yellow,p+Vector3.up*.009f,
                    new Vector3(.116f,.01f,tick?.112f:.059f),0,q.eulerAngles);
                if(tick)
                    b.Box(White,q*new Vector3(0,.06f,.416f),
                        new Vector3(.067f,.016f,.067f),0,new Vector3(0,angle+45,0));
            }
        }

        static void DrawCase(HeroSculpt b)
        {
            void Box(int c,float x,float y,float z,float w,float h,float d,float r=0)
                =>b.Box(c,new Vector3(x,y,z),new Vector3(w,h,d),r);

            // Hard shell, protective bumper, recessed top and two locking straps.
            Box(Black,0,-.217f,0,.852f,.104f,.493f,.038f);
            Box(Yellow,0,-.038f,0,.811f,.318f,.463f,.039f);
            Box(Blue,0,.106f,0,.84f,.056f,.48f,.017f);
            Box(Lemon,0,.171f,0,.876f,.105f,.513f,.034f);
            Box(Black,0,.222f,0,.58f,.032f,.278f,.015f);
            for(int s=-1;s<=1;s+=2)
            {
                float x=.325f*s;
                Box(Black,x,.006f,0,.086f,.466f,.515f,.019f);
                Box(Blue,x,.105f,0,.11f,.131f,.543f,.017f);
                Box(Azure,x,.128f,0,.062f,.044f,.549f,.009f);
                Box(Black,.407f*s,-.038f,0,.022f,.132f,.275f,.01f);
                Box(Blue,.426f*s,-.029f,0,.037f,.053f,.231f,.009f);
                // Three ammunition silhouettes on each broad face, readable in profile.
                Box(Black,0,-.033f,.238f*s,.468f,.293f,.038f,.018f);
                for(int k=-1;k<=1;k++)
                {
                    Box(Lemon,k*.121f,-.044f,.261f*s,.082f,.101f,.019f,.006f);
                    Box(Yellow,k*.121f,-.122f,.261f*s,.088f,.027f,.019f,.005f);
                    b.Badge(Lemon,new Vector3(k*.121f,.004f,.255f*s),
                        Quaternion.Euler(0,s<0?180:0,0),.001f,.016f,Vector2.up*24,
                        new Vector2(-41,0),new Vector2(-22,48),new Vector2(0,67),
                        new Vector2(22,48),new Vector2(41,0));
                }
            }
            // Staggered brass rounds in a black tray. Copper noses stand above
            // the case so a side-on view remains distinct from a drink or gun.
            for(int i=-1;i<=1;i++)
            {
                float x=i*.17f, h=i==0?.413f:.368f;
                Vector3 At(float y)=>new Vector3(x,y,0);
                b.Rod(Blue,At(.23f),At(.271f),.079f,-1,12);
                b.Rod(Yellow,At(.268f),At(h),.065f,-1,12);
                b.Rod(Black,At(h-.021f),At(h),.067f,-1,12);
                b.Rod(Copper,At(h),At(h+.078f),.056f,.037f,12);
                b.Rod(Copper,At(h+.078f),At(h+.107f),.037f,.011f,12);
            }
        }
    }
}
