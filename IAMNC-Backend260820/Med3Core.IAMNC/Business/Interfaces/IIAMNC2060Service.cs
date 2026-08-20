using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries.IAMNC2060;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity.IAMNC2060;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC2060Service
    {
        Task<ApiResponseVM<IAMNC2060InitDataDto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<List<UserWithOrgIdDto>>> GetUsersOfSameUnitByUnit(GetUserInfo query);
        Task<ApiResponseVM<object>> GetUserAccountRecoveryApplication(UserAccountRecoveryApplicationQuery req);
        Task<ApiResponseVM<List<SelectedUserListEntity>>> GetSelectedUserList(string applyNo);
        Task<ApiResponseVM<ApprovalSuccessResponse>> InsertUserAccountRecoveryApplication(ApplyAcctResetApplyInsertDto requestDto);
        Task<ApiResponseVM<int>> DeleteApplyAcctReset(string applyNo);
    }
}
