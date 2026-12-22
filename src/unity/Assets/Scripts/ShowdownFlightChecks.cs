using UnityEngine;
using System.Collections;
namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        IEnumerator FlyChecks()
        {
            yield return new WaitForSecondsRealtime(.28f);
            bool zhBefore=Zh;Zh=true;
            StartIdents(includeStory:false);
            Expect(orbitMark&&tideMark&&orbitMark!=tideMark&&orbitMark.width>=900&&tideMark.width>=900,"two distinct high-resolution studio marks");
            Expect(phase==Phase.Startup&&slate==Ident.Orbit&&lens.startup==openingArt&&openingArt.GetTexture("_Emblem")==orbitMark,"first frame FeedMob emblem");
            int expos=0;float startupTime=0;
            for(int j=0;j<635 && phase==Phase.Startup;j++)
            {
                AdvanceIdent(Frame);startupTime+=Frame;
                if(flying||flyoverSky.enabled||lens.aerial>0||streetActive||clock!=0)expos++;
                if(phase==Phase.Startup&&(world.cullingMask!=0||hands.enabled||lens.startup!=openingArt))expos++;
                if(j==48||j==109||j==141||j==152||j==162||j==172||j==185||j==207||j==233||j==257||j==277||j==356||j==520)
                    yield return Photo("welcome"+j);
                if(j==48)Expect(slate==Ident.Orbit&&chimeFired,"FeedMob chime");
                if(j==185)Expect(slate==Ident.Tide&&chimeFired&&openingArt.GetTexture("_Emblem")==tideMark,"second frame summer surf with separate chime");
                if(j==356)Expect(slate==Ident.Advisory&&!chimeFired&&HealthLines.Length==4&&System.Array.TrueForAll(HealthLines,line=>line.Contains("，")&&line.EndsWith("。")),"third frame eight health messages");
            }
            Expect(expos==0&&Mathf.Abs(startupTime-10.50f)<.06f,"startup has no map, arena, HUD or match time");
            Expect(phase==Phase.Title&&!lens.startup&&world.cullingMask!=0&&!flying&&lens.focus>0&&lens.focusBlend==1,"cold open goes directly to lobby");
            Expect(InSurf&&surfPaint&&surfPaint.shader.isSupported,"supported lobby wave follows the advice");
            for(int i=0;i<72;i++)
            {
                LobbyIdle(Frame);
                if(i==0||i==8||i==14||i==19||i==23||i==27||i==31||i==36||i==41||i==46||i==52||i==57||i==63)
                    yield return Photo("shore"+i);
                if(i==31)Expect(InSurf&&surfTarget&&!flying&&world.cullingMask!=0,"render wave over live character camera");
            }
            Expect(!InSurf&&!surfTarget&&phase==Phase.Title&&!flying,"surf gives control to lobby and returns texture");
            yield return Photo("afterStartup");
            StartIdents(includeStory:false);
            AdvanceIdent(.08f,true);Expect(slate==Ident.Orbit,"initial accidental click ignored");
            AdvanceIdent(.17f,true);Expect(phase==Phase.Startup&&slate==Ident.Tide,"one skip only advances to second mark");
            AdvanceIdent(.23f,true);Expect(phase==Phase.Startup&&slate==Ident.Advisory,"next skip stops at notice");
            AdvanceIdent(.2f,true);Expect(phase==Phase.Startup,"notice guarded from double tap");
            AdvanceIdent(.5f,true);
            Expect(!flying&&phase==Phase.Title&&!lens.startup&&world.cullingMask!=0,"skip lands in character select only");
            Expect(InSurf,"skip from notice starts lobby wipe");
            SkipSurf();Expect(!InSurf&&phase==Phase.Title&&!flying&&clock==0&&!surfTarget,"skip wave stays in lobby");
            Zh=zhBefore;
            for(int n=0;n<2;n++)
            {
                Zh=n==0;fps=n==1;
                Title();ChooseCast(n==0?1:2);
                Expect(!flying&&phase==Phase.Title&&lens.startup==null,"character selection before deployment "+n);
                LaunchRound();
                Expect(flying&&!streetActive&&flyoverSky.enabled&&!hands.enabled,"establishing shot "+n);
                var origin=hero.Pos;var rival=team[1].Pos;
                string id="map"+n+"_";
                var start=world.transform.position;
                var tip=world.WorldToViewportPoint(new Vector3(5.416f,44.44f,45));
                var other=world.WorldToViewportPoint(new Vector3(-5.416f,44.44f,45));
                Expect(tip.z>0 && tip.y<.985f && other.y<.985f && tip.x<.94f && other.x>.12f,"open frame both spires "+tip+" "+other);
                Vector3 last=start;
                Quaternion lastQ=world.transform.rotation;
                int obstacles=0;
                float maxDist=0,maxSpin=0;
                for(int j=0;j<Mathf.RoundToInt(FlightSeconds/Frame);j++)
                {
                    if(j==70)
                    {
                        Pause();Expect(phase==Phase.Paused && flying && Vector3.Distance(world.transform.position,last)<.001f,"pause keeps crane pose");Pause();
                    }
                    AdvanceFlight(Frame);
                    if(j==0||j==31||j==76||j==105||j==132||j==152||j==172||j==187||j==200||j==212||j==223)
                        yield return Photo(id+j);
                    var here=world.transform.position;
                    maxDist=Mathf.Max(maxDist,Vector3.Distance(here,last));
                    maxSpin=Mathf.Max(maxSpin,Quaternion.Angle(lastQ,world.transform.rotation));
                    last=here;lastQ=world.transform.rotation;
                    if(Physics.CheckSphere(here,.08f,Arena,QueryTriggerInteraction.Ignore))obstacles++;
                }
                if(flying)AdvanceFlight(Frame);
                Expect(!flying&&streetActive&&arrivalRenderer.enabled&&hands.enabled==fps&&hero.model.Root.gameObject.activeSelf!=fps,"flight returns control in selected view "+n);
                Expect(clock==0&&hero.heat==36.5f&&hero.Pos==origin&&rival==team[1].Pos&&left==16&&!hero.armed,"frozen contest before GO");
                Expect(!flyoverSky.enabled && lens.aerial==0 && !previewSequence,"sky and HUD reset");
                Expect(maxDist<.54f&&maxSpin<1.6f,"continuous flight "+n+" max metres "+maxDist+" max degrees "+maxSpin);
                Expect(obstacles==0,"camera clearance "+n+" clipped frames "+obstacles);
                WaitSteps(18);yield return Photo(id+"go");
                for(int j=0;j<118;j++)Tick(Frame,Vector3.forward,false,false);
                Expect(hero.armed&&hero.Pos.z>-5&&clock<2.41f,"pickup after flyover");
                LaunchRound();AdvanceFlight(.66f);Land();
                Expect(!flying&&streetActive&&clock==0&&!hands.enabled==!fps&&!flyoverSky.enabled,"skippable "+n);
                LaunchRound();AdvanceFlight(.16f);Title();Expect(!flying&&!flyoverSky.enabled&&phase==Phase.Title,"exit to lobby");
                Range();Expect(!flying && practice&&!streetActive,"range direct");
            }
            Title();fps=false;OpenPreview();
            for(int j=0;j<119;j++)PlayPreview(Frame);
            Expect(!flying&&previewSequence&&!flyoverSky.enabled&&clock>0&&previewPart==0,"preview skips map and begins on street");
            NextPreview();FinishSteps(90);
            Expect(!flying&&!flyoverSky.enabled&&won&&onStage,"preview skip to win");
            Title();Debug.Log("FLIGHT DONE errors="+errors);Application.Quit(errors);
        }

        void FilmPass(int frame)
        {
            if(frame<300)
            {
                if(frame==0){Zh=true;Title();}
                LobbyIdle(Frame);
                return;
            }
            frame-=300;
            if(frame==0){fps=false;Zh=true;LaunchRound();}
            if(frame==360){Title();ChooseCast(2);fps=true;Zh=false;LaunchRound();}
            int t=frame<360?frame:frame-360;
            if(flying)AdvanceFlight(Frame*(FlightSeconds/3.8f));
            else Tick(Frame,t>=253?Vector3.forward:Vector3.zero,false,false);
            if(t==120)Expect(flying&&clock==0&&left==16,"film approach "+frame);
            if(t==346)Expect(!flying&&hero.armed&&hands.enabled==fps,"film handoff and pickup "+frame);
        }
    }
}
