using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Controls
{
    /// <summary>
    /// Birden çok girdi kaynağını tek kaynak gibi gösterir (Composite pattern).
    /// Böylece klavye ve dokunmatik aynı anda çalışır; yeni kaynak (gamepad) eklemek için sadece listeye eklenir.
    /// </summary>
    public sealed class CompositeInput : IPlayerInput, ITickable
    {
        readonly IReadOnlyList<IPlayerInput> sources;

        public CompositeInput(params IPlayerInput[] sources)
        {
            this.sources = sources;
        }

        public void Tick()
        {
            foreach (var s in sources)
                if (s is ITickable t) t.Tick();
        }

        public Vector2 Move
        {
            get
            {
                var v = Vector2.zero;
                foreach (var s in sources) v += s.Move;
                return Vector2.ClampMagnitude(v, 1f);
            }
        }

        public Vector2 Look
        {
            get
            {
                var v = Vector2.zero;
                foreach (var s in sources) v += s.Look;
                return v;
            }
        }

        public bool Sprint => Any(s => s.Sprint);
        public bool InteractPressed => Any(s => s.InteractPressed);
        public bool ConfirmPressed => Any(s => s.ConfirmPressed);

        bool Any(System.Func<IPlayerInput, bool> predicate)
        {
            foreach (var s in sources)
                if (predicate(s)) return true;
            return false;
        }
    }
}
