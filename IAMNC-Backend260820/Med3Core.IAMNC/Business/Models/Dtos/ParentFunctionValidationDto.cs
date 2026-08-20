namespace Med3Core.IAMNC.Business.Models.Dtos
{
    /// <summary>
    /// 父功能驗證結果 DTO
    /// 對應 VB.NET: txtPaFunID_TextChanged 方法的回傳資料
    /// </summary>
    public class ParentFunctionValidationDto
    {
        /// <summary>
        /// 父功能代號
        /// </summary>
        public string ParentFunctionId { get; set; } = string.Empty;

        /// <summary>
        /// 父功能名稱
        /// </summary>
        public string ParentFunctionName { get; set; } = string.Empty;

        /// <summary>
        /// 父功能描述
        /// </summary>
        public string ParentFunctionDesc { get; set; } = string.Empty;

        /// <summary>
        /// 系統代號
        /// </summary>
        public string SystemId { get; set; } = string.Empty;
    }
}
