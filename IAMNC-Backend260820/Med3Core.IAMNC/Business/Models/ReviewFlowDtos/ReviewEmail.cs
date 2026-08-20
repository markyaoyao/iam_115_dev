namespace Med3Core.IAMNC.Business.Models
{
    public class ReviewEmail
    {
        /// <summary>
        /// 批次號C(30)
        /// </summary>
        public string BatchNo { get; set; }
        /// <summary>
        /// 使用者代號C(30)
        /// </summary>
        public string UserId { get; set; }
        /// <summary>
        /// 收件者代號C(30)
        /// </summary>
        public string RecvUsrID { get; set; }
        /// <summary>
        /// 郵件地址 C(100) (若空值使用系統預設)
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 送件類別 (B/D)
        /// </summary>
        public string SendType { get; set; } = "B";
        /// <summary>
        /// 索引值 C(100)
        /// </summary>
        public string QueryIndex { get; set; }
        /// <summary>
        /// 來源應用程式代碼
        /// </summary>
        public string ApSourceID { get; set; }
        /// <summary>
        /// 主旨C(256)
        /// </summary>
        public string Subject { get; set; }
        /// <summary>
        /// 寄件者名稱C(100) (若空值使用系統預設)
        /// </summary>
        public string SendUserName { get; set; }
        /// <summary>
        /// 郵件內容C(4000)
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 寄送總件數
        /// </summary>
        public string SendCount { get; set; } = "0";
        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplNo { get; set; }
        /// <summary>
        /// 審查層級別
        /// </summary>
        public string ReviewOrder { get; set; }
    }
}
