using System.ComponentModel.DataAnnotations;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1070
{
    /// <summary>
    /// IAMNC1070 新增 DTO
    /// </summary>
    public class IAMNC1070AddDto
    {
        /// <summary>表單ID</summary>
        [Required]
        public string TypeId { get; set; } = string.Empty;

        /// <summary>
        /// 業務名稱
        /// </summary>
        public string? TypeName { get; set; }

        /// <summary>
        /// 程式代號
        /// </summary>
        public string? TypeCode { get; set; }
    }
}
