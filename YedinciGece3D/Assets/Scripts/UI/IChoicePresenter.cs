using System;
using System.Collections.Generic;
using YedinciGece.Data;

namespace YedinciGece.UI
{
    /// <summary>Ekranda gösterilecek bir seçenek. Highlighted: ipucuyla açılmış özel seçenek (★).</summary>
    public readonly struct ChoiceOption
    {
        public readonly string Text;
        public readonly bool Highlighted;

        public ChoiceOption(string text, bool highlighted)
        {
            Text = text;
            Highlighted = highlighted;
        }
    }

    /// <summary>Oyuncuya seçenek sunar; seçileni sıra numarasıyla geri bildirir.</summary>
    public interface IChoicePresenter
    {
        bool IsOpen { get; }

        /// <param name="context">Seçenekler gösterilirken üstte kalan söz (örn. Elif'in sorusu).</param>
        void Present(NarrativeLine context, IReadOnlyList<ChoiceOption> options, Action<int> onChosen);
    }
}
