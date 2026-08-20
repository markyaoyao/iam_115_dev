using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public static class PermissionReviewDetailMapper
    {
        public static PermissionReviewDetailDto MapFrom( ApplicationDetailEntity appDetail
            , IEnumerable<AppliedRolesEntity> appliedRoles
            , IEnumerable<AppliedUsersEntity> appliedUsers
            , List<ReviewStepDto> reviewRecords
            , FlowUserInfoEntity thisReviewer)
        {

            var data = reviewRecords.LastOrDefault();
            var result = new PermissionReviewDetailDto
            {
                ThisReviewOrder = appDetail.NEXT_REVIEW_ORDER,
                ThisReviewOrderName = reviewRecords.LastOrDefault(x => x.ReviewOrder == appDetail.NEXT_REVIEW_ORDER)?.ReviewOrderName,
                ApplyDate = appDetail.APPLY_DATE,
                ApplyNo = appDetail.APPLY_NO,
                SubmitBranchCode = appDetail.SUBMIT_BRANCH_CODE,
                SubmitterId = appDetail.SUBMIT_USER_ID,
                SubmitterName = reviewRecords.FirstOrDefault(x => x.ReviewerId == appDetail.SUBMIT_USER_ID)?.ReviewerName,
                SystemId = appliedRoles.FirstOrDefault()?.SYSTEM_CODE,
                SubmitOuId = appDetail.SUBMIT_OU_ID,
                SubmitOuName = appliedUsers.LastOrDefault(x => x.OU_ID == appDetail.SUBMIT_OU_ID)?.OU_NAME,
                ApplyType = appDetail.APPLY_TYPE,
                MultiUserMark = appDetail.MULTI_USER_MARK == "Y",
                ApplyerId = appDetail.APPLY_USER_ID,
                ApplyerName = appliedUsers.FirstOrDefault(x => x.USER_ID == appDetail.APPLY_USER_ID)?.USER_NAME,
                ApplyDesc = appDetail.APPLY_DESC,
                AppliedUsersCount = appliedUsers?.Count() ?? 0,
                AppliedUsers = appliedUsers?.Select(u => new AppliedUser
                {
                    UserId = u.USER_ID,
                    UserName = u.USER_NAME,
                    OuId = u.OU_ID,
                    OuName = u.OU_NAME,
                    ValidSDate = u.VALID_S_DATE,
                    ValidEDate = u.VALID_E_DATE
                }).ToList() ?? new List<AppliedUser>(),

                AppliedRolesCount = appliedRoles?.Count() ?? 0,
                AppliedRoles = appliedRoles?.Select(r => new AppiedRoleDto
                {
                    Value = r.RIGHT_ID,
                    Label = r.ROLE_NAME,
                    IsSensitive = r.SENSITIVE_ROLE_MARK == "Y"
                }).ToList() ?? new List<AppiedRoleDto>(),
                ReviewRecords = reviewRecords ?? new List<ReviewStepDto>(),
                //IsDecisionAuthorized = reviewRecords.LastOrDefault() is { ReviewOrder: "B1", OrgLevelId: var orgLevelId }
                //                       && int.TryParse(orgLevelId, out var orgLevelIdInt) && orgLevelIdInt <= 51, // 登入者的職等必須小於等於51

                IsDecisionAuthorized = appDetail.NEXT_REVIEW_ORDER == "B1" && int.TryParse(thisReviewer.ORG_LEVEL_ID, out var orgLevelIdInt) && orgLevelIdInt <= 51,

                IdEnable = appDetail.ID_ENABLE == "Y" ? true : false,
                SDate = appDetail.SDATE,
                EDate = appDetail.EDATE,
                CopyOuId = appDetail.COPY_OU_ID,
                CopyOuName = appliedUsers.LastOrDefault(x => x.OU_ID == appDetail.COPY_OU_ID)?.OU_NAME,
                CopyUserId = appDetail.COPY_USER_ID,
                UserRoleBranchCode = appDetail.USER_ROLE_BRANCH_CODE,
                CopyType = appDetail.CopyType,
            };

            return result;
        }
    }
}
