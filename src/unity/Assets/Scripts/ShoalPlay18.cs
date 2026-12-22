using UnityEngine;
using System.Collections.Generic;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        bool shoal18;
        Transform coast18;
        RenderTexture plan18;
        static readonly Vector3[] docks18={
            RV(-52,0,-2),RV(-48,0,25),RV(-48,0,-26),RV(-62,0,43),RV(-63,0,-42),
            RV(-16,0,42),RV(16,0,42),RV(12,0,-9),RV(-12,0,10),
            RV(32,0,23),RV(32,0,-23),RV(58,0,-37),RV(58,0,37)};
        internal static bool Bench18(Vector3 p){foreach(var q in docks18)if((p-q).sqrMagnitude<8)return true;return false;}
        void Sun18(float t,float view){
            Semporna18.Set(t,view);
            float wet=weather.rain;
            var sun=RenderSettings.sun;
            sun.transform.rotation=Quaternion.Euler(32+10*Mathf.Sin(t*.011f),218+27*t/300,0);
            sun.color=Color.Lerp(new Color(1,.919f,.779f),new Color(.79f,.91f,1),wet);
            sun.intensity=1.21f-.51f*wet;sun.shadowStrength=.93f-.45f*wet;
            Shader.SetGlobalVector("_SkyLight15",-sun.transform.forward);
        }
        void BuildCoast18(){
            decor=coast18=Art.Group(transform,"Semporna • shifting sands");
            Sun18(0,0);
            Semporna18.Build(decor);
            foreach(var p in new[]{RV(-44,0,19),RV(-62,0,-20),RV(-51,0,-16),RV(-32,0,22),RV(-18,0,-2),RV(23,0,2),RV(1.84f,0,23),
                RV(-21,0,38),RV(-8,0,42),RV(11,0,38),RV(25,0,42),RV(36,0,-26),RV(56,0,19),RV(46,0,-42),RV(42,0,21)})
                Crate(p.x,p.z,p.z*4);
            Physics.SyncTransforms();ShoalRoute18.Bake();BakeDistrictPlan();plan18=districtPlan;
        }
        void ArrangeShoal18(){
            var taken=new List<Vector3>(docks18);
            var pool=new List<Vector3>();
            foreach(var p in ShoalRoute18.Lanes)
                if(ShoalRoute18.SafePad(p)&&!Bench18(p)&&MelakaRoute13.Free(p,.60f))pool.Add(p);
            bool Far(Vector3 p,float m){
                foreach(var q in taken)if((p-q).sqrMagnitude<m*m)return false;
                return true;
            }
            Vector3 Place(Vector3 aim,bool gun=false){
                Vector3 result=default;float score=float.MaxValue;
                foreach(var p in pool){
                    float d=(p-aim).sqrMagnitude;
                    float e=gun?Mathf.Abs(d-18):d;
                    if(e>=score||!Far(p,3.2f))continue;
                    if(gun&&(d>100||!ShoalRoute18.Clear(aim,p)))continue;
                    score=e;result=p;
                }
                if(score==float.MaxValue)throw new System.InvalidOperationException("Unreachable coast supply near "+aim);
                taken.Add(result);return result;
            }
            var fixedLoot=new HashSet<Loot>();
            weaponPads[0].pos=Semporna18.Start+RV(6.5f,0,0);
            taken.Add(weaponPads[0].pos);fixedLoot.Add(weaponPads[0]);
            Vector3[] seeds={RV(-60,0,39),RV(-49,0,-30),RV(-32,0,19),RV(-37,0,-39),
                RV(-14,0,40),RV(6,0,40),RV(27,0,40),RV(3,0,-10),RV(-5,0,6),
                RV(58,0,32),RV(34,0,16),RV(58,0,5),RV(34,0,-16),RV(58,0,-24),RV(35,0,-42)};
            for(int i=0;i<seeds.Length;i++){
                var p=Semporna18.Starts[i]=Place(seeds[i]);
                weaponPads[i+1].pos=Semporna18.Guns[i]=Place(p,true);
                fixedLoot.Add(weaponPads[i+1]);
            }
            int gunIndex=16;
            foreach(int sign in new[]{-1,1}){
                foreach(var target in new[]{RV(-38,3.6f,11*sign),RV(46,3.6f,30*sign),RV(4*sign,5,1),RV(58,0,18*sign),RV(-58,0,31*sign)}){
                    var l=weaponPads[gunIndex++];l.pos=Place(target);fixedLoot.Add(l);
                }
            }
            for(int i=pool.Count-1;i>0;i--){
                int j=deals.Next(i+1);var temp=pool[i];pool[i]=pool[j];pool[j]=temp;
            }
            int k=0;
            foreach(var l in items){
                if(fixedLoot.Contains(l))continue;
                while(k<pool.Count&&!Far(pool[k],3.95f))k++;
                if(k==pool.Count)throw new System.InvalidOperationException("Semporna loot capacity");
                l.pos=pool[k++];taken.Add(l.pos);
            }
            pads09.Clear();
        }
        void IndexShoal18(){
            foreach(var p in ShoalRoute18.Lanes){
                if(!ShoalRoute18.SafePad(p)||Bench18(p)||Climate.Inside(p)||
                    Physics.CheckCapsule(p+Vector3.up*.95f,p+Vector3.up*26,.85f,Arena))continue;
                bool empty=true;
                foreach(var l in items)if((l.pos-p).sqrMagnitude<6){empty=false;break;}
                if(empty)pads09.Add(p);
            }
        }
        string Area18(float x,float z)=>x< -29?"MABUL":x>30?"KAPALAI":z< -28?"MATAKING":z>29?"NORTH WALK":Mathf.Abs(x)<14&&Mathf.Abs(z)<14?(hero.Pos.y>3?"HELIPAD":"DIVE RIG"):"LAGOON";
        string TideText18(){
            float t=Mathf.Repeat(clock,86);
            if(t<30)return T("LOW TIDE","沙洲开放")+"    "+Mathf.CeilToInt(38-t)+"s";
            if(t<38)return T("TIDE RISING","涨潮 · 撤离沙洲")+"    "+Mathf.CeilToInt(38-t)+"s";
            if(t<74)return T("HIGH TIDE","涨潮 · 走栈道")+"    "+Mathf.CeilToInt(74-t)+"s";
            return T("LOW TIDE","沙洲开放")+"    "+Mathf.CeilToInt(124-t)+"s";
        }
        void TideMap18(float x,float y,float k){
            Color c=Semporna18.Ebb>.55f?gold:Art.Tint("137595");
            for(int m=-25;m<30;m+=2)Tile(x+(m-1.2f)*k,y-(Semporna18.Shoal(m)+3.6f)*k,2.6f*k,7*k,Op(c,.82f),1);
        }
    }
}
