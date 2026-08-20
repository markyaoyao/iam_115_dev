namespace Med3Core.IAMNC.Domain.Entity.IAMNC2031
{
    public class UserAccounInfoApplyEntity
    {
        /// <summary>
        /// 使用者代號
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// 使用者名稱
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 隸屬組織單位
        /// </summary>
        public string OuId { get; set; }

        /// <summary>
        /// 使用者身分別
        /// </summary>
        public string UsrKind { get; set; }

        /// <summary>
        /// 主管代號/名稱
        /// </summary>
        public string MgrUsrId { get; set; }

        /// <summary>
        /// 有效起始日
        /// </summary>
        public DateTime SDate { get; set; }

        /// <summary>
        /// 有效結束日
        /// </summary>
        public DateTime EDate { get; set; }

        public string UserDesc { get; set; }
    }
}
