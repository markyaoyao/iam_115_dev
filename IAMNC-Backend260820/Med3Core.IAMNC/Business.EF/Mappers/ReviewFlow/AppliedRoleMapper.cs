using Med3Core.IAMNC.Business.EF.Domain;
using Med3Core.IAMNC.Business.Models.ReviewFlowDtos;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class AppliedRoleMapper
    {
        public static List<AppliedRoleDto> MapFrom(IEnumerable<AppliedRolesEntity> entities)
        {
            return entities.Select(entity => new AppliedRoleDto
            {
                RightId = entity.RIGHT_ID,
                RoleName = entity.ROLE_NAME,
                RoleFunType = entity.ROLE_FUN_TYPE,
                MgrOuId = entity.MGR_OU_ID,
                SystemCode = entity.SYSTEM_CODE
            }).ToList();
        }
    }
}