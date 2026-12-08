using System;
using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.Characters
{
    /// <summary>
    /// Elif'in evdeki varlığı. Bölüm akışı onu uygun anda gösterir; oyuncu konuşunca <see cref="Talked"/> yayınlanır.
    /// Görünüşü bilmez: animasyon <see cref="ICharacterAnimator"/>'a, baş/bakış <see cref="ICharacterGaze"/>'e,
    /// dönme <see cref="FaceTarget"/>'a bırakılır. Hiçbiri yoksa (yer tutucu silindir) sessizce çalışmaya devam eder.
    /// </summary>
    public sealed class ElifPresence : MonoBehaviour, IInteractable
    {
        [SerializeField] string displayName = "Elif";
        [Tooltip("Belirince altındaki zemine otursun (havada / tavanda kalmasın)")]
        [SerializeField] bool snapToFloor = true;
        [Tooltip("Oyuncuyu beklerken hâli (Idle = kırgın bekleyiş)")]
        [SerializeField] CharacterMood waitingMood = CharacterMood.Idle;

        ICharacterAnimator animator;
        ICharacterGaze gaze;
        FaceTarget facing;
        bool resolved;

        public event Action Talked;

        public string Prompt => displayName;
        public bool CanInteract => isActiveAndEnabled;

        ICharacterAnimator Animator => Resolve().animator;
        ICharacterGaze Gaze => Resolve().gaze;
        FaceTarget Facing => Resolve().facing;

        public void Appear()
        {
            gameObject.SetActive(true);
            if (snapToFloor && !GroundSnapper.Snap(transform))
                Debug.LogWarning("[ElifPresence] Elif'in altında zemin bulunamadı; yerini Scene'de kontrol et.", this);
            Animator.SetMood(waitingMood);
        }

        /// <summary>
        /// Oyuncunun karşısında, aynı zeminde belirir ve ona döner (örn. finalde yüzleşme).
        /// Önce oyuncunun baktığı yöne bakar; orada zemin yoksa (kapının dışı gibi) arkasına ya da yanlarına geçer.
        /// </summary>
        /// <param name="body">Oyuncunun gövdesi (ayak hizası).</param>
        /// <param name="eyes">Oyuncunun kamerası (Elif oraya bakar).</param>
        public void AppearFacing(Transform body, Transform eyes, float distance)
        {
            var forward = Vector3.ProjectOnPlane(eyes.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.001f) forward = body.forward;
            forward.Normalize();
            var right = Vector3.Cross(Vector3.up, forward);

            var spot = body.position + forward * distance;
            foreach (var dir in new[] { forward, -forward, right, -right })
            {
                if (!TryFindFloor(body.position + dir * distance, body.position.y, out var floor)) continue;
                spot = floor;
                forward = dir;
                break;
            }

            transform.position = spot;
            transform.rotation = Quaternion.LookRotation(-forward, Vector3.up);
            gameObject.SetActive(true);
            Animator.SetMood(waitingMood);
            if (Facing != null) Facing.Look(body);
            Gaze.LookAt(eyes);
        }

        // Oyuncunun ayak hizasına yakın, üstünde engel olmayan bir zemin var mı?
        static bool TryFindFloor(Vector3 point, float feetY, out Vector3 floor)
        {
            floor = point;
            var origin = new Vector3(point.x, feetY + 1.2f, point.z);
            if (!Physics.Raycast(origin, Vector3.down, out var hit, 2.5f, ~0, QueryTriggerInteraction.Ignore)) return false;
            if (Mathf.Abs(hit.point.y - feetY) > 0.35f) return false; // eşya üstü ya da boşluk
            floor = hit.point;
            return true;
        }

        public void Hide()
        {
            if (Facing != null) Facing.Stop();
            Gaze.LookAt(null);
            Gaze.SetSpeaking(false);
            gameObject.SetActive(false);
        }

        public void SetMood(CharacterMood mood)
        {
            Animator.SetMood(mood);
            Gaze.SetSpeaking(mood == CharacterMood.Talking);
        }

        public void Interact(InteractionContext context)
        {
            if (context.Interactor != null)
            {
                if (Facing != null) Facing.Look(context.Interactor.transform);
                var eyes = context.Interactor.GetComponentInChildren<Camera>();
                Gaze.LookAt(eyes != null ? eyes.transform : context.Interactor.transform); // yüzüne baksın
            }
            Talked?.Invoke();
        }

        ElifPresence Resolve()
        {
            if (resolved) return this;
            resolved = true;
            var found = GetComponentInChildren<ICharacterAnimator>(true);
            animator = found as UnityEngine.Object != null ? found : NullCharacterAnimator.Instance; // Unity'nin "sahte null"una karşı
            gaze = FindOrAddGaze();
            facing = GetComponent<FaceTarget>();
            return this;
        }

        // İnsan iskeletli bir model varsa ve bakış bileşeni eklenmemişse kendisi ekler.
        ICharacterGaze FindOrAddGaze()
        {
            var found = GetComponentInChildren<ICharacterGaze>(true);
            if (found as UnityEngine.Object != null) return found;

            var body = GetComponentInChildren<UnityEngine.Animator>(true);
            if (body == null || !body.isHuman) return NullCharacterGaze.Instance;
            return body.gameObject.AddComponent<HeadLookAt>();
        }
    }
}
