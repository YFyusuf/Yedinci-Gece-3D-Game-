using System;

namespace YedinciGece.Flow.States
{
    /// <summary>İpuçları bitti: Elif evde belirir, oyuncu onu bulup konuşunca aşama biter.</summary>
    public sealed class MeetElifState : IState
    {
        readonly ChapterContext ctx;
        readonly Action onComplete;

        public MeetElifState(ChapterContext context, Action onComplete)
        {
            ctx = context;
            this.onComplete = onComplete;
        }

        public void Enter()
        {
            if (ctx.Elif == null)
            {
                UnityEngine.Debug.LogWarning("[MeetElifState] Sahnede ElifPresence yok; bu aşama atlanıyor.");
                onComplete?.Invoke();
                return;
            }

            ctx.Elif.Talked += OnTalked;
            ctx.Elif.Appear();
            ctx.Toasts.Toast(ctx.Chapter.ElifHint, 4f);
        }

        public void Tick() { }

        public void Exit()
        {
            if (ctx.Elif != null) ctx.Elif.Talked -= OnTalked;
        }

        void OnTalked() => onComplete?.Invoke();
    }
}
