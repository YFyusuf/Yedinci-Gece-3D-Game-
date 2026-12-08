using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Audio;
using YedinciGece.Data;
using YedinciGece.House;
using YedinciGece.Player;
using YedinciGece.UI;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Son B — "Devam Et": Mert'in sözü, kesme, kamera tavana yükselir, ekran kapıyla birlikte kapanır,
    /// sessizlik, "SON" ve ardından yardım bilgisi. Görüntüsü <see cref="IEndingCinematic"/>'e bırakılır.
    /// </summary>
    public sealed class EndingContinueState : IState
    {
        readonly ChapterContext ctx;
        readonly FinaleDefinition finale;
        readonly IEndingCinematic cinematic;
        readonly IMusicPlayer music;
        readonly Action onComplete;
        bool active;

        public EndingContinueState(ChapterContext context, FinaleDefinition finale, IEndingCinematic cinematic, IMusicPlayer music, Action onComplete)
        {
            this.music = music;
            ctx = context;
            this.finale = finale;
            this.cinematic = cinematic;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            active = true;
            ctx.Narrator.Play(finale.ContinueLines, NarrationStyle.Subtitle, () =>
            {
                if (!active) return;
                // Bu sonun kendi, daha hüzünlü müziği; ekran tamamen kararınca sessizlikle kesilir.
                if (finale.ContinueMusic != null) music?.Play(finale.ContinueMusic, 2.5f);
                else music?.FadeOut(2f);
                var chair = EndingChair.Find();
                EndingStage? stage = chair != null
                    ? new EndingStage(chair.StartPoint, chair.Seat, chair.SeatHeight, chair.Show, () => chair.LookUpPoint)
                    : (EndingStage?)null;
                cinematic.PlayLastStep(stage, finale.StepSound, finale.ChairSound,
                    onCut: () => { if (ctx.Elif != null) ctx.Elif.Hide(); },
                    onDone: () => { if (active) ShowEpilogue(); });
            });
        }

        void ShowEpilogue()
        {
            var lines = new List<NarrativeLine>(finale.ContinueEpilogue);
            lines.AddRange(finale.SupportLines);
            ctx.Narrator.Play(lines, NarrationStyle.FullScreen, () => { if (active) onComplete?.Invoke(); });
        }

        public void Tick() { }

        public void Exit()
        {
            active = false;
            AudioListener.pause = false;
        }
    }
}
