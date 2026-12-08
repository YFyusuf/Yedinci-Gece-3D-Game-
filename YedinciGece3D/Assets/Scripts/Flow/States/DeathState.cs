using System;
using UnityEngine;
using YedinciGece.Data;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Mert'in ölümü: kamera düşer, darbe anında ekran kararır ve ev susar (yağmur, saat durur).
    /// Kısa bir sessizlikten sonra aşama biter; kapanış yazısıyla birlikte sesler geri gelir.
    /// </summary>
    public sealed class DeathState : IState
    {
        readonly ChapterContext ctx;
        readonly Action onComplete;
        float silenceEnds = float.MaxValue;
        bool finished;

        public DeathState(ChapterContext context, Action onComplete)
        {
            ctx = context;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            var profile = ctx.Chapter.Death != null ? ctx.Chapter.Death : ScriptableObject.CreateInstance<DeathProfile>();
            ctx.Death.Play(profile, () =>
            {
                ctx.Curtain.Cover();
                AudioListener.pause = true;
                silenceEnds = Time.time + profile.SilenceSeconds;
            });
        }

        public void Tick()
        {
            if (finished || Time.time < silenceEnds) return;
            finished = true;
            onComplete?.Invoke();
        }

        public void Exit()
        {
            AudioListener.pause = false;
            ctx.Death.ResetView(); // ekran karanlıkken kamera normale döner
            ctx.Curtain.Uncover(); // sıradaki tam ekran yazı karanlığı sürdürür
        }
    }
}
