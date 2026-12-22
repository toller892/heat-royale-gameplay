using UnityEngine;

namespace HeatRoyale
{
    public sealed partial class Showdown
    {
        // Keep the hotkey, skill name and weapon accent identical in both views.
        readonly Color[] skillAccents12 = new Color[Arsenal.Total + 1];
        Color SkillAccent12(int id)
        {
            if (skillAccents12[id].a == 0)
                skillAccents12[id] = Color.Lerp(Art.Tint(Arsenal.Get(id).color), snow, .27f);
            return skillAccents12[id];
        }

        readonly GUIContent skillCaption = new GUIContent();
        void SkillLabel12(float x, float y, float width, float height, string copy, int size, Color tint)
        {
            // Text() normally permits overflow. Fit the two scripts before drawing so
            // the timer cannot be obscured by a long name in either language.
            skillCaption.text = copy;
            label.font = Zh ? han : body;
            label.fontSize = size;
            float natural = label.CalcSize(skillCaption).x;
            if (natural > width) size = Mathf.Max(10, Mathf.FloorToInt(size * width / natural));
            Text(x, y, width, height, copy, size, tint, false, TextAnchor.MiddleLeft);
        }

        void SkillKey12(float x, float y, float size, Color accent, bool ready)
        {
            Tile(x, y+2, size, size, Op(ink, .85f), 6);
            Tile(x, y, size, size, ready ? accent : Op(accent,.3f), 6);
            if (!ready) Tile(x+1, y+1, size-2, size-2, ink, 5);
            Text(x, y-1, size, size, "C", 20, ready ? ink : pale, true);
        }

        void SkillArmory12(float x, float y, int id)
        {
            Color accent = SkillAccent12(id);
            Tile(x, y, 542, 38, Color.Lerp(ink, accent, .16f), 7);
            SkillKey12(x+7, y+5, 26, accent, true);
            SkillLabel12(x+44, y, 142, 38, SkillName12(id), 18, accent);
            Tile(x+194, y+8, 1, 22, Op(accent,.45f));
            SkillLabel12(x+208, y, 325, 38, SkillDescription12(id), 16, snow);
        }

        void SkillHUD12()
        {
            if (examining != 0 || !hero.alive) return;
            int id = SkillId12();
            bool protectedNow = guard12 > 0f;
            if (id == 0 && !protectedNow) return;

            // Both cameras share one stack. In the scope and slow-motion view,
            // keep the skill above the minimal corner readouts.
            bool minimal = InScope || (practice && studyShots);
            float x = InScope ? 32 : 22;
            float bottom = minimal ? H-(InScope ? 95 : 32) :
                FieldSupplyTop232-(practice ? 8 : 37);

            // Keep an active buff visible if the player changes weapons mid-guard.
            if (protectedNow)
            {
                Color armor = SkillAccent12(89);
                Tile(x, bottom-28, 261, 28, Op(ink,.94f), 8);
                Tile(x+7, bottom-22, 4, 16, armor, 2);
                Text(x+19, bottom-29, 178, 28, T("DAMAGE RESIST","护盾生效  ·  减伤中"), 15, armor, true, TextAnchor.MiddleLeft);
                Text(x+192, bottom-29, 57, 28, (Mathf.Ceil(guard12*10)*.1f).ToString("0.0")+"s", 16, snow, true, TextAnchor.MiddleRight);
                bottom -= 34;
            }
            if (id == 0) return;

            Color accent = SkillAccent12(id);
            bool charged = skillCD12 <= 0;
            bool ready = charged && !SkillBusy12;
            bool detail = practice && !minimal;
            float height = detail ? 68 : 47;
            float y = bottom-height;
            Plate232(x,y,261,height+2);
            SkillKey12(x+9, y+7, 27, accent, ready);
            SkillLabel12(x+46, y+3, 141, 34, SkillName12(id), 18, ready ? snow : pale);
            string timer = !charged ? (Mathf.Ceil(skillCD12*10-.001f)*.1f).ToString("0.0")+"s" :
                ready ? T("READY","就绪") : T("WAIT","稍候");
            Text(x+188, y+3, 62, 34, timer, 17, ready ? accent : snow, true, TextAnchor.MiddleRight);
            if (detail) SkillLabel12(x+11, y+34, 239, 24, SkillDescription12(id), 14, pale);

            float fill = charged ? 1 : Mathf.Clamp01(1-skillCD12/Mathf.Max(.01f,skillSpan20));
            Tile(x+11, bottom-9, 239, 4, ink, 2);
            Tile(x+11, bottom-9, 239*fill, 4, accent, 2);
            if (!charged && fill > .02f) Tile(x+9+239*fill, bottom-10, 3, 6, snow, 1);
        }
    }
}
