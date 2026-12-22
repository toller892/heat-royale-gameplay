using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator CheckLobby22(){
            yield return null;
            Title();lobbyTime=3;mapChoice13=3;Zh=true;ChooseCast(1,false);Challenge.Select(1);
            foreach(var shot in new[]{("22-lobby",6.92f),("22-fan",4.6f),("22-brow",2.12f)}){
                lobbyTime=shot.Item2;ignite22=-3;
                HeatLobbyFrame22();MenuPose(Frame);
                yield return Photo(shot.Item1);
            }
            Expect(metal22&&metal22.shader.isSupported&&titlePaint22&&titlePaint22.shader.isSupported&&
                actionPaint22&&actionPaint22.shader.isSupported&&letters22&&actions22,"molten controls and logo loaded");
            Expect(marks22&&marks22.width==1024&&marks22.height==384,"24 marks loaded");
            var l=Mathf.Max(62,(W-1170)*.28f+56);
            var y=H*.5f-334;
            yield return RosterButton(new Vector2(l+160,y+250));
            Expect(mapChoice13==1,"pick Melaka");
            yield return RosterButton(new Vector2(l+364,y+291));
            Expect(Challenge.Level==2,"hell button");
            bool before=fps;
            yield return RosterButton(new Vector2(l+343,y+476));
            Expect(fps!=before,"camera button");
            bool music=lobbyMusic;float volume=AudioListener.volume;
            yield return RosterButton(new Vector2(W-227,46));
            Expect(lobbyMusic!=music,"music switch");
            yield return RosterButton(new Vector2(W-227,46));
            yield return RosterButton(new Vector2(W-169,46));
            Expect(lobbyMusic==music&&volume!=AudioListener.volume,"separate sound switch");
            yield return RosterButton(new Vector2(W-169,46));
            Expect(volume==AudioListener.volume,"sound restored");
            yield return RosterButton(new Vector2(W-55,H*.5f+52));
            Expect(turntable22>0,"rotate icon");
            LobbyIdle(.21f);Expect(spin>43,"turntable motion");
            yield return RosterButton(new Vector2(W-55,H*.5f+106));
            Expect(inspectTarget==1,"close-up icon");
            yield return RosterButton(new Vector2(W-55,H*.5f+106));
            yield return RosterButton(new Vector2(W-55,H*.5f-70));
            Expect(actingReel,"face reel");
            int cue=mood;
            yield return RosterButton(new Vector2(W-55,H*.5f-15));
            Expect(mood!=cue,"change expression");
            yield return RosterButton(new Vector2(W-55,H*.5f-70));
            yield return RosterButton(new Vector2(W-113,46));
            Expect(!Zh,"language globe");
            ChooseCast(2);LobbyIdle(.17f);
            yield return Photo("22-lobby-en");
            yield return RosterButton(new Vector2(l+413,y+475));
            Expect(practice&&phase==Phase.Fight,"target opens practice");
            yield return null;
            Expect(Shader.GetGlobalVector(TitleID22).x==0,"title effects do not enter practice");
            Title();yield return RosterButton(new Vector2(W-56,47));
            Expect(previewSequence,"preview clapperboard");
            Title();
            yield return RosterButton(new Vector2(l+289,y+603));
            Expect(armoryOpen,"molten armory opens");
            yield return null;
            Expect(Shader.GetGlobalVector(TitleID22).x==0,"armory uses its own lighting");
            Debug.Log("LOBBY22 DONE errors="+errors);Application.Quit(errors);
        }
    }
}
