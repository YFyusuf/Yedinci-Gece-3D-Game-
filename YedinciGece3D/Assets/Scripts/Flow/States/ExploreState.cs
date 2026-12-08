using System;
using System.Collections.Generic;
using YedinciGece.Data;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Keşif: oyuncu ipuçlarını toplar. Belli sayıda ipucu toplanınca (anı metni kapandıktan sonra) ev bozulması başlar.
    /// Süre dolarsa kalan ipuçları kaybolur. Bütün ipuçları çözülünce (toplandı ya da kayboldu) aşama biter.
    /// </summary>
    public sealed class ExploreState : IState
    {
        readonly ChapterContext ctx;
        readonly Action onComplete;
        bool breakdownQueued, breakdownStarted;

        public ExploreState(ChapterContext context, Action onComplete)
        {
            ctx = context;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            ctx.Clues.Collected += OnCollected;
            ctx.Clues.AllResolved += OnAllResolved;
            ctx.Breakdown.Finished += OnBreakdownFinished;
            ctx.Toasts.Toast(StartMessage(), 6f);

            if (ctx.Clues.IsAllResolved) OnAllResolved();
        }

        public void Tick() { }

        string StartMessage()
        {
            if (ctx.Clues.Carried.Count == 0) return ctx.Chapter.Objective;
            var names = new List<string>();
            foreach (var clue in ctx.Clues.Carried) names.Add(clue.DisplayName);
            return ctx.Chapter.Objective + "\n" + string.Format(ctx.Chapter.CluesReturnedMessage, string.Join(", ", names));
        }

        public void Exit()
        {
            ctx.Clues.Collected -= OnCollected;
            ctx.Clues.AllResolved -= OnAllResolved;
            ctx.Breakdown.Finished -= OnBreakdownFinished;
            ctx.Messages.Closed -= StartBreakdown;
        }

        void OnCollected(ClueDefinition clue)
        {
            bool shouldStart = !breakdownQueued
                               && ctx.Chapter.BreakdownSeconds > 0f
                               && ctx.Clues.CollectedCount >= ctx.Chapter.BreakdownAfterClues
                               && !ctx.Clues.IsAllResolved;
            if (!shouldStart) return;

            breakdownQueued = true;
            // Anı metni okunurken süre işlemesin: metin kapanınca başlat.
            if (ctx.Messages.IsOpen) ctx.Messages.Closed += StartBreakdown;
            else StartBreakdown();
        }

        void StartBreakdown()
        {
            ctx.Messages.Closed -= StartBreakdown;
            if (breakdownStarted || ctx.Clues.IsAllResolved) return;
            breakdownStarted = true;
            ctx.Breakdown.Begin(ctx.Chapter.BreakdownSeconds);
            ctx.Toasts.Toast(ctx.Chapter.BreakdownMessage, 4f);
        }

        void OnBreakdownFinished()
        {
            var lost = ctx.Clues.LoseUncollected();
            if (lost.Count == 0) return;

            var names = new List<string>();
            foreach (var clue in lost) names.Add(clue.DisplayName);
            ctx.Toasts.Toast(string.Format(ctx.Chapter.CluesLostMessage, string.Join(", ", names)), 5f);
        }

        void OnAllResolved()
        {
            ctx.Breakdown.Stop();
            onComplete?.Invoke();
        }
    }
}
