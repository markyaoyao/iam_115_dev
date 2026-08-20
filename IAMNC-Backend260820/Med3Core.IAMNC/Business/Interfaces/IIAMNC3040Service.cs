using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;
using Med3Core.IAMNC.Business.ViewModel;

namespace Med3Core.IAMNC.Business.Interfaces
{
    public interface IIAMNC3040Service
    {
        Task<ApiResponseVM<PermissionReviewDetailDto>> PersonnelExtensionOfPeriodDetail(string applyNo);
        Task<ApiResponseVM<object>> SubmitPersonnelExtensionOfPeriodDetailDecision(SubmitPersonnelExtensionOfPeriodQuery query);
    }
}
