using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ApplyFlowDtos;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApproveFlowMapper
    {
        public static ApplyStepDto MapFrom(string reviewOrder, ApproverInfoDto reviewer, IEnumerable<ApplyPxxtCodeEntity> reviewOrderNames, bool isFirstPending)
        {
            return new ApplyStepDto
            {
                ReviewOrder = reviewOrder,
                //ApplyDate= reviewer.ApplyDate,

                //ReviewOrderName = reviewOrderNames.FirstOrDefault(x => x.CODE == reviewOrder)?.CODE_CNAME ?? string.Empty,
                ReviewerName = reviewOrder == "AX" ? string.Empty : reviewer.UserName,
                //ReviewOuName = reviewer.OuName,
                Status = isFirstPending ? "pending" : "default"
            }; 
        }
    }
}