namespace Med3Core.IAMNC.Business.Models.Dtos
{
    /// <summary>
    /// 使用特定功能的角色資料 DTO
    /// 對應 VB.NET: QueryROLSelectedFun 查詢結果
    /// </summary>
    public class RoleByFunctionDto
    {
        /// <summary>
        /// 角色代號
        /// </summary>
        public string RoleId { get; set; } = string.Empty;

        /// <summary>
        /// 角色名稱
        /// </summary>
        public string? RoleName { get; set; }

        /// <summary>
        /// 系統代號
        /// </summary>
        public string SystemId { get; set; } = string.Empty;

        /// <summary>
        /// 功能代號
        /// </summary>
        public string FunctionId { get; set; } = string.Empty;
    }
}
