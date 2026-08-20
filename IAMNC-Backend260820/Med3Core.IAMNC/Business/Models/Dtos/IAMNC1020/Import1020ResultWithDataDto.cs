using Med3Core.IAMNC.Business.Models.Common;
using Med3Core.IAMNC.Business.Queries;
using Med3Core.IAMNC.Domain.Entity;
using System.Text.Json.Serialization;

namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1020
{
    /// <summary>
    /// 匯入結果（含資料）
    /// </summary>
    public class Import1020ResultWithDataDto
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
        /// 總資料筆數
        /// </summary>
        public int TotalRows { get; set; }

        /// <summary>
        /// 如果有錯誤，返回錯誤訊息清單
        /// </summary>
        public List<ImportErrorMessageDto> ErrorMsgs { get; set; } = new List<ImportErrorMessageDto>();

        /// <summary>
        /// 匯入資料清單（驗證階段返回）
        /// 不含按鍵資料，按鍵資料在匯入時才會寫入
        /// </summary>
        [JsonIgnore]
        public List<FunEntity>? ImportFunList { get; set; }

        /// <summary>
        /// 匯入資料清單（驗證階段返回）
        /// 功能按鍵資料，按鍵資料在匯入時才會寫入
        /// </summary>
        [JsonIgnore]
        public List<FunBtnEntity>? ImportBtnList { get; set; }
    }

    /// <summary>
    /// 功能按鍵明細（IAMCO_FUN_BTN 一列）
    /// </summary>
    public class FunctionButtonItem
    {
        /// <summary>應用系統代號</summary>
        public string ApId { get; set; }

        /// <summary>程式功能代號</summary>
        public string FunId { get; set; }

        /// <summary>功能按鍵代號</summary>
        public string BtnId { get; set; } = string.Empty;

        /// <summary>功能按鍵名稱</summary>
        public string BtnName { get; set; } = string.Empty;

        /// <summary>功能按鍵排序</summary>
        public string SortOrder { get; set; } = string.Empty;
    }
}
