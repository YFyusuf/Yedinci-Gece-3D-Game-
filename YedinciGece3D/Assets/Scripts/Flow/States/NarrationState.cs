using System;
using System.Collections.Generic;
using YedinciGece.Data;
using YedinciGece.UI;

namespace YedinciGece.Flow.States
{
    /// <summary>Anlatım satırlarını gösterir; bitince bir sonraki aşamaya geçer.</summary>
    public sealed class NarrationState : IState
    {
        readonly INarrator narrator;
        readonly IReadOnlyList<NarrativeLine> lines;
        readonly NarrationStyle style;
        readonly Action onComplete;

        public NarrationState(INarrator narrator, IReadOnlyList<NarrativeLine> lines, NarrationStyle style, Action onComplete)
        {
            this.narrator = narrator;
            this.lines = lines;
            this.style = style;
            this.onComplete = onComplete;
        }

        public void Enter() => narrator.Play(lines, style, onComplete);
        public void Tick() { }
        public void Exit() { }
    }
}
