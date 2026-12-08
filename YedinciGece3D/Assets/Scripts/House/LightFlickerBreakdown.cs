using System;
using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.House
{
    /// <summary>
    /// Ev bozulması: evdeki lambalar titreyip sönmeye başlar. Süre dolunca ev loş kalır.
    /// Güneş gibi yönlü ışıklara dokunmaz.
    /// </summary>
    public sealed class LightFlickerBreakdown : MonoBehaviour, IHouseBreakdown
    {
        [Tooltip("Titreme hızı")]
        [SerializeField] float flickerSpeed = 7f;
        [Tooltip("Titrerken ışığın tamamen söndüğü anların oranı (0-1)")]
        [Range(0f, 1f)] [SerializeField] float blackoutChance = 0.35f;
        [Tooltip("Bozulma bitince ışıkların kalacağı parlaklık oranı")]
        [Range(0f, 1f)] [SerializeField] float dimmedLevel = 0.3f;

        readonly List<(Light light, float baseIntensity, float seed)> lights = new List<(Light, float, float)>();
        float endTime;

        public bool IsActive { get; private set; }
        public float Duration { get; private set; }
        public float Remaining => IsActive ? Mathf.Max(0f, endTime - Time.time) : 0f;
        public event Action Finished;

        public void Begin(float seconds)
        {
            CaptureLights();
            Duration = seconds;
            endTime = Time.time + seconds;
            IsActive = true;
        }

        public void Stop()
        {
            if (!IsActive) return;
            IsActive = false;
            SetLevel(dimmedLevel);
        }

        public void Restore()
        {
            IsActive = false;
            SetLevel(1f);
        }

        void Update()
        {
            if (!IsActive) return;

            if (Time.time >= endTime)
            {
                IsActive = false;
                SetLevel(dimmedLevel);
                Finished?.Invoke();
                return;
            }

            foreach (var (light, baseIntensity, seed) in lights)
            {
                if (light == null) continue;
                float n = Mathf.PerlinNoise(seed, Time.time * flickerSpeed);
                light.intensity = n < blackoutChance ? 0f : baseIntensity * n;
            }
        }

        void CaptureLights()
        {
            if (lights.Count > 0) return;
            foreach (var light in FindObjectsByType<Light>(FindObjectsInactive.Exclude))
            {
                if (light.type == LightType.Directional) continue;
                lights.Add((light, light.intensity, UnityEngine.Random.value * 100f));
            }
        }

        void SetLevel(float level)
        {
            foreach (var (light, baseIntensity, _) in lights)
                if (light != null) light.intensity = baseIntensity * level;
        }
    }
}
