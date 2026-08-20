namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// IAMCO_APP 應用系統資料檔（取代 IAMNO_APPLICATION，1010 專用）
    /// </summary>
    public class AppEntity
    {
        /// <summary>應用系統代碼</summary>
        public string AP_ID { get; set; }
        /// <summary>應用系統名稱</summary>
        public string AP_NAME { get; set; }
        /// <summary>應用系統版本</summary>
        public string AP_VER { get; set; }
        /// <summary>應用系統網址</summary>
        public string AP_PATH { get; set; }
        /// <summary>應用系統LOGO</summary>
        public string AP_LOGO { get; set; }
        /// <summary>應用系統說明</summary>
        public string AP_DESC { get; set; }
        /// <summary>生效起日</summary>
        public string? VALID_S_DATE { get; set; }
        /// <summary>生效迄日</summary>
        public string? VALID_E_DATE { get; set; }

        /// <summary>建立日期</summary>
        public string? CREATE_DATE { get; set; } = string.Empty;
        /// <summary>建立人員</summary>
        public string? CREATE_USER { get; set; } = string.Empty;
        /// <summary>異動日期</summary>
        public string? TXT_DATE { get; set; } = string.Empty;
        /// <summary>異動人員</summary>
        public string? TXT_USER { get; set; } = string.Empty;
    }
}
