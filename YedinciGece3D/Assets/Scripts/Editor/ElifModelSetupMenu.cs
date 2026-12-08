using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Characters;
using YedinciGece.Flow;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Karakter → Elif modelini kur.
    ///   1. Assets/Character/Elif içindeki Mixamo dosyalarından bir Animator Controller hazırlar
    ///      (Idle, Talking, Angry, Walking durumları; dosya adına göre eşleşir).
    ///   2. Sahnedeki yer tutucu silindirin yerine gerçek modeli koyar: aynı yer, aynı yön.
    ///   3. Bölüm yöneticisini yeni Elif'e bağlar.
    /// Ctrl+Z ile geri alınabilir.
    /// </summary>
    public static class ElifModelSetupMenu
    {
        const string Folder = CharacterImportRules.Root + "Elif";
        const string ControllerPath = Folder + "/Elif.controller";

        // Dosya adında geçen kelime → durum
        static readonly (CharacterMood mood, string[] keywords)[] ClipKeywords =
        {
            (CharacterMood.Idle, new[] { "idle" }),
            (CharacterMood.Talking, new[] { "talk" }),
            (CharacterMood.Angry, new[] { "angry", "argu", "yell" }),
            (CharacterMood.Walking, new[] { "walk" }),
        };

        [MenuItem("Yedinci Gece/Karakter/Elif modelini kur")]
        internal static void Setup()
        {
            var model = FindModel();
            if (model == null)
            {
                Debug.LogError($"[Elif] {Folder} içinde karakter dosyası (adı 'Ch' ile başlayan .fbx) bulunamadı.");
                return;
            }

            CharacterTextureExtractor.Extract(AssetDatabase.GetAssetPath(model)); // beyaz görünmesin
            var controller = BuildController();
            var elif = ReplacePlaceholder(model, controller);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = elif.gameObject;
            EditorGUIUtility.PingObject(elif);
            Debug.Log("[Elif] Model kuruldu. Play'e bas; ipuçlarını topladıktan sonra salonda olacak.", elif);
        }

        // ---------- 1. animasyonlar ----------

        static GameObject FindModel()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { Folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (CharacterImportRules.IsModelFile(path)) return AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
            return null;
        }

        static AnimatorController BuildController()
        {
            var clips = FindClips();
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);

            var layers = controller.layers;
            layers[0].iKPass = true; // baş ve göz takibi (HeadLookAt) için gerekli
            controller.layers = layers;

            var machine = controller.layers[0].stateMachine;
            foreach (CharacterMood mood in Enum.GetValues(typeof(CharacterMood)))
            {
                var state = FindState(machine, mood.ToString()) ?? machine.AddState(mood.ToString());
                if (clips.TryGetValue(mood, out var clip)) state.motion = clip;
                else Debug.LogWarning($"[Elif] '{mood}' için animasyon bulunamadı; o anda karakter donuk durur.");
                if (mood == CharacterMood.Idle) machine.defaultState = state;
            }

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            return controller;
        }

        static Dictionary<CharacterMood, AnimationClip> FindClips()
        {
            var result = new Dictionary<CharacterMood, AnimationClip>();
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { Folder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (CharacterImportRules.IsModelFile(path)) continue;
                string file = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();

                foreach (var (mood, keywords) in ClipKeywords)
                {
                    if (result.ContainsKey(mood) || !ContainsAny(file, keywords)) continue;
                    var clip = FirstClip(path);
                    if (clip != null) result[mood] = clip;
                }
            }
            return result;
        }

        static AnimationClip FirstClip(string path)
        {
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
                if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__")) return clip;
            return null;
        }

        static AnimatorState FindState(AnimatorStateMachine machine, string name)
        {
            foreach (var child in machine.states)
                if (child.state.name == name) return child.state;
            return null;
        }

        static bool ContainsAny(string text, string[] words)
        {
            foreach (var w in words) if (text.Contains(w)) return true;
            return false;
        }

        // ---------- 2. sahne ----------

        static ElifPresence ReplacePlaceholder(GameObject modelAsset, RuntimeAnimatorController controller)
        {
            Undo.SetCurrentGroupName("Elif modelini kur");
            var old = UnityEngine.Object.FindAnyObjectByType<ElifPresence>(FindObjectsInactive.Include);

            var root = new GameObject("Elif");
            Undo.RegisterCreatedObjectUndo(root, "Elif modelini kur");
            if (old != null)
            {
                root.transform.SetPositionAndRotation(old.transform.position, old.transform.rotation);
                root.SetActive(old.gameObject.activeSelf);
            }

            var model = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, root.transform);
            model.name = "Model";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;

            var animator = model.GetComponent<Animator>();
            if (animator == null) animator = model.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            var collider = root.AddComponent<CapsuleCollider>();
            collider.height = 1.7f;
            collider.radius = 0.3f;
            collider.center = new Vector3(0f, 0.85f, 0f);

            model.AddComponent<HeadLookAt>();
            root.AddComponent<FaceTarget>();
            var moods = root.AddComponent<AnimatorMoodPlayer>();
            var moodSo = new SerializedObject(moods);
            moodSo.FindProperty("animator").objectReferenceValue = animator;
            moodSo.ApplyModifiedPropertiesWithoutUndo();

            var elif = root.AddComponent<ElifPresence>();
            if (old != null) EditorUtility.CopySerialized(old, elif); // ad, zemin ayarı vb. aynen kalsın

            RepointDirector(old, elif);
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            return elif;
        }

        static void RepointDirector(ElifPresence old, ElifPresence elif)
        {
            var director = UnityEngine.Object.FindAnyObjectByType<ChapterDirector>(FindObjectsInactive.Include);
            if (director == null) return;
            var so = new SerializedObject(director);
            var prop = so.FindProperty("elif");
            if (prop.objectReferenceValue == null || prop.objectReferenceValue == old)
            {
                prop.objectReferenceValue = elif;
                so.ApplyModifiedProperties();
            }
        }
    }
}
