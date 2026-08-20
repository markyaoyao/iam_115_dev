using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Enums;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApplicationDetailMapper
    {
        /// <summary>
        /// 將 Entity 轉換為 DTO，並進行日期格式化與代碼對照
        /// </summary>
        /// <param name="data">申請單明細 Entity</param>
        /// <param name="appiedRoleEntities">申請的角色列表</param>
        /// <param name="userInfo">使用者資訊</param>
        /// <param name="reviewOrderMap">流程階段對照字典 (key: 代碼, value: 中文名稱)</param>
        /// <param name="decideMarkMap">核定註記對照字典 (key: 代碼, value: 中文名稱)</param>
        /// <returns></returns>
        public static ApplicationRecordDetailDto MapFrom(
            ApplicationDetailEntity data, 
            IEnumerable<AppliedRolesEntity> appiedRoleEntities, 
            List<UserWithOrgIdDto> userInfo,
            Dictionary<string, string> reviewOrderMap,
            Dictionary<string, string> decideMarkMap)
        {
            var dto = ApplicationMapperHelper.CreateBaseApplicationDto(
                data,
                appiedRoleEntities,
                userInfo,
                d => d.SUBMIT_USER_ID,
                d => d.SUBMIT_OU_ID,
                d => d.APPLY_USER_ID,
                d => d.APPLY_OU_ID,
                d => d.APPLY_NO,
                d => d.APPLY_TYPE,
                d => d.APPLY_DESC,
                d => d.APPLY_DATE,
                d => d.SUBMIT_BRANCH_CODE,
                d => d.APPLY_BRANCH_CODE,
                d => d.MULTI_USER_MARK,
                d => d.NEXT_REVIEW_ORDER,
                d => d.USER_ROLE_BRANCH_CODE
            );

            // 流程階段對照：currentFlowOrder 保留代碼(如 A1)，currentFlowOrderName 存放中文名稱(如 單位主管審查中)
            if (!string.IsNullOrEmpty(dto.currentFlowOrder))
            {
                if (reviewOrderMap.TryGetValue(dto.currentFlowOrder, out var orderName))
                {
                    if (dto.currentFlowOrder == ReviewFlowKeyEnums.Completed.GetReviewFlowKey())
                    {
                        dto.currentFlowOrderName = orderName;
                    }
                    else
                    {
                        dto.currentFlowOrderName = orderName + "審查中";
                    }
                }

                //if (dto.currentFlowOrder == "Z")
                //{
                //    dto.currentFlowOrderName = "結束流程";
                //}
                //else if (reviewOrderMap.TryGetValue(dto.currentFlowOrder, out var orderName))
                //{
                //    dto.currentFlowOrderName = orderName + "審查中";
                //}
            }

            // 核定註記對照：DecideMark 保留代碼(如 1)，DecideMarkName 存放中文名稱(如 同意)
            if (!string.IsNullOrEmpty(data.DECIDE_MARK) && decideMarkMap.TryGetValue(data.DECIDE_MARK, out var markName))
            {
                dto.DecideMark = data.DECIDE_MARK;
                dto.DecideMarkName = markName;
                dto.DecideDate = data.DECIDE_DATE;
            }

            return dto;
        }
    }
}