using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Juice
    {
        // Separate from the UI, weather and match stingers. The global listener
        // still controls this source, including the existing M shortcut.
        AudioSource radio;
        float radioLevel;
        bool radioWanted,radioStarted;

        internal void InitRadio()
        {
            if(radio)return;
            radio=Art.Group(root,"Kopi 88  /  Lime & Ice").gameObject.AddComponent<AudioSource>();
            radio.playOnAwake=false;
            radio.volume=0;
            radio.loop=true;
            radio.spatialBlend=0;
            radio.dopplerLevel=0;
            radio.priority=64;
            radio.clip=Resources.Load<AudioClip>("LobbyMusic");
            if(!radio.clip)Debug.LogError("Missing LobbyMusic.ogg");
        }

        internal void SetRadio(bool inLobby)
        {
            if(!radio||!radio.clip||radioWanted==inLobby)return;
            radioWanted=inLobby;
            if(!inLobby)
            {
                if(radioStarted&&radioLevel<=0)radio.Pause();
                return;
            }
            if(!radioStarted){radio.Play();radioStarted=true;}
            else if(radioLevel<=0)radio.UnPause();
        }

        internal void StepRadio(float realDt)
        {
            if(!radio||!radioStarted)return;
            float previous=radioLevel;
            radioLevel=Mathf.MoveTowards(radioLevel,radioWanted?1:0,
                Mathf.Max(realDt,0)/(radioWanted?.74f:.32f));
            if(previous==radioLevel)return;
            radio.volume=.49f*Mathf.SmoothStep(0,1,radioLevel);
            if(radioLevel==0&&!radioWanted)radio.Pause();
        }

        internal void DisposeRadio()
        {
            if(!radio)return;
            radio.Stop();
            radio.clip=null;
            Object.Destroy(radio.gameObject);
            radio=null;radioStarted=radioWanted=false;radioLevel=0;
        }
    }
}
