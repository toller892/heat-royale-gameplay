using System.Collections.Generic;
using UnityEngine;

namespace HeatRoyale
{
    /// <summary>Small visibility graph for MarketWorld. Clearance is measured
    /// against the actual scenery, never against pickups or other fighters.
    /// The one intentional floor transition is the guarded stair flight.</summary>
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    internal sealed class RivalRoute
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetCache() { anchors=null; lengths=null; }
        public const int Scenery = 1 << 0;
        const float Upper = 3.6f;
        static readonly Bounds Stairwell =
            new Bounds(new Vector3(0f, 0f, 6.2f), new Vector3(4.14f, 12f, 7.25f));

        static Vector3[] anchors;
        static float[] lengths;
        const float LinkRange = 12f;
        readonly float upLane;
        float lane, checkProgressAt, previousZ;
        int[] starts;
        float[] approaches;
        Vector3 waypoint, destination;
        float planAt;
        int climbing;

        public RivalRoute(int id)
        {
            // The left lane leaves space for the player and the drink on the landing.
            upLane = id == 3 ? -1.06f : -.79f;
        }

        public bool OnFlight => climbing != 0;

        public static Vector3 Flat(Vector3 v)
        {
            v.y = 0f;
            return v;
        }

        static Vector3 Floor(Vector3 p)
        {
            p.y = p.y > Upper * .5f ? Upper : 0f;
            return p;
        }

