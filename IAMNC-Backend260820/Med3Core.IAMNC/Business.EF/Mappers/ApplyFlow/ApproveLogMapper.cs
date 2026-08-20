using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Enums;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApproveLogMapper
    {
        public static List<ApplyStepDto> MapFrom(IEnumerable<ApplyExmProLogEntity> entity, IEnumerable<ApplyPxxtCodeEntity> reviewOrderNames, Dictionary<string, ReviewStatusEnum> reviewStatus)
        {
            return entity                   
                   .OrderBy(row => row.SEQ_NO) //?? int.MaxValue)
                   .Select(row => new ApplyStepDto
                   {
                      
                     ReviewOrder = row.REVIEW_ORDER,
                     SeqNo=row.SEQ_NO.ToString(),
                     StepNo = row.STEP_NO ,
                     ApplyDate=row.APPLY_DATE,
                     ReviewOrderName = reviewOrderNames.FirstOrDefault(x => x.CODE == row.REVIEW_ORDER)?.CODE_CNAME ?? string.Empty,
                     ReviewerId = row.REVIEW_USER_ID,
                 
                       
                     ReviewerName = "",
                     ReviewOuId = row.REVIEW_OU_ID,
                     //ReviewOuName = "",
                     ReviewComment = row.REVIEW_COMMENT,
                     AgentMark = row.REVIEW_USER_ID == row.REVIEW_MGR_ID ? false : true,
                     //AddTime = row.ADD_TIME,
                     // 修正：先檢查 null 再調用 TryGetValue
                    Status = !string.IsNullOrEmpty(row.DECIDE_MARK) && reviewStatus.TryGetValue(row.DECIDE_MARK, out var mappedStatus)
                          ? mappedStatus.ToString()
                          : ReviewStatusEnum.pending.ToString(),
                    DecideMark = row.DECIDE_MARK switch
                    {
                     "0" => "0 申請",
                     "1" => "1 同意",
                     "2" => "2 不同意",
                     "5" => "5 呈上級決行",
                        null => string.Empty,  // 新增：處理 null 情況
                    _ => row.DECIDE_MARK
                   }
                  }).ToList();

                        
        }
    }
}