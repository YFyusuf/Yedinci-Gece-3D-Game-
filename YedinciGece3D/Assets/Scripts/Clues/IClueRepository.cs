namespace YedinciGece.Clues
{
    /// <summary>İpucu durumlarının kalıcı kaydı (Repository pattern). Nereye kaydedildiğini bilmek gerekmez.</summary>
    public interface IClueRepository
    {
        void SaveCollected(string clueId);
        void SaveLost(string clueId);
        bool IsCollected(string clueId);
        bool IsLost(string clueId);
        void Clear();
    }
}
