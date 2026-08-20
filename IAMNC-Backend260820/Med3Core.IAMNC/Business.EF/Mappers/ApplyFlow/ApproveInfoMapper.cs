using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity.ApplyFlow;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApproveInfoMapper
    {
        public static ApproverInfoDto MapFrom(ApplyExmUserInfoEntity entities)
        {
            return new ApproverInfoDto
            {
                UserId = entities.USER_ID,
                UserName = entities.USER_NAME,
                OrgName = entities.OU_NAME,
                OrgLevelId = entities.APPRO_LEVEL,
                OuId = entities.OU_ID
                
            };
        }
    }
}