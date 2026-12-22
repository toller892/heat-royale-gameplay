using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        void CheckSenses()
        {
            Begin();
            Actor guard=team[2];
            var pair=new List<Actor>{guard,hero};
            var empty=new List<Loot>();
            const float dt=1f/60f;
            RivalInput DecideAt(float at)=>guard.brain.Think(guard,pair,empty,at,dt,drops);
            guard.Get(1);
            guard.drinks=1;
            MoveTo(guard,new Vector3(0,0,-6));
            MoveTo(hero,new Vector3(0,0,-10));
            // Guard faces towards the shop. Neither a quiet footstep nor
            // proximity from behind should provide a target.
            hero.pace=.355f;hero.grounded=true;
            RivalBrain.EmitNoise(hero,pair,1,20);
            var quiet=DecideAt(20);
            Expect(!quiet.shoot && !guard.brain.Searching(20) && guard.brain.Target==null,
                "slow walk behind the guard stays unnoticed");
            hero.pace=1;
            RivalBrain.EmitNoise(hero,pair,1,20.3f);
            var heard=DecideAt(20.3f);
            Expect(!heard.shoot && guard.brain.Searching(20.3f) && guard.brain.Target==null,
                "a running footstep prompts investigation without instant lock");
            bool earlyShot=false;
            for(int i=1;i<=42;i++)earlyShot|=DecideAt(20.3f+i*dt).shoot;
            Expect(guard.brain.Target==hero && !earlyShot,
                "guard physically turns to identify the runner before firing");
            MoveTo(hero,new Vector3(5,0,2));
            var lost=DecideAt(21.3f);
            Expect(!lost.shoot && guard.brain.Target==null && guard.brain.Searching(21.3f) && lost.move.z<0,
                "lost contact sends the guard to the last visible position");

            // Loud events carry through one thin wall, sight and fire cannot.
            guard.brain=new RivalBrain(guard.id);
            MoveTo(guard,new Vector3(5,0,-3));
            hero.shot=1;
            RivalBrain.EmitNoise(hero,pair,0,26);
            hero.shot=0;
            bool hidden=true;
            for(int i=0;i<95;i++)hidden&=!DecideAt(26+i*dt).shoot && guard.brain.Target==null;
            Expect(guard.brain.Searching(27.57f)&&hidden,"gunshot beyond the shop wall attracts attention without wall tracking");

            // A physical doorway provides room to withdraw laterally behind
            // its frame, then step back to the original firing aperture.
            guard.brain=new RivalBrain(guard.id);
            MoveTo(hero,new Vector3(1,0,2));
            MoveTo(guard,new Vector3(1,0,-.95f));
            guard.grounded=true;guard.hit=.9f;
            var dodge=DecideAt(32);
            Expect(guard.brain.Hiding(32) && dodge.move.x>.9f,"hit guard takes cover at the cafe door");
            guard.hit=0;
            // Physically run behind the actual door jamb. This is a narrow
            // space between the entrance and the produce stall.
            for(int i=0;i<56;i++)
            {
                guard.Walk(dodge.move,false,dt);
                dodge=DecideAt(32+(i+1)*dt);
            }
            Expect(guard.Pos.x>3f && guard.Pos.x<3.31f &&
                Physics.Linecast(hero.Eye,guard.Eye,RivalRoute.Scenery) &&
                Physics.Linecast(hero.Eye,guard.Pos+Vector3.up*.94f,RivalRoute.Scenery),
                "actual guard body behind solid cover and clear of produce stall "+guard.Pos);
            var peek=DecideAt(34.1f);
            Expect(!guard.brain.Hiding(34.1f) && peek.move.x<-.8f,"guard emerges for a second peek");
            guard.heat=94f;guard.drinks=0;
            var cool=DecideAt(35.5f);
            Expect(guard.brain.Cooling&&cool.move.sqrMagnitude>.1f,"overheated guard without a drink withdraws to shade");
            Begin();
            Expect(!team[2].brain.Cooling && team[2].brain.Target==null && !team[2].brain.Searching(0),
                "replay clears combat memory");
        }
    }
}
