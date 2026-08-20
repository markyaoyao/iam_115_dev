namespace Med3Core.IAMNC.Business.Queries.IAMNC2060
{
    public class UserAccountRecoveryApplicationQuery
    {
        /// <summary>
        /// 分區別
        /// </summary>
        public string BranchCode { get; set; }
        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplyNo { get; set; }
        /// <summary>
        /// 申請單起日
        /// </summary>
        public string? ApplySDate { get; set; }
        /// <summary>
        /// 申請單迄日
        /// </summary>
        public string? ApplyEDate { get; set; }
        /// <summary>
        /// 是否包含已核定資料
        /// </summary>
        public bool IncludeDecided { get; set; }
        /// <summary>
        /// 登入使用者
        /// </summary>
        public string loginUserId { get; set; }
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
