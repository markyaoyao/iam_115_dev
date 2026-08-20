namespace Med3Core.IAMNC.Domain.Entity.IAMNC1050
{
    /// <summary>
    /// 使用者資訊 Entity
    /// </summary>
    public class UserEntity
    {
        /// <summary>使用者代號</summary>
        public string USER_ID { get; set; } = string.Empty;

        /// <summary>使用者名稱</summary>
        public string USER_NAME { get; set; } = string.Empty;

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

        /// <summary>離職日期</summary>          
        public string? LEAVE_DATE { get; set; } = string.Empty;

        /// <summary>印表機group</summary>
        public string?PRINTER_GROUP { get; set; } = string.Empty;
        /// <summary>使用者密碼(Base64)</summary>
        public string LAST_CHANPSWD { get; set; } = string.Empty;
        /// <summary>須變更密碼</summary>
        public string CHG_PSWD { get; set; } = string.Empty;
        /// <summary>密碼對應的salt(Base64)</summary>
        public string PSWD_SALT { get; set; }
        /// <summary>公文卡憑證序號</summary>
        public string? PIN_CODE { get; set; }

        public string PSWD { get; set; } = string.Empty;
         
        /// 建立日期
        /// </summary>
        public string CREATE_DATE { get; set; } = string.Empty;
        /// <summary>
        /// 建立人員
        /// </summary>
        public string CREATE_USER { get; set; } = string.Empty;

        /// <summary>異動日期</summary>
        public string TXT_DATE { get; set; } = string.Empty;

        /// <summary>異動人員</summary>
        public string TXT_USER { get; set; } = string.Empty;

        /// <summary>填表人員</summary>
        public string APPLY_USER { get; set; } = string.Empty;

        public List<UserAppEntity> USER_APP { get; set; }=new List<UserAppEntity>();
    }

    public class UserListEntity
    {
        /// <summary>原隸屬業務組別</summary>
        public string BRANCH_CODE { get; set; } = string.Empty;

        /// <summary>使用者代號</summary>
        public string USER_ID { get; set; } = string.Empty;

        /// <summary>使用者名稱</summary>
        public string USER_NAME { get; set; } = string.Empty;

        /// <summary>主管代碼</summary>
        public string? MGR_ID { get; set; }

        /// <summary>級職</summary>
        public string? APPRO_LEVEL { get; set; } = string.Empty;

        /// <summary>使用者類別</summary>
        public string USER_KIND { get; set; } = string.Empty;

        /// <summary>組織單位</summary>
        public string OU_ID { get; set; } = string.Empty;

        public string LAST_CHANPSWD { get; set; } = string.Empty;
        public List<UserAppEntity> USER_APP { get; set; } = new List<UserAppEntity>();


    }

    public class UserAppEntity
    {

        /// <summary>使用者代號</summary>
        public string USER_ID { get; set; } = string.Empty;

        // <summary>
        /// 新增應用系統 2026/6/24 add
        /// </summary>
        public string? AP_ID { get; set; } = string.Empty;
      
        /// <summary>生效日期時間</summary>
        public string VALID_S_DATE { get; set; }

        /// <summary>無效日期時間</summary>
        public string VALID_E_DATE { get; set; }

        /// <summary>白名單註記</summary>
        public string WLIST_MARK { get; set; } = string.Empty;

        /// <summary>白名單有效起日</summary>
        public string? WLIST_S_DATE { get; set; }

        /// <summary>白名單有效迄日</summary>
        public string? WLIST_E_DATE { get; set; }

        /// <summary>使用者帳號鎖定狀態</summary>
        public string? ID_LOCK_STATE { get; set; }
        /// <summary>
        /// 上次登入成功時間
        /// </summary>
        public string LAST_SUCCLOGIN { get; set; } = string.Empty;

        /// <summary>
        /// 最近一次失敗登入日期時間
        /// </summary>
        public string LAST_FAILLOGIN { get; set; } = string.Empty;

        /// <summary>
        /// 最近一次失敗登入日期時間
        /// </summary>
        public string LAST_LOCK_DT { get; set; } = string.Empty;

        /// <summary>
        /// 連續登入失敗次數
        /// </summary>
        public string? CNT_FAULT { get; set; }

        /// <summary>異動日期</summary>
        public string TXT_DATE { get; set; } = string.Empty;

        /// <summary>異動人員</summary>
        public string TXT_USER { get; set; } = string.Empty;
         
        /// <summary>
        /// 建立日期
        /// </summary>
        public string CREATE_DATE { get; set; } = string.Empty;

        /// <summary>
        /// 建立人員
        /// </summary>
        public string CREATE_USER { get; set; } = string.Empty;

        /// <summary>
        /// 建立人員
        /// </summary>
        public string? LOGIN_KIND { get; set; }
    }





}
