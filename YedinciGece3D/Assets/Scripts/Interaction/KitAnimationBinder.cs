using System;
using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Interaction
{
    /// <summary>
    /// Apartment Kit paketindeki kapı, dolap, çekmece ve pencereleri bizim etkileşim sistemimize bağlar (Adapter pattern).
    ///
    /// Paketin kendi script'leri eski girdi sistemini kullandığı için çalışmıyor. Bu bileşen oyun başlarken
    /// onları bulur, kaldırır ve yerlerine aynı animasyonları oynatan <see cref="ToggleAnimatorInteractable"/> koyar.
    /// Paketin dosyalarına dokunulmaz; sadece sahnedeki kopyalar değişir.
    ///
    /// Kurulum: sahnede boş bir objeye ekle. Yeni bir paket türü için Inspector'daki listeye satır eklemek yeterli.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class KitAnimationBinder : MonoBehaviour
    {
        [Serializable]
        public struct Mapping
        {
            [Tooltip("Paketteki script'in sınıf adı")]
            public string kitScript;
            public string objectName;
            public string openState;
            public string closeState;
        }

        [SerializeField]
        List<Mapping> mappings = new List<Mapping>
        {
            new Mapping { kitScript = "opencloseDoor",       objectName = "Kapı",      openState = "Opening",          closeState = "Closing" },
            new Mapping { kitScript = "opencloseDoor1",      objectName = "Kapı",      openState = "Opening 1",        closeState = "Closing 1" },
            new Mapping { kitScript = "opencloseStallDoor",  objectName = "Kapı",      openState = "OpeningStall",     closeState = "ClosingStall" },
            new Mapping { kitScript = "ClosetopencloseDoor", objectName = "Dolap",     openState = "ClosetOpening",    closeState = "ClosetClosing" },
            new Mapping { kitScript = "BRGlassDoor",         objectName = "Duşakabin", openState = "BRGlassDoorOpen",  closeState = "BRGlassDoorClose" },
            new Mapping { kitScript = "OvenFlip",            objectName = "Fırın",     openState = "OpenOven",         closeState = "ClosingOven" },
            new Mapping { kitScript = "Drawer_Pull_X",       objectName = "Çekmece",   openState = "openpull_01",      closeState = "closepush_01" },
            new Mapping { kitScript = "Drawer_Pull_Z",       objectName = "Çekmece",   openState = "openpull",         closeState = "closepush" },
            new Mapping { kitScript = "Drawer_Pull_Zopp",    objectName = "Çekmece",   openState = "openpullopp",      closeState = "closepushopp" },
            new Mapping { kitScript = "opencloseWindow",     objectName = "Pencere",   openState = "Openingwindow",    closeState = "Closingwindow" },
            new Mapping { kitScript = "opencloseWindow1",    objectName = "Pencere",   openState = "Openingwindow 1",  closeState = "Closingwindow 1" },
            new Mapping { kitScript = "opencloseWindowApt",  objectName = "Pencere",   openState = "Openingwindow",    closeState = "Closingwindow" },
            new Mapping { kitScript = "opencloseSlide",      objectName = "Pencere",   openState = "OpeningSlide",     closeState = "ClosingSlide" },
        };

        void Awake()
        {
            var lookup = new Dictionary<string, Mapping>();
            foreach (var m in mappings) lookup[m.kitScript] = m;

            int bound = 0;
            var all = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include);
            foreach (var kit in all)
            {
                if (kit == null || !lookup.TryGetValue(kit.GetType().Name, out var map)) continue;

                var animator = kit.GetComponent<Animator>();
                if (animator == null) continue;

                var target = kit.gameObject;
                Destroy(kit);

                if (target.GetComponent<ToggleAnimatorInteractable>() != null) continue;
                var toggle = target.AddComponent<ToggleAnimatorInteractable>();
                toggle.Configure(animator, map.objectName, map.openState, map.closeState);
                bound++;
            }

            Debug.Log($"[KitAnimationBinder] {bound} açılır-kapanır obje bağlandı.");
        }
    }
}