        static void Build()
        {
            var points = new List<Vector3>
            {
                new Vector3(0,0,-11), new Vector3(0,0,-1.3f), new Vector3(0,0,1.7f),
                new Vector3(0,0,11.4f), new Vector3(0,0,14.5f), new Vector3(0,0,17f),
                new Vector3(0,0,26f), new Vector3(0,0,-15.3f),
                new Vector3(0,0,-18.3f), new Vector3(0,0,-22.5f),
                new Vector3(0,0,-26.45f), new Vector3(0,0,-29.1f),
                new Vector3(0,Upper,10.8f), new Vector3(0,Upper,1.5f)
            };
            for (int s = -1; s <= 1; s += 2)
            {
                // Door approaches, clear indoor aisles and the two rings of
                // outdoor paths around planters, stalls and the building.
                points.Add(new Vector3(3.6f*s, 0, 1.55f));
                points.Add(new Vector3(4.4f*s, 0, 6.2f));
                points.Add(new Vector3(3.6f*s, 0, 10.9f));
                points.Add(new Vector3(6.8f*s, 0, 6.2f));
                points.Add(new Vector3(5*s, 0, -2.65f));
                points.Add(new Vector3(9.1f*s, 0, -1.4f));
                points.Add(new Vector3(9.1f*s, 0, 6.2f));
                points.Add(new Vector3(9.1f*s, 0, 14.5f));
                points.Add(new Vector3(9.1f*s, 0, -8));
                points.Add(new Vector3(10*s, 0, -16));
                points.Add(new Vector3(12.2f*s, 0, -1.3f));
                points.Add(new Vector3(12.2f*s, 0, 8.5f));
                points.Add(new Vector3(12.2f*s, 0, 15));
                points.Add(new Vector3(15*s, 0, -7.4f));
                points.Add(new Vector3(20*s, 0, -1));
                points.Add(new Vector3(20*s, 0, 15));
                // MANGO front, back and side street.
                points.Add(new Vector3(8.4f*s, 0, -22.5f));
                points.Add(new Vector3(4.8f*s, 0, -22.5f));
                points.Add(new Vector3(8.4f*s, 0, -29.1f));
                points.Add(new Vector3(13*s, 0, -17.1f));
                points.Add(new Vector3(16*s, 0, -27.8f));
                points.Add(new Vector3(16*s, 0, -22.6f));
                points.Add(new Vector3(23.5f*s, 0, -24.8f));
                points.Add(new Vector3(24*s, 0, -17.4f));
                points.Add(new Vector3(32*s, 0, -17.4f));
                points.Add(new Vector3(32*s, 0, -26.5f));
                // Side shops have four independent walk-through entrances.
                points.Add(new Vector3(20*s, 0, .5f));
                points.Add(new Vector3(23.45f*s, 0, .5f));
                points.Add(new Vector3(27.5f*s, 0, .5f));
                points.Add(new Vector3(31.5f*s, 0, .5f));
                points.Add(new Vector3(34.5f*s, 0, .5f));
                points.Add(new Vector3(27.5f*s, 0, -4));
                points.Add(new Vector3(27.5f*s, 0, 5));
                points.Add(new Vector3(27.5f*s, 0, -8.4f));
                points.Add(new Vector3(27.5f*s, 0, 9.3f));
                points.Add(new Vector3(20*s, 0, -8.4f));
                points.Add(new Vector3(20*s, 0, 9.3f));
                points.Add(new Vector3(34.5f*s, 0, -8.4f));
                points.Add(new Vector3(34.5f*s, 0, 9.3f));
                // Routes around the rear hawker court.
                points.Add(new Vector3(31.6f*s, 0, 19.1f));
                points.Add(new Vector3(26.5f*s, 0, 16.4f));
                points.Add(new Vector3(27.9f*s, 0, 27.1f));
                points.Add(new Vector3(22.7f*s, 0, 30.1f));
                points.Add(new Vector3(20.3f*s, 0, 25.5f));
                points.Add(new Vector3(20.3f*s, 0, 20.1f));
                points.Add(new Vector3(14.5f*s, 0, 19.6f));
                points.Add(new Vector3(12.4f*s, 0, 28.7f));
                points.Add(new Vector3(8*s, 0, 22));
                points.Add(new Vector3(4*s, 0, 29.4f));
                points.Add(new Vector3(4*s, 0, 22));
                points.Add(new Vector3(4.3f*s, Upper, 10.75f));
                points.Add(new Vector3(4.3f*s, Upper, 6.2f));
                points.Add(new Vector3(4.3f*s, Upper, 1.4f));
            }
            // The boulevard wraps all four sides. Sample only unobstructed
            // outer lanes, so a pillar or a destructible crate cannot become
            // a permanent waypoint inside collision geometry.
            for(int x=-64;x<=64;x+=8)
            for(int z=-64;z<=64;z+=8)
            {
                if(Mathf.Abs(x)<=32 && z>=-24 && z<=24)continue;
                var p=new Vector3(x,0,z);
                if(!Physics.CheckCapsule(p+Vector3.up*.43f,p+Vector3.up*1.37f,
                    .38f,Scenery,QueryTriggerInteraction.Ignore))points.Add(p);
            }
            // Enter the rally bay around its stacks of tires. The approach
            // from the rear road and the two front diagonals are both clear.
            foreach(var p in new[]{new Vector3(68,0,-9),new Vector3(68,0,0),
                new Vector3(68,0,9),new Vector3(59,0,0),new Vector3(53,0,0),
                new Vector3(0,0,40),new Vector3(0,0,50),
                new Vector3(0,0,54),new Vector3(0,0,58),new Vector3(0,0,-52),
                new Vector3(-52,0,0),new Vector3(52,0,0),new Vector3(61,0,0)})
                if(!points.Contains(p))points.Add(p);
            anchors = points.ToArray();
            int n = anchors.Length;
            lengths = new float[n*n];
            for (int i = 0; i < n; ++i)
            for (int j = i+1; j < n; ++j)
            {
                var a = anchors[i];
                var b = anchors[j];
                float d = Vector3.Distance(a,b);
                lengths[i*n+j] = lengths[j*n+i] = a.y == b.y && d <= LinkRange && Clear(a,b)
                    ? d : float.PositiveInfinity;
            }
            // Shared by the whole roster. Skip unreachable rows when resolving
            // the shortest static distance between two street corners.
            for (int k = 0; k < n; ++k)
            for (int i = 0; i < n; ++i)
            {
                float prefix = lengths[i*n+k];
                if (float.IsInfinity(prefix)) continue;
                for (int j = 0; j < n; ++j)
                {
                    float candidate = prefix + lengths[k*n+j];
                    if (candidate < lengths[i*n+j]) lengths[i*n+j] = candidate;
                }
            }
        }

