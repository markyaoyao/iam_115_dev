using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC4030;
using Med3Core.IAMNC.Business.Queries.IAMNC4030;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC4030Service
    {
        Task<ApiResponseVM<IAMNC4030InitDataDto>> InitData();
        Task<ApiResponseVM<GetRuleLwodDto>> GetRuleLWOD();
        Task<ApiResponseVM<string>> UpdateRuleLWOD(UpdateRuleLWODQueries request, LoginContext loginContext);
        Task<ApiResponseVM<GetRuleAcctDto>> GetRuleAcct(string apId);
        Task<ApiResponseVM<string>> SummitRuleAcct(UpdateRuleAcctQueries request, LoginContext loginContext);
    }
}
