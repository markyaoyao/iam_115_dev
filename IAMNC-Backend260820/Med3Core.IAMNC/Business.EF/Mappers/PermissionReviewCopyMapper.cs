using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Business.Models.Dtos.IAMNC3050;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class PermissionReviewCopyMapper
    {
        public static PermissionReviewCopyDto MapFrom(Review3050Dto appDetail
           , IEnumerable<AppliedRolesEntity> appliedRoles
           , IEnumerable<AppliedUsersEntity> appliedUsers
           , List<ApplyStepDto> reviewRecords   
           , ApplyExmUserInfoEntity thisReviewer)
        {

            var data = reviewRecords.LastOrDefault();
            var result = new PermissionReviewCopyDto
            {
                // ThisReviewOrder = appDetail.NEXT_REVIEW_ORDER, // Review3050Dto 沒有 NEXT_REVIEW_ORDER 欄位
                ThisReviewOrderName = reviewRecords.LastOrDefault()?.ReviewOrderName,
                ApplyDate = appDetail.CreateDate, // Review3050Dto 使用 CreateDate 而非 APPLY_DATE
                ApplyNo = appDetail.ApplyNo,
                // SubmitBranchCode = appDetail.SUBMIT_BRANCH_CODE, // Review3050Dto 沒有 SUBMIT_BRANCH_CODE 欄位
                SubmitterId = appDetail.CreateUser, // Review3050Dto 使用 CreateUser 而非 SUBMIT_USER_ID
                SubmitterName = appDetail.CreateName, // Review3050Dto 使用 CreateName
                SystemId = appDetail.ApId, // Review3050Dto 使用 ApId 而非從 appliedRoles 取得
                // SubmitOuId = appDetail.SUBMIT_OU_ID, // Review3050Dto 沒有 SUBMIT_OU_ID 欄位
                // SubmitOuName = appliedUsers?.LastOrDefault(x => x.OU_ID == appDetail.SUBMIT_OU_ID)?.OU_NAME, // Review3050Dto 沒有 SUBMIT_OU_ID 欄位
                // ApplyType = appDetail.APPLY_TYPE, // Review3050Dto 沒有 APPLY_TYPE 欄位
                // MultiUserMark = appDetail.MULTI_USER_MARK == "Y", // Review3050Dto 沒有 MULTI_USER_MARK 欄位，但可從 ApplyCount 判斷
                MultiUserMark = appDetail.ApplyCount > 1,
                ApplyerId = appDetail.ApplyUserId, // Review3050Dto 使用 ApplyUserId 而非 APPLY_USER_ID
                ApplyerName = appDetail.ApplyUserName, // Review3050Dto 使用 ApplyUserName
                // ApplyDesc = appDetail.APPLY_DESC, // Review3050Dto 沒有 APPLY_DESC 欄位
                AppliedUsersCount = appliedUsers?.Count() ?? 0,
               /*
                AppliedUsers = appliedUsers?.Select(u => new AppliedUser
                {
                    UserId = u.USER_ID,
                    UserName = u.USER_NAME,
                    OuId = u.OU_ID,
                    OuName = u.OU_NAME,
                    ValidSDate = u.VALID_S_DATE,
                    ValidEDate = u.VALID_E_DATE
                }).ToList() ?? new List<AppliedUser>(),
               */
                AppliedRolesCount = appliedRoles?.Count() ?? 0,
                AppliedRoles = appliedRoles?.Select(r => new AppiedRoleDto
                {
                    Value = r.RIGHT_ID,
                    Label = r.ROLE_NAME,
                    IsSensitive = r.SENSITIVE_ROLE_MARK == "Y"
                }).ToList() ?? new List<AppiedRoleDto>(),
                // 需要將 ApplyStepDto 轉換為 ReviewStepDto
                ReviewRecords = reviewRecords?.Select(r => new ReviewStepDto
                {
                    ReviewOrder = r.ReviewOrder,
                    ReviewOrderName = r.ReviewOrderName,
                    ReviewBranchCode = r.ReviewBranchCode,
                    ReviewerId = r.ReviewerId,
                    ReviewerName = r.ReviewerName,
                    ReviewOuId = r.ReviewOuId,
                    OrgLevelId = r.OrgLevelId,
                    OrgLevelName = r.OrgLevelName,
                    ReviewComment = r.ReviewComment,
                    AgentMark = r.AgentMark,
                    Status = r.Status,
                    DecideMark = r.DecideMark,
                    StepNo = r.StepNo.ToString()
                }).ToList() ?? new List<ReviewStepDto>(),

                // IsDecisionAuthorized = appDetail.NEXT_REVIEW_ORDER == "B1" && int.TryParse(thisReviewer.APPRO_LEVEL, out var orgLevelIdInt) && orgLevelIdInt <= 51, // Review3050Dto 沒有 NEXT_REVIEW_ORDER，ApplyExmUserInfoEntity 使用 APPRO_LEVEL 而非 ORG_LEVEL_ID
                IsDecisionAuthorized = int.TryParse(thisReviewer.APPRO_LEVEL, out var approLevelInt) && approLevelInt <= 51,

                // IdEnable = appDetail.ID_ENABLE == "Y", // Review3050Dto 沒有 ID_ENABLE 欄位
                // SDate = appDetail.SDATE, // Review3050Dto 沒有 SDATE 欄位
                // EDate = appDetail.EDATE, // Review3050Dto 沒有 EDATE 欄位
                // CopyOuId = appDetail.COPY_OU_ID, // Review3050Dto 沒有 COPY_OU_ID 欄位
                CopyOuId = appDetail.FromOuId, // Review3050Dto 使用 FromOuId 作為複製來源組織單位
                // CopyOuName = appliedUsers?.LastOrDefault(x => x.OU_ID == appDetail.COPY_OU_ID)?.OU_NAME, // Review3050Dto 沒有 COPY_OU_ID 欄位
                // CopyUserId = appDetail.COPY_USER_ID, // Review3050Dto 沒有 COPY_USER_ID 欄位
                CopyUserId = appDetail.FromUserId, // Review3050Dto 使用 FromUserId 作為複製來源帳號
                // UserRoleBranchCode = appDetail.USER_ROLE_BRANCH_CODE, // Review3050Dto 沒有 USER_ROLE_BRANCH_CODE 欄位
                CopyType = appDetail.CopyType,
            };

            return result;
        }

    }
}
