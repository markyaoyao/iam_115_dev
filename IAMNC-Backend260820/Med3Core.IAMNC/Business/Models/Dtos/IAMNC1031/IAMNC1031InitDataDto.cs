using Med3Core.IAMNC.Domain.Entity;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031
{
    public class IAMNC1031InitDataDto
    {
        /// <summary>
        /// 系統清單
        /// </summary>
        public List<OptionDto> SystemList { get; set; } = new();

        /// <summary>
        /// 角色類別清單
        /// </summary>
        public List<string> RoleKindList { get; set; } = new();

        /// <summary>
        /// 系統預設角色清單
        /// </summary>
        public List<RoleOptionDto>? DefaultRoleList { get; set; } = new();

        /// <summary>
        /// 可設定權限的角色清單，取自 IAMCO_ROLE（1030S01 維護的同一張表）。
        /// 含 ROLE_TYPE 與 OU_ID，前端才能把完整的四段角色鍵帶回。
        /// </summary>
        public List<RolePermissionOptionDto> PermissionRoleList { get; set; } = new();

        /// <summary>
        /// 自訂角色清單
        /// </summary>
        public List<RoleOptionDto>? RoleList { get; set; } = new();

        /// <summary>
        /// 首層目錄清單
        /// </summary>
        public List<OptionDto> FirstFolderList { get; set; } = new();

        /// <summary>
        /// 使用註記
        /// </summary>
        public List<OptionDto> UsedByList { get; set; } = new();
    }
}