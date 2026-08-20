namespace Med3Core.IAMNC.Business.Queries.IAMNC1080
{
    public class IAMNC1080QueryDto
    {
        /// <summary>
        /// 轉調/離職的人員代號
        /// </summary>
        public string? UserId { get; set; }

        /// <summary>
        /// 轉調/離職日期起日
        /// </summary>
        public string? LeaveSDate { get; set; }

        /// <summary>
        /// 轉調/離職日期迄日
        /// </summary>
        public string? LeaveEDate { get; set; }

        ///// <summary>
        ///// 轉調/離職日期
        ///// </summary>
        //public string? LeaveDate { get; set; }

        /// <summary>
        /// 轉調/離職類別
        /// </summary>
        public string? LEAVE_KIND { get; set; }

        /// <summary>
        /// 轉調單位
        /// </summary>
        public string? OU_ID { get; set; }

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
