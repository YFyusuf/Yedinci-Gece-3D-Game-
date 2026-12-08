using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Audio;

namespace YedinciGece.Data
{
    /// <summary>
    /// Final bölümünün içeriği: evden çıkış yürüyüşü, Elif'le yüzleşme, son seçimi ve iki son.
    /// Bir bölüme bağlanınca o bölüm ölümle değil bu akışla biter.
    /// Project panelinde sağ tık → Create → Yedinci Gece → Final ile oluşturulur.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/Final", fileName = "Final")]
    public sealed class FinaleDefinition : ScriptableObject
    {
        [Header("Anı kutusu")]
        [Tooltip("Bölüm başında ekranda (finalde eşya toplanmaz, sadece kutu incelenir)")]
        [SerializeField] string boxObjective = "";
        [SerializeField] string boxPrompt = "Kutuyu incele";
        [Tooltip("Kutunun başına oturunca. {0} yerine bütün gecelerde toplanan eşyalar yazılır.")]
        [SerializeField] List<NarrativeLine> boxLines = new List<NarrativeLine>();

        [Header("Yürüyüş")]
        [Tooltip("Daire kapısından kavşağa kadar siyah ekranda geçen satırlar (eski ölüm yerleri)")]
        [SerializeField] List<NarrativeLine> walkLines = new List<NarrativeLine>();

        [Header("Yüzleşme")]
        [Tooltip("Kavşakta Elif'le konuşma. 'Elif gitmez' işaretli olmalı.")]
        [SerializeField] DialogueDefinition confrontation;
        [Tooltip("Elif oyuncunun kaç metre önünde belirsin")]
        [SerializeField] float elifDistance = 1.3f;
        [Tooltip("Oyuncunun bakacağı yükseklik (Elif'in göz hizası)")]
        [SerializeField] float elifEyeHeight = 1.55f;

        [Header("Son seçimi")]
        [SerializeField] string choicePrompt = "";
        [SerializeField] string acceptLabel = "Kabul Et";
        [SerializeField] string continueLabel = "Devam Et";

        [Header("Son A — Kabul")]
        [Tooltip("Seçimden hemen sonra (altyazı)")]
        [SerializeField] List<NarrativeLine> acceptLines = new List<NarrativeLine>();
        [Tooltip("Siyah ekranda. {0} yerine oyuncunun bütün geceler boyunca topladığı ipuçları yazılır.")]
        [SerializeField] List<NarrativeLine> acceptEpilogue = new List<NarrativeLine>();
        [SerializeField] string noCluesText = "boş";

        [Header("Son B — Devam Et")]
        [SerializeField] List<NarrativeLine> continueLines = new List<NarrativeLine>();
        [Tooltip("Bu sonun müziği (sahne başında yavaşça girer, ekran kararınca susar)")]
        [SerializeField] SoundCue continueMusic;
        [Tooltip("Mert bir şeyin üstüne çıkarken duyulan gıcırtı")]
        [SerializeField] SoundCue stepSound;
        [Tooltip("Ekran tamamen karardığında duyulan tek ses (devrilen sandalye). Görüntü yok, sadece ses.")]
        [SerializeField] SoundCue chairSound;
        [SerializeField] List<NarrativeLine> continueEpilogue = new List<NarrativeLine>();
        [Tooltip("Oyunun en sonunda, sade ekranda yardım bilgisi")]
        [SerializeField] List<NarrativeLine> supportLines = new List<NarrativeLine>();

        public string BoxObjective => boxObjective;
        public string BoxPrompt => boxPrompt;
        public IReadOnlyList<NarrativeLine> BoxLines => boxLines;
        public IReadOnlyList<NarrativeLine> WalkLines => walkLines;
        public DialogueDefinition Confrontation => confrontation;
        public float ElifDistance => elifDistance;
        public float ElifEyeHeight => elifEyeHeight;
        public string ChoicePrompt => choicePrompt;
        public string AcceptLabel => acceptLabel;
        public string ContinueLabel => continueLabel;
        public IReadOnlyList<NarrativeLine> AcceptLines => acceptLines;
        public IReadOnlyList<NarrativeLine> AcceptEpilogue => acceptEpilogue;
        public string NoCluesText => noCluesText;
        public IReadOnlyList<NarrativeLine> ContinueLines => continueLines;
        public SoundCue StepSound => stepSound;
        public SoundCue ContinueMusic => continueMusic;
        public SoundCue ChairSound => chairSound;
        public IReadOnlyList<NarrativeLine> ContinueEpilogue => continueEpilogue;
        public IReadOnlyList<NarrativeLine> SupportLines => supportLines;
    }
}
