using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public static class ApplyFlowUserInfoMapper
    {
        public static UserWithOrgIdDto MapFrom(ApplyExmUserInfoEntity entity)
        {
            return new UserWithOrgIdDto
            {
                BranchCode = entity.BRANCH_CODE,
                UserId = entity.USER_ID,
                UserName = entity.USER_NAME,
                OrgLevelId = entity.APPRO_LEVEL,
                OuId = entity.OU_ID,
                OuName = entity.OU_NAME
            };
        }
    }
}