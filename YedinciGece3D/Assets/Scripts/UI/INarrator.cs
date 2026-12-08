using System;
using System.Collections.Generic;
using YedinciGece.Data;

namespace YedinciGece.UI
{
    public enum NarrationStyle
    {
        /// <summary>Siyah ekranın ortasında (açılış, bölüm başlığı, ölüm).</summary>
        FullScreen,

        /// <summary>Oyun görünürken ekranın altında (iç ses, konuşma).</summary>
        Subtitle,

        /// <summary>Altta, titreyen kırmızımsı yazı: karakterin istemeden ağzından çıkanlar.</summary>
        Outburst,
    }

    /// <summary>Anlatım satırlarını sırayla gösterir; oyuncu her satırı geçer.</summary>
    public interface INarrator
    {
        bool IsPlaying { get; }
        void Play(IReadOnlyList<NarrativeLine> lines, NarrationStyle style, Action onComplete);
    }

    /// <summary>Ekranı anında karartır ve açılana kadar karanlık tutar (ölüm, sahne geçişi).</summary>
    public interface IScreenCurtain
    {
        void Cover();
        void Uncover();
    }

    /// <summary>Ekranın üstünde kısa süreli bilgi yazısı.</summary>
    public interface IToastPresenter
    {
        void Toast(string text, float seconds = 4f);
    }
}
