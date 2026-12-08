using UnityEngine;
using YedinciGece.Controls;

namespace YedinciGece.Player
{
    /// <summary>Sağa-sola bakış gövdeyi, yukarı-aşağı bakış kamerayı döndürür.</summary>
    [RequireComponent(typeof(CameraMount), typeof(PlayerInputProvider))]
    public sealed class PlayerLook : MonoBehaviour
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
    }
}
