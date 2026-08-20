using System.ComponentModel.DataAnnotations;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030
{
    public class IAMNC1030AddDto
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        [Required]
        public string ApId { get; set; }

        /// <summary>
        /// 角色代碼
        /// </summary>
        [Required]
        public string RoleId { get; set; }
        /// <summary>
        /// 角色名稱
        /// </summary>
        public string? RoleName { get; set; }
        /// <summary>
        /// 角色類型 (ROLE_TYPE)
        /// </summary>
        [Required]
        public string RoleType { get; set; }

        /// <summary>
        /// 角色說明
        /// </summary>
        public string? RoleDesc { get; set; }

        /// <summary>
        /// 分區別
        /// </summary>
        public string? BranchCode { get; set; }

        /// <summary>
        /// 組織單位代碼
        /// </summary>
        [Required]
        public string OuId { get; set; }
    }
}
