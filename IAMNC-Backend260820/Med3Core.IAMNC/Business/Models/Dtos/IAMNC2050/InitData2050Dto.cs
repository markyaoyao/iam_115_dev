using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC2050
{
    public class InitData2050Dto
    {
        /// <summary>
        /// 組織單位清單
        /// </summary>
        public List<OptionDto>? OrganizationList { get; set; } = new();

        /// <summary>
        /// 應用系統清單
        /// </summary>
        public List<OptionDto>? SystemList { get; set; } = new();
    }

    /// <summary>
    /// 尋找同科的代理人設定查詢 DTO
    /// </summary>
    public class IAMNC2050QueryUnitDto
    {
        /// <summary>
        /// 分區別
        /// </summary>
        //[DefaultValue("1")]
        //public string BranchCode { get; set; }

        /// <summary>
        /// 科別
        /// </summary>
        [DefaultValue("BSL0D")]
        [Required]
        public List<string?> OuId { get; set; }

        public string? UserId { get; set; }

        /// <summary>
        /// 目前所在頁面。預設為1
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每頁頁數
        /// </summary>
        public int PageSize { get; set; }
    }
}
