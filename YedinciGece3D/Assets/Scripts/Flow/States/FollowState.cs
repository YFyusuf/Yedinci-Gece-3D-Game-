using System;
using UnityEngine;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Elif çıktıktan sonra: ışıklar titreyip söner, oyuncu yürüyerek peşinden gider.
    /// Bölümün ölüm noktasına girince aşama biter.
    /// </summary>
    public sealed class FollowState : IState
    {
        readonly ChapterContext ctx;
        readonly Action onComplete;

        public FollowState(ChapterContext context, Action onComplete)
        {
            ctx = context;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            if (ctx.DeathZone == null)
            {
                Debug.LogWarning($"[FollowState] Bölüm {ctx.Chapter.Number} için ölüm noktası yok. " +
                                 "Menüden 'Yedinci Gece → Bölüm → Ölüm noktası ekle' ile koy. Bu aşama atlanıyor.");
                onComplete?.Invoke();
                return;
            }

            if (ctx.Chapter.FollowFlickerSeconds > 0f) ctx.Lights.Begin(ctx.Chapter.FollowFlickerSeconds);
            ctx.Toasts.Toast(ctx.Chapter.FollowObjective, 5f);

            ctx.DeathZone.Entered += OnEntered;
            ctx.DeathZone.Arm(); // oyuncu zaten içindeyse hemen tetiklenir
        }

        public void Tick() { }

        public void Exit()
        {
            if (ctx.DeathZone == null) return;
            ctx.DeathZone.Entered -= OnEntered;
            ctx.DeathZone.Disarm();
        }

        void OnEntered() => onComplete?.Invoke();
    }
}
