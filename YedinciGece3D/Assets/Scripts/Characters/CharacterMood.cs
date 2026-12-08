namespace YedinciGece.Characters
{
    /// <summary>
    /// Karakterin o anki hâli. Animator'daki durum adları bunlarla birebir aynıdır
    /// (Idle, Talking, Angry, Walking).
    /// </summary>
    public enum CharacterMood
    {
        Idle,
        Talking,
        Angry,
        Walking,
    }

    /// <summary>Karakterin hâlini (animasyonunu) değiştirir.</summary>
    public interface ICharacterAnimator
    {
        void SetMood(CharacterMood mood);
    }

    /// <summary>Animasyonu olmayan karakterler (örn. yer tutucu silindir) için: hiçbir şey yapmaz (Null Object).</summary>
    public sealed class NullCharacterAnimator : ICharacterAnimator
    {
        public static readonly NullCharacterAnimator Instance = new NullCharacterAnimator();
        NullCharacterAnimator() { }
        public void SetMood(CharacterMood mood) { }
    }
}
