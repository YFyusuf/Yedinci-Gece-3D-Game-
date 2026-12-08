using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace YedinciGece.Flow
{
    /// <summary>
    /// Test kısayolu (sadece editörde ve geliştirme sürümünde): Play'deyken F1–F7 o bölümü baştan başlatır.
    /// Örn. F7 = doğrudan final. Ne yapılacağına <see cref="ChapterDirector"/> karar verir; bu sadece tuşu dinler.
    /// </summary>
    public sealed class DevChapterJump : MonoBehaviour
    {
        static readonly Key[] Keys = { Key.F1, Key.F2, Key.F3, Key.F4, Key.F5, Key.F6, Key.F7, Key.F8, Key.F9 };

        public event Action<int> JumpRequested;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            for (int i = 0; i < Keys.Length; i++)
                if (keyboard[Keys[i]].wasPressedThisFrame)
                {
                    JumpRequested?.Invoke(i + 1);
                    return;
                }
        }
    }
}
