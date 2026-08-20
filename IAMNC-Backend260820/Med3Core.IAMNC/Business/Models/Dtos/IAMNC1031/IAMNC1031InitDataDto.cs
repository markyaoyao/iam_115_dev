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