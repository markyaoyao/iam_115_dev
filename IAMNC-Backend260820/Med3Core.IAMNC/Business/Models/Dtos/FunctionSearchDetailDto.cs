namespace Med3Core.IAMNC.Business.Models.Dtos
{
    public class FunctionSearchDetailDto
    {
        public string SystemId { get; set; }
        public string FunctionId { get; set; }
        public string FunctionName { get; set; }
        public string IsVisible { get; set; }
        public string? FunctionPath { get; set; }
        public string? FunctionDesc { get; set; }
        public string ParentFunctionId { get; set; }
        public string ParentFunctionName { get; set; }
        public string? SortOrder { get; set; }
        /// <summary>子系統代號（IAMCO_FUN.SUB_SYS）</summary>
        public string BusCode { get; set; }
        /// <summary>程式功能類別：IAMCO_FUN 無對應欄位，僅供畫面 UI 行為 TODO(待確認#2)</summary>
        public string FunCategory { get; set; }
        /// <summary>是否為權責設定作業：由 MGR_OU_ID0~6 是否有值推導 TODO(待確認#2)</summary>
        public string IsAuthFunction { get; set; }
        public string IsSingleAuth { get; set; }
        /// <summary>使用對象註記（IAMCO_FUN.USED_BY）</summary>
        public string TargetUserMark { get; set; }
        /// <summary>遠端呼叫註記（IAMCO_FUN.REMOTE_CALL）</summary>
        public string RemoteCallFlag { get; set; }
        /// <summary>遠端系統代碼（IAMCO_FUN.REMOTE_SUB_SYS）</summary>
        public string? RemoteBusCode { get; set; } = string.Empty;
        /// <summary>遠端功能代碼（IAMCO_FUN.REMOTE_FUN_ID）</summary>
        public string? RemoteFunCode { get; set; } = string.Empty;
        /// <summary>
        /// 權責管理單位
        /// </summary>
        public List<FunctionBranchOuCodesDto>? MgrOuIdList { get; set; }
        public string? CreateDate { get; set; }
        public string? CreateOuId { get; set; }
        public string? CreateOuName { get; set; }
        public string? CreateUserId { get; set; }
        public string? CreateUserName { get; set; }
        /// <summary>異動日期</summary>
        public string? TxtDate { get; set; } = string.Empty;
        /// <summary>異動人員</summary>
        public string? TxtUserId { get; set; } = string.Empty;
        public string? OuId { get; set; }
        /// <summary>同仁稽核型態（IAMCO_FUN.AUDIT_TYPE）</summary>
        public string? AuditType { get; set; }
        /// <summary>稽核層級（IAMCO_FUN.AUDIT_LEVEL）</summary>
        public string? AuditLevel { get; set; }
        public string? AuditReason { get; set; }

        /// <summary> 稽核擴充欄位1~3，提供稽核使用</summary>
        public string? Expand1 { get; set; } = string.Empty;
        public string? Expand2 { get; set; } = string.Empty;
        public string? Expand3 { get; set; } = string.Empty;

        /// <summary>功能按鍵清單（IAMCO_FUN_BTN）</summary>
        public List<FunctionButtonDto> Buttons { get; set; } = new List<FunctionButtonDto>();
    }

    /// <summary>
    /// 功能按鍵明細（IAMCO_FUN_BTN 一列）
    /// </summary>
    public class FunctionButtonDto
    {
        public string BtnId { get; set; } = string.Empty;
        public string BtnName { get; set; } = string.Empty;
        public string SortOrder { get; set; } = string.Empty;
    }

    public class FunctionBranchOuCodesDto
    {
        public string BranchCode { get; set; }
        public string OuId { get; set; }
    }
}
