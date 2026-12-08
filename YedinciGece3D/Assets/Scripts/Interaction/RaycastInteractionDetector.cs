using System;
using UnityEngine;

namespace YedinciGece.Interaction
{
    /// <summary>
    /// Kameranın baktığı yöne ışın atar. Işın sadece içi görülebilen (açık) çekmece/dolapların içinden geçer;
    /// duvar, mobilya, kapalı çekmece gibi engellerde durur. Yoldaki etkileşimlilerden önceliği en yüksek olan,
    /// eşitse en yakın olan seçilir. Böylece açık çekmecenin içindeki ipucu seçilebilir,
    /// kapalı çekmecenin ya da duvarın arkasındaki seçilemez.
    /// </summary>
    public sealed class RaycastInteractionDetector : IInteractionDetector
    {
        readonly Transform origin;
        readonly float reach;
        readonly LayerMask mask;
        readonly RaycastHit[] hits = new RaycastHit[16];

        public RaycastInteractionDetector(Transform origin, float reach, LayerMask mask)
        {
            this.origin = origin;
            this.reach = reach;
            this.mask = mask;
        }

        public IInteractable Detect()
        {
            int count = Physics.RaycastNonAlloc(new Ray(origin.position, origin.forward), hits, reach, mask, QueryTriggerInteraction.Collide);
            Array.Sort(hits, 0, count, HitDistanceComparer.Instance);

            IInteractable best = null;
            int bestPriority = int.MinValue;

            for (int i = 0; i < count; i++)
            {
                var collider = hits[i].collider;
                if (collider.transform.IsChildOf(origin.root)) continue; // oyuncunun kendisi

                var candidate = collider.GetComponentInParent<IInteractable>();
                if (candidate == null)
                {
                    if (collider.isTrigger) continue; // görünmez alanlar engel sayılmaz
                    break;                            // duvar / mobilya: arkası görülmez
                }

                if (candidate.CanInteract)
                {
                    int priority = candidate is IPrioritizedInteractable p ? p.Priority : 0;
                    if (priority > bestPriority)
                    {
                        best = candidate;
                        bestPriority = priority;
                    }
                }

                // Kapalı çekmece gibi içi görülmeyen objeler bakışı durdurur.
                bool seeThrough = candidate is ISeeThroughInteractable s && s.IsSeeThrough;
                if (!seeThrough) break;
            }

            return best;
        }

        sealed class HitDistanceComparer : System.Collections.Generic.IComparer<RaycastHit>
        {
            public static readonly HitDistanceComparer Instance = new HitDistanceComparer();
            public int Compare(RaycastHit a, RaycastHit b) => a.distance.CompareTo(b.distance);
        }
    }
}
