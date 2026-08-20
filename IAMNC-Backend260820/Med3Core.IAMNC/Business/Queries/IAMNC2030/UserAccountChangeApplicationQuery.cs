namespace Med3Core.IAMNC.Business.Queries.IAMNC2030
{
    public class UserAccountChangeApplicationQuery
    {
        /// <summary>分區別 (m.branch_code)</summary>
        public string BranchCode { get; set; }

        /// <summary>申請日期起 (yyyymmdd)</summary>
        public string? ApplStartDate { get; set; }

        /// <summary>申請日期迄 (yyyymmdd)</summary>
        public string? ApplEndDate { get; set; }

        /// <summary>申請單號 (模糊查詢，可輸入前綴)</summary>
        public string? ApplNo { get; set; }

        /// <summary>是否包含已核定資料 (對應 chkdecide)</summary>
        public bool? IncludeDecided { get; set; }

        /// <summary>登入使用者帳號 (對應 IACGVarLib.gLoginUserID)</summary>
        public string LoginUserId { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }
}
