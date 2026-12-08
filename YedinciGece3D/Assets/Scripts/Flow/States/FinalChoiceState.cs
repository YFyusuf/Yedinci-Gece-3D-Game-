using System;
using YedinciGece.Data;
using YedinciGece.UI;

namespace YedinciGece.Flow.States
{
    /// <summary>Final seçimi: iki buton. Seçilen son geri bildirilir (true = Kabul Et).</summary>
    public sealed class FinalChoiceState : IState
    {
        readonly IChoicePresenter choices;
        readonly FinaleDefinition finale;
        readonly Action<bool> onChosen;
        bool active;

        public FinalChoiceState(IChoicePresenter choices, FinaleDefinition finale, Action<bool> onChosen)
        {
            this.choices = choices;
            this.finale = finale;
            this.onChosen = onChosen;
        }

        public void Enter()
        {
            active = true;
            var options = new[]
            {
                new ChoiceOption(finale.AcceptLabel, false),
                new ChoiceOption(finale.ContinueLabel, false),
            };
            choices.Present(new NarrativeLine("", finale.ChoicePrompt), options, index =>
            {
                if (active) onChosen?.Invoke(index == 0);
            });
        }

        public void Tick() { }
        public void Exit() => active = false;
    }
}
