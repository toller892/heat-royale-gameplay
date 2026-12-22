using UnityEngine;
using System.Collections.Generic;

namespace HeatRoyale
{
    internal static class MelakaLights13
    {
        // Art.Batch preserves the vertex marker even for lamps on moving boats.
        internal static void Bulb(Transform parent,Vector3 localPos,Vector3 size,string hex)
            => Art.Ball(parent,"Lit glass 13",localPos,size,hex);
    }
    public sealed partial class Showdown
    {
        bool melaka13;
        float dusk13;
        int mapChoice13;
        Transform harborWorld13,towerWorld13;
        RenderTexture towerPlan13,harborPlan13;
        readonly List<Cover>[] coverSets16={new List<Cover>(),new List<Cover>(),new List<Cover>(),new List<Cover>()};
        static readonly Vector3[] harborBenches13={
            StreetPoint(3.6f,-23.6f),StreetPoint(-20,13),StreetPoint(21,15),StreetPoint(-3,23),
            StreetPoint(-26,-29),StreetPoint(-51,15),StreetPoint(51,15),
            StreetPoint(3,-57),new Vector3(14,6,55),
            StreetPoint(-51,-43),StreetPoint(51,-43),StreetPoint(-51,43),StreetPoint(51,43)
        };
        internal static bool BenchNear13(Vector3 site)
        {
            foreach(var b in harborBenches13)if((b-site).sqrMagnitude<9)return true;
            return (site-RV(0,0,17)).sqrMagnitude<9;
        }
        int ChooseMap13()=>mapChoice13==4?deals.Next(4):mapChoice13;
        void CycleMap13()=>SelectDestination221((mapChoice13+1)%5);

