using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC3050N01Repository
    {
        Task<Review3050Dto> GetApplyPermCopy(string applyNo);

        //Task<bool> CopyPermissionsReviewDetailDecision(ReviewFlowCtrl requestDto, ApplicationDetailEntity entity, List<string> selectedUserList);
    }
}
