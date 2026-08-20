using Med3Core.IAMNC.Business.Models.Common;
using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1030
{
    /// <summary>
    /// 匯入結果（含資料）
    /// </summary>
    public class ImportRoleResultWithDataDto
    {
        /// <summary>
        /// 驗證是否通過
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 是否已匯入
        /// </summary>
        public bool IsImported { get; set; }

        /// <summary>
        /// 實際處理筆數
        /// </summary>
        public int ProcessedRows { get; set; }

        /// <summary>
        /// 匯入資料清單（驗證階段返回）
        /// </summary>
        [JsonIgnore]
        public List<Queries.IAMNC1030.ImportRoleRowDto>? ImportList { get; set; }

        /// <summary>
        /// 總資料筆數
        /// </summary>
        public int TotalRows { get; set; }

        /// <summary>
        /// 唯一角色數量
        /// </summary>
        public int TotalRoles { get; set; }

        /// <summary>
        /// 如果有錯誤，返回錯誤訊息清單
        /// </summary>
        public List<ImportErrorMessageDto> ErrorMsgs { get; set; } = new List<ImportErrorMessageDto>();
    }
}
