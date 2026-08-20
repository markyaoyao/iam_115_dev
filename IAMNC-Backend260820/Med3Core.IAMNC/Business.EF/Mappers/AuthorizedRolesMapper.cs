using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public class AuthorizedRolesMapper
    {
        public static List<AuthorizedRolesDto> MapFrom(IEnumerable<AuthorizedRolesEntity> data)
        {
            return data.Select(row =>
            {
                string roleId = row.ROLE_ID;
                string roleName = row.ROLE_NAME ?? string.Empty;
                string plainMark = row.PLAIN_MARK ?? string.Empty;

                return new AuthorizedRolesDto
                {
                    RoleId = roleId,
                    Label = (plainMark == "Y" ? "*" : " ") + $"{roleId}-{roleName}",
                };
            }).ToList();
        }
    }
}