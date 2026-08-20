using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class UserAccountApplyDetailMapper
    {
        public static UserAccountApplyDetailDto MapFrom(ApplyApplicationDetailEntity appDetail, List<ApplyStepDto> reviewRecords, List<UserWithOrgIdDto> allUserInfos
            , ApplyExmUserInfoEntity thisReviewer, List<OptionDto> organizationList)
        {
            try
            {

                // 取得填表人資訊
               // var submitterInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.SUBMIT_USER_ID);
               // if (submitterInfo == null) throw new Exception($"找不到填表人資訊: {appDetail.SUBMIT_USER_ID}");
                // 取得申請人資訊
                var applyUserInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.APPLY_USER_ID);
                // 取得主管資訊
                var mgrUserInfo = allUserInfos.FirstOrDefault(x => x.UserId == appDetail.MGR_USER_ID);

                var lastStep = reviewRecords.LastOrDefault();

                // 針對 organizationList
                

                // 取得填表人資訊
                var result = new UserAccountApplyDetailDto
                {
                    ThisReviewOrder = appDetail.NEXT_REVIEW_ORDER,
                   // ThisReviewOrderName = reviewRecords.LastOrDefault(x => x.ReviewOrder == appDetail.NEXT_REVIEW_ORDER)?.ReviewOrderName,
                    ApplyDate = appDetail.APPLY_DATE,
                    ApplyNo = appDetail.APPLY_NO,                   
                    SubmitBranchCode = appDetail.SUBMIT_BRANCH_CODE,
                    SubmitterId = appDetail.SUBMIT_USER_ID,//submitterInfo.Userd,                  
                    SubmitOuId = appDetail.SUBMIT_OU_ID,                   
                    ReviewRecords = reviewRecords ?? new List<ApplyStepDto>(),

                    // 當目前審查階級為B1 且登入者職等小於等於51，則有權限決行。
                    //IsDecisionAuthorized = appDetail.NEXT_REVIEW_ORDER == "B1" && lastStep != null && int.TryParse(lastStep.OrgLevelId, out var orgLevelIdInt) && orgLevelIdInt <= 51,
                    IsDecisionAuthorized = int.TryParse(thisReviewer.APPRO_LEVEL, out var orgLevelIdInt) && orgLevelIdInt <= 51,
                    // 使用者申請資訊
                    ApplyDesc = appDetail.APPLY_DESC,
                    ApplyType = appDetail.APPLY_TYPE,
                    UserId = appDetail.USER_ID,
                    UserName = appDetail.USER_NAME,
                    UserKind = appDetail.USER_KIND,
                    UserOuId = appDetail.APPLY_OU_ID,
                    UserBranchCode = appDetail.APPLY_BRANCH_CODE,
                    UserApproLevel= appDetail.USER_APPRO_LEVEL,
                    UserDesc = appDetail.USER_DESC,
                    UserMgrId= appDetail.MGR_USER_ID,
                    ValidEDate= appDetail.VALID_EDATE ,
                    ValidSDate= appDetail.VALID_SDATE ,                   
                    WListMark = string.IsNullOrWhiteSpace(appDetail.WLIST_MARK) ? false : appDetail.WLIST_MARK == "Y",
                    UserEmail = appDetail.USER_EMAIL,
                    PrinterGroup = appDetail.PRINTER_GROUP,
                };

                if (result.WListMark)
                {
                    result.WListEDate  = appDetail.WLIST_E_DATE.ToString();
                    result.WListSDate = appDetail.WLIST_S_DATE.ToString();
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception($"UserAccountApplyDetailMapper.MapFrom 發生錯誤: {ex.Message}");
            }
          
        }
    }
}