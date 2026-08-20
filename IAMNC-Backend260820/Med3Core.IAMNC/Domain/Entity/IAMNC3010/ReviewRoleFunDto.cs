namespace Med3Core.IAMNC.Domain.Entity.IAMNC3010
{
    public class ReviewRoleFunDto
    {
        public string ApplyType { get; set; }
        /// <summary>
        /// 功能權利代號
        /// </summary>
        public string FunctionId { get; set; }
        /// <summary>
        /// 功能權利名稱
        /// </summary>
        public string FunctionName { get; set; }
        /// <summary>
        /// 權屬單位
        /// </summary>
        public string ManageFunctionOuId { get; set; }
        /// <summary>
        /// 功能權利說明
        /// </summary>
        public string RoleDesc { get; set; }
    }
}
