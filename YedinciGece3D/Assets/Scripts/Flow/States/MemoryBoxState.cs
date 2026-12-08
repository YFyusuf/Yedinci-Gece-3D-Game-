using System;
using System.Collections.Generic;
using YedinciGece.Data;
using YedinciGece.House;
using YedinciGece.Player;
using YedinciGece.UI;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Final: eşya toplama yok. Salonda bütün gecelerin eşyalarının durduğu bir kutu var. Oyuncu kutuyu açınca
    /// Mert başına oturur, eşyalara bakıp kendi kendine konuşur, sonra kalkar ve aşama biter (daire kapısı açılır).
    /// </summary>
    public sealed class MemoryBoxState : IState
    {
        readonly ChapterContext ctx;
        readonly FinaleDefinition finale;
        readonly MemoryBox box;
        readonly ISitDown sit;
        readonly Func<string, bool> isInside;
        readonly string collectedClues;
        readonly Action onComplete;
        bool active;

        public MemoryBoxState(ChapterContext context, FinaleDefinition finale, MemoryBox box, ISitDown sit,
                              Func<string, bool> isInside, string collectedClues, Action onComplete)
        {
            ctx = context;
            this.finale = finale;
            this.box = box;
            this.sit = sit;
            this.isInside = isInside;
            this.collectedClues = string.IsNullOrEmpty(collectedClues) ? finale.NoCluesText : collectedClues;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            active = true;
            if (box == null)
            {
                UnityEngine.Debug.LogWarning("[Final] Sahnede anı kutusu yok; doğrudan kapı açılıyor.");
                onComplete?.Invoke();
                return;
            }
            box.Open(isInside, finale.BoxPrompt);
            box.Opened += OnOpened;
            ctx.Toasts.Toast(finale.BoxObjective, 6f);
        }

        public void Tick() { }

        public void Exit()
        {
            active = false;
            if (box != null) box.Opened -= OnOpened;
        }

        void OnOpened()
        {
            box.Opened -= OnOpened;
            sit.SitAt(box.SitPoint, box.SitEyeHeight, box.Center, () =>
            {
                if (!active) return;
                ctx.Narrator.Play(Lines(), NarrationStyle.Subtitle, () =>
                {
                    if (active) sit.StandUp(() => { if (active) onComplete?.Invoke(); });
                });
            });
        }

        List<NarrativeLine> Lines()
        {
            var lines = new List<NarrativeLine>();
            foreach (var line in finale.BoxLines)
                lines.Add(new NarrativeLine(line.speaker, (line.text ?? "").Replace("{0}", collectedClues)));
            return lines;
        }
    }
}
