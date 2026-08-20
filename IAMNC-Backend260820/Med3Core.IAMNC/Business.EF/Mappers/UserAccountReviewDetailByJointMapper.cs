using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class UserAccountReviewDetailByJointMapper
    {
        public static UserAccountReviewDetailByJointDto MapFrom(
            ApplicationDetailByJointEntity appDetail
            , List<ReviewStepDto> reviewRecords
            , List<UserWithOrgIdDto> allUserInfos
            , FlowUserInfoEntity thisReviewer
            , List<JonintReviewListDto> jonintReviewList
            , List<OptionDto> organizationList)
        {
            var userInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.USER_ID);
            // 取得填表人資訊
            var submitterInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.SUBMIT_USER_ID);
            // 取得申請人資訊
            var applyUserInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.APPLY_USER_ID);
            // 取得主管資訊
            var mgrUserInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.MGR_USER_ID);

            var lastStep = reviewRecords.LastOrDefault();

            // 取得填表人資訊
            var result = new UserAccountReviewDetailByJointDto
            {
                ThisReviewOrder = appDetail.NEXT_REVIEW_ORDER,
                ThisReviewOrderName = reviewRecords.LastOrDefault(x => x.ReviewOrder == appDetail.NEXT_REVIEW_ORDER)?.ReviewOrderName,
                ApplyDate = appDetail.APPLY_DATE,
                ApplyNo = appDetail.APPLY_NO,

                LoginBranchCode = appDetail.SUBMIT_BRANCH_CODE,

                SubmitBranchCode = appDetail.SUBMIT_BRANCH_CODE,
                SubmitterId = submitterInfo.UserId,
                SubmitterName = submitterInfo.UserName,
                SubmitOuId = submitterInfo.OuId,
                SubmitOuName = submitterInfo.OuName,
                ReviewRecords = reviewRecords ?? new List<ReviewStepDto>(),

                // 當目前審查階級為B1 且登入者職等小於等於51，則有權限決行。
                //IsDecisionAuthorized = appDetail.NEXT_REVIEW_ORDER == "B1" && lastStep != null && int.TryParse(lastStep.OrgLevelId, out var orgLevelIdInt) && orgLevelIdInt <= 51,
                IsDecisionAuthorized = appDetail.NEXT_REVIEW_ORDER == "B1" && int.TryParse(thisReviewer.ORG_LEVEL_ID, out var orgLevelIdInt) && orgLevelIdInt <= 51,
                // 使用者申請資訊
                ApplyDesc = appDetail.APPLY_DESC,
                ApplyType = appDetail.APPLY_TYPE,
                UserId = applyUserInfo.UserId,
                UserName = applyUserInfo.UserName,
                UserOuId = applyUserInfo.OuId,
                UserOuName = applyUserInfo.OuName,
                UserMgrId = mgrUserInfo != null ? mgrUserInfo.UserId : null,
                UserMgrName = mgrUserInfo != null ? mgrUserInfo.UserName : null,
                MstDesc = appDetail.MST_DESC,

                MultiUserMark = appDetail.MULTI_USER_MARK,
                DecideMark = appDetail.DECIDE_MARK,
                DecideDate = appDetail.DECIDE_DATE,

                RoleType = appDetail.RIGHT_TYPE,
                MgrOuId = appDetail.MGR_OU_ID,
                MgrOuName = string.IsNullOrEmpty(appDetail.MGR_OU_ID) ? null : organizationList.FirstOrDefault(x => x.Value == appDetail.MGR_OU_ID)?.Label,
                RoleId = appDetail.RIGHT_ID,
                RoleName = appDetail.RIGHT_NAME,
                RoleKind = appDetail.RIGHT_KIND,
                RoleDesc = appDetail.RIGHT_DESC,

                ApplicantUserId = appDetail.USER_ID,
                ApplicantUserName = userInfo.UserName,

                IsWhiteListMark = appDetail.WLIST_MARK == "Y",
            };

            foreach (var item in jonintReviewList)
            {
                item.ReviewOuName = organizationList.FirstOrDefault(x => x.Value == item.ReviewOuId)?.Label;
            }

            result.JonintReviewList = jonintReviewList;

            if (result.IsWhiteListMark)
            {
                result.WhiteListEndDate = appDetail.WLIST_E_DATE.ToString();
                result.WhiteListStartDate = appDetail.WLIST_S_DATE.ToString();
            }

            return result;
        }
    }
}
