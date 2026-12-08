using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Audio;

namespace YedinciGece.Data
{
    /// <summary>
    /// Bir bölümün bütün içeriği. Yeni bölüm eklemek = yeni bir ChapterDefinition dosyası; kod değişmez.
    /// Project panelinde sağ tık → Create → Yedinci Gece → Bölüm ile oluşturulur.
    /// </summary>
    /// <summary>Evin o gece nasıl bozulduğu.</summary>
    public enum BreakdownKind
    {
        /// <summary>Işıklar titreyip söner (1. bölüm).</summary>
        LightFlicker,

        /// <summary>İşaretli bir kapı yavaş yavaş kapanır (2. bölüm: banyo).</summary>
        DoorClosing,

        /// <summary>Zemin dalga dalga yamulur, oyuncu kayar (3. bölüm: koridor).</summary>
        FloorSway,

        /// <summary>Odaların kapıları tek tek kapanıp kilitlenir (4. bölüm).</summary>
        DoorLockSequence,

        /// <summary>Evin içinde yağmur yağar, zemin kayganlaşır (5. bölüm).</summary>
        IndoorRain,

        /// <summary>Duvarlar yer yer silinir, ev dağılır (6. bölüm).</summary>
        WallsDissolve,

        /// <summary>Bozulma yok (7. bölüm).</summary>
        None,
    }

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
        [SerializeField] BreakdownKind breakdownKind = BreakdownKind.LightFlicker;
        [Tooltip("Bozulma sürerken sol üstte süreyle birlikte yazan")]
        [SerializeField] string breakdownLabel = "Işıklar sönüyor...";
        [Tooltip("Kaç ipucu toplanınca başlar")]
        [Min(1)] [SerializeField] int breakdownAfterClues = 1;
        [Min(0)] [SerializeField] float breakdownSeconds = 25f;
        [SerializeField] string breakdownMessage = "Işıklar titriyor! Karanlık çökmeden kalan ipuçlarını bul.";
        [SerializeField] string cluesLostMessage = "{0} karanlıkta kayboldu. Başka bir gece yeniden çıkacak.";
        [Tooltip("Önceki gece kaybolan ipuçları bu gece geri geldiyse keşif başında yazar")]
        [SerializeField] string cluesReturnedMessage = "Dün gece kaybolan {0} bu gece yeniden ortaya çıktı.";

        [Header("Elif")]
        [SerializeField] string elifHint = "Salondan bir ses geliyor...";
        [SerializeField] DialogueDefinition dialogue;

        [Header("Bölüm sonu")]
        [SerializeField] string followObjective = "Elif'in peşinden git.";
        [Tooltip("Elif çıktıktan sonra ışıkların titreyip sönmesi (saniye, 0 = olmasın)")]
        [Min(0f)] [SerializeField] float followFlickerSeconds = 2.5f;
        [SerializeField] DeathProfile death;
        [Tooltip("Ölümden sonra, kapanış yazısından önce siyah ekranda çıkan satırlar (boş olabilir)")]
        [SerializeField] List<NarrativeLine> afterDeathLines = new List<NarrativeLine>();
        [Tooltip("Ölümden sonra siyah ekranda çıkan yazı")]
        [SerializeField] string closingLine = "Yine aynı gece.";

        [Header("Müzik")]
        [Tooltip("Bölüm boyunca arkada kısık çalan döngü (gerilim uğultusu; finalde müzik)")]
        [SerializeField] SoundCue music;

        [Header("Final")]
        [Tooltip("Doluysa bu bölüm final bölümüdür: Elif evde yoktur, ölüm yerine yüzleşme ve son seçimi gelir")]
        [SerializeField] FinaleDefinition finale;

        public int Number => number;
        public string Title => title;
        public IReadOnlyList<NarrativeLine> OpeningLines => openingLines;
        public string Monologue => monologue;
        public string Objective => objective;
        public IReadOnlyList<ClueDefinition> Clues => clues;
        public BreakdownKind BreakdownKind => breakdownKind;
        public string BreakdownLabel => breakdownLabel;
        public string CluesReturnedMessage => cluesReturnedMessage;
        public int BreakdownAfterClues => breakdownAfterClues;
        public float BreakdownSeconds => breakdownSeconds;
        public string BreakdownMessage => breakdownMessage;
        public string CluesLostMessage => cluesLostMessage;
        public string ElifHint => elifHint;
        public DialogueDefinition Dialogue => dialogue;
        public string FollowObjective => followObjective;
        public float FollowFlickerSeconds => followFlickerSeconds;
        public DeathProfile Death => death;
        public string ClosingLine => closingLine;
        public IReadOnlyList<NarrativeLine> AfterDeathLines => afterDeathLines;
        public FinaleDefinition Finale => finale;
        public SoundCue Music => music;
        public bool IsFinale => finale != null;
        public string Heading => $"BÖLÜM {number}\n\n{title}";
    }
}
