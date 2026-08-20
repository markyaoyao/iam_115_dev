using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ReviewerInfoMapper
    {
        public static ReviewerInfoDto MapFrom(FlowUserInfoEntity entities)
        {
            return new ReviewerInfoDto
            {
                UserId = entities.USER_ID,
                UserName = entities.USER_NAME,
                OrgName = entities.ORG_NAME,
                OrgLevelId = entities.ORG_LEVEL_ID,
                OuId = entities.HR_OU_ID,
                OuName = entities.HR_OU_NAME,
            };
        }
    }
}