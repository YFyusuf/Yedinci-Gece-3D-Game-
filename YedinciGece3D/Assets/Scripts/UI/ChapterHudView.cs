using UnityEngine;
using YedinciGece.Clues;
using YedinciGece.Controls;
using YedinciGece.Data;
using YedinciGece.House;

namespace YedinciGece.UI
{
    /// <summary>
    /// Bölüm göstergesi: sol üstte bölüm adı ve ipucu sayısı, bozulma süresi, üstte kısa bilgi yazıları.
    /// Sadece okur ve çizer; oyun mantığı içermez.
    /// </summary>
    public sealed class ChapterHudView : MonoBehaviour, IToastPresenter
    {
        ChapterDefinition chapter;
        ClueTracker tracker;
        IHouseBreakdown breakdown;
        IInputService input;

        string toast;
        float toastUntil;
        GUIStyle hudStyle, toastStyle;

        public void Construct(ChapterDefinition chapterDefinition, ClueTracker clueTracker, IHouseBreakdown houseBreakdown, IInputService inputService)
        {
            chapter = chapterDefinition;
            tracker = clueTracker;
            breakdown = houseBreakdown;
            input = inputService;
        }

        public void Toast(string text, float seconds = 4f)
        {
            toast = text;
            toastUntil = Time.time + seconds;
        }

        void OnGUI()
        {
            if (chapter == null) return;
            EnsureStyles();
            var screen = GuiKit.BeginScaled();
            bool showHud = input == null || !input.IsBlocked;

            if (showHud)
            {
                GuiKit.Fill(new Rect(20f, 20f, 440f, 90f), new Color(0f, 0f, 0f, 0.5f));
                GUI.Label(new Rect(35f, 25f, 420f, 40f), $"BÖLÜM {chapter.Number} — {chapter.Title}", hudStyle);
                if (tracker.Total > 0) GUI.Label(new Rect(35f, 65f, 420f, 40f), $"İpuçları: {tracker.CollectedCount}/{tracker.Total}", hudStyle);

                if (breakdown != null && breakdown.IsActive && breakdown.Duration > 0f)
                {
                    float k = breakdown.Remaining / breakdown.Duration;
                    GuiKit.Fill(new Rect(20f, 120f, 440f, 24f), new Color(0f, 0f, 0f, 0.6f));
                    GuiKit.Fill(new Rect(22f, 122f, 436f * k, 20f), new Color(1f, 0.75f, 0.3f));
                    GUI.Label(new Rect(20f, 146f, 440f, 40f), $"{chapter.BreakdownLabel} {Mathf.CeilToInt(breakdown.Remaining)}", hudStyle);
                }
            }

            if (!string.IsNullOrEmpty(toast) && Time.time < toastUntil)
            {
                var r = new Rect(screen.x / 2f - 650f, 40f, 1300f, 70f);
                GuiKit.Fill(r, new Color(0f, 0f, 0f, 0.6f));
                GUI.Label(r, toast, toastStyle);
            }
        }

        void EnsureStyles()
        {
            if (hudStyle != null) return;
            hudStyle = GuiKit.Label(26, Color.white);
            toastStyle = GuiKit.Label(32, Color.white, TextAnchor.MiddleCenter);
        }
    }
}
