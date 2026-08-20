using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3000Service
    {
        Task<ApiResponseVM<ReviewApplicationQueryDto>> InitData();
        Task<ApiResponseVM<PendingReviewRecordsDto>> GetPendingReviewList(PendingReviewRecordQuery query, LoginContext loginContext);
        Task<ApiResponseVM<PendingReviewRecordsDto>> GetPendingApplyList(PendingReviewRecordQuery query, LoginContext loginContext);
    }
}