using UnityEngine;

namespace YedinciGece.Audio
{
    /// <summary>Duvar saatinin tik-takı: her saniye, saatin olduğu yerden.</summary>
    public sealed class ClockTicker : MonoBehaviour
    {
        SoundCue cue;
        AudioSource source;
        float nextTick;

        public void Construct(SoundCue tick)
        {
            cue = tick;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            cue.ConfigureSource(source);
            nextTick = Time.time + 1f;
        }

        void Update()
        {
            if (cue == null || Time.time < nextTick) return;
            nextTick += 1f;
            cue.PlayOneShot(source);
        }
    }
}
