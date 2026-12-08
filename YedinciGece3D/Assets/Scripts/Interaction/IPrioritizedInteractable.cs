namespace YedinciGece.Interaction
{
    /// <summary>
    /// İsteğe bağlı: aynı bakış hattında birden çok etkileşimli obje varsa önceliği yüksek olan seçilir.
    /// Örn. açık çekmecenin içindeki ipucu, çekmecenin kendisinden önce gelir.
    /// Uygulamayanların önceliği 0 sayılır.
    /// </summary>
    public interface IPrioritizedInteractable
    {
        int Priority { get; }
    }

    /// <summary>
    /// İsteğe bağlı: içi görülebilen etkileşimli obje (açık çekmece, açık dolap).
    /// Açıkken bakış onun içinden geçip arkasındaki/içindeki objeye ulaşabilir; kapalıyken engel olur.
    /// Uygulamayanlar engel sayılır.
    /// </summary>
    public interface ISeeThroughInteractable
    {
        bool IsSeeThrough { get; }
    }
}
