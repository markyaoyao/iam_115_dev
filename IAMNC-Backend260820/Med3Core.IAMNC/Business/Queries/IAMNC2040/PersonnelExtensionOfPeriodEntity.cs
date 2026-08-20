namespace Med3Core.IAMNC.Business.Queries.IAMNC2040
{
    public class PersonnelExtensionOfPeriodEntity
    {
        /// <summary>申請單號</summary>
        public string ApplyNo { get; set; }

        /// <summary>表單類別</summary>
        public string FormType { get; set; }

        /// <summary>申請類別</summary>
        public string ApplyType { get; set; }

        public string ApplyUserId { get; set; }
        public string ApplyUserName { get; set; }
        public string ApplyBranchCode { get; set; }
        public string ApplyOuId { get; set; }
        public string ApplyDesc { get; set; }

        /// <summary>代理人帳號</summary>
        public string SubmitUserId { get; set; }
        public string SubmitUserName { get; set; }

        /// <summary>代理人分區別</summary>
        public string SubmitBranchCode { get; set; }


        /// <summary>代理人所屬單位代號</summary>
        public string SubmitOuId { get; set; }

        public string SubmitOrgLevelId { get; set; }

        /// <summary>流程狀態</summary>
        public string ReviewStatus { get; set; }
        /// <summary>流程狀態</summary>
        public string ReviewStatusName { get; set; }

        /// <summary>申請日期</summary>
        public string? ApplyDate { get; set; }

        /// <summary>核定日期</summary>
        public string? DecideDate { get; set; }

        /// <summary>核定註記</summary>
        public string DecideMark { get; set; }
        /// <summary>核定註記</summary>
        public string DecideMarkName { get; set; }

        /// <summary>
        /// 帳號有效期間起日
        /// </summary>
        public string SDate { get; set; }

        /// <summary>
        /// 帳號有效期間迄日
        /// </summary>
        public string EDate { get; set; }
    }
}
