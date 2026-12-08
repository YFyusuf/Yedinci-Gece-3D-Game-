using UnityEngine;

namespace YedinciGece.Data
{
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

        public string Id => string.IsNullOrWhiteSpace(id) ? name : id;
        public string DisplayName => displayName;
        public string Memory => memory;
        public bool IsKey => isKey;
        public bool Guaranteed => guaranteed;
    }
}
