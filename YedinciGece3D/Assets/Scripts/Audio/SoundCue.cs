using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Audio
{
    /// <summary>
    /// Tek bir ses olayı: bir ya da birkaç ses dosyası + ses seviyesi, perde aralığı ve 2D/3D ayarı.
    /// Birden çok dosya varsa her çalışta rastgele biri seçilir (aynı adım sesi tekrar tekrar duyulmasın).
    /// Ses dosyasını değiştirmek = bu dosyadaki listeyi değiştirmek; kod değişmez.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/Ses", fileName = "Ses")]
    public sealed class SoundCue : ScriptableObject
    {
        [SerializeField] List<AudioClip> clips = new List<AudioClip>();
        [Range(0f, 1f)] [SerializeField] float volume = 1f;
        [Range(0.1f, 3f)] [SerializeField] float pitchMin = 0.95f;
        [Range(0.1f, 3f)] [SerializeField] float pitchMax = 1.05f;
        [Tooltip("0 = her yerden aynı duyulur (yağmur), 1 = sesin geldiği yerden duyulur (kapı)")]
        [Range(0f, 1f)] [SerializeField] float spatialBlend = 1f;
        [Min(1f)] [SerializeField] float maxDistance = 15f;

        int lastIndex = -1;

        public bool HasClips => clips.Count > 0;
        public float Volume => volume;

        /// <summary>Kaynağı bu sesin 2D/3D ayarlarına göre hazırlar.</summary>
        public void ConfigureSource(AudioSource source)
        {
            source.playOnAwake = false;
            source.spatialBlend = spatialBlend;
            source.rolloffMode = AudioRolloffMode.Linear;
            source.minDistance = 1f;
            source.maxDistance = maxDistance;
            source.dopplerLevel = 0f;
        }

        /// <summary>Kaynakta bir kez çalar (üst üste binebilir).</summary>
        public void PlayOneShot(AudioSource source, float volumeScale = 1f)
        {
            var clip = Pick();
            if (clip == null || source == null) return;
            source.pitch = Random.Range(pitchMin, pitchMax);
            source.PlayOneShot(clip, volume * volumeScale);
        }

        /// <summary>Kaynakta sürekli döngüde çalar (yağmur gibi).</summary>
        public void PlayLoop(AudioSource source)
        {
            var clip = Pick();
            if (clip == null || source == null) return;
            ConfigureSource(source);
            source.clip = clip;
            source.loop = true;
            source.volume = volume;
            source.pitch = 1f;
            source.Play();
        }

        AudioClip Pick()
        {
            if (clips.Count == 0) return null;
            if (clips.Count == 1) return clips[0];

            int index;
            if (lastIndex < 0 || lastIndex >= clips.Count)
            {
                index = Random.Range(0, clips.Count);
            }
            else
            {
                index = Random.Range(0, clips.Count - 1);
                if (index >= lastIndex) index++; // art arda aynısı gelmesin
            }
            lastIndex = index;
            return clips[index];
        }
    }
}
