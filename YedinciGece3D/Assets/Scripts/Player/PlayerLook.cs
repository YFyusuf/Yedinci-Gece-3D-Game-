using UnityEngine;
using YedinciGece.Controls;

namespace YedinciGece.Player
{
    /// <summary>Bakışı koddan bir noktaya çevirir (örn. konuşmada karşıdakinin yüzüne).</summary>
    public interface ILookControl
    {
        void FaceTowards(Vector3 worldPoint);
    }

    /// <summary>Sağa-sola bakış gövdeyi, yukarı-aşağı bakış kamerayı döndürür.</summary>
    [RequireComponent(typeof(CameraMount), typeof(PlayerInputProvider))]
    public sealed class PlayerLook : MonoBehaviour, ILookControl
    {
        [SerializeField] float maxPitch = 80f;

        IInputService input;
        CameraMount mount;
        float pitch;

        void Awake()
        {
            input = GetComponent<IInputService>();
            mount = GetComponent<CameraMount>();
        }

        void Update()
        {
            Vector2 look = input.Movement.Look;
            transform.Rotate(0f, look.x, 0f);
            pitch = Mathf.Clamp(pitch - look.y, -maxPitch, maxPitch);
            mount.Camera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        public void FaceTowards(Vector3 worldPoint)
        {
            var eye = mount.Camera.transform.position;
            var flat = Vector3.ProjectOnPlane(worldPoint - eye, Vector3.up);
            if (flat.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.LookRotation(flat, Vector3.up);
            float height = worldPoint.y - eye.y;
            pitch = Mathf.Clamp(-Mathf.Atan2(height, flat.magnitude) * Mathf.Rad2Deg, -maxPitch, maxPitch);
            mount.Camera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
