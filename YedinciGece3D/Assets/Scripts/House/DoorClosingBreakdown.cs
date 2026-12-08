using System;
using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.House
{
    /// <summary>
    /// Ev bozulması: bir kapı kendi kendine, yavaş yavaş kapanır (2. bölüm: banyo kapısı).
    /// Kapanırken tutulamaz; içerideki ipucunu kapı kapanmadan almak gerekir.
    /// Kapı kapanınca süre biter; oyuncu içeride kalmasın diye kilit hemen açılır.
    /// </summary>
    public sealed class DoorClosingBreakdown : MonoBehaviour, IHouseBreakdown
    {
        [Tooltip("Kapı kapalıysa önce bu sürede açılır")]
        [SerializeField] float openSeconds = 0.8f;
        [SerializeField] string resistMessage = "Kapı kendi kendine kapanıyor. Tutamıyorsun.";

        ToggleAnimatorInteractable door;
        float startTime, endTime, closeStart;

        public bool IsActive { get; private set; }
        public float Duration { get; private set; }
        public float Remaining => IsActive ? Mathf.Max(0f, endTime - Time.time) : 0f;
        public event Action Finished;

        public void Construct(ToggleAnimatorInteractable target) => door = target;

        public void Begin(float seconds)
        {
            if (door == null)
            {
                Debug.LogWarning("[DoorClosingBreakdown] Kapanacak kapı yok. 'Seçili kapıyı kapanan kapı yap' menüsünü kullan.");
                return;
            }

            Duration = seconds;
            startTime = Time.time;
            endTime = startTime + seconds;
            closeStart = door.IsOpen ? startTime : startTime + openSeconds;
            door.SetLocked(true, resistMessage);
            IsActive = true;
            Debug.Log($"[Kapı] '{door.name}' {seconds:0} saniyede kapanmaya başladı.", door);
        }

        public void Stop()
        {
            if (!IsActive) return;
            IsActive = false;
            door.SetLocked(false);
            door.ReleaseHold(notify: false); // kaldığı yerden kendi kapanır
        }

        public void Restore()
        {
            IsActive = false;
            if (door == null) return;
            door.SetLocked(false);
            door.ReleaseHold(notify: false);
        }

        void Update()
        {
            if (!IsActive) return;
            float now = Time.time;

            if (now < closeStart)
            {
                door.Hold(opening: true, (now - startTime) / openSeconds);
                return;
            }

            if (now >= endTime)
            {
                IsActive = false;
                door.Hold(opening: false, 1f);
                door.ReleaseHold(notify: true); // kapanma sesi
                door.SetLocked(false);
                Finished?.Invoke();
                return;
            }

            // Başta yavaş, sona doğru hızlanarak kapanır: son saniyelerde gerilim artar.
            float t = Mathf.Clamp01((now - closeStart) / (endTime - closeStart));
            door.Hold(opening: false, t * t);
        }
    }
}
