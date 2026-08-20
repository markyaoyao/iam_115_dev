using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Domain.Entity;
using static Med3Core.IAMNC.Business.Models.Common.ErrorCodes;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public static class ApplicationMapperHelper
    {
        /// <summary>
        /// 共用的用戶信息查找邏輯
        /// </summary>
        public static (string submitterName, string submitOuName, string? applyerName) GetUserNames(
            List<UserWithOrgIdDto> userInfo,
            string submitterId, string submitOuId, 
            string? applyerId, string? applyOuId)
        {
            var submitterInfo = userInfo.FirstOrDefault(u =>
                (u.UserId ?? "") == submitterId &&
                (u.OuId ?? "") == submitOuId);

            string? applyerName = null;
            if (!string.IsNullOrEmpty(applyerId)&& !string.IsNullOrEmpty(applyOuId))
            {
                var applyerInfo = userInfo.FirstOrDefault(u =>
                    (u.UserId ?? "") == applyerId &&
                    (u.OuId ?? "") == applyOuId);
                applyerName = applyerInfo?.UserName ?? "";
            }

            return (
                submitterInfo?.UserName ?? "",
                submitterInfo?.OuName ?? "",
                applyerName
            );
        }

        /// <summary>
        /// 共用的角色映射邏輯
        /// </summary>
        public static List<AppiedRoleDto> MapAppliedRoles(IEnumerable<AppliedRolesEntity> appiedRoleEntities)
        {
            return appiedRoleEntities.Select(r => new AppiedRoleDto
            {
                Value = r.RIGHT_ID,
                Label = (r.SENSITIVE_ROLE_MARK == "Y" ? "*" : " ") + $"{r.RIGHT_ID}-{r.ROLE_NAME}",
                IsSensitive = r.SENSITIVE_ROLE_MARK == "Y"
            }).ToList();
        }

        /// <summary>
        /// 共用的基礎欄位映射邏輯
        /// </summary>
        public static ApplicationRecordDetailDto CreateBaseApplicationDto<T>(
            T data,
            IEnumerable<AppliedRolesEntity> appiedRoleEntities,
            List<UserWithOrgIdDto> userInfo,
            Func<T, string> submitUserIdSelector,
            Func<T, string> submitOuIdSelector,
            Func<T, string> applyUserIdSelector,
            Func<T, string> applyOuIdSelector,
            Func<T, string> applyNoSelector,
            Func<T, string> applyTypeSelector,
            Func<T, string> applyDescSelector,
            Func<T, string> applyDateSelector,
            Func<T, string> submitBranchCodeSelector,
            Func<T, string> applyBranchCodeSelector,
            Func<T, string> multiUserMarkSelector,
            Func<T, string> nextReviewOrderSelector,
            Func<T, string> userRoleBranchCode)
        {
            // 基礎欄位
            var submitterId = submitUserIdSelector(data) ?? "";
            var submitOuId = submitOuIdSelector(data) ?? "";
            var applyerId = applyUserIdSelector(data) ?? "";
            var applyOuId = applyOuIdSelector(data) ?? "";

            // 取得使用者資訊
            var (submitterName, submitOuName, applyerName) = GetUserNames(
                userInfo, submitterId, submitOuId, applyerId, applyOuId);

            return new ApplicationRecordDetailDto
            {
                ApplyNo = applyNoSelector(data) ?? "",
                ApplyType = applyTypeSelector(data) ?? "",
                ApplyDesc = applyDescSelector(data) ?? "",
                ApplyDate = applyDateSelector(data) ?? "",

                SubmitBranchCode = submitBranchCodeSelector(data) ?? "",
                SubmitterId = submitterId,
                SubmitterName = submitterName,
                SubmitOuId = submitOuId,
                SubmitOuName = submitOuName,

                ApplyerId = applyerId,
                ApplyerName = applyerName,
                ApplyOuId = applyOuId,
                ApplyBranchCode = applyBranchCodeSelector(data) ?? "",

                SystemId = appiedRoleEntities.FirstOrDefault()?.SYSTEM_CODE ?? "",
                MultiUserMark = multiUserMarkSelector(data) == "Y",
                currentFlowOrder = nextReviewOrderSelector(data) ?? "",
                DecideDate = null,
                DecideMark = null,
                UserRoleBranchCode = userRoleBranchCode(data) ?? "",
                AppliedRoles = MapAppliedRoles(appiedRoleEntities)
            };
        }

        /// <summary>
        /// 自訂角色申請城市映射邏輯
        /// </summary>
        public static List<CustomFunctionDto> MapAppliedFuns(IEnumerable<CustomFunctionEntity> appiedFunEntities)
        {
            return appiedFunEntities.Select(f => new CustomFunctionDto
            {
                FunctionId = f.RIGHT_ID,
                FunctionName = f.RIGHT_NAME,
                FunctionDesc = f.RIGHT_DESC,
                IsSensitiveMark = f.SENSITIVE_FUN_FLAG == "Y",
                DataTxtMark = f.DATA_TXT_MARK ?? "",
                MgrOuId = f.MGR_OU_ID != null ? new List<string> { f.MGR_OU_ID } : null
            }).ToList();
        }


        /// <summary>
        /// 自訂角色共用基礎欄位映射
        /// </summary>
        public static CustomRoleApplicationDetailDto CreateBaseApplicationDto<T>(
            T data,
            IEnumerable<CustomFunctionEntity> funDetails,
            List<UserWithOrgIdDto> userInfo,
            Func<T, string> submitUserIdSelector,
            Func<T, string> submitOuIdSelector,
            Func<T, string> applyNoSelector,
            Func<T, string> applyTypeSelector,
            Func<T, string> applyDescSelector,
            Func<T, string> applyDateSelector,
            Func<T, string> submitBranchCodeSelector,
            Func<T, string> systemIdSelector,
            Func<T, string> nextReviewOrderSelector,
            Func<T, string> roleTypeSelector,
            Func<T, string> roleKindSelector,
            Func<T, string> roleIdSelector,
            Func<T, string> roleNameSelector,
            Func<T, string> roleDescSelector
        )
        {
            var submitterId = submitUserIdSelector(data) ?? "";
            var submitOuId = submitOuIdSelector(data) ?? "";

            var (submitterName, submitOuName, _) = GetUserNames(
                userInfo, submitterId, submitOuId, null , null);

            return new CustomRoleApplicationDetailDto
            {
                ApplyNo = applyNoSelector(data) ?? "",
                ApplyType = applyTypeSelector(data) ?? "",
                ApplyDesc = applyDescSelector(data) ?? "",
                ApplyDate = applyDateSelector(data) ?? "",
                SubmitBranchCode = submitBranchCodeSelector(data) ?? "",
                SubmitterId = submitterId,
                SubmitterName = submitterName,
                SubmitOuId = submitOuId,
                SubmitOuName = submitOuName,
                SystemId = systemIdSelector(data) ?? "",
                CurrentFlowOrder = nextReviewOrderSelector(data) ?? "",
                DecideDate = null,
                DecideMark = null,
                RoleType = roleTypeSelector(data) ?? "",
                RoleKind = roleKindSelector(data) ?? "",
                RoleId = roleIdSelector(data) ?? "",
                RoleName = roleNameSelector(data) ?? "",
                RoleDesc = roleDescSelector(data) ?? "",
                FunctionList = MapAppliedFuns(funDetails)
            };
        }
    }
}
