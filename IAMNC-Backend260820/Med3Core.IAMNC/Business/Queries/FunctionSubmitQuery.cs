namespace Med3Core.IAMNC.Business.Queries
{
    /// <summary>
    /// IAMNC1020 新增/更正功能權利（寫入 IAMCO_FUN / IAMCO_FUN_BTN）
    /// </summary>
    public class FunctionSubmitQuery
    {
        public string SystemId { get; set; }
        public string FunctionId { get; set; }
        public string FunctionName { get; set; }
        public string IsVisible { get; set; }
        public string? FunctionPath { get; set; }
        public string? FunctionDesc { get; set; }
        public string ParentFunctionId { get; set; }
        public string? SortOrder { get; set; }
        /// <summary>子系統代號（IAMCO_FUN.SUB_SYS），非必填（SA 2026-08-18 指示）</summary>
        public string? BusCode { get; set; }
        /// <summary>程式功能類別（畫面 UI 行為用；IAMCO_FUN 無對應欄位，不入庫）TODO(待確認#2)</summary>
        public string? FunCategory { get; set; }
        /// <summary>是否為權責設定作業（Y 時才寫入 MGR_OU_ID0~6；IAMCO_FUN 無此欄位）TODO(待確認#2)</summary>
        public string IsAuthFunction { get; set; }
        public string TargetUserMark { get; set; }
        public string RemoteCallFlag { get; set; }
        /// <summary>
        /// 權責管理單位
        /// </summary>
        public List<string>? MgrOuIdList { get; set; }
        public string? OuId { get; set; }
        /// <summary>同仁稽核型態（IAMCO_FUN.AUDIT_TYPE，NOT NULL）</summary>
        public string? AuditType { get; set; }
        /// <summary>稽核層級（IAMCO_FUN.AUDIT_LEVEL，AuditType≠0 時必填）</summary>
        public string? AuditLevel { get; set; }
        public string? AuditReason { get; set; }
        public string? RemoteBusCode { get; set; } = string.Empty;
        public string? RemoteFunCode { get; set; } = string.Empty;
        /// <summary> 稽核擴充欄位1~3，提供稽核使用</summary>
        public string? Expand1 { get; set; } = string.Empty;
        public string? Expand2 { get; set; } = string.Empty;
        public string? Expand3 { get; set; } = string.Empty;

        /// <summary>功能按鍵清單（IAMCO_FUN_BTN；更正時整組同步，null 表示不異動按鍵）</summary>
        public List<FunctionButtonItem>? Buttons { get; set; }
    }

    /// <summary>
    /// 功能按鍵明細（IAMCO_FUN_BTN 一列）
    /// </summary>
    public class FunctionButtonItem
    {
        public string BtnId { get; set; } = string.Empty;
        public string BtnName { get; set; } = string.Empty;
        public string SortOrder { get; set; } = string.Empty;
    }
}
