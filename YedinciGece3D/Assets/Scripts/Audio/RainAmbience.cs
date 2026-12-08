using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.Audio
{
    /// <summary>
    /// Dışarıdaki yağmur. Her yerden boğuk duyulur; bir pencere açılınca ses açılır, kapanınca yine boğulur.
    /// </summary>
    public sealed class RainAmbience : MonoBehaviour
    {
        [Range(0f, 1f)] [SerializeField] float closedVolume = 0.35f;
        [Range(0f, 1f)] [SerializeField] float openVolume = 0.9f;
        [SerializeField] float closedMuffleHz = 1400f;
        [SerializeField] float fadeSpeed = 1.5f;

        readonly List<ToggleAnimatorInteractable> windows = new List<ToggleAnimatorInteractable>();
        AudioSource source;
        AudioLowPassFilter muffle;
        float cueVolume = 1f;
        int openCount;

        public void Construct(SoundCue rain, IEnumerable<ToggleAnimatorInteractable> openings)
        {
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            if (muffle == null) muffle = gameObject.AddComponent<AudioLowPassFilter>();

            rain.PlayLoop(source);
            source.spatialBlend = 0f;
            cueVolume = rain.Volume;

            foreach (var w in windows) w.Toggled -= OnWindowToggled;
            windows.Clear();
            openCount = 0;
            foreach (var w in openings)
            {
                windows.Add(w);
                w.Toggled += OnWindowToggled;
                if (w.IsOpen) openCount++;
            }

            Apply(1f);
        }

        void OnWindowToggled(bool opened) => openCount = Mathf.Max(0, openCount + (opened ? 1 : -1));

        void Update() => Apply(Time.deltaTime * fadeSpeed);

        void Apply(float t)
        {
            if (source == null) return;
            bool open = openCount > 0;
            source.volume = Mathf.Lerp(source.volume, cueVolume * (open ? openVolume : closedVolume), t);
            muffle.cutoffFrequency = Mathf.Lerp(muffle.cutoffFrequency, open ? 22000f : closedMuffleHz, t);
        }

        void OnDestroy()
        {
            foreach (var w in windows) if (w != null) w.Toggled -= OnWindowToggled;
        }
    }
}
