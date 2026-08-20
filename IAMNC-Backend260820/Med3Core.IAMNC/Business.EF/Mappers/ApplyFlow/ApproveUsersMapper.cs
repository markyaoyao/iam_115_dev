using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class ApproveUsersMapper
    {
        public static List<ApplyUsersDto> MapFrom(IEnumerable<AppliedUsersEntity> entities)
        {
            return entities.Select(entity => new ApplyUsersDto
            {
                BranchCode = entity.BRANCH_CODE,
                UserId = entity.USER_ID,
                UserName = entity.USER_NAME,
                OuId = entity.OU_ID,
                OuName = entity.OU_NAME
            }).ToList();
        }
    }
}