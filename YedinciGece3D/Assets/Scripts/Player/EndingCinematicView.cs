using System;
using UnityEngine;
using YedinciGece.Audio;
using YedinciGece.Controls;

namespace YedinciGece.Player
{
    /// <summary>Son sahnenin geçtiği yer: Mert nereden yürümeye başlar, neyin üstüne çıkar.</summary>
    public readonly struct EndingStage
    {
        public readonly Vector3 Start;
        public readonly Vector3 Seat;
        public readonly float SeatHeight;
        /// <summary>Ekran karanlıkken sahneyi hazırlar (örn. sandalyeyi gösterir).</summary>
        public readonly Action Prepare;
        /// <summary>Çıkmadan önce yukarıda bakılacak nokta (örn. tavandaki ip); null ise yukarı bakılmaz.</summary>
        public readonly Func<Vector3?> LookUpPoint;

        public EndingStage(Vector3 start, Vector3 seat, float seatHeight, Action prepare, Func<Vector3?> lookUpPoint = null)
        {
            Start = start;
            Seat = seat;
            SeatHeight = seatHeight;
            Prepare = prepare;
            LookUpPoint = lookUpPoint;
        }
    }

    /// <summary>"Devam Et" sonunun görüntüsü; oyuncunun gözünden oynar.</summary>
    public interface IEndingCinematic
    {
        /// <param name="stage">Yürüyüşün başı ve çıkılacak yer. Yoksa (null) Mert olduğu yerde tek adım atar.</param>
        /// <param name="stepSound">Üstüne çıkarken duyulan gıcırtı.</param>
        /// <param name="finalSound">Ekran tamamen karardığında duyulan tek ses.</param>
        /// <param name="onCut">Ekran ilk kez tamamen karardığında (Elif'i kaldırmak için).</param>
        /// <param name="onDone">Ekran karardıktan ve sessizlik bittikten sonra.</param>
        void PlayLastStep(EndingStage? stage, SoundCue stepSound, SoundCue finalSound, Action onCut, Action onDone);
    }

    /// <summary>
    /// Kesme → Mert salonda, sandalyeye birkaç adım uzakta → kendiliğinden, ağır ağır sandalyeye yürür →
    /// bir an aşağı bakar → başını kaldırıp tavandaki ipe bakar, sonra tekrar sandalyeye → üstüne çıkar; tam o anda ekran kararmaya başlar → üstte dengesini bulur, kafa hafifçe sallanır →
    /// tamamen karanlık, tek ses, ani sessizlik. Hiçbir beden ya da yüz gösterilmez. Kamerayı her karenin sonunda yazar.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [RequireComponent(typeof(CameraMount), typeof(PlayerInputProvider), typeof(CharacterController))]
    public sealed class EndingCinematicView : MonoBehaviour, IEndingCinematic
    {
        enum Phase { Cut, Reveal, Walk, Pause, LookUp, Climb, OnTop, Black, Done }

        [Header("Kesme")]
        [SerializeField] float cutSeconds = 0.6f;
        [SerializeField] float holdBlackSeconds = 1f;
        [SerializeField] float revealSeconds = 1.6f;

        [Header("Yürüyüş")]
        [SerializeField] float walkSpeed = 0.55f;
        [Tooltip("Sandalyenin ne kadar önünde durur")]
        [SerializeField] float stopDistance = 0.45f;
        [SerializeField] float pauseSeconds = 1.2f;

        [Header("Yukarı bakış")]
        [SerializeField] float lookUpSeconds = 2.2f;
        [SerializeField] float holdUpSeconds = 2f;
        [SerializeField] float lookDownSeconds = 1.6f;

        [Header("Çıkış ve kararma")]
        [SerializeField] float climbSeconds = 1f;
        [SerializeField] float darkenSeconds = 3.5f;
        [SerializeField] float swayDegrees = 4f;
        [SerializeField] float silenceSeconds = 2f;

        CameraMount mount;
        IInputService input;
        CharacterController controller;
        AudioSource source;

        EndingStage? stage;
        SoundCue step, final;
        Action cut, done;
        Phase phase;
        float phaseTime, black, darkTime, bobPhase;
        bool darkening, finalPlayed;
        Vector3 climbFrom, climbTo;
        float upPitch, upYaw;

