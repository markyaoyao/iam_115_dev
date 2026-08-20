namespace Med3Core.IAMNC.Business.Models.Dtos.IAMI1030
{
    public class BaseRoleDto
    {
        /// <summary>
        /// 角色代碼
        /// </summary>
        public string RoleId { get; set; }

        /// <summary>
        /// 角色名稱
        /// </summary>
        public string RoleName { get; set; }

        /// <summary>
        /// 使用者
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// 使用者名稱
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// 科別代碼
        /// </summary>
        public string? OuId { get; set; }
    }
}
