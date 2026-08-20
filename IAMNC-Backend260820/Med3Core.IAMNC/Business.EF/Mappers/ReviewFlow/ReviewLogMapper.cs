using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Domain.Enums;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ReviewLogMapper
    {
        public static List<ReviewStepDto> MapFrom(IEnumerable<ExmProLogEntity> entity, IEnumerable<PxxtCodeEntity> reviewOrderNames, Dictionary<string, ReviewStatusEnum> reviewStatus)
        {
            return entity
                .OrderBy(row => DateTime.Parse(row.ADD_TIME))
                .Select(row => new ReviewStepDto
                {
                    ReviewOrder = row.REVIEW_ORDER,
                    StepNo = row.STEP_NO,
                    ReviewOrderName = reviewOrderNames.FirstOrDefault(x => x.CODE == row.REVIEW_ORDER)?.CODE_CNAME ?? string.Empty,
                    ReviewerId = row.EXEC_USER_ID,
                    ReviewerName = row.EXEC_USER_NAME,
                    ReviewOuId = row.EXEC_OU_ID,
                    ReviewOuName = row.EXEC_OU_NAME,
                    ReviewComment = row.REVIEW_COMMENT,
                    AgentMark = row.EXEC_USER_ID == row.REVIEW_MGR_ID ? false : true, //是否為代理人
                    AddTime = row.ADD_TIME,
                    Status = reviewStatus.TryGetValue(row.DECIDE_MARK, out var mappedStatus) ? mappedStatus.ToString() : ReviewStatusEnum.pending.ToString(),
                    DecideMark = row.DECIDE_MARK switch
                    {
                        "0" => "0 申請",
                        "1" => "1 同意",
                        "2" => "2 不同意",
                        "H" => "H 呈上級決行",
                        _ => row.DECIDE_MARK
                    }
                }).ToList();
        }
    }
}