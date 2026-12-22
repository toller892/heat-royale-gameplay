using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // All effects are listener-relative. None of these voices can emit
        // tactical noise, alter the combat RNG or write to the actor.
        enum AirCue22 { Cicadas, Fan, Lagoon, BreathA, BreathB, BreathC, Sigh, Ice, Splash }
        readonly AudioClip[] airCues22=new AudioClip[9];
        readonly AudioSource[] airBeds22=new AudioSource[3];
        AudioSource lungs22,sip22,relief22,splash22;
        bool airActive22;
        int breathIndex22;
        float nextBreath22,lastCool22,lastDrink22,lastWater22,coolLock22,splashLock22;
        const int AirRate22=22050;

        void InitThermalAudio22()
        {
            if(lungs22)return;
            var data=Resources.Load<TextAsset>("ThermalAudio22");
            var buffer=data.bytes;
            Resources.UnloadAsset(data);
            using(var reader=new BinaryReader(new MemoryStream(buffer,false))){
                if(reader.ReadUInt32()!=0x32324154||reader.ReadInt32()!=AirRate22||reader.ReadInt32()!=airCues22.Length)
                    throw new InvalidDataException("ThermalAudio22 bank header");
                for(int i=0;i<airCues22.Length;i++){
                    int frames=reader.ReadInt32(),channels=reader.ReadInt32();
                    if(frames<100||frames>AirRate22*12||channels!=(i<3?2:1))
                        throw new InvalidDataException("ThermalAudio22 clip format");
                    int pos=(int)reader.BaseStream.Position;
                    float[] pcm=new float[frames*channels];
                    if(pos+2*pcm.Length>buffer.Length)throw new InvalidDataException("ThermalAudio22 clip data");
                    for(int j=0;j<pcm.Length;j++,pos+=2)
                        pcm[j]=(short)(buffer[pos]|buffer[pos+1]<<8)*(1f/32768f);
                    reader.BaseStream.Position=pos;
                    var clip=AudioClip.Create(((AirCue22)i).ToString(),frames,channels,AirRate22,false);
                    clip.SetData(pcm,0);airCues22[i]=clip;
                }
            }
            AudioSource Voice(string title,int priority){
                var bus=Art.Group(transform,title).gameObject.AddComponent<AudioSource>();
                bus.playOnAwake=false;bus.priority=priority;bus.spatialBlend=0;bus.dopplerLevel=0;
                return bus;
            }
            for(int i=0;i<airBeds22.Length;i++){
                var bed=airBeds22[i]=Voice(airCues22[i].name,192);
                bed.loop=true;bed.volume=0;bed.clip=airCues22[i];
            }
            lungs22=Voice("Effort",124);sip22=Voice("Ice and glass",78);
            splash22=Voice("Into the shallows",116);relief22=Voice("Cool air",102);
        }

        void UpdateThermalAudio22(float dt,float sun,float shelter,float water,float mist,float rain,
                                  float cool,float drink,float heat)
        {
            if(dt<=0)return;
            if(!lungs22)InitThermalAudio22();
            if(!airActive22){
                airActive22=true;
                lastCool22=cool;lastDrink22=0;lastWater22=water;
                nextBreath22=.45f;
            }
            bool audible=AudioListener.volume>.001f;
            // Let the existing storm, waterfall and ability sounds stay in front.
            float fine=(1-rain)*(1-.53f*mist);
            float mix=audible?1-.44f*zoom-.24f*hero.shot:0;
            void Bed(int index,float gain){
                var bed=airBeds22[index];
                float target=gain*mix;
                bed.volume=Lerp(bed.volume,target,1-Exp(-dt*(target<bed.volume?6.7f:3.8f)));
                if(bed.volume>.001f){
                    if(!bed.isPlaying)bed.Play();
                }else if(bed.isPlaying)bed.Stop();
            }
            Bed(0,sun*fine*(1-.73f*water)*.079f);
            Bed(1,shelter*(1-.57f*mist)*.142f);
            Bed(2,water*(1-.29f*rain)*.194f);
            void Cue(AudioSource bus,AirCue22 cue,float volume,float pitch,float delay=0){
                if(!audible)return;
                bus.Stop();bus.clip=airCues22[(int)cue];bus.volume=volume;bus.pitch=pitch;
                if(delay>0)bus.PlayDelayed(delay);else bus.Play();
            }
            coolLock22-=dt;splashLock22-=dt;nextBreath22-=dt;
            bool sip=drink>.44f && (lastDrink22<=.44f || drink-lastDrink22>.25f);
            bool dip=water>.34f && lastWater22<=.34f && splashLock22<=0;
            bool fresh=cool>.32f && lastCool22<=.32f && coolLock22<=0;
            lastDrink22=drink;lastCool22=cool;lastWater22=water;
            if(dip){
                Cue(splash22,AirCue22.Splash,.37f,1+.058f*Cos(clock*1.62f));
                splashLock22=1.32f;
            }
            if(sip||fresh){
                if(sip)Cue(sip22,AirCue22.Ice,.68f,1+.047f*Sin(clock));
                Cue(relief22,AirCue22.Sigh,sip?.32f:.205f+.09f*water,1+.047f*Cos(clock),sip?.68f:.035f);
                nextBreath22=sip?2.22f:1.63f;coolLock22=2.7f;
            }
            // The length and spacing of breaths respond to heat, exertion
            // and relief. Duck them while listening through a sight.
            float strain=InverseLerp(44,95,heat);
            if(strain>.001f && nextBreath22<=0){
                int turn=++breathIndex22;
                float variation=Sin(turn*2.39f);
                float speed=.91f+.17f*strain+.045f*variation;
                Cue(lungs22,AirCue22.BreathA+turn%3,.225f*Sqrt(strain)*(.86f+.14f*hero.pace),speed);
                nextBreath22=Max(1.44f/speed+.032f,4.35f-2.74f*strain-.12f*hero.pace+.17f*variation);
            }
            float breath=Clamp01((heat-41)*.21f)*(1-.47f*zoom)*(1-Max(cool,drink));
            if(lungs22.isPlaying)lungs22.volume=MoveTowards(lungs22.volume,.225f*Sqrt(strain)*breath*(.86f+.14f*hero.pace),dt*1.8f);
        }

        void StopThermalAudio22()
        {
            if(!airActive22)return;
            airActive22=false;
            foreach(var bed in airBeds22){bed.Stop();bed.volume=0;}
            lungs22.Stop();relief22.Stop();sip22.Stop();splash22.Stop();
            coolLock22=splashLock22=0;
        }

        void DisposeThermalAudio22()
        {
            StopThermalAudio22();
            foreach(var bus in airBeds22)if(bus)Destroy(bus.gameObject);
            foreach(var bus in new[]{lungs22,relief22,sip22,splash22})if(bus)Destroy(bus.gameObject);
            foreach(var clip in airCues22)if(clip)Destroy(clip);
        }
    }
}
