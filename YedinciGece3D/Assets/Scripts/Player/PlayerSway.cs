using UnityEngine;

namespace YedinciGece.Player
{
    /// <summary>Oyuncuyu dışarıdan sallar/kaydırır (örn. yamulan zemin). Kaynağı ne olursa olsun aynı arayüz.</summary>
    public interface IPlayerSway
    {
        /// <summary>
        /// İstenen kayma (dünya yönünde, m/sn) ve eğilme açısı. Sıfır verilince yumuşakça normale döner.
        /// Kamera kayılan yöne doğru yatar.
        /// </summary>
        void SetSway(Vector3 drift, float tiltDegrees);
    }

    /// <summary>
    /// Zemin kayarken oyuncuyu yana sürükler ve kamerayı o yöne yatırır.
    /// Bakış her karede kamerayı yazdığı için yatma karenin sonunda üstüne eklenir (birikmez).
    /// Ölüm kamerası (sıra 1000) bundan sonra çalışır, ona karışmaz.
    /// </summary>
    [DefaultExecutionOrder(900)]
    [RequireComponent(typeof(CharacterController), typeof(CameraMount))]
    public sealed class PlayerSway : MonoBehaviour, IPlayerSway
    {
        [Tooltip("Hedef kaymaya ne kadar çabuk geçsin")]
        [SerializeField] float response = 4f;

        CharacterController controller;
        CameraMount mount;
        Vector3 targetDrift, drift;
        float targetTilt, tilt;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            mount = GetComponent<CameraMount>();
        }

        public void SetSway(Vector3 worldDrift, float tiltDegrees)
        {
            targetDrift = new Vector3(worldDrift.x, 0f, worldDrift.z);
            targetTilt = tiltDegrees;
        }

        void Update()
        {
            float k = 1f - Mathf.Exp(-response * Time.deltaTime);
            drift = Vector3.Lerp(drift, targetDrift, k);
            tilt = Mathf.Lerp(tilt, targetTilt, k);

            if (drift.sqrMagnitude > 0.0001f && controller.enabled)
                controller.Move(drift * Time.deltaTime);
        }

        void LateUpdate()
        {
            if (Mathf.Abs(tilt) < 0.01f || drift.sqrMagnitude < 0.0001f) return;

            // Kayılan yön sağdaysa sağa, ileri/geriyse öne/arkaya yat.
            var dir = drift.normalized;
            float side = Vector3.Dot(dir, transform.right);
            float front = Vector3.Dot(dir, transform.forward);
            var cam = mount.Camera.transform;
            cam.localRotation *= Quaternion.Euler(front * tilt * 0.4f, 0f, -side * tilt);
        }
    }
}
