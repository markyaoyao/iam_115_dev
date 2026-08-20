using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Business.Queries.IAMNC2040;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3040N01Repository
    {
        Task<bool> SubmitPersonnelExtensionOfPeriodDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, List<string> selectedUserList);
    }
}
