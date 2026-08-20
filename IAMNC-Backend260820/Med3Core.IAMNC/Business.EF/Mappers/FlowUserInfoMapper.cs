using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity.ReviewFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public static class FlowUserInfoMapper
    {
        public static UserWithOrgIdDto MapFrom(FlowUserInfoEntity entity)
        {
            return new UserWithOrgIdDto
            {
                BranchCode = entity.BRANCH_CODE,
                UserId = entity.USER_ID,
                UserName = entity.USER_NAME,
                OrgLevelId = entity.ORG_LEVEL_ID,
                OuId = entity.HR_OU_ID,
                OuName = entity.HR_OU_NAME
            };
        }
    }
}