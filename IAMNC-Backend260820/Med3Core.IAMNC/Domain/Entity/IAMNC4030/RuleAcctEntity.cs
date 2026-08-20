namespace Med3Core.IAMNC.Business.Queries.IAMNC4030
{
    public class RuleAcctEntity
    {
        /// <summary>
        /// 應用系統代號
        /// </summary>
        public string AP_ID { get; set; }

        /// <summary>
        /// 使用者代號期限，超過期限未使用，則設定無效（帳戶關閉）
        /// 1-999天;預設30天，但設定未選取(即0天)
        /// 0:不設定期限
        /// </summary>
        public int USER_ID_MIN_LEN { get; set; }

        /// <summary>
        /// 使用者代號期限，超過期限未使用，則設定無效（帳戶關閉）
        /// 1-999天;預設30天，但設定未選取(即0天)a
        /// 0:不設定期限
        /// </summary>
        public int ID_DISABLE_IN_DAYS { get; set; }

        /// <summary>
        /// 密碼期限(需在期限內變更) 
        /// 1-999天;預設選取為90天(取消選取則為0天)
        /// 0:不用改密碼
        /// </summary>
        public int PASS_CHANGE_IN_DAYS { get; set; }

        /// <summary>
        /// 帳戶鎖定解除(自動於幾分鐘後解除)
        /// 0-9999天;預設5分鐘。(0-表人工解除) 登入時做檢查
        /// </summary>
        public int ID_UNLOCK_IN_MINS { get; set; }

        /// <summary>
        /// 密碼連續錯誤次數，超過次數，則鎖定帳戶（帳戶鎖定）  預設為3
        /// </summary>
        public int ID_LOCK_IN_CONT_TIMES { get; set; }

        /// <summary>
        /// 建立日期
        /// </summary>
        public string CREATE_DATE { get; set; }

        /// <summary>
        /// 建立人員
        /// </summary>
        public string CREATE_USER { get; set; }

        /// <summary>
        /// 異動日期
        /// </summary>
        public string TXT_DATE { get; set; }

        /// <summary>
        /// 異動人員
        /// </summary>
        public string TXT_USER { get; set; }
    }
}
