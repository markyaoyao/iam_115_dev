using Med3Core.IAMNC.Business.Queries;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3000N01Repository
    {
        Task<IEnumerable<Dictionary<string, object>>> GetPendingReviewList(PendingReviewRecordQuery query, string userId);
        Task<IEnumerable<Dictionary<string, object>>> GetPendingApplyList(PendingReviewRecordQuery query, string userId);
    }
}