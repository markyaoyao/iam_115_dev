using Med3Core.IAMNC.Business.Models;
using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.EF.Mappers
{
    public static class UserRoleListMapper
    {
        public static List<UserRoleMappingDto> MapFrom(IEnumerable<UserRoleMappingEntity> data, bool B1limitMark)
        {
            return data.Select(row =>
            {
                string roleId = row.ROLE_ID;
                string roleKind = row.ROLE_KIND ?? string.Empty;
                string roleName = row.ROLE_NAME ?? string.Empty;
                string isSensitive = row.SENSITIVE_ROLE_MARK ?? string.Empty;
                string authMark = row.AUTH_MARK ?? string.Empty;
                string applyMark = row.APPLY_MARK ?? string.Empty;
                string mgrOuId = row.MGR_OU_ID ?? string.Empty;

                return new UserRoleMappingDto
                {
                    Value = roleId,
                    RoleKind = roleKind,
                    Label = (isSensitive == "Y" ? "*" : " ") + $"{roleId}-{roleName}",
                    AuthMark = authMark,
                    ApplyMark = applyMark,
                    IsAccessRestricted = !string.IsNullOrEmpty(mgrOuId) && B1limitMark
                };
            }).ToList();



            //Label = (row.SENSITIVE_ROLE_MARK == "Y" ? "*" : " ") + $"{row.ROLE_ID}-{row.ROLE_NAME}",


            //字串格式 = [rol_id, AUTH_MARK, MGR_OU_ID, 權屬別(true受限制/false不受限制)

            // AuthMark 代表是否已有權限
            // 如果尚未有權限
            // ' APPL_MARK="Y"表示可申請角色，"N"-表示他單位特定「權屬別」不可申請
            //    ' MGR_OU_ID 如果單位名稱不為空 且 權屬別為false 則不受權屬別限制 *綠色
            //' MGR_OU_ID 如果單位名稱不為空 且 權屬別為true 則受權屬別限制 *粉色
        }
    }
}