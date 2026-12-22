using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    public struct RivalInput
    {
        public Vector3 move;
        public Vector3 aim;
        public bool shoot, dash, drink;
        public int weapon; // 0 keeps the current weapon
    }

    /// <summary>Each rival owns its timing, memory, route and aim. The match
    /// controller handles movement, collisions, weapons and inventory.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    public sealed partial class RivalBrain
    {
        // Slots 1..3 retain the original KOPI duel and stair run. Twelve
        // runners start at the parks, station, depots and perimeter road.
        public Vector3? SupplyObjective;
        public static Vector3[] Spawns=>Semporna18.Active?Semporna18.Starts:IslandRoute16.Active?IslandRoute16.Starts:MelakaRoute13.Active?MelakaRoute13.spawn:towerStarts;
        static readonly Vector3[] towerStarts =
        {
            new Vector3(-9.2f, 0, -8.5f), new Vector3(9.2f, 0, -8.5f),
            new Vector3(-4.5f, 0, 15.8f),
            new Vector3(-52,0,-26),new Vector3(-56,0,24),
            new Vector3(52,0,-26),new Vector3(56,0,24),
            new Vector3(-20,0,-60),new Vector3(20,0,-60),
            new Vector3(-62,0,-62),new Vector3(62,0,-62),
            new Vector3(-62,0,62),new Vector3(62,0,62),
            new Vector3(-19,0,64),new Vector3(19,0,64)
        };

        Vector3 Starter => Semporna18.Active?Semporna18.Guns[id-1]:IslandRoute16.Active?IslandRoute16.Guns[id-1]:MelakaRoute13.Active?MelakaRoute13.guns[id-1]:id<=3 ? Guns[id-1] : Showdown.DistrictGuns[id-4];

        public static readonly Vector3[] Guns =
        {
            new Vector3(-5, 0, -3), new Vector3(5, 0, -3),
            new Vector3(-3.8f, 0, 10.6f),
            new Vector3(-27.5f, 0, -3.2f), new Vector3(-27.5f, 0, 4.2f),
            new Vector3(27.5f, 0, -3.2f), new Vector3(27.5f, 0, 4.2f),
            new Vector3(-4, 0, -22.5f), new Vector3(4, 0, -22.5f),
            new Vector3(-21.4f, 0, -23.7f), new Vector3(21.4f, 0, -23.7f),
            new Vector3(-22.8f, 0, 29.2f), new Vector3(22.8f, 0, 29.2f),
            new Vector3(-4, 0, 22.3f), new Vector3(4, 0, 22.3f),
            // Unclaimed weapons for players changing loadout.
            new Vector3(-17.2f, 0, -6.4f), new Vector3(17.2f, 0, -6.4f),
            new Vector3(4.9f, 3.6f, 10.6f), new Vector3(5.1f, 0, 9.55f),
            new Vector3(0, 0, 17.5f)
        };

        public static readonly Vector3[] Drinks =
        {
            new Vector3(12, 0, 7), new Vector3(-12, 0, 7),
            new Vector3(6, 0, 15.7f), new Vector3(-4.5f, 3.6f, 3.2f),
            new Vector3(-30.65f, 0, -2.7f), new Vector3(-24.45f, 0, 3.35f),
            new Vector3(30.65f, 0, -2.7f), new Vector3(24.45f, 0, 3.35f),
            new Vector3(-3.3f, 0, -25.2f), new Vector3(3.3f, 0, -25.2f),
            new Vector3(-16.1f, 0, -17.4f), new Vector3(16.1f, 0, -17.4f),
            new Vector3(-26.8f, 0, 20.4f), new Vector3(26.8f, 0, 20.4f),
            new Vector3(-11.6f, 0, 23), new Vector3(11.6f, 0, 23),
            new Vector3(-9, 0, -10.5f), new Vector3(9, 0, -10.5f)
        };

        static readonly Vector3[] Circuit =
        {
            new Vector3(-9.2f,0,6.1f), new Vector3(-4.3f,0,5.2f),
            new Vector3(0,0,-1.8f), new Vector3(5.4f,0,-8.1f),
            new Vector3(9.2f,0,6.1f), new Vector3(4.8f,0,9.8f),
            new Vector3(4.6f,3.6f,1.05f), new Vector3(-4.6f,3.6f,10.9f),
            new Vector3(-3.5f,0,10.7f), new Vector3(0,0,15.1f)
        };

        readonly int id;
        readonly RivalRoute route;
        readonly Actor[] candidates = new Actor[5];
        readonly float[] scores = new float[5];
        Actor foe;
        Vector3 facing, lastSeen, goal, sidestep, patrolGoal;
        bool navigating, sightHigh, rotating, wasArmed;
        float seenAt = -20f, nextBurst, firingUntil, drinkAt, dashAt, strafeAt;
        float tacticAt, patrolUntil, avoidUntil;
        int patrol, strafe, selected;

        public RivalBrain(int id)
        {
            this.id = id;
            route = new RivalRoute(id);
            facing = (Starter - Spawns[id-1]).normalized;
            patrol = id == 1 ? 0 : id == 2 ? 4 : 8;
            strafe = (id & 1) == 0 ? -1 : 1;
            dashAt = 10f + id*.43f;
        }

        internal RivalInput Think(Actor me, List<Actor> all, List<Loot> loot, float elapsed, float dt, AmmoDrops drops)
        {
            var input = new RivalInput { aim = facing };
            if (!me.alive) return input;
            if (me.drinks > 0 && me.heat >= 63f && elapsed >= drinkAt)
            {
                input.drink = true;
                drinkAt = elapsed + 1.2f;
            }
            if (route.OnFlight)
            {
                input.move = route.Walk(me.Pos, goal, elapsed);
                input.aim = Turn(input.move + Vector3.up * (.41f*input.move.z), dt);
                tacticAt = elapsed;
                return input;
            }

            // Stagger expensive sight and supply checks. Movement, aim and
            // trigger timing continue at the simulation rate between decisions.
            bool reconsider = elapsed >= tacticAt || wasArmed != me.armed || (foe != null && !foe.alive);
            if (reconsider)
            {
                tacticAt = elapsed + (tacticAt == 0 ? .03f + (id*7%15)*.011f : .125f + (id%5)*.013f);
                wasArmed = me.armed;
                Decide(me,all,loot,elapsed,drops);
            }

            input.move = navigating ? route.Walk(me.Pos,goal,elapsed) : sidestep;
            if (reconsider && !route.OnFlight && input.move.sqrMagnitude > .1f)
            {
                var pass = AvoidBodies(me, all, input.move);
                if (pass != Vector3.zero)
                {
                    sidestep = pass;
                    avoidUntil = elapsed + .13f;
                }
                if (elapsed >= dashAt && me.heat < 83f && !input.drink &&
                    (rotating || (elapsed >= returnUntil && foe != null && Vector3.Distance(me.Pos,foe.Pos) < 5.6f)) &&
                    RivalRoute.Clear(me.Pos,me.Pos + input.move * 4.4f))
                {
                    input.dash = true;
                    dashAt = elapsed + 5.8f;
                }
            }
            if (elapsed < avoidUntil && !route.OnFlight) input.move = sidestep;
            if (foe == null || route.OnFlight)
            {
                input.aim = Turn(route.OnFlight?input.move:Investigate(me.Pos,input.move,elapsed),dt);
                return input;
            }

            var focus = foe.Eye - Vector3.up * (sightHigh ? 0f : .36f);
            Vector3 delta = focus - me.Eye;
            // Never steer the muzzle after a hidden runner in between
            // decisions. Search the last observed position until reacquired.
            if(!InView(delta,true) || Blocked(me.Eye,focus))
            {
                input.aim=Turn(lastSeen-me.Pos,dt);
                tacticAt=elapsed;
                return input;
            }
            Vector3 side = Vector3.Cross(Vector3.up,delta).normalized;
            float d = delta.magnitude;
            // Continuous tracking error, never an after-the-fact hit roll.
            float drift = Mathf.Sin(elapsed*3.7f + id*4.8f) + .31f*Mathf.Sin(elapsed*6.1f + id);
            float error = (foe.id==0?Challenge.Scatter:1f)*(.47f + d*.043f) * Mathf.Lerp(1.17f,.80f,Mathf.InverseLerp(100,261,elapsed));
            var direction = delta + side*(error*drift) + Vector3.up*(.14f*Mathf.Sin(elapsed*4.7f));
            input.aim = Turn(direction,dt);
            input.weapon = selected == me.weapon ? 0 : selected;
            if (d > Range(me,selected) || (selected == 4 && (d < 5.6f || me.bombCD > dt))) return input;
            bool aligned = Vector3.Dot(input.aim,direction.normalized) > .996f;
            if (aligned && elapsed >= nextBurst && me.trigger <= dt)
            {
                int style=Arsenal.Style(me.WeaponId(selected));
                float tempo=(foe.id==0?Challenge.Delay:1f)*Mathf.Lerp(1.32f,.89f,Mathf.InverseLerp(96,270,elapsed));
                firingUntil=elapsed+(style==1 ? (id%3==2 || elapsed>166f ? .48f : .31f) : .09f);
                float pause=style==1 ? 1.72f : style==2 ? 2.55f : style==3 ? 2.25f : 4.5f;
                nextBurst=elapsed+pause*tempo+.24f*Mathf.Sin(elapsed+id)+(foe.id==0?.62f:0);
            }
            // Hold fire if the protected player steps into a crossfire.
            input.shoot = aligned && elapsed < firingUntil && me.trigger <= dt &&
                (elapsed >= 10f || !PlayerInLine(me,input.aim,all));
            return input;
        }

        void Decide(Actor me,List<Actor> all,List<Loot> loot,float now,AmmoDrops drops)
        {
            var enemy = me.HasOption ? VisibleEnemy(me,all,now) : null;
            if (enemy != null)
            {
                if (enemy != foe)
                {
                    nextBurst = now + (enemy.id == 0 ? .82f*Challenge.Delay : .37f) + (id%4)*.065f;
                    firingUntil = 0;
                }
                selected = ChooseWeapon(me,Vector3.Distance(me.Eye,enemy.Eye));
            }
            Remember(enemy,now);
            foe = enemy;

            // Prioritise getting indoors from the shrinking perimeter. Avoid
            // oscillation on the edge by leaving a buffer before fighting again.
            var radial = RivalRoute.Flat(me.Pos-Climate.Center);
            float margin = Climate.Radius - radial.magnitude;
            rotating = margin < (rotating ? Mathf.Min(6.2f,Climate.Radius*.34f) : 2.5f);
            Vector3? next = null;
            if (rotating)
            {
                float safe = Mathf.Min(8f,Climate.Radius*.48f);
                Vector3 p = Climate.Center + radial.normalized*(Climate.Radius-safe);
                p.y = (Semporna18.Active||IslandRoute16.Active)?me.Pos.y:me.Pos.y > 1.8f ? 3.6f : 0f;
                next = RivalRoute.LaneNear(p,safe-.6f);
            }
            else if (!me.armed)
            {
                // Leave the first pavement drink on the player's route.
                next = !Semporna18.Active && !IslandRoute16.Active && !MelakaRoute13.Active && id == 1 && now < 2f && me.Pos.z < -4f
                    ? new Vector3(-8.1f,0,-3.6f)
                    : Supplies(me,loot,true,now);
            }
            else if (!Semporna18.Active && !IslandRoute16.Active && !MelakaRoute13.Active && id == 3 && now < 12.5f)
            {
                next = me.drinks == 0 && now < 9.5f ? Drinks[3] : new Vector3(-5f,3.6f,.94f);
            }
            else next=TacticalMove(me,now,loot);

            // Only nearby teams aware of an uncontested beacon break patrol.
            // The furthest runners stay spread out instead of rushing one crate.
            if(!next.HasValue && enemy==null && me.heat<79 &&
               SupplyObjective.HasValue && Inside(SupplyObjective.Value,3f) &&
               (me.Pos-SupplyObjective.Value).sqrMagnitude < (now<110?30*30:38*38))
                next=SupplyObjective.Value;

            if(!next.HasValue && me.NeedAmmo&&(!me.HasOption||enemy==null))
            {
                float best=float.MaxValue;
                foreach(var d in drops.points)
                {
                    if(!d.available||!Inside(d.pos,.3f)||(now<13&&d==drops.points[0]))continue;
                    float score=(me.Pos-d.pos).sqrMagnitude+Mathf.Abs(me.Pos.y-d.pos.y)*14;
                    if(score<best){next=d.pos;best=score;}
                }
                if(!next.HasValue)next=Supplies(me,loot,true,now);
            }
            else if (!next.HasValue && me.armed && me.drinks == 0 && now > 5.2f &&
                (me.heat > 56f || (!Searching(now) && foe == null) || now < 9f))
            {
                next = Supplies(me,loot,false,now);
            }

            if (!next.HasValue && foe != null)
            {
                float d = Vector3.Distance(me.Pos,lastSeen);
                if (d > Range(me,selected) - .7f && Inside(lastSeen,2f)) next = lastSeen;
                else sidestep = Strafe(me,foe,now);
            }
            if (!next.HasValue && foe == null)
            {
                if (Searching(now) && Inside(search,2f))
                    next = Vector3.Distance(me.Pos,search)<1.7f ? me.Pos : search;
                else if (me.armed && now >= 16f)
                    next = Supplies(me,loot,true,now);
                if (!next.HasValue) next = Patrol(me.Pos,now);
            }
            navigating = next.HasValue;
            if (navigating) goal = next.Value;
        }

        static bool Inside(Vector3 p,float margin)
        {
            return RivalRoute.Flat(p-Climate.Center).magnitude <= Climate.Radius-margin;
        }

        Vector3 Patrol(Vector3 pos,float now)
        {
            if (!Semporna18.Active && !IslandRoute16.Active && !MelakaRoute13.Active && id <= 3 && Climate.Radius > 17f)
            {
                if (Vector3.Distance(pos,Circuit[patrol]) < .85f)
                    patrol = (patrol + (id == 2 ? Circuit.Length-1 : 1)) % Circuit.Length;
                if(Inside(Circuit[patrol],2.6f))return Circuit[patrol];
            }
            if (now < patrolUntil && Vector3.Distance(pos,patrolGoal) > .9f && Inside(patrolGoal,2f))
                return patrolGoal;

            // Fan out around the market rather than sending the whole roster
            // to the same shop door. Choose a different lane on every pass.
            var bearing = Spawns[id-1]-Climate.Center;
            float angle = Mathf.Atan2(bearing.x,bearing.z) + (id%2 == 0 ? 1 : -1) * (++patrol)*.79f;
            float r = Mathf.Min(Climate.Radius-3.4f, Mathf.Max(7f,bearing.magnitude*.75f));
            Vector3 seek = Climate.Center + new Vector3(Mathf.Sin(angle)*r,0,Mathf.Cos(angle)*r);
            seek.y = id%5 == 3 && patrol%3 == 0 ? 3.6f : 0;
            patrolGoal = RivalRoute.LaneNear(seek,2.6f);
            patrolUntil = now + Mathf.Clamp(Vector3.Distance(pos,patrolGoal)*.22f+2.2f,6.8f,16f);
            return patrolGoal;
        }

        static int ChooseWeapon(Actor me,float d)
        {
            // Slots do not define weapon class. Prefer a loaded weapon in its
            // intended distance band, then a grade and range advantage.
            int choice=me.weapon;
            float best=float.NegativeInfinity;
            for(int w=1;w<=4;w++)
            {
                if(!me.HasRounds(w))continue;
                int style=Arsenal.Style(me.WeaponId(w));
                float range=Range(me,w);
                float cost=Mathf.Max(0,d-range)*1.25f;
                if(style==4 && (d<5.6f || me.bombCD>0))cost+=100;
                else if(!Arsenal.IsMelee(me.WeaponId(w))&&style!=4 && me.Rounds(w)==0)cost+=1.7f;
                float bonus=style==4?1.7f:style==2?(d<range*.83f?2.3f:-.6f):
                    style==3?(d>16?2.1f:-.7f):.7f;
                if(Arsenal.IsMelee(me.WeaponId(w)))bonus=d<range?4.4f:-1.4f;
                float score=bonus+.21f*me.Grade(w)+(w==me.weapon?.27f:0)-cost;
                if(score<=best)continue;
                best=score;choice=w;
            }
            return choice;
        }

        static float Range(Actor me,int slot)
        {
            int number=me.WeaponId(slot);
            if(number==0)return 0;
            return Mathf.Min(48,Arsenal.Level(number,me.Grade(slot)).aiReach*.96f);
        }

        Vector3 Turn(Vector3 direction, float dt)
        {
            if (direction.sqrMagnitude > .001f)
                facing = Vector3.RotateTowards(facing,direction.normalized,5.8f*dt,0f).normalized;
            return facing;
        }

        Actor VisibleEnemy(Actor me, List<Actor> all, float now)
        {
            // Reserve one duel against the player early, at most two later.
            // Unengaged AI continue fighting each other and searching for gear.
            int pressure = 0, count = 0;
            Vector3 from = me.Eye;
            foreach (var a in all)
                if (a != me && a.alive && a.brain != null && a.brain.foe != null && a.brain.foe.id == 0)
                    ++pressure;
            bool protect = now < 10f || pressure >= Challenge.MaxHunters(now);
            foreach (Actor other in all)
            {
                if (!other.alive || other == me || (other.id == 0 && protect)) continue;
                if (now < 5.2f && id <= 2 && other.id != 3-id) continue;
                Vector3 to = other.Eye-from;
                float d = to.magnitude;
                float sight = other.shot > 0f || other == foe ? 38f : 25f;
                if (other.id == 0 && now < 64f) sight = Mathf.Min(Challenge.Sight,sight);
                if(IslandRoute16.Active)sight*=IslandAir16.Visibility(from,other.Eye);
                if(MelakaRoute13.Active)sight*=1-.29f*MelakaRoute13.Rain;
                if (d > sight || !InView(to,other==foe)) continue;
                float score = d*(other == foe ? .69f : 1f)*(other.id == 0 ? Challenge.Priority : 1f);
                int index = count;
                while (index > 0 && scores[index-1] > score)
                {
                    if (index < candidates.Length)
                    {
                        scores[index] = scores[index-1];
                        candidates[index] = candidates[index-1];
                    }
                    --index;
                }
                if (index >= candidates.Length) continue;
                scores[index] = score;
                candidates[index] = other;
                if (count < candidates.Length) count++;
            }
            for (int i=0; i<count; ++i)
            {
                Actor other = candidates[i];
                Vector3 eye = other.Eye;
                sightHigh = Blocked(from,eye-Vector3.up*.36f);
                if (!sightHigh || !Blocked(from,eye)) return other;
            }
            return null;
        }

        static bool Blocked(Vector3 from, Vector3 to)
        {
            return Showdown.Obscured(from,to) || Physics.Linecast(from,to,RivalRoute.Scenery,QueryTriggerInteraction.Ignore);
        }

        bool PlayerInLine(Actor me, Vector3 aim, List<Actor> all)
        {
            Vector3 origin=me.Eye;
            foreach (Actor actor in all)
            {
                if (actor.id != 0 || !actor.alive) continue;
                var to = actor.Pos + Vector3.up*.9f - origin;
                float along = Vector3.Dot(to,aim);
                var miss = to - aim*along;
                if (Arsenal.Style(me.WeaponId(selected))==2 && to.magnitude < 13f && along > to.magnitude*.72f) return true;
                if (selected == 4 && (actor.Pos - foe.Pos).sqrMagnitude < 36f) return true;
                return along > 0 && along < 45f && Mathf.Abs(miss.y) < 1.08f &&
                       RivalRoute.Flat(miss).sqrMagnitude < .36f;
            }
            return false;
        }

        Vector3? Supplies(Actor me, List<Loot> loot, bool gun, float now)
        {
            Vector3 preferred = gun ? Starter : Drinks[id == 1 ? 1 : id == 2 ? 0 : id];
            float cost = gun && me.armed ? 9f : float.PositiveInfinity;
            Vector3? result = null;
            var p = me.Pos;
            foreach (Loot item in loot)
            {
                // High terraces are a separate player route. Never send a street bot
                // under a pickup it cannot reach from the street graph.
                if(MelakaRoute13.Active&&item.pos.y>2&&item.pos.z<0)continue;
                if (!item.available || item.gun != gun || !Inside(item.pos,2f)) continue;
                if(gun)
                {
                    if(item.id<=0)continue;
                    int own=me.FindWeapon(item.id);
                    if(own>0 ? me.Grade(own)>=item.rank : me.FreeSlot(item.id)==0)continue;
                }
                bool assigned = (preferred-item.pos).sqrMagnitude < .1f;
                if (now < 10f && !assigned && Mathf.Abs(item.pos.x)<1f) continue;
                float d = Vector3.Distance(p,item.pos);
                if (Mathf.Abs(item.pos.y-p.y)>2f) d += 11f;
                if(assigned && now<12f && (gun||id<=3)) d-=30f;
                if(gun && me.armed)d-=.6f*item.rank;
                if (d >= cost) continue;
                cost = d;
                result = item.pos;
            }
            return result;
        }

        Vector3 Strafe(Actor me, Actor enemy, float now)
        {
            var delta = RivalRoute.Flat(enemy.Pos - me.Pos);
            Vector3 forward = delta.normalized;
            if (now >= strafeAt)
            {
                strafe = -strafe;
                strafeAt = now + .71f + .5f*Mathf.Abs(Mathf.Sin(now+id));
            }
            Vector3 side = Vector3.Cross(Vector3.up,forward) * strafe;
            int style=Arsenal.Style(me.WeaponId(selected));
            float ideal=style==2?6f:style==3?18f:style==4?12f:9f;
            ideal=Mathf.Min(Range(me,selected)*.74f,ideal*(.73f+.46f*Caution));
            float advance = Mathf.Clamp((delta.magnitude - ideal)*.18f,-.95f,.95f);
            if(Tactics==Style.Ambush && Mathf.Abs(advance)<.56f && me.hit<.03f &&
                now>=firingUntil && now<nextBurst-.15f)return Vector3.zero;
            side*=Tactics==Style.Flank ? 1.35f : .76f;
            var move = (side + forward*advance).normalized;
            if (CanStrafe(me.Pos, move, now)) return move;
            strafe = -strafe;
            move = (-side + forward*advance).normalized;
            if (CanStrafe(me.Pos, move, now)) return move;
            return Vector3.zero;
        }

        bool CanStrafe(Vector3 from, Vector3 move, float now)
        {
            var next = from + move * 1.55f;
            if (id == 1 && now < 10f && Vector3.Distance(next,new Vector3(-6f,0,-6f)) < 1.7f)
                return false;
            return Inside(next,.7f) && RivalRoute.Clear(from,next);
        }

        static Vector3 AvoidBodies(Actor me, List<Actor> all, Vector3 move)
        {
            var pos = me.Pos;
            foreach (Actor other in all)
            {
                if (!other.alive || other == me) continue;
                Vector3 gap = other.Pos - pos;
                if (Mathf.Abs(gap.y) > 1.6f) continue;
                Vector3 delta = RivalRoute.Flat(gap);
                if (delta.sqrMagnitude > 1.4f || Vector3.Dot(move,delta) < .2f) continue;
                var side = Vector3.Cross(Vector3.up,move);
                if (RivalRoute.Clear(pos,pos+side)) return side;
                if (RivalRoute.Clear(pos,pos-side)) return -side;
            }
            return Vector3.zero;
        }
    }
}
