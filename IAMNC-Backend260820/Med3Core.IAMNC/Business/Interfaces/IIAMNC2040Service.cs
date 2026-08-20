using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.IAMNC.Business.ViewModel;
using Med3Core.IAMNC.Domain;
using Med3Core.IAMNC.Domain.Entity.IAMNC2040;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC2040Service
    {
        Task<ApiResponseVM<IAMNC2040InitDataDto>> InitData(LoginContext loginContext);
        Task<ApiResponseVM<List<OptionDto>>> GetPhraseList(string applyType);
        Task<ApiResponseVM<object>> GetPersonnelExtensionOfPeriod(PersonnelExtensionOfPeriodQuery req);
        Task<ApiResponseVM<List<UserWithOrgIdDto>>> GetUsersOfSameUnitByUnit(UsersOfSameUnitByQuery query);
        Task<ApiResponseVM<List<SelectedUserListEntity>>> GetSelectedUserList(string applyNo);
        Task<ApiResponseVM<ApprovalSuccessResponse>> SummitPersonnelExtensionOfPeriodyReqest(PersonnelExtensionOfPeriodRequsetDto requestDto);
        Task<ApiResponseVM<int>> DeletePersonnelExtensionOfPeriodyRequest(string applyNo);
    }
}
