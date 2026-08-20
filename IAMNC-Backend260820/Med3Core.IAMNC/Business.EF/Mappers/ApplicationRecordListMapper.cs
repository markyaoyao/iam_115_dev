using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Enums;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApplicationRecordListMapper
    {
        /// <summary>
        /// 將 Entity 轉換為 DTO，並進行日期格式化與代碼對照
        /// </summary>
        /// <param name="data">申請單列表 Entity</param>
        /// <param name="userInfo">使用者資訊</param>
        /// <param name="reviewOrderMap">流程階段對照字典 (key: 代碼, value: 中文名稱)</param>
        /// <param name="decideMarkMap">核定註記對照字典 (key: 代碼, value: 中文名稱)</param>
        /// <returns></returns>
        public static List<ApplicationRecordListDto> MapFrom(
            IEnumerable<ApplicationListEntity> data,
            List<UserWithOrgIdDto> userInfo,
            Dictionary<string, string> reviewOrderMap,
            Dictionary<string, string> decideMarkMap)
        {
            var userInfoMap = userInfo
                .Where(u => !string.IsNullOrEmpty(u.UserId))
                .ToDictionary(
                    u => u.UserId ?? "",
                    u => u.UserName ?? "",
                    StringComparer.OrdinalIgnoreCase
                );

            var result = new List<ApplicationRecordListDto>();
            foreach (var row in data)
            {
                var applyNo = row.APPLY_NO;
                var applyDate = row.APPLY_DATE;
                var applyType = row.APPLY_TYPE;
                var submitUserId = row.SUBMIT_USER_ID;
                var submitterName = userInfoMap.TryGetValue(submitUserId, out var name) && !string.IsNullOrEmpty(name) ? name : submitUserId;
                var currentFlowOrder = row.NEXT_REVIEW_ORDER;
                var decideMark = row.DECIDE_MARK == "0" ? null : row.DECIDE_MARK;
                var decideDate = row.DECIDE_DATE;

                // 流程階段對照：currentFlowOrder 保留代碼(如 A1)，currentFlowOrderName 存放中文名稱(如 單位主管審查中)
                string? currentFlowOrderName = null;
                if (!string.IsNullOrEmpty(currentFlowOrder))
                {
                    if(reviewOrderMap.TryGetValue(currentFlowOrder, out var orderName))
                    {
                        if (currentFlowOrder == ReviewFlowKeyEnums.Completed.GetReviewFlowKey())
                        {
                        currentFlowOrderName = orderName;
                        }
                        else
                        {
                            currentFlowOrderName = orderName + "審查中";
                        }
                    }

                    //if (currentFlowOrder == "Z")
                    //{
                    //    currentFlowOrderName = "結束流程";
                    //}
                    //else if (reviewOrderMap.TryGetValue(currentFlowOrder, out var orderName))
                    //{
                    //    currentFlowOrderName = orderName + "審查中";
                    //}
                }

                // 核定註記對照：DecideMark 保留代碼(如 1)，DecideMarkName 存放中文名稱(如 同意)
                string? decideMarkName = null;
                if (!string.IsNullOrEmpty(decideMark) && decideMarkMap.TryGetValue(decideMark, out var markName))
                {
                    decideMarkName = markName;
                }

                result.Add(new ApplicationRecordListDto
                {
                    ApplyNo = applyNo,
                    ApplyDate = applyDate,
                    SubmitterId = submitUserId,
                    SubmitterName = submitterName,
                    CurrentFlowOrder = currentFlowOrder,
                    CurrentFlowOrderName = currentFlowOrderName,
                    DecideMark = decideMark,
                    DecideMarkName = decideMarkName,
                    DecideDate = decideDate,
                });
            }

            return result;
        }
    }
}