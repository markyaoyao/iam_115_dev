namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IKmsRepository
    {
        Task<string[]?> GetEncrypted(params string[] datas);
        Task<string[]?> GetDecrypted(params string[] datas);
        public string MaskId(string id);
        public string MaskName(string name);
    }
}