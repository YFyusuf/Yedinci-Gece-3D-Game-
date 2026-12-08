using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.House
{
    /// <summary>
    /// Ev bozulması: odaların kapıları tek tek kendi kendine kapanıp kilitlenir (4. bölüm).
    /// Oyuncu hangi odaya önce gideceğini seçmek zorunda; geç kaldığı odadaki ipucu bu gece kaybolur.
    /// Süre bitince (ya da bütün ipuçları bulununca) kilitler açılır; oyuncu bir odada mahsur kalmaz.
    /// </summary>
    public sealed class DoorLockBreakdown : MonoBehaviour, IHouseBreakdown
    {
        [Tooltip("Açılır-kapanır objelerden hangileri kapı sayılır (Inspector'daki ad)")]
        [SerializeField] string doorName = "Kapı";
        [SerializeField] string lockedMessage = "Kapı kendi kendine kilitlendi. Açılmıyor.";

        readonly List<ToggleAnimatorInteractable> order = new List<ToggleAnimatorInteractable>();
        readonly List<ToggleAnimatorInteractable> lockedByUs = new List<ToggleAnimatorInteractable>();
        float startTime, endTime, interval;
        int nextIndex;

        public bool IsActive { get; private set; }
        public float Duration { get; private set; }
        public float Remaining => IsActive ? Mathf.Max(0f, endTime - Time.time) : 0f;
        public event Action Finished;

        /// <summary>Her kapı kilitlendiğinde (oyuncuya haber vermek için).</summary>
        public event Action<ToggleAnimatorInteractable> DoorLocked;

        public void Begin(float seconds)
        {
            CollectDoors();
            if (order.Count == 0)
            {
                Debug.LogWarning("[DoorLockBreakdown] Kilitlenecek kapı bulunamadı.");
                return;
            }

            Duration = seconds;
            startTime = Time.time;
            endTime = startTime + seconds;
            // Son kapı süre bitmeden biraz önce kilitlensin.
            interval = seconds / (order.Count + 0.5f);
            nextIndex = 0;
            IsActive = true;
        }

        public void Stop()
        {
            if (!IsActive) return;
            IsActive = false;
            UnlockAll();
        }

        public void Restore()
        {
            IsActive = false;
            UnlockAll();
        }

        void Update()
        {
            if (!IsActive) return;
            float now = Time.time;

            while (nextIndex < order.Count && now >= startTime + interval * (nextIndex + 1))
                LockNext();

            if (now >= endTime)
            {
                IsActive = false;
                UnlockAll();
                Finished?.Invoke();
            }
        }

        void LockNext()
        {
            var door = order[nextIndex++];
            if (door == null) return;
            door.SetOpen(false);
            door.SetLocked(true, lockedMessage);
            lockedByUs.Add(door);
            DoorLocked?.Invoke(door);
        }

        void CollectDoors()
        {
            order.Clear();
            foreach (var t in FindObjectsByType<ToggleAnimatorInteractable>(FindObjectsInactive.Exclude))
                if (t.ObjectName == doorName && !t.IsLocked) order.Add(t);

            // Her gece farklı sıra: oyuncu ezberleyemesin.
            for (int i = order.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }
        }

        void UnlockAll()
        {
            foreach (var door in lockedByUs) if (door != null) door.SetLocked(false);
            lockedByUs.Clear();
        }
    }
}
