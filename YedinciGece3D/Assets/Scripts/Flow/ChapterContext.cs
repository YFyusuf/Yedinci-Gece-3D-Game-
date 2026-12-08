using YedinciGece.Characters;
using YedinciGece.Clues;
using YedinciGece.Data;
using YedinciGece.House;
using YedinciGece.Interaction;
using YedinciGece.Player;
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
        /// <summary>Bu bölümün ev bozulması (ışıklar, kapı...).</summary>
        public IHouseBreakdown Breakdown { get; }
        /// <summary>Evin ışıkları; bölüm sonunda karartmak için.</summary>
        public IHouseBreakdown Lights { get; }
        public ElifPresence Elif { get; }
        public IScreenCurtain Curtain { get; }
        public IDeathPresenter Death { get; }
        /// <summary>Bu bölümün ölüm noktası (yoksa null).</summary>
        public PlayerTriggerZone DeathZone { get; }

        public ChapterContext(ChapterDefinition chapter, ClueTracker clues, INarrator narrator, IMessagePresenter messages, IChoicePresenter choices,
                              IToastPresenter toasts, IHouseBreakdown breakdown, ElifPresence elif,
                              IScreenCurtain curtain, IDeathPresenter death, PlayerTriggerZone deathZone, IHouseBreakdown lights)
        {
            Chapter = chapter;
            Clues = clues;
            Narrator = narrator;
            Messages = messages;
            Choices = choices;
            Toasts = toasts;
            Breakdown = breakdown;
            Elif = elif;
            Curtain = curtain;
            Death = death;
            DeathZone = deathZone;
            Lights = lights;
        }
    }
}
