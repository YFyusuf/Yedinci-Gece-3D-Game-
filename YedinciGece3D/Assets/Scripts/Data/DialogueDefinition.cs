using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Characters;

namespace YedinciGece.Data
{
    /// <summary>
    /// Bir bölümün Elif'le yüzleşme diyaloğu. Akış her bölümde aynıdır, içerik bu dosyadadır:
    ///
    ///   Elif'in sözleri → seçenekler (★ olan sadece anahtar ipucu bulunduysa) → Elif'in cevabı
    ///   → istemsiz patlama ("Bıktım senden artık!") → kapanış (Elif çıkar)
    ///
    /// Project panelinde sağ tık → Create → Yedinci Gece → Diyalog ile oluşturulur.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/Diyalog", fileName = "Diyalog")]
    public sealed class DialogueDefinition : ScriptableObject
    {
        [Tooltip("Elif'in açılış sözleri. Son satır, seçenekler gösterilirken üstte kalır.")]
        [SerializeField] List<NarrativeLine> openingLines = new List<NarrativeLine>();

        [SerializeField] string playerName = "Mert";
        [SerializeField] List<DialogueChoice> choices = new List<DialogueChoice>();

        [Tooltip("Oyuncunun seçimi olmadan, istemsizce ağzından çıkanlar. Titreyerek gösterilir.")]
        [SerializeField] List<NarrativeLine> outburstLines = new List<NarrativeLine>();

        [Tooltip("Siyah ekranda gösterilen kapanış (Elif evden çıkar).")]
        [SerializeField] List<NarrativeLine> closingLines = new List<NarrativeLine>();
        [Tooltip("İşaretliyse kapanış sözleri altyazı olarak gelir ve Elif gitmez (final yüzleşmesi)")]
        [SerializeField] bool elifStaysAtEnd;

        [Header("Elif'in hâli (animasyon)")]
        [SerializeField] CharacterMood openingMood = CharacterMood.Talking;
        [Tooltip("Oyuncu cevap seçerken")]
        [SerializeField] CharacterMood listeningMood = CharacterMood.Idle;
        [SerializeField] CharacterMood replyMood = CharacterMood.Talking;
        [Tooltip("Oyuncu patlayınca Elif'in tepkisi")]
        [SerializeField] CharacterMood outburstMood = CharacterMood.Angry;

        public IReadOnlyList<NarrativeLine> OpeningLines => openingLines;
        public CharacterMood OpeningMood => openingMood;
        public CharacterMood ListeningMood => listeningMood;
        public CharacterMood ReplyMood => replyMood;
        public CharacterMood OutburstMood => outburstMood;
        public string PlayerName => playerName;
        public IReadOnlyList<DialogueChoice> Choices => choices;
        public IReadOnlyList<NarrativeLine> OutburstLines => outburstLines;
        public IReadOnlyList<NarrativeLine> ClosingLines => closingLines;
        public bool ElifStaysAtEnd => elifStaysAtEnd;
    }

    /// <summary>Oyuncunun söyleyebileceği bir cümle ve Elif'in ona cevabı.</summary>
    [Serializable]
    public sealed class DialogueChoice
    {
        [SerializeField] string text;
        [Tooltip("Doluysa bu seçenek sadece o ipucu bu gece bulunduysa çıkar (★ seçenek).")]
        [SerializeField] ClueDefinition requiredClue;
        [SerializeField] List<NarrativeLine> replyLines = new List<NarrativeLine>();

        public DialogueChoice() { }

        public DialogueChoice(string text, ClueDefinition requiredClue, params NarrativeLine[] replyLines)
        {
            this.text = text;
            this.requiredClue = requiredClue;
            this.replyLines = new List<NarrativeLine>(replyLines);
        }

        public string Text => text;
        public ClueDefinition RequiredClue => requiredClue;
        public IReadOnlyList<NarrativeLine> ReplyLines => replyLines;

        /// <summary>İpucuyla açılan özel seçenek mi?</summary>
        public bool IsUnlockable => requiredClue != null;

        public bool IsAvailable(IClueLedger ledger) => requiredClue == null || (ledger != null && ledger.WasCollected(requiredClue));
    }

    /// <summary>Hangi ipuçlarının bulunduğunu soran taraf için dar arayüz (ISP).</summary>
    public interface IClueLedger
    {
        bool WasCollected(ClueDefinition clue);
    }
}