        internal static bool DistrictRoute(Vector3 pos)
        {
            if(Semporna18.Active)return ShoalRoute18.Connected(pos);
            if(IslandRoute16.Active)return IslandRoute16.Connected(pos);
            if(MelakaRoute13.Active)return MelakaRoute13.Connected(pos);
            if(anchors==null)Build();
            int floorStart=pos.y>Upper*.5f ? System.Array.IndexOf(anchors,new Vector3(0,Upper,10.8f)) : 0;
            if(floorStart<0)return false;
            int row=floorStart*anchors.Length;
            for(int i=0;i<anchors.Length;i++)
                if(anchors[i].y==pos.y && !float.IsInfinity(lengths[row+i]) &&
                    Vector3.Distance(anchors[i],pos)<=LinkRange && Clear(anchors[i],pos))return true;
            return false;
        }

        internal static float SideRoom(Vector3 start,Vector3 dir)
        {
            const float range=3.8f;
            if(Physics.CapsuleCast(start+Vector3.up*.43f,start+Vector3.up*1.37f,
                .335f,dir,out var wall,range,Scenery,QueryTriggerInteraction.Ignore))
                return Mathf.Max(0,wall.distance-.08f);
            return range;
        }

        public static bool Clear(Vector3 start, Vector3 end)
        {
            if(Semporna18.Active)return ShoalRoute18.Clear(start,end);
            if(IslandRoute16.Active)return IslandRoute16.Clear(start,end);
            if(MelakaRoute13.Active)return MelakaRoute13.Straight(start,end);
            Vector3 delta = Flat(end - start);
            float d = delta.magnitude;
            if (d < .01f) return true;
            Vector3 dir = delta / d;
            if (Stairwell.IntersectRay(new Ray(start,dir), out float t) && t <= d) return false;
            return !Physics.CapsuleCast(start + Vector3.up * .43f, start + Vector3.up * 1.37f,
                .335f, dir, d, Scenery, QueryTriggerInteraction.Ignore);
        }

        Vector3 Plan(Vector3 from, Vector3 goal)
        {
            if (Clear(from, goal)) return goal;
            // Only inspect nearby, reachable connections. The middle of a
            // long path is a table lookup rather than repeated physics casts.
            int n = anchors.Length, count = 0;
            for (int i = 0; i < n; ++i)
            {
                Vector3 a = anchors[i];
                if (a.y != from.y) continue;
                float d = Vector3.Distance(from, a);
                if (d > LinkRange || d < .28f || !Clear(from,a)) continue;
                approaches[count] = d;
                starts[count++] = i;
            }
            float best = float.PositiveInfinity;
            Vector3 step = goal;
            for (int j = 0; j < n; ++j)
            {
                if (anchors[j].y != from.y) continue;
                float tail = Vector3.Distance(anchors[j], goal);
                if (tail > LinkRange) continue;
                // When a target is hugging a wall, approach the nearest
                // reachable corner until the final segment clears.
                if (!Clear(anchors[j], goal)) tail = 30f + 4f*tail;
                for (int k = 0; k < count; ++k)
                {
                    int i = starts[k];
                    float cost = approaches[k] + lengths[i*n+j] + tail;
                    if (cost >= best) continue;
                    best = cost;
                    step = anchors[i];
                }
            }
            return step;
        }

        // Seek shelter on the current level unless it has already been cut off.
        public static Vector3? ShelterNear(Vector3 pos,Vector3 threat)
        {
            if(Semporna18.Active)return ShoalRoute18.Roof(pos);
            if(IslandRoute16.Active)return IslandRoute16.Roof(pos);
            if(MelakaRoute13.Active)return MelakaRoute13.Roof(pos);
            if(anchors==null)Build();
            Vector3? best=null;
            float score=float.PositiveInfinity;
            foreach(var lane in anchors)
            {
                if(!Climate.Inside(lane)||Flat(lane-Climate.Center).magnitude>Climate.Radius-1.4f)continue;
                float cost=Vector3.Distance(lane,pos)+Mathf.Max(0,7f-Vector3.Distance(lane,threat));
                if(Mathf.Abs(pos.y-lane.y)>2f)cost+=10f;
                if(cost>=score)continue;
                score=cost;
                best=lane;
            }
            return best;
        }

