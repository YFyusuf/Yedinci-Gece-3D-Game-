using UnityEngine;
using YedinciGece.Player;

namespace YedinciGece.Audio
{
    /// <summary>Oyuncu yürürken adım sesi çalar; koşarken adımlar sıklaşır.</summary>
    public sealed class FootstepEmitter : MonoBehaviour
    {
        [SerializeField] float walkInterval = 0.55f;
        [SerializeField] float sprintInterval = 0.36f;
        [Range(0f, 1f)] [SerializeField] float walkVolume = 0.6f;

        PlayerMotor motor;
        SoundCue cue;
        AudioSource source;
        float timer;

        public void Construct(PlayerMotor playerMotor, SoundCue footstep)
        {
            motor = playerMotor;
            cue = footstep;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // kendi ayak sesimiz: kulağımızın dibinde
        }

        void Update()
        {
            if (motor == null || cue == null) return;

            bool walking = motor.IsGrounded && motor.MoveAmount > 0.1f;
            if (!walking)
            {
                timer = 0.15f; // durup yürümeye başlayınca ilk adım hemen gelsin
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f) return;

            timer = motor.IsSprinting ? sprintInterval : walkInterval;
            cue.PlayOneShot(source, motor.IsSprinting ? 1f : walkVolume);
        }
    }
}
