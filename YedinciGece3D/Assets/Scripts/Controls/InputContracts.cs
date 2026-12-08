using System;
using UnityEngine;

namespace YedinciGece.Controls
{
    /// <summary>Hareket ve bakış girdisi. Kilitlenebilir (diyalog, anı metni açıkken).</summary>
    public interface IMovementInput
    {
        /// <summary>-1..1 arası yön (x: sağ/sol, y: ileri/geri).</summary>
        Vector2 Move { get; }

        /// <summary>Bu kare için bakış dönüşü, derece cinsinden.</summary>
        Vector2 Look { get; }

        bool Sprint { get; }
    }

    /// <summary>Tek seferlik eylem girdileri. Hareket kilitliyken de çalışır.</summary>
    public interface IActionInput
    {
        /// <summary>Bakılan objeyle etkileşim.</summary>
        bool InteractPressed { get; }

        /// <summary>Metni geçme / onaylama.</summary>
        bool ConfirmPressed { get; }
    }

    /// <summary>Bir girdi kaynağı (klavye-fare, dokunmatik...). Strategy pattern.</summary>
    public interface IPlayerInput : IMovementInput, IActionInput { }

    /// <summary>Her karede güncellenmesi gereken girdi kaynakları için.</summary>
    public interface ITickable
    {
        void Tick();
    }

    /// <summary>Ekrandaki sanal butonların girdiye haber vermesi için.</summary>
    public interface IVirtualButtonSink
    {
        void PressInteract();

        /// <summary>Bu ekran alanına (GUI koordinatı) yapılan dokunuşlar bakış başlatmaz.</summary>
        Rect BlockedArea { set; }
    }

    /// <summary>Oyuncu girdisine erişim noktası. Bileşenler somut sınıfa değil buna bağlanır.</summary>
    public interface IInputService
    {
        IMovementInput Movement { get; }
        IActionInput Actions { get; }
        IVirtualButtonSink VirtualButtons { get; }

        bool IsBlocked { get; }
        event Action<bool> BlockedChanged;

        /// <summary>Hareketi kilitler. Birden çok kaynak kilitleyebilir; hepsi bırakınca açılır.</summary>
        void Block(object owner);
        void Unblock(object owner);
    }

    /// <summary>Hareket kilitliyken kullanılan "hiçbir şey yapma" girdisi. Null Object pattern.</summary>
    public sealed class NullMovementInput : IMovementInput
    {
        public static readonly NullMovementInput Instance = new NullMovementInput();
        NullMovementInput() { }

        public Vector2 Move => Vector2.zero;
        public Vector2 Look => Vector2.zero;
        public bool Sprint => false;
    }
}
