using UnityEngine;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        bool lobbyMusic=true;
        void MuteAudio()=>AudioListener.volume=AudioListener.volume>.5f?0:1;
        void SwitchMusic()
        {
            lobbyMusic=!lobbyMusic;
            ApplySummonMix();
            if(!checking)
            {
                PlayerPrefs.SetInt("LobbyMusic",lobbyMusic?1:0);
                PlayerPrefs.Save();
            }
        }
        // Start only on the first snapshot of a summon. Each layer has its
        // own duration, so an expired intro cannot restart on a late client.
        static void PlayTimedStem(AudioSource source,float age)
        {
            if(!source||!source.clip)return;
            source.Stop();
            var clip=source.clip;
            if(age>=clip.length)return;
            source.timeSamples=Mathf.Clamp((int)(age*clip.frequency),0,clip.samples-1);
            source.Play();
        }
        void ApplySummonMix()
        {
            float lead=lobbyMusic?oracleLead21:0;
            if(oracleTheme21)oracleTheme21.volume=lobbyMusic ? .65f : 0;
            if(oracleBus21)oracleBus21.volume=Mathf.Lerp(.74f,.38f,lead);
            // Both summons can be active in LAN play. Keep the star's hit
            // and immunity cue audible while its music yields to Apollo.
            if(anthem231)anthem231.volume=lobbyMusic?AnthemGain231*(1-lead):0;
            if(starBus20)starBus20.volume=(lobbyMusic&&anthem231&&anthem231.clip) ? .49f : .66f;
        }
        void RadioTick(float delta)
        {
            fx.SetRadio(phase==Phase.Title&&lobbyTime>=.34f&&lobbyMusic);
            fx.StepRadio(delta);
        }
    }
    public sealed partial class Juice
    {
        internal bool HasTrack=>radio&&radio.clip&&radio.clip.channels==2&&radio.clip.length>=35&&radio.loop;
        internal float TrackGain=>radio.volume;
    }
}
