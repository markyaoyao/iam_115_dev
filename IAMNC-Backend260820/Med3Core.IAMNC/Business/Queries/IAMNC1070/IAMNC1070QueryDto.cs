namespace Med3Core.IAMNC.Business.Queries.IAMNC1070
{
    /// <summary>
    /// 1070 查詢 DTO
    /// </summary>
    public class IAMNC1070QueryDto
    {
        /// <summary>
        /// 業務代碼
        /// </summary>
        public string? TypeId { get; set; }

        /// <summary>
        /// 業務名稱
        /// </summary>
        public string? TypeName { get; set; }

        /// <summary>
        /// 程式代號
        /// </summary>
        public string? TypeCode { get; set; }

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
