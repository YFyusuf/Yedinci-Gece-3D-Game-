using UnityEngine;

namespace YedinciGece.Flow
{
    /// <summary>Oyuncunun hangi bölümde olduğunu saklar.</summary>
    public interface IChapterProgress
    {
        /// <summary>Kayıtlı bölüm numarası; kayıt yoksa 0.</summary>
        int CurrentChapter { get; }
        void SetCurrent(int chapterNumber);
        void Clear();
    }

    public sealed class PlayerPrefsChapterProgress : IChapterProgress
    {
        const string Key = "chapter.current";

        public int CurrentChapter => PlayerPrefs.GetInt(Key, 0);

        public void SetCurrent(int chapterNumber)
        {
            PlayerPrefs.SetInt(Key, chapterNumber);
            PlayerPrefs.Save();
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }

    /// <summary>
    /// Play'e basıldığı ilk an ile döngüde sahnenin yeniden yüklenmesini ayırt eder.
    /// (Bölüm geçişinde sahne baştan yüklenir; kayıtlar o zaman silinmemeli.)
    /// </summary>
    public static class PlaySession
    {
        static bool started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetOnPlay() => started = false;

        /// <summary>Oturumun ilk çağrısında true, sonra hep false.</summary>
        public static bool ConsumeFreshStart()
        {
            if (started) return false;
            started = true;
            return true;
        }
    }
}
