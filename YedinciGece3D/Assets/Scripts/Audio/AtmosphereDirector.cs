using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Interaction;
using YedinciGece.Player;

namespace YedinciGece.Audio
{
    /// <summary>
    /// Evin ses atmosferini kurar (composition root): yağmur, şimşek, saat, kapı/çekmece sesleri, adım sesleri.
    /// Parçaları sahnede bulur ve <see cref="SoundLibrary"/>'deki seslerle bağlar.
    ///
    /// Kurulum: menüden "Yedinci Gece → Ses → Geçici sesleri üret ve sahneye kur" yeterli.
    /// </summary>
    public sealed class AtmosphereDirector : MonoBehaviour
    {
        [SerializeField] SoundLibrary library;
        [Tooltip("Tik-tak sesinin geleceği yer. Boşsa adında 'clock' ya da 'saat' geçen obje aranır.")]
        [SerializeField] Transform clock;
        [Tooltip("Yağmuru açan pencerelerin etkileşim adı")]
        [SerializeField] string windowName = "Pencere";

        void Start()
        {
            if (library == null)
            {
                Debug.LogError("[AtmosphereDirector] Library boş. Menüden 'Yedinci Gece → Ses → Geçici sesleri üret ve sahneye kur' çalıştır.", this);
                enabled = false;
                return;
            }

            var toggles = FindObjectsByType<ToggleAnimatorInteractable>(FindObjectsInactive.Include);
            BindToggles(toggles);
            StartRain(toggles);
            StartStorm();
            StartClock();
            BindFootsteps();
        }

        void BindToggles(IEnumerable<ToggleAnimatorInteractable> toggles)
        {
            foreach (var toggle in toggles)
            {
                if (!library.TryGetToggleSounds(toggle.ObjectName, out var sounds)) continue;
                var emitter = toggle.GetComponent<ToggleSoundEmitter>();
                if (emitter == null) emitter = toggle.gameObject.AddComponent<ToggleSoundEmitter>();
                emitter.Construct(toggle, sounds);
            }
        }

        void StartRain(IEnumerable<ToggleAnimatorInteractable> toggles)
        {
            if (library.Rain == null || !library.Rain.HasClips) return;
            var windows = new List<ToggleAnimatorInteractable>();
            foreach (var t in toggles)
                if (t.ObjectName == windowName) windows.Add(t);
            Child<RainAmbience>("Yağmur").Construct(library.Rain, windows);
        }

        void StartStorm()
        {
            if (library.Thunder == null || !library.Thunder.HasClips) return;
            Light sky = null;
            foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Exclude))
                if (l.type == LightType.Directional) { sky = l; break; }
            Child<ThunderStorm>("Fırtına").Construct(sky, library.Thunder);
        }

        void StartClock()
        {
            if (library.ClockTick == null || !library.ClockTick.HasClips) return;
            if (clock == null) clock = FindClock();
            if (clock == null) return;
            var ticker = clock.GetComponent<ClockTicker>();
            if (ticker == null) ticker = clock.gameObject.AddComponent<ClockTicker>();
            ticker.Construct(library.ClockTick);
        }

        void BindFootsteps()
        {
            if (library.Footstep == null || !library.Footstep.HasClips) return;
            var motor = FindAnyObjectByType<PlayerMotor>();
            if (motor == null) return;
            var steps = motor.GetComponent<FootstepEmitter>();
            if (steps == null) steps = motor.gameObject.AddComponent<FootstepEmitter>();
            steps.Construct(motor, library.Footstep);
        }

        static Transform FindClock()
        {
            foreach (var t in FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
            {
                string n = t.name.ToLowerInvariant();
                if (n.Contains("clock") || n.Contains("saat")) return t;
            }
            return null;
        }

        T Child<T>(string childName) where T : Component
        {
            var existing = GetComponentInChildren<T>();
            if (existing != null) return existing;
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            return go.AddComponent<T>();
        }
    }
}
