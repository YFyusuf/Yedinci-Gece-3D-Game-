using UnityEngine;

namespace YedinciGece.Player
{
    /// <summary>Kamerayı bulur ve karakterin kafa hizasına bağlar. Kamerayı kullanan herkes buradan alır.</summary>
    [DefaultExecutionOrder(-90)]
    public sealed class CameraMount : MonoBehaviour
    {
        [SerializeField] float eyeHeight = 1.65f;

        public Camera Camera { get; private set; }
        public float EyeHeight => eyeHeight;

        void Awake()
        {
            Camera = GetComponentInChildren<Camera>();
            if (Camera == null) Camera = Camera.main;
            if (Camera == null) Camera = new GameObject("Kamera").AddComponent<Camera>();

            var t = Camera.transform;
            t.SetParent(transform, false);
            t.localPosition = new Vector3(0f, eyeHeight, 0f);
            t.localRotation = Quaternion.identity;
            Camera.nearClipPlane = 0.05f;
        }
    }
}
