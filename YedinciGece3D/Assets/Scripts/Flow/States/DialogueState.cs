using System;
using System.Collections.Generic;
using YedinciGece.Characters;
using YedinciGece.Data;
using YedinciGece.UI;

namespace YedinciGece.Flow.States
{
    /// <summary>
    /// Elif'le yüzleşme. İçerik <see cref="DialogueDefinition"/>'dan gelir, gösterim
    /// <see cref="INarrator"/> ve <see cref="IChoicePresenter"/>'a bırakılır; bu sınıf sadece sırayı yönetir:
    ///
    ///   açılış sözleri → seçenekler → seçilen söz + Elif'in cevabı → istemsiz patlama → kapanış (Elif gider)
    /// </summary>
    public sealed class DialogueState : IState
    {
        readonly ChapterContext ctx;
        readonly DialogueDefinition dialogue;
        readonly Action onComplete;
        readonly List<DialogueChoice> available = new List<DialogueChoice>();
        bool active;

        public DialogueState(ChapterContext context, DialogueDefinition dialogue, Action onComplete)
        {
            ctx = context;
            this.dialogue = dialogue;
            this.onComplete = onComplete;
        }

        /// <summary>Oyuncunun bu gece seçtiği cevap (sonraki bölümler / sonlar için).</summary>
        public DialogueChoice Chosen { get; private set; }

        public void Enter()
        {
            active = true;
            if (dialogue == null)
            {
                UnityEngine.Debug.LogWarning("[DialogueState] Bölümde diyalog yok; bu aşama atlanıyor.");
                Finish();
                return;
            }

            Mood(dialogue.OpeningMood);
            var opening = dialogue.OpeningLines;
            if (opening.Count == 0)
            {
                ShowChoices(default);
                return;
            }

            // Son söz seçeneklerle birlikte ekranda kalsın; öncekiler normal anlatılır.
            var lead = new List<NarrativeLine>(opening);
            var question = lead[lead.Count - 1];
            lead.RemoveAt(lead.Count - 1);
            ctx.Narrator.Play(lead, NarrationStyle.Subtitle, () => Step(() => ShowChoices(question)));
        }

        public void Tick() { }

        public void Exit() => active = false;

        void ShowChoices(NarrativeLine question)
        {
            available.Clear();
            var options = new List<ChoiceOption>();
            foreach (var choice in dialogue.Choices)
            {
                if (choice == null || !choice.IsAvailable(ctx.Clues)) continue;
                available.Add(choice);
                options.Add(new ChoiceOption(choice.Text, choice.IsUnlockable));
            }

            if (options.Count == 0)
            {
                PlayOutburst();
                return;
            }

            Mood(dialogue.ListeningMood);
            ctx.Choices.Present(question, options, index => Step(() => OnChosen(index)));
        }

        void OnChosen(int index)
        {
            Chosen = available[UnityEngine.Mathf.Clamp(index, 0, available.Count - 1)];
            var lines = new List<NarrativeLine> { new NarrativeLine(dialogue.PlayerName, Chosen.Text) };
            lines.AddRange(Chosen.ReplyLines);
            Mood(dialogue.ReplyMood);
            ctx.Narrator.Play(lines, NarrationStyle.Subtitle, () => Step(PlayOutburst));
        }

        void PlayOutburst()
        {
            Mood(dialogue.OutburstMood);
            ctx.Narrator.Play(dialogue.OutburstLines, NarrationStyle.Outburst, () => Step(PlayClosing));
        }

        void PlayClosing()
        {
            if (dialogue.ElifStaysAtEnd)
            {
                Mood(dialogue.ReplyMood);
                ctx.Narrator.Play(dialogue.ClosingLines, NarrationStyle.Subtitle, () => Step(Finish));
                return;
            }

            // Tam ekran anlatım ekranı anında karartır; Elif o karanlıkta gider.
            ctx.Narrator.Play(dialogue.ClosingLines, NarrationStyle.FullScreen, () => Step(Finish));
            if (ctx.Elif != null) ctx.Elif.Hide();
        }

        void Finish() => onComplete?.Invoke();

        void Mood(CharacterMood mood)
        {
            if (ctx.Elif != null) ctx.Elif.SetMood(mood);
        }

        // Aşamadan çıkıldıysa gecikmiş geri çağrılar hiçbir şey yapmasın.
        void Step(Action next)
        {
            if (active) next();
        }
    }
}
