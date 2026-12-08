using UnityEngine;

namespace YedinciGece.Player
{
    /// <summary>Yürürken kameranın hafifçe inip kalkması.</summary>
    [RequireComponent(typeof(CameraMount), typeof(PlayerMotor))]
    public sealed class HeadBob : MonoBehaviour
    {
        [SerializeField] float amount = 0.035f;
        [SerializeField] float frequency = 9f;
        [SerializeField] float sprintMultiplier = 1.4f;
        [SerializeField] float returnSpeed = 8f;

        CameraMount mount;
        PlayerMotor motor;
        float phase;

        void Awake()
        {
            mount = GetComponent<CameraMount>();
            motor = GetComponent<PlayerMotor>();
        }

        void LateUpdate()
        {
            var cam = mount.Camera.transform;
            float y;

            if (motor.MoveAmount > 0.1f && motor.IsGrounded)
            {
                phase += Time.deltaTime * frequency * (motor.IsSprinting ? sprintMultiplier : 1f);
                y = mount.EyeHeight + Mathf.Sin(phase) * amount * motor.MoveAmount;
            }
            else
            {
                phase = 0f;
                y = Mathf.Lerp(cam.localPosition.y, mount.EyeHeight, Time.deltaTime * returnSpeed);
            }

            cam.localPosition = new Vector3(0f, y, 0f);
        }
    }
}
