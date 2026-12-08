using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Data
{
    /// <summary>
    /// Bir bölümün bütün içeriği. Yeni bölüm eklemek = yeni bir ChapterDefinition dosyası; kod değişmez.
    /// Project panelinde sağ tık → Create → Yedinci Gece → Bölüm ile oluşturulur.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/Bölüm", fileName = "Bolum")]
    public sealed class ChapterDefinition : ScriptableObject
    {
        [Header("Başlık")]
        [SerializeField] int number = 1;
        [SerializeField] string title = "İlk Gece";

        [Header("Açılış")]
        [Tooltip("Siyah ekranda, bölüm başlığından önce gösterilen satırlar (oyunun açılışı gibi)")]
        [SerializeField] List<NarrativeLine> openingLines = new List<NarrativeLine>();
        [Tooltip("Uyanınca duyulan iç ses")]
        [TextArea(2, 4)] [SerializeField] string monologue;
        [SerializeField] string objective = "Neler olduğunu öğrenmek istiyorsan ipuçlarını topla ve eşini bul.";

        [Header("İpuçları")]
        [SerializeField] List<ClueDefinition> clues = new List<ClueDefinition>();

        [Header("Ev bozulması")]
        [Tooltip("Kaç ipucu toplanınca başlar")]
        [Min(1)] [SerializeField] int breakdownAfterClues = 1;
        [Min(0)] [SerializeField] float breakdownSeconds = 25f;
        [SerializeField] string breakdownMessage = "Işıklar titriyor! Karanlık çökmeden kalan ipuçlarını bul.";
        [SerializeField] string cluesLostMessage = "{0} karanlıkta kayboldu. Başka bir gece yeniden çıkacak.";

        [Header("Elif")]
        [SerializeField] string elifHint = "Salondan bir ses geliyor...";
        [SerializeField] DialogueDefinition dialogue;

        public int Number => number;
        public string Title => title;
        public IReadOnlyList<NarrativeLine> OpeningLines => openingLines;
        public string Monologue => monologue;
        public string Objective => objective;
        public IReadOnlyList<ClueDefinition> Clues => clues;
        public int BreakdownAfterClues => breakdownAfterClues;
        public float BreakdownSeconds => breakdownSeconds;
        public string BreakdownMessage => breakdownMessage;
        public string CluesLostMessage => cluesLostMessage;
        public string ElifHint => elifHint;
        public DialogueDefinition Dialogue => dialogue;
        public string Heading => $"BÖLÜM {number}\n\n{title}";
    }
}
