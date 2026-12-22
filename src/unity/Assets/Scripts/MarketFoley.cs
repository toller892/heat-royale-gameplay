using UnityEngine;

namespace HeatRoyale
{
    public enum Finish { Stone, Timber, Steel, None, Glass }
    internal static class Surfaces
    {
        internal static Finish Kind(Collider hit)
        {
            if(!hit)return Finish.None;
            switch(hit.name)
            {
                case "Market crate":case "Timber":case "Produce stand":case "Service counter":
                case "Palm trunk":case "Continuous stair ramp":case "Stair back":
                case "Stair skirt":case "Canvas roof":return Finish.Timber;
                case "Stair balusters":case "Gallery side rail":case "Gallery end rail":
                case "Gallery glass":return Finish.Glass;
                case "Rig steel":case "Kopi 88 sign":return Finish.Steel;
                default:return Finish.Stone;
            }
        }
    }

    public sealed partial class Juice
    {
        readonly AudioClip[] samples=new AudioClip[16];
        int variant;
        internal bool HasFoley=>System.Array.TrueForAll(samples,c=>c!=null);
        void LoadFoley()
        {
            string[] names={"impactMining","impactWood_medium","impactMetal_medium","footstep_concrete",
                "footstep_wood","impactMetal_light","impactTin_medium","impactPunch_medium"};
            for(int i=0;i<16;i++)samples[i]=Resources.Load<AudioClip>("Impact/"+names[i/2]+"_00"+(i%2));
            if(!HasFoley)Debug.LogWarning("Missing Kenney sample");
        }
        void Foley(int index,Vector3 point,float gain,bool spatial,float speed)
        {
            var clip=samples[index];if(!clip)return;
            var s=sounds[soundIndex++%sounds.Length];
            s.Stop();s.transform.position=point;
            s.clip=clip;s.pitch=speed;s.spatialBlend=spatial?1:0;s.volume=gain;
            s.Play();
        }
        public void Step(Vector3 point,bool other,int foot,float pace)
        {
            float gain=Mathf.Lerp(.148f,.334f,pace)*(other?.48f:1f);
            bool timber=point.y>.18f&&Mathf.Abs(point.x)<8.3f&&point.z>0&&point.z<13.5f;
            Foley((timber?8:6)+(foot>0?1:0),point,gain,other,1+.156f*pace);
        }
        public void Magazine(Vector3 point,bool other,bool seated)
            =>Foley((seated?12:10)+(variant++&1),point,other?.15f:.46f,other,seated?1.23f:1.52f);
        public void Contact(Vector3 point,Finish finish,bool local)
        {
            if(finish==Finish.Glass)return;
            int index=finish==Finish.None?14:(int)finish*2;
            float gain=local?.52f:.22f;
            Foley(index+(variant++&1),point,finish==Finish.Steel?gain*.68f:gain,true,
                finish==Finish.Stone?1.35f:finish==Finish.Timber?1.15f:.97f);
        }
    }
}