        // Project onto a lane inside this circle. Leave the gallery by its
        // stair if the moving circle no longer has a safe upper-floor route.
        public static Vector3 LaneNear(Vector3 goal, float margin)
        {
            if(Semporna18.Active)return ShoalRoute18.Lane(goal,margin);
            if(IslandRoute16.Active)return IslandRoute16.Lane(goal,margin);
            if(MelakaRoute13.Active)return MelakaRoute13.Lane(goal,margin);
            if (anchors == null) Build();
            float radius = Mathf.Max(5f, Climate.Radius - margin);
            float best = float.PositiveInfinity;
            Vector3 result = new Vector3(0f,0f,1.7f);
            foreach (var a in anchors)
            {
                if (a.y != goal.y || Flat(a-Climate.Center).sqrMagnitude > radius*radius) continue;
                float score = (a-goal).sqrMagnitude;
                if (score >= best) continue;
                result = a;
                best = score;
            }
            if(float.IsInfinity(best) && goal.y>0f)return LaneNear(Flat(goal),margin);
            return result;
        }

        public Vector3 Walk(Vector3 pos, Vector3 target, float now)
        {
            if(Semporna18.Active||IslandRoute16.Active||MelakaRoute13.Active){
                if(now>=planAt||(target-destination).sqrMagnitude>5||Flat(waypoint-pos).sqrMagnitude<.20f){
                    destination=target;waypoint=Semporna18.Active?ShoalRoute18.Next(pos,target):IslandRoute16.Active?IslandRoute16.Next(pos,target):MelakaRoute13.Next(pos,target);planAt=now+.35f;
                }
                return Vector3.ClampMagnitude(Flat(waypoint-pos)*3,1);
            }
            if (anchors == null) Build();
            if (approaches == null)
            {
                approaches = new float[anchors.Length];
                starts = new int[anchors.Length];
            }
            Vector3 goal = Floor(target);
            Vector3 here = Floor(pos);
            if (climbing != 0)
            {
                // Continue even if a target disappears or changes floor halfway.
                bool clear = climbing > 0 ? pos.z >= 9.91f && pos.y >= 3.3f
                                          : pos.z <= 2.45f && pos.y < .3f;
                if (!clear)
                {
                    // Opposite directions normally have separate lanes. If
                    // someone stops on a tread, step around them to pass.
                    if (now >= checkProgressAt)
                    {
                        if (Mathf.Abs(pos.z - previousZ) < .28f) lane = -lane;
                        checkProgressAt = now + .54f;
                        previousZ = pos.z;
                    }
                    return new Vector3(Mathf.Clamp((lane-pos.x)*2.5f,-1f,1f),0,climbing).normalized;
                }
                climbing = 0;
                planAt = 0f;
            }
            if (here.y != goal.y)
            {
                bool ascend = here.y == 0;
                lane = ascend ? upLane : .79f;
                goal = new Vector3(lane, here.y, ascend ? 2.2f : 10.21f);
                if (Vector3.Distance(here, goal) < .30f)
                {
                    climbing = ascend ? 1 : -1;
                    checkProgressAt = now + .54f;
                    previousZ = pos.z;
                    return Vector3.forward * climbing;
                }
            }
            if ((goal-here).sqrMagnitude < .025f) return Vector3.zero;
            if (now >= planAt || (goal - destination).sqrMagnitude > .45f ||
                (here - waypoint).sqrMagnitude < .10f)
            {
                destination = goal;
                waypoint = Plan(here, goal);
                planAt = now + .63f;
            }
            var delta = Flat(waypoint - here);
            return delta.sqrMagnitude > .02f ? delta.normalized : Vector3.zero;
        }
    }
}
