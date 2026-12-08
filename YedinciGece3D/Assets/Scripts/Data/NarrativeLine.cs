using System;
using UnityEngine;

namespace YedinciGece.Data
{
    /// <summary>Anlatımdaki tek bir satır: konuşan (boş olabilir) ve metin.</summary>
    [Serializable]
    public struct NarrativeLine
    {
        public string speaker;
        [TextArea(2, 5)] public string text;

        public NarrativeLine(string speaker, string text)
        {
            this.speaker = speaker;
            this.text = text;
        }
    }
}
