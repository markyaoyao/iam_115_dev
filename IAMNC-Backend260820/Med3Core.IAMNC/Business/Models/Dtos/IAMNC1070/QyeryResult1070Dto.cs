namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1070
{
    /// <summary>
    /// 查詢列表回傳結果 DTO
    /// </summary>
    public class QyeryResult1070Dto
    {
        /// <summary>表單ID</summary>
        public string TypeId { get; set; } = string.Empty;

        /// <summary>
        /// 業務名稱
        /// </summary>
        public string? TypeName { get; set; }

        /// <summary>
        /// 程式代號
        /// </summary>
        public string? TypeCode { get; set; }

        /// <summary>建立日期(轉成民國年月日)</summary>
        public string CreateDate { get; set; }

        /// <summary>建立人員</summary>
        public string CreateUserId { get; set; }

        /// <summary>建立人員名稱</summary>
        public string CreateUserName { get; set; }

        /// <summary>異動日期(轉成民國年月日)</summary>
        public string TxtDate { get; set; }

        /// <summary>異動人員</summary>
        public string TxtUserId { get; set; }

        /// <summary>異動人員名稱</summary>
        public string TxtUserName { get; set; }
    }
}
