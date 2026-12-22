using UnityEngine;
using System.IO;
using System.Collections.Generic;

namespace HeatRoyale
{
    public sealed partial class Juice
    {
        // 89 sets of two independently rendered reports and a contact sound,
        // followed by four distinct supply cues. The mono mix keeps world
        // positions audible in stereo with Unity's normal listener panning.
        const int VoiceCount=89;
        const int DropBase=VoiceCount*3;
        readonly AudioClip[] weaponBank=new AudioClip[DropBase+4];
        readonly AudioSource[] weaponBuses=new AudioSource[22];
        readonly int[] fired=new int[(VoiceCount+1)*2];
        readonly double[] lastContact=new double[(VoiceCount+1)*2];
        int playerVoice,enemyVoice,dropVoice;
        Transform gunListener;
        void InitWeaponAudio(Transform listener)
        {
            gunListener=listener;
            var data=Resources.Load<TextAsset>("WeaponAudio");
            var buffer=data.bytes;
            Resources.UnloadAsset(data);
            using(var reader=new BinaryReader(new MemoryStream(buffer,false)))
            {
                if(reader.ReadUInt32()!=0x3958464b||reader.ReadInt32()!=32000||
                    reader.ReadInt32()!=weaponBank.Length)
                    throw new InvalidDataException("KFX9 audio bank header");
                for(int i=0;i<weaponBank.Length;i++)
                {
                    int length=reader.ReadInt32();
                    if(length<100||length>64000)throw new InvalidDataException("KFX9 clip length");
                    float[] samples=new float[length];
                    int begin=(int)reader.BaseStream.Position;
                    int end=begin+2*length;
                    if(end>buffer.Length)throw new InvalidDataException("KFX9 truncated clip");
                    for(int t=0,pos=begin;t<length;t++,pos+=2)
                        samples[t]=(short)(buffer[pos]|buffer[pos+1]<<8)*(1f/32768);
                    reader.BaseStream.Position=end;
                    string label=i>=DropBase?"Supply "+(i-DropBase):
                        "HR-"+(1+i/3).ToString("000")+(i%3==0?" / shot A":i%3==1?" / shot B":" / contact");
                    var clip=AudioClip.Create(label,length,1,32000,false);
                    clip.SetData(samples,0);weaponBank[i]=clip;
                }
            }
            for(int i=0;i<weaponBuses.Length;i++)
            {
                var s=Art.Group(root,i<8?"Player arsenal":i<20?"Street arsenal":"Supply chimes").gameObject.AddComponent<AudioSource>();
                weaponBuses[i]=s;
                s.playOnAwake=false;s.minDistance=2.75f;s.maxDistance=42;
                s.rolloffMode=AudioRolloffMode.Linear;s.dopplerLevel=0;
                s.priority=i<8?36:i<20?132:24;
            }
        }
        void QuietWeapons()
        {
            foreach(var s in weaponBuses)if(s)s.Stop();
            System.Array.Clear(lastContact,0,lastContact.Length);
            System.Array.Clear(fired,0,fired.Length);
        }
        void EmitReport(int id,int rank,Vector3 at,bool spatial,bool impact)
        {
            if(id==92){EmitOracle21(at,spatial,impact);return;}
            if(id==91){EmitSolar20(at,spatial,impact);return;}
            if(id<1||id>VoiceCount||AudioListener.volume<=.001f)return;
            float d2=(gunListener.position-at).sqrMagnitude;
            if(spatial&&d2>42*42)return;
            int k=id+(spatial?VoiceCount+1:0);
            double now=AudioSettings.dspTime;
            if(impact)
            {
                // A fan or arc can cross several targets on the same tick.
                // Collapse the contacts, never the actual burst cadence.
                if(now<lastContact[k])return;
                lastContact[k]=now+(spatial?.061:.038);
            }
            else fired[k]++;
            int voice=spatial?8+enemyVoice++%12:playerVoice++%8;
            var s=weaponBuses[voice];
            int variant=impact?2:(fired[k]-1)&1;
            s.Stop();
            s.clip=weaponBank[3*(id-1)+variant];
            s.transform.position=at;
            s.spatialBlend=spatial?1:impact?.35f:0;
            // Preserve the pitch of recognizable mythic motifs. Keep player
            // feedback steady regardless of camera distance and frame rate.
            float variance=1+.012f*Mathf.Sin(id*5+fired[k]*4.71f);
            s.pitch=variance*(rank==6?1:1+.011f*(rank-1));
            float volume=impact?.245f:.56f;
            if(spatial)volume*=.42f/(1+.0017f*d2);
            else if(!impact&&id>=21&&id<=30)volume*=.88f;
            s.volume=volume;
            s.Play();
        }
        public void FireSound(int id,int rank,Vector3 position,bool spatial)
            =>EmitReport(id,rank,position,spatial,false);
        public void HitSound(int id,int rank,Vector3 position,bool spatial)
            =>EmitReport(id,rank,position,spatial,true);
        public void DropCue(bool mythic,bool pickup)
        {
            if(AudioListener.volume<=.001f)return;
            var s=weaponBuses[20+(dropVoice++&1)];
            s.Stop();s.clip=weaponBank[DropBase+(mythic?2:0)+(pickup?1:0)];
            s.spatialBlend=0;s.volume=pickup?.5f:.42f;
            s.Play();
        }
        internal int ReportsPlayed(int id)=>fired[id];
        internal bool VerifyWeapons(out string result)
        {
            var distinct=new HashSet<uint>();
            float peak=0,quietest=1;
            bool complete=true;
            foreach(var clip in weaponBank)
            {
                if(!clip||clip.channels!=1||clip.frequency!=32000){complete=false;continue;}
                var pcm=new float[clip.samples];
                complete&=clip.GetData(pcm,0);
                float sum=0;
                uint signature=2166136261;
                foreach(float x in pcm)
                {
                    sum+=x*x;peak=Mathf.Max(peak,Mathf.Abs(x));
                    signature=unchecked((signature^(uint)(int)(x*32768))*16777619);
                }
                quietest=Mathf.Min(quietest,Mathf.Sqrt(sum/pcm.Length));
                distinct.Add(signature);
            }
            result=$"KFX9 {distinct.Count} distinct clips, min RMS {quietest:F3}, peak {peak:F3}";
            return complete&&distinct.Count==weaponBank.Length&&peak<.95f&&quietest>.018f;
        }
    }
    public sealed partial class Showdown
    {
        void CheckAudio09()
        {
            bool valid=fx.VerifyWeapons(out var result);
            Expect(valid,result);
        }
    }
}
