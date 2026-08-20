namespace Med3Core.IAMNC.Domain.Entity.IAMNC1050
{
    /// <summary>
    /// IAMNC1050 - 重設密碼實體
    /// </summary>
    public class ResetPasswordEntity
    {
        /// <summary>
        /// 分區別
        /// </summary>
        public required string BRANCH_CODE { get; set; }

        /// <summary>
        /// 使用者代碼
        /// </summary>
        public required string USER_ID { get; set; }
        /// <summary>
        /// 密碼
        /// </summary>
        public required string PASSWORD { get; set; }
        /// <summary>
        /// 密碼加鹽值（可選）
        /// </summary>
        public string? SALT { get; set; }
        /// <summary>
        /// 帳號啟用狀態
        /// </summary>
        public required string ID_ENABLE { get; set; }
        /// <summary>
        /// 是否需要變更密碼（預設為 "Y"）
        /// </summary>
        public required string CHG_PSWD { get; set; } = "Y";
        /// <summary>
        /// 變更的使用者代碼
        /// </summary>
        public required string TXT_USER { get; set; }
    }
}