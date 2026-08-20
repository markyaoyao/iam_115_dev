namespace Med3Core.IAMNC.Domain.Entity
{
    public class RoleEntity
    {
        /// <summary>
        /// 系統代碼
        /// </summary>
        public string SYSTEM_CODE { get; set; }

        /// <summary>
        /// 系統代碼
        /// </summary>
        public string AP_ID { get; set; }
        /// <summary>
        /// 角色代碼
        /// </summary>
        public string ROLE_ID { get; set; }
        /// <summary>
        /// 角色名稱
        /// </summary>
        public string ROLE_NAME { get; set; }
        /// <summary>
        /// 角色類型 (ROLE_TYPE)
        /// </summary>
        public string ROLE_TYPE { get; set; }
        /// <summary>
        /// 角色類別 (ROL_KIND)
        /// </summary>
        public string? ROLE_KIND { get; set; }
        /// <summary>
        /// 角色說明
        /// </summary>
        public string? ROLE_DESC { get; set; }
        /// <summary>
        /// 排序編號
        /// </summary>
        public string? SORT_ORDER { get; set; }
        public string? MGR_BRANCH_CODE { get; set; }
        public string? MGR_OU_ID { get; set; }
        public string? CREATE_DATE { get; set; }
        public string? CREATE_USER_ID { get; set; }
        /// <summary>
        /// 處理人員
        /// </summary>
        public string TXT_USER_ID { get; set; }
        /// <summary>
        /// 處理時間
        /// </summary>
        public string? TXT_DATE { get; set; }
        /// <summary>
        /// 是否為機敏資料
        /// </summary>
        public string SENSITIVE_ROLE_MARK { get; set; }

    }
}
