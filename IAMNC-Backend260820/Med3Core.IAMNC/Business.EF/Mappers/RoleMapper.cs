using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Business.Models.Dtos.IAMI1030;
using Med3Core.IAMNC.Domain.Entity;
using Med3Core.IAMNC.Infrastructure.Interface;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class RoleMapper
    {
        public static RoleDetailDto MapFrom(RoleEntity entity, IDateExtentions dateExtentions)
        {
            var result = new RoleDetailDto()
            {
                SystemId = entity.SYSTEM_CODE,
                RoleId = entity.ROLE_ID,
                RoleType = entity.ROLE_TYPE,
                RoleName = entity.ROLE_NAME,
                RoleKind = entity.ROLE_KIND,
                RoleDesc = entity.ROLE_DESC,
                SortOrder = entity.SORT_ORDER,
                MgrOuId = entity.MGR_OU_ID ?? string.Empty,
                MgrBranchCode = entity.MGR_BRANCH_CODE ?? string.Empty,
                MgrOuName = string.Empty,
                CreateUserId = entity.CREATE_USER_ID,
                CreateDate = dateExtentions.ConvertToROCDateString(entity.CREATE_DATE),
                TxtUserId = entity.TXT_USER_ID,            
                TxtDate = dateExtentions.ConvertToROCDateString(entity.TXT_DATE)
            };

            return result;
        }
    }
}
