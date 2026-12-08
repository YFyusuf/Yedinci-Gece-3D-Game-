using UnityEngine;

namespace YedinciGece.Audio
{
    /// <summary>Bölümün arka plan müziği / gerilim sesi.</summary>
    public interface IMusicPlayer
    {
        void Play(SoundCue cue, float fadeInSeconds = 3f);
        void FadeOut(float seconds);
    }

    /// <summary>
    /// Arkada kısık çalan döngü (gerilim uğultusu ya da final müziği). Yavaşça girer, istenince yavaşça susar.
    /// </summary>
    public sealed class MusicPlayer : MonoBehaviour, IMusicPlayer
    {
        AudioSource source;
        float target, speed;

        public void Play(SoundCue cue, float fadeInSeconds = 3f)
        {
            if (cue == null || !cue.HasClips) return;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            cue.PlayLoop(source);
            source.spatialBlend = 0f;
            target = cue.Volume;
            source.volume = 0f;
            speed = target / Mathf.Max(0.01f, fadeInSeconds);
        }

        public void FadeOut(float seconds)
        {
            target = 0f;
            if (source != null) speed = source.volume / Mathf.Max(0.01f, seconds);
        }

        void Update()
        {
            if (source == null) return;
            source.volume = Mathf.MoveTowards(source.volume, target, speed * Time.unscaledDeltaTime);
        }
    }
}
