namespace Med3Core.IAMNC.Business.EF.Domain
{
    public class ApplyAppliedUsersEntity
    {
        public string APPLY_NO { get; set; }
        public string APP_ID { get; set; }
        public string USER_ID { get; set; }
        /// <summary>使用者名稱</summary>
        public string USER_NAME { get; set; }
        /// <summary>身分證字號</summary>
        public string? PRSN_ID { get; set; } = string.Empty;

        /// <summary>原隸屬業務組別</summary>
        public string BRANCH_CODE { get; set; } = string.Empty;

        /// <summary>組織單位</summary>
        public string OU_ID { get; set; } = string.Empty;

        /// <summary>批核層級</summary>
        public string? APPRO_LEVEL { get; set; } = string.Empty;

        /// <summary>主管代碼</summary>
        public string? MGR_ID { get; set; } = string.Empty;

        /// <summary>使用者電子郵件</summary>
        public string? USER_EMAIL { get; set; }
        /// <summary>使用者類別</summary>
        public string USER_KIND { get; set; } = string.Empty;
        /// <summary>印表機group</summary>
        public string? PRINTER_GROUP { get; set; } = string.Empty;
        /// <summary>使用者密碼(Base64)</summary>

        public string? PIN_CODE { get; set; }

        public string PSWD { get; set; } = string.Empty;
        
        public string? VALID_S_DATE { get; set; }
        public string? VALID_E_DATE { get; set; }
        public string? WLIST_MARK { get; set; }
        public string? WLIST_S_DATE { get; set; }
        public string? WLIST_E_DATE { get; set; }
    }   

}