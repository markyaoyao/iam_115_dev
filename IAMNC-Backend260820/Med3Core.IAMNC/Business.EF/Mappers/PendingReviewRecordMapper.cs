using Med3Core.IAMNC.Business.EF.Mappers.Common;
using Med3Core.IAMNC.Business.Models;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class PendingReviewRecordMapper
    {
        public static List<PendingReviewRecord> MapFrom(IEnumerable<Dictionary<string, object>> dict, List<UserWithOrgIdDto> userInfo)
        {
            var userInfoMap = userInfo
                .Where(u => !string.IsNullOrEmpty(u.UserId))
                .ToDictionary(
                u => u.UserId ?? "",
                u => u.UserName ?? "",
                StringComparer.OrdinalIgnoreCase
                );

            var result = new List<PendingReviewRecord>();
            foreach (var row in dict)
            {
                var formType = row.GetStringOrEmpty("FORM_TYPE");
                var applyNo = row.GetStringOrEmpty("APPLY_NO");
                var applyType = row.GetStringOrEmpty("APPLY_TYPE");
                var applyDate = row.GetFormattedDate("APPLY_DATE");
                var submitBranchCode = row.GetStringOrEmpty("AGENT_BRANCH_CODE");
                var submitterId = row.GetStringOrEmpty("AGENT_USER_ID");
                var submitterName = userInfoMap.TryGetValue(submitterId, out var name) && !string.IsNullOrEmpty(name) ? name : submitterId;
                var nextReviewOrder = row.GetStringOrEmpty("NEXT_REVIEW_ORDER");
                var multiUserMark = row.GetStringOrEmpty("MULTI_USER_MARK");
                var jointReviewMark = row.GetStringOrEmpty("JOINT_TRAIL_MARK");
                var reviewComment = row.GetStringOrEmpty("REVIEW_COMMENT");

              
                result.Add(new PendingReviewRecord
                {
                    FormType = formType,
                    ApplyNo = applyNo,
                    ApplyType = applyType,
                    SubmitBranchCode = submitBranchCode,
                    Submitter = $"{submitterId} {submitterName}",
                    ApplyDate = applyDate,
                    PendingReviewOrder = nextReviewOrder,
                    MultiUserMark = multiUserMark == "Y",
                    JointReviewMark = jointReviewMark == "Y",
                    ReviewComment = reviewComment,
                });
            }

            return result;
        }
    }
}
