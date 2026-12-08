using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Audio;

namespace YedinciGece.House
{
    /// <summary>
    /// Ev bozulması: duvarlar yer yer silinir, arkasından gece ve yağmur görünür; ev "dağılır" (6. bölüm).
    /// Başta tek tük, kısa süreli; süre ilerledikçe daha çok duvar, daha uzun süre kaybolur.
    /// Süre dolunca silinen duvarların bir kısmı geri gelmez. Duvarların sadece görüntüsü kaybolur, içinden geçilmez.
    /// </summary>
    public sealed class WallsDissolveBreakdown : MonoBehaviour, IHouseBreakdown
    {
        [Tooltip("Bu adla başlayan objeler duvar sayılır")]
        [SerializeField] string[] wallPrefixes = { "Int_Apt_01_Wall", "Ext_Apt_01_Wall" };
        [Tooltip("Başta ve sonda saniyede kaç duvar silinsin")]
        [SerializeField] Vector2 vanishesPerSecond = new Vector2(0.6f, 3f);
        [Tooltip("Bir duvarın kayıp kalma süresi, başta ve sonda (saniye)")]
        [SerializeField] Vector2 goneSeconds = new Vector2(0.25f, 2.5f);
        [Tooltip("Süre dolunca kayıp kalacak duvar oranı")]
        [Range(0f, 1f)] [SerializeField] float lostAtEnd = 0.3f;

        readonly List<Renderer> walls = new List<Renderer>();
        readonly Dictionary<Renderer, float> gone = new Dictionary<Renderer, float>();
        readonly List<Renderer> returning = new List<Renderer>();
        ThunderStorm storm;
        float startTime, endTime, budget, nextThunder;

        public bool IsActive { get; private set; }
        public float Duration { get; private set; }
        public float Remaining => IsActive ? Mathf.Max(0f, endTime - Time.time) : 0f;
        public event Action Finished;

        public void Construct(ThunderStorm thunder) => storm = thunder;

        public void Begin(float seconds)
        {
            CollectWalls();
            if (walls.Count == 0)
            {
                Debug.LogWarning("[WallsDissolveBreakdown] Duvar bulunamadı.");
                return;
            }

            Duration = seconds;
            startTime = Time.time;
            endTime = startTime + seconds;
            budget = 0f;
            nextThunder = startTime + 2f;
            IsActive = true;
        }

        public void Stop()
        {
            if (!IsActive) return;
            IsActive = false;
            ShowAll();
        }

        public void Restore()
        {
            IsActive = false;
            ShowAll();
        }

        void Update()
        {
            if (!IsActive) return;
            float now = Time.time;

            if (now >= endTime)
            {
                IsActive = false;
                LeaveRuins();
                Finished?.Invoke();
                return;
            }

            float progress = Mathf.Clamp01((now - startTime) / Duration);
            budget += Mathf.Lerp(vanishesPerSecond.x, vanishesPerSecond.y, progress) * Time.deltaTime;
            while (budget >= 1f)
            {
                budget -= 1f;
                Vanish(now + Mathf.Lerp(goneSeconds.x, goneSeconds.y, progress) * UnityEngine.Random.Range(0.6f, 1.4f));
            }

            returning.Clear();
            foreach (var pair in gone)
                if (now >= pair.Value) returning.Add(pair.Key);
            foreach (var wall in returning)
            {
                gone.Remove(wall);
                if (wall != null) wall.enabled = true;
            }
        }

        void Vanish(float until)
        {
            var wall = walls[UnityEngine.Random.Range(0, walls.Count)];
            if (wall == null || gone.ContainsKey(wall)) return;
            wall.enabled = false;
            gone[wall] = until;

            // Arada bir şimşek: silinen duvarın ardındaki gece aydınlansın.
            if (storm != null && Time.time >= nextThunder)
            {
                storm.Strike();
                nextThunder = Time.time + UnityEngine.Random.Range(5f, 9f);
            }
        }

        void LeaveRuins()
        {
            ShowAll();
            int count = Mathf.RoundToInt(walls.Count * lostAtEnd);
            for (int i = 0; i < count; i++)
            {
                var wall = walls[UnityEngine.Random.Range(0, walls.Count)];
                if (wall != null) wall.enabled = false;
            }
        }

        void ShowAll()
        {
            foreach (var wall in walls) if (wall != null) wall.enabled = true;
            gone.Clear();
        }

        void CollectWalls()
        {
            walls.Clear();
            foreach (var r in FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude))
                if (IsWall(r.transform)) walls.Add(r);
        }

        bool IsWall(Transform t)
        {
            // Duvar parçası kendisi ya da üst objesi olabilir (prefab içindeki alt mesh'ler).
            for (int depth = 0; t != null && depth < 3; depth++, t = t.parent)
                foreach (var prefix in wallPrefixes)
                    if (t.name.StartsWith(prefix, StringComparison.Ordinal)) return true;
            return false;
        }
    }
}
