namespace YedinciGece.Interaction
{
    /// <summary>Oyuncunun şu an hangi objeye yöneldiğini bulur (Strategy pattern: ışın, alan, otomatik hedef...).</summary>
    public interface IInteractionDetector
    {
        IInteractable Detect();
    }
}
