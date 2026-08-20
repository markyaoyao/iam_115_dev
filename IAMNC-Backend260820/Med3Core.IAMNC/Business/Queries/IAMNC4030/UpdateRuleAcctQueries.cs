using Med3Core.IAMNC.Business.Models.Common;

namespace Med3Core.IAMNC.Business.Queries.IAMNC4030
{
    public class UpdateRuleAcctQueries
    {
        /// <summary>
        /// 應用系統代號
        /// </summary>
        public string[] ApIds { get; set; }

        /// <summary>
        /// 使用者代號期限，超過期限未使用，則設定無效（帳戶關閉）
        /// 1-999天;預設30天，但設定未選取(即0天)
        /// 0:不設定期限
        /// </summary>
        public int UserIdMinLen { get; set; }

        /// <summary>
        /// 使用者代號期限，超過期限未使用，則設定無效（帳戶關閉）
        /// 1-999天;預設30天，但設定未選取(即0天)
        /// 0:不設定期限
        /// </summary>
        public int IdDisableInDays { get; set; }

        /// <summary>
        /// 密碼期限(需在期限內變更) 
        /// 1-999天;預設選取為90天(取消選取則為0天)
        /// 0:不用改密碼
        /// </summary>
        public int PassChangeInDays { get; set; }

        /// <summary>
        /// 帳戶鎖定解除(自動於幾分鐘後解除)
        /// 0-9999天;預設5分鐘。(0-表人工解除) 登入時做檢查
        /// </summary>
        public int IdUnlockInMins { get; set; }

        /// <summary>
        /// 密碼連續錯誤次數，超過次數，則鎖定帳戶（帳戶鎖定）  預設為3
        /// </summary>
        public int IdLockInContTimes { get; set; }

        /// <summary>
        /// 異動人員
        /// </summary>
        //public string TxtUser { get; set; }

        public static UpdateRuleAcctQueries Make(UpdateRuleAcctQueries updateRuleAcctEntity, string[] apIds)
        {
            return new UpdateRuleAcctQueries
            {
                ApIds = apIds,
                UserIdMinLen = updateRuleAcctEntity.UserIdMinLen,
                IdDisableInDays = updateRuleAcctEntity.IdDisableInDays,
                PassChangeInDays = updateRuleAcctEntity.PassChangeInDays,
                IdUnlockInMins = updateRuleAcctEntity.IdUnlockInMins,
                IdLockInContTimes = updateRuleAcctEntity.IdLockInContTimes,
            };
        }
    }
}
