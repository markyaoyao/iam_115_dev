using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Enums;
using Med3Core.IAMNC.Infrastructure.Interface;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public static class CustomRoleApplicationDetailMapper
    {
        public static CustomRoleApplicationDetailDto MapFrom(
            CustomRoleAppFunEntity? data,
            IEnumerable<CustomFunctionEntity?>? funDetails,
            List<UserWithOrgIdDto> userInfo,
            IEnumerable<OrganizationEntity> jointReviewList,
            List<JonintReviewListDto> jonintReviewOrderList,
            Dictionary<string, string> reviewOrderMap,
            Dictionary<string, string> decideMarkMap
        )
        {
            var dto = ApplicationMapperHelper.CreateBaseApplicationDto(
                data,
                funDetails,
                userInfo,
                d => d.SUBMIT_USER_ID,
                d => d.SUBMIT_OU_ID,
                d => d.APPLY_NO,
                d => d.APPLY_TYPE,
                d => d.APPLY_DESC,
                d => d.APPLY_DATE,
                d => d.SUBMIT_BRANCH_CODE,
                d => d.SYSTEM_CODE,
                d => d.NEXT_REVIEW_ORDER,
                d => d.RIGHT_TYPE,
                d => d.RIGHT_KIND,
                d => d.RIGHT_ID,
                d => d.RIGHT_NAME,
                d => d.RIGHT_DESC
            );

            // 加入ButtonId轉換邏輯

            if (dto.FunctionList != null || dto.FunctionList.Count > 0)
            {
                //int count = Math.Min(dto.FunctionList.Count, funDetails.Count);

                var funDetailsList = funDetails.ToList();

                for ( var i = 0; i < dto.FunctionList.Count; i++)
                {                    
                       dto.FunctionList[i].ButtonId= funDetailsList[i].BUTTON_ID?.ToList() ?? new List<string>();
                }
            }

            // 流程階段對照：currentFlowOrder 保留代碼(如 A1)，currentFlowOrderName 存放中文名稱(如 單位主管審查中)
            if (!string.IsNullOrEmpty(dto.CurrentFlowOrder))
            {
                if (reviewOrderMap.TryGetValue(dto.CurrentFlowOrder, out var orderName))
                {
                    if (dto.CurrentFlowOrder == ReviewFlowKeyEnums.Completed.GetReviewFlowKey())
                    {
                        dto.CurrentFlowOrderName = orderName;
                    }
                    else
                    {
                        dto.CurrentFlowOrderName = orderName + "審查中";
                    }
                }

                //if (dto.CurrentFlowOrder == "Z")
                //{
                //    dto.CurrentFlowOrderName = "結束流程";
                //}
                //else if (reviewOrderMap.TryGetValue(dto.CurrentFlowOrder, out var orderName))
                //{
                //    dto.CurrentFlowOrderName = orderName + "審查中";
                //}
            }

            // 核定註記對照：DecideMark 保留代碼(如 1)，DecideMarkName 存放中文名稱(如 同意)
            if (!string.IsNullOrEmpty(data.DECIDE_MARK) && decideMarkMap.TryGetValue(data.DECIDE_MARK, out var markName))
            {
                dto.DecideMark = data.DECIDE_MARK;
                dto.DecideMarkName = markName;
                dto.DecideDate = data.DECIDE_DATE;
            }

            if(dto.JointReviewList!= null || dto.JointReviewList.Count > 0)
            {
                // 會審單位
                dto.JointReviewList = jointReviewList
                    .Select(entity => new OrganizationDto
                    {
                        OuId = entity.OU_ID,
                        OuName = entity.OU_NAME,
                    })
                    .ToList();
            }

            if(dto.jonintReviewOrderList != null || dto.jonintReviewOrderList.Count > 0)
            {
                dto.jonintReviewOrderList = jonintReviewOrderList;
            }

            return dto;
        }
    }
}