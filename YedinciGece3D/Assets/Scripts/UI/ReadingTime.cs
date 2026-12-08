using UnityEngine;

namespace YedinciGece.UI
{
    /// <summary>
    /// Bir yazı ekranda en az ne kadar kalsın: yazının uzunluğuna göre okuma süresi.
    /// Bu süre dolmadan "devam" tuşu yazıyı geçmez (yanlışlıkla atlanmasın).
    /// </summary>
    public static class ReadingTime
    {
        const float Base = 0.8f;
        const float PerCharacter = 0.04f;
        const float Min = 1f;
        const float Max = 5f;

        public static float For(string text) =>
            Mathf.Clamp(Base + PerCharacter * (text?.Length ?? 0), Min, Max);

        public static float For(string title, string body) => For((title ?? "") + (body ?? ""));
    }
}