        void Awake()
        {
            mount = GetComponent<CameraMount>();
            input = GetComponent<IInputService>();
            controller = GetComponent<CharacterController>();
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = true;
        }

        public void PlayLastStep(EndingStage? endingStage, SoundCue stepSound, SoundCue finalSound, Action onCut, Action onDone)
        {
            stage = endingStage;
            step = stepSound;
            final = finalSound;
            cut = onCut;
            done = onDone;
            black = darkTime = 0f;
            darkening = finalPlayed = false;
            input.Block(this);
            Enter(Phase.Cut);
        }

        void Enter(Phase next)
        {
            phase = next;
            phaseTime = 0f;
        }

        void LateUpdate()
        {
            if (phase == Phase.Done || (phase == Phase.Cut && done == null && cut == null)) return;
            float dt = Time.deltaTime;
            phaseTime += dt;
            var cam = mount.Camera.transform;
            float eye = mount.EyeHeight;

            if (darkening)
            {
                darkTime += dt;
                black = Mathf.Clamp01(darkTime / darkenSeconds);
            }

            switch (phase)
            {
                case Phase.Cut:
                    black = Mathf.Clamp01(phaseTime / cutSeconds);
                    if (phaseTime >= cutSeconds + holdBlackSeconds) { SetUpScene(); Enter(Phase.Reveal); }
                    break;

                case Phase.Reveal:
                    black = 1f - Mathf.Clamp01(phaseTime / revealSeconds);
                    Pose(cam, eye, 0f, 0f, 6f, 0f, Breath(phaseTime));
                    if (phaseTime >= revealSeconds) Enter(stage.HasValue ? Phase.Walk : Phase.Pause);
                    break;

                case Phase.Walk:
                    if (WalkTowardsSeat(dt, cam, eye) || phaseTime > 15f) Enter(Phase.Pause);
                    break;

                case Phase.Pause:
                    // Bir an durur, aşağıya, sandalyeye bakar.
                    float look = Mathf.SmoothStep(6f, 22f, Mathf.Clamp01(phaseTime / pauseSeconds));
                    Pose(cam, eye, 0f, 0f, look, 0f, Breath(phaseTime));
                    if (phaseTime >= pauseSeconds)
                    {
                        if (TryAimUp()) Enter(Phase.LookUp);
                        else BeginClimb();
                    }
                    break;

                case Phase.LookUp:
                    // Yavaşça başını kaldırır, ipe bakakalır, sonra gözlerini tekrar sandalyeye indirir.
                    float rise = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(phaseTime / lookUpSeconds));
                    float fall = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((phaseTime - lookUpSeconds - holdUpSeconds) / lookDownSeconds));
                    float k = rise * (1f - fall);
                    Pose(cam, eye, 0f, 0f, Mathf.Lerp(22f, upPitch, k), 0f, Breath(phaseTime), upYaw * k);
                    if (phaseTime >= lookUpSeconds + holdUpSeconds + lookDownSeconds) BeginClimb();
                    break;

                case Phase.Climb:
                    float s = Mathf.Clamp01(phaseTime / climbSeconds);
                    float lift = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((s - 0.15f) / 0.85f));
                    float lean = Mathf.Sin(s * Mathf.PI); // ağırlık öne, sonra doğrulma
                    transform.position = Vector3.Lerp(climbFrom, climbTo, lift);
                    Pose(cam, eye, 0f, 0f, Mathf.Lerp(22f, 4f, s) + 12f * lean, 3f * lean, 0f);
                    if (s >= 1f) Enter(Phase.OnTop);
                    break;

                case Phase.OnTop:
                    // Dengesini bulur, sonra kafa hafifçe iki yana sallanır.
                    float wobble = Mathf.Sin(phaseTime * 9f) * Mathf.Exp(-phaseTime * 3f);
                    float sway = Mathf.Sin(phaseTime * 1.7f) * Mathf.Clamp01(phaseTime / 1f);
                    Pose(cam, eye, 0f, 0f, 4f + 2f * wobble, 2.5f * wobble + sway * swayDegrees * 0.4f, Breath(phaseTime), sway * swayDegrees);
                    if (black >= 1f) Enter(Phase.Black);
                    break;

