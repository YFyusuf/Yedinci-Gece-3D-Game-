using UnityEngine;
using YedinciGece.UI;

namespace YedinciGece.Interaction
{
    /// <summary>Oyuncunun bakıp etkileşebileceği her şey: ipucu, kapı, Elif...</summary>
    public interface IInteractable
    {
        /// <summary>Bakınca ekranda görünen yazı, örn. "Fotoğraf".</summary>
        string Prompt { get; }

        bool CanInteract { get; }

        void Interact(InteractionContext context);
    }

    /// <summary>Etkileşim anında objeye verilen bilgiler ve servisler.</summary>
    public readonly struct InteractionContext
    {
        public readonly GameObject Interactor;
        public readonly IMessagePresenter Messages;

        public InteractionContext(GameObject interactor, IMessagePresenter messages)
        {
            Interactor = interactor;
            Messages = messages;
        }
    }
}
