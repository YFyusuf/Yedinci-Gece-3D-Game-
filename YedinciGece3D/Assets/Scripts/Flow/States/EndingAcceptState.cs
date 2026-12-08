using System;
using System.Collections.Generic;
using YedinciGece.Data;
using YedinciGece.UI;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Son A — "Kabul": Mert'in son sözü, Elif silinir, sabah olur. Masadaki kutuda oyuncunun
    /// bütün geceler boyunca gerçekten topladığı ipuçları sayılır.
    /// </summary>
    public sealed class EndingAcceptState : IState
    {
        readonly ChapterContext ctx;
        readonly FinaleDefinition finale;
        readonly string collectedClues;
        readonly Action onComplete;
        bool active;

        public EndingAcceptState(ChapterContext context, FinaleDefinition finale, string collectedClues, Action onComplete)
        {
            ctx = context;
            this.finale = finale;
            this.collectedClues = string.IsNullOrEmpty(collectedClues) ? finale.NoCluesText : collectedClues;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            active = true;
            ctx.Narrator.Play(finale.AcceptLines, NarrationStyle.Subtitle, () =>
            {
                if (!active) return;
                if (ctx.Elif != null) ctx.Elif.Hide(); // yavaşça silinir: tam ekran yazı karanlığında gider
                ctx.Narrator.Play(Epilogue(), NarrationStyle.FullScreen, () => { if (active) onComplete?.Invoke(); });
            });
        }

        public void Tick() { }
        public void Exit() => active = false;

        List<NarrativeLine> Epilogue()
        {
            var lines = new List<NarrativeLine>();
            foreach (var line in finale.AcceptEpilogue)
                lines.Add(new NarrativeLine(line.speaker, (line.text ?? "").Replace("{0}", collectedClues)));
            return lines;
        }
    }
}
