namespace Med3Core.IAMNC.Business.Queries.IAMNC4030
{

    public class UpdateUsrPolicyEntity
    {
        /// <summary>
        /// 政策代號 (對應 PolicyId / POLICY_ID)
        /// </summary>
        public string PolicyId { get; set; }

        /// <summary>
        /// 帳號最小長度
        /// </summary>
        public int IdMinLen { get; set; }

        /// <summary>
        /// 停用天數
        /// </summary>
        public int IdDisableInDays { get; set; }

        /// <summary>
        /// 預設密碼 (DefaultPass)
        /// </summary>
        public string DefaultPass { get; set; }

        /// <summary>
        /// 密碼最小長度
        /// </summary>
        public int PassMinLen { get; set; }

        /// <summary>
        /// 密碼不可與 ID 相同 (Y/N)
        /// </summary>
        public string PassNoSameIdName { get; set; }

        /// <summary>
        /// 密碼不可含特殊字元 (Y/N)
        /// </summary>
        public string PassNoSpecChar { get; set; }

        /// <summary>
        /// 密碼需混合英數字 (Y/N)
        /// </summary>
        public string PassMixCharNum { get; set; }

        /// <summary>
        /// 不可重複使用前幾次密碼 (Y/N)
        /// </summary>
        public string PassNoDefault { get; set; }

        /// <summary>
        /// 不可重複使用前幾次密碼次數
        /// </summary>
        public int PassNoSamePastTimes { get; set; }

        /// <summary>
        /// 密碼不可變更 (Y/N)
        /// </summary>
        public string PassNoChange { get; set; }

        /// <summary>
        /// 密碼變更天數
        /// </summary>
        public int PassChangeInDays { get; set; }

        /// <summary>
        /// 連續登入失敗鎖定次數
        /// </summary>
        public int IdLockInContTimes { get; set; }

        /// <summary>
        /// 非連續登入失敗停用次數
        /// </summary>
        public int IdDisableInNonContTimes { get; set; }

        /// <summary>
        /// 鎖定自動解鎖分鐘數
        /// </summary>
        public int IdUnlockInMins { get; set; }

        /// <summary>
        /// 操作人員 ID (TxtUserId)
        /// </summary>
        public string TxtUserId { get; set; }
    }
}
