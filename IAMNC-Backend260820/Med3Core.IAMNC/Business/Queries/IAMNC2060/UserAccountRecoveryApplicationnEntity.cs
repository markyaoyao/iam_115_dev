namespace Med3Core.IAMNC.Business.Queries.IAMNC2060
{
    public class UserAccountRecoveryApplicationnEntity
    {
        /// <summary>
        /// 申請單號
        /// </summary>
        public string ApplyNo { get; set; }
        /// <summary>
        /// 表單類別
        /// </summary>
        public string FormType { get; set; }
        /// <summary>
        /// 申請類型
        /// </summary>
        public string ApplyType { get; set; }
        /// <summary>
        /// 使用者代碼
        /// </summary>
        public string ApplyUserId { get; set; }
        /// <summary>
        /// 使用者組織代碼
        /// </summary>
        public string ApplyOuId { get; set; }
        /// <summary>
        /// 使用者分區別
        /// </summary>
        public string ApplyBranchCode { get; set; }
        /// <summary>
        /// 原因說明
        /// </summary>
        public string ApplyDesc { get; set; }
        /// <summary>
        /// 流程狀態
        /// </summary>
        public string ReviewStatus { get; set; }
        /// <summary>
        /// 流程狀態名稱
        /// </summary>
        public string ReviewStatusName { get; set; }
        /// <summary>
        /// 申請日期
        /// </summary>
        public string? ApplyDate { get; set; }
        /// <summary>
        /// 核定日期
        /// </summary>
        public string? DecideDate { get; set; }
        /// <summary>
        /// 核定註記
        /// </summary>
        public string DecideMark { get; set; }
        /// <summary>
        /// 核定註記名稱
        /// </summary>
        public string DecideMarkName { get; set; }
        /// <summary>
        /// 複製來源單位代號
        /// </summary>
        public string CopyOuId { get; set; }
        /// <summary>
        /// 複製來源人員代號
        /// </summary>
        public string CopyUsrId { get; set; }
        /// <summary>
        /// 帳戶是否停用
        /// </summary>
        public string IdEnable { get; set; }
        /// <summary>
        /// 送件者代號
        /// </summary>
        public string SubmitUserId { get; set; }
        /// <summary>
        /// 送件者姓名
        /// </summary>
        public string SubmitUserName { get; set; }
        /// <summary>
        /// 送件者帳號分區別
        /// </summary>
        public string SubmitBranchCode { get; set; }
        /// <summary>
        /// 送件者組織代號
        /// </summary>
        public string SubmitOuId { get; set; }
        /// <summary>
        /// 送件者職等
        /// </summary>
        public string SubmitOrgLevelId { get; set; }
    }
}