        void SwitchMap13(int map)
        {
            int old=shoal18?3:island16?2:melaka13?1:0;
            if(map!=old)
            {
                ClearFalls();ReleaseFalls();
                if(!towerWorld13){towerWorld13=decor;towerPlan13=districtPlan;}
                if(island16)StopIsland16();
                if(melaka13)ResetRiver13();
                decor.gameObject.SetActive(false);
                coverSets16[old].Clear();coverSets16[old].AddRange(covers);
                covers.Clear();covers.AddRange(coverSets16[map]);
                MelakaRoute13.Active=melaka13=map==1;
                IslandRoute16.Active=island16=map==2;
                Semporna18.Active=shoal18=map==3;
                Shader.SetGlobalVector("_Tide18",Vector4.zero);
                Shader.SetGlobalVector("_Melaka13",Vector4.zero);
                Shader.SetGlobalVector("_Island16",Vector4.zero);
                QualitySettings.shadowDistance=shoal18?122:island16?114:67;
                world.farClipPlane=shoal18?500:island16?470:260;
                var sun=RenderSettings.sun;
                sun.shadowCustomResolution=(island16||shoal18)?4096:-1;
                sun.transform.rotation=Quaternion.Euler(53,33,0);
                sun.shadowStrength=.965f;sun.intensity=1.1f;sun.color=new Color(1,.95f,.87f);
                Shader.SetGlobalVector("_SkyLight15",-sun.transform.forward);
                for(int j=0;j<forgeMarks.Count;j++)forgeMarks[j].parent.position=DistrictBenches[j];
                ShowHorizon(0);pads09.Clear();
                if(shoal18&&!coast18){
                    BuildCoast18();BindFootprint15();
                }
                else if(melaka13&&!harborWorld13)
                {
                    decor=harborWorld13=Art.Group(transform,"Melaka • Straits of gold");
                    BuildMelaka13();ResetRiver13();BindFootprint15();
                    Physics.SyncTransforms();MelakaRoute13.Bake();LightMelaka13(0);
                    foreach(var vessel in ferry13)vessel.gameObject.SetActive(false);
                    BakeDistrictPlan();harborPlan13=districtPlan;
                    foreach(var vessel in ferry13)vessel.gameObject.SetActive(true);
                }
                else if(island16&&!islandWorld16)
                {
                    decor=islandWorld16=Art.Group(transform,"Langkawi • Sky Bridge");
                    Shader.SetGlobalTexture("_Shelter15",Texture2D.blackTexture);
                    Sky16(0);Island16.Build(decor);SkyBridge16.Build(decor);BuildCable16();
                    BuildSupply16();BindFootprint15();
                    Physics.SyncTransforms();IslandRoute16.Bake();
                    foreach(var c in cabins16)c.gameObject.SetActive(false);
                    BakeDistrictPlan();islandPlan16=districtPlan;
                    foreach(var c in cabins16)c.gameObject.SetActive(true);
                }
                else
                {
                    decor=shoal18?coast18:island16?islandWorld16:melaka13?harborWorld13:towerWorld13;
                    districtPlan=shoal18?plan18:island16?islandPlan16:melaka13?harborPlan13:towerPlan13;
                    decor.gameObject.SetActive(true);
                    BindFootprint15();
                    Physics.SyncTransforms();
                }
            }
            if(melaka13){ResetRiver13();LightMelaka13(0);}
            if(shoal18){Rig18.Tick(0,null);Sun18(0,0);}
        }
        void DisposeMelaka13()
        {
            DisposeAir17();Semporna18.Active=false;Shader.SetGlobalVector("_Tide18",Vector4.zero);
            foreach(var spare in new[]{towerPlan13,harborPlan13,islandPlan16,plan18})
                if(spare&&spare!=districtPlan){spare.Release();Destroy(spare);}
            if(water13)Destroy(water13);
            MelakaRoute13.Active=IslandRoute16.Active=false;
            Shader.SetGlobalVector("_Island16",Vector4.zero);
            Shader.SetGlobalVector("_Melaka13",Vector4.zero);
        }
        void LightMelaka13(float elapsed)
        {
            dusk13=Mathf.SmoothStep(0,1,Mathf.InverseLerp(14,135,elapsed));
            float wet=MelakaRoute13.Rain=elapsed<=0?0:weather.rain;
            Shader.SetGlobalVector("_Melaka13",new Vector4(1,dusk13,elapsed,wet));
            var key=RenderSettings.sun;
            float gold=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.09f,.50f,dusk13));
            float night=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.50f,.94f,dusk13));
            // Separate orbits. Hand the single shadow map over in twilight,
            // when neither disc is casting a readable directional shadow.
            float setting=Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.54f,night));
            float rising=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.48f,1,night));
            float altitude=Mathf.Lerp(39f,11f,gold)-17f*setting;
            float heading=307-57*gold;
            var moon=Quaternion.Euler(4+32*rising,112,0);
            Shader.SetGlobalVector("_SkyLight15",Quaternion.Euler(altitude,heading,0)*Vector3.back);
            Shader.SetGlobalVector("_MelakaMoon16",moon*Vector3.back);
            float handoff=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.36f,.64f,night));
            key.transform.rotation=Quaternion.Slerp(Quaternion.Euler(Mathf.Max(4,altitude),heading,0),moon,handoff);
            var direct=Color.Lerp(new Color(1,.955f,.862f),new Color(1,.682f,.434f),gold);
            key.color=Color.Lerp(direct,new Color(.53f,.69f,1),night);
            float directWeight=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(0,.36f,night))
                +Mathf.SmoothStep(0,1,Mathf.InverseLerp(.64f,1,night));
            key.shadowStrength=.965f*directWeight;
            key.intensity=Mathf.Max(.001f,(Mathf.Lerp(1.14f,.73f,night)-.17f*wet)*directWeight);
        }
        void BuildMelaka13()
        {
            var baseplate=Art.Group(decor,"Quayside");
            foreach(int s in new[]{-1,1}){
                Art.Box(baseplate,"Bank",RV(0,-.5f,38*s),RV(148,1,66),"E3B38F",true);
                Art.Box(baseplate,"Riverside walk",RV(0,.002f,7.52f*s),RV(143,.008f,3.3f),"F6CE9E");
                Art.Box(baseplate,"Sea green tile",RV(0,.009f,9.17f*s),RV(144,.009f,.13f),"247A7E");
                for(int j=-34;j<=34;j++){
                    Art.Box(baseplate,"Border",RV(j*2,.012f,8.79f*s),RV(1.92f,.01f,.21f),j%2==0?"CD6552":"F5E4B3");
                    if(j%3==0)Art.Box(baseplate,"Glaze",RV(j*2,.013f,7.35f*s),RV(.52f,.01f,.52f),"D18766",false,RV(0,45,0));
                }
                foreach(int side in new[]{-1,1}){
                    Art.Box(baseplate,"Cart lane",RV(27*side,.002f,38*s),RV(5,.009f,57),"CC9179");
                    for(int j=0;j<14;j++)Art.Box(baseplate,"Paint",RV(27*side,.011f,s*(11+4*j)),RV(.09f,.012f,1.9f),"FFE7AF");
                }
                for(int j=0;j<30;j++)
                    Art.Box(baseplate,"Jonker border",RV(2.58f*s,.011f,-10.5f-j*2),RV(.14f,.02f,1.96f),j%2==0?"F3CF8F":"A94739");
            }
            MelakaEdges13.Build(baseplate);Art.Batch(baseplate,true);
            var north=Art.Group(decor,"Clock square");
            MelakaNorth13.Build(north);Art.Batch(north,true);
            var south=Art.Group(decor,"Lantern market");
            MelakaSouth13.Build(south);Art.Batch(south,true);
            BuildRiver13(decor);
            foreach(int s in new[]{-1,1}){
                Stall13(4.6f*s,-26,s==1?"E04342":"16868B");Stall13(4.6f*s,-46,s==1?"EE9331":"C33346");
                Crate(s*20.2f,-24,s*11);Crate(s*11,-47,-s*6);Crate(s*22,22,s*14);
                Crate(s*24,-8,s*6);Crate(s*33,10,s*10);Crate(s*34,45,s*5);
                Crate(s*4.1f,10,s*6);Crate(s*18,40,s*7);
                foreach(int a in new[]{-1,1})
                    foreach(int z in new[]{13,21,40,54})Crate((z%2==0?44:61)*s,z*a,s*11);
            }
        }
        void Stall13(float x,float z,string color)
        {
            var r=Art.Group(decor,"Night market • fruit",RV(x,0,z));
            r.localEulerAngles=RV(0,x>0?90:-90,0);
            var c=r.gameObject.AddComponent<BoxCollider>();c.center=RV(0,1.34f,0);c.size=RV(2.48f,2.68f,1.55f);
            Art.Box(r,"Counter",RV(0,.48f,0),RV(2.38f,.94f,1.36f),"853F31");
            Art.Box(r,"Panel",RV(0,.51f,0),RV(2.29f,.69f,1.4f),color);
            Art.Box(r,"Oak",RV(0,.98f,0),RV(2.52f,.12f,1.53f),"F3B368");
            foreach(int s in new[]{-1,1}){
                Art.Box(r,"Post",RV(s*1.11f,1.63f,.53f),RV(.095f,1.78f,.095f),"562F37");
                MelakaLights13.Bulb(r,RV(s*.97f,2.14f,-.44f),RV(.21f,.26f,.21f),"FFCC56");
            }
            for(int j=-4;j<=4;j++){
                string shade=j%2==0?color:"FFE2AE";
                Art.Box(r,"Canvas",RV(j*.3f,2.55f,0),RV(.302f,.13f,1.82f),shade,false,RV(-11,0,0));
                Art.Box(r,"Hem",RV(j*.3f,2.313f,-.85f),RV(.301f,.20f,.073f),shade);
            }
            var bin=Art.Group(r,"Produce");
            for(int j=-3;j<=3;j++)for(int t=-1;t<=1;t++)
                Art.Ball(bin,"Fresh fruit",RV(.31f*j,1.18f,.33f*t),Vector3.one*.339f,j>=2?"A5D12E":j<0?"EE4821":"FFA325");
            Art.Batch(r,true);RegisterCover(r,CoverKind.Produce,20).stock=bin;
        }
    }
}
