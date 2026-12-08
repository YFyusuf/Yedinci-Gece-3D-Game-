using System;
using UnityEngine;
using YedinciGece.Audio;
using YedinciGece.Player;

namespace YedinciGece.House
{
    /// <summary>
    /// Ev bozulması: evin içinde yağmur yağar, zemin ıslandıkça kayganlaşır (5. bölüm).
    /// Oyuncu hızlanınca kolay duramaz; ipucuna giderken kayıp geçebilir.
    /// Yağmur sesi de boğukluğunu kaybeder: sanki tavan yok.
    /// </summary>
    public sealed class IndoorRainBreakdown : MonoBehaviour, IHouseBreakdown
    {
        [Tooltip("Zeminin en kaygan hâli (1 = normal, 0 = buz)")]
        [Range(0f, 1f)] [SerializeField] float wettestTraction = 0.12f;
        [Tooltip("Sürenin ne kadarında zemin en kaygan hâline gelsin (0-1)")]
        [Range(0.05f, 1f)] [SerializeField] float soakPortion = 0.4f;
        [SerializeField] float dropsPerSecond = 900f;

        IPlayerTraction player;
        Transform viewer;
        RainAmbience rain;
        ParticleSystem drops;
        float startTime, endTime;

        public bool IsActive { get; private set; }
        public float Duration { get; private set; }
        public float Remaining => IsActive ? Mathf.Max(0f, endTime - Time.time) : 0f;
        public event Action Finished;

        public void Construct(IPlayerTraction traction, Transform camera, RainAmbience rainAmbience)
        {
            player = traction;
            viewer = camera;
            rain = rainAmbience;
        }

        public void Begin(float seconds)
        {
            Duration = seconds;
            startTime = Time.time;
            endTime = startTime + seconds;
            IsActive = true;

            if (drops == null && viewer != null) drops = IndoorRainParticles.Create(viewer);
            if (drops != null)
            {
                var emission = drops.emission;
                emission.rateOverTime = dropsPerSecond;
                drops.Play();
            }
            if (rain != null) rain.SetForcedOpen(true);
        }

        public void Stop()
        {
            if (!IsActive) return;
            IsActive = false;
            Dry();
        }

        public void Restore()
        {
            IsActive = false;
            Dry();
        }

        void Update()
        {
            if (!IsActive) return;
            float now = Time.time;

            if (now >= endTime)
            {
                IsActive = false;
                Dry();
                Finished?.Invoke();
                return;
            }

            float wet = Mathf.Clamp01((now - startTime) / (Duration * soakPortion));
            player?.SetTraction(Mathf.Lerp(1f, wettestTraction, wet));
        }

        void Dry()
        {
            player?.SetTraction(1f);
            if (drops != null) drops.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            if (rain != null) rain.SetForcedOpen(false);
        }
    }

    /// <summary>Kameranın etrafında yağan, kodla kurulan basit yağmur damlaları.</summary>
    static class IndoorRainParticles
    {
        public static ParticleSystem Create(Transform viewer)
        {
            var go = new GameObject("İç Yağmur");
            go.transform.SetParent(viewer, false);
            go.transform.localPosition = new Vector3(0f, 2.2f, 1.5f);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // aşağı doğru

            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.startLifetime = 0.9f;
            main.startSpeed = 9f;
            main.startSize = 0.025f;
            main.startColor = new Color(0.7f, 0.78f, 0.9f, 0.35f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 3000;

            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(7f, 7f, 0.1f);

            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Stretch;
            renderer.lengthScale = 6f;
            renderer.velocityScale = 0.02f;
            var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader != null) renderer.sharedMaterial = new Material(shader) { color = new Color(0.75f, 0.82f, 0.95f, 0.35f) };

            return ps;
        }
    }
}
