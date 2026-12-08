namespace YedinciGece.Flow
{
    /// <summary>Bölüm akışındaki bir aşama (State pattern).</summary>
    public interface IState
    {
        void Enter();
        void Tick();
        void Exit();
    }

    /// <summary>
    /// Aşamalar arasında geçişi yönetir. Bir aşama Enter içinde hemen bitse bile
    /// (iç içe geçiş) sıra bozulmaz: geçişler kuyruğa alınır.
    /// </summary>
    public sealed class StateMachine
    {
        IState current;
        IState pending;
        bool transitioning;

        public IState Current => current;

        public void ChangeTo(IState next)
        {
            pending = next;
            if (transitioning) return;

            transitioning = true;
            while (pending != null)
            {
                var state = pending;
                pending = null;
                current?.Exit();
                current = state;
                current.Enter();
            }
            transitioning = false;
        }

        public void Tick() => current?.Tick();
    }
}
