using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Clues
{
    /// <summary>İpucu kayıtlarını cihazda (PlayerPrefs) tutar.</summary>
    public sealed class PlayerPrefsClueRepository : IClueRepository
    {
        const string CollectedPrefix = "clue.collected.";
        const string LostPrefix = "clue.lost.";
        const string IndexKey = "clue.index";

        public void SaveCollected(string clueId)
        {
            PlayerPrefs.SetInt(CollectedPrefix + clueId, 1);
            PlayerPrefs.DeleteKey(LostPrefix + clueId);
            Remember(clueId);
            PlayerPrefs.Save();
        }

        public void SaveLost(string clueId)
        {
            PlayerPrefs.SetInt(LostPrefix + clueId, 1);
            Remember(clueId);
            PlayerPrefs.Save();
        }

        public bool IsCollected(string clueId) => PlayerPrefs.GetInt(CollectedPrefix + clueId, 0) == 1;
        public bool IsLost(string clueId) => PlayerPrefs.GetInt(LostPrefix + clueId, 0) == 1;

        public void Clear()
        {
            foreach (var id in Index())
            {
                PlayerPrefs.DeleteKey(CollectedPrefix + id);
                PlayerPrefs.DeleteKey(LostPrefix + id);
            }
            PlayerPrefs.DeleteKey(IndexKey);
            PlayerPrefs.Save();
        }

        // Sadece kendi anahtarlarımızı silebilmek için kayıtlı ipuçlarının listesini tutarız.
        static List<string> Index()
        {
            var raw = PlayerPrefs.GetString(IndexKey, "");
            return raw.Length == 0 ? new List<string>() : new List<string>(raw.Split('|'));
        }

        static void Remember(string clueId)
        {
            var index = Index();
            if (index.Contains(clueId)) return;
            index.Add(clueId);
            PlayerPrefs.SetString(IndexKey, string.Join("|", index));
        }
    }
}
