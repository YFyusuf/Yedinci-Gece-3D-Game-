using UnityEngine;

namespace YedinciGece.Characters
{
    /// <summary>
    /// Bir objeyi altındaki zemine oturtur (oyun sırasında, collider'lara göre).
    /// Karakterler havada ya da tavanda kalmasın diye kullanılır.
    /// </summary>
    public static class GroundSnapper
    {
        static readonly RaycastHit[] Hits = new RaycastHit[16];

        /// <returns>Zemin bulunduysa true.</returns>
        public static bool Snap(Transform target, float maxDistance = 10f)
        {
            if (!TryGetBounds(target, out var bounds)) return false;

            var origin = bounds.center;
            int count = Physics.RaycastNonAlloc(origin, Vector3.down, Hits, maxDistance, ~0, QueryTriggerInteraction.Ignore);

            float best = float.MaxValue;
            float floorY = 0f;
            for (int i = 0; i < count; i++)
            {
                if (Hits[i].collider.transform.IsChildOf(target)) continue; // kendi collider'ı
                if (Hits[i].distance < best)
                {
                    best = Hits[i].distance;
                    floorY = Hits[i].point.y;
                }
            }

            if (best == float.MaxValue) return false;
            target.position += Vector3.up * (floorY - bounds.min.y);
            return true;
        }

        static bool TryGetBounds(Transform target, out Bounds bounds)
        {
            bounds = default;
            bool found = false;
            foreach (var r in target.GetComponentsInChildren<Renderer>())
            {
                if (!found) { bounds = r.bounds; found = true; }
                else bounds.Encapsulate(r.bounds);
            }
            return found;
        }
    }
}
