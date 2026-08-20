using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApproveFlowCtrlMapper
    {
        public static CurrentReviewInfo MapFrom(ApplyCurrentReviewFlowEntity entity)
        {
            return new CurrentReviewInfo
            {
                SubmitterId = entity.SUBMIT_USER_ID,
                SubmitterOuId = entity.SUBMIT_OU_ID,
                ThisReviewOrder = entity.REVIEW_ORDER,
                ThisReviewBranchCode = entity.REVIEW_ORG_LEVEL_ID,
                ThisReviewerID = entity.REVIEW_MGR_ID,
                NextReviewBranchCode = entity.NEXT_REVIEW_BRANCH_CODE,
                NextReviewOrder = entity.NEXT_REVIEW_ORDER,
                NextReviewerId = entity.NEXT_REVIEW_MGR_ID,
                JointReviewMark = entity.JOINT_REVIEW_MARK
            };
        }
    }
}