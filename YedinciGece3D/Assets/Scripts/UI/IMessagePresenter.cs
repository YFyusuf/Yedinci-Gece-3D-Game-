using System;

namespace YedinciGece.UI
{
    /// <summary>Anı metni, iç ses gibi yazıları ekranda gösteren şey. Nasıl çizildiğini bilmek gerekmez.</summary>
    public interface IMessagePresenter
    {
        bool IsOpen { get; }
        event Action Closed;
        void Show(string title, string body);
    }
}
