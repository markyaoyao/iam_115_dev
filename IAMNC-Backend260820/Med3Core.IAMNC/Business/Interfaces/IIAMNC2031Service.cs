using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC2030;
using Med3Core.IAMNC.Business.Queries.IAMNC2031;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Entity.IAMNC2030;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC2031Service
    {
        Task<ApiResponseVM<IAMNC2030InitDataDto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<List<OptionDto>>> GetPhraseList(string applyType);
        Task<ApiResponseVM<object>> GetUserAccountChangeApplication(UserAccountChangeApplyQuery query);
        Task<ApiResponseVM<GetUserInfoEntity>> CheckUserIdExist(string userId);
        Task<string?> CheckApplyUserIdExist(string userId);
        Task<ApiResponseVM<ApprovalSuccessResponse>> SummitUserAccountChangeApplicationReqest(UserAccountChangeApplyInsertDto requestDto);
        Task<ApiResponseVM<int>> DeleteUserAccountChangeApplication(string applyNo);
    }
}
