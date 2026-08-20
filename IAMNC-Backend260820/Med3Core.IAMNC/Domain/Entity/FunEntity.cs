namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// IAMCO_FUN 程式功能主表 Entity（IAMNC1020 專屬）
    /// 共用層仍使用讀舊表 IAMNO_FUNCTION 的 FunctionEntity，兩者不可混用
    /// </summary>
    public class FunEntity
    {
        public string AP_ID { get; set; } = string.Empty;
        public string FUN_ID { get; set; } = string.Empty;
        public string FUN_NAME { get; set; } = string.Empty;
        public string FUN_PATH { get; set; } = string.Empty;
        public string PARENT_FUN_ID { get; set; } = string.Empty;
        public string? FUN_DESC { get; set; }
        public string? OU_ID { get; set; }
        public string? MGR_OU_ID0 { get; set; }
        public string? MGR_OU_ID1 { get; set; }
        public string? MGR_OU_ID2 { get; set; }
        public string? MGR_OU_ID3 { get; set; }
        public string? MGR_OU_ID4 { get; set; }
        public string? MGR_OU_ID5 { get; set; }
        public string? MGR_OU_ID6 { get; set; }
        /// <summary>使用對象註記：空=全署同仁 / H=署本部同仁 / B=分區業務組同仁</summary>
        public string? USED_BY { get; set; }
        /// <summary>是否為可單一授權功能：畫面不顯示，一律存 'N'</summary>
        public string? IS_SINGLE_AUTH { get; set; }
        public string? IS_VISIBLE { get; set; }
        public string? REMOTE_CALL { get; set; }
        public string? REMOTE_SUB_SYS { get; set; }
        public string? REMOTE_FUN_ID { get; set; }
        public string? SORT_ORDER { get; set; }
        /// <summary>同仁稽核型態：0=不留Log / 1=留Log原因預設 / 2=留Log留原因 / 3=留Log不留原因（NOT NULL）</summary>
        public string AUDIT_TYPE { get; set; } = "0";
        /// <summary>稽核層級：N=一般 / 0=非常重要 / 1=重要 / 2=次要 / 3=需注意（AUDIT_TYPE≠0 時必填）</summary>
        public string? AUDIT_LEVEL { get; set; }
        public string? AUDIT_REASON { get; set; }
        public string? AUDIT_EXPAND1 { get; set; }
        public string? AUDIT_EXPAND2 { get; set; }
        public string? AUDIT_EXPAND3 { get; set; }
        public string? SUB_SYS { get; set; }
        /// <summary>資料控管註記：畫面不顯示，一律存 'N'</summary>
        public string? MGR_DATA { get; set; }
        /// <summary>資料權限使用，1020 不維護</summary>
        public string? RENAME_SYS { get; set; }
        public string? RENAME_DATA { get; set; }
        public string? DATA_SOURCE { get; set; }
        public string? CREATE_DATE { get; set; }
        public string? CREATE_USER { get; set; }
        public string? TXT_DATE { get; set; }
        public string? TXT_USER { get; set; }

        /// <summary>CONNECT BY 階層查詢用（非資料表欄位）</summary>
        public string LEVEL { get; set; } = string.Empty;
    }

    /// <summary>
    /// IAMCO_FUN_BTN 功能按鍵子表 Entity（IAMNC1020 專屬）
    /// PK = AP_ID + FUN_ID + BTN_ID
    /// </summary>
    public class FunBtnEntity
    {
        public string AP_ID { get; set; } = string.Empty;
        public string FUN_ID { get; set; } = string.Empty;
        public string BTN_ID { get; set; } = string.Empty;
        public string BTN_NAME { get; set; } = string.Empty;
        public string SORT_ORDER { get; set; } = string.Empty;
        public string? CREATE_DATE { get; set; }
        public string? CREATE_USER { get; set; }
        public string? TXT_DATE { get; set; }
        public string? TXT_USER { get; set; }
    }
}
