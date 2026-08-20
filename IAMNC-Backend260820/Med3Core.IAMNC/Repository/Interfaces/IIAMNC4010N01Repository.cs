using Med3Core.IAMNC.Business.Queries.IAMNC4010;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC4010N01Repository
    {
        Task<string> GetMsgSeq();
        Task<List<BulletinListItemDto>> GetBulletinsList(BulletinQuery data);
        Task<BulletinsEntity?> GetBulletins(string msgseq);
        Task<List<BulletinAttachmentEntity>> GetBulletinsAtt(string msgseq);
        Task<bool> InsertBulletiInfo(string msgseq, BulletinInsertEntity bulletin, List<BulletinAttachmentEntity> bulletinatt);
        Task<bool> UpdateBulletiInfo(BulletinUpdateEntity bulletin, List<BulletinAttachmentEntity> bulletinatt);
        Task<bool> DeleteBulletiInfo(string msgseq);
    }
}
