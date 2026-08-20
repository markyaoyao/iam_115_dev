namespace Med3Core.IAMNC.Business.Models.Dtos.IAMNC1031
{
    public class FunctionExclusiveResultDto
    {
        /// <summary>
        /// 是否有效 (不互斥)
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// 錯誤訊息
        /// </summary>
        public string? ErrorMessage { get; set; } = string.Empty;

        /// <summary>
        /// 本局專用功能清單
        /// </summary>
        public List<string> HeadquartersFunctions { get; set; } = new List<string>();

        /// <summary>
        /// 分區專用功能清單
        /// </summary>
        public List<string> BranchFunctions { get; set; } = new List<string>();
    }
}
