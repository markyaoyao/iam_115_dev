namespace Med3Core.IAMNC.Business.Models.Common
{
    /// <summary>
    /// CSV 匯入錯誤訊息 DTO
    /// </summary>
    public class ImportErrorMessageDto
    {
        /// <summary>序號</summary>
        public int RowNumber { get; set; }

        /// <summary>錯誤訊息</summary>
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
