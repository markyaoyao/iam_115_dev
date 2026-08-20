using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ReviewFlowMapper
    {
        public static ReviewStepDto MapFrom(string reviewOrder, ReviewerInfoDto reviewer, IEnumerable<PxxtCodeEntity> reviewOrderNames, bool isFirstPending)
        {
            return new ReviewStepDto
            {
                ReviewOrder = reviewOrder,
                ReviewOrderName = reviewOrderNames.FirstOrDefault(x => x.CODE == reviewOrder)?.CODE_CNAME ?? string.Empty,
                ReviewerName = reviewOrder == "AX" ? string.Empty : reviewer.UserName,
                ReviewOuName = reviewer.OuName,
                Status = isFirstPending ? "pending" : "default"
            }; 
        }
    }
}