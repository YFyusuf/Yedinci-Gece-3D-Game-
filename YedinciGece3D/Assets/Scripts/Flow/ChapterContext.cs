using YedinciGece.Characters;
using YedinciGece.Clues;
using YedinciGece.Data;
using YedinciGece.House;
using YedinciGece.UI;

namespace YedinciGece.Flow
{
    /// <summary>Bölüm aşamalarının ihtiyaç duyduğu her şey; aşamalara tek paket olarak verilir.</summary>
    public sealed class ChapterContext
    {
        public ChapterDefinition Chapter { get; }
        public ClueTracker Clues { get; }
        public INarrator Narrator { get; }
        public IMessagePresenter Messages { get; }
        public IChoicePresenter Choices { get; }
        public IToastPresenter Toasts { get; }
        public IHouseBreakdown Breakdown { get; }
        public ElifPresence Elif { get; }

        public ChapterContext(ChapterDefinition chapter, ClueTracker clues, INarrator narrator, IMessagePresenter messages, IChoicePresenter choices,
                              IToastPresenter toasts, IHouseBreakdown breakdown, ElifPresence elif)
        {
            Chapter = chapter;
            Clues = clues;
            Narrator = narrator;
            Messages = messages;
            Choices = choices;
            Toasts = toasts;
            Breakdown = breakdown;
            Elif = elif;
        }
    }
}
