using UnityEngine;

namespace YedinciGece.Data
{
    /// <summary>İpucunun evdeki görünüşü. Model yokken basit şekillerden kurulur; sonra gerçek modelle değiştirilebilir.</summary>
    public enum ClueShape
    {
        Cube,
        PhotoTogether, PhotoFaded, PhotoMertOnly,
        Cups, Book, Tickets, Necklace, PhoneBroken, PhoneLit,
        Trophy, Letter, LetterFull, PerfumeBroken,
        RingBox, RingLoose, DiaryPage, HouseKey, CarKey,
        Glove, Bracelet, Umbrella,
    }

    /// <summary>
    /// Bir ipucunun verisi (adı, anı metni...). Evdeki fiziksel obje ayrıdır: <c>ClueObject</c> buna bağlanır.
    /// Project panelinde sağ tık → Create → Yedinci Gece → İpucu ile oluşturulur.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/İpucu", fileName = "Ipucu")]
    public sealed class ClueDefinition : ScriptableObject
    {
        [Tooltip("Kayıt için benzersiz kimlik. Boşsa dosya adı kullanılır.")]
        [SerializeField] string id;
        [SerializeField] string displayName = "İpucu";
        [TextArea(3, 8)] [SerializeField] string memory;

        [Tooltip("Bölümün anahtar ipucu: Elif'le konuşmada ek seçenek açar")]
        [SerializeField] bool isKey;

        [Tooltip("Ev bozulmasında kaybolmaz (örn. 1. bölümdeki fotoğraf)")]
        [SerializeField] bool guaranteed;

        [Tooltip("Evdeki görünüşü (otomatik kurulum bu şekli ipucu objesine kurar)")]
        [SerializeField] ClueShape shape = ClueShape.Cube;

        public string Id => string.IsNullOrWhiteSpace(id) ? name : id;
        public string DisplayName => displayName;
        public string Memory => memory;
        public bool IsKey => isKey;
        public bool Guaranteed => guaranteed;
        public ClueShape Shape => shape;
    }
}
