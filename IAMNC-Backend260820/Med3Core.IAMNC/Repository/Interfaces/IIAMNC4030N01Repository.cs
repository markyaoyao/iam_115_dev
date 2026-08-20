using Med3Core.IAMNC.Business.Queries.IAMNC4030;

namespace Med3Core.IAMNC.Repository.Interfaces
{
    public interface IIAMNC4030N01Repository
    {
        /// <summary>
        /// 讀取密碼原則資料
        /// </summary>
        /// <returns></returns>
        Task<RuleLWODEntity?> GetRuleLWOD();

        /// <summary>
        /// 更新密碼原則資料
        /// </summary>
        /// <param name="updateRuleLWODEntity"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<bool> UpdateRuleLWOD(UpdateRuleLWODQueries updateRuleLWODEntity, string userId);

        /// <summary>
        /// 寫入密碼原則LOG
        /// </summary>
        /// <param name="getRuleLWODEntity"></param>
        /// <returns></returns>
        Task<bool> InsertRuleLWODLog(RuleLWODEntity getRuleLWODEntity);

        /// <summary>
        /// 讀取帳號與期限原則資料
        /// </summary>
        /// <param name="apIds"></param>
        /// <returns></returns>
        Task<RuleAcctEntity?> FindRuleAcct(string apIds);

        Task<List<RuleAcctEntity>?> GetRuleAcct(string[] apIds);

        /// <summary>
        /// 新增帳號與期限原則資料
        /// </summary>
        /// <param name="updateRuleAcctEntity"></param>
        /// <param name="userId"></param>
        /// <returns></returns>

        Task<bool> InsertRuleAcct(UpdateRuleAcctQueries updateRuleAcctEntity, string userId);

        /// <summary>
        /// 更新帳號與期限原則資料
        /// </summary>
        /// <param name="UpdateRuleAcctEntity"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        Task<bool> UpdateRuleAcct(UpdateRuleAcctQueries UpdateRuleAcctEntity, string userId);

        /// <summary>
        ///  新增帳號與期限原則資料Log
        /// </summary>
        /// <param name="getRuleAcctEntitys"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        Task<bool> InsertRuleAcctLog(List<RuleAcctEntity> getRuleAcctEntitys, string mark);
    }
}
