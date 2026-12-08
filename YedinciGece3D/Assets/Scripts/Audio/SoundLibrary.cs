using System;
using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Audio
{
    /// <summary>
    /// Evin bütün sesleri tek dosyada. Gerçek ses dosyaları gelince sadece buradaki SoundCue'lar değişir.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/Ses Kütüphanesi", fileName = "SesKutuphanesi")]
    public sealed class SoundLibrary : ScriptableObject
    {
        [Serializable]
        public struct ToggleSounds
        {
            [Tooltip("Etkileşimli objenin adı: Kapı, Dolap, Çekmece, Pencere...")]
            public string objectName;
            public SoundCue open;
            public SoundCue close;
            [Tooltip("Kilitliyken zorlanınca")]
            public SoundCue locked;
        }

        [Header("Ortam")]
        [SerializeField] SoundCue rain;
        [SerializeField] SoundCue thunder;
        [SerializeField] SoundCue clockTick;

        [Header("Oyuncu")]
        [SerializeField] SoundCue footstep;

        [Header("Açılır-kapanırlar")]
        [Tooltip("Adı listede olmayan objeler ilk satırın seslerini kullanır")]
        [SerializeField] List<ToggleSounds> toggles = new List<ToggleSounds>();

        public SoundCue Rain => rain;
        public SoundCue Thunder => thunder;
        public SoundCue ClockTick => clockTick;
        public SoundCue Footstep => footstep;

        public bool TryGetToggleSounds(string objectName, out ToggleSounds sounds)
        {
            foreach (var t in toggles)
            {
                if (string.Equals(t.objectName, objectName, StringComparison.OrdinalIgnoreCase))
                {
                    sounds = t;
                    return true;
                }
            }

            sounds = toggles.Count > 0 ? toggles[0] : default;
            return toggles.Count > 0;
        }
    }
}
