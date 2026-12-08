using System;

namespace YedinciGece.House
{
    /// <summary>
    /// Evin "bozulması": süreli bir tehdit. Her bölüm farklı türde olabilir
    /// (ışık sönmesi, kapıların kilitlenmesi, zeminin kayması...) — Strategy pattern.
    /// </summary>
    public interface IHouseBreakdown
    {
        bool IsActive { get; }
        float Duration { get; }
        float Remaining { get; }

        /// <summary>Süre dolunca bir kez tetiklenir (erken durdurulursa tetiklenmez).</summary>
        event Action Finished;

        void Begin(float seconds);

        /// <summary>Süre dolmadan durdurur (örn. bütün ipuçları bulundu).</summary>
        void Stop();

        /// <summary>Evi bozulma öncesi hâline döndürür (yeni bölüm başlarken).</summary>
        void Restore();
    }
}
