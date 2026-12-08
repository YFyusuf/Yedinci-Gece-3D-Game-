using System;
using UnityEngine;
using YedinciGece.Controls;

namespace YedinciGece.Player
{
    /// <summary>Oyuncuyu bir yere oturtup bir şeye baktırır, sonra kaldırır (ara sahneler için).</summary>
    public interface ISitDown
    {
        void SitAt(Vector3 seat, float eyeHeight, Vector3 lookAt, Action onSeated);
        void StandUp(Action onStood);
    }

    /// <summary>
    /// Yavaşça çöküp oturur, başını eğip baktığı şeyi inceler; kalkınca kontrol oyuncuya döner.
    /// Oturduğu sürece hareket kilitli; kamerayı her karenin sonunda yazar.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [RequireComponent(typeof(CameraMount), typeof(PlayerInputProvider), typeof(CharacterController))]
    public sealed class SitDownView : MonoBehaviour, ISitDown
    {
        enum Phase { Idle, Lower, Seated, Rise }

        [SerializeField] float lowerSeconds = 1.6f;
        [SerializeField] float riseSeconds = 1.3f;
        [Tooltip("Otururken bakışın sağa sola hafifçe gezinmesi (derece)")]
        [SerializeField] float driftDegrees = 1.5f;

        CameraMount mount;
        IInputService input;
        CharacterController controller;
        PlayerMotor motor;
        ILookControl look;

        Phase phase;
        float time, seatEye, startPitch;
        Vector3 fromPos, toPos, target;
        Quaternion fromRot, toRot;
        Action callback;

        void Awake()
        {
            mount = GetComponent<CameraMount>();
            input = GetComponent<IInputService>();
            controller = GetComponent<CharacterController>();
            motor = GetComponent<PlayerMotor>();
            look = GetComponent<ILookControl>();
        }

        public void SitAt(Vector3 seat, float eyeHeight, Vector3 lookAt, Action onSeated)
        {
            input.Block(this);
            if (motor != null) motor.enabled = false;
            controller.enabled = false;

            target = lookAt;
            seatEye = eyeHeight;
            fromPos = transform.position;
            toPos = new Vector3(seat.x, transform.position.y, seat.z);
            fromRot = transform.rotation;
            var flat = lookAt - toPos;
            flat.y = 0f;
            toRot = flat.sqrMagnitude > 0.001f ? Quaternion.LookRotation(flat, Vector3.up) : transform.rotation;
            startPitch = NormalizedPitch(mount.Camera.transform.localEulerAngles.x);
            callback = onSeated;
            Enter(Phase.Lower);
        }

        public void StandUp(Action onStood)
        {
            callback = onStood;
            Enter(Phase.Rise);
        }

        void Enter(Phase next)
        {
            phase = next;
            time = 0f;
        }

        void LateUpdate()
        {
            if (phase == Phase.Idle) return;
            time += Time.deltaTime;
            var cam = mount.Camera.transform;
            float eye = mount.EyeHeight;
            float downPitch = PitchTo(target, seatEye);

            switch (phase)
            {
                case Phase.Lower:
                    float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / lowerSeconds));
                    transform.position = Vector3.Lerp(fromPos, toPos, s);
                    transform.rotation = Quaternion.Slerp(fromRot, toRot, s);
                    cam.localPosition = new Vector3(0f, Mathf.Lerp(eye, seatEye, s), 0f);
                    cam.localRotation = Quaternion.Euler(Mathf.Lerp(startPitch, downPitch, s), 0f, 0f);
                    if (time >= lowerSeconds) Done(Phase.Seated);
                    break;

                case Phase.Seated:
                    float breath = Mathf.Sin(time * 1.4f) * 0.008f;
                    float drift = Mathf.Sin(time * 0.35f) * driftDegrees;
                    cam.localPosition = new Vector3(0f, seatEye + breath, 0f);
                    cam.localRotation = Quaternion.Euler(downPitch + Mathf.Sin(time * 0.5f) * 1f, drift, 0f);
                    break;

                case Phase.Rise:
                    float r = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(time / riseSeconds));
                    cam.localPosition = new Vector3(0f, Mathf.Lerp(seatEye, eye, r), 0f);
                    cam.localRotation = Quaternion.Euler(Mathf.Lerp(downPitch, 5f, r), 0f, 0f);
                    if (time >= riseSeconds) FinishRise();
                    break;
            }
        }

        void Done(Phase next)
        {
            Enter(next);
            var finished = callback;
            callback = null;
            finished?.Invoke();
        }

        void FinishRise()
        {
            controller.enabled = true;
            if (motor != null) motor.enabled = true;
            mount.Camera.transform.localPosition = new Vector3(0f, mount.EyeHeight, 0f);
            // Bakış kontrolü kaldığı yerden devam etsin (ileriye, hafif aşağı).
            look?.FaceTowards(transform.position + transform.forward * 5f + Vector3.up * (mount.EyeHeight - 0.4f));
            input.Unblock(this);
            Done(Phase.Idle);
        }

        float PitchTo(Vector3 point, float eyeHeight)
        {
            var eyePos = toPos + Vector3.up * eyeHeight;
            var d = point - eyePos;
            float flat = new Vector2(d.x, d.z).magnitude;
            return Mathf.Clamp(-Mathf.Atan2(d.y, flat) * Mathf.Rad2Deg, -10f, 75f);
        }

        static float NormalizedPitch(float x) => x > 180f ? x - 360f : x;

        void OnDisable()
        {
            if (phase != Phase.Idle) input?.Unblock(this);
        }
    }
}
