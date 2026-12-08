using System;
using System.Collections.Generic;
using YedinciGece.Data;

namespace YedinciGece.Clues
{
    public enum ClueState { Pending, Collected, Lost }

    /// <summary>
    /// Bir bölümdeki ipuçlarının durumunu tutar ve değişiklikleri olay olarak yayınlar (Observer pattern).
    /// Unity'den bağımsız düz bir sınıftır; kaydı repository'ye bırakır.
    /// </summary>
    public sealed class ClueTracker : IClueLedger
    {
        readonly Dictionary<ClueDefinition, ClueState> states = new Dictionary<ClueDefinition, ClueState>();
        readonly List<ClueDefinition> order = new List<ClueDefinition>();
        readonly IClueRepository repository;
        bool allResolvedRaised;

        public event Action<ClueDefinition> Collected;
        public event Action<ClueDefinition> Lost;
        public event Action AllResolved;

        public ClueTracker(IEnumerable<ClueDefinition> clues, IClueRepository repository)
        {
            this.repository = repository;
            foreach (var clue in clues)
            {
                if (clue == null || states.ContainsKey(clue)) continue;
                states[clue] = ClueState.Pending;
                order.Add(clue);
            }
        }

        public int Total => order.Count;
        public int CollectedCount => Count(ClueState.Collected);
        public int ResolvedCount => Total - Count(ClueState.Pending);
        public bool IsAllResolved => ResolvedCount == Total;

        public bool Contains(ClueDefinition clue) => clue != null && states.ContainsKey(clue);
        public ClueState StateOf(ClueDefinition clue) => Contains(clue) ? states[clue] : ClueState.Lost;
        public bool WasCollected(ClueDefinition clue) => StateOf(clue) == ClueState.Collected;

        public void Collect(ClueDefinition clue)
        {
            if (StateOf(clue) != ClueState.Pending) return;
            states[clue] = ClueState.Collected;
            repository.SaveCollected(clue.Id);
            Collected?.Invoke(clue);
            RaiseIfAllResolved();
        }

        /// <summary>Toplanmamış ve garanti olmayan ipuçlarını kaybeder; kaybolanları döndürür.</summary>
        public IReadOnlyList<ClueDefinition> LoseUncollected()
        {
            var lost = new List<ClueDefinition>();
            foreach (var clue in order)
            {
                if (states[clue] != ClueState.Pending || clue.Guaranteed) continue;
                states[clue] = ClueState.Lost;
                repository.SaveLost(clue.Id);
                lost.Add(clue);
                Lost?.Invoke(clue);
            }
            RaiseIfAllResolved();
            return lost;
        }

        int Count(ClueState state)
        {
            int n = 0;
            foreach (var s in states.Values) if (s == state) n++;
            return n;
        }

        void RaiseIfAllResolved()
        {
            if (allResolvedRaised || !IsAllResolved) return;
            allResolvedRaised = true;
            AllResolved?.Invoke();
        }
    }
}
