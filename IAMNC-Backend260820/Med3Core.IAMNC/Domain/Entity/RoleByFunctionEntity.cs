namespace Med3Core.IAMNC.Domain.Entity
{
    /// <summary>
    /// 使用特定功能的角色實體
    /// 對應 VB.NET: QueryROLSelectedFun 查詢結果
    /// </summary>
    public class RoleByFunctionEntity
    {
        /// <summary>
        /// 角色代號
        /// </summary>
        public string ROLE_ID { get; set; } = string.Empty;

        /// <summary>
        /// 角色名稱
        /// </summary>
        public string? ROLE_NAME { get; set; }

        /// <summary>
        /// 系統代號
        /// </summary>
        public string SYSTEM_CODE { get; set; } = string.Empty;

        /// <summary>
        /// 功能代號
        /// </summary>
        public string FUN_ID { get; set; } = string.Empty;
    }
}
