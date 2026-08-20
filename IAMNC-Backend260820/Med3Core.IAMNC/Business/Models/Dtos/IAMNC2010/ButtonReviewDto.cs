namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC2010
{
    public class ButtonReviewDto
    {

        /// <summary>
        /// 系統代號
        /// </summary>
        public string? SystemId { get; set; } = string.Empty;
        /// <summary>
        /// 申請單號
        /// </summary>
        public string? ApplyNo { get; set; } = string.Empty;
      
        /// <summary>
        /// 角色代碼
        /// </summary>
        public string? RoleId { get; set; } = string.Empty;

        /// <summary>
        /// 程式功能代碼
        /// </summary>
        public string? FunctionId { get; set; } = string.Empty;

        /// <summary>
        /// 權力按鈕代號
        /// </summary>
        public string? ButtonId { get; set; } = string.Empty;

        // <summary>
        /// 建立日期
        /// </summary>
        public string? TxtDate { get; set; } = string.Empty;

        // <summary>
        /// 建立者使用者代號
        /// </summary>
        public string? TxtUserId { get; set; } = string.Empty;

 
    }
}
