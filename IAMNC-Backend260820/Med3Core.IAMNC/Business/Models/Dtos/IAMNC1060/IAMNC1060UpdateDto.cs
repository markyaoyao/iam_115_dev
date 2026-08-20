using System.ComponentModel.DataAnnotations;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1060
{
    /// <summary>
    /// IAMNC1060 代理人設定資料 更新 DTO
    /// </summary>
    public class IAMNC1060UpdateDto : IAMNC1060AddDto
    {
        /// <summary>
        /// RowId：資料列識別碼
        /// </summary>
        [Required]
        public string Row_Id { get; set; } = string.Empty;
    }
}
