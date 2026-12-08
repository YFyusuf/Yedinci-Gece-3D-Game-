using System;
using UnityEngine;
using YedinciGece.Player;

namespace YedinciGece.House
{
    /// <summary>
    /// Ev bozulması: zemin yamuluyor ve kayıyor (3. bölüm: koridor).
    /// Dalgalar hâlinde gelir: sakin an → zemin bir yöne yatar, oyuncu o yöne kayar → yine sakin.
    /// Oyuncu ilerlemek için sakin anı beklemeyi öğrenir.
    /// </summary>
    public sealed class FloorSwayBreakdown : MonoBehaviour, IHouseBreakdown
    {
        [Tooltip("İki dalga arasındaki sakin süre")]
        [SerializeField] float calmSeconds = 2.2f;
        [Tooltip("Bir dalganın süresi")]
        [SerializeField] float waveSeconds = 2.6f;
        [Tooltip("Dalganın en güçlü anında kayma hızı (m/sn). Yürüme hızı 2.")]
        [SerializeField] float maxDrift = 1.6f;
        [Tooltip("Dalganın en güçlü anında kameranın yatma açısı")]
        [SerializeField] float maxTilt = 9f;
        [Tooltip("Süre ilerledikçe dalgalar bu kata kadar güçlenir")]
        [SerializeField] float endStrength = 1.4f;

        IPlayerSway player;
        float startTime, endTime;
        int waveIndex = -1;
        Vector3 waveDirection;

        public bool IsActive { get; private set; }
        public float Duration { get; private set; }
        public float Remaining => IsActive ? Mathf.Max(0f, endTime - Time.time) : 0f;
        public event Action Finished;

        public void Construct(IPlayerSway target) => player = target;

        public void Begin(float seconds)
        {
            if (player == null)
            {
                Debug.LogWarning("[FloorSwayBreakdown] Sallanacak oyuncu yok.");
                return;
            }

            Duration = seconds;
            // İlk dalga hemen değil, kısa bir sakinlikten sonra gelsin.
            startTime = Time.time - calmSeconds * 0.5f;
            endTime = Time.time + seconds;
            waveIndex = -1;
            IsActive = true;
        }

        public void Stop()
        {
            if (!IsActive) return;
            IsActive = false;
            player?.SetSway(Vector3.zero, 0f);
        }

        public void Restore()
        {
            IsActive = false;
            player?.SetSway(Vector3.zero, 0f);
        }

        void Update()
        {
            if (!IsActive) return;
            float now = Time.time;

            if (now >= endTime)
            {
                IsActive = false;
                player.SetSway(Vector3.zero, 0f);
                Finished?.Invoke();
                return;
            }

            float cycle = calmSeconds + waveSeconds;
            float elapsed = now - startTime;
            int index = Mathf.FloorToInt(elapsed / cycle);
            float inCycle = elapsed - index * cycle;

            if (inCycle < calmSeconds)
            {
                player.SetSway(Vector3.zero, 0f);
                return;
            }

            if (index != waveIndex) // yeni dalga: zemin başka bir yöne yatar
            {
                waveIndex = index;
                var d = UnityEngine.Random.insideUnitCircle.normalized;
                waveDirection = new Vector3(d.x, 0f, d.y);
            }

            float progress = Mathf.Clamp01((now - (endTime - Duration)) / Duration);
            float strength = Mathf.Lerp(1f, endStrength, progress);
            float wave = Mathf.Sin(Mathf.PI * (inCycle - calmSeconds) / waveSeconds); // 0 → 1 → 0
            player.SetSway(waveDirection * (maxDrift * strength * wave), maxTilt * strength * wave);
        }
    }
}
