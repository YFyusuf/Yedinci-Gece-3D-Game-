using UnityEngine;

namespace YedinciGece.Characters
{
    /// <summary>Karakteri yavaşça bir hedefe döndürür (sadece yatayda; eğilmez).</summary>
    public sealed class FaceTarget : MonoBehaviour
    {
        [SerializeField] float degreesPerSecond = 220f;

        Transform target;

        public void Look(Transform newTarget) => target = newTarget;

        public void Stop() => target = null;

        void Update()
        {
            if (target == null) return;
            var direction = target.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f) return;

            var goal = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, degreesPerSecond * Time.deltaTime);
        }
    }
}
