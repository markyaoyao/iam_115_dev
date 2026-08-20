using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries.IAMNC4010;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC4010Service
    {
        Task<ApiResponseVM<List<OptionDto>>> GetSystemList();
        Task<ApiResponseVM<object>> GetBulletinsList(BulletinQuery req);
        Task<ApiResponseVM<BulletinsEntity>> GetBulletins(string msgseq);
        Task<ApiResponseVM<ApprovalSuccessResponse>> InsertBulletiInfoAsync(BulletinInsertEntity bulletin);
        Task<ApiResponseVM<ApprovalSuccessResponse>> UpdateBulletiInfoAsync(BulletinUpdateEntity bulletin);
        Task<ApiResponseVM<bool>> DeleteBulletiInfoAsync(string msgseq);
    }
}
