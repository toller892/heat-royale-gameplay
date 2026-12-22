using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class RivalBrain
    {
        // Fixed temperaments give each fighter recognisable spacing, patience
        // and retreat thresholds without changing their weapon statistics.
        enum Style { Ambush, Press, Flank }
        Style Tactics => (Style)(id%3);
        float Caution => Tactics==Style.Press ? 0 : Tactics==Style.Flank ? .5f : 1;
        float heardAt=-20f, loudness, seekUntil, nextCover, hideUntil, returnUntil;
        Vector3 heard, search, hide, peek;
        bool cooling;
        internal Actor Target => foe;
        internal bool Cooling => cooling;
        internal bool Searching(float now) => foe==null && now<seekUntil;
        internal bool Hiding(float now) => now<hideUntil;

        // Called once for each posed fighter. The firing event lasts just one
        // simulation tick, while the gait emits one event per planted foot.
        internal static void EmitNoise(Actor actor,List<Actor> roster,int foot,float now)
        {
            if(!actor.alive || (actor.id==0 && now<10f))return;
            float radius=actor.shot>=.999f ? 29f :
                actor.landed&&actor.impact>.42f ? 10f :
                actor.dash>.93f ? 13f :
                foot!=0&&actor.grounded&&actor.pace>.5f ? 8.7f*actor.pace : 0;
            if(radius==0)return;
            Vector3 at=actor.Pos;
            foreach(var listener in roster)
            {
                var brain=listener.brain;
                if(brain==null||listener==actor||!listener.alive)continue;
                float d=(at-listener.Pos).sqrMagnitude;
                if(d>radius*radius)continue;
                float volume=radius/(1.5f+Mathf.Sqrt(d));
                if(volume<=1 || volume<brain.loudness*Mathf.Clamp01(1-(now-brain.heardAt)*2f))continue;
                if(Blocked(listener.Eye,actor.Eye))volume*=.53f;
                if(volume<=1)continue;
                // Remember a coarse patch of street, never an actor reference.
                brain.heard=new Vector3(Mathf.Round(at.x),at.y,Mathf.Round(at.z));
                brain.heardAt=now;
                brain.loudness=volume;
            }
        }

        bool InView(Vector3 offset,bool tracking)
        {
            // 120 degree horizontal field, widening to 150 for a target
            // already under observation. Directly behind never counts.
            Vector3 ahead=RivalRoute.Flat(facing);
            Vector3 flat=RivalRoute.Flat(offset);
            float cosine=tracking?.259f:.50f;
            float dot=Vector3.Dot(ahead,flat);
            return dot>0 && dot*dot>=cosine*cosine*flat.sqrMagnitude*ahead.sqrMagnitude &&
                   Vector3.Dot(facing,offset)>.22f*offset.magnitude;
        }

        void Remember(Actor enemy,float now)
        {
            if(enemy!=null)
            {
                search=lastSeen=enemy.Pos;
                seenAt=now;
                seekUntil=now+2.9f+Caution;
            }
            else if(foe!=null&&!foe.alive) seekUntil=0;
            if(enemy==null && heardAt>seenAt && now-heardAt<1.1f &&
               (now-seenAt>1.15f || loudness>2f))
            {
                search=heard;
                seekUntil=heardAt+1.95f;
            }
        }

        Vector3 Investigate(Vector3 pos,Vector3 move,float now)
        {
            if(!Searching(now))return move;
            Vector3 direction=search-pos;
            if(direction.sqrMagnitude<3.24f)
            {
                // Sweep after reaching the last sighting, even if the runner
                // has long since taken the other exit.
                if(direction.sqrMagnitude<.25f)direction=Vector3.forward;
                direction=Quaternion.Euler(0,72*Mathf.Sin(now*3.7f+id),0)*direction;
            }
            return direction;
        }

        // Try a short lateral step into real occlusion. A retreat must be
        // reachable by our capsule, have a floor, and conceal head AND torso.
        bool FindCover(Actor me,Vector3 threat,float now)
        {
            if(now<nextCover||!me.grounded||route.OnFlight)return false;
            nextCover=now+.82f+.05f*(id%4);
            Vector3 pos=me.Pos;
            Vector3 side=Vector3.Cross(Vector3.up,threat-me.Eye).normalized*strafe;
            if(side.sqrMagnitude<.9f)return false;
            // Probe both shoulders first. The sliver between a shop entrance
            // and a produce stand can be narrower than the sampling interval.
            // Always test the actual reachable endpoint on a blocked side.
            float left=RivalRoute.SideRoom(pos,side),right=RivalRoute.SideRoom(pos,-side);
            for(int k=0;k<6;k++)
            {
                float room=k%2==0 ? left : right;
                float step=1.55f+(k/2)*1.12f;
                if(room<.65f || (k>=2 && room<=step-1.12f))continue;
                Vector3 point=pos+side*((k%2==0?1:-1)*Mathf.Min(step,room));
                if(!Inside(point,1.4f) || !Blocked(threat,point+Vector3.up*1.58f) ||
                   !Blocked(threat,point+Vector3.up*.94f) || !RivalRoute.Clear(pos,point) ||
                   !Physics.Raycast(point+Vector3.up*.32f,Vector3.down,.58f,RivalRoute.Scenery))continue;
                hide=point;
                peek=pos;
                hideUntil=now+.87f+Caution*.61f+Vector3.Distance(pos,hide)/5.7f;
                returnUntil=hideUntil+.95f;
                nextCover=returnUntil+1.35f-Caution*.67f;
                return true;
            }
            return false;
        }

        Vector3? TacticalMove(Actor me,float now,List<Loot> loot)
        {
            cooling=me.heat>=(cooling ? 69f : 86f-Caution*10f) && me.drinks==0;
            if(now<returnUntil && (!Inside(hide,1)||!Inside(peek,1)))returnUntil=hideUntil=0;
            if(now<hideUntil)return hide;
            if(now<returnUntil && !cooling)return peek;
            if(foe!=null && (cooling||me.Reloading||me.hit>.12f||
                (Tactics!=Style.Press && me.shot>.01f)) &&
                FindCover(me,foe.Eye,now))return hide;
            if(!cooling)return null;
            // Retreat with a purpose. Avoid running straight up to a visible
            // threat for a lime and use an indoor aisle if none are available.
            Vector3? best=null;
            float cost=float.PositiveInfinity;
            foreach(var item in loot)
            {
                if(!item.available||item.gun||!Inside(item.pos,1.2f))continue;
                float score=Vector3.Distance(item.pos,me.Pos);
                if(Mathf.Abs(item.pos.y-me.Pos.y)>2)score+=11f;
                if(foe!=null && (item.pos-foe.Pos).sqrMagnitude<25f)continue;
                if(score>=cost)continue;
                cost=score;
                best=item.pos;
            }
            return best??RivalRoute.ShelterNear(me.Pos,foe!=null?lastSeen:me.Pos);
        }
    }
}
