using System.Globalization;
using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        struct HeatNumber
        {
            public Vector3 point;
            public GUIContent caption;
            public Color color;
            public float age, life;
            public bool knockout;
        }

        // Long enough for a full burst and a simultaneous area hit. Keep the
        // impact position, never reveal an opponent's subsequent movement.
        readonly HeatNumber[] hitNumbers = new HeatNumber[24];
        readonly Rect[] tagBounds = new Rect[48];
        int tagCursor, tagCount;

        void HitTag(Actor target, float delta, int gun, bool knockout, bool precise=false)
        {
            if (target == null || target == hero || delta <= 0f) return;
            string amount = delta < .05f ? "<0.1" : "+" + delta.ToString("0.#", CultureInfo.InvariantCulture);
            Color color = gun == 1 ? Art.Tint("FF7648") : gun == 2 ? Art.Tint("52F9EE") :
                          gun == 3 ? Art.Tint("FFDC45") : gun == 4 ? Art.Tint("B7FA54") : snow;
            hitNumbers[tagCursor] = new HeatNumber
            {
                point = target.Pos + Vector3.up * 1.23f,
                caption = new GUIContent((precise ? "CRIT  " : "") + amount + "°C" + (knockout ? "  KO" : "")),
                color = knockout ? coral : precise ? aqua : color,
                knockout = knockout,
                life = knockout ? 1.02f : .74f
            };
            tagCursor = (tagCursor + 1) % hitNumbers.Length;
            tagCount = Mathf.Min(tagCount + 1, hitNumbers.Length);
        }

        void ClearTags()
        {
            ResetImpacts();
            System.Array.Clear(hitNumbers, 0, hitNumbers.Length);
            tagCursor = tagCount = 0;
        }

        void TickTags(float dt)
        {
            TickImpacts(dt);
            if (tagCount == 0) return;
            int live = 0;
            for (int i = 0; i < tagCount; i++)
            {
                int slot = (tagCursor + hitNumbers.Length - 1 - i) % hitNumbers.Length;
                ref HeatNumber tag = ref hitNumbers[slot];
                tag.age += dt;
                if (tag.age < tag.life) live = i+1;
            }
            tagCount = live;
        }

        void DrawTags()
        {
            if (tagCount == 0 || Event.current.type != EventType.Repaint) return;
            int occupied = 0;
            if (fps) tagBounds[occupied++] = new Rect(W*.5f+42, H*.5f-8, W*.5f, H*.5f+8);
            tagBounds[occupied++] = new Rect(W*.5f-37, H*.5f-37, 74, 74);
            tagBounds[occupied++] = new Rect(0, 0, 295, 185);
            tagBounds[occupied++] = new Rect(W-250, 0, 250, 250);
            tagBounds[occupied++] = new Rect(W*.5f-102, 0, 204, 118);
            tagBounds[occupied++] = new Rect(fps?W*.5f-215:W-445, H-214, 430, 214);
            foreach (var a in team)
            {
                if (a == hero || !a.alive || (hero.Pos-a.Pos).sqrMagnitude > 580) continue;
                var name = world.WorldToScreenPoint(a.Pos + Vector3.up * 2.19f);
                if (name.z > 1.1f)
                    tagBounds[occupied++] = new Rect(name.x/scale-51, H-name.y/scale-24, 102, 33);
            }

            // The latest hit gets the closest lane, with earlier hits rising
            // above it. Measure the score font to allow fractional heat and KO.
            for (int i = 0; i < tagCount; i++)
            {
                var tag = hitNumbers[(tagCursor + hitNumbers.Length - 1 - i) % hitNumbers.Length];
                if (tag.age >= tag.life) continue;
                var p = world.WorldToScreenPoint(tag.point);
                float x = p.x / scale, y = H - p.y / scale;
                if (p.z < .1f || x < 0 || x > W || y < 0 || y > H) continue;

                float t = tag.age / tag.life;
                float fadeOut = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.60f, 1f, t));
                float punch = 1f - Mathf.SmoothStep(0f, 1f, tag.age / .14f);
                int px = Mathf.RoundToInt((tag.knockout ? 29 : 25) + 5*punch);
                label.font = score;
                label.fontSize = px;
                var size = label.CalcSize(tag.caption);
                float width = size.x+10, height = Mathf.Max(size.y,px)+5;
                float gap = Mathf.Clamp(260f / p.z, 54f, 106f) + 12f*t;
                float centerY = (fps && Mathf.Abs(x-W*.5f)<150 ? Mathf.Min(y-12f,H*.5f-31f):y-12f) - 85f*tag.age;
                if (!FindTagSpace(x, centerY, gap, width, height, occupied, out Rect area)) continue;
                tagBounds[occupied++] = area;

                Color edge = Op(ink, fadeOut);
                for (int j = 0; j < 8; j++)
                {
                    float a = j * Mathf.PI * .25f;
                    Text(area.x + 2f*Mathf.Cos(a), area.y + .6f + 2.3f*Mathf.Sin(a),
                        width, height, tag.caption.text, px, edge, true);
                }
                Text(area.x, area.y, width, height, tag.caption.text, px, Op(tag.color, fadeOut), true);
            }
        }

        bool FindTagSpace(float x, float y, float gap, float w, float h, int occupied, out Rect area)
        {
            area = new Rect(x + gap, y - h*.5f, w, h);
            for (int side = 0; side < 2; side++)
            {
                area.x = side == 0 ? x + gap : x - gap - w;
                if (area.x < 8 || area.xMax > W-8) continue;
                for (int row = 0; row < 5; row++)
                {
                    area.y = y - h*.5f + (row == 4 ? 1 : -row) * (h+2);
                    if (area.y < 10 || area.yMax > H-110) continue;
                    bool clear = true;
                    for (int j = 0; j < occupied; j++)
                    {
                        if (!area.Overlaps(tagBounds[j])) continue;
                        clear = false;
                        break;
                    }
                    if (clear) return true;
                }
            }
            return false;
        }
    }
}
