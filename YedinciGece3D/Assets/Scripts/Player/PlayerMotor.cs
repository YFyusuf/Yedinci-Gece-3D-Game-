using UnityEngine;
using YedinciGece.Controls;

namespace YedinciGece.Player
{
    /// <summary>Zeminin tutuşu: 1 = normal, 0'a yaklaştıkça buz gibi kaygan (örn. ıslak zemin).</summary>
    public interface IPlayerTraction
    {
        void SetTraction(float value);
    }

    /// <summary>Karakteri yürütür ve yerçekimi uygular. Bakışla ve kamerayla ilgilenmez.</summary>
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputProvider))]
    public sealed class PlayerMotor : MonoBehaviour, IPlayerTraction
    {
        [Tooltip("Kaygan zeminde hızlanma/durma ne kadar yavaş olsun (düşük = daha kaygan)")]
        [SerializeField] float slipperyResponse = 1.6f;

        [SerializeField] float walkSpeed = 2.0f;
        [SerializeField] float sprintSpeed = 3.4f;
        [SerializeField] float gravity = 20f;

        CharacterController controller;
        IInputService input;
        float verticalVelocity;
        float traction = 1f;
        Vector3 slideVelocity;

        /// <summary>0 = duruyor, 1 = tam hızda yürüyor.</summary>
        public float MoveAmount { get; private set; }
        public bool IsSprinting { get; private set; }
        public bool IsGrounded => controller.isGrounded;

        void Awake()
        {
            input = GetComponent<IInputService>();
            controller = GetComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.3f;
            controller.center = new Vector3(0f, 0.9f, 0f);
            controller.stepOffset = 0.35f;
        }

        void Update()
        {
            var movement = input.Movement;
            Vector2 dir = movement.Move;
            MoveAmount = dir.magnitude;
            IsSprinting = movement.Sprint && MoveAmount > 0.1f;

            float speed = IsSprinting ? sprintSpeed : walkSpeed;
            Vector3 velocity = (transform.right * dir.x + transform.forward * dir.y) * speed;

            // Kaygan zemin: hız isteğe hemen uymaz; kayarak hızlanır, kayarak durur.
            if (traction < 0.999f)
            {
                float response = Mathf.Lerp(slipperyResponse, 30f, traction * traction);
                slideVelocity = Vector3.Lerp(slideVelocity, velocity, 1f - Mathf.Exp(-response * Time.deltaTime));
                velocity = slideVelocity;
            }
            else slideVelocity = velocity;

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
            verticalVelocity -= gravity * Time.deltaTime;
            velocity.y = verticalVelocity;

            controller.Move(velocity * Time.deltaTime);
        }

        public void SetTraction(float value) => traction = Mathf.Clamp01(value);
    }
}
