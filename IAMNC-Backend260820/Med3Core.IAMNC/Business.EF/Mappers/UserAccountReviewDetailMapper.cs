using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class UserAccountReviewDetailMapper
    {
        public static UserAccountReviewDetailDto MapFrom(ApplicationDetailEntity appDetail, List<ReviewStepDto> reviewRecords, List<UserWithOrgIdDto> allUserInfos
            , FlowUserInfoEntity thisReviewer, List<OptionDto> organizationList)
        {
            // 取得填表人資訊
            var submitterInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.SUBMIT_USER_ID);
            // 取得申請人資訊
            var applyUserInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.APPLY_USER_ID);
            // 取得主管資訊
            var mgrUserInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.MGR_USER_ID);

            var lastStep = reviewRecords.LastOrDefault();

            // 取得填表人資訊
            var result = new UserAccountReviewDetailDto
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
                UserId = appDetail.USER_ID,
                UserName = appDetail.USER_NAME,
                UserKind = appDetail.USER_KIND,
                UserOuId = appDetail.APPLY_OU_ID,
                UserOuName = string.IsNullOrEmpty(appDetail.APPLY_OU_ID) ? "" : organizationList.FirstOrDefault(x => x.Value == appDetail.APPLY_OU_ID).Label,
                //UserMgrId = mgrUserInfo.UserId,
                //UserMgrName = mgrUserInfo.UserName,
                UserDesc = appDetail.USER_DESC,
                // ' 帳號有效期間 迄日：若申請日期為12月~5月，則為大於申請日之6月30日，例如"110/12/5"申請，則預設迄日為"111/6/30";
                // ' 若申請日期為6月~11月，則預設日期為申請日年度之12月31日，例如"110/8/5"申請，則預設迄日為"111/12/31"。

                //For 2030 使用者代號/名稱
                ApplicantUserId = appDetail.USER_ID,
                ApplicantUserName = appDetail.USER_NAME,

                AccountStartDate = appDetail.SDATE.ToString(),
                AccountEndDate = appDetail.EDATE.ToString(),
                IsPassWordChanged = appDetail.RESET_PWD_MARK == "Y",
                IsWhiteListMark = appDetail.WLIST_MARK == "Y",

                PrinterGroup = appDetail.PRINTER_GROUP,
            };

            if (result.IsWhiteListMark)
            {
                result.WhiteListEndDate = appDetail.WLIST_E_DATE.ToString();
                result.WhiteListStartDate = appDetail.WLIST_S_DATE.ToString();
            }

            return result;
        }
    }
}