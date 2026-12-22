using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator ReleaseChecks()
        {
            yield return new WaitForSecondsRealtime(.28f);
            bool prior=lobbyMusic;lobbyMusic=true;
            Expect(fx.HasTrack,"offline stereo loop loaded");
            StartIdents(includeStory:false);
            bool silent=true,sequence=true;
            for(int i=0;i<635&&phase==Phase.Startup;i++)
            {
                if(i==42)sequence&=slate==Ident.Orbit&&orbitMark&&openingArt.GetTexture("_Emblem")==orbitMark;
                if(i==195)sequence&=slate==Ident.Tide&&tideMark&&openingArt.GetTexture("_Emblem")==tideMark;
                if(i==381)sequence&=slate==Ident.Advisory&&HealthLines.Length==4;
                RadioTick(Frame);
                silent&=fx.TrackGain==0&&!fx.RadioPlaying&&!flying&&!flyoverSky.enabled&&world.cullingMask==0;
                AdvanceIdent(Frame);
            }
            Expect(silent,"no radio or panorama over startup");
            Expect(sequence&&phase==Phase.Title&&lens.startup==null,"two icons then notice then lobby");
            Expect(InSurf&&surfPaint&&lobbyTime==0&&phase==Phase.Title,"surf follows notice");
            for(int j=0;j<20;j++){LobbyIdle(Frame);RadioTick(Frame);}
            Expect(fx.TrackGain==0,"wave leads the lobby track");
            LobbyIdle(Frame);RadioTick(Frame);
            Expect(fx.TrackGain>0&&fx.TrackGain<.05f,"music fade-in starts gently");
            for(int i=0;i<56;i++){LobbyIdle(Frame);RadioTick(Frame);yield return null;}
            Expect(fx.TrackGain>.46f&&fx.RadioPlaying&&!InSurf&&!surfTarget,"music running in lobby after surf");
            yield return Photo("radio");
            SwitchMusic();
            for(int i=0;i<26;i++)RadioTick(Frame);
            Expect(fx.TrackGain==0 && !lobbyMusic,"independent music off");
            yield return Photo("radioOff");
            SwitchMusic();for(int i=0;i<60;i++)RadioTick(Frame);
            Expect(fx.TrackGain>.46f&&lobbyMusic,"independent music on");
            MuteAudio();Expect(AudioListener.volume==0,"M still mutes all sources");MuteAudio();
            LaunchRound();
            Expect(flying&&phase==Phase.Fight&&!previewSequence&&clock==0,"play enters map flyover");
            RadioTick(Frame);Expect(fx.TrackGain>0&&fx.TrackGain<.49f,"round fades out radio");
            for(int i=0;i<23;i++){AdvanceFlight(Frame);RadioTick(Frame);}
            Expect(fx.TrackGain==0,"silent radio while fighting");
            Title();RadioTick(1);
            Expect(fx.TrackGain>.46f,"back to lobby resumes");
            Range();RadioTick(.5f);Expect(fx.TrackGain==0,"silent radio in practice");
            lobbyMusic=prior;
            for(int view=0;view<=1;view++)
            for(int weapon=1;weapon<=3;weapon++)
            {
                string id="view "+view+" gun "+weapon;
                fps=view==1;Range();hero.Select(weapon);WaitSteps(24);
                WaitSteps(1,true);WaitSteps(12);int n=hero.Loaded;
                Reload(hero,true);
                int frames=Mathf.CeilToInt(Actor.LoadTime(weapon)/Frame);
                int lag=0;
                for(;lag<frames+2&&hero.Reloading;lag++)WaitSteps(1);
                Expect(Mathf.Abs(frames-lag)<=1&&hero.Loaded==n+1&&hero.Spare==Actor.Capacity(weapon),"load timing "+id);
                WaitSteps(1,true);WaitSteps(17);Reload(hero,true);WaitSteps(frames/2);
                int priorCount=hero.Loaded;
                PickWeapon(weapon==1?2:1);WaitSteps(4);PickWeapon(weapon);WaitSteps(37);
                Expect(!hero.Reloading&&hero.Loaded==priorCount && priorCount==n,"no free rounds on interruption "+id);
            }
            Debug.Log("RELEASE DONE errors="+errors);Application.Quit(errors);
        }
        void ReleaseStep(int frame)
        {
            if(frame==0){Zh=true;lobbyMusic=true;StartIdents(includeStory:false);}
            RadioTick(Frame);
            if(phase==Phase.Startup)
            {
                AdvanceIdent(Frame);
                if(frame==48)Expect(slate==Ident.Orbit&&!flying,"record FeedMob");
                if(frame==184)Expect(slate==Ident.Tide&&!flying,"record Tony summer");
                if(frame==423)Expect(slate==Ident.Advisory&&!flying,"record health notice");
                return;
            }
            if(frame<840)
            {
                if(frame==738)ChooseCast(2);
                if(frame==780)ChooseCast(0);
                LobbyIdle(Frame);
                if(frame==659)Expect(InSurf&&!flying&&lobbyTime>.44f,"lobby surf on cue");
                if(frame==821)Expect(fx.TrackGain>.45f&&!flying&&castIndex==0&&phase==Phase.Title,"music and fighter select");
                return;
            }
            if(frame==840){fps=false;LaunchRound();}
            int t=frame-840;
            if(flying)AdvanceFlight(Frame*(FlightSeconds/3.8f));
            else Tick(Frame,t>=253?Vector3.forward:Vector3.zero,false,false);
            if(t==61)Expect(flying&&clock==0&&hero.heat==36.5f,"map after selection only");
            if(t==346)Expect(hero.armed&&fx.TrackGain==0&&!hands.enabled,"camera handoff and first pickup");
        }
    }
    public sealed partial class Juice
    {
        internal bool RadioPlaying=>radio&&radio.isPlaying;
    }
}
