using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2030;
using Med3Core.IAMNC.Business.Queries.IAMNC2030;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2030;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC2030Service
    {
        Task<ApiResponseVM<IAMNC2030InitDataDto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<List<OptionDto>>> GetPhraseList(string applyType);
        Task<ApiResponseVM<object>> GetUserAccountChangeApplication(UserAccountChangeApplicationQuery query);
        Task<ApiResponseVM<GetUserInfoEntity>> CheckUserIdExist(string userId);
        Task<ApiResponseVM<ApprovalSuccessResponse>> SummitUserAccountChangeApplicationReqest(UserAccountChangeApplicationInsertDto requestDto);
        Task<ApiResponseVM<int>> DeleteUserAccountChangeApplication(string applyNo);
    }
}