                case Phase.Black:
                    black = 1f;
                    if (!finalPlayed)
                    {
                        finalPlayed = true;
                        final?.PlayOneShot(source);
                    }
                    if (phaseTime >= 1f) AudioListener.pause = true; // ani sessizlik
                    if (phaseTime >= 1f + silenceSeconds) Finish();
                    break;
            }
        }

        void SetUpScene()
        {
            cut?.Invoke();
            cut = null;
            if (!stage.HasValue) return;

            var st = stage.Value;
            st.Prepare?.Invoke();
            controller.enabled = false;
            transform.position = st.Start;
            var toSeat = Flat(st.Seat - st.Start);
            if (toSeat.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(toSeat, Vector3.up);
            controller.enabled = true;
        }

        // Ağır, kendiliğinden yürüyüş. Sandalyenin önüne gelince true.
        bool WalkTowardsSeat(float dt, Transform cam, float eye)
        {
            var st = stage.Value;
            var toSeat = Flat(st.Seat - transform.position);
            float remaining = toSeat.magnitude - stopDistance;

            if (toSeat.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toSeat, Vector3.up), dt * 3f);

            float ease = Mathf.Clamp01(phaseTime / 0.8f) * Mathf.Clamp01(remaining / 0.4f + 0.25f); // yavaş başlar, yavaşlayarak durur
            var move = toSeat.normalized * Mathf.Min(walkSpeed * ease * dt, Mathf.Max(0f, remaining));
            controller.Move(move + Vector3.down * 2f * dt);

            bobPhase += dt * 5.5f * ease;
            Pose(cam, eye, 0f, 0f, Mathf.Lerp(6f, 10f, Mathf.Clamp01(phaseTime / 3f)), Mathf.Sin(bobPhase * 0.5f) * 0.6f,
                 Mathf.Sin(bobPhase) * 0.02f * ease);
            return remaining <= 0.02f;
        }

        // İpe bakmak için gereken baş açısını hesaplar.
        bool TryAimUp()
        {
            if (!stage.HasValue || stage.Value.LookUpPoint == null) return false;
            var point = stage.Value.LookUpPoint();
            if (!point.HasValue) return false;

            var eyePos = transform.position + Vector3.up * mount.EyeHeight;
            var local = transform.InverseTransformDirection(point.Value - eyePos);
            float horizontal = new Vector2(local.x, local.z).magnitude;
            upPitch = Mathf.Clamp(-Mathf.Atan2(local.y, horizontal) * Mathf.Rad2Deg, -75f, -15f);
            upYaw = Mathf.Clamp(Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg, -30f, 30f);
            return true;
        }

        void BeginClimb()
        {
            step?.PlayOneShot(source);
            darkening = true; // ekran tam çıkarken kararmaya başlar
            var motor = GetComponent<PlayerMotor>();
            if (motor != null) motor.enabled = false; // gövdeyi artık bu sahne taşır
            controller.enabled = false;
            climbFrom = transform.position;
            if (stage.HasValue)
            {
                var st = stage.Value;
                climbTo = new Vector3(st.Seat.x, st.Seat.y + st.SeatHeight, st.Seat.z);
            }
            else
            {
                climbTo = transform.position + transform.forward * 0.15f + Vector3.up * 0.45f;
            }
            Enter(Phase.Climb);
        }

        void Finish()
        {
            Enter(Phase.Done);
            input.Unblock(this);
            var finished = done;
            done = null;
            finished?.Invoke();
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        static float Breath(float t) => Mathf.Sin(t * 1.6f) * 0.006f;

        static void Pose(Transform cam, float eye, float up, float forward, float pitch, float roll, float bob, float yaw = 0f)
        {
            cam.localPosition = new Vector3(0f, eye + up + bob, forward);
            cam.localRotation = Quaternion.Euler(pitch, yaw, roll);
        }

        void OnGUI()
        {
            if (black <= 0f) return;
            GUI.depth = -5; // HUD'un üstünde, anlatım yazılarının altında
            var previous = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, black);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = previous;
        }

        void OnDisable()
        {
            if (phase != Phase.Done && done != null) input?.Unblock(this);
        }
    }
}
