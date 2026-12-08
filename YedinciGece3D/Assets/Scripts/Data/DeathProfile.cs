using UnityEngine;
using YedinciGece.Audio;

namespace YedinciGece.Data
{
    /// <summary>
    /// Mert'in bir bölümdeki ölümü, birinci şahıs kamerayla anlatılır: kamera düşer/savrulur, darbe sesi,
    /// ekran anında kararır, kısa sessizlik. Her bölümün ölümü ayrı bir dosyadır; sadece değerler değişir:
    ///   • Halıya takılıp kasaya çarpma: öne ve aşağı hızlı düşüş.
    ///   • Kapı arasında sıkışma: yana sert savrulma, az düşüş.
    ///   • Merdivenden yuvarlanma: uzun süre, büyük dönüş, çok düşüş.
    /// Project panelinde sağ tık → Create → Yedinci Gece → Ölüm ile oluşturulur.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/Ölüm", fileName = "Olum")]
    public sealed class DeathProfile : ScriptableObject
    {
        [Header("Kamera hareketi (darbeye kadar)")]
        [Tooltip("Takılma/kayma anından darbeye kadar geçen süre")]
        [Min(0.05f)] [SerializeField] float fallSeconds = 0.45f;
        [Tooltip("Kameranın öne eğilmesi (derece, + aşağı bakar)")]
        [SerializeField] float pitch = 65f;
        [Tooltip("Yana yatma (derece)")]
        [SerializeField] float roll = 18f;
        [Tooltip("Yatay dönüş (derece); savrulma")]
        [SerializeField] float yaw = 8f;
        [Tooltip("Kameranın inişi (metre)")]
        [SerializeField] float drop = 1.1f;
        [Tooltip("Öne kayma (metre)")]
        [SerializeField] float forward = 0.5f;
        [Tooltip("Hareketin başında kısa bir takılma/duraksama (saniye)")]
        [Min(0f)] [SerializeField] float stumbleSeconds = 0.12f;

        [Header("Darbe")]
        [Tooltip("Hareket başlarken çalan ses (örn. fren sesi). Boş olabilir.")]
        [SerializeField] SoundCue leadSound;
        [SerializeField] SoundCue impactSound;
        [Tooltip("Darbeye doğru ekranı kaplayan beyaz ışık (araba farları). 0 = yok.")]
        [Range(0f, 1f)] [SerializeField] float headlightFlash;
        [Tooltip("Ekran karardıktan sonra yazıdan önceki sessizlik")]
        [Min(0f)] [SerializeField] float silenceSeconds = 1.6f;

        public float FallSeconds => fallSeconds;
        public float Pitch => pitch;
        public float Roll => roll;
        public float Yaw => yaw;
        public float Drop => drop;
        public float Forward => forward;
        public float StumbleSeconds => stumbleSeconds;
        public SoundCue LeadSound => leadSound;
        public SoundCue ImpactSound => impactSound;
        public float HeadlightFlash => headlightFlash;
        public float SilenceSeconds => silenceSeconds;
    }
}
